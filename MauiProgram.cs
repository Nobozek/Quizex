using Microsoft.Extensions.Logging;
using Quizex.Services;
using Quizex.Views;

namespace Quizex
{
	public static class MauiProgram
	{
		// budowanie i konfigurowanie aplikacji przy starcie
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

			// rejestrowanie serwisów jako singletony, żeby dzielić jedną bazę danych w całej aplikacji
			builder.Services.AddSingleton<DatabaseService>();
			builder.Services.AddSingleton<AuthService>();
			builder.Services.AddSingleton<QuizService>();
			builder.Services.AddSingleton<RankingService>();

			// rejestrowanie stron, żeby mogły otrzymywać serwisy przez konstruktor
			builder.Services.AddTransient<MainPage>();
			builder.Services.AddTransient<LoginPage>();
			builder.Services.AddTransient<RegisterPage>();
			builder.Services.AddTransient<QuizListPage>();
			builder.Services.AddTransient<AddQuizPage>();
			builder.Services.AddTransient<PlayQuizPage>();
			builder.Services.AddTransient<ResultPage>();
			builder.Services.AddTransient<RankingPage>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}
