using System.ComponentModel.DataAnnotations;

namespace MortgAI.Core.Entities
{
    public class Document
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;
        
        [MaxLength(255)]
        public string NativePath { get; set; } = string.Empty;
        
        public string? ExtractedText { get; set; }
        
        [MaxLength(50)]
        public string DocumentType { get; set; } = "Unknown";
        
        [MaxLength(20)]
        public string Version { get; set; } = "1.0";
        
        public int PageCount { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ProcessedAt { get; set; }
        
        public string Status { get; set; } = "Pending";

        public virtual ICollection<ExtractedField> Fields { get; set; } = new List<ExtractedField>();
        public virtual ICollection<RuleResult> RuleResults { get; set; } = new List<RuleResult>();
        public virtual ICollection<ProcessingLog> Logs { get; set; } = new List<ProcessingLog>();
    }
}
