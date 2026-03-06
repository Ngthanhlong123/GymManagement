using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GymManagement.Models;

public partial class NguoiDung
{
    public int IdNguoiDung { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string VaiTro { get; set; } = null!;

    public string? TrangThai { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NhaCungCap { get; set; }

    public string? GoogleId { get; set; }

    [JsonIgnore]
    public virtual HoiVien? HoiVien { get; set; }

    public virtual NhanVien? NhanVien { get; set; }
}
