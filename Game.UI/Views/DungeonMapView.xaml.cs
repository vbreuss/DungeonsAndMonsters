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
using Game.Core;

namespace Game.UI.Views
{
    public partial class DungeonMapView : UserControl
    {
        public DungeonMapViewModel ViewModel { get; private set; } = new DungeonMapViewModel();
        private const double RoomScale = 0.5;
        private const int MinRoomSpacing = 40;
        private const int PlayerStep = 5;
        private const double PlayerSize = 32;
        private const double MinDoorWidth = PlayerSize * 2.5;
        private Dictionary<int, Point> _roomPositions = new();
        private Dictionary<(int x, int y), int> _gridToRoomId = new();
        private Dictionary<int, (int x, int y)> _roomIdToGrid = new();
        private Random _rnd = new Random(42);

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
            var start = startRoom ?? dungeon.Rooms.FirstOrDefault();
            if (start != null)
            {
                ViewModel.PlayerPosition = new PlayerPosition(start.Id, start.Width / 2, start.Height / 2);
            }
            LayoutAndDrawDungeon();
        }

        private void DungeonCanvas_KeyDown(object sender, KeyEventArgs e)
        {
            if (ViewModel.Dungeon == null || ViewModel.PlayerPosition == null) return;
            var currentRoom = ViewModel.Dungeon.Rooms.FirstOrDefault(r => r.Id == ViewModel.PlayerPosition.RoomId);
            if (currentRoom == null) return;
            
            int dx = 0, dy = 0;
            switch (e.Key)
            {
                case Key.W or Key.Up:
                    dy = -PlayerStep;
                    break;
                case Key.S or Key.Down:
                    dy = PlayerStep;
                    break;
                case Key.A or Key.Left:
                    dx = -PlayerStep;
                    break;
                case Key.D or Key.Right:
                    dx = PlayerStep;
                    break;
                default:
                    return;
            }
            
            int newX = Math.Max(0, Math.Min(currentRoom.Width - 1, ViewModel.PlayerPosition.X + dx));
            int newY = Math.Max(0, Math.Min(currentRoom.Height - 1, ViewModel.PlayerPosition.Y + dy));

            // Prüfe, ob eine Tür in der Nähe ist (großer Toleranzbereich)
            Door foundDoor = null;
            foreach (var door in currentRoom.Doors)
            {
                int tolerance = 5; // Großer Toleranzbereich
                if (Math.Abs(newX - door.X) <= tolerance && Math.Abs(newY - door.Y) <= tolerance)
                {
                    foundDoor = door;
                    break;
                }
            }
            
            if (foundDoor != null)
            {
                // Raum wechseln
                var nextRoom = ViewModel.Dungeon.Rooms.FirstOrDefault(r => r.Id == foundDoor.TargetRoomId);
                if (nextRoom != null)
                {
                    var entryDoor = nextRoom.Doors.FirstOrDefault(d => d.TargetRoomId == currentRoom.Id);
                    if (entryDoor != null)
                    {
                        ViewModel.PlayerPosition = new PlayerPosition(nextRoom.Id, entryDoor.X, entryDoor.Y);
                    }
                    else
                    {
                        ViewModel.PlayerPosition = new PlayerPosition(nextRoom.Id, nextRoom.Width / 2, nextRoom.Height / 2);
                    }
                    LayoutAndDrawDungeon();
                    return;
                }
            }
            
            // Normale Bewegung
            ViewModel.PlayerPosition = new PlayerPosition(currentRoom.Id, newX, newY);
            LayoutAndDrawDungeon();
        }

