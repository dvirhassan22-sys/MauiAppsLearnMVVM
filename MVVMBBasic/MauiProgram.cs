using Microsoft.Extensions.Logging;
using ViewModels;
using Views;

namespace MVVMBBasic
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

            // ViewModels
            builder.Services.AddTransient<WelcomeViewModel>();
            builder.Services.AddTransient<CalcAgeViewModel>();
            builder.Services.AddTransient<CalculatorViewModel>();
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddTransient<CurrencyConverterViewModel>();

            // Views
            builder.Services.AddTransient<WelcomePage>();
            builder.Services.AddTransient<CalcAgePage>();
            builder.Services.AddTransient<CalculatorPage>();
            builder.Services.AddTransient<CurrencyConverterPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
