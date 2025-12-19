using System.Windows;
using System.Windows.Controls;

namespace EmployeeManagementSystem.Views
{

    public partial class EmployeeEventView : UserControl
    {
        public static readonly DependencyProperty IsPanelOpenProperty =
            DependencyProperty.Register(nameof(IsPanelOpen), typeof(bool), typeof(EmployeeEventView), new PropertyMetadata(false));

        public bool IsPanelOpen
        {
            get => (bool)GetValue(IsPanelOpenProperty);
            set => SetValue(IsPanelOpenProperty, value);
        }

        public EmployeeEventView()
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

            if (EventDataGrid != null)
            {
                EventDataGrid.SelectedItem = null;
            }
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EventDataGrid.SelectedItem != null)
            {
                IsPanelOpen = true;
            }
        }
    }
}