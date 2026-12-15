namespace PensionGrantMvc.Models
{
    public class ReportViewModel
    {
        public string Month { get; set; }
        public int TotalCount { get; set; }
        public int PaidCount { get; set; }
        public int PendingCount { get; set; }
        public int DelayedCount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountToPay { get; set; }
        public List<Payment> UnpaidPayments { get; set; }
    }
}
