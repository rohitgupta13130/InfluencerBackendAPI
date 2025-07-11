namespace InternifyWebAPI.Models
{
    public class OrderStatus
    {
        public int OrderId { get; set; }
        public string State { get; set; }
        public string TransactionId { get; set; }
        public string Amount { get; set; }
    }
}
