using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class TrainingDetailsPage : ContentPage
{
	public TrainingDetailsPage(TrainingDetailsViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is TrainingDetailsViewModel vm)
            await vm.RefreshAsync();
    }

}