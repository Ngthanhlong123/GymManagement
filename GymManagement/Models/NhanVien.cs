using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GymManagement.Models;

public partial class NhanVien
{
    public int IdNhanVien { get; set; }

    public string HoTen { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public string? ChucVu { get; set; }

    public int IdNguoiDung { get; set; }

    public string? TrangThai { get; set; }

    public string? GioiTinh { get; set; }

    public DateTime? NgaySinh { get; set; }

    [JsonIgnore]
    public virtual ICollection<ChamCongNhanVien> ChamCongNhanViens { get; set; } = new List<ChamCongNhanVien>();

    [JsonIgnore]
    public virtual NguoiDung?    IdNguoiDungNavigation { get; set; }
}
