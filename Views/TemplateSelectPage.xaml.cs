namespace TWPApp.Views;

public partial class TemplateSelectPage : ContentPage
{
	public TemplateSelectPage(TemplateSelectViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }
}