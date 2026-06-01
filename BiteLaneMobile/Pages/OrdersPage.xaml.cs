using BiteLaneMobile.Models;
using BiteLaneMobile.Services;

namespace BiteLaneMobile.Pages;

public partial class OrdersPage : ContentPage
{
    private readonly ApiService _api;
    private List<OrderDto> _allOrders = new();
    private string _currentFilter = "";

    private static readonly string[] Statuses =
        { "All", "Pending", "Confirmed", "Preparing", "Ready", "Delivered", "Cancelled" };

    public OrdersPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
        BuildFilterChips();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadOrdersAsync();
    }

    private void BuildFilterChips()
    {
        FilterBar.Children.Clear();
        foreach (var s in Statuses)
        {
            var isSelected = s == _currentFilter || (s == "All" && _currentFilter == "");
            var chip = new Border
            {
                BackgroundColor = isSelected ? Color.FromArgb("#E85D04") : Color.FromArgb("#F3F4F6"),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 20 },
                Stroke = Colors.Transparent,
                Padding = new Thickness(14, 8),
            };
            chip.Content = new Label
            {
                Text = s,
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                TextColor = isSelected ? Colors.White : Color.FromArgb("#374151"),
            };
            var tapFilter = s == "All" ? "" : s;
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (_, _) =>
            {
                _currentFilter = tapFilter;
                BuildFilterChips();
                ApplyFilter();
                await Task.CompletedTask;
            };
            chip.GestureRecognizers.Add(tap);
            FilterBar.Children.Add(chip);
        }
    }

    private async Task LoadOrdersAsync()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        EmptyView.IsVisible = false;

        var (orders, error) = await _api.GetOrdersAsync();

        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
        RefreshView.IsRefreshing = false;

        if (error != null)
        {
            // Show the real error so it's never silently empty
            await DisplayAlertAsync("Could Not Load Orders", error, "OK");
            EmptyView.IsVisible = true;
            return;
        }

        _allOrders = orders;
        UpdateStats();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrEmpty(_currentFilter)
            ? _allOrders
            : _allOrders.Where(o => o.Status == _currentFilter).ToList();

        OrdersCollection.ItemsSource = filtered;
        EmptyView.IsVisible = !filtered.Any() && _allOrders.Count > 0
            ? true   // filter matched nothing
            : !filtered.Any();
    }

    private void UpdateStats()
    {
        TotalOrdersLabel.Text = _allOrders.Count.ToString();
        PendingLabel.Text = _allOrders.Count(o => o.Status == "Pending").ToString();
        var revenue = _allOrders
            .Where(o => o.Status != "Cancelled")
            .Sum(o => o.TotalAmount);
        RevenueLabel.Text = $"${revenue:0}";
    }

    private async void OnOrderSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is OrderDto order)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Shell.Current.GoToAsync(nameof(OrderDetailPage),
                new Dictionary<string, object> { ["Order"] = order });
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
        => await LoadOrdersAsync();

    private async void OnRefreshing(object sender, EventArgs e)
        => await LoadOrdersAsync();

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        _api.Logout();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
