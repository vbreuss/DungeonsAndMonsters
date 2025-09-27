using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Game.UI.Views;
using Game.UI.ViewModels;
using Game.Character;
using Game.Dungeon.Models;
using Game.Data;

namespace Game.UI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private CharacterView _characterView;
    private CreatePlayerView _createPlayerView;
    private DungeonMapView _dungeonMapView;
    private TabControl _tabControl;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        _tabControl = (TabControl)Content;
        _characterView = FindTabContent<CharacterView>(_tabControl, 0);
        _dungeonMapView = FindTabContent<DungeonMapView>(_tabControl, 2);
        _createPlayerView = FindTabContent<CreatePlayerView>(_tabControl, 4);
        if (_createPlayerView != null)
        {
            _createPlayerView.PlayerCreated += OnPlayerCreated;
        }
        if (_characterView?.ViewModel != null)
        {
            _characterView.ViewModel.DungeonEntered += OnDungeonEntered;
            // Spieler beim Start laden
            var loadedPlayer = PlayerSaveService.LoadPlayer();
            if (loadedPlayer != null)
            {
                _characterView.ViewModel.CurrentCharacter = loadedPlayer;
            }
        }
    }

    private void OnPlayerCreated(Krieger newPlayer)
    {
        if (_characterView?.ViewModel != null)
        {
            _characterView.ViewModel.CurrentCharacter = newPlayer;
            // Spieler speichern
            PlayerSaveService.SavePlayer(newPlayer);
        }
        // Tab auf Charakter umschalten
        _tabControl.SelectedIndex = 0;
    }

    private void OnDungeonEntered(DungeonModel dungeon)
    {
        if (_dungeonMapView != null)
        {
            _dungeonMapView.LoadDungeon(dungeon);
            _tabControl.SelectedIndex = 2;
        }
    }

    private T FindTabContent<T>(TabControl tabControl, int tabIndex) where T : class
    {
        if (tabControl.Items.Count > tabIndex)
        {
            var tab = tabControl.Items[tabIndex] as TabItem;
            if (tab?.Content is T t)
                return t;
        }
        return null;
    }
}