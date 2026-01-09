using TWPApp.Views;

namespace TWPApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //routes can be registered in the shell element in the XMAL, those are used for navbars
            Routing.RegisterRoute(nameof(CreateMessagePage), typeof(CreateMessagePage));
            Routing.RegisterRoute(nameof(TemplateSelectPage), typeof(TemplateSelectPage));
            Routing.RegisterRoute(nameof(WordSelectPage), typeof(WordSelectPage));
        }
    }
}
