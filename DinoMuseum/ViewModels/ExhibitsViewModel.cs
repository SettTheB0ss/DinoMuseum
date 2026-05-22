using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DinoMuseum.Data;
using DinoMuseum.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using Microsoft.Win32; 
using System.IO; 

namespace DinoMuseum.ViewModels
{
    public partial class ExhibitsViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<Exhibit> _exhibits;
        [ObservableProperty] private string _searchText;
        [ObservableProperty] private string _selectedPeriod;
        [ObservableProperty] private bool _isAscending = true;
        [ObservableProperty] private int _totalCount;
        [ObservableProperty] private bool _isDetailModalOpen;
        [ObservableProperty] private Exhibit? _selectedExhibit;
        [ObservableProperty] private bool _isSortMenuOpen;

        [ObservableProperty] private bool _isAddModalOpen;
        [ObservableProperty] private Exhibit _newExhibit;


        public ICollectionView ExhibitsView { get; }

        public ExhibitsViewModel()
        {
            _db = new AppDbContext();
            Exhibits = new ObservableCollection<Exhibit>();
            ExhibitsView = CollectionViewSource.GetDefaultView(Exhibits);

            ExhibitsView.Filter = obj =>
            {
                var e = (Exhibit)obj;
                bool matchSearch = string.IsNullOrEmpty(SearchText) ||
                                   e.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                   e.Hall.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
                bool matchPeriod = string.IsNullOrEmpty(SelectedPeriod) || e.Period == SelectedPeriod;
                return matchSearch && matchPeriod;
            };

            LoadExhibits();
            InitializeData();
        }

