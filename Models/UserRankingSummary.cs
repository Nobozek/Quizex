namespace Quizex.Models
{
	// zagregowana pozycja jednego gracza w globalnym rankingu, licząca się z wszystkich rozegranych quizów
	public class UserRankingSummary
	{
		public int UserId { get; set; }

		public string Username { get; set; } = string.Empty;

		// suma punktów rankingowych ze wszystkich rozegranych quizów
		public int TotalPoints { get; set; }

		// lista wszystkich rozegranych przez gracza quizów, do rozwijania na liście
		public List<RankingEntry> PlayedQuizzes { get; set; } = new();
	}
}
