using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace Quizex
{
	internal class Program : MauiApplication
	{
		protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

		// punkt wejścia aplikacji na Tizen
		static void Main(string[] args)
		{
			var app = new Program();
			app.Run(args);
		}
	}
}
