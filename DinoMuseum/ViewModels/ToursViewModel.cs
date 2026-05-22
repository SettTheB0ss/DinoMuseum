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
    public partial class ToursViewModel : ObservableObject
    {
        private readonly AppDbContext _db;
        private DateTime _currentWeekStart;

        [ObservableProperty] private ObservableCollection<Tour> _tours;
        [ObservableProperty] private string _currentWeekDisplay;

        [ObservableProperty] private Tour _newTour;
        [ObservableProperty] private ObservableCollection<int> _timeSlots;
        [ObservableProperty] private ObservableCollection<string> _guides;
        [ObservableProperty] private ObservableCollection<string> _routes;

        [ObservableProperty] private bool _isDetailModalOpen;
        [ObservableProperty] private Tour _selectedTour;

        public ObservableCollection<CalendarSlot> CalendarSlots { get; } = new();
        public ObservableCollection<string> TimeLabels { get; } = new() { "10:00", "12:00", "14:00", "16:00", "18:00" };

        public ToursViewModel()
        {
            _db = new AppDbContext();
            _db.Database.EnsureCreated();
            _currentWeekStart = GetMonday(DateTime.Today);

            NewTour = new Tour { Date = DateTime.Today, MaxParticipants = 20 };

            SeedData();
            LoadData();
            GenerateCalendarSlots();
        }

        private DateTime GetMonday(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }

        private void SeedData()
        {

            if (!_db.Routes.Any())
            {
                _db.Routes.AddRange(
                    new Route { Name = "Триас: Начало эры", Duration = 45, Description = "Знакомство с первыми динозаврами триасового периода.", Halls = "Зал А-1 → Зал А-2 → Зал А-3", RouteDetails = "Зал А-1 → Зал А-2 → Зал А-3" },
                    new Route { Name = "Меловой период", Duration = 50, Description = "История последних динозавров мелового периода.", Halls = "Зал В-1 → Зал В-2 → Зал В-3", RouteDetails = "Зал В-1 → Зал В-2 → Зал В-3" },
                    new Route { Name = "Юрские хищники", Duration = 60, Description = "Подробный рассказ о хищных динозаврах юрского периода.", Halls = "Зал Б-1 → Зал Б-2 → Зал Б-3", RouteDetails = "Зал Б-1 → Зал Б-2 → Зал Б-3" },
                    new Route { Name = "Детская экскурсия", Duration = 40, Description = "Увлекательная экскурсия для детей с играми.", Halls = "Детский зал → Зал А-3 → Интерактивная зона", RouteDetails = "Детский зал → Зал А-3 → Интерактивная зона" }
                );
            }

            if (!_db.Tours.Any())
            {
                var wed = _currentWeekStart.AddDays(2);
                var thu = _currentWeekStart.AddDays(3);
                var fri = _currentWeekStart.AddDays(4);
                var sat = _currentWeekStart.AddDays(5);

                _db.Tours.AddRange(
                    new Tour { Title = "Триасовый период", Date = wed, Hour = 10, GuideName = "Иванова Мария Александровна", RouteName = "Триас: Начало эры", MaxParticipants = 20, Duration = 45, Description = "Знакомство с первыми динозаврами триасового периода.", RouteDetails = "Зал А-1 → Зал А-2 → Зал А-3" },
                    new Tour { Title = "Меловой период", Date = fri, Hour = 10, GuideName = "Сидорова Елена Николаевна", RouteName = "Меловой период", MaxParticipants = 20, Duration = 50, Description = "История последних динозавров мелового периода.", RouteDetails = "Зал В-1 → Зал В-2 → Зал В-3" },
                    new Tour { Title = "Юрские хищники", Date = thu, Hour = 14, GuideName = "Петров Сергей Владимирович", RouteName = "Юрские хищники", MaxParticipants = 15, Duration = 60, Description = "Подробный рассказ о хищных динозаврах юрского периода.", RouteDetails = "Зал Б-1 → Зал Б-2 → Зал Б-3" },
                    new Tour { Title = "Детская экскурсия", Date = sat, Hour = 16, GuideName = "Иванова Мария Александровна", RouteName = "Детская экскурсия", MaxParticipants = 25, Duration = 40, Description = "Увлекательная экскурсия для детей с играми.", RouteDetails = "Детский зал → Зал А-3 → Интерактивная зона" }
                );
            }
            _db.SaveChanges();
        }

        private void LoadData()
        {
            var weekEnd = _currentWeekStart.AddDays(7);
            Tours = new ObservableCollection<Tour>(_db.Tours.Where(t => t.Date >= _currentWeekStart && t.Date < weekEnd).ToList());

            TimeSlots = new ObservableCollection<int> { 10, 12, 14, 16, 18 };
            Guides = new ObservableCollection<string>(_db.Staffs.Where(s => s.Role == "Гид").Select(s => s.FullName));
            Routes = new ObservableCollection<string>(_db.Routes.Select(r => r.Name));

            if (!Guides.Any()) Guides.Add("Нет доступных гидов");
            if (!Routes.Any()) Routes.Add("Нет доступных маршрутов");

            UpdateWeekDisplay();
        }

        private void GenerateCalendarSlots()
        {
            CalendarSlots.Clear();
            var times = new[] { 10, 12, 14, 16, 18 };

            for (int t = 0; t < times.Length; t++)
            {
                for (int d = 0; d < 7; d++)
                {
                    var currentDate = _currentWeekStart.AddDays(d);
                    var hour = times[t];
                    var tour = Tours.FirstOrDefault(tr => tr.Date.Date == currentDate.Date && tr.Hour == hour);

                    CalendarSlots.Add(new CalendarSlot
                    {
                        TimeIndex = t,
                        DayIndex = d,
                        Tour = tour
                    });
                }
            }
        }

        private string GetMonthName(int m) => new[] { "Января", "Февраля", "Марта", "Апреля", "Мая", "Июня", "Июля", "Августа", "Сентября", "Октября", "Ноября", "Декабря" }[m - 1];
        private void UpdateWeekDisplay()
        {
            var end = _currentWeekStart.AddDays(6);
            CurrentWeekDisplay = $"{_currentWeekStart.Day} - {end.Day} {GetMonthName(_currentWeekStart.Month)} {_currentWeekStart.Year}";
        }

        [RelayCommand] private void PreviousWeek() { _currentWeekStart = _currentWeekStart.AddDays(-7); LoadData(); GenerateCalendarSlots(); }
        [RelayCommand] private void NextWeek() { _currentWeekStart = _currentWeekStart.AddDays(7); LoadData(); GenerateCalendarSlots(); }

        [RelayCommand]
        private void UpdateRouteFields()
        {
            if (string.IsNullOrEmpty(NewTour.RouteName)) return;
            var route = _db.Routes.FirstOrDefault(r => r.Name == NewTour.RouteName);
            if (route != null)
            {
                NewTour.Duration = route.Duration;
                NewTour.Description = route.Description;
                NewTour.RouteDetails = route.Halls;
            }
        }

        [RelayCommand]
        private void DeleteTour(Tour tour)
        {
            if (tour == null) return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить экскурсию \"{tour.Title}\"?\n\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _db.Tours.Remove(tour);
                _db.SaveChanges();

                LoadData();
                GenerateCalendarSlots();

                IsDetailModalOpen = false;
                SelectedTour = null;

                MessageBox.Show("Экскурсия успешно удалена!", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        [RelayCommand]
        private void SaveTour()
        {
            if (string.IsNullOrEmpty(NewTour.Title)) { MessageBox.Show("Введите тему экскурсии!"); return; }
            if (string.IsNullOrEmpty(NewTour.GuideName) || NewTour.GuideName == "Нет доступных гидов") { MessageBox.Show("Выберите гида!"); return; }

            var conflict = _db.Tours.Any(t => t.Date.Date == NewTour.Date.Date && t.Hour == NewTour.Hour && t.GuideName == NewTour.GuideName);
            if (conflict) { MessageBox.Show("Гид занят в это время!"); return; }

            _db.Tours.Add(NewTour);
            _db.SaveChanges();

            LoadData();
            GenerateCalendarSlots();

            MessageBox.Show("Экскурсия успешно сохранена и добавлена в календарь!");
            NewTour = new Tour { Date = DateTime.Today, MaxParticipants = 20 };
        }

        [RelayCommand] private void OpenTourDetails(Tour tour) { if (tour != null) { SelectedTour = tour; IsDetailModalOpen = true; } }
        [RelayCommand] private void CloseDetailModal() { IsDetailModalOpen = false; SelectedTour = null; }

        public class CalendarSlot
        {
            public int TimeIndex { get; set; }
            public int DayIndex { get; set; }
            public Tour? Tour { get; set; }
        }
    }
}