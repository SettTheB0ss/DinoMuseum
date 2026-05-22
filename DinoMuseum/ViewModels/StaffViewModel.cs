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
    public partial class StaffViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<Staff> _staffList;
        [ObservableProperty] private Staff? _selectedStaff;
        [ObservableProperty] private bool _isProfileModalOpen;
        [ObservableProperty] private ObservableCollection<WeeklySchedule> _weeklySchedule;
        [ObservableProperty] private ObservableCollection<Tour> _todayTours;
        [ObservableProperty] private ObservableCollection<Tour> _weeklyStaffTours;

        public StaffViewModel()
        {
            _db = new AppDbContext();
            _db.Database.EnsureCreated();
            StaffList = new ObservableCollection<Staff>();
            WeeklySchedule = new ObservableCollection<WeeklySchedule>();

            SeedData();
            LoadStaff();
            GenerateWeeklySchedule();

            if (StaffList.Count > 0)
            {
                SelectedStaff = StaffList[0]; 
            }
        }

        private void SeedData()
        {
            System.Diagnostics.Debug.WriteLine("=== ПРОВЕРКА БАЗЫ ===");
            System.Diagnostics.Debug.WriteLine($"Сотрудников в БД: {_db.Staffs.Count()}");

            if (_db.Staffs.Any())
            {
                System.Diagnostics.Debug.WriteLine("БД уже заполнена, пропускаем SeedData");
                return;
            }

            System.Diagnostics.Debug.WriteLine("Заполняем БД новыми данными...");
            _db.Staffs.AddRange(
                new Staff
                {
                    FullName = "Иванова Мария Александровна",
                    Role = "Гид",
                    IsAvailable = true,
                    Email = "ivanova@dinomuseum.ru",
                    Phone = "+7 (495) 123-45-67",
                    Specialization = "Триасовый период, детские экскурсии",
                    Experience = "8 лет в музее",
                    Education = "МГУ, Биологический факультет",
                    Achievements = "Лучший гид года 2024, 2025",
                    WorkSchedule = "10:00-18:00"
                },
                new Staff
                {
                    FullName = "Петров Сергей Владимирович",
                    Role = "Гид",
                    IsAvailable = true,
                    Email = "petrov@dinomuseum.ru",
                    Phone = "+7 (495) 123-45-68",
                    Specialization = "Юрский период",
                    Experience = "5 лет в музее",
                    Education = "СПбГУ, Геологический факультет",
                    Achievements = "",
                    WorkSchedule = "10:00-18:00"
                },
                new Staff
                {
                    FullName = "Сидорова Елена Николаевна",
                    Role = "Гид",
                    IsAvailable = true,
                    Email = "sidorova@dinomuseum.ru",
                    Phone = "+7 (495) 123-45-69",
                    Specialization = "Меловой период",
                    Experience = "6 лет в музее",
                    Education = "МГУ, Палеонтология",
                    Achievements = "",
                    WorkSchedule = "10:00-18:00"
                },
                new Staff
                {
                    FullName = "Кузнецов Андрей Иванович",
                    Role = "Хранитель",
                    IsAvailable = false,
                    Email = "kuznetsov@dinomuseum.ru",
                    Phone = "+7 (495) 123-45-70",
                    Specialization = "Коллекция окаменелостей",
                    Experience = "12 лет в музее",
                    Education = "",
                    Achievements = "",
                    WorkSchedule = "09:00-17:00"
                },
                new Staff
                {
                    FullName = "Морозова Ольга Петровна",
                    Role = "Реставратор",
                    IsAvailable = false,
                    Email = "morozova@dinomuseum.ru",
                    Phone = "+7 (495) 123-45-71",
                    Specialization = "Реставрация костных структур",
                    Experience = "10 лет в музее",
                    Education = "",
                    Achievements = "",
                    WorkSchedule = "10:00-18:00"
                },
                new Staff
                {
                    FullName = "Волков Дмитрий Сергеевич",
                    Role = "Реставратор",
                    IsAvailable = false,
                    Email = "volkov@dinomuseum.ru",
                    Phone = "+7 (495) 123-45-72",
                    Specialization = "Консервация образцов",
                    Experience = "7 лет в музее",
                    Education = "",
                    Achievements = "",
                    WorkSchedule = "10:00-18:00"
                }
            );
            int saved = _db.SaveChanges();
            System.Diagnostics.Debug.WriteLine($"Сохранено сотрудников: {saved}");
            System.Diagnostics.Debug.WriteLine($"Всего в БД теперь: {_db.Staffs.Count()}");

        }

        private void LoadStaff()
        {
            System.Diagnostics.Debug.WriteLine("=== ЗАГРУЗКА СПИСКА ===");
            StaffList.Clear();
            var allStaff = _db.Staffs.ToList();
            System.Diagnostics.Debug.WriteLine($"Загружено из БД: {allStaff.Count}");

            foreach (var staff in allStaff)
            {
                System.Diagnostics.Debug.WriteLine($"- {staff.FullName} ({staff.Role})");
                StaffList.Add(staff);
            }
        }

        private void GenerateWeeklySchedule()
        {
            WeeklySchedule.Clear();
            var weekStart = GetMonday(DateTime.Today);

            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

            for (int i = 0; i < 7; i++)
            {
                var date = weekStart.AddDays(i);
                var dayTours = _db.Tours.Where(t => t.Date.Date == date.Date).ToList();

                WeeklySchedule.Add(new WeeklySchedule
                {
                    DayName = days[i],
                    WorkHours = i >= 6 ? "Выходной" : "10:00-18:00",
                    TourCount = dayTours.Count,
                    IsWeekend = (i >= 6)
                });
            }
        }

        private DateTime GetMonday(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }

        [RelayCommand]
        private void SelectStaff(Staff staff)
        {
            SelectedStaff = staff;
        }

        [RelayCommand]
        private void OpenProfile(Staff staff)
        {
            if (staff != null)
            {
                SelectedStaff = staff;
                LoadStaffTours();
                IsProfileModalOpen = true;
            }
        }

        [RelayCommand]
        private void CloseProfile()
        {
            IsProfileModalOpen = false;
        }

        [RelayCommand]
        private void PreviousStaff()
        {
            if (SelectedStaff != null && StaffList.Count > 0)
            {
                int currentIndex = StaffList.IndexOf(SelectedStaff);
                int prevIndex = (currentIndex - 1 + StaffList.Count) % StaffList.Count;
                SelectedStaff = StaffList[prevIndex];
                LoadStaffTours();
            }
        }

        [RelayCommand]
        private void NextStaff()
        {
            if (SelectedStaff != null && StaffList.Count > 0)
            {
                int currentIndex = StaffList.IndexOf(SelectedStaff);
                int nextIndex = (currentIndex + 1) % StaffList.Count;
                SelectedStaff = StaffList[nextIndex];
                LoadStaffTours();
            }
        }
        private void LoadStaffTours()
        {
            if (SelectedStaff == null) return;

            var today = DateTime.Today;
            TodayTours = new ObservableCollection<Tour>(
                _db.Tours.Where(t => t.Date.Date == today && t.GuideName == SelectedStaff.FullName).ToList()
            );

            var weekStart = GetMonday(today);
            var weekEnd = weekStart.AddDays(7);
            WeeklyStaffTours = new ObservableCollection<Tour>(
                _db.Tours.Where(t => t.Date >= weekStart && t.Date < weekEnd && t.GuideName == SelectedStaff.FullName)
                         .OrderBy(t => t.Date)
                         .ThenBy(t => t.Hour)
                         .ToList()
            );
        }
    }

    public class WeeklySchedule
    {
        public string DayName { get; set; }
        public string WorkHours { get; set; }
        public int TourCount { get; set; }
        public bool IsWeekend { get; set; }
    }
}