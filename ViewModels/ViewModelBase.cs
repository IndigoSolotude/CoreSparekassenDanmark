using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Core.ViewModels
{
	public abstract class ViewModelBase : INotifyPropertyChanged  // Grundskabelon til vores ViewModels, så skærmen ved hvornår den skal opdatere sig selv
	{
		public event PropertyChangedEventHandler? PropertyChanged; // Klokken som brugerfladen lytter efter

		protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) // Giver skærmen besked om at en værdi er ændret 
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}