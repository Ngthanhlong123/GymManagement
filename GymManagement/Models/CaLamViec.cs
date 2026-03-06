using System;
using System.Collections.Generic;

namespace GymManagement.Models;

public partial class CaLamViec
{
    public int IdCa { get; set; }

    public string? TenCa { get; set; }

    public TimeOnly? GioBatDau { get; set; }

    public TimeOnly? GioKetThuc { get; set; }

    public string? TrangThai { get; set; }
}
