using System;
using System.Collections.Generic;

namespace GymManagement.Models;

public partial class HoiVienGoiTap
{
    public int IdHvgt { get; set; }

    public int IdHoiVien { get; set; }

    public int IdGoiTap { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public int SoBuoiDaTap { get; set; } = 0;

    public string TrangThai { get; set; } = "DANG_HOAT_DONG";
    //DANG_HOAT_DONG || HET_HAN || TAM_NGUNG

    public virtual GoiTap IdGoiTapNavigation { get; set; } = null!;

    public virtual HoiVien IdHoiVienNavigation { get; set; } = null!;

    
    public virtual ICollection<LichTap>? LichTaps { get; set; }
}
