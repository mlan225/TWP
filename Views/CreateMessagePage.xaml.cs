namespace TWPApp.Views;

public partial class CreateMessagePage : ContentPage
{
	public CreateMessagePage(CreateMessageViewModel viewModel)
	{
        InitializeComponent();
		BindingContext = viewModel;
    }
}