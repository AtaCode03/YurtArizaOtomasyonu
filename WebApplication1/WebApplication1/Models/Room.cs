using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("rooms")]
    public class Room
    {
        [Key]
        [Column("room_id")]
        public int RoomId { get; set; }

        [Column("floor_id")]
        public int FloorId { get; set; }

        [Column("room_number")]
        public int RoomNumber { get; set; }

        [Column("capacity")]
        public int Capacity { get; set; } = 2;

        // Navigation properties
        [ForeignKey("FloorId")]
        public Floor? Floor { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
