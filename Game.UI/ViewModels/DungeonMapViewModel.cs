using System.ComponentModel;
using System.Runtime.CompilerServices;
using Game.Dungeon.Models;
using Game.Core;

namespace Game.UI.ViewModels
{
    public class DungeonMapViewModel : INotifyPropertyChanged
    {
        private DungeonModel _dungeon;
        public DungeonModel Dungeon
        {
            get => _dungeon;
            set { _dungeon = value; OnPropertyChanged(); }
        }

        private PlayerPosition _playerPosition;
        public PlayerPosition PlayerPosition
        {
            get => _playerPosition;
            set { _playerPosition = value; OnPropertyChanged(); }
        }

        public DungeonMapViewModel() { }
        public DungeonMapViewModel(DungeonModel dungeon)
        {
            Dungeon = dungeon;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
