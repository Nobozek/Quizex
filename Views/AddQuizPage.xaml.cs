using System.Collections.ObjectModel;
using Quizex.Models;
using Quizex.Services;

namespace Quizex.Views
{
	public partial class AddQuizPage : ContentPage
	{
		private readonly QuizService quizService;
		private readonly AuthService authService;

		// lista pytań wpisywanych przez użytkownika w formularzu
		private readonly ObservableCollection<QuestionInput> questions = new();

		public AddQuizPage(QuizService quizService, AuthService authService)
		{
			InitializeComponent();

			this.quizService = quizService;
			this.authService = authService;

			QuestionsCollectionView.ItemsSource = questions;

			// dodawanie jednego pustego pytania od razu po otwarciu formularza
			AddEmptyQuestion();
		}

		// dodawanie kolejnego pustego pytania do listy
		private void OnAddQuestionClicked(object sender, EventArgs e)
		{
			AddEmptyQuestion();
		}

		// tworzenie nowego, puste pytania i numerowanie go w kolejności
		private void AddEmptyQuestion()
		{
			questions.Add(new QuestionInput
			{
				Number = questions.Count + 1
			});
		}

		// walidowanie i zapisywanie nowego quizu razem z pytaniami
		private async void OnSaveQuizClicked(object sender, EventArgs e)
		{
			ErrorLabel.IsVisible = false;

			var title = TitleEntry.Text ?? string.Empty;
			var description = DescriptionEditor.Text ?? string.Empty;

			if (string.IsNullOrWhiteSpace(title))
			{
				ShowError("Please enter a quiz title.");
				return;
			}

			if (questions.Count == 0)
			{
				ShowError("Please add at least one question.");
				return;
			}

			var questionEntities = new List<Question>();

			foreach (var question in questions)
			{
				if (string.IsNullOrWhiteSpace(question.Text)
					|| string.IsNullOrWhiteSpace(question.OptionA)
					|| string.IsNullOrWhiteSpace(question.OptionB)
					|| string.IsNullOrWhiteSpace(question.OptionC)
					|| string.IsNullOrWhiteSpace(question.OptionD))
				{
					ShowError($"Please fill in every field for question {question.Number}.");
					return;
				}

				questionEntities.Add(new Question
				{
					Text = question.Text,
					OptionA = question.OptionA,
					OptionB = question.OptionB,
					OptionC = question.OptionC,
					OptionD = question.OptionD,
					CorrectOptionIndex = MapCorrectOptionToIndex(question.CorrectOption)
				});
			}

			var quiz = new Quiz
			{
				Title = title,
				Description = description,
				AuthorId = authService.CurrentUser?.Id ?? 0,
				AuthorUsername = authService.CurrentUser?.Username ?? "Unknown"
			};

			await quizService.AddQuizAsync(quiz, questionEntities);

			await Shell.Current.GoToAsync("..");
		}

		// zamiana literki wybranej w pickerze na indeks liczbowy odpowiedzi
		private static int MapCorrectOptionToIndex(string letter) => letter switch
		{
			"A" => 0,
			"B" => 1,
			"C" => 2,
			"D" => 3,
			_ => 0
		};

		// wyświetlanie komunikatu o błędzie walidacji formularza
		private void ShowError(string message)
		{
			ErrorLabel.Text = message;
			ErrorLabel.IsVisible = true;
		}
	}
}
