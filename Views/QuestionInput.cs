namespace Quizex.Views
{
	// pomocnicza klasa reprezentująca jedno pytanie wpisywane w formularzu dodawania quizu
	public class QuestionInput
	{
		public string Text { get; set; } = string.Empty;

		public string OptionA { get; set; } = string.Empty;

		public string OptionB { get; set; } = string.Empty;

		public string OptionC { get; set; } = string.Empty;

		public string OptionD { get; set; } = string.Empty;

		// wybrana poprawna odpowiedź, np. "A", "B", "C" albo "D"
		public string CorrectOption { get; set; } = "A";

		// numer pytania wyświetlany w formularzu, liczony od jedynki
		public int Number { get; set; }
	}
}
