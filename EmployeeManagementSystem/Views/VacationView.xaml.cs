using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using EmployeeManagementSystem.ViewModels;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.Views
{
    public partial class VacationView : UserControl
    {
        public static readonly DependencyProperty IsPanelOpenProperty =
            DependencyProperty.Register(nameof(IsPanelOpen), typeof(bool), typeof(VacationView), new PropertyMetadata(false));

        public bool IsPanelOpen
        {
            get => (bool)GetValue(IsPanelOpenProperty);
            set => SetValue(IsPanelOpenProperty, value);
        }

        public VacationView()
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