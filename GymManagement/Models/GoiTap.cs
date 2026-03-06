using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GymManagement.Models;

public partial class GoiTap
{
    public int IdGoiTap { get; set; }

    public string TenGoi { get; set; } = null!;

    public string LoaiGoi { get; set; } = null!;

    public int ThoiHanNgay { get; set; }

    public decimal GiaTien { get; set; }

    public string? MoTa { get; set; }

    public bool TrangThai { get; set; }


    [JsonIgnore]
    public virtual ICollection<HoiVienGoiTap> HoiVienGoiTaps { get; set; } = new List<HoiVienGoiTap>();

    [JsonIgnore]
    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
}
