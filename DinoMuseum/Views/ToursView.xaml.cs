using System.Windows.Controls;

namespace DinoMuseum.Views
{
    public partial class ToursView : UserControl
    {
        public ToursView() => InitializeComponent();

        private void RouteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is ViewModels.ToursViewModel vm)
            {
                vm.UpdateRouteFieldsCommand.Execute(null);
            }
        }
    }
}