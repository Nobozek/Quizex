using Quizex.Models;
using Quizex.Services;

namespace Quizex.Views
{
	[QueryProperty(nameof(QuizId), "QuizId")]
	[QueryProperty(nameof(QuizTitle), "QuizTitle")]
	[QueryProperty(nameof(Score), "Score")]
	[QueryProperty(nameof(TotalQuestions), "TotalQuestions")]
	public partial class ResultPage : ContentPage
	{
		private readonly RankingService rankingService;
		private readonly AuthService authService;

		public int QuizId { get; set; }

		public string QuizTitle { get; set; } = string.Empty;

		public int Score { get; set; }

		public int TotalQuestions { get; set; }

		public ResultPage(RankingService rankingService, AuthService authService)
		{
			InitializeComponent();

			this.rankingService = rankingService;
			this.authService = authService;
		}

		// wyświetlanie tytułu quizu i zdobytego wyniku
		protected override void OnAppearing()
		{
			base.OnAppearing();

			QuizTitleLabel.Text = QuizTitle;
			ScoreLabel.Text = $"{Score} / {TotalQuestions}";

			var rankingPoints = RankingService.CalculateRankingPoints(Score, TotalQuestions);
			RankingPointsLabel.Text = $"{rankingPoints} ranking points";
		}

		// zapisywanie wyniku gracza do rankingu
		private async void OnSaveResultClicked(object sender, EventArgs e)
		{
			var entry = new RankingEntry
			{
				QuizId = QuizId,
				QuizTitle = QuizTitle,
				UserId = authService.CurrentUser?.Id ?? 0,
				Username = authService.CurrentUser?.Username ?? "Guest",
				Score = Score,
				TotalQuestions = TotalQuestions
			};

			await rankingService.AddResultAsync(entry);

			SaveResultButton.Text = "Saved!";
			SaveResultButton.IsEnabled = false;
		}

		// przechodzenie do widoku globalnego rankingu
		private async void OnShowRankingClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync(nameof(RankingPage));
		}

		// wracanie do listy quizów, czyli usuwanie ekranów z gry ze stosu nawigacji
		private async void OnBackToQuizzesClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("../..");
		}
	}
}
