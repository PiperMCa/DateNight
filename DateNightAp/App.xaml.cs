using DateNightAp.Models;
namespace DateNightAp;

public partial class App : Application
{
    public static DateCalculator dateCalc;
    public App()
    {
        InitializeComponent();
        dateCalc = new DateCalculator();
        MainPage = new AppShell();
    }
}