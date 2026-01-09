namespace TWPApp.ViewModels;

public class WordsSelectViewModel : BaseViewModel
{
    //TODO: make words an observable property to allow reload on code changes
    //[ObservableProperty]
    public Collection<Word> Words { get; set; }
    public WordsSelectViewModel()
	{
		Title = "Select Word";

        //Temporarily set the words property
        Words = new Collection<Word>
        {
            new Word {Text = "Enemies"},
            new Word {Text = "Enemies"},
            new Word {Text = "Enemies"},
            new Word {Text = "Enemies"},
            new Word {Text = "Enemies"}
        };
    }
}