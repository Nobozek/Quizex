using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Quizex.Views
{
	// pomocnicza klasa reprezentująca jedną pozycję w rankingu, razem z rozwijaną listą quizów
	public class RankingRow : INotifyPropertyChanged
	{
		private bool isExpanded;

		// miejsce w rankingu, liczone od jedynki
		public int Place { get; set; }

		public string Username { get; set; } = string.Empty;

		// suma punktów rankingowych ze wszystkich rozegranych quizów
		public int TotalPoints { get; set; }

		// lista rozegranych quizów wyświetlana po rozwinięciu pozycji
		public ObservableCollection<PlayedQuizRow> PlayedQuizzes { get; set; } = new();

		// czy lista rozegranych quizów jest aktualnie rozwinięta
		public bool IsExpanded
		{
			get => isExpanded;
			set
			{
				if (isExpanded == value)
					return;

				isExpanded = value;
				OnPropertyChanged();
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	// pomocnicza klasa reprezentująca jeden rozegrany quiz na rozwijanej liście
	public class PlayedQuizRow
	{
		public string QuizTitle { get; set; } = string.Empty;

		// wynik w formie gotowej do wyświetlenia, np. "4 / 5"
		public string ScoreDisplay { get; set; } = string.Empty;

		// punkty rankingowe zdobyte za ten konkretny quiz
		public int RankingPoints { get; set; }
	}
}
