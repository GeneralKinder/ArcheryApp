using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class RoundPage : ContentPage
{
	public RoundPage(RoundViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}