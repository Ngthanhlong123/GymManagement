using GymManagement.Data;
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
    public class CaLamViecController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CaLamViecController(AppDbContext db)
        {   
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var calams = await _db.CaLamViecs.ToListAsync();
            return Ok(calams);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            var calam = await _db.CaLamViecs.FindAsync(id);
            return Ok(calam);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetShiftPaged(int page)
        {
            int pageSize = 7;

            if(page <= 0) page = 1;

            var totalItems = await _db.CaLamViecs
                .Where(x => x.TrangThai == "HOAT_DONG")
                .CountAsync();

            var shifts = await _db.CaLamViecs
                .Where(x => x.TrangThai == "HOAT_DONG")
                .OrderBy(x => x.IdCa)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                Data = shifts,
                page = page,
                pageSize = pageSize,
                totalItems = totalItems,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        [HttpGet("list-deactivate")]
        public async Task<IActionResult> GetAllDeactivate(int page)
        {

            int pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.CaLamViecs
                .Where(t => t.TrangThai == "NGUNG_HOAT_DONG")
                .CountAsync();

            var clvs = await _db.CaLamViecs
                .OrderBy(t => t.IdCa)
                .Where(t => t.TrangThai == "NGUNG_HOAT_DONG")
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = clvs,
                page = page,
                pageSize = pageSize,
                totalItems = totalItems,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CaLamViec clv)
        {
            _db.CaLamViecs.Add(clv);
            await _db.SaveChangesAsync();
            return Ok(clv);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,  CaLamViec clv)
        {
            var clvFind = await _db.CaLamViecs.FindAsync(id);
            if (clvFind == null) return NotFound("Không tìm thấy");

            clvFind.TenCa = clv.TenCa;
            clvFind.GioBatDau = clv.GioBatDau;
            clvFind.GioKetThuc = clv.GioKetThuc;

            await _db.SaveChangesAsync();
            return Ok(clvFind);
        }

        //Xóa mềm
        [HttpPatch("{id}")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var clv = await _db.CaLamViecs.FindAsync(id);
            if (clv == null)
                return NotFound("Không tìm thấy gói tập");
            clv.TrangThai = "NGUNG_HOAT_DONG";
            await _db.SaveChangesAsync();
            return NoContent();
        }

        //Restore
        [HttpPatch("restore/{id}")]
        public async Task<IActionResult> restore(int id)
        {
            var clv = await _db.CaLamViecs.FindAsync(id);
            if (clv == null) return NotFound();
            clv.TrangThai = "HOAT_DONG";
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
