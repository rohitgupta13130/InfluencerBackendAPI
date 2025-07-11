namespace InternifyWebAPI.Models
{
    public class OrderStatus
    {
        public int Id { get; set; }
        public string State { get; set; }
        public string TransactionId { get; set; }
        public string Amount { get; set; }
    }
}
