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
    public class CashReceiptsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public CashReceiptsController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll(DateTime? from = null, DateTime? to = null)
        {
            var query = _db.CashReceipts.Include(r => r.User).Include(r => r.Course).AsQueryable();

            if (from.HasValue) query = query.Where(r => r.PaymentDate >= from.Value);
            if (to.HasValue) query = query.Where(r => r.PaymentDate <= to.Value);

            var data = await query.OrderByDescending(r => r.PaymentDate).ToListAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CashReceipt dto)
        {
            _db.CashReceipts.Add(dto);
            await _db.SaveChangesAsync();
            return Ok(dto);
        }
    }
}