        private void InitializeData()
        {
            if (!_db.Exhibits.Any())
            {
                _db.Exhibits.AddRange(
                    new Exhibit
                    {
                        Name = "Ти-Рекс",
                        Period = "Мел",
                        Hall = "Зал А-3",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now,
                        Height = 4.5,
                        Length = 12.0,
                        Description = "Один из крупнейших наземных хищников всех времен. Обладал мощными челюстями и острыми зубами.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/t-rex.jpg",
                        Age = "68-66 млн лет",
                        Weight = "8-9 тонн",
                        DiscoveryLocation = "1902, Монтана, США"
                    },
                    new Exhibit
                    {
                        Name = "Трицератопс",
                        Period = "Мел",
                        Hall = "Зал А-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-2),
                        Height = 3.0,
                        Length = 9.0,
                        Description = "Травоядный динозавр с тремя рогами и массивным костяным воротником.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/triceratops.jpg",
                        Age = "68-66 млн лет",
                        Weight = "6-12 тонн",
                        DiscoveryLocation = "1887, Колорадо, США"
                    },
                    new Exhibit
                    {
                        Name = "Велоцираптор",
                        Period = "Мел",
                        Hall = "Зал Б-1",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-5),
                        Height = 0.5,
                        Length = 2.0,
                        Description = "Быстрый и умный хищник, охотившийся в стаях.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/velociraptor.jpg",
                        Age = "75-71 млн лет",
                        Weight = "15-20 кг",
                        DiscoveryLocation = "1923, Монголия"
                    },
                    new Exhibit
                    {
                        Name = "Аллозавр",
                        Period = "Юра",
                        Hall = "Зал А-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-10),
                        Height = 4.0,
                        Length = 10.0,
                        Description = "Крупный хищник юрского периода с мощными челюстями.\r\n\r\n",
                        ImagePath = "/DinoMuseum;component/Resources/Images/allosaurus.jpg",
                        Age = "155-145 млн лет",
                        Weight = "1.5-2 тонны",
                        DiscoveryLocation = "1877, Колорадо, США"
                    },
                    new Exhibit
                    {
                        Name = "Брахиозавр",
                        Period = "Юра",
                        Hall = "Зал Б-1",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-15),
                        Height = 13.0,
                        Length = 26.0,
                        Description = "Один из самых высоких динозавров с длинной шеей для питания листвой деревьев.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/brachiosaurus.jpg",
                        Age = "154-153 млн лет",
                        Weight = "28-58 тонн",
                        DiscoveryLocation = "1900, Колорадо, США"
                    },
                    new Exhibit
                    {
                        Name = "Платеозавр",
                        Period = "Юра",
                        Hall = "Зал Б-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 2.5,
                        Length = 8.0,
                        Description = "Ранний травоядный динозавр с длинной шеей.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/plateosaurus.jpg",
                        Age = "214-204 млн лет",
                        Weight = "600-4000 кг",
                        DiscoveryLocation = "600-4000 кг"
                    },
                    new Exhibit
                    {
                        Name = "Птеранадон",
                        Period = "Юра",
                        Hall = "Зал Б-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 1.8,
                        Length = 6.0,
                        Description = "Крупный летающий ящер с характерным гребнем на голове.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/pteranodon.jpeg",
                        Age = "86-84 млн лет",
                        Weight = "20-30 кг",
                        DiscoveryLocation = "1876, Канзас, США"
                    },
                    new Exhibit
                    {
                        Name = "Дипладок",
                        Period = "Юра",
                        Hall = "Зал Б-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 4.0,
                        Length = 27.0,
                        Description = "Травоядный динозавр с очень длинным хвостом и шеей.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/diplodocus.jpg",
                        Age = "154-152 млн лет",
                        Weight = "10-16 тонн",
                        DiscoveryLocation = "1877, Колорадо, США"
                    },
                    new Exhibit
                    {
                        Name = "Целофизис",
                        Period = "Юра",
                        Hall = "Зал Б-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 1.0,
                        Length = 3.0,
                        Description = "Один из первых динозавров, небольшой и быстрый хищник.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/coelophysis.jpg",
                        Age = "216-203 млн лет",
                        Weight = "15-30 кг",
                        DiscoveryLocation = "1881, Нью-Мексико, США"
                    }
                    ,
                    new Exhibit
                    {
                        Name = "Стегозавр",
                        Period = "Юра",
                        Hall = "Зал Б-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 4.0,
                        Length = 9.0,
                        Description = "Травоядный динозавр с характерными костными пластинами вдоль спины.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/stegosaurus.jpg",
                        Age = "155-150 млн лет",
                        Weight = "2-3 тонны",
                        DiscoveryLocation = "1877, Колорадо, США"
                    }
                    ,
                    new Exhibit
                    {
                        Name = "Постозух",
                        Period = "Юра",
                        Hall = "Зал А-3",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 2.0,
                        Length = 4.5,
                        Description = "Крупный хищник триасового периода, предшественник динозавров. Был одним из доминирующих хищников своего времени.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/postosuchus.jpg",
                        Age = "228-202 млн лет",
                        Weight = "250-300 кг",
                        DiscoveryLocation = "1985, Техас, США"
                    },
                    new Exhibit
                    {
                        Name = "Археоптерикс",
                        Period = "Юра",
                        Hall = "Зал Б-2",
                        Status = "Экспозиция",
                        AcquisitionDate = DateTime.Now.AddDays(-20),
                        Height = 0.5,
                        Length = 0.5,
                        Description = "Переходная форма между динозаврами и птицами. Обладал как перьями, так и зубами.",
                        ImagePath = "/DinoMuseum;component/Resources/Images/archaeopteryx.png",
                        Age = "150-148 млн лет",
                        Weight = "0.8-1 кг",
                        DiscoveryLocation = "1861, Бавария, Германия"
                    }
                );
                _db.SaveChanges();
            }
        }

        [RelayCommand]
        private void LoadExhibits()
        {
            var data = _db.Exhibits.ToList();
            Exhibits.Clear();
            foreach (var item in data) Exhibits.Add(item);
            TotalCount = Exhibits.Count;
        }

        [RelayCommand]
        private void RefreshFilter() => ExhibitsView.Refresh();

        [RelayCommand]
        private void MoveToRestoration()
        {
            if (SelectedExhibit != null)
            {
                SelectedExhibit.Status = "Реставрация";

                _db.SaveChanges();

                LoadExhibits();
            }
        }


        [RelayCommand]
        private void SortExhibits(string sortBy)
        {
            ExhibitsView.SortDescriptions.Clear();

            switch (sortBy)
            {
                case "Название":
                    ExhibitsView.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
                    break;
                case "Период":
                    ExhibitsView.SortDescriptions.Add(new SortDescription("Period", ListSortDirection.Ascending));
                    break;
                case "Зал":
                    ExhibitsView.SortDescriptions.Add(new SortDescription("Hall", ListSortDirection.Ascending));
                    break;
                case "Статус":
                    ExhibitsView.SortDescriptions.Add(new SortDescription("Status", ListSortDirection.Ascending));
                    break;
            }

            ExhibitsView.Refresh();
            IsSortMenuOpen = false;
        }

        [RelayCommand]
        private void OpenAddModal()
        {
            NewExhibit = new Exhibit { Status = "Экспозиция", Period = "Триас", Hall = "Зал А-1" };
            IsAddModalOpen = true;
        }

        [RelayCommand]
        private void CloseAddModal() => IsAddModalOpen = false;

        [RelayCommand]
        private void SaveExhibit()
        {
            if (string.IsNullOrEmpty(NewExhibit.Name))
            {
                MessageBox.Show("Введите название экспоната!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewExhibit.AcquisitionDate = DateTime.Now;

            if (string.IsNullOrEmpty(NewExhibit.ImagePath))
            {
                NewExhibit.ImagePath = null;
            }

            _db.Exhibits.Add(NewExhibit);
            _db.SaveChanges();
            LoadExhibits();
            IsAddModalOpen = false;
            MessageBox.Show("Экспонат успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void OpenExhibitDetails(Exhibit exhibit)
        {
            if (exhibit != null)
            {
                SelectedExhibit = exhibit;
                IsDetailModalOpen = true;
            }
        }

        [RelayCommand]
        private void OpenDetailModal(Exhibit exhibit)
        {
            SelectedExhibit = exhibit;
            IsDetailModalOpen = true;
        }

        [RelayCommand]
        private void CloseDetailModal()
        {
            IsDetailModalOpen = false;
            SelectedExhibit = null;
        }

        
        [RelayCommand]

        private void SelectImage()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif|All Files|*.*",
                Title = "Выберите изображение экспоната"
            };

            if (dialog.ShowDialog() == true)
            {
                string fileName = Path.GetFileName(dialog.FileName);
                string targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(targetPath));

                File.Copy(dialog.FileName, targetPath, true);

                NewExhibit.ImagePath = $"/Resources/Images/{fileName}";

                MessageBox.Show($"Изображение {fileName} добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        [RelayCommand]
        private void FilterByPeriod(string period)
        {
            SelectedPeriod = period;
            ExhibitsView.Refresh();
        }

        partial void OnSearchTextChanged(string value)
        {
            ExhibitsView.Refresh();
        }

        [RelayCommand]
        private void ClearFilters()
        {
            SearchText = string.Empty;
            SelectedPeriod = string.Empty;
            IsSortMenuOpen = false;

            ExhibitsView.SortDescriptions.Clear();
            ExhibitsView.Refresh();
        }
        [RelayCommand]
        private void DeleteExhibit(Exhibit exhibit)
        {
            if (exhibit == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить экспонат \"{exhibit.Name}\"?\n\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _db.Exhibits.Remove(exhibit);
                    _db.SaveChanges();
                    LoadExhibits();
                    MessageBox.Show("Экспонат успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}