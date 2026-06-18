using System.Security.Cryptography;
using System.Text;
using Quizex.Models;

namespace Quizex.Services
{
	// obsługiwanie rejestracji, logowania oraz przechowywanie aktualnie zalogowanego użytkownika
	public class AuthService
	{
		private readonly DatabaseService databaseService;

		// aktualnie zalogowany użytkownik, dostępny dla pozostałych ekranów
		public User? CurrentUser { get; private set; }

		public AuthService(DatabaseService databaseService)
		{
			this.databaseService = databaseService;
		}

		// rejestrowanie nowego konta po sprawdzeniu, czy nazwa nie jest już zajęta
		public async Task<(bool Success, string Message)> RegisterAsync(string username, string password)
		{
			username = username.Trim();

			if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
				return (false, "Username and password cannot be empty.");

			if (password.Length < 4)
				return (false, "Password must have at least 4 characters.");

			var connection = await databaseService.GetConnectionAsync();

			var existingUser = await connection.Table<User>()
				.Where(u => u.Username == username)
				.FirstOrDefaultAsync();

			if (existingUser is not null)
				return (false, "This username is already taken.");

			var newUser = new User
			{
				Username = username,
				PasswordHash = HashPassword(password),
				CreatedAt = DateTime.Now
			};

			await connection.InsertAsync(newUser);

			return (true, "Account created. You can log in now.");
		}

		// sprawdzanie danych logowania i ustawianie aktualnie zalogowanego użytkownika
		public async Task<(bool Success, string Message)> LoginAsync(string username, string password)
		{
			username = username.Trim();

			var connection = await databaseService.GetConnectionAsync();

			var user = await connection.Table<User>()
				.Where(u => u.Username == username)
				.FirstOrDefaultAsync();

			if (user is null)
				return (false, "User not found.");

			if (user.PasswordHash != HashPassword(password))
				return (false, "Incorrect password.");

			CurrentUser = user;

			return (true, "Welcome back!");
		}

		// czyszczenie aktualnie zalogowanego użytkownika przy wylogowaniu
		public void Logout()
		{
			CurrentUser = null;
		}

		// liczenie skrótu hasła, żeby nie trzymać go w bazie w czystej postaci
		private static string HashPassword(string password)
		{
			var bytes = Encoding.UTF8.GetBytes(password);
			var hashBytes = SHA256.HashData(bytes);

			return Convert.ToBase64String(hashBytes);
		}
	}
}
