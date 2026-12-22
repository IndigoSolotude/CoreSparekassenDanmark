using System.Windows.Input;

namespace Core.Commands
{
	public class RelayCommand : ICommand // Binder UI-Handlinger til vores metoder (MVVM strukturen)
	{
		private readonly Action<object?> _execute; // Vi executer en handling
		private readonly Predicate<object?>? _canExecute; // Tilladelse/betingelse for om handlingen på executes

		public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) // Initialiserer vores RelayCommand
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public event EventHandler? CanExecuteChanged // Opdaterer vores UI automatisk
		{
			add => CommandManager.RequerySuggested += value;
			remove => CommandManager.RequerySuggested -= value;
		}

		public bool CanExecute(object? parameter) // Her tjekker vi om vores RelayCommand må køres
		{
			return _canExecute == null || _canExecute(parameter);
		}

		public void Execute(object? parameter) // Kører vores Execute automatisk
		{
			_execute(parameter);
		}
	}
}