using ArcheryApplication.Models;
using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class TrainingsPage : ContentPage
{
    public TrainingsPage(TrainingsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TrainingsViewModel vm)
        {
            vm.LoadDataCommand.Execute(null);
        }
    }

    private async void OnItemTapped(object sender, TappedEventArgs e)
    {
        var grid = (VisualElement)sender;

        var training = grid.BindingContext as Training;

        if (training != null && BindingContext is TrainingsViewModel vm)
        {
            await grid.FadeTo(0.5, 100);
            await grid.FadeTo(1.0, 100);

            vm.OpenTrainingCommand.Execute(training);
        }
    }
}