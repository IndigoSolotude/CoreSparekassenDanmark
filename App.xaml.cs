using System.Windows;
using Core.ViewModels;

namespace Core
{
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			var mainViewModel = new MainViewModel(); // Repositories oprettes først, når brugeren er logget ind

			var mainWindow = new MainWindow { DataContext = mainViewModel };
			mainWindow.Show();
		}
	}
}