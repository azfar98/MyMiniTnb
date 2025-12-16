using System.Collections.ObjectModel;
using System.Windows.Input;
using MyMiniTnb.Models;
using MyMiniTnb.Services;

namespace MyMiniTnb.ViewModels;

public class HomeViewModel
{
    private readonly IBillingService _billingService;

    public ObservableCollection<BillSummary> Bills { get; } = new();

    public ICommand RefreshCommand { get; }
    public ICommand OpenBillCommand { get; }

    public HomeViewModel(IBillingService billingService)
    {
        _billingService = billingService;

        RefreshCommand = new Command(async () => await LoadAsync());
        OpenBillCommand = new Command<BillSummary>(async (bill) =>
        {
            if (bill == null) return;
            await Shell.Current.GoToAsync($"billdetails?billId={bill.BillId}");
        });
    }

    public async Task LoadAsync()
    {
        Bills.Clear();
        var data = await _billingService.GetBillsAsync();
        foreach (var b in data) Bills.Add(b);
    }
}
