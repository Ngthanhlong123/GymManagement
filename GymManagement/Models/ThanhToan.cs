using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GymManagement.Models;

public partial class ThanhToan
{
    public int IdThanhToan { get; set; }

    public int IdHoiVien { get; set; } 
    public int IdGoiTap { get; set; }

    public decimal SoTien { get; set; }

    public string TrangThai { get; set; } = "Pending";
    //Pending || Paid || Failed

    public DateTime NgayTao { get; set; } = DateTime.UtcNow;

    public DateTime? NgayThanhToan { get; set; }

    public string PhuongThuc { get; set; } = "VNPAY";

    public string? GhiChu { get; set; }

    [JsonIgnore]
    public virtual HoiVien IdHoiVienNavigation { get; set; } = null!;

    [JsonIgnore]
    public virtual GoiTap IdGoiTapNavigation { get; set; } = null!;
}
