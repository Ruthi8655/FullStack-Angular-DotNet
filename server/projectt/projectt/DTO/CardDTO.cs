namespace projectt.DTO
{
    public class CardDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GiftId { get; set; }
        public bool IsDraft { get; set; }
        public string? GiftName { get; set; } // השם שיוצג בסל
        public decimal Price { get; set; }    // המחיר שיוצג בסל
    }
}