using BiteLaneMobile.Pages;

namespace BiteLaneMobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(OrderDetailPage), typeof(OrderDetailPage));
    }
}
