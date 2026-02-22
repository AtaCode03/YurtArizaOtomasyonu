using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("cleaners")]
    public class Cleaner
    {
        [Key]
        [Column("cleaner_id")]
        public int CleanerId { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("first_name")]
        [MaxLength(50)]
        public string? FirstName { get; set; }

        [Column("last_name")]
        [MaxLength(50)]
        public string? LastName { get; set; }

        [Column("phone")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Column("assigned_block_id")]
        public int? AssignedBlockId { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("AssignedBlockId")]
        public Block? AssignedBlock { get; set; }
    }
}
