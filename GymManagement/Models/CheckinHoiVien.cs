using System;
using System.Collections.Generic;

namespace GymManagement.Models;

public partial class CheckinHoiVien
{
    public int IdCheckin { get; set; }

    public int IdHoiVien { get; set; }

    public DateTime? ThoiGianCheckin { get; set; }

    public string? GhiChu { get; set; }

    public virtual HoiVien IdHoiVienNavigation { get; set; } = null!;
}
