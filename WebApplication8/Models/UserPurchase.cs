namespace WebApplication8.Models
{
    public class UserPurchase
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public User User { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}