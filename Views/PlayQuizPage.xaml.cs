using Quizex.Models;
using Quizex.Services;

namespace Quizex.Views
{
	[QueryProperty(nameof(QuizId), "QuizId")]
	public partial class PlayQuizPage : ContentPage
	{
		private readonly QuizService quizService;

		private Quiz? currentQuiz;
		private List<Question> questions = new();
		private int currentQuestionIndex;
		private int score;

		// identyfikator quizu, przekazywany z listy quizów podczas nawigacji
		public int QuizId { get; set; }

		public PlayQuizPage(QuizService quizService)
		{
			InitializeComponent();

			this.quizService = quizService;
		}

		// pobieranie quizu i pytań, gdy ekran jest gotowy
		protected override async void OnAppearing()
		{
			base.OnAppearing();

			currentQuiz = await quizService.GetQuizByIdAsync(QuizId);
			questions = await quizService.GetQuestionsForQuizAsync(QuizId);

			currentQuestionIndex = 0;
			score = 0;

			QuizTitleLabel.Text = currentQuiz?.Title ?? "Quiz";

			ShowCurrentQuestion();
		}

		// wyświetlanie aktualnego pytania razem z odpowiedziami
		private void ShowCurrentQuestion()
		{
			if (currentQuestionIndex >= questions.Count)
			{
				NavigateToResult();
				return;
			}

			var question = questions[currentQuestionIndex];

			ProgressLabel.Text = $"Question {currentQuestionIndex + 1} of {questions.Count}";
			QuestionLabel.Text = question.Text;

			OptionAButton.Text = question.OptionA;
			OptionBButton.Text = question.OptionB;
			OptionCButton.Text = question.OptionC;
			OptionDButton.Text = question.OptionD;

			// przywracanie domyślnego kolorowania przycisków przed kolejnym pytaniem
			ResetButtonColors();
		}

		// obsługa kliknięcia w jedną z czterech odpowiedzi
		private async void OnOptionClicked(object sender, EventArgs e)
		{
			if (sender is not Button clickedButton)
				return;

			var question = questions[currentQuestionIndex];
			var selectedIndex = GetIndexFromButton(clickedButton);

			// blokowanie kolejnych kliknięć, dopóki pytanie nie zostanie zamknięte
			SetButtonsEnabled(false);

			if (selectedIndex == question.CorrectOptionIndex)
			{
				score++;
				clickedButton.BackgroundColor = Colors.MediumSeaGreen;
			}
			else
			{
				clickedButton.BackgroundColor = Colors.IndianRed;
				HighlightCorrectAnswer(question.CorrectOptionIndex);
			}

			// krótka pauza, żeby gracz zobaczył kolor odpowiedzi
			await Task.Delay(700);

			currentQuestionIndex++;

			SetButtonsEnabled(true);

			ShowCurrentQuestion();
		}

		// pokolorowanie poprawnej odpowiedzi na zielono, gdy gracz się pomylił
		private void HighlightCorrectAnswer(int correctIndex)
		{
			var correctButton = GetButtonFromIndex(correctIndex);
			correctButton.BackgroundColor = Colors.MediumSeaGreen;
		}

		// przywracanie domyślnego koloru wszystkich przycisków z odpowiedziami
		private void ResetButtonColors()
		{
			var defaultColor = (Color)Application.Current!.Resources["Primary"];

			OptionAButton.BackgroundColor = defaultColor;
			OptionBButton.BackgroundColor = defaultColor;
			OptionCButton.BackgroundColor = defaultColor;
			OptionDButton.BackgroundColor = defaultColor;
		}

		// blokowanie albo odblokowywanie przycisków z odpowiedziami
		private void SetButtonsEnabled(bool isEnabled)
		{
			OptionAButton.IsEnabled = isEnabled;
			OptionBButton.IsEnabled = isEnabled;
			OptionCButton.IsEnabled = isEnabled;
			OptionDButton.IsEnabled = isEnabled;
		}

		// zamiana klikniętego przycisku na numer odpowiedzi
		private int GetIndexFromButton(Button button)
		{
			if (button == OptionAButton) return 0;
			if (button == OptionBButton) return 1;
			if (button == OptionCButton) return 2;
			return 3;
		}

		// zamiana numeru odpowiedzi na odpowiadający mu przycisk
		private Button GetButtonFromIndex(int index) => index switch
		{
			0 => OptionAButton,
			1 => OptionBButton,
			2 => OptionCButton,
			_ => OptionDButton
		};

		// przejście do ekranu wyników po rozwiązaniu wszystkich pytań
		private async void NavigateToResult()
		{
			var navigationParameter = new Dictionary<string, object>
			{
				{ "QuizId", QuizId },
				{ "QuizTitle", currentQuiz?.Title ?? string.Empty },
				{ "Score", score },
				{ "TotalQuestions", questions.Count }
			};

			await Shell.Current.GoToAsync(nameof(ResultPage), navigationParameter);
		}
	}
}
