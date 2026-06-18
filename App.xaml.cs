namespace Quizex
{
	public partial class App : Application
	{
		// konstruktor startowy aplikacji, ustawianie powłoki jako głównego widoku
		public App()
		{
			InitializeComponent();

			MainPage = new AppShell();
		}
	}
}
