using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DinoMuseum.Data;
using DinoMuseum.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace DinoMuseum.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private int _totalExhibits;
        [ObservableProperty] private int _toursToday;
        [ObservableProperty] private int _availableGuides;
        [ObservableProperty] private int _underRestoration;

        [ObservableProperty] private ObservableCollection<DayAttendance> _weeklyAttendance;

        [ObservableProperty] private ObservableCollection<Tour> _upcomingTours;

        [ObservableProperty] private bool _isCreateTourModalOpen;
        [ObservableProperty] private Tour _newTour;
        [ObservableProperty] private ObservableCollection<int> _timeSlots;
        [ObservableProperty] private ObservableCollection<string> _guides;
        [ObservableProperty] private ObservableCollection<string> _routes;

        [ObservableProperty] private bool _isDetailModalOpen = false;
        [ObservableProperty] private Tour? _selectedTour;

        public event Action<string>? NavigatedRequested;

        private int _initialExhibitsCount;

        public MainViewModel()
        {
            _db = new AppDbContext();
            _db.Database.EnsureCreated();

            WeeklyAttendance = new ObservableCollection<DayAttendance>();
            UpcomingTours = new ObservableCollection<Tour>();
            NewTour = new Tour { Date = DateTime.Today, MaxParticipants = 20 };
            TimeSlots = new ObservableCollection<int> { 10, 12, 14, 16, 18 };
            Guides = new ObservableCollection<string>();
            Routes = new ObservableCollection<string>();

            IsCreateTourModalOpen = false;
            _initialExhibitsCount = _db.Exhibits.Count();
            IsDetailModalOpen = false;

            LoadDashboardData();
        }

        public void LoadDashboardData()
        {
            LoadCounters();
            LoadWeeklyAttendance();
            LoadUpcomingTours();
            LoadGuidesAndRoutes();
        }

        private void LoadCounters()
        {
            _db.ChangeTracker.Clear();

            var allExhibits = _db.Exhibits.ToList();
            var restorationExhibits = allExhibits.Where(e => e.Status == "Реставрация").ToList();

            System.Diagnostics.Debug.WriteLine($"\n[=== DEBUG LOAD COUNTERS ===]");
            System.Diagnostics.Debug.WriteLine($"Всего экспонатов в БД: {allExhibits.Count}");
            System.Diagnostics.Debug.WriteLine($"Найдено на реставрации: {restorationExhibits.Count}");

            foreach (var ex in allExhibits)
            {
                System.Diagnostics.Debug.WriteLine($"  - {ex.Name}: Status='[{ex.Status}]' (длина={ex.Status?.Length})");
            }

            TotalExhibits = allExhibits.Count;
            UnderRestoration = restorationExhibits.Count;

            System.Diagnostics.Debug.WriteLine($"[DEBUG] UnderRestoration установлен в: {UnderRestoration}");
            System.Diagnostics.Debug.WriteLine($"[=== END DEBUG ===]\n");

            var today = DateTime.Today;
            ToursToday = _db.Tours.Count(t => t.Date.Date == today);
            AvailableGuides = _db.Staffs.Count(s => s.Role == "Гид" && s.IsAvailable);
        }

        private void LoadWeeklyAttendance()
        {
            WeeklyAttendance.Clear();
            var today = DateTime.Today;
            var weekStart = GetMonday(today);
            var tours = _db.Tours.Where(t => t.Date >= weekStart && t.Date < weekStart.AddDays(7)).ToList();

            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            for (int i = 0; i < 7; i++)
            {
                var dayDate = weekStart.AddDays(i);
                int count = tours.Where(t => t.Date.Date == dayDate.Date).Sum(t => t.MaxParticipants);
                WeeklyAttendance.Add(new DayAttendance { DayName = days[i], Visitors = count });
            }
        }

        private void LoadUpcomingTours()
        {
            UpcomingTours.Clear();
            var nextWeek = DateTime.Today.AddDays(7);
            var upcoming = _db.Tours
                .Where(t => t.Date >= DateTime.Today && t.Date <= nextWeek)
                .OrderBy(t => t.Date)
                .ThenBy(t => t.Hour)
                .Take(5)
                .ToList();

            foreach (var tour in upcoming)
                UpcomingTours.Add(tour);
        }

        private void LoadGuidesAndRoutes()
        {
            Guides.Clear();
            Routes.Clear();

            var guidesList = _db.Staffs.Where(s => s.Role == "Гид").Select(s => s.FullName).ToList();
            foreach (var guide in guidesList)
                Guides.Add(guide);

            var routesList = _db.Routes.Select(r => r.Name).ToList();
            foreach (var route in routesList)
                Routes.Add(route);
        }
        private DateTime GetMonday(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }

        [RelayCommand]
        private void OpenCreateTour() => IsCreateTourModalOpen = true;

        [RelayCommand]
        private void CloseCreateTour() => IsCreateTourModalOpen = false;

        [RelayCommand]
        private void SaveTourFromHome()
        {
            if (string.IsNullOrEmpty(NewTour.Title) || string.IsNullOrEmpty(NewTour.GuideName) || string.IsNullOrEmpty(NewTour.RouteName))
            {
                MessageBox.Show("Заполните тему, выберите гида и маршрут!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedRoute = _db.Routes.FirstOrDefault(r => r.Name == NewTour.RouteName);

            if (selectedRoute != null)
            {
                NewTour.RouteDetails = selectedRoute.RouteDetails;
                NewTour.Duration = selectedRoute.Duration;
            }
            else
            {
                NewTour.RouteDetails = "Стандартный маршрут";
                NewTour.Duration = 60;
            }

            try
            {
                _db.Tours.Add(NewTour);
                _db.SaveChanges();

                IsCreateTourModalOpen = false;
                LoadDashboardData();

                MessageBox.Show("Экскурсия успешно создана!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NewTour = new Tour { Date = DateTime.Today, MaxParticipants = 20 };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void ViewTourDetails(Tour tour)
        {
            if (tour != null)
            {
                SelectedTour = tour;
                IsDetailModalOpen = true;
            }
        }

        [RelayCommand]
        private void CloseTourDetails()
        {
            IsDetailModalOpen = false;
            SelectedTour = null;
        }

        [RelayCommand]
        private void NavigateToTours()
        {
            NavigatedRequested?.Invoke("Tours");
        }
    }

    public class DayAttendance
    {
        public string DayName { get; set; } = "";
        public int Visitors { get; set; }
        public int Index { get; set; }
    }
}