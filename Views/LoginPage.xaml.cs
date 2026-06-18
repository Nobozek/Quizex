using Quizex.Services;

namespace Quizex.Views
{
	public partial class LoginPage : ContentPage
	{
		private readonly AuthService authService;

		public LoginPage(AuthService authService)
		{
			InitializeComponent();

			this.authService = authService;
		}

		// sprawdzanie danych logowania po kliknięciu przycisku
		private async void OnLoginClicked(object sender, EventArgs e)
		{
			ErrorLabel.IsVisible = false;

			var username = UsernameEntry.Text ?? string.Empty;
			var password = PasswordEntry.Text ?? string.Empty;

			var result = await authService.LoginAsync(username, password);

			if (!result.Success)
			{
				ErrorLabel.Text = result.Message;
				ErrorLabel.IsVisible = true;
				return;
			}

			// czyszczenie pól, żeby kolejny użytkownik widział pusty formularz
			UsernameEntry.Text = string.Empty;
			PasswordEntry.Text = string.Empty;

			await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
		}

		// przejście do ekranu rejestracji nowego konta
		private async void OnGoToRegisterClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync(nameof(RegisterPage));
		}
	}
}
