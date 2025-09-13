using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using System.Text;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using ClosedXML.Excel;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AuditLogsController(ApplicationDbContext db) => _db = db;

        // ✅ عرض السجلات مع Pagination
        [HttpGet]
        public async Task<IActionResult> GetLogs(int pageNumber = 1, int pageSize = 20)
        {
            var query = _db.AuditLogs.AsQueryable();

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new
                {
                    a.Id,
                    a.Action,
                    a.EntityName,
                    a.EntityId,
                    a.CreatedAt,
                    a.UserId,
                    a.UserName,
                    a.IPAddress,
                    a.Admin
                })
                .ToListAsync();

            return Ok(new { total, pageNumber, pageSize, items });
        }

        // ✅ تصدير CSV
        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportCsv()
        {
            var logs = await _db.AuditLogs.OrderByDescending(a => a.CreatedAt).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id,Action,EntityName,EntityId,CreatedAt,UserId,UserName,IPAddress,Admin");

            foreach (var log in logs)
            {
                sb.AppendLine($"{log.Id},{log.Action},{log.EntityName},{log.EntityId},{log.CreatedAt},{log.UserId},{log.UserName},{log.IPAddress},{log.Admin}");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", "AuditLogs.csv");
        }

        // ✅ تصدير PDF
        [HttpGet("export/pdf")]
        public async Task<IActionResult> ExportPdf()
        {
            var logs = await _db.AuditLogs.OrderByDescending(a => a.CreatedAt).ToListAsync();

            using var ms = new MemoryStream();
            using (var writer = new PdfWriter(ms))
            using (var pdf = new PdfDocument(writer))
            using (var doc = new Document(pdf))
            {
                var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                doc.Add(new Paragraph("📊 Audit Logs Report").SetFont(font).SetFontSize(14));

                foreach (var log in logs)
                {
                    doc.Add(new Paragraph(
                        $"{log.CreatedAt:yyyy-MM-dd HH:mm} | {log.Action} | {log.EntityName} | {log.EntityId} | {log.UserName} ({log.IPAddress}) | Admin: {log.Admin}"
                    ));
                }
            }

            return File(ms.ToArray(), "application/pdf", "AuditLogs.pdf");
        }

        // ✅ تصدير Excel (XLSX)
        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportExcel()
        {
            var logs = await _db.AuditLogs.OrderByDescending(a => a.CreatedAt).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("AuditLogs");

            // العناوين
            worksheet.Cell(1, 1).Value = "Id";
            worksheet.Cell(1, 2).Value = "Action";
            worksheet.Cell(1, 3).Value = "EntityName";
            worksheet.Cell(1, 4).Value = "EntityId";
            worksheet.Cell(1, 5).Value = "CreatedAt";
            worksheet.Cell(1, 6).Value = "UserId";
            worksheet.Cell(1, 7).Value = "UserName";
            worksheet.Cell(1, 8).Value = "IPAddress";
            worksheet.Cell(1, 9).Value = "Admin";

            int row = 2;
            foreach (var log in logs)
            {
                worksheet.Cell(row, 1).Value = log.Id;
                worksheet.Cell(row, 2).Value = log.Action;
                worksheet.Cell(row, 3).Value = log.EntityName;
                worksheet.Cell(row, 4).Value = log.EntityId;
                worksheet.Cell(row, 5).Value = log.CreatedAt;
                worksheet.Cell(row, 6).Value = log.UserId;
                worksheet.Cell(row, 7).Value = log.UserName;
                worksheet.Cell(row, 8).Value = log.IPAddress;
                worksheet.Cell(row, 9).Value = log.Admin;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AuditLogs.xlsx");
        }
    }
}
