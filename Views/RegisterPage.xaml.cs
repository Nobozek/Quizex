using Quizex.Services;

namespace Quizex.Views
{
	public partial class RegisterPage : ContentPage
	{
		private readonly AuthService authService;

		public RegisterPage(AuthService authService)
		{
			InitializeComponent();

			this.authService = authService;
		}

		// walidowanie formularza i tworzenie nowego konta
		private async void OnRegisterClicked(object sender, EventArgs e)
		{
			var username = UsernameEntry.Text ?? string.Empty;
			var password = PasswordEntry.Text ?? string.Empty;
			var confirmPassword = ConfirmPasswordEntry.Text ?? string.Empty;

			if (password != confirmPassword)
			{
				ShowStatus("Passwords do not match.", Colors.IndianRed);
				return;
			}

			var result = await authService.RegisterAsync(username, password);

			if (!result.Success)
			{
				ShowStatus(result.Message, Colors.IndianRed);
				return;
			}

			ShowStatus(result.Message, Colors.Green);

			// czyszczenie formularza po udanej rejestracji
			UsernameEntry.Text = string.Empty;
			PasswordEntry.Text = string.Empty;
			ConfirmPasswordEntry.Text = string.Empty;

			// odczekanie chwilę, żeby użytkownik mógł zobaczyć komunikat o sukcesie
			await Task.Delay(1200);

			await Shell.Current.GoToAsync("..");
		}

		// wyświetlanie komunikatu o statusie formularza
		private void ShowStatus(string message, Color color)
		{
			StatusLabel.Text = message;
			StatusLabel.TextColor = color;
			StatusLabel.IsVisible = true;
		}

		// powrót do ekranu logowania bez tworzenia konta
		private async void OnBackToLoginClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("..");
		}
	}
}
