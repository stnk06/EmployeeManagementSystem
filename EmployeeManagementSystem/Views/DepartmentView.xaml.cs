using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmployeeManagementSystem.Views
{

    public partial class DepartmentView : UserControl
    {
        public static readonly DependencyProperty IsPanelOpenProperty =
            DependencyProperty.Register(nameof(IsPanelOpen), typeof(bool), typeof(DepartmentView), new PropertyMetadata(false));

        public bool IsPanelOpen
        {
            get => (bool)GetValue(IsPanelOpenProperty);
            set => SetValue(IsPanelOpenProperty, value);
        }

        public DepartmentView()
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

            if (DepartmentDataGrid != null)
            {

            }
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DepartmentDataGrid.SelectedItem != null)
            {
                IsPanelOpen = true;
            }
        }
    }
}