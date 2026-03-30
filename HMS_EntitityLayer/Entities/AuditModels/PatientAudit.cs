using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HMS_EntityLayer.Entities.AuditModels
{
    public class PatientAudit
    {
        [Key]
        public int PatientAuditId { get; set; }

        [Required(ErrorMessage = "PatientId is required.")]
        public Guid PatientId { get; set; }

        [Required(ErrorMessage = "Operation is required.")]
        [DisplayName("Operation")]
        [MaxLength(50, ErrorMessage = "Operation cannot exceed 50 characters.")]
        [RegularExpression("^(Create|Update|Delete)$",
            ErrorMessage = "Operation must be Create, Update, or Delete.")]
        public string Operation { get; set; } = string.Empty;

        [Required(ErrorMessage = "ModifiedBy is required.")]
        [DisplayName("Modified By")]
        public Guid ModifiedBy { get; set; } = Guid.Empty;

        [Required(ErrorMessage = "ModifiedAt is required.")]
        [DisplayName("Modified At")]
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
