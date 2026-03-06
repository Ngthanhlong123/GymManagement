using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HoiVienGoiTapController : ControllerBase
    {
        private readonly AppDbContext _db;

        public HoiVienGoiTapController(AppDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var hvgts = await _db.HoiVienGoiTaps.ToListAsync();
            return Ok(hvgts);
        }

        [Authorize(Roles = "ADMIN,HOI_VIEN")]
        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            var hvgt = await _db.HoiVienGoiTaps.FindAsync(id);
            return Ok(hvgt);
        }

        [Authorize(Roles = "ADMIM")]
        [HttpGet("paged")]
        public async Task<IActionResult> GetRenewalsPaged(int page)
        {
            int pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.HoiVienGoiTaps.CountAsync();

            var renewals = await _db.HoiVienGoiTaps
                .OrderBy(x => x.IdHvgt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                Data = renewals,
                page = page,
                pageSize = pageSize,
                totalItems = totalItems,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Create(int idHoiVien, int idGoiTap)
        {
            // 1️⃣ Kiểm tra hội viên tồn tại
            var hoiVien = await _db.HoiViens.FindAsync(idHoiVien);
            if (hoiVien == null)
                return NotFound("Không tìm thấy hội viên");

            // 2️⃣ Kiểm tra gói tập tồn tại
            var goiTap = await _db.GoiTaps.FindAsync(idGoiTap);
            if (goiTap == null)
                return NotFound("Không tìm thấy gói tập");

            // 3️⃣ Tính ngày bắt đầu và kết thúc
            var ngayBatDau = DateTime.Now;

            DateTime? ngayKetThuc = null;
            //if (goiTap.ThoiHanNgay != null && goiTap.ThoiHanNgay > 0)
            //{
            //    ngayKetThuc = ngayBatDau.AddDays(goiTap.ThoiHanNgay.Value);
            //}

            // 4️⃣ Tạo đăng ký mới
            var hvgt = new HoiVienGoiTap
            {
                IdHoiVien = idHoiVien,
                IdGoiTap = idGoiTap,
                NgayBatDau = DateOnly.FromDateTime(ngayBatDau),
                NgayKetThuc = ngayKetThuc.HasValue
                                ? DateOnly.FromDateTime(ngayKetThuc.Value)
                                : null,
                TrangThai = "DANG_HOAT_DONG"
            };

            _db.HoiVienGoiTaps.Add(hvgt);
            await _db.SaveChangesAsync();

            return Ok("Đăng ký gói thành công");
        }
    }
}
