using Core.Models;
using Core.Repositories;
using Core.ViewModels;
using System.Windows;

namespace Core
{
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			// MIDLERTIDIGT: kun employee-repository er falsk, de ni andre er null
			var mainViewModel = new MainViewModel(
				null!, null!, null!, null!, null!, null!, null!, null!, null!,
				new TempEmployeeRepository());

			var mainWindow = new MainWindow { DataContext = mainViewModel };
			mainWindow.Show();
		}
	}

	
	public class TempEmployeeRepository : IEmployeeRepository
	{
		public Employee? GetByUsername(string username)
		{
			if (username == "test")
			{
				return new Employee(1, 1, "Test", "Bruger", "test@sparekassen.dk",
					"12345678", "Rådgiver", "test",
					"ECD71870D1963316A97E3AC3408C9835AD8CF0F3C1BC703527C30265534F75AE");
			}

			return null;
		}                                  

		public void Add(Employee employee) => throw new NotImplementedException();
		public Employee? GetById(int id) => throw new NotImplementedException();
		public List<Employee> GetAll() => throw new NotImplementedException();
		public void Update(Employee employee) => throw new NotImplementedException();
		public void Delete(int id) => throw new NotImplementedException();

	}
}