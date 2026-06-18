using Quizex.Views;

namespace Quizex
{
	public partial class AppShell : Shell
	{
		public AppShell()
		{
			InitializeComponent();

			// rejestrowanie pozostałych stron, żeby można było do nich nawigować po trasie
			Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
			Routing.RegisterRoute(nameof(QuizListPage), typeof(QuizListPage));
			Routing.RegisterRoute(nameof(AddQuizPage), typeof(AddQuizPage));
			Routing.RegisterRoute(nameof(PlayQuizPage), typeof(PlayQuizPage));
			Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
			Routing.RegisterRoute(nameof(RankingPage), typeof(RankingPage));
		}
	}
}
