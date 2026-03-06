using System;
using System.Collections.Generic;

namespace GymManagement.Models;

public partial class ChamCongNhanVien
{
    public int IdChamCong { get; set; }

    public int IdNhanVien { get; set; }

    public DateOnly NgayLam { get; set; }

    public DateTime? ThoiGianVao { get; set; }

    public DateTime? ThoiGianRa { get; set; }

    public double? TongGioLam { get; set; }

    public virtual NhanVien IdNhanVienNavigation { get; set; } = null!;
}
