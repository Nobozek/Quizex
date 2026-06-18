using Quizex.Services;

namespace Quizex.Views
{
	public partial class QuizListPage : ContentPage
	{
		private readonly QuizService quizService;

		public QuizListPage(QuizService quizService)
		{
			InitializeComponent();

			this.quizService = quizService;
		}

		// odświeżanie listy quizów przy każdym wejściu na ekran
		protected override async void OnAppearing()
		{
			base.OnAppearing();

			await LoadQuizzesAsync();
		}

		// ładowanie listy quizów z bazy danych
		private async Task LoadQuizzesAsync()
		{
			var quizzes = await quizService.GetAllQuizzesAsync();

			QuizCollectionView.ItemsSource = quizzes;
		}

		// odświeżanie listy po pociągnięciu ekranu w dół
		private async void OnRefreshing(object sender, EventArgs e)
		{
			await LoadQuizzesAsync();

			QuizRefreshView.IsRefreshing = false;
		}

		// przechodzenie do ekranu rozgrywki z wybranym quizem
		private async void OnPlayQuizClicked(object sender, EventArgs e)
		{
			if (sender is Button button && button.CommandParameter is int quizId)
			{
				var navigationParameter = new Dictionary<string, object>
				{
					{ "QuizId", quizId }
				};

				await Shell.Current.GoToAsync(nameof(PlayQuizPage), navigationParameter);
			}
		}
	}
}
