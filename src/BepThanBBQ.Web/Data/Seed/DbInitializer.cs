using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Data.Seed;

/// <summary>
/// Khởi tạo dữ liệu mẫu idempotent cho hệ thống BẾP THAN BBQ.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await SeedRolesAsync(roleManager);
        var (_, customerUser) = await SeedUsersAsync(userManager);
        await SeedCategoriesAndDishesAsync(context);
        await SeedTablesAsync(context);
        await SeedPromotionsAsync(context);
        await SeedSettingsAsync(context);
        await SeedSampleOrdersAndReservationsAsync(context, customerUser);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = [AppRoles.Admin, AppRoles.Staff, AppRoles.Customer];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task<(ApplicationUser Admin, ApplicationUser Customer)> SeedUsersAsync(
        UserManager<ApplicationUser> userManager)
    {
        var admin = await EnsureUserAsync(
            userManager,
            email: "admin@bepthanbbq.vn",
            password: "Admin@123",
            fullName: "Nguyễn Minh Quản",
            phoneNumber: "0901000001",
            address: "128 Nguyễn Huệ, Quận 1, TP.HCM",
            role: AppRoles.Admin,
            staffTitle: "Quản trị hệ thống");

        await EnsureUserAsync(
            userManager,
            email: "nhanvien@bepthanbbq.vn",
            password: "Staff@123",
            fullName: "Trần Thị Hương",
            phoneNumber: "0901000002",
            address: "45 Lê Lợi, Quận 1, TP.HCM",
            role: AppRoles.Staff,
            staffTitle: "Quản lý ca & Thu ngân");

        var customer = await EnsureUserAsync(
            userManager,
            email: "khachhang@bepthanbbq.vn",
            password: "Customer@123",
            fullName: "Lê Hoàng Nam",
            phoneNumber: "0909888777",
            address: "215 Hai Bà Trưng, Quận 3, TP.HCM",
            role: AppRoles.Customer,
            staffTitle: null);

        return (admin, customer);
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string phoneNumber,
        string address,
        string role,
        string? staffTitle)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                PhoneNumber = phoneNumber,
                PhoneNumberConfirmed = true,
                FullName = fullName,
                Address = address,
                StaffTitle = staffTitle,
                IsActive = true,
                CreatedAt = VnTime.Now
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Không thể tạo tài khoản seed '{email}': {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }

    private static async Task SeedCategoriesAndDishesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var now = VnTime.Now;
        var categories = new List<Category>
        {
            new() { Name = "Thịt Bò Nướng Than Hoa", Slug = SlugHelper.ToSlug("Thịt Bò Nướng Than Hoa"), Description = "Thịt bò thượng hạng tẩm ướp gia vị Việt, nướng trực tiếp trên bếp than hồng.", DisplayOrder = 1, IsActive = true, CreatedAt = now },
            new() { Name = "Thịt Heo & Sườn Nướng", Slug = SlugHelper.ToSlug("Thịt Heo & Sườn Nướng"), Description = "Ba chỉ heo giòn bì và sườn non tẩm mật ong rừng thơm lừng.", DisplayOrder = 2, IsActive = true, CreatedAt = now },
            new() { Name = "Hải Sản Nướng Tươi Sống", Slug = SlugHelper.ToSlug("Hải Sản Nướng Tươi Sống"), Description = "Hải sản tươi tuyển chọn mỗi sáng, nướng mọi hoặc sốt mỡ hành muối ớt xanh.", DisplayOrder = 3, IsActive = true, CreatedAt = now },
            new() { Name = "Combo Tiệc Nướng", Slug = SlugHelper.ToSlug("Combo Tiệc Nướng"), Description = "Set nướng trọn vị dành cho cặp đôi, gia đình và nhóm bạn.", DisplayOrder = 4, IsActive = true, CreatedAt = now },
            new() { Name = "Lẩu Việt & Món Ăn Kèm", Slug = SlugHelper.ToSlug("Lẩu Việt & Món Ăn Kèm"), Description = "Lẩu riêu cua bắp bò, lẩu Thái chua cay và các món ăn kèm tròn vị.", DisplayOrder = 5, IsActive = true, CreatedAt = now },
            new() { Name = "Khai Vị & Salad", Slug = SlugHelper.ToSlug("Khai Vị & Salad"), Description = "Món gỏi, salad thanh mát giúp cân bằng vị giác cho bữa tiệc nướng.", DisplayOrder = 6, IsActive = true, CreatedAt = now },
            new() { Name = "Đồ Uống & Tráng Miệng", Slug = SlugHelper.ToSlug("Đồ Uống & Tráng Miệng"), Description = "Trà trái cây nhiệt đới, bia thủ công và chè tráng miệng mát lạnh.", DisplayOrder = 7, IsActive = true, CreatedAt = now }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        var catMap = categories.ToDictionary(c => c.Slug, c => c.Id);
        var catImageMap = new Dictionary<string, string>
        {
            [SlugHelper.ToSlug("Thịt Bò Nướng Than Hoa")] = "/images/dishes/dish-beef.jpg",
            [SlugHelper.ToSlug("Thịt Heo & Sườn Nướng")] = "/images/dishes/dish-pork.jpg",
            [SlugHelper.ToSlug("Hải Sản Nướng Tươi Sống")] = "/images/dishes/dish-seafood.jpg",
            [SlugHelper.ToSlug("Combo Tiệc Nướng")] = "/images/dishes/dish-combo.jpg",
            [SlugHelper.ToSlug("Lẩu Việt & Món Ăn Kèm")] = "/images/dishes/dish-hotpot.jpg",
            [SlugHelper.ToSlug("Khai Vị & Salad")] = "/images/dishes/dish-salad.jpg",
            [SlugHelper.ToSlug("Đồ Uống & Tráng Miệng")] = "/images/dishes/dish-drink.jpg"
        };

        Dish CreateDish(string catName, string name, string shortDesc, string desc, decimal price, decimal? origPrice, string serving, int spice, bool featured, bool bestSeller, bool isNew, int order)
        {
            var catSlug = SlugHelper.ToSlug(catName);
            var slug = SlugHelper.ToSlug(name);
            return new Dish
            {
                CategoryId = catMap[catSlug],
                Name = name,
                Slug = slug,
                ShortDescription = shortDesc,
                Description = desc,
                Price = price,
                OriginalPrice = origPrice,
                ImageUrl = order switch
                {
                    1 => "/images/dishes/dish-beef-01.jpg",
                    2 => "/images/dishes/dish-beef-02.jpg",
                    4 => "/images/dishes/dish-pork-04.jpg",
                    5 => "/images/dishes/dish-pork-05.jpg",
                    7 => "/images/dishes/dish-seafood-07.jpg",
                    9 => "/images/dishes/dish-seafood-09.jpg",
                    11 => "/images/dishes/dish-combo-11.jpg",
                    12 => "/images/dishes/dish-combo-12.jpg",
                    13 => "/images/dishes/dish-hotpot-13.jpg",
                    14 => "/images/dishes/dish-hotpot-14.jpg",
                    16 => "/images/dishes/dish-salad-16.jpg",
                    17 => "/images/dishes/dish-salad-17.jpg",
                    20 => "/images/dishes/dish-drink-20.jpg",
                    21 => "/images/dishes/dish-drink-21.jpg",
                    _ => catImageMap.GetValueOrDefault(catSlug, "/images/dishes/dish-combo.jpg")
                },
                ServingSize = serving,
                SpiceLevel = spice,
                IsFeatured = featured,
                IsBestSeller = bestSeller,
                IsNew = isNew,
                IsAvailable = true,
                IsActive = true,
                DisplayOrder = order,
                CreatedAt = now
            };
        }

        var dishes = new List<Dish>
        {
            // 1. Thịt Bò Nướng Than Hoa (3)
            CreateDish("Thịt Bò Nướng Than Hoa", "Ba Chỉ Bò Mỹ Sốt Mắm Nhĩ", "Ba chỉ bò mềm tan, quyện sốt mắm nhĩ tỏi ớt đặc trưng.", "Những lát ba chỉ bò Mỹ cắt dày vừa phải, ướp cùng nước mắm nhĩ Phú Quốc, sả băm và tiêu xanh, nướng trên than hoa thơm nức.", 169000, 189000, "200g / 1-2 người", 1, true, true, false, 1),
            CreateDish("Thịt Bò Nướng Than Hoa", "Dẻ Sườn Bò Úc Nướng Sả Ớt", "Dẻ sườn bò Úc béo giòn nhẹ, đậm đà hương sả ớt.", "Phần dẻ sườn bò Úc có vân mỡ xen kẽ, tẩm ướp sả băm, ngũ vị hương và mật ong rừng, chấm kèm muối ớt xanh Nha Trang.", 249000, null, "250g / 2 người", 2, true, true, false, 2),
            CreateDish("Thịt Bò Nướng Than Hoa", "Lõi Vai Bò Thượng Hạng Nướng Lá Lốt", "Lõi vai bò mềm ngọt cuộn lá lốt nướng thơm lừng.", "Thịt lõi vai bò cắt khối vuông ướp gia vị truyền thống, nướng nhanh trên bếp than giữ trọn độ mọng nước bên trong.", 265000, null, "220g / 2 người", 1, false, false, true, 3),

            // 2. Thịt Heo & Sườn Nướng (3)
            CreateDish("Thịt Heo & Sườn Nướng", "Sườn Non Heo Nướng Mật Ong Rừng", "Sườn non tẩm mật ong Tây Nguyên, bóng đẹp và mềm rục.", "Sườn non lựa chọn phần sụn mềm, ướp hơn 6 giờ cùng mật ong rừng, nước tương và tỏi Lý Sơn trước khi nướng than hoa.", 185000, 205000, "300g / 2 người", 0, true, true, false, 4),
            CreateDish("Thịt Heo & Sườn Nướng", "Ba Chỉ Heo Giòn Bì Chẩm Chéo", "Ba chỉ heo da giòn rụm, chấm muối chẩm chéo Tây Bắc.", "Ba chỉ heo rút sườn ướp mắc khén, hạt dổi và gừng tươi, nướng lửa vừa cho lớp bì vàng rộp giòn tan.", 149000, null, "250g / 2 người", 1, false, true, false, 5),
            CreateDish("Thịt Heo & Sườn Nướng", "Nầm Heo Nướng Chao Đỏ", "Nầm heo giòn sần sật, béo ngậy hương chao đỏ truyền thống.", "Nầm heo sơ chế kỹ, ướp chao đỏ, sa tế tôm và đậu bắp nướng kèm, món khoái khẩu trên bàn tiệc BBQ.", 155000, null, "220g / 2 người", 2, false, false, false, 6),

            // 3. Hải Sản Nướng Tươi Sống (3)
            CreateDish("Hải Sản Nướng Tươi Sống", "Tôm Sú Biển Nướng Muối Ớt Xanh", "Tôm sú tươi size lớn nướng than hồng giòn ngọt.", "Tôm sú tươi sống giữ nguyên vỏ, phết sốt muối ớt xanh giã tay cùng chanh tươi, nướng chín tới giữ vị ngọt tự nhiên.", 229000, null, "6 con lớn / 2 người", 2, true, true, false, 7),
            CreateDish("Hải Sản Nướng Tươi Sống", "Mực Một Nắng Nướng Sa Tế Tỏi", "Mực một nắng Phan Thiết dày thịt, cay thơm nồng nàn.", "Mực lá một nắng phơi vừa độ, khứa vảy rồng ướp sa tế tôm nhà làm, nướng trên vỉ gang nóng hổi.", 215000, 235000, "250g / 2 người", 3, false, false, false, 8),
            CreateDish("Hải Sản Nướng Tươi Sống", "Hàu Sữa Nướng Mỡ Hành Phô Mai", "Hàu sữa béo ngậy nướng mỡ hành đậu phộng và phô mai kéo sợi.", "Hàu sữa tươi tách vỏ mỗi ngày, phủ mỡ hành phi thơm hoặc phô mai mozzarella nướng chảy trên than hồng.", 139000, null, "6 con / 2 người", 0, false, true, true, 9),

            // 4. Combo Tiệc Nướng (3)
            CreateDish("Combo Tiệc Nướng", "Combo Than Hồng Đôi Lứa", "Set nướng đầy đặn cho 2 người gồm bò, sườn heo, hải sản & salad.", "Gồm Ba chỉ bò Mỹ, Sườn non mật ong, Tôm sú muối ớt, Salad dầu giấm và 2 ly trà đào cam sả.", 499000, 560000, "Combo 2 người", 1, true, true, false, 10),
            CreateDish("Combo Tiệc Nướng", "Combo Sum Vầy Gia Đình 4 Người", "Đại tiệc nướng than hoa 6 món đặc sắc kèm lẩu riêu cua.", "Tụ họp trọn vẹn với Dẻ sườn bò Úc, Ba chỉ heo chẩm chéo, Tôm sú, Mực một nắng, Lẩu riêu cua bắp bò và khai vị.", 989000, 1120000, "Combo 4 người", 1, true, true, false, 11),
            CreateDish("Combo Tiệc Nướng", "Combo Đại Tiệc Bếp Than 6 Người", "Mâm tiệc VIP đủ bò thượng hạng, hải sản, lẩu và đồ uống.", "Phù hợp liên hoan công ty hoặc sinh nhật: 8 món nướng tuyển chọn, 1 nồi lẩu lớn, salad, khoai lang kén và bình trà tắc.", 1490000, 1690000, "Combo 6 người", 1, true, false, true, 12),

            // 5. Lẩu Việt & Món Ăn Kèm (3)
            CreateDish("Lẩu Việt & Món Ăn Kèm", "Lẩu Riêu Cua Bắp Bò Thanh Ngọt", "Nước dùng riêu cua đồng đậm đà cùng bắp bò hoa và sườn sụn.", "Nồi lẩu truyền thống ăn kèm rau sống, đậu hũ chiên giòn, giò tai và bún tươi.", 349000, null, "Nồi lớn 3-4 người", 0, true, false, false, 13),
            CreateDish("Lẩu Việt & Món Ăn Kèm", "Lẩu Thái Tomyum Hải Sản", "Vị chua cay hài hòa cùng tôm sú, mực tươi, nghêu và nấm.", "Nước lẩu hầm xương 8 tiếng kết hợp sả, lá chanh, riềng và cốt dừa béo nhẹ.", 369000, null, "Nồi lớn 3-4 người", 3, false, true, false, 14),
            CreateDish("Lẩu Việt & Món Ăn Kèm", "Cơm Lam Nướng & Khoai Lang Kén", "Cơm lam dẻo thơm ống tre kèm khoai lang kén giòn bùi.", "Món ăn kèm chống ngấy hoàn hảo cho mọi bàn nướng than hoa.", 69000, null, "Phần 2-3 người", 0, false, false, false, 15),

            // 6. Khai Vị & Salad (3)
            CreateDish("Khai Vị & Salad", "Gỏi Xoài Tôm Khô Hải Sản", "Xoài xanh giòn chua ngọt trộn tôm khô, mực nướng và rau răm.", "Món khai vị đánh thức vị giác với nước mắm me chua cay vừa miệng.", 95000, null, "Đĩa 2-3 người", 2, false, false, false, 16),
            CreateDish("Khai Vị & Salad", "Salad Rau Mầm Trộn Sốt Mè Rang", "Rau mầm tươi giòn kết hợp cà chua bi, trứng lòng đào và sốt mè rang.", "Thanh mát, nhẹ bụng khi dùng kèm thịt nướng than hoa.", 79000, null, "Đĩa 2-3 người", 0, false, true, false, 17),
            CreateDish("Khai Vị & Salad", "Chả Giò Hải Sản Mayonnaise", "Vỏ giòn rụm nhân tôm mực béo ngậy sốt mayonnaise.", "Chiên vàng giòn ngay khi gọi món, dùng nóng cùng tương ớt xí muội.", 89000, null, "6 cuốn / 2-3 người", 0, false, false, true, 18),

            // 7. Đồ Uống & Tráng Miệng (3)
            CreateDish("Đồ Uống & Tráng Miệng", "Trà Đào Cam Sả Thanh Mát", "Trà ô long ủ lạnh kết hợp đào miếng giòn, cam vàng và sả thơm.", "Thức uống bán chạy nhất giúp giải nhiệt khi thưởng thức đồ nướng.", 45000, null, "Ly 500ml", 0, false, true, false, 19),
            CreateDish("Đồ Uống & Tráng Miệng", "Nước Mơ Ngâm Muối Đá Lạnh", "Vị mơ chua ngọt dịu nhẹ, kích thích tiêu hóa.", "Mơ má đào ngâm đường phèn thủ công 12 tháng.", 39000, null, "Ly 450ml", 0, false, false, false, 20),
            CreateDish("Đồ Uống & Tráng Miệng", "Chè Khúc Bạch Hạnh Nhân Nhãn Nhục", "Khúc bạch mềm mịn, nước đường thanh mát với hạnh nhân lát rang.", "Món tráng miệng nhẹ nhàng kết thúc bữa tiệc BBQ trọn vị.", 42000, null, "Chén 1 người", 0, false, false, true, 21)
        };

        await context.Dishes.AddRangeAsync(dishes);
        await context.SaveChangesAsync();
    }

    private static async Task SeedTablesAsync(ApplicationDbContext context)
    {
        if (await context.DiningTables.AnyAsync())
        {
            return;
        }

        var tables = new List<DiningTable>
        {
            new() { TableCode = "T01", TableName = "Bàn Than Hoa 01", Zone = TableZone.Indoor, Capacity = 4, IsActive = true, Notes = "Gần cửa sổ kính" },
            new() { TableCode = "T02", TableName = "Bàn Than Hoa 02", Zone = TableZone.Indoor, Capacity = 4, IsActive = true },
            new() { TableCode = "T03", TableName = "Bàn Than Hoa 03", Zone = TableZone.Indoor, Capacity = 4, IsActive = true },
            new() { TableCode = "T04", TableName = "Bàn Than Hoa 04", Zone = TableZone.Indoor, Capacity = 6, IsActive = true },
            new() { TableCode = "T05", TableName = "Bàn Than Hoa 05", Zone = TableZone.Indoor, Capacity = 6, IsActive = true },
            new() { TableCode = "T06", TableName = "Bàn Gia Đình 06", Zone = TableZone.Indoor, Capacity = 8, IsActive = true, Notes = "Bàn dài 2 bếp hút khói" },
            new() { TableCode = "SV01", TableName = "Bàn Sân Vườn 01", Zone = TableZone.Garden, Capacity = 4, IsActive = true, Notes = "Thoáng mát dưới giàn đèn lồng" },
            new() { TableCode = "SV02", TableName = "Bàn Sân Vườn 02", Zone = TableZone.Garden, Capacity = 4, IsActive = true },
            new() { TableCode = "SV03", TableName = "Bàn Sân Vườn 03", Zone = TableZone.Garden, Capacity = 6, IsActive = true },
            new() { TableCode = "SV04", TableName = "Bàn Sân Vườn 04", Zone = TableZone.Garden, Capacity = 8, IsActive = true },
            new() { TableCode = "VIP01", TableName = "Phòng VIP Tre Ngà", Zone = TableZone.VipRoom, Capacity = 10, IsActive = true, Notes = "Phòng riêng có điều hòa & âm thanh" },
            new() { TableCode = "VIP02", TableName = "Phòng VIP Hoàng Thành", Zone = TableZone.VipRoom, Capacity = 16, IsActive = true, Notes = "Phòng tiệc lớn riêng tư" }
        };

        await context.DiningTables.AddRangeAsync(tables);
        await context.SaveChangesAsync();
    }

    private static async Task SeedPromotionsAsync(ApplicationDbContext context)
    {
        if (await context.Promotions.AnyAsync())
        {
            return;
        }

        var now = VnTime.Now;
        var promotions = new List<Promotion>
        {
            new()
            {
                Code = "CHAOBAN15",
                Title = "Ưu đãi Chào Bạn Mới — Giảm 15%",
                Description = "Giảm ngay 15% (tối đa 120.000đ) cho đơn đặt món từ 300.000đ trở lên.",
                DiscountType = DiscountType.Percentage,
                DiscountValue = 15,
                MaxDiscountAmount = 120000,
                MinOrderAmount = 300000,
                StartDate = now.AddDays(-7),
                EndDate = now.AddMonths(3),
                UsageLimit = 500,
                UsedCount = 12,
                IsPublic = true,
                IsActive = true,
                CreatedAt = now
            },
            new()
            {
                Code = "THANHOA100",
                Title = "Tiệc Nướng Sum Vầy — Giảm 100.000đ",
                Description = "Giảm trực tiếp 100.000đ cho hóa đơn từ 800.000đ, áp dụng cả Combo Tiệc Nướng.",
                DiscountType = DiscountType.FixedAmount,
                DiscountValue = 100000,
                MaxDiscountAmount = null,
                MinOrderAmount = 800000,
                StartDate = now.AddDays(-3),
                EndDate = now.AddMonths(2),
                UsageLimit = 200,
                UsedCount = 8,
                IsPublic = true,
                IsActive = true,
                CreatedAt = now
            },
            new()
            {
                Code = "FREESHIPBBQ",
                Title = "Miễn Phí Giao Hàng Lên Đến 30.000đ",
                Description = "Hỗ trợ 30.000đ phí vận chuyển cho đơn giao tận nơi từ 250.000đ.",
                DiscountType = DiscountType.FixedAmount,
                DiscountValue = 30000,
                MaxDiscountAmount = 30000,
                MinOrderAmount = 250000,
                StartDate = now.AddDays(-1),
                EndDate = now.AddMonths(4),
                UsageLimit = 1000,
                UsedCount = 24,
                IsPublic = true,
                IsActive = true,
                CreatedAt = now
            }
        };

        await context.Promotions.AddRangeAsync(promotions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSettingsAsync(ApplicationDbContext context)
    {
        if (await context.SystemSettings.AnyAsync())
        {
            return;
        }

        var now = VnTime.Now;
        var settings = new List<SystemSetting>
        {
            new() { Key = SettingKeys.RestaurantName, Value = "BẾP THAN BBQ", Group = "Brand", DisplayName = "Tên nhà hàng", Description = "Tên thương hiệu hiển thị trên website và hóa đơn.", UpdatedAt = now },
            new() { Key = SettingKeys.Slogan, Value = "Nướng ngon – Tròn vị Việt", Group = "Brand", DisplayName = "Khẩu hiệu (Slogan)", Description = "Thông điệp thương hiệu.", UpdatedAt = now },
            new() { Key = SettingKeys.Hotline, Value = "1900 8686", Group = "Contact", DisplayName = "Hotline đặt bàn", Description = "Số điện thoại tổng đài hỗ trợ khách hàng.", UpdatedAt = now },
            new() { Key = SettingKeys.Email, Value = "lienhe@bepthanbbq.vn", Group = "Contact", DisplayName = "Email liên hệ", Description = "Email tiếp nhận phản hồi và đặt tiệc.", UpdatedAt = now },
            new() { Key = SettingKeys.Address, Value = "128 Nguyễn Huệ, Phường Bến Nghé, Quận 1, TP. Hồ Chí Minh", Group = "Contact", DisplayName = "Địa chỉ nhà hàng", Description = "Địa chỉ chi nhánh chính.", UpdatedAt = now },
            new() { Key = SettingKeys.OpeningHours, Value = "10:30 - 22:30 (Tất cả các ngày trong tuần)", Group = "Contact", DisplayName = "Giờ mở cửa", Description = "Khung giờ phục vụ tại chỗ và giao hàng.", UpdatedAt = now },
            new() { Key = SettingKeys.DefaultShippingFee, Value = "30000", Group = "Order", DisplayName = "Phí giao hàng mặc định (VNĐ)", Description = "Áp dụng cho đơn giao tận nơi dưới ngưỡng miễn phí.", UpdatedAt = now },
            new() { Key = SettingKeys.FreeShippingThreshold, Value = "500000", Group = "Order", DisplayName = "Ngưỡng miễn phí giao hàng (VNĐ)", Description = "Đơn có tạm tính từ mức này trở lên được miễn phí ship.", UpdatedAt = now },
            new() { Key = SettingKeys.BankName, Value = "Vietcombank — Chi nhánh TP.HCM", Group = "Payment", DisplayName = "Ngân hàng nhận chuyển khoản", Description = "Thông tin hiển thị khi khách chọn thanh toán chuyển khoản.", UpdatedAt = now },
            new() { Key = SettingKeys.BankAccountNumber, Value = "0071001288686", Group = "Payment", DisplayName = "Số tài khoản ngân hàng", Description = "Số tài khoản chính thức của nhà hàng.", UpdatedAt = now },
            new() { Key = SettingKeys.BankAccountHolder, Value = "CONG TY TNHH BEP THAN BBQ", Group = "Payment", DisplayName = "Chủ tài khoản", Description = "Tên chủ tài khoản ngân hàng.", UpdatedAt = now },
            new() { Key = SettingKeys.FacebookUrl, Value = "https://facebook.com/bepthanbbq", Group = "Social", DisplayName = "Liên kết Facebook", UpdatedAt = now },
            new() { Key = SettingKeys.InstagramUrl, Value = "https://instagram.com/bepthanbbq", Group = "Social", UpdatedAt = now },
            new() { Key = SettingKeys.TiktokUrl, Value = "https://tiktok.com/@bepthanbbq", Group = "Social", UpdatedAt = now },
            new() { Key = SettingKeys.MapEmbedUrl, Value = "https://www.google.com/maps?q=128+Nguyen+Hue+Quan+1+TP+HCM&output=embed", Group = "Contact", DisplayName = "URL bản đồ Google Maps", UpdatedAt = now }
        };

        await context.SystemSettings.AddRangeAsync(settings);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSampleOrdersAndReservationsAsync(
        ApplicationDbContext context,
        ApplicationUser customer)
    {
        var now = VnTime.Now;

        if (!await context.Orders.AnyAsync())
        {
            var dishes = await context.Dishes.OrderBy(d => d.Id).Take(6).ToListAsync();
            var promo = await context.Promotions.FirstOrDefaultAsync(p => p.Code == "CHAOBAN15");

            if (dishes.Count >= 4)
            {
                var d1 = dishes[0];
                var d2 = dishes[1];
                var d3 = dishes[3];
                var d4 = dishes[4];

                var orders = new List<Order>
                {
                    new()
                    {
                        OrderCode = $"BTB-ORD-{now.AddDays(-2):yyyyMMdd}-0001",
                        UserId = customer.Id,
                        PromotionId = promo?.Id,
                        PromotionCode = promo?.Code,
                        CustomerName = customer.FullName,
                        PhoneNumber = customer.PhoneNumber ?? "0909888777",
                        Email = customer.Email,
                        OrderType = OrderType.Delivery,
                        DeliveryAddress = customer.Address,
                        Note = "Cho nhiều muối ớt xanh.",
                        SubTotal = d1.Price * 2 + d2.Price,
                        ShippingFee = 0,
                        DiscountAmount = 88000,
                        TotalAmount = d1.Price * 2 + d2.Price - 88000,
                        PaymentMethod = PaymentMethod.BankTransfer,
                        PaymentStatus = PaymentStatus.Paid,
                        Status = OrderStatus.Completed,
                        CreatedAt = now.AddDays(-2),
                        OrderItems = new List<OrderItem>
                        {
                            new() { DishId = d1.Id, DishName = d1.Name, DishImageUrl = d1.ImageUrl, UnitPrice = d1.Price, Quantity = 2, LineTotal = d1.Price * 2 },
                            new() { DishId = d2.Id, DishName = d2.Name, DishImageUrl = d2.ImageUrl, UnitPrice = d2.Price, Quantity = 1, LineTotal = d2.Price }
                        }
                    },
                    new()
                    {
                        OrderCode = $"BTB-ORD-{now.AddDays(-1):yyyyMMdd}-0002",
                        UserId = customer.Id,
                        CustomerName = customer.FullName,
                        PhoneNumber = customer.PhoneNumber ?? "0909888777",
                        Email = customer.Email,
                        OrderType = OrderType.Pickup,
                        DeliveryAddress = null,
                        Note = "Đến lấy lúc 19:00.",
                        SubTotal = d3.Price * 2,
                        ShippingFee = 0,
                        DiscountAmount = 0,
                        TotalAmount = d3.Price * 2,
                        PaymentMethod = PaymentMethod.PayAtRestaurant,
                        PaymentStatus = PaymentStatus.Paid,
                        Status = OrderStatus.Completed,
                        CreatedAt = now.AddDays(-1),
                        OrderItems = new List<OrderItem>
                        {
                            new() { DishId = d3.Id, DishName = d3.Name, DishImageUrl = d3.ImageUrl, UnitPrice = d3.Price, Quantity = 2, LineTotal = d3.Price * 2 }
                        }
                    },
                    new()
                    {
                        OrderCode = $"BTB-ORD-{now:yyyyMMdd}-0003",
                        UserId = null,
                        CustomerName = "Phạm Thị Lan Anh",
                        PhoneNumber = "0912345678",
                        Email = "lananh.pham@example.com",
                        OrderType = OrderType.Delivery,
                        DeliveryAddress = "88 Pasteur, Quận 1, TP.HCM",
                        SubTotal = d1.Price + d4.Price,
                        ShippingFee = 30000,
                        DiscountAmount = 0,
                        TotalAmount = d1.Price + d4.Price + 30000,
                        PaymentMethod = PaymentMethod.CashOnDelivery,
                        PaymentStatus = PaymentStatus.Unpaid,
                        Status = OrderStatus.Confirmed,
                        CreatedAt = now.AddHours(-2),
                        OrderItems = new List<OrderItem>
                        {
                            new() { DishId = d1.Id, DishName = d1.Name, DishImageUrl = d1.ImageUrl, UnitPrice = d1.Price, Quantity = 1, LineTotal = d1.Price },
                            new() { DishId = d4.Id, DishName = d4.Name, DishImageUrl = d4.ImageUrl, UnitPrice = d4.Price, Quantity = 1, LineTotal = d4.Price }
                        }
                    },
                    new()
                    {
                        OrderCode = $"BTB-ORD-{now:yyyyMMdd}-0004",
                        UserId = customer.Id,
                        CustomerName = customer.FullName,
                        PhoneNumber = customer.PhoneNumber ?? "0909888777",
                        Email = customer.Email,
                        OrderType = OrderType.Delivery,
                        DeliveryAddress = customer.Address,
                        Note = "Giao trong giờ tối.",
                        SubTotal = d2.Price * 2,
                        ShippingFee = 30000,
                        DiscountAmount = 0,
                        TotalAmount = d2.Price * 2 + 30000,
                        PaymentMethod = PaymentMethod.CashOnDelivery,
                        PaymentStatus = PaymentStatus.Unpaid,
                        Status = OrderStatus.Pending,
                        CreatedAt = now.AddMinutes(-30),
                        OrderItems = new List<OrderItem>
                        {
                            new() { DishId = d2.Id, DishName = d2.Name, DishImageUrl = d2.ImageUrl, UnitPrice = d2.Price, Quantity = 2, LineTotal = d2.Price * 2 }
                        }
                    }
                };

                await context.Orders.AddRangeAsync(orders);
                await context.SaveChangesAsync();
            }
        }

        if (!await context.Reservations.AnyAsync())
        {
            var today = VnTime.Today;
            var table1 = await context.DiningTables.FirstOrDefaultAsync(t => t.TableCode == "T01");
            var tableVip = await context.DiningTables.FirstOrDefaultAsync(t => t.TableCode == "VIP01");

            var reservations = new List<Reservation>
            {
                new()
                {
                    ReservationCode = $"BTB-{today:yyyyMMdd}-1001",
                    UserId = customer.Id,
                    DiningTableId = table1?.Id,
                    CustomerName = customer.FullName,
                    PhoneNumber = customer.PhoneNumber ?? "0909888777",
                    Email = customer.Email,
                    ReservationDate = today,
                    ReservationTime = new TimeOnly(18, 30),
                    GuestCount = 4,
                    PreferredZone = TableZone.Indoor,
                    SpecialRequests = "Bàn gần khu vực thoáng, có ghế trẻ em.",
                    Status = ReservationStatus.Confirmed,
                    CreatedAt = now.AddHours(-5)
                },
                new()
                {
                    ReservationCode = $"BTB-{today:yyyyMMdd}-1002",
                    UserId = null,
                    CustomerName = "Vũ Đức Anh",
                    PhoneNumber = "0938112233",
                    Email = "ducanh@example.com",
                    ReservationDate = today,
                    ReservationTime = new TimeOnly(19, 30),
                    GuestCount = 6,
                    PreferredZone = TableZone.Garden,
                    SpecialRequests = "Tiệc sinh nhật nhỏ.",
                    Status = ReservationStatus.Pending,
                    CreatedAt = now.AddHours(-2)
                },
                new()
                {
                    ReservationCode = $"BTB-{today.AddDays(1):yyyyMMdd}-1003",
                    UserId = null,
                    DiningTableId = tableVip?.Id,
                    CustomerName = "Công ty TNHH Kiến Việt",
                    PhoneNumber = "0988776655",
                    Email = "booking@kienviet.vn",
                    ReservationDate = today.AddDays(1),
                    ReservationTime = new TimeOnly(19, 0),
                    GuestCount = 10,
                    PreferredZone = TableZone.VipRoom,
                    SpecialRequests = "Chuẩn bị sẵn Combo Đại Tiệc và xuất hóa đơn VAT.",
                    Status = ReservationStatus.Confirmed,
                    CreatedAt = now.AddHours(-1)
                },
                new()
                {
                    ReservationCode = $"BTB-{today.AddDays(1):yyyyMMdd}-1004",
                    UserId = customer.Id,
                    CustomerName = customer.FullName,
                    PhoneNumber = customer.PhoneNumber ?? "0909888777",
                    Email = customer.Email,
                    ReservationDate = today.AddDays(1),
                    ReservationTime = new TimeOnly(12, 0),
                    GuestCount = 2,
                    PreferredZone = TableZone.Indoor,
                    Status = ReservationStatus.Pending,
                    CreatedAt = now.AddMinutes(-20)
                }
            };

            await context.Reservations.AddRangeAsync(reservations);
            await context.SaveChangesAsync();
        }
    }
}
