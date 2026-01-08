
namespace TWPApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MessageViewModel viewModel)
        {
            InitializeComponent();
            //context for the page
            BindingContext = viewModel;
        }
    }
}
