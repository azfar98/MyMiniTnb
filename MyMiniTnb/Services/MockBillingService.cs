using MyMiniTnb.Models;

namespace MyMiniTnb.Services;

public class MockBillingService : IBillingService
{
    private readonly List<BillSummary> _bills = new()
    {
        new BillSummary { BillId="B001", AccountNo="TNB-112233", Amount=128.50m, DueDate=DateTime.Today.AddDays(10), Status="Unpaid" },
        new BillSummary { BillId="B002", AccountNo="TNB-112233", Amount=96.20m,  DueDate=DateTime.Today.AddDays(-2), Status="Overdue" },
        new BillSummary { BillId="B003", AccountNo="TNB-112233", Amount=110.00m, DueDate=DateTime.Today.AddDays(25), Status="Unpaid" },
    };

    public Task<List<BillSummary>> GetBillsAsync() => Task.FromResult(_bills);

    public Task<BillSummary?> GetBillByIdAsync(string billId)
        => Task.FromResult(_bills.FirstOrDefault(b => b.BillId == billId));
}
