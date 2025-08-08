namespace WebAssignmengt2.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustName { get; set; }    
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
