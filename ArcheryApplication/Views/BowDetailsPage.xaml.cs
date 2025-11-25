using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class BowDetailsPage : ContentPage
{
	public BowDetailsPage(BowDetailsViewModel vm)
	{
        InitializeComponent();
        BindingContext = new BowDetailsViewModel();

    }
}