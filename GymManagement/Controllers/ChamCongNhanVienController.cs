using GymManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("api/[controller]")]
    [ApiController]
    public class ChamCongNhanVienController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ChamCongNhanVienController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var ccnv = await _db.ChamCongNhanViens.ToListAsync();
            return Ok(ccnv);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            var ccnv = await _db.ChamCongNhanViens.FindAsync(id);
            return Ok(ccnv);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetCCNVPaged(int page)
        {
            int pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.ChamCongNhanViens.CountAsync();

            var shifts = await _db.ChamCongNhanViens
                .OrderBy(x => x.IdChamCong)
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
    }
}
