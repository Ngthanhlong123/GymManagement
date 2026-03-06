using System;
using System.Collections.Generic;

namespace GymManagement.Models;

public partial class HoiVien
{
    public int IdHoiVien { get; set; }

    public string? HoTen { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public int IdNguoiDung { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<CheckinHoiVien> CheckinHoiViens { get; set; } = new List<CheckinHoiVien>();

    public virtual ICollection<HoiVienGoiTap> HoiVienGoiTaps { get; set; } = new List<HoiVienGoiTap>();

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;

    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
}
