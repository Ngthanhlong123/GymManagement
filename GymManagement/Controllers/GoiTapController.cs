using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("api/[controller]")]
    [ApiController]
    public class GoiTapController : ControllerBase
    {
        private readonly AppDbContext _db;

        public GoiTapController(AppDbContext db) { 
            _db = db;
        }

        // Lấy tất cả
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var goitaps =await _db.GoiTaps
                .Where(t => t.TrangThai == true)
                .ToListAsync();
            return Ok(goitaps);
        }

        

        // Lấy theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var goitap = await _db.GoiTaps.FindAsync(id);
            return Ok(goitap); 
        }

        //Lấy các gói tập không bị vô hiệu hóa theo trang
        [HttpGet("Paged")]
        public async Task<IActionResult> GetPackagePaged(int page)
        {
            int pageSize = 7;

            if(page <= 0) page = 1;

            var totalItems = await _db.GoiTaps
                .Where(t => t.TrangThai == true)
                .CountAsync();

            var package = await _db.GoiTaps
                .Where(x => x.TrangThai == true)
                .OrderBy(x => x.IdGoiTap)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = package,
                pageSize = pageSize,
                page = page,
                totalItems = totalItems,
                totalPages = (int)Math.Ceiling((double) totalItems / pageSize)
            });
        }

        // Lấy tất cả các gói đã bị vô hiệu hóa
        [HttpGet("list-deactivate")]
        public async Task<IActionResult> GetAllDeactivate(int page)
        {

            int pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.GoiTaps
                .Where(t => t.TrangThai == false)
                .CountAsync();

            var goitaps = await _db.GoiTaps
                .OrderBy(t => t.IdGoiTap)
                .Where(t => t.TrangThai == false)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = goitaps,
                page = page,
                pageSize = pageSize,
                totalItems = totalItems,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        //Thêm
        [HttpPost]
        public async Task<IActionResult> create(GoiTap gt)
        {

            gt.TrangThai = true;

            _db.GoiTaps.Add(gt);
            await _db.SaveChangesAsync();
            return Ok(gt);
        }

        //Sửa
        [HttpPut("{id}")]
        public async Task<IActionResult> edit(int id, [FromBody] GoiTap data)
        {
            if (data == null)
                return BadRequest();

            var gt = await _db.GoiTaps.FindAsync(id);
            if(gt == null)
                return NotFound("Không tìm thấy gói tập");

            gt.TenGoi = data.TenGoi;
            gt.LoaiGoi = data.LoaiGoi;
            gt.ThoiHanNgay = data.ThoiHanNgay;
            gt.GiaTien = data.GiaTien;
            gt.MoTa = data.MoTa;

            //Giữ nguyên ko cho sửa
            gt.TrangThai = gt.TrangThai;
            
            await _db.SaveChangesAsync();
            return Ok(gt);
        }

        //Xóa
        [HttpPatch("{id}")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var gt = await _db.GoiTaps.FindAsync(id);
            if (gt == null)
                return NotFound("Không tìm thấy gói tập");
            gt.TrangThai = false;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        //Restore
        [HttpPatch("restore/{id}")]
        public async Task<IActionResult> restore (int id)
        {
            var gt = await _db.GoiTaps.FindAsync(id);
            if (gt == null) return NotFound();
            gt.TrangThai = true;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
