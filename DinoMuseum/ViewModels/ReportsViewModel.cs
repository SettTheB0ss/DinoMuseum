using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DinoMuseum.Data;
using DinoMuseum.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace DinoMuseum.ViewModels
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<RouteInfo> _routes;
        [ObservableProperty] private ObservableCollection<ExhibitPopularity> _exhibitPopularity;
        [ObservableProperty] private ObservableCollection<TourStatistics> _tourStatistics;
        [ObservableProperty] private RouteInfo? _selectedRoute;
        [ObservableProperty] private bool _isLegendVisible;
        [ObservableProperty] private Geometry? _routePathData;
        [ObservableProperty] private ObservableCollection<MapMarker> _mapMarkers = new();


        public int[] TourCounts { get; set; } = new int[6];
        public string[] MonthLabels { get; set; } = new string[6];
        public System.Windows.Media.PointCollection TourLinePoints { get; private set; }
        public ObservableCollection<ChartPoint> ChartPoints { get; private set; } = new ObservableCollection<ChartPoint>();
        public string LinePointsString { get; private set; }
        public class ChartPoint
        {
            public double X { get; set; }
            public double Y { get; set; }
            public int Value { get; set; }
            public string Month { get; set; }
        }

        public partial class MapMarker : ObservableObject
        {
            private string _name = "";
            private double _x;
            private double _y;
            private string _hall = "";
            private bool _isHighlighted;
            private string _markerColor = "#E8D5B5";
            private double _markerOpacity = 0.3;

            public string Name
            {
                get => _name;
                set => SetProperty(ref _name, value);
            }

            public double X
            {
                get => _x;
                set => SetProperty(ref _x, value);
            }

            public double Y
            {
                get => _y;
                set => SetProperty(ref _y, value);
            }

            public string Hall
            {
                get => _hall;
                set => SetProperty(ref _hall, value);
            }

            public bool IsHighlighted
            {
                get => _isHighlighted;
                set => SetProperty(ref _isHighlighted, value);
            }

            public string MarkerColor
            {
                get => _markerColor;
                set => SetProperty(ref _markerColor, value);
            }

            public double MarkerOpacity
            {
                get => _markerOpacity;
                set => SetProperty(ref _markerOpacity, value);
            }
        }
        public PointCollection TrendLinePoints { get; } = new PointCollection();
        public ReportsViewModel()
        {
            _db = new AppDbContext();
            _db.Database.EnsureCreated();

            Routes = new ObservableCollection<RouteInfo>();
            ExhibitPopularity = new ObservableCollection<ExhibitPopularity>();
            TourStatistics = new ObservableCollection<TourStatistics>();


            LoadData();
            ResetMarkers();
        }

        private void LoadData()
        {
            LoadRoutes();
            LoadExhibitPopularity();
            LoadTourStatistics();
        }

        private void LoadRoutes()
        {
            Routes.Clear();
            var routes = _db.Routes.ToList();

            foreach (var route in routes)
            {
                int exhibitCount = CountExhibitsInRoute(route.Halls);
                Routes.Add(new RouteInfo
                {
                    Id = route.Id,
                    Name = route.Name,
                    Duration = route.Duration,
                    ExhibitCount = exhibitCount,
                    Halls = route.Halls
                });
            }
        }

        private int CountExhibitsInRoute(string halls)
        {
            if (string.IsNullOrEmpty(halls)) return 0;
            return halls.Split(new[] { "→" }, StringSplitOptions.None).Length;
        }

        private void LoadExhibitPopularity()
        {
            ExhibitPopularity.Clear();
            var tours = _db.Tours.Where(t => t.Date < DateTime.Today).ToList();
            var exhibits = _db.Exhibits.ToList();

            foreach (var exhibit in exhibits)
            {
                var exhibitTours = tours.Where(t =>
                    t.RouteDetails != null &&
                    t.RouteDetails.Contains(exhibit.Hall, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                int totalParticipants = exhibitTours.Sum(t => t.MaxParticipants);

                System.Diagnostics.Debug.WriteLine($"{exhibit.Name}: Hall='{exhibit.Hall}', Найдено экскурсий: {exhibitTours.Count}, Участников: {totalParticipants}");

                ExhibitPopularity.Add(new ExhibitPopularity
                {
                    ExhibitName = exhibit.Name,
                    Views = totalParticipants
                });
            }

            var sorted = ExhibitPopularity.OrderByDescending(e => e.Views).ToList();
            ExhibitPopularity.Clear();
            foreach (var item in sorted)
                ExhibitPopularity.Add(item);
        }

        private void LoadTourStatistics()
        {
            TourStatistics.Clear();
            var today = DateTime.Today;
            var allTours = _db.Tours.ToList();

            System.Diagnostics.Debug.WriteLine($"\n=== СТАТИСТИКА ЭКСКУРСИЙ ===");
            System.Diagnostics.Debug.WriteLine($"Всего экскурсий в БД: {allTours.Count}");
            System.Diagnostics.Debug.WriteLine($"Сегодня: {today:dd.MM.yyyy}");

            string[] monthNames = { "Янв", "Фев", "Мар", "Апр", "Май", "Июн", "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек" };

            for (int i = 5; i >= 0; i--)
            {
                var monthDate = today.AddMonths(-i);
                var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
                var monthEnd = monthStart.AddMonths(1);

                var monthTours = allTours.Where(t =>
                    t.Date >= monthStart && t.Date < monthEnd && t.Date < today
                ).ToList();

                int completedTours = monthTours.Count;

                System.Diagnostics.Debug.WriteLine($"\n{monthNames[monthDate.Month - 1]} {monthDate.Year}:");
                System.Diagnostics.Debug.WriteLine($"  Период: {monthStart:dd.MM} - {monthEnd.AddDays(-1):dd.MM}");
                System.Diagnostics.Debug.WriteLine($"  Найдено экскурсий: {completedTours}");
                foreach (var tour in monthTours)
                {
                    System.Diagnostics.Debug.WriteLine($"    - {tour.Title} ({tour.Date:dd.MM}, {tour.GuideName})");
                }

                TourStatistics.Add(new TourStatistics
                {
                    Month = monthNames[monthDate.Month - 1],
                    TourCount = completedTours,
                    MonthDate = monthDate,
                    Index = 5 - i
                });

                TourCounts[5 - i] = completedTours;
                MonthLabels[5 - i] = monthNames[monthDate.Month - 1];
            }

            OnPropertyChanged(nameof(TourCounts));
            OnPropertyChanged(nameof(MonthLabels));

            GenerateChartPoints();
        }
        private void GenerateChartPoints()
        {
            ChartPoints.Clear();
            TrendLinePoints.Clear();

            double canvasWidth = 300.0;
            double height = 180.0;

            double maxCount = 7.0;

            int monthsCount = TourCounts.Length;

            for (int i = 0; i < monthsCount; i++)
            {
                double x = 25.0 + (i / (double)(monthsCount - 1)) * 250.0;

                double y = height - ((double)TourCounts[i] / maxCount * height);

                ChartPoints.Add(new ChartPoint { X = x, Y = y, Value = TourCounts[i], Month = MonthLabels[i] });
                TrendLinePoints.Add(new System.Windows.Point(x, y));
            }

            OnPropertyChanged(nameof(ChartPoints));
        }

        [RelayCommand]
        private void SelectRoute(RouteInfo route)
        {
            foreach (var r in Routes)
            {
                r.IsSelected = (r == route);
            }

            SelectedRoute = route;
        }
        [RelayCommand]
        private void ToggleLegend() => IsLegendVisible = !IsLegendVisible;

        [RelayCommand]
        private void ResetSelection()
        {
            foreach (var r in Routes)
            {
                r.IsSelected = false;
            }

            SelectedRoute = null;
            RoutePathData = null;
            IsLegendVisible = false;
            ResetMarkers();
        }

        partial void OnSelectedRouteChanged(RouteInfo? value)
        {
            UpdateMapForRoute(value);
        }

        private void UpdateMapForRoute(RouteInfo? route)
        {
            foreach (var m in MapMarkers)
            {
                m.IsHighlighted = false;
                m.MarkerOpacity = 0.3;
                m.MarkerColor = "#E8D5B5";
            }
            RoutePathData = null;
            if (route == null) return;

            var coords = new Dictionary<string, (double X, double Y)>
            {
                ["Целофизис"] = (105, 80),
                ["Платеозавр"] = (105, 200),
                ["Постозух"] = (105, 320),

                ["Аллозавр"] = (255, 60),
                ["Стегозавр"] = (255, 140),
                ["Брахиозавр"] = (290, 200),
                ["Диплодок"] = (255, 280),
                ["Археоптерикс"] = (255, 360),
                ["Детская зона"] = (255, 200),

                ["Ти-Рекс"] = (405, 100),
                ["Трицератопс"] = (405, 200),
                ["Велоцираптор"] = (405, 300),
                ["Птеранодон"] = (405, 400)
            };

            var points = new List<System.Windows.Point>();
            string nameLower = route.Name.ToLowerInvariant();

            if (nameLower.Contains("триас") || nameLower.Contains("начало"))
            {
                HighlightRoute(coords, new[] { "Целофизис", "Платеозавр", "Постозух" }, points);
            }
            else if (nameLower.Contains("мел") || nameLower.Contains("меловой") || nameLower.Contains("последние"))
            {
                HighlightRoute(coords, new[] { "Ти-Рекс", "Трицератопс", "Велоцираптор", "Птеранодон" }, points);
            }
            else if (nameLower.Contains("юр") || nameLower.Contains("хищник") || nameLower.Contains("расцвет"))
            {
                HighlightRoute(coords, new[] { "Аллозавр", "Стегозавр", "Брахиозавр", "Диплодок", "Археоптерикс" }, points);
            }
            else if (nameLower.Contains("детск") || nameLower.Contains("палеонтология"))
            {
                HighlightRoute(coords, new[] { "Целофизис", "Аллозавр", "Детская зона", "Ти-Рекс" }, points);
            }

            if (points.Count > 1)
            {
                var geometry = new PathGeometry();
                var figure = new PathFigure(points[0], new PathSegmentCollection(), false);
                figure.Segments.Add(new PolyLineSegment(points.Skip(1), true));
                geometry.Figures.Add(figure);
                RoutePathData = geometry;
            }
        }

        private void HighlightRoute(Dictionary<string, (double X, double Y)> coords, string[] names, List<System.Windows.Point> points)
        {
            foreach (var name in names)
            {
                if (coords.TryGetValue(name, out var pos))
                {
                    points.Add(new System.Windows.Point(pos.X, pos.Y));

                    var marker = MapMarkers.FirstOrDefault(m => m.Name == name);
                    if (marker != null)
                    {
                        marker.IsHighlighted = true;  
                        marker.MarkerOpacity = 1.0; 
                        marker.MarkerColor = "#C9A66B"; 
                    }
                }
            }
        }

        private void ResetMarkers()
        {
            MapMarkers.Clear();
            var allMarkers = new[]
            {
                new MapMarker { Name = "Целофизис", X = 75, Y = 55, Hall = "A" },
                new MapMarker { Name = "Платеозавр", X = 75, Y = 175, Hall = "A" },
                new MapMarker { Name = "Постозух", X = 75, Y = 295, Hall = "A" },

                new MapMarker { Name = "Аллозавр", X = 225, Y = 35, Hall = "B" },
                new MapMarker { Name = "Стегозавр", X = 225, Y = 115, Hall = "B" },
                new MapMarker { Name = "Брахиозавр", X = 260, Y = 175, Hall = "B" },
                new MapMarker { Name = "Диплодок", X = 225, Y = 255, Hall = "B" },
                new MapMarker { Name = "Археоптерикс", X = 225, Y = 335, Hall = "B" },
                new MapMarker { Name = "Детская зона", X = 225, Y = 175, Hall = "B" },

                new MapMarker { Name = "Ти-Рекс", X = 375, Y = 75, Hall = "C" },
                new MapMarker { Name = "Трицератопс", X = 375, Y = 175, Hall = "C" },
                new MapMarker { Name = "Велоцираптор", X = 375, Y = 275, Hall = "C" },
                new MapMarker { Name = "Птеранодон", X = 375, Y = 375, Hall = "C" }
            };

            foreach (var m in allMarkers)
            {
                MapMarkers.Add(m);
            }
        }

    }

    public class RouteInfo : ObservableObject
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Duration { get; set; }
        public int ExhibitCount { get; set; }
        public string Halls { get; set; } = "";
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }

    public class ExhibitPopularity
    {
        public string ExhibitName { get; set; } = "";
        public int Views { get; set; }
    }

    public class TourStatistics
    {
        public string Month { get; set; } = "";
        public int TourCount { get; set; }
        public DateTime MonthDate { get; set; }
        public int Index { get; set; }
    }
}