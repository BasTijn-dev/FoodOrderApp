namespace FoodOrderApp.Domain.Entities
{
    public class FoodOrder
    {
        public long OrderId { get; set; }
        public string CustomerName { get; set; }
        public Customer CustomerId { get; set; }
    }
}
