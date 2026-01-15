namespace InternifyWebAPI.DTOs
{
    public class PhonePeOrderStatusResponse
    {
        public string OrderId { get; set; }
        public string State { get; set; }      // PENDING / FAILED / COMPLETED
       // public long ExpireAt { get; set; }     // epoch
        public long Amount { get; set; }
    }
}
