using System.ComponentModel;
using System.Runtime.CompilerServices;
using Game.Dungeon.Models;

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

        private int _playerRoomId;
        public int PlayerRoomId
        {
            get => _playerRoomId;
            set { _playerRoomId = value; OnPropertyChanged(); }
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
