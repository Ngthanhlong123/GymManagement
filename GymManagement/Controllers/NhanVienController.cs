using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        private readonly AppDbContext _db;

        public NhanVienController(AppDbContext db)
        {
            _db = db;
        }

        //Lấy toàn bộ
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var staffs = await _db.NhanViens.ToListAsync();
            return Ok(staffs);
        }

        //Lấy theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await _db.NhanViens.FindAsync(id);
            return Ok(staff);
        }

        //Lấy theo trang
        [HttpGet("paged")]
        public async Task<IActionResult> GetStaffsPaged(int page)
        {
            int pageSize = 7;

            if(page <= 0) page = 1;

            //Tổng bản ghi
            var totalItems = await _db.NhanViens.CountAsync();

            var staffs = await _db.NhanViens
                .OrderBy(x => x.IdNhanVien)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = staffs,
                page = page,
                pageSize = pageSize,
                totalItems = totalItems,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NhanVien nv)
        {
            var nvFind = await _db.NhanViens.FindAsync(id);
            if(nvFind == null) return NotFound("Không tìm thấy");

            nvFind.HoTen = nv.HoTen;
            nvFind.SoDienThoai = nv.SoDienThoai;
            nvFind.Email = nv.Email;
            nvFind.ChucVu = nv.ChucVu;
            nvFind.NgaySinh = nv.NgaySinh;
            nvFind.GioiTinh = nv.GioiTinh;

            await _db.SaveChangesAsync();

            return Ok(nvFind);
        }

    }
}
