

using TWPApp.Views;

namespace TWPApp.ViewModels
{
    [QueryProperty("Message", "Message")]
    public partial class CreateMessageViewModel : BaseViewModel
    {
        public CreateMessageViewModel()
        {
            Title = "Create Message";
        }

        [ObservableProperty]
        Message message;

        // Example of adding a back button with the view model
        //[RelayCommand]
        //async Task GoBackAsync()
        //{
        //    //Will go back a page
        //    await Shell.Current.GoToAsync("..");
        //    //await Shell.Current.GoToAsync("..?id=1"); = if you want to pass ids back with the back button
        //}

        [RelayCommand]
        async Task GoToTemplateSelectPage()
        {
            //Can create an interface to handle shell navigation and not do it directly in the viewmodel
            await Shell.Current.GoToAsync($"{nameof(TemplateSelectPage)}", true);
        }

        [RelayCommand]
        async Task GoToWordSelectPage()
        {
            //Can create an interface to handle shell navigation and not do it directly in the viewmodel
            await Shell.Current.GoToAsync($"{nameof(WordSelectPage)}", true);
        }
    }
}
