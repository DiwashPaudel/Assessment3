using BiteLaneMobile.Models;
using BiteLaneMobile.Services;

namespace BiteLaneMobile.Pages;

[QueryProperty(nameof(Order), "Order")]
public partial class OrderDetailPage : ContentPage
{
    private readonly ApiService _api;
    private OrderDto? _order;

    public OrderDto? Order
    {
        get => _order;
        set
        {
            _order = value;
            if (value != null) PopulatePage(value);
        }
    }

    public OrderDetailPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    private void PopulatePage(OrderDto order)
    {
        Title = $"Order #{order.Id}";
        OrderIdLabel.Text = $"Order #{order.Id}";
        CustomerLabel.Text = order.Customer ?? "Customer";
        DateLabel.Text = order.FormattedDate;

        StatusLabel.Text = order.Status;
        StatusBadge.BackgroundColor = Color.FromArgb(order.StatusBadgeColor);

        ItemsCollection.ItemsSource = order.Items;
        TotalLabel.Text = order.TotalFormatted;

        AddressLabel.Text = $"📍 {order.DeliveryAddress ?? "Not provided"}";

        if (!string.IsNullOrWhiteSpace(order.Notes))
        {
            NotesLabel.Text = $"📝 {order.Notes}";
            NotesLabel.IsVisible = true;
        }

        // Pre-select current status in picker
        var idx = StatusPicker.Items.IndexOf(order.Status);
        if (idx >= 0) StatusPicker.SelectedIndex = idx;
    }

    private async void OnUpdateStatusClicked(object sender, EventArgs e)
    {
        if (_order == null || StatusPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please select a status.", "OK");
            return;
        }

        var newStatus = StatusPicker.SelectedItem.ToString()!;
        var btn = (Button)sender;
        btn.IsEnabled = false;
        btn.Text = "Updating...";

        var success = await _api.UpdateOrderStatusAsync(_order.Id, newStatus);

        if (success)
        {
            _order.Status = newStatus;
            StatusLabel.Text = newStatus;
            StatusBadge.BackgroundColor = Color.FromArgb(_order.StatusBadgeColor);
            await DisplayAlert("✅ Updated", $"Order #{_order.Id} is now '{newStatus}'.", "OK");
        }
        else
        {
            await DisplayAlert("Error", "Could not update status. Make sure the web app is running.", "OK");
        }

        btn.IsEnabled = true;
        btn.Text = "Update Order Status";
    }
}
