using InternifyWebAPI.Enum;

namespace InternifyWebAPI.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public int StudentLeadId { get; set; }
        public string PaymentStatus { get; set; }
        public string TransactionId { get; set; }
        public PlanType ChoosedPlan { get; set; }
    }
}
