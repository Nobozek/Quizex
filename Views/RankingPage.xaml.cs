using Quizex.Services;

namespace Quizex.Views
{
	public partial class RankingPage : ContentPage
	{
		private readonly RankingService rankingService;

		public RankingPage(RankingService rankingService)
		{
			InitializeComponent();

			this.rankingService = rankingService;
		}

		// ładowanie rankingu przy każdym wejściu na ekran
		protected override async void OnAppearing()
		{
			base.OnAppearing();

			await LoadRankingAsync();
		}

		// pobieranie zagregowanego rankingu graczy i przygotowywanie go do wyświetlenia
		private async Task LoadRankingAsync()
		{
			var summaries = await rankingService.GetGlobalRankingAsync();

			var rows = new List<RankingRow>();
			var place = 1;

			foreach (var summary in summaries)
			{
				var row = new RankingRow
				{
					Place = place,
					Username = summary.Username,
					TotalPoints = summary.TotalPoints
				};

				foreach (var playedQuiz in summary.PlayedQuizzes)
				{
					row.PlayedQuizzes.Add(new PlayedQuizRow
					{
						QuizTitle = playedQuiz.QuizTitle,
						ScoreDisplay = $"{playedQuiz.Score} / {playedQuiz.TotalQuestions}",
						RankingPoints = playedQuiz.RankingPoints
					});
				}

				rows.Add(row);
				place++;
			}

			RankingCollectionView.ItemsSource = rows;
		}

		// rozwijanie albo zwijanie listy rozegranych quizów po tapnięciu na gracza
		private void OnPlayerRowTapped(object sender, TappedEventArgs e)
		{
			if (e.Parameter is RankingRow tappedRow)
				tappedRow.IsExpanded = !tappedRow.IsExpanded;
		}

		// odświeżanie rankingu po pociągnięciu ekranu w dół
		private async void OnRefreshing(object sender, EventArgs e)
		{
			await LoadRankingAsync();

			RankingRefreshView.IsRefreshing = false;
		}
	}
}
