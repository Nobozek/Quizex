using SQLite;

namespace Quizex.Models
{
	// pojedynczy wynik gracza zapisany po rozwiązaniu quizu
	public class RankingEntry
	{
		[PrimaryKey, AutoIncrement]
		public int Id { get; set; }

		public int QuizId { get; set; }

		public string QuizTitle { get; set; } = string.Empty;

		public int UserId { get; set; }

		public string Username { get; set; } = string.Empty;

		public int Score { get; set; }

		public int TotalQuestions { get; set; }

		// wynik przeliczony na punkty rankingowe, czyli procent poprawnych odpowiedzi (0-100)
		public int RankingPoints { get; set; }

		public DateTime PlayedAt { get; set; }
	}
}
