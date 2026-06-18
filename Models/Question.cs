using SQLite;

namespace Quizex.Models
{
	// pojedyncze pytanie należące do konkretnego quizu, razem z czterema odpowiedziami
	public class Question
	{
		[PrimaryKey, AutoIncrement]
		public int Id { get; set; }

		// id quizu, do którego przypisane jest to pytanie
		public int QuizId { get; set; }

		public string Text { get; set; } = string.Empty;

		public string OptionA { get; set; } = string.Empty;

		public string OptionB { get; set; } = string.Empty;

		public string OptionC { get; set; } = string.Empty;

		public string OptionD { get; set; } = string.Empty;

		// indeks poprawnej odpowiedzi, liczony od zera (0 = A, 1 = B, 2 = C, 3 = D)
		public int CorrectOptionIndex { get; set; }
	}
}
