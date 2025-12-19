using System.Windows;
using System.Windows.Controls;

namespace EmployeeManagementSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для EmploymentHistoryView.xaml
    /// </summary>
    public partial class EmploymentHistoryView : UserControl
    {
        // Свойство зависимости для управления анимацией панели (открыта/закрыта)
        // К нему привязан DataTrigger в XAML
        public static readonly DependencyProperty IsPanelOpenProperty =
            DependencyProperty.Register(nameof(IsPanelOpen), typeof(bool), typeof(EmploymentHistoryView), new PropertyMetadata(false));

        public bool IsPanelOpen
        {
            get => (bool)GetValue(IsPanelOpenProperty);
            set => SetValue(IsPanelOpenProperty, value);
        }

        public EmploymentHistoryView()
        {
            InitializeComponent();
        }

        // Обработчик для кнопки "Добавить запись"
        private void OpenPanel_Click(object sender, RoutedEventArgs e)
        {
            IsPanelOpen = true;
        }

        // Обработчик для закрытия панели (кнопки "Отмена", "Сохранить", клик по затемнению)
        private void ClosePanel_Click(object sender, RoutedEventArgs e)
        {
            IsPanelOpen = false;
        }

        // Обработчик выбора строки в таблице
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Если строка выбрана, открываем панель редактирования
            // FIX: Добавлена проверка IsLoaded. Это предотвращает ложное срабатывание события
            // при инициализации вкладки или привязке данных, из-за чего окно открывалось само.
            if (IsLoaded && sender is DataGrid grid && grid.SelectedItem != null)
            {
                IsPanelOpen = true;
            }
        }
    }
}