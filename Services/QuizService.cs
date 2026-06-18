using Quizex.Models;

namespace Quizex.Services
{
	// obsługiwanie listy quizów, dodawania nowych quizów oraz ich pytań
	public class QuizService
	{
		private readonly DatabaseService databaseService;

		public QuizService(DatabaseService databaseService)
		{
			this.databaseService = databaseService;
		}

		// pobieranie wszystkich quizów, sortowanie od najnowszego
		public async Task<List<Quiz>> GetAllQuizzesAsync()
		{
			var connection = await databaseService.GetConnectionAsync();

			return await connection.Table<Quiz>()
				.OrderByDescending(q => q.CreatedAt)
				.ToListAsync();
		}

		// pobieranie jednego quizu na podstawie jego identyfikatora
		public async Task<Quiz?> GetQuizByIdAsync(int quizId)
		{
			var connection = await databaseService.GetConnectionAsync();

			return await connection.Table<Quiz>()
				.Where(q => q.Id == quizId)
				.FirstOrDefaultAsync();
		}

		// pobieranie pytań przypisanych do danego quizu
		public async Task<List<Question>> GetQuestionsForQuizAsync(int quizId)
		{
			var connection = await databaseService.GetConnectionAsync();

			return await connection.Table<Question>()
				.Where(q => q.QuizId == quizId)
				.ToListAsync();
		}

		// dodawanie nowego quizu razem z listą jego pytań
		public async Task<int> AddQuizAsync(Quiz quiz, List<Question> questions)
		{
			var connection = await databaseService.GetConnectionAsync();

			quiz.CreatedAt = DateTime.Now;
			await connection.InsertAsync(quiz);

			foreach (var question in questions)
			{
				question.QuizId = quiz.Id;
				await connection.InsertAsync(question);
			}

			return quiz.Id;
		}
	}
}
