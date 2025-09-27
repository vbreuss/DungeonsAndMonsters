using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Game.Character;
using Game.Dungeon.Models;
using Game.Dungeon.API;

namespace Game.UI.ViewModels
{
    public class CharacterViewModel : INotifyPropertyChanged
    {
        private Krieger _currentCharacter;
        public Krieger CurrentCharacter
        {
            get => _currentCharacter;
            set { _currentCharacter = value; OnPropertyChanged(); OnPropertyChanged(null); CommandManager.InvalidateRequerySuggested(); }
        }

        public string Name => CurrentCharacter?.Name ?? "-";
        public int Level => CurrentCharacter?.Level ?? 0;
        public double Lebenspunkte => CurrentCharacter?.Lebenspunkte ?? 0;
        public double Erfahrung => CurrentCharacter?.Erfahrung ?? 0;
        // Weitere Properties für Ausrüstung, Effekte etc.

        // Dungeon & Biome
        private DungeonModel _currentDungeon;
        public DungeonModel CurrentDungeon
        {
            get => _currentDungeon;
            set { _currentDungeon = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentBiome)); }
        }

        public string CurrentBiome => CurrentDungeon != null ? CurrentDungeon.Biome.ToString() : "-";

        public ICommand EnterDungeonCommand { get; }

        public event Action<DungeonModel> DungeonEntered;

        public CharacterViewModel()
        {
            EnterDungeonCommand = new RelayCommand(_ => EnterDungeon(), _ => CurrentCharacter != null);
        }

        private void EnterDungeon()
        {
            var random = new Random();
            int roomCount = random.Next(15, 31); // 15 bis 30 Räume
            int seed = random.Next();
            CurrentDungeon = DungeonApi.GenerateDungeon(seed, roomCount);
            DungeonEntered?.Invoke(CurrentDungeon);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
