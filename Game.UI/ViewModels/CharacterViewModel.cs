using System.ComponentModel;
using System.Runtime.CompilerServices;
using Game.Character;

namespace Game.UI.ViewModels
{
    public class CharacterViewModel : INotifyPropertyChanged
    {
        private Krieger _currentCharacter;
        public Krieger CurrentCharacter
        {
            get => _currentCharacter;
            set { _currentCharacter = value; OnPropertyChanged(); OnPropertyChanged(null); }
        }

        public string Name => CurrentCharacter?.Name ?? "-";
        public int Level => CurrentCharacter?.Level ?? 0;
        public double Lebenspunkte => CurrentCharacter?.Lebenspunkte ?? 0;
        public double Erfahrung => CurrentCharacter?.Erfahrung ?? 0;
        // Weitere Properties für Ausrüstung, Effekte etc.

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
