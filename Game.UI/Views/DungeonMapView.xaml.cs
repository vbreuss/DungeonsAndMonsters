using System.Windows.Controls;
using Game.UI.ViewModels;
using Game.Dungeon.Models;

namespace Game.UI.Views
{
    public partial class DungeonMapView : UserControl
    {
        public DungeonMapViewModel ViewModel { get; private set; } = new DungeonMapViewModel();
        public DungeonMapView()
        {
            InitializeComponent();
            DataContext = ViewModel;
        }
        public void LoadDungeon(DungeonModel dungeon)
        {
            ViewModel.Dungeon = dungeon;
        }
    }
}