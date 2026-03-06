using GymManagement.Data;
using GymManagement.DTOs;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    //[Authorize(Roles = "ADMIN")]
    [Route("api/[controller]")]
    [ApiController]
    public class NguoiDungController : ControllerBase
    {
        private readonly AppDbContext _db;

        public NguoiDungController(AppDbContext db) 
        { 
            _db = db;
        }

        //Lấy ds ng dùng
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _db.NguoiDungs.ToListAsync();
            return Ok(users);
        }

        //Lấy ng dùng theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _db.NguoiDungs
                .Include(x => x.NhanVien)
                .FirstOrDefaultAsync(x => x.IdNguoiDung == id);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            return Ok(user);
        }

        //Lấy theo trang (7 items)
        [HttpGet("paged")]
        public async Task<IActionResult> GetUserPaged(int page)
        {
            var pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.NguoiDungs
                .Where(x => x.TrangThai == "HOAT_DONG")
                .CountAsync();

            var users = await _db.NguoiDungs
                .Include (x => x.NhanVien)  
                .OrderBy(x => x.IdNguoiDung)
                .Where(x => x.TrangThai == "HOAT_DONG")
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = users,
                totalItems = totalItems,
                page = page,
                pageSize = pageSize,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        [HttpGet("list-deactivate")]
        public async Task<IActionResult> GetAllDeactive(int page)
        {
            var pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.NguoiDungs
                .Where(x => x.TrangThai == "NGUNG_HOAT_DONG")
                .CountAsync();

            var users = await _db.NguoiDungs
                .OrderBy(x => x.IdNguoiDung)
                .Where(x => x.TrangThai == "NGUNG_HOAT_DONG")
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = users,
                totalItems = totalItems,
                page = page,
                pageSize = pageSize,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        //Tạo ng dùng
        [HttpPost]
        public async Task<IActionResult> Create(NguoiDung nguoiDung)
        {
          
            // Gán giá trị mặc định
            nguoiDung.NgayTao = DateTime.Now;
            nguoiDung.TrangThai = "HOAT_DONG";
            nguoiDung.NhaCungCap = "LOCAL";

            if (nguoiDung.VaiTro == "ADMIN" || nguoiDung.VaiTro == "NHAN_VIEN" || nguoiDung.VaiTro == "PT")
            {
                if (nguoiDung.NhanVien == null)
                    return BadRequest("Thiếu thông tin nhân viên");

                nguoiDung.NhanVien.TrangThai = "TAM_NGHI";
            }

            _db.NguoiDungs.Add(nguoiDung);
            await _db.SaveChangesAsync();

            return Ok(nguoiDung);
        }

        //Cập nhật ng dùng
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, NguoiDung data)
        {
            var user = await _db.NguoiDungs.FindAsync(id);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            user.TenDangNhap = data.TenDangNhap;
            user.MatKhau = data.MatKhau;
            user.VaiTro = data.VaiTro;
            user.TrangThai = data.TrangThai;

            await _db.SaveChangesAsync();

            return Ok(user);
        }

        //Xóa ng dùng
        [HttpPatch("{id}")]
        public async Task<IActionResult> deactivate(int id)
        {
            var user = await _db.NguoiDungs.FindAsync(id);

            if (user == null)
                return NotFound("Không tìm thấy người dùng");

            //Không xoá cứng – chỉ khoá
            user.TrangThai = "NGUNG_HOAT_DONG";

            await _db.SaveChangesAsync();

            return Ok("Đã khoá người dùng");
        }

        [HttpPatch("restore/{id}")]
        public async Task<IActionResult> restore(int id)
        {
            var user = await _db.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();
            user.TrangThai = "HOAT_DONG";
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
