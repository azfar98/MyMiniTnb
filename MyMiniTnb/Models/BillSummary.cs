namespace MyMiniTnb.Models;

public class BillSummary
{
    public string BillId { get; set; } = Guid.NewGuid().ToString();
    public string AccountNo { get; set; } = "ACC-0001";
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Unpaid"; // Paid/Unpaid/Overdue
}
