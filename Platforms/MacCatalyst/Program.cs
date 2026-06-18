using ObjCRuntime;
using UIKit;

namespace Quizex
{
	public class Program
	{
		// punkt wejścia aplikacji na Mac Catalyst
		static void Main(string[] args)
		{
			UIApplication.Main(args, null, typeof(AppDelegate));
		}
	}
}
