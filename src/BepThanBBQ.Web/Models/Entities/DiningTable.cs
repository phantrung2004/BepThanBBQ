using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.Entities;

/// <summary>
/// Bàn ăn trong nhà hàng (trong nhà, sân vườn, phòng VIP).
/// </summary>
public class DiningTable
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string TableCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string TableName { get; set; } = string.Empty;

    public TableZone Zone { get; set; } = TableZone.Indoor;

    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(250)]
    public string? Notes { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
