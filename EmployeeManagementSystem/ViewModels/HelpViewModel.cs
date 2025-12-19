using EmployeeManagementSystem.Utilities;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Documents;

namespace EmployeeManagementSystem.ViewModels
{
    public class HelpTopic
    {
        public string Title { get; set; }
        public string Key { get; set; }
        public string IconKind { get; set; } // Для иконок меню (MaterialDesign)
    }

    public class HelpViewModel : BaseViewModel
    {
        private HelpTopic _selectedTopic;
        public HelpTopic SelectedTopic
        {
            get => _selectedTopic;
            set
            {
                if (SetProperty(ref _selectedTopic, value))
                {
                    UpdateContent();
                }
            }
        }

        private FlowDocument _currentContent;
        public FlowDocument CurrentContent
        {
            get => _currentContent;
            set => SetProperty(ref _currentContent, value);
        }

        public ObservableCollection<HelpTopic> Topics { get; set; }

        public HelpViewModel(string initialTopicKey = "General")
        {
            // Формируем меню справки
            Topics = new ObservableCollection<HelpTopic>
            {
                new HelpTopic { Title = "Введение", Key = "General", IconKind = "Information" },
                new HelpTopic { Title = "Сотрудники", Key = "Employees", IconKind = "AccountGroup" },
                new HelpTopic { Title = "Кадровые события", Key = "EmployeeEvents", IconKind = "FileDocumentEdit" },
                new HelpTopic { Title = "Трудовая история", Key = "EmploymentHistory", IconKind = "History" },
                new HelpTopic { Title = "Отпуска", Key = "Vacations", IconKind = "Beach" },
                new HelpTopic { Title = "Обучение", Key = "Training", IconKind = "School" },
                new HelpTopic { Title = "Отчеты и PDF", Key = "Reports", IconKind = "ChartBar" }
            };

            // Выбираем начальную тему при открытии окна
            SelectedTopic = Topics.FirstOrDefault(t => t.Key == initialTopicKey) ?? Topics.First();
        }

        private void UpdateContent()
        {
            if (SelectedTopic != null)
            {
                CurrentContent = HelpContentFactory.GetContent(SelectedTopic.Key);
            }
        }
    }
}