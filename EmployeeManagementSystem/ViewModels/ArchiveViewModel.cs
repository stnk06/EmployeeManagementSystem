using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Microsoft.Win32;

namespace EmployeeManagementSystem.ViewModels
{
    public class ArchiveViewModel : BaseViewModel
    {
        private readonly EmployeeRepository _employeeRepo;
        private readonly VacationRepository _vacationRepo;
        private readonly EmploymentHistoryRepository _historyRepo;
        private readonly TrainingRepository _trainingRepo;
        private readonly EmployeeEventRepository _eventRepo;

        private ObservableCollection<Employee> _archivedEmployees;
        public ObservableCollection<Employee> ArchivedEmployees
        {
            get => _archivedEmployees;
            set => SetProperty(ref _archivedEmployees, value);
        }

        private Employee _selectedEmployee;
        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(ref _selectedEmployee, value))
                {
                    ((RelayCommand)RestoreCommand).RaiseCanExecuteChanged();
                    ((RelayCommand)ExportDossierCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand RestoreCommand { get; }
        public ICommand ExportDossierCommand { get; }
        public ICommand RefreshCommand { get; }

        public ArchiveViewModel()
        {
            _employeeRepo = new EmployeeRepository();
            _vacationRepo = new VacationRepository();
            _historyRepo = new EmploymentHistoryRepository();
            _trainingRepo = new TrainingRepository();
            _eventRepo = new EmployeeEventRepository();

            ArchivedEmployees = new ObservableCollection<Employee>();

            RestoreCommand = new RelayCommand(async (p) => await RestoreAsync(), p => SelectedEmployee != null);
            ExportDossierCommand = new RelayCommand(async (p) => await ExportDossierAsync(), p => SelectedEmployee != null);
            RefreshCommand = new RelayCommand(async (p) => await LoadArchiveAsync());

            _ = LoadArchiveAsync();
        }

        private async Task LoadArchiveAsync()
        {
            IsLoading = true;
            try
            {
                var list = await _employeeRepo.GetArchivedAsync();
                ArchivedEmployees.Clear();
                foreach (var emp in list)
                {
                    ArchivedEmployees.Add(emp);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки архива: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RestoreAsync()
        {
            if (SelectedEmployee == null) return;

            if (MessageBox.Show($"Восстановить сотрудника '{SelectedEmployee.FullName}' в активный список?",
                "Восстановление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            try
            {
                await _employeeRepo.RestoreAsync(SelectedEmployee.EmployeeID);
                await LoadArchiveAsync();
                MessageBox.Show("Сотрудник успешно восстановлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка восстановления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ExportDossierAsync()
        {
            if (SelectedEmployee == null) return;

            SaveFileDialog dlg = new SaveFileDialog
            {
                FileName = $"Архивное_досье_{SelectedEmployee.LastName}_{DateTime.Now:yyyyMMdd}.pdf",
                Filter = "PDF Document (*.pdf)|*.pdf"
            };

            if (dlg.ShowDialog() == true)
            {
                IsLoading = true;
                try
                {
                    // 1. Сбор всех данных
                    int empId = SelectedEmployee.EmployeeID;
                    var empInfo = await _employeeRepo.GetFullEmployeeDataAsync(empId);

                    // Получаем все данные (репозитории фильтруют по дате, но мы берем всё для ID)
                    // Примечание: Для этого нам нужны методы GetAll или GetByFilter без дат.
                    // Используем существующие методы, передавая null в даты.
                    // Важно: Эти методы в репозиториях фильтруют по IsArchived=0 в JOIN, 
                    // НО так как мы ищем по ID конкретного сотрудника (который в архиве), 
                    // нам нужно убедиться, что репозитории вернут данные.
                    // Репозитории (кроме EmployeeRepo) обычно не проверяют IsArchived при выборке связанных данных, 
                    // если мы явно запрашиваем список. 
                    // Проверим реализации: VacationRepo.GetByFilters не имеет ID сотрудника в фильтре...
                    // НАМ НУЖНО ДОБАВИТЬ ЛОГИКУ ВЫБОРКИ ДАННЫХ КОНКРЕТНОГО СОТРУДНИКА.
                    // В текущей реализации репозиториев нет метода "GetByEmployeeID". 
                    // Мы используем GetAll и фильтруем в памяти (неэффективно, но работает для прототипа)
                    // или добавим методы. Для скорости используем фильтрацию в памяти.

                    var allVacations = await _vacationRepo.GetAllAsync();
                    var empVacations = allVacations.Where(v => v.EmployeeID == empId).OrderByDescending(v => v.StartDate).ToList();

                    var allHistory = await _historyRepo.GetAllAsync();
                    var empHistory = allHistory.Where(h => h.EmployeeID == empId).OrderByDescending(h => h.StartDate).ToList();

                    var allTraining = await _trainingRepo.GetAllAsync();
                    var empTraining = allTraining.Where(t => t.EmployeeID == empId).OrderByDescending(t => t.StartDate).ToList();

                    var allEvents = await _eventRepo.GetAllAsync();
                    var empEvents = allEvents.Where(e => e.EmployeeID == empId).OrderByDescending(e => e.EventDate).ToList();

                    // 2. Генерация PDF
                    await Task.Run(() => GeneratePdf(dlg.FileName, empInfo, empHistory, empVacations, empTraining, empEvents));

                    MessageBox.Show("Досье успешно экспортировано.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private void GeneratePdf(string path, Employee emp, System.Collections.Generic.List<EmploymentHistory> history,
                                 System.Collections.Generic.List<Vacation> vacations,
                                 System.Collections.Generic.List<Training> training,
                                 System.Collections.Generic.List<EmployeeEvent> events)
        {
            Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
            PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));
            doc.Open();

            // Шрифты
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "ARIAL.TTF");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            Font titleFont = new Font(baseFont, 18, Font.BOLD);
            Font headerFont = new Font(baseFont, 12, Font.BOLD);
            Font normalFont = new Font(baseFont, 10, Font.NORMAL);
            Font grayFont = new Font(baseFont, 10, Font.NORMAL, BaseColor.GRAY);

            // Заголовок
            doc.Add(new Paragraph($"АРХИВНОЕ ДОСЬЕ СОТРУДНИКА № {emp.EmployeeID}", titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 20 });

            // 1. Основная информация
            PdfPTable infoTable = new PdfPTable(2) { WidthPercentage = 100, SpacingAfter = 20 };
            infoTable.SetWidths(new float[] { 1f, 2f });

            AddInfoRow(infoTable, "ФИО:", emp.FullName, headerFont, normalFont);
            AddInfoRow(infoTable, "Дата рождения:", emp.BirthDate.ToString("dd.MM.yyyy"), headerFont, normalFont);
            AddInfoRow(infoTable, "Дата найма:", emp.HireDate.ToString("dd.MM.yyyy"), headerFont, normalFont);
            AddInfoRow(infoTable, "Последний отдел:", emp.DepartmentName, headerFont, normalFont);
            AddInfoRow(infoTable, "Последняя должность:", emp.PositionTitle, headerFont, normalFont);
            AddInfoRow(infoTable, "Email:", emp.Email, headerFont, normalFont);
            AddInfoRow(infoTable, "Телефон:", emp.Phone, headerFont, normalFont);
            AddInfoRow(infoTable, "Статус:", "В АРХИВЕ", headerFont, new Font(baseFont, 10, Font.BOLD, BaseColor.RED));

            doc.Add(infoTable);

            // 2. Трудовая история
            AddSectionHeader(doc, "Трудовая история", headerFont);
            if (history.Any())
            {
                PdfPTable table = new PdfPTable(4) { WidthPercentage = 100, SpacingAfter = 15 };
                table.SetWidths(new float[] { 2f, 2f, 3f, 3f });
                AddHeaderCell(table, "Период", headerFont);
                AddHeaderCell(table, "Тип", headerFont);
                AddHeaderCell(table, "Организация", headerFont);
                AddHeaderCell(table, "Должность", headerFont);

                foreach (var item in history)
                {
                    string dates = $"{item.StartDate:dd.MM.yy} - {(item.EndDate.HasValue ? item.EndDate.Value.ToString("dd.MM.yy") : "...")}";
                    table.AddCell(new PdfPCell(new Phrase(dates, normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.RecordTypeName, normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.Organization, normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.PositionHeld, normalFont)));
                }
                doc.Add(table);
            }
            else doc.Add(new Paragraph("Нет записей.", grayFont));

            // 3. Отпуска
            AddSectionHeader(doc, "История отпусков", headerFont);
            if (vacations.Any())
            {
                PdfPTable table = new PdfPTable(4) { WidthPercentage = 100, SpacingAfter = 15 };
                AddHeaderCell(table, "Начало", headerFont);
                AddHeaderCell(table, "Окончание", headerFont);
                AddHeaderCell(table, "Тип", headerFont);
                AddHeaderCell(table, "Статус", headerFont);

                foreach (var item in vacations)
                {
                    table.AddCell(new PdfPCell(new Phrase(item.StartDate.ToString("dd.MM.yyyy"), normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.EndDate.ToString("dd.MM.yyyy"), normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.VacationTypeName, normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.StatusName, normalFont)));
                }
                doc.Add(table);
            }
            else doc.Add(new Paragraph("Нет записей.", grayFont));

            // 4. Обучение
            AddSectionHeader(doc, "Обучение и сертификация", headerFont);
            if (training.Any())
            {
                PdfPTable table = new PdfPTable(3) { WidthPercentage = 100, SpacingAfter = 15 };
                table.SetWidths(new float[] { 2f, 4f, 2f });
                AddHeaderCell(table, "Дата", headerFont);
                AddHeaderCell(table, "Курс / Программа", headerFont);
                AddHeaderCell(table, "Результат", headerFont);

                foreach (var item in training)
                {
                    table.AddCell(new PdfPCell(new Phrase(item.StartDate.ToString("dd.MM.yyyy"), normalFont)));
                    table.AddCell(new PdfPCell(new Phrase($"{item.TrainingTypeName}\n{item.Description}", normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.Result, normalFont)));
                }
                doc.Add(table);
            }
            else doc.Add(new Paragraph("Нет записей.", grayFont));

            // 5. Кадровые события
            AddSectionHeader(doc, "Журнал событий", headerFont);
            if (events.Any())
            {
                PdfPTable table = new PdfPTable(3) { WidthPercentage = 100, SpacingAfter = 15 };
                table.SetWidths(new float[] { 2f, 3f, 5f });
                AddHeaderCell(table, "Дата", headerFont);
                AddHeaderCell(table, "Событие", headerFont);
                AddHeaderCell(table, "Детали", headerFont);

                foreach (var item in events)
                {
                    table.AddCell(new PdfPCell(new Phrase(item.EventDate.ToString("dd.MM.yyyy"), normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.EventTypeName, normalFont)));
                    table.AddCell(new PdfPCell(new Phrase(item.Details, normalFont)));
                }
                doc.Add(table);
            }
            else doc.Add(new Paragraph("Нет записей.", grayFont));

            doc.Close();
        }

        private void AddInfoRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            table.AddCell(new PdfPCell(new Phrase(label, labelFont)) { Border = 0, PaddingBottom = 5 });
            table.AddCell(new PdfPCell(new Phrase(value, valueFont)) { Border = 0, PaddingBottom = 5 });
        }

        private void AddSectionHeader(Document doc, string text, Font font)
        {
            var p = new Paragraph(text, font);
            p.SpacingBefore = 10f;
            p.SpacingAfter = 5f;
            doc.Add(p);
            doc.Add(new iTextSharp.text.pdf.draw.LineSeparator(0.5f, 100, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -2));
            doc.Add(new Paragraph(" "));
        }

        private void AddHeaderCell(PdfPTable table, string text, Font font)
        {
            var cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = BaseColor.LIGHT_GRAY;
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 5;
            table.AddCell(cell);
        }
    }
}