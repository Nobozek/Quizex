using SQLite;

namespace Quizex.Models
{
	// reprezentowanie quizu dodanego przez jednego z użytkowników
	public class Quiz
	{
		[PrimaryKey, AutoIncrement]
		public int Id { get; set; }

		public string Title { get; set; } = string.Empty;

		public string Description { get; set; } = string.Empty;

		// id autora, czyli użytkownika który dodał ten quiz
		public int AuthorId { get; set; }

		public string AuthorUsername { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; }
	}
}
