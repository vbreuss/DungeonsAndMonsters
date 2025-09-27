using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Game.Character;

namespace Game.UI.ViewModels
{
    public class CreatePlayerViewModel : INotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public ICommand CreatePlayerCommand { get; }

        public event Action<Krieger> PlayerCreated;

        public CreatePlayerViewModel()
        {
            CreatePlayerCommand = new RelayCommand(_ => CreatePlayer(), _ => !string.IsNullOrWhiteSpace(Name));
        }

        private void CreatePlayer()
        {
            var player = new Krieger();
            player.Name = Name;
            PlayerCreated?.Invoke(player);
            Name = string.Empty;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
