using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("floors")]
    public class Floor
    {
        [Key]
        [Column("floor_id")]
        public int FloorId { get; set; }

        [Column("block_id")]
        public int BlockId { get; set; }

        [Column("floor_number")]
        public int FloorNumber { get; set; }

        // Navigation properties
        [ForeignKey("BlockId")]
        public Block? Block { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
