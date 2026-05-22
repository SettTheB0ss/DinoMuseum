using DinoMuseum.ViewModels;
using DinoMuseum.Views;
using System.Windows;
using System.Windows.Controls;

namespace DinoMuseum.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _mainViewModel;
        private readonly HomeView _homeView;

        public MainWindow()
        {
            InitializeComponent();

            _mainViewModel = new MainViewModel();
            _homeView = new HomeView { DataContext = _mainViewModel };

            _mainViewModel.LoadDashboardData();

            MainContent.Content = _homeView;
            UpdateNavigationButtons("Home");
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            _mainViewModel.LoadDashboardData(); 
            MainContent.Content = _homeView;    
            UpdateNavigationButtons("Home");
        }

        private void BtnExhibits_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ExhibitsView { DataContext = new ExhibitsViewModel() };
            UpdateNavigationButtons("Exhibits");
        }

        private void BtnTours_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ToursView { DataContext = new ToursViewModel() };
            UpdateNavigationButtons("Tours");
        }

        private void BtnStaff_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new StaffView { DataContext = new StaffViewModel() };
            UpdateNavigationButtons("Staff");
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ReportsView { DataContext = new ReportsViewModel() };
            UpdateNavigationButtons("Reports");
        }

        private void UpdateNavigationButtons(string activePage)
        {
            BtnHome.Style = FindResource("NavButton") as Style;
            BtnExhibits.Style = FindResource("NavButton") as Style;
            BtnTours.Style = FindResource("NavButton") as Style;
            BtnStaff.Style = FindResource("NavButton") as Style;
            BtnReports.Style = FindResource("NavButton") as Style;

            var activeButton = activePage switch
            {
                "Home" => BtnHome,
                "Exhibits" => BtnExhibits,
                "Tours" => BtnTours,
                "Staff" => BtnStaff,
                "Reports" => BtnReports,
                _ => BtnHome
            };

            activeButton.Style = FindResource("ActiveNavButton") as Style;
        }
    }
}