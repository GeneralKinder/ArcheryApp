using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class BowsPage : ContentPage
{
	public BowsPage(BowsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

		if(BindingContext is BowsViewModel vm)
		{
			vm.Refresh();
		}
    }
}