using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Services.Implementations;

// One server-side poller; never trusts a browser's claim that a transfer succeeded.
public sealed class SePayReconciliationService(IServiceScopeFactory scopes,
    IHttpClientFactory clients, IConfiguration config, ILogger<SePayReconciliationService> logger) : BackgroundService
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = Math.Clamp(config.GetValue("SePay:PollSeconds", 10), 10, 300);
            try
            {
                if (config.GetValue<bool>("SePay:Enabled"))
                    delay = Math.Max(delay, await ReconcileAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                // Do not log token, bank transaction contents or customer information.
                logger.LogWarning("SePay reconciliation failed ({ErrorType}); retry later.", ex.GetType().Name);
                delay = Math.Max(delay, 30);
            }
            await Task.Delay(TimeSpan.FromSeconds(delay), stoppingToken);
        }
    }

    private async Task<int> ReconcileAsync(CancellationToken ct)
    {
        var token = config["SePay:ApiToken"]?.Trim();
        var account = config["VietQR:AccountNumber"]?.Trim();
        var bank = config["VietQR:BankId"];
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(account) || bank != "970422" || !VietQrHelper.IsConfigured(config))
            return 60;
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var pending = await db.Orders.AsNoTracking().Where(o => o.PaymentMethod == PaymentMethod.BankTransfer &&
            o.PaymentStatus == PaymentStatus.Unpaid && o.Status != OrderStatus.Cancelled &&
            o.QrAccountNumber == account && o.QrBankId == bank && o.SePayTransactionId == null && o.TotalAmount > 0)
            .Select(o => new { o.Id, o.OrderCode, o.TotalAmount, o.CreatedAt }).ToListAsync(ct);
        if (pending.Count == 0) return 0;
        var date = pending.Min(o => o.CreatedAt).ToString("yyyy-MM-dd", Invariant);
        var url = $"https://my.sepay.vn/userapi/transactions/list?account_number={Uri.EscapeDataString(account)}&transaction_date_min={date}&limit=5000";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var client = clients.CreateClient("SePay");
        using var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("SePay API HTTP {Status}; no payment updated.", (int)response.StatusCode);
            if (response.StatusCode == HttpStatusCode.TooManyRequests && response.Headers.TryGetValues("x-sepay-userapi-retry-after", out var values) && int.TryParse(values.FirstOrDefault(), out var seconds))
                return Math.Max(30, seconds);
            return response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ? 120 : 30;
        }
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        if (Text(doc.RootElement, "status") != "200" || !doc.RootElement.TryGetProperty("transactions", out var list) || list.ValueKind != JsonValueKind.Array)
        {
            logger.LogWarning("SePay unexpected API response structure; no payment updated.");
            return 30;
        }
        logger.LogInformation("SePay reconciliation: {PendingCount} pending orders, {TransactionCount} transactions.", pending.Count, list.GetArrayLength());
        foreach (var tx in list.EnumerateArray())
        {
            var content = Text(tx, "transaction_content") ?? "";
            var candidates = pending.Where(o => ContainsCode(content, o.OrderCode)).ToList();
            if (candidates.Count == 0) continue;
            var id = Text(tx, "id");
            var brand = NormalizeBank(Text(tx, "bank_brand_name") ?? "");
            string? reason = null;
            decimal amount = 0;
            DateTime paidAt = default;
            if (string.IsNullOrWhiteSpace(id) || id.Length > 80) reason = "invalid transaction ID";
            else if (Text(tx, "account_number")?.Trim() != account) reason = "receiving account mismatch";
            else if (!decimal.TryParse(Text(tx, "amount_in"), NumberStyles.Number, Invariant, out amount) || amount <= 0 ||
                !decimal.TryParse(Text(tx, "amount_out"), NumberStyles.Number, Invariant, out var outAmount) || outAmount != 0) reason = "not a valid incoming transfer";
            else if (!DateTime.TryParseExact(Text(tx, "transaction_date")?.Trim(), new[] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss.FFFFFFF", "yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF" }, Invariant, DateTimeStyles.None, out paidAt)) reason = "invalid transaction date format";
            else if (brand is not ("MB" or "MBBANK" or "MILITARYBANK" or "NGANHANGQUANDOI" or "NGANHANGTMCPQUANDOI" or "NGANHANGTMCPQUANDOIMB" or "NGANHANGQUANDOIMB" or "MB970422" or "MBBANK970422")) reason = "unrecognized MB bank name";
            if (reason is not null)
            {
                logger.LogWarning("SePay order code found but rejected: {Reason}.", reason);
                continue;
            }
            var matches = candidates.Where(o => o.TotalAmount == amount && paidAt >= new DateTime(o.CreatedAt.Ticks - o.CreatedAt.Ticks % TimeSpan.TicksPerSecond)).ToList();
            if (matches.Count != 1)
            {
                logger.LogWarning("SePay order code found but no unique match: amount, transaction time, or ambiguous order code.");
                continue;
            }
            var match = matches[0];
            await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == match.Id, ct);
            if (order is null || order.PaymentStatus != PaymentStatus.Unpaid || order.Status == OrderStatus.Cancelled ||
                order.PaymentMethod != PaymentMethod.BankTransfer || order.QrAccountNumber != account || order.QrBankId != bank ||
                order.TotalAmount != amount || order.SePayTransactionId != null ||
                await db.Orders.AnyAsync(o => o.SePayTransactionId == id, ct))
            { logger.LogWarning("SePay candidate rejected at database recheck (order {OrderId}).", match.Id); db.ChangeTracker.Clear(); continue; }
            order.SePayTransactionId = id;
            order.SePayPaidAt = paidAt;
            order.PaymentStatus = PaymentStatus.Paid;
            order.UpdatedAt = VnTime.Now;
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            db.ChangeTracker.Clear();
            logger.LogInformation("SePay matched order {OrderId}.", match.Id);
        }
        if (list.GetArrayLength() == 5000) logger.LogWarning("SePay list limit reached; older unmatched payments require manual review.");
        return 0;
    }
    private static string? Text(JsonElement item, string name) => item.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString() : null;
    private static string NormalizeBank(string value)
    {
        var normalized = value.Normalize(System.Text.NormalizationForm.FormD).Replace('Đ', 'D').Replace('đ', 'd');
        return Regex.Replace(normalized, "[^A-Za-z0-9]", "").ToUpperInvariant();
    }
    private static bool ContainsCode(string content, string code)
    {
        var parts = code.Split('-');
        var pattern = @"(?<![A-Za-z0-9])" + string.Join(@"[\s-]*", parts.Select(Regex.Escape)) + @"(?![A-Za-z0-9])";
        return Regex.IsMatch(content, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }
}
