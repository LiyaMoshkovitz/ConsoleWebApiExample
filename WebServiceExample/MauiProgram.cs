using Microsoft.Extensions.Logging;

namespace WebServiceExample
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.RegisterServices().RegisterViewModels();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
        {
            // Register your services here
            builder.Services.AddSingleton<Services.Service>();
            builder.Services.AddSingleton<ViewModels.TodosPageViewModel>();
            builder.Services.AddTransient<ViewModels.PostDetailsPageViewModel>();
            builder.Services.AddTransient<Views.PostDetailsPage>();
            return builder;
        }
        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
        {
            // Register your view models here
            builder.Services.AddSingleton<ViewModels.TodosPageViewModel>();
            return builder;
        }


        
    }
}
