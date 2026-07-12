namespace projectt.Models
{
    public class Gift
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Caregory { get; set; }
        public int DonorId { get; set; }
        public Donor Donor { get; set; }
        public List<Card> Cards { get; set; }
        public int? WinnerId { get; set; } // שדה חדש לזיהוי הזוכה
        public User? Winner { get; set; }  // קשר למודל המשתמש
        public string? ImageURL { get; set; }
    }
}