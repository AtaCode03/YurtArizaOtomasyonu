using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("blocks")]
    public class Block
    {
        [Key]
        [Column("block_id")]
        public int BlockId { get; set; }

        [Column("block_name")]
        [Required]
        [MaxLength(20)]
        public string BlockName { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<Floor> Floors { get; set; } = new List<Floor>();
        public ICollection<Cleaner> Cleaners { get; set; } = new List<Cleaner>();
    }
}
