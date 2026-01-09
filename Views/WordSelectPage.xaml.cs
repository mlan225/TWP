namespace TWPApp.Views;

public partial class WordSelectPage : ContentPage
{
    public WordSelectPage(WordsSelectViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}