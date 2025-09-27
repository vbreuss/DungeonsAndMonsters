using System.Windows;
using System.Windows.Controls;
using Game.UI.ViewModels;
using Game.Character;

namespace Game.UI.Views
{
    public partial class CreatePlayerView : UserControl
    {
        public event System.Action<Krieger> PlayerCreated;
        public CreatePlayerViewModel ViewModel { get; } = new CreatePlayerViewModel();

        public CreatePlayerView()
        {
            InitializeComponent();
            DataContext = ViewModel;
            ViewModel.PlayerCreated += player => PlayerCreated?.Invoke(player);
        }
    }
}
