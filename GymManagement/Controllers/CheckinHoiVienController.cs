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
    public class CheckinHoiVienController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CheckinHoiVienController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            var checkins = await _db.CheckinHoiViens.ToListAsync();
            return Ok(checkins);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            var checkin = await _db.CheckinHoiViens.FindAsync(id);
            return Ok(checkin);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetCheckinsPaged(int page)
        {
            int pageSize = 7;

            if (page <= 0) page = 1;

            var totalItems = await _db.CheckinHoiViens.CountAsync();

            var shifts = await _db.CheckinHoiViens
                .OrderBy(x => x.IdCheckin)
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
