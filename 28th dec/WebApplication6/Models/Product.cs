namespace WebApplication6.Models
{
    public class Product
    {
        public int ID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int?OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
