using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Core.Entities;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class SemestersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public SemestersController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Semesters.OrderByDescending(s => s.StartDate).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Semester semester)
        {
            _db.Semesters.Add(semester);
            await _db.SaveChangesAsync();
            return Ok(semester);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Semester dto)
        {
            var sem = await _db.Semesters.FindAsync(id);
            if (sem == null) return NotFound();

            sem.Name = dto.Name;
            sem.StartDate = dto.StartDate;
            sem.EndDate = dto.EndDate;

            await _db.SaveChangesAsync();
            return Ok(sem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sem = await _db.Semesters.FindAsync(id);
            if (sem == null) return NotFound();

            _db.Semesters.Remove(sem);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
