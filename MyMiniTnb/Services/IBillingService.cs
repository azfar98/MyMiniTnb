using MyMiniTnb.Models;

namespace MyMiniTnb.Services;

public interface IBillingService
{
    Task<List<BillSummary>> GetBillsAsync();
    Task<BillSummary?> GetBillByIdAsync(string billId);
}
