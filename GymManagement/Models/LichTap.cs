using System.Text.Json.Serialization;

namespace GymManagement.Models
{
    public class LichTap
    {
        public int idLichTap {  get; set; }
        public int idHoiVien { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc {  get; set; }
        public string? GhiChu {  get; set; }
        public string? TrangThai {  get; set; }

        [JsonIgnore]
        public virtual HoiVienGoiTap? HoiVienGoiTap { get; set; }
    }
}
