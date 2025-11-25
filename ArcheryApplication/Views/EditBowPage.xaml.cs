using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class EditBowPage : ContentPage
{
	public EditBowPage(EditBowViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}