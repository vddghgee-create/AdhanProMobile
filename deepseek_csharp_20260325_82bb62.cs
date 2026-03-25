using Microsoft.Maui.Controls;

namespace AdhanProMobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage());
    }
}