namespace IMTP.Contracts.Responses
{
    public class StockMovementReportDto
    {
        public DateTime Date { get; set; }
        public int QuantityChange { get; set; }
        public string TransactionType { get; set; } = default!;
        public string SourceSystem { get; set; } = default!;
    }
}
