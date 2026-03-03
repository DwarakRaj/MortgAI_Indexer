using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MortgAI.Core.Entities
{
    public class ExtractedField
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [ForeignKey("Document")]
        public Guid DocumentId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Key { get; set; } = string.Empty;
        
        public string? Value { get; set; }
        
        public string? DataType { get; set; }
        
        public virtual Document Document { get; set; } = null!;
    }

    public class RuleResult
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [ForeignKey("Document")]
        public Guid DocumentId { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string RuleName { get; set; } = string.Empty;
        
        public bool IsPassed { get; set; }
        
        public string Message { get; set; } = string.Empty;
        
        public virtual Document Document { get; set; } = null!;
    }

    public class ProcessingLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [ForeignKey("Document")]
        public Guid DocumentId { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        public string Level { get; set; } = "Information";
        
        public string Message { get; set; } = string.Empty;
        
        public virtual Document Document { get; set; } = null!;
    }
}
