using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GymManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoiVienController : ControllerBase
    {
        private readonly AppDbContext _db;
        
        public HoiVienController(AppDbContext db)
        {
            _db = db;
        }

        // POST api/members
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(HoiVien member)
        {
            _db.HoiViens.Add(member);
            await _db.SaveChangesAsync();
            return Ok(member);
        }

        // GET api/members
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _db.HoiViens.ToListAsync();
            return Ok(members);
        }

        // GET: api/members/1
        [Authorize(Roles = "ADMIN,HOIVIEN")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            // Tìm hội viên theo Id
            var member = await _db.HoiViens.FindAsync(id);

            if (member == null)
                return NotFound("Không tìm thấy hội viên");

            // Nếu có trả dữ liệu
            return Ok(member);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet("paged")]
        public async Task<IActionResult> GetMembersPaged([FromQuery] int page = 1)
        {
            try
            {
                int pageSize = 7;
                if (page < 1) page = 1;

                var totalItems = await _db.HoiViens.CountAsync();

                var members = await _db.HoiViens
                    .OrderBy(x => x.IdHoiVien)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = members,
                    page,
                    pageSize,
                    totalItems,
                    totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "ADMIN,HOIVIEN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, HoiVien updatedMember)
        {
            // Tìm hội viên cũ
            var member = await _db.HoiViens.FindAsync(id);

            // Không tồn tại báo lỗi
            if (member == null)
                return NotFound("Không tìm thấy hội viên");

            // Lấy UserId từ token JWT
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Nếu là HOIVIEN thì chỉ được sửa chính mình
            if (User.IsInRole("HOIVIEN") && member.IdHoiVien.ToString() != userId)
            {
                return Forbid("Bạn chỉ được sửa thông tin của mình");
            }

            // Cập nhật dữ liệu
            member.HoTen = updatedMember.HoTen;
            member.NgaySinh = updatedMember.NgaySinh;
            member.GioiTinh = updatedMember.GioiTinh;
            member.SoDienThoai = updatedMember.SoDienThoai;
            member.Email = updatedMember.Email;
            member.TrangThai = updatedMember.TrangThai;

            // Lưu thay đổi
            await _db.SaveChangesAsync();

            // Trả kết quả
            return Ok(member);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPatch("deactive/{id}")]
        public async Task<IActionResult> Deactive(int id)
        {
            // Tìm hội viên
            var member = await _db.HoiViens.FindAsync(id);

            // Không tồn tại báo lỗi
            if (member == null)
                return NotFound("Không tìm thấy hội viên");

            // Xoá hội viên
            member.TrangThai = "NGUNG_HOAT_DONG";

            // Lưu thay đổi
            await _db.SaveChangesAsync();

            // Trả thông báo thành công
            return Ok("Đã khóa hội viên");
        }


        [Authorize(Roles = "ADMIN")]
        [HttpPatch("restore/{id}")]
        public async Task<IActionResult> Restore(int id)
        {
            // Tìm hội viên
            var member = await _db.HoiViens.FindAsync(id);

            // Không tồn tại báo lỗi
            if (member == null)
                return NotFound("Không tìm thấy hội viên");

            // Xoá hội viên
            member.TrangThai = "HOAT_DONG";

            // Lưu thay đổi
            await _db.SaveChangesAsync();

            // Trả thông báo thành công
            return Ok("Đã mở khóa hội viên");
        }

    }
}
