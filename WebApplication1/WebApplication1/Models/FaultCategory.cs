using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("fault_categories")]
    public class FaultCategory
    {
        [Key]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Column("category_name")]
        [Required]
        [MaxLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Fault> Faults { get; set; } = new List<Fault>();
    }
}
