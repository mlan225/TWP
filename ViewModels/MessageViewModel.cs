using TWPApp.Services;
using TWPApp.Views;

namespace TWPApp.ViewModels
{
    public partial class MessageViewModel : BaseViewModel
    {
        MessageService messageService;
        public ObservableCollection<Message> Messages { get; } = new();
        public MessageViewModel(MessageService messageService)
        {
            Title = "Tarnished Wizened Phone";
            this.messageService = messageService;
        }

        [RelayCommand]
        async Task GetMessagesAsync()
        {
            //if (IsBusy)
            //    return;

            //try
            //{
            //    IsBusy = true;
            //    var messages = await messageService.GetMessages();

            //    if (Messages.Count != 0)
            //        Messages.Clear();

            //    //if you have 1000s of records , consider using observable AddRange extension method batch handle
            //    foreach (var message in messages)
            //        Messages.Add(message);
            //}
            //catch (Exception ex)
            //{
            //    Debug.WriteLine($"Unable to get messages: {ex.Message}");
            //    //Instead you can use a service for displaying alerts so you aren't interacting with UI from viewmodel
            //    await Shell.Current.DisplayAlertAsync("Error!",
            //        $"Unable to get messages: {ex.Message}", "OK");
            //}
            //finally
            //{
            //    IsBusy = false;
            //}
        }

        [RelayCommand]
        async Task GoToCreateMessagePage()
        {
            //Can create an interface to handle shell navigation and not do it directly in the viewmodel
            await Shell.Current.GoToAsync($"{nameof(CreateMessagePage)}", true);
        }
    }
}
