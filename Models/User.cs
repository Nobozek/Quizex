using SQLite;

namespace Quizex.Models
{
	// reprezentowanie pojedynczego konta użytkownika w bazie danych
	public class User
	{
		[PrimaryKey, AutoIncrement]
		public int Id { get; set; }

		[Unique]
		public string Username { get; set; } = string.Empty;

		public string PasswordHash { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; }
	}
}
