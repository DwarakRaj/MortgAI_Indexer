using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MortgAI.Core.Entities;
using MortgAI.Core.Interfaces;
using MortgAI.Infrastructure.Data;
using System.IO;

namespace MortgAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly MortgAIDbContext _context;
        private readonly IOCREngine _ocr;
        private readonly IClassificationEngine _classifier;
        private readonly IExtractionEngine _extractor;
        private readonly IRuleEngine _rules;
        private readonly IExportEngine _export;
        private readonly ILogger<DocumentsController> _logger;

        public DocumentsController(
            MortgAIDbContext context,
            IOCREngine ocr,
            IClassificationEngine classifier,
            IExtractionEngine extractor,
            IRuleEngine rules,
            IExportEngine export,
            ILogger<DocumentsController> logger)
        {
            _context = context;
            _ocr = ocr;
            _classifier = classifier;
            _extractor = extractor;
            _rules = rules;
            _export = export;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");
            if (Path.GetExtension(file.FileName).ToLower() != ".pdf") return BadRequest("Only PDF files are allowed.");

            _logger.LogInformation("Uploading {FileName}", file.FileName);

            var storageDir = Path.Combine(Directory.GetCurrentDirectory(), "AppData", "Documents");
            if (!Directory.Exists(storageDir)) Directory.CreateDirectory(storageDir);

            var docId = Guid.NewGuid();
            var docFolder = Path.Combine(storageDir, docId.ToString());
            Directory.CreateDirectory(docFolder);
            var filePath = Path.Combine(docFolder, "original.pdf");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var doc = new Document
            {
                Id = docId,
                FileName = file.FileName,
                NativePath = filePath,
                Status = "Processing"
            };

            _context.Documents.Add(doc);
            await _context.SaveChangesAsync();

            // Background Processing (Inline for MVP simplicity, or use Hangfire)
            _ = Task.Run(async () => await ProcessDocument(doc.Id));

            return Ok(new { DocumentId = doc.Id, Message = "Upload successful. Processing started." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Documents.OrderByDescending(d => d.UploadedAt).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var doc = await _context.Documents
                .Include(d => d.Fields)
                .Include(d => d.RuleResults)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null) return NotFound();
            return Ok(doc);
        }

        [HttpGet("{id}/export/excel")]
        public async Task<IActionResult> ExportExcel(Guid id)
        {
            var doc = await _context.Documents
                .Include(d => d.Fields)
                .Include(d => d.RuleResults)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null) return NotFound();
            var content = _export.GenerateExcel(doc);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MortgAI_Summary_{doc.Id}.xlsx");
        }

        [HttpGet("{id}/export/word")]
        public async Task<IActionResult> ExportWord(Guid id)
        {
             var doc = await _context.Documents
                .Include(d => d.Fields)
                .Include(d => d.RuleResults)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null) return NotFound();
            var content = _export.GenerateWord(doc);
            return File(content, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"MortgAI_Summary_{doc.Id}.docx");
        }

        private async Task ProcessDocument(Guid id)
        {
            using var scope = HttpContext.RequestServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MortgAIDbContext>();
            var doc = await context.Documents.FindAsync(id);
            if (doc == null) return;

            try 
            {
                doc.PageCount = _classifier.GetPageCount(doc.NativePath);
                doc.ExtractedText = await _ocr.ExtractTextAsync(doc.NativePath);
                doc.DocumentType = _classifier.GetDocType(doc.ExtractedText);
                doc.Version = _classifier.GetVersion(doc.ExtractedText);
                
                var fields = _extractor.ExtractFields(doc.DocumentType, doc.ExtractedText);
                
                if (doc.DocumentType == "Bank Statement")
                {
                    var (total, monthly) = _extractor.CalculateIncome(doc.ExtractedText);
                    fields.Add(new ExtractedField { Key = "TotalDeposits", Value = total.ToString("C"), DataType = "Currency" });
                    fields.Add(new ExtractedField { Key = "MonthlyAverage", Value = monthly.ToString("C"), DataType = "Currency" });
                }

                doc.Fields = fields;
                doc.RuleResults = _rules.ValidateRules(doc.DocumentType, fields);
                doc.Status = "Completed";
                doc.ProcessedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process document {DocId}", id);
                doc.Status = "Failed";
            }
            
            await context.SaveChangesAsync();
        }
    }
}
