namespace TacosWeb.DTO
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }

        public DateTime OrderDate { get; set; }
        
        public int quantity { get; set; }

        public int flavorId { get; set; }
    }
}
