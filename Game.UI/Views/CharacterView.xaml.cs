using System.Windows.Controls;
using Game.UI.ViewModels;

namespace Game.UI.Views
{
    public partial class CharacterView : UserControl
    {
        public CharacterViewModel ViewModel { get; } = new CharacterViewModel();
        public CharacterView()
        {
            InitializeComponent();
            DataContext = ViewModel;
        }
    }
}