using ArcheryApplication.ViewModels;

namespace ArcheryApplication.Views;

public partial class CreateTrainingPage : ContentPage
{
	public CreateTrainingPage(CreateTrainingViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}