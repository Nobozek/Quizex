using Quizex.Models;

namespace Quizex.Services
{
	// zapisywanie wyników gry oraz odczytywanie rankingów
	public class RankingService
	{
		private readonly DatabaseService databaseService;

		public RankingService(DatabaseService databaseService)
		{
			this.databaseService = databaseService;
		}

		// zapisywanie wyniku po zakończeniu rozgrywki, razem z przeliczeniem punktów rankingowych
		public async Task AddResultAsync(RankingEntry entry)
		{
			var connection = await databaseService.GetConnectionAsync();

			entry.PlayedAt = DateTime.Now;
			entry.RankingPoints = CalculateRankingPoints(entry.Score, entry.TotalQuestions);

			await connection.InsertAsync(entry);
		}

		// liczenie punktów rankingowych jako procent poprawnych odpowiedzi, np. 8/10 daje 80 punktów
		public static int CalculateRankingPoints(int score, int totalQuestions)
		{
			if (totalQuestions <= 0)
				return 0;

			var percentage = (double)score / totalQuestions * 100;

			return (int)Math.Round(percentage, MidpointRounding.AwayFromZero);
		}

		// pobieranie rankingu dla konkretnego quizu, najlepsze wyniki na górze
		public async Task<List<RankingEntry>> GetRankingForQuizAsync(int quizId)
		{
			var connection = await databaseService.GetConnectionAsync();

			return await connection.Table<RankingEntry>()
				.Where(r => r.QuizId == quizId)
				.OrderByDescending(r => r.RankingPoints)
				.ToListAsync();
		}

		// pobieranie wszystkich rozegranych quizów przez danego użytkownika, najnowsze na górze
		public async Task<List<RankingEntry>> GetHistoryForUserAsync(int userId)
		{
			var connection = await databaseService.GetConnectionAsync();

			return await connection.Table<RankingEntry>()
				.Where(r => r.UserId == userId)
				.OrderByDescending(r => r.PlayedAt)
				.ToListAsync();
		}

		// pobieranie globalnego rankingu, gdzie każdy użytkownik ma jedną sumaryczną pozycję
		public async Task<List<UserRankingSummary>> GetGlobalRankingAsync()
		{
			var connection = await databaseService.GetConnectionAsync();

			var allEntries = await connection.Table<RankingEntry>().ToListAsync();

			// grupowanie po użytkowniku, żeby każdy gracz miał jedną pozycję w rankingu
			var summaries = allEntries
				.GroupBy(entry => entry.UserId)
				.Select(group => new UserRankingSummary
				{
					UserId = group.Key,
					Username = group.First().Username,
					TotalPoints = group.Sum(entry => entry.RankingPoints),
					PlayedQuizzes = group.OrderByDescending(entry => entry.PlayedAt).ToList()
				})
				.OrderByDescending(summary => summary.TotalPoints)
				.Take(50)
				.ToList();

			return summaries;
		}
	}
}

