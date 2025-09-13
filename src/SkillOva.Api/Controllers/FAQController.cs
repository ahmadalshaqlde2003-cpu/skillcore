using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Core.Entities;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FAQController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public FAQController(ApplicationDbContext db) => _db = db;

        // ✅ عرض كل الأسئلة (مفتوح للطلاب)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var faqs = await _db.FAQs.OrderByDescending(f => f.CreatedAt).ToListAsync();
            return Ok(faqs);
        }

        // ✅ إضافة سؤال (لـ الإدمن)
        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] FAQ faq)
        {
            faq.CreatedAt = DateTime.UtcNow;
            _db.FAQs.Add(faq);
            await _db.SaveChangesAsync();
            return Ok(faq);
        }

        // ✅ تعديل سؤال (لـ الإدمن)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] FAQ dto)
        {
            var faq = await _db.FAQs.FindAsync(id);
            if (faq == null) return NotFound();

            faq.Question = dto.Question;
            faq.Answer = dto.Answer;
            await _db.SaveChangesAsync();

            return Ok(faq);
        }

        // ✅ حذف سؤال (لـ الإدمن)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var faq = await _db.FAQs.FindAsync(id);
            if (faq == null) return NotFound();

            _db.FAQs.Remove(faq);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
