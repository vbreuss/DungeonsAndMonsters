using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Game.UI.ViewModels;
using Game.Dungeon.Models;

namespace Game.UI.Views
{
    public partial class DungeonMapView : UserControl
    {
        public DungeonMapViewModel ViewModel { get; private set; } = new DungeonMapViewModel();
        private const int RoomSize = 50;
        private const int RoomSpacing = 80;
        private Dictionary<int, Point> _roomPositions = new();
        private Dictionary<(int x, int y), int> _gridToRoomId = new();
        private Dictionary<int, (int x, int y)> _roomIdToGrid = new();
        private Dictionary<int, Point> _roomRandomOffset = new();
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
            if (!_roomIdToGrid.TryGetValue(currentRoom.Id, out var gridPos)) return;
            (int x, int y) = gridPos;
            int? nextRoomId = null;
            (int dx, int dy) = e.Key switch
            {
                Key.W => (0, -1),
                Key.S => (0, 1),
                Key.A => (-1, 0),
                Key.D => (1, 0),
                _ => (0, 0)
            };
            if (dx != 0 || dy != 0)
            {
                var target = (x + dx, y + dy);
                if (_gridToRoomId.TryGetValue(target, out int neighborId) && currentRoom.ConnectedRoomIds.Contains(neighborId))
                {
                    nextRoomId = neighborId;
                }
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
            _roomRandomOffset.Clear();
            // 2D-Layout: BFS ab Start-Raum, platziere Räume im Gitter
            var startRoom = ViewModel.Dungeon.Rooms.FirstOrDefault(r => r.Type == RoomType.Start) ?? ViewModel.Dungeon.Rooms.FirstOrDefault();
            if (startRoom == null) return;
            var visited = new HashSet<int>();
            var queue = new Queue<(int roomId, int x, int y)>();
            queue.Enqueue((startRoom.Id, 0, 0));
            _gridToRoomId[(0, 0)] = startRoom.Id;
            _roomIdToGrid[startRoom.Id] = (0, 0);
            visited.Add(startRoom.Id);
            // Richtungen: N, E, S, W
            (int dx, int dy)[] directions = { (0, -1), (1, 0), (0, 1), (-1, 0) };
            while (queue.Count > 0)
            {
                var (roomId, x, y) = queue.Dequeue();
                var room = ViewModel.Dungeon.Rooms.First(r => r.Id == roomId);
                int dirIdx = 0;
                foreach (var neighborId in room.ConnectedRoomIds)
                {
                    if (visited.Contains(neighborId)) { dirIdx++; continue; }
                    var (dx, dy) = directions[dirIdx % 4];
                    var nx = x + dx;
                    var ny = y + dy;
                    // Finde freie Nachbarposition
                    while (_gridToRoomId.ContainsKey((nx, ny))) { nx += dx; ny += dy; }
                    _gridToRoomId[(nx, ny)] = neighborId;
                    _roomIdToGrid[neighborId] = (nx, ny);
                    queue.Enqueue((neighborId, nx, ny));
                    visited.Add(neighborId);
                    dirIdx++;
                }
            }
            // Mapping von Grid zu Canvas-Koordinaten mit organischem Offset
            int minX = _gridToRoomId.Keys.Min(p => p.x);
            int minY = _gridToRoomId.Keys.Min(p => p.y);
            int offsetX = -minX;
            int offsetY = -minY;
            foreach (var kv in _gridToRoomId)
            {
                var (gx, gy) = kv.Key;
                // Organischer Offset: zufällig, aber für jeden Raum fixiert (Seed = RaumId)
                int seed = kv.Value * 1000 + gx * 100 + gy;
                var rnd = new Random(seed);
                double ox = rnd.Next(-20, 21);
                double oy = rnd.Next(-20, 21);
                var pos = new Point(50 + (gx + offsetX) * RoomSpacing + ox, 50 + (gy + offsetY) * RoomSpacing + oy);
                _roomPositions[kv.Value] = pos;
                _roomRandomOffset[kv.Value] = new Point(ox, oy);
            }
            // Türen (Verbindungen)
            foreach (var room in ViewModel.Dungeon.Rooms)
            {
                var from = _roomPositions[room.Id];
                foreach (var toId in room.ConnectedRoomIds)
                {
                    if (_roomPositions.TryGetValue(toId, out var to) && room.Id < toId)
                    {
                        var door = new Line
                        {
                            X1 = from.X + RoomSize / 2,
                            Y1 = from.Y + RoomSize / 2,
                            X2 = to.X + RoomSize / 2,
                            Y2 = to.Y + RoomSize / 2,
                            Stroke = Brushes.SandyBrown,
                            StrokeThickness = 8,
                            Opacity = 0.5
                        };
                        DungeonCanvas.Children.Add(door);
                    }
                }
            }
            // Räume
            foreach (var room in ViewModel.Dungeon.Rooms)
            {
                var pos = _roomPositions[room.Id];
                var rect = new Rectangle
                {
                    Width = RoomSize,
                    Height = RoomSize,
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
                    FontSize = 12
                };
                Canvas.SetLeft(label, pos.X + 5);
                Canvas.SetTop(label, pos.Y + RoomSize / 2 - 8);
                DungeonCanvas.Children.Add(label);
            }
            // Spieler
            if (_roomPositions.TryGetValue(ViewModel.PlayerRoomId, out var playerPos))
            {
                var ellipse = new Ellipse
                {
                    Width = 24,
                    Height = 24,
                    Fill = Brushes.Blue,
                    Stroke = Brushes.White,
                    StrokeThickness = 2,
                    Opacity = 0.9
                };
                Canvas.SetLeft(ellipse, playerPos.X + RoomSize / 2 - 12 + 10);
                Canvas.SetTop(ellipse, playerPos.Y + RoomSize / 2 - 12 + 20);
                DungeonCanvas.Children.Add(ellipse);
            }
        }
    }
}