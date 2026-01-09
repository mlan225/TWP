using Microsoft.Extensions.Logging;
using TWPApp.Services;
using TWPApp.Views;

namespace TWPApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            //register services
            builder.Services.AddSingleton<MessageService>();

            //registering view model for the MAUI framework
            builder.Services.AddSingleton<MessageViewModel>();
            builder.Services.AddTransient<CreateMessageViewModel>();
            builder.Services.AddTransient<TemplateSelectViewModel>();
            builder.Services.AddTransient<WordsSelectViewModel>();

            //Create a new service instance every time you load messageDetailsViewModel and DetailsPage. A new one for each Message
            builder.Services.AddTransient<CreateMessagePage>();
            builder.Services.AddTransient<TemplateSelectPage>();
            builder.Services.AddTransient<WordSelectPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
