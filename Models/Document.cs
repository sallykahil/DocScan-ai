using Microsoft.AspNetCore.Mvc;

namespace DocumentProcessor.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string? FileName { get; set; }
        public string? BlobUrl { get; set; }
        public string? VendorName { get; set; }
        public string? Date { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}