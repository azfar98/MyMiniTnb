using MyMiniTnb.Services;

namespace MyMiniTnb.Pages;

[QueryProperty(nameof(BillId), "billId")]
public partial class BillDetailsPage : ContentPage
{
    private readonly IBillingService _billingService;

    public string BillId { get; set; } = "";

    public BillDetailsPage(IBillingService billingService)
    {
        InitializeComponent();
        _billingService = billingService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var bill = await _billingService.GetBillByIdAsync(BillId);
        if (bill == null) return;

        BillIdLabel.Text = $"Bill ID: {bill.BillId}";
        AccountLabel.Text = $"Account: {bill.AccountNo}";
        AmountLabel.Text = $"Amount: RM {bill.Amount:F2}";
        DueDateLabel.Text = $"Due: {bill.DueDate:dd MMM yyyy}";
        StatusLabel.Text = $"Status: {bill.Status}";
    }
}
