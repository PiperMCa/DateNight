using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DateNightAp.Views;

public partial class MoneyPage : ContentPage
{
    public MoneyPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            lblDisplay.Text = App.dateCalc.GetTotalCost();
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message, "Ok");
            lblDisplay.Text = "Error";
        }
        
    }
}