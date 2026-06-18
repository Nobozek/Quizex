using Quizex.Services;

namespace Quizex
{
	public partial class MainPage : ContentPage
	{
		private readonly AuthService authService;

		public MainPage(AuthService authService)
		{
			InitializeComponent();

			this.authService = authService;
		}

		// odświeżanie powitania przy każdym wejściu na ekran
		protected override void OnAppearing()
		{
			base.OnAppearing();

			if (authService.CurrentUser is not null)
				WelcomeLabel.Text = $"Hello, {authService.CurrentUser.Username}!";
		}

		// przechodzenie do listy quizów
		private async void OnBrowseQuizzesClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync(nameof(Views.QuizListPage));
		}

		// przechodzenie do formularza dodawania quizu
		private async void OnAddQuizClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync(nameof(Views.AddQuizPage));
		}

		// przechodzenie do widoku rankingu
		private async void OnRankingClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync(nameof(Views.RankingPage));
		}

		// wylogowywanie i wracanie na ekran logowania
		private async void OnLogoutClicked(object sender, EventArgs e)
		{
			authService.Logout();
			await Shell.Current.GoToAsync($"//{nameof(Views.LoginPage)}");
		}
	}
}
