namespace WebApplication8.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsDeleted { get; set; } = false;    
        public List<UserPurchase> Purchases { get; set; } = new List<UserPurchase>();
    }
}