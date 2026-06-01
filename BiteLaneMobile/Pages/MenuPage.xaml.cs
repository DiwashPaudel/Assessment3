using BiteLaneMobile.Models;
using BiteLaneMobile.Services;

namespace BiteLaneMobile.Pages;

public partial class MenuPage : ContentPage
{
    private readonly ApiService _api;
    private string _selectedCategory = "";

    public MenuPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        var categories = await _api.GetCategoriesAsync();
        BuildCategoryChips(categories);

        var items = await _api.GetMenuAsync(_selectedCategory == "" ? null : _selectedCategory);
        MenuCollection.ItemsSource = items;

        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
    }

    private void BuildCategoryChips(List<string> categories)
    {
        CategoryBar.Children.Clear();
        var all = new[] { "" }.Concat(categories).ToList();
        foreach (var cat in all)
        {
            var isSelected = cat == _selectedCategory;
            var chip = new Border
            {
                BackgroundColor = isSelected ? Color.FromArgb("#E85D04") : Color.FromArgb("#F3F4F6"),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 20 },
                Stroke = Colors.Transparent,
                Padding = new Thickness(14, 8),
            };
            chip.Content = new Label
            {
                Text = string.IsNullOrEmpty(cat) ? "All" : cat,
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                TextColor = isSelected ? Colors.White : Color.FromArgb("#374151"),
            };
            var tapCat = cat;
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (_, _) =>
            {
                _selectedCategory = tapCat;
                await LoadAsync();
            };
            chip.GestureRecognizers.Add(tap);
            CategoryBar.Children.Add(chip);
        }
    }
}
