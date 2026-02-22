using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("faults")]
    public class Fault
    {
        [Key]
        [Column("fault_id")]
        public int FaultId { get; set; }

        [Column("student_id")]
        public int StudentId { get; set; }

        [Column("category_id")]
        public int CategoryId { get; set; }

        [Column("description")]
        [MaxLength(500)]
        public string? Description { get; set; }

        [Column("status")]
        [MaxLength(20)]
        public string Status { get; set; } = "beklemede";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("resolved_at")]
        public DateTime? ResolvedAt { get; set; }

        // Navigation properties
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        [ForeignKey("CategoryId")]
        public FaultCategory? FaultCategory { get; set; }
    }
}