        private void LayoutAndDrawDungeon()
        {
            DungeonCanvas.Children.Clear();
            if (ViewModel.Dungeon == null) return;
            _roomPositions.Clear();
            _gridToRoomId.Clear();
            _roomIdToGrid.Clear();
            
            var startRoom = ViewModel.Dungeon.Rooms.FirstOrDefault(r => r.Type == RoomType.Start) ?? ViewModel.Dungeon.Rooms.FirstOrDefault();
            if (startRoom == null) return;
            
            var visited = new HashSet<int>();
            var queue = new Queue<(int roomId, int x, int y)>();
            queue.Enqueue((startRoom.Id, 0, 0));
            _gridToRoomId[(0, 0)] = startRoom.Id;
            _roomIdToGrid[startRoom.Id] = (0, 0);
            visited.Add(startRoom.Id);
            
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
                    while (_gridToRoomId.ContainsKey((nx, ny))) { nx += dx; ny += dy; }
                    _gridToRoomId[(nx, ny)] = neighborId;
                    _roomIdToGrid[neighborId] = (nx, ny);
                    queue.Enqueue((neighborId, nx, ny));
                    visited.Add(neighborId);
                }
            }
            
            var gridRoomSizes = new Dictionary<(int x, int y), (double w, double h)>();
            foreach (var kv in _gridToRoomId)
            {
                var room = ViewModel.Dungeon.Rooms.First(r => r.Id == kv.Value);
                double w = Math.Max(room.Width * RoomScale, 80);
                double h = Math.Max(room.Height * RoomScale, 80);
                gridRoomSizes[kv.Key] = (w, h);
            }
            
            var allX = _gridToRoomId.Keys.Select(k => k.x).Distinct().OrderBy(x => x).ToList();
            var allY = _gridToRoomId.Keys.Select(k => k.y).Distinct().OrderBy(y => y).ToList();
            var colWidths = allX.Select(x => gridRoomSizes.Where(kv => kv.Key.x == x).Max(kv => kv.Value.w)).ToList();
            var rowHeights = allY.Select(y => gridRoomSizes.Where(kv => kv.Key.y == y).Max(kv => kv.Value.h)).ToList();
            
            var colOffsets = new List<double> { 0 };
            for (int i = 1; i < colWidths.Count; i++)
                colOffsets.Add(colOffsets[i - 1] + colWidths[i - 1] + MinRoomSpacing);
            var rowOffsets = new List<double> { 0 };
            for (int i = 1; i < rowHeights.Count; i++)
                rowOffsets.Add(rowOffsets[i - 1] + rowHeights[i - 1] + MinRoomSpacing);
                
            foreach (var kv in _gridToRoomId)
            {
                int col = allX.IndexOf(kv.Key.x);
                int row = allY.IndexOf(kv.Key.y);
                double x = 50 + colOffsets[col];
                double y = 50 + rowOffsets[row];
                _roomPositions[kv.Value] = new Point(x, y);
            }
            
            double canvasWidth = 100 + colOffsets.Last() + colWidths.Last();
            double canvasHeight = 100 + rowOffsets.Last() + rowHeights.Last();
            DungeonCanvas.Width = canvasWidth;
            DungeonCanvas.Height = canvasHeight;
            
            // Korridore zeichnen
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
                        var corridor = new Line
                        {
                            X1 = from.X + fromW / 2,
                            Y1 = from.Y + fromH / 2,
                            X2 = to.X + toW / 2,
                            Y2 = to.Y + toH / 2,
                            Stroke = Brushes.SandyBrown,
                            StrokeThickness = Math.Max(MinDoorWidth, 20),
                            Opacity = 0.7
                        };
                        DungeonCanvas.Children.Add(corridor);
                    }
                }
            }
            
            // Räume zeichnen
            foreach (var room in ViewModel.Dungeon.Rooms)
            {
                var pos = _roomPositions[room.Id];
                double w = Math.Max(room.Width * RoomScale, 80);
                double h = Math.Max(room.Height * RoomScale, 80);
                
                var rect = new Rectangle
                {
                    Width = w,
                    Height = h,
                    Fill = (ViewModel.PlayerPosition != null && room.Id == ViewModel.PlayerPosition.RoomId) ? Brushes.LightGreen : Brushes.Gray,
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

                // Türen zeichnen
                foreach (var door in room.Doors)
                {
                    double doorX = pos.X + (door.X / (double)room.Width) * w;
                    double doorY = pos.Y + (door.Y / (double)room.Height) * h;
                    
                    double doorW = MinDoorWidth;
                    double doorH = 16;
                    
                    if (door.X == 0 || door.X == room.Width - 1)
                    {
                        doorW = 16;
                        doorH = MinDoorWidth;
                    }
                    
                    var doorRect = new Rectangle
                    {
                        Width = doorW,
                        Height = doorH,
                        Fill = Brushes.Gold,
                        Stroke = Brushes.DarkGoldenrod,
                        StrokeThickness = 3,
                        RadiusX = 4,
                        RadiusY = 4,
                        Opacity = 0.9
                    };
                    Canvas.SetLeft(doorRect, doorX - doorW / 2);
                    Canvas.SetTop(doorRect, doorY - doorH / 2);
                    DungeonCanvas.Children.Add(doorRect);
                    
                    var glowEllipse = new Ellipse
                    {
                        Width = Math.Max(doorW, doorH) + 20,
                        Height = Math.Max(doorW, doorH) + 20,
                        Fill = new RadialGradientBrush
                        {
                            GradientStops = new GradientStopCollection
                            {
                                new GradientStop(Colors.Yellow, 0),
                                new GradientStop(Colors.Transparent, 1)
                            }
                        },
                        Opacity = 0.3
                    };
                    Canvas.SetLeft(glowEllipse, doorX - (Math.Max(doorW, doorH) + 20) / 2);
                    Canvas.SetTop(glowEllipse, doorY - (Math.Max(doorW, doorH) + 20) / 2);
                    DungeonCanvas.Children.Add(glowEllipse);
                }
            }
            
            // Spieler zeichnen
            if (ViewModel.PlayerPosition != null && _roomPositions.TryGetValue(ViewModel.PlayerPosition.RoomId, out var playerPos))
            {
                var playerRoom = ViewModel.Dungeon.Rooms.First(r => r.Id == ViewModel.PlayerPosition.RoomId);
                double w = Math.Max(playerRoom.Width * RoomScale, 80);
                double h = Math.Max(playerRoom.Height * RoomScale, 80);
                double px = playerPos.X + (ViewModel.PlayerPosition.X / (double)playerRoom.Width) * w;
                double py = playerPos.Y + (ViewModel.PlayerPosition.Y / (double)playerRoom.Height) * h;
                
                var ellipse = new Ellipse
                {
                    Width = PlayerSize,
                    Height = PlayerSize,
                    Fill = Brushes.Blue,
                    Stroke = Brushes.White,
                    StrokeThickness = 2,
                    Opacity = 0.9
                };
                Canvas.SetLeft(ellipse, px - PlayerSize / 2);
                Canvas.SetTop(ellipse, py - PlayerSize / 2);
                DungeonCanvas.Children.Add(ellipse);

                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (DungeonScrollViewer != null)
                    {
                        double playerCenterX = px;
                        double playerCenterY = py;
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