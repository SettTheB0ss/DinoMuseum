using System.Windows.Controls;
using System.Windows.Input;

namespace DinoMuseum.Views
{
    public partial class HomeView : UserControl
    {
        public HomeView()
        {
            InitializeComponent();
        }
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true; 
        }
    }
}