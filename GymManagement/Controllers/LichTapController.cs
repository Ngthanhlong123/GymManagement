using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LichTapController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LichTapController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("dat-lich")]
        public async Task<IActionResult> DatLich([FromBody] LichTap lich)
        {
            if (lich.ThoiGianBatDau >= lich.ThoiGianKetThuc)
                return BadRequest("Thời gian không hợp lệ");

            var goiDangKy = await _context.HoiVienGoiTaps
                .FirstOrDefaultAsync(x => x.IdHvgt == lich.idHoiVien);

            if (goiDangKy == null)
                return NotFound("Không tìm thấy gói đăng ký");

            // Nếu có ngày kết thúc (gói theo tháng) thì mới kiểm tra hết hạn
            if (goiDangKy.NgayKetThuc.HasValue)
            {
                var ngayKetThuc = goiDangKy.NgayKetThuc.Value
                    .ToDateTime(TimeOnly.MaxValue);

                if (ngayKetThuc < lich.ThoiGianBatDau)
                    return BadRequest("Gói đã hết hạn");
            }


            // Kiểm tra trùng lịch
            var biTrung = await _context.LichTaps.AnyAsync(x =>
                x.idHoiVien == lich.idHoiVien &&
                x.TrangThai != "HUY" &&
                lich.ThoiGianBatDau < x.ThoiGianKetThuc &&
                lich.ThoiGianKetThuc > x.ThoiGianBatDau
            );

            if (biTrung)
                return BadRequest("Bị trùng lịch");

            lich.TrangThai = "DA_DAT";

            _context.LichTaps.Add(lich);
            await _context.SaveChangesAsync();

            return Ok("Đặt lịch thành công");
        }
    }
}
