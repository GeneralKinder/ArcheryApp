using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class RoundPage : ContentPage
{
	public RoundPage(RoundViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

    private void OnShotTapped(object sender, TappedEventArgs e)
    {
        if (BindingContext is RoundViewModel vm)
        {
            if (e.Parameter is int index)
            {
                vm.SelectedShotIndex = index;
            }
        }
    }




}