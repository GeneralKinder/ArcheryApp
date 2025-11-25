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

    // Обробник кліку
    private async void OnItemTapped(object sender, TappedEventArgs e)
    {
        // Оскільки Frame прозорий для кліків, sender - це Grid
        var grid = (VisualElement)sender;

        // Отримуємо дані
        var training = grid.BindingContext as Training;

        if (training != null && BindingContext is TrainingsViewModel vm)
        {
            // Ефект натискання (візуальний відгук)
            await grid.FadeTo(0.5, 100);
            await grid.FadeTo(1.0, 100);

            // Виклик команди
            vm.OpenTrainingCommand.Execute(training);
        }
    }
}