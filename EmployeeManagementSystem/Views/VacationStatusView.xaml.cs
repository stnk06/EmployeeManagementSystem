using System.Windows;
using System.Windows.Controls;

namespace EmployeeManagementSystem.Views
{
    public partial class VacationStatusView : UserControl
    {
        public static readonly DependencyProperty IsPanelOpenProperty =
            DependencyProperty.Register(nameof(IsPanelOpen), typeof(bool), typeof(VacationStatusView), new PropertyMetadata(false));

        public bool IsPanelOpen
        {
            get => (bool)GetValue(IsPanelOpenProperty);
            set => SetValue(IsPanelOpenProperty, value);
        }

        public VacationStatusView()
        {
            InitializeComponent();
        }

        private void OpenPanel_Click(object sender, RoutedEventArgs e)
        {
            IsPanelOpen = true;
        }

        private void ClosePanel_Click(object sender, RoutedEventArgs e)
        {
            IsPanelOpen = false;
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid grid && grid.SelectedItem != null)
            {
                IsPanelOpen = true;
            }
        }
    }
}