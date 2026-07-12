using System.ComponentModel.DataAnnotations;

namespace projectt.Models
{
    public class Card
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        public int GiftId { get; set; }
        public bool IsDraft { get; set; } // חובה לפי דרישות הפרויקט
        public User User { get; set; }
        public Gift Gift { get; set; }
    }
}