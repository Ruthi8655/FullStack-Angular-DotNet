namespace projectt.DTO
{
    public class GiftDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Caregory { get; set; }
        public int DonorId { get; set; }
        public string? ImageURL { get; set; }
        public int PurchasersCount { get; set; }
        public string? DonorName { get; set; }
    }
}