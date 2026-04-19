using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using DocumentProcessor.Data;
using DocumentProcessor.Models;
using DocumentProcessor.Services;

namespace DocumentProcessor.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentController : ControllerBase
    {
        private readonly BlobService _blob;
        private readonly AIExtractionService _ai;
        private readonly AppDbContext _db;

        public DocumentController(BlobService blob, AIExtractionService ai, AppDbContext db)
        {
            _blob = blob;
            _ai = ai;
            _db = db;
        }

        // POST: api/documents/upload
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            // 1. Upload file to Azure Blob
            var url = await _blob.UploadAsync(file);

            // 2. Send URL to AI for extraction
            var json = await _ai.ExtractAsync(url);

            // 3. Parse AI response
            var data = JsonSerializer.Deserialize<JsonElement>(json);

            // 4. Save to database
            var doc = new Document
            {
                FileName = file.FileName,
                BlobUrl = url,
                VendorName = data.GetProperty("vendor").GetString(),
                Date = data.GetProperty("date").GetString(),
                TotalAmount = data.GetProperty("total").GetDecimal(),
                UploadedAt = DateTime.UtcNow
            };

            _db.Documents.Add(doc);
            await _db.SaveChangesAsync();

            return Ok(doc);
        }

        // GET: api/documents
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var documents = await _db.Documents.ToListAsync();
            return Ok(documents);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var doc = await _db.Documents.FindAsync(id);
            if (doc == null) return NotFound();
            _db.Documents.Remove(doc);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}