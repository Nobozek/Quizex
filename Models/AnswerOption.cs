namespace Quizex.Models
{
	// pomocnicza klasa wykorzystywana tylko do wyświetlania odpowiedzi na ekranie gry
	public class AnswerOption
	{
		public string Text { get; set; } = string.Empty;

		// numer odpowiedzi w ramach pytania, liczony od zera
		public int Index { get; set; }
	}
}
