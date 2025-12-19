using System.Windows;
using System.Windows.Controls;
using System.Windows.Input; // Добавлено для MouseButtonEventArgs

namespace EmployeeManagementSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для EmployeeView.xaml
    /// </summary>
    public partial class EmployeeView : UserControl
    {
        public static readonly DependencyProperty IsPanelOpenProperty =
            DependencyProperty.Register(nameof(IsPanelOpen), typeof(bool), typeof(EmployeeView), new PropertyMetadata(false));

        public bool IsPanelOpen
        {
            get => (bool)GetValue(IsPanelOpenProperty);
            set => SetValue(IsPanelOpenProperty, value);
        }

        public EmployeeView()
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

            // ИСПРАВЛЕНИЕ: Мы убрали сброс EmployeeDataGrid.SelectedItem = null;
            // Это позволят ViewModel получить данные выбранного сотрудника для команд удаления/экспорта.
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeeDataGrid.SelectedItem != null)
            {
                IsPanelOpen = true;
            }
        }

        // Дополнительно: Обработка клика по уже выбранной строке (чтобы панель открывалась повторно)
        // Так как мы не сбрасываем выделение, SelectionChanged не сработает при клике на ту же строку.
        // Этот метод можно привязать через EventSetter в стиле DataGridRow, если потребуется.
    }
}