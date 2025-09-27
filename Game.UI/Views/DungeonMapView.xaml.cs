using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Game.UI.ViewModels;
using Game.Dungeon.Models;

namespace Game.UI.Views
{
    public partial class DungeonMapView : UserControl
    {
        public DungeonMapViewModel ViewModel { get; private set; } = new DungeonMapViewModel();
        private const double RoomScale = 0.5; // 1.0 = 1px pro Unit, 0.5 = 1px pro 2 Units
        private const int MinRoomSpacing = 40; // Mindestabstand zwischen Räumen
        private Dictionary<int, Point> _roomPositions = new();
        private Dictionary<(int x, int y), int> _gridToRoomId = new();
        private Dictionary<int, (int x, int y)> _roomIdToGrid = new();
        private Random _rnd = new Random(42); // Fester Seed für reproduzierbare Karten

        public DungeonMapView()
        {
            InitializeComponent();
            DataContext = ViewModel;
            DungeonCanvas.KeyDown += DungeonCanvas_KeyDown;
            DungeonCanvas.Loaded += (s, e) => DungeonCanvas.Focus();
        }

        public void LoadDungeon(DungeonModel dungeon)
        {
            ViewModel.Dungeon = dungeon;
            var startRoom = dungeon.Rooms.FirstOrDefault(r => r.Type == RoomType.Start);
            ViewModel.PlayerRoomId = startRoom?.Id ?? dungeon.Rooms.FirstOrDefault()?.Id ?? 0;
            LayoutAndDrawDungeon();
        }

        private void DungeonCanvas_KeyDown(object sender, KeyEventArgs e)
        {
            if (ViewModel.Dungeon == null) return;
            var currentRoom = ViewModel.Dungeon.Rooms.FirstOrDefault(r => r.Id == ViewModel.PlayerRoomId);
            if (currentRoom == null) return;
            int? nextRoomId = null;
            Direction? dir = e.Key switch
            {
                Key.W or Key.Up => Direction.North,
                Key.D or Key.Right => Direction.East,
                Key.S or Key.Down => Direction.South,
                Key.A or Key.Left => Direction.West,
                _ => null
            };
            if (dir.HasValue && currentRoom.DirectionalNeighbors.TryGetValue(dir.Value, out int neighborId))
            {
                nextRoomId = neighborId;
            }
            if (nextRoomId.HasValue)
            {
                ViewModel.PlayerRoomId = nextRoomId.Value;
                LayoutAndDrawDungeon();
            }
        }

        private void LayoutAndDrawDungeon()
        {
            DungeonCanvas.Children.Clear();
            if (ViewModel.Dungeon == null) return;
            _roomPositions.Clear();
            _gridToRoomId.Clear();
            _roomIdToGrid.Clear();
            // 2D-Layout: BFS ab Start-Raum, platziere Räume im Gitter anhand DirectionalNeighbors
            var startRoom = ViewModel.Dungeon.Rooms.FirstOrDefault(r => r.Type == RoomType.Start) ?? ViewModel.Dungeon.Rooms.FirstOrDefault();
            if (startRoom == null) return;
            var visited = new HashSet<int>();
            var queue = new Queue<(int roomId, int x, int y)>();
            queue.Enqueue((startRoom.Id, 0, 0));
            _gridToRoomId[(0, 0)] = startRoom.Id;
            _roomIdToGrid[startRoom.Id] = (0, 0);
            visited.Add(startRoom.Id);
            // Richtungsvektoren
            var dirVectors = new Dictionary<Direction, (int dx, int dy)>
            {
                { Direction.North, (0, -1) },
                { Direction.East, (1, 0) },
                { Direction.South, (0, 1) },
                { Direction.West, (-1, 0) }
            };
            while (queue.Count > 0)
            {
                var (roomId, x, y) = queue.Dequeue();
                var room = ViewModel.Dungeon.Rooms.First(r => r.Id == roomId);
                foreach (var kv in room.DirectionalNeighbors)
                {
                    var dir = kv.Key;
                    var neighborId = kv.Value;
                    if (visited.Contains(neighborId)) continue;
                    var (dx, dy) = dirVectors[dir];
                    var nx = x + dx;
                    var ny = y + dy;
                    // Finde freie Nachbarposition (falls durch Zyklen schon belegt)
                    while (_gridToRoomId.ContainsKey((nx, ny))) { nx += dx; ny += dy; }
                    _gridToRoomId[(nx, ny)] = neighborId;
                    _roomIdToGrid[neighborId] = (nx, ny);
                    queue.Enqueue((neighborId, nx, ny));
                    visited.Add(neighborId);
                }
            }
            // --- Raumgrößen und Positionen berechnen ---
            // Bestimme für jede Grid-Position die maximale Raumgröße in X/Y Richtung
            var gridRoomSizes = new Dictionary<(int x, int y), (double w, double h)>();
            foreach (var kv in _gridToRoomId)
            {
                var room = ViewModel.Dungeon.Rooms.First(r => r.Id == kv.Value);
                double w = Math.Max(room.Width * RoomScale, 80); // Mindestens 80px breit
                double h = Math.Max(room.Height * RoomScale, 80); // Mindestens 80px hoch
                gridRoomSizes[kv.Key] = (w, h);
            }
            // Berechne die Offsets für jede Grid-Position, sodass Räume nicht überlappen
            // Schritt 1: Spaltenbreiten und Zeilenhöhen bestimmen
            var allX = _gridToRoomId.Keys.Select(k => k.x).Distinct().OrderBy(x => x).ToList();
            var allY = _gridToRoomId.Keys.Select(k => k.y).Distinct().OrderBy(y => y).ToList();
            var colWidths = allX.Select(x => gridRoomSizes.Where(kv => kv.Key.x == x).Max(kv => kv.Value.w)).ToList();
            var rowHeights = allY.Select(y => gridRoomSizes.Where(kv => kv.Key.y == y).Max(kv => kv.Value.h)).ToList();
            // Schritt 2: Kumulative Offsets berechnen
            var colOffsets = new List<double> { 0 };
            for (int i = 1; i < colWidths.Count; i++)
                colOffsets.Add(colOffsets[i - 1] + colWidths[i - 1] + MinRoomSpacing);
            var rowOffsets = new List<double> { 0 };
            for (int i = 1; i < rowHeights.Count; i++)
                rowOffsets.Add(rowOffsets[i - 1] + rowHeights[i - 1] + MinRoomSpacing);
            // Schritt 3: Raum-Positionen berechnen
            foreach (var kv in _gridToRoomId)
            {
                int col = allX.IndexOf(kv.Key.x);
                int row = allY.IndexOf(kv.Key.y);
                var (w, h) = gridRoomSizes[kv.Key];
                double x = 50 + colOffsets[col];
                double y = 50 + rowOffsets[row];
                // Zentriere Raum in Zelle
                _roomPositions[kv.Value] = new Point(x, y);
            }
            // --- Canvas-Größe setzen ---
            double canvasWidth = 100 + colOffsets.Last() + colWidths.Last();
            double canvasHeight = 100 + rowOffsets.Last() + rowHeights.Last();
            DungeonCanvas.Width = canvasWidth;
            DungeonCanvas.Height = canvasHeight;
            // --- Korridore (Verbindungen) ---
            foreach (var room in ViewModel.Dungeon.Rooms)
            {
                var from = _roomPositions[room.Id];
                double fromW = Math.Max(room.Width * RoomScale, 80);
                double fromH = Math.Max(room.Height * RoomScale, 80);
                foreach (var toId in room.ConnectedRoomIds)
                {
                    if (_roomPositions.TryGetValue(toId, out var to) && room.Id < toId)
                    {
                        var toRoom = ViewModel.Dungeon.Rooms.First(r => r.Id == toId);
                        double toW = Math.Max(toRoom.Width * RoomScale, 80);
                        double toH = Math.Max(toRoom.Height * RoomScale, 80);
                        var door = new Line
                        {
                            X1 = from.X + fromW / 2,
                            Y1 = from.Y + fromH / 2,
                            X2 = to.X + toW / 2,
                            Y2 = to.Y + toH / 2,
                            Stroke = Brushes.SandyBrown,
                            StrokeThickness = 8,
                            Opacity = 0.5
                        };
                        DungeonCanvas.Children.Add(door);
                    }
                }
            }
            // --- Räume zeichnen ---
            foreach (var room in ViewModel.Dungeon.Rooms)
            {
                var pos = _roomPositions[room.Id];
                double w = Math.Max(room.Width * RoomScale, 80);
                double h = Math.Max(room.Height * RoomScale, 80);
                var rect = new Rectangle
                {
                    Width = w,
                    Height = h,
                    Fill = room.Id == ViewModel.PlayerRoomId ? Brushes.LightGreen : Brushes.Gray,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2,
                    RadiusX = 10,
                    RadiusY = 10
                };
                Canvas.SetLeft(rect, pos.X);
                Canvas.SetTop(rect, pos.Y);
                DungeonCanvas.Children.Add(rect);
                var label = new TextBlock
                {
                    Text = room.Type.ToString(),
                    Foreground = Brushes.Black,
                    FontWeight = FontWeights.Bold,
                    FontSize = 16
                };
                Canvas.SetLeft(label, pos.X + 10);
                Canvas.SetTop(label, pos.Y + h / 2 - 12);
                DungeonCanvas.Children.Add(label);
            }
            // --- Spieler ---
            if (_roomPositions.TryGetValue(ViewModel.PlayerRoomId, out var playerPos))
            {
                var playerRoom = ViewModel.Dungeon.Rooms.First(r => r.Id == ViewModel.PlayerRoomId);
                double w = Math.Max(playerRoom.Width * RoomScale, 80);
                double h = Math.Max(playerRoom.Height * RoomScale, 80);
                var ellipse = new Ellipse
                {
                    Width = 32,
                    Height = 32,
                    Fill = Brushes.Blue,
                    Stroke = Brushes.White,
                    StrokeThickness = 2,
                    Opacity = 0.9
                };
                Canvas.SetLeft(ellipse, playerPos.X + w / 2 - 16);
                Canvas.SetTop(ellipse, playerPos.Y + h / 2 - 16);
                DungeonCanvas.Children.Add(ellipse);

                // --- Scroll so that player is visible/centered ---
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (DungeonScrollViewer != null)
                    {
                        double playerCenterX = playerPos.X + w / 2;
                        double playerCenterY = playerPos.Y + h / 2;
                        double svWidth = DungeonScrollViewer.ViewportWidth;
                        double svHeight = DungeonScrollViewer.ViewportHeight;
                        double offsetX = Math.Max(0, playerCenterX - svWidth / 2);
                        double offsetY = Math.Max(0, playerCenterY - svHeight / 2);
                        AnimateScrollTo(offsetX, offsetY, 200);
                    }
                }), System.Windows.Threading.DispatcherPriority.Background);
            }
        }

        private void AnimateScrollTo(double targetX, double targetY, double durationMs = 200)
        {
            if (DungeonScrollViewer == null) return;
            var animX = new DoubleAnimation
            {
                From = DungeonScrollViewer.HorizontalOffset,
                To = targetX,
                Duration = TimeSpan.FromMilliseconds(durationMs),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };
            var animY = new DoubleAnimation
            {
                From = DungeonScrollViewer.VerticalOffset,
                To = targetY,
                Duration = TimeSpan.FromMilliseconds(durationMs),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };
            animX.Completed += (s, e) => DungeonScrollViewer.ScrollToHorizontalOffset(targetX);
            animY.Completed += (s, e) => DungeonScrollViewer.ScrollToVerticalOffset(targetY);
            DungeonScrollViewer.BeginAnimation(ScrollViewerBehavior.HorizontalOffsetProperty, animX);
            DungeonScrollViewer.BeginAnimation(ScrollViewerBehavior.VerticalOffsetProperty, animY);
        }

        // Hilfsklasse für animierbare Offsets
        public static class ScrollViewerBehavior
        {
            public static readonly DependencyProperty HorizontalOffsetProperty =
                DependencyProperty.RegisterAttached(
                    "HorizontalOffset",
                    typeof(double),
                    typeof(ScrollViewerBehavior),
                    new PropertyMetadata(0.0, OnHorizontalOffsetChanged));

            public static void SetHorizontalOffset(DependencyObject element, double value) => element.SetValue(HorizontalOffsetProperty, value);
            public static double GetHorizontalOffset(DependencyObject element) => (double)element.GetValue(HorizontalOffsetProperty);
            private static void OnHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                if (d is ScrollViewer sv)
                    sv.ScrollToHorizontalOffset((double)e.NewValue);
            }

            public static readonly DependencyProperty VerticalOffsetProperty =
                DependencyProperty.RegisterAttached(
                    "VerticalOffset",
                    typeof(double),
                    typeof(ScrollViewerBehavior),
                    new PropertyMetadata(0.0, OnVerticalOffsetChanged));

            public static void SetVerticalOffset(DependencyObject element, double value) => element.SetValue(VerticalOffsetProperty, value);
            public static double GetVerticalOffset(DependencyObject element) => (double)element.GetValue(VerticalOffsetProperty);
            private static void OnVerticalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                if (d is ScrollViewer sv)
                    sv.ScrollToVerticalOffset((double)e.NewValue);
            }
        }
    }
}