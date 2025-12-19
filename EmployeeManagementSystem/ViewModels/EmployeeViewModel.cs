using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Text; // Для кодировки
using System.Diagnostics; // Для открытия файла

namespace EmployeeManagementSystem.ViewModels
{
    public class EmployeeViewModel : BaseViewModel
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly DepartmentRepository _departmentRepository;
        private readonly PositionRepository _positionRepository;
        private readonly EmploymentHistoryRepository _historyRepository;
        private readonly VacationRepository _vacationRepository;

        private ObservableCollection<Employee> _employees;
        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        private Employee _selectedEmployee;
        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(ref _selectedEmployee, value))
                {
                    if (DeleteCommand is RelayCommand deleteCommand) deleteCommand.RaiseCanExecuteChanged();
                    if (ExportPersonalCardCommand is RelayCommand exportCommand) exportCommand.RaiseCanExecuteChanged();
                    if (CreateOrderCommand is RelayCommand orderCommand) orderCommand.RaiseCanExecuteChanged();

                    if (value != null)
                    {
                        CurrentEmployee = new Employee
                        {
                            EmployeeID = value.EmployeeID,
                            FirstName = value.FirstName,
                            LastName = value.LastName,
                            BirthDate = value.BirthDate,
                            HireDate = value.HireDate,
                            DepartmentID = value.DepartmentID,
                            PositionID = value.PositionID,
                            Email = value.Email,
                            Phone = value.Phone,
                            VacationDaysBalance = value.VacationDaysBalance
                        };
                    }
                    else
                    {
                        CurrentEmployee = new Employee();
                    }
                }
            }
        }

        private Employee _currentEmployee;
        public Employee CurrentEmployee
        {
            get => _currentEmployee;
            set
            {
                if (_currentEmployee != null)
                    _currentEmployee.PropertyChanged -= OnCurrentEmployeePropertyChanged;
                SetProperty(ref _currentEmployee, value);
                if (_currentEmployee != null)
                    _currentEmployee.PropertyChanged += OnCurrentEmployeePropertyChanged;

                if (SaveCommand != null)
                    ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        private void OnCurrentEmployeePropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (SaveCommand is RelayCommand saveCmd)
            {
                saveCmd.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Department> Departments { get; set; }
        public ObservableCollection<Position> Positions { get; set; }

        private string _filterFirstName;
        public string FilterFirstName
        {
            get => _filterFirstName;
            set => SetProperty(ref _filterFirstName, value);
        }

        private string _filterLastName;
        public string FilterLastName
        {
            get => _filterLastName;
            set => SetProperty(ref _filterLastName, value);
        }

        private int? _filterDepartmentID;
        public int? FilterDepartmentID
        {
            get => _filterDepartmentID;
            set => SetProperty(ref _filterDepartmentID, value);
        }

        private int? _filterPositionID;
        public int? FilterPositionID
        {
            get => _filterPositionID;
            set => SetProperty(ref _filterPositionID, value);
        }

        private DateTime? _filterHireDateFrom;
        public DateTime? FilterHireDateFrom
        {
            get => _filterHireDateFrom;
            set => SetProperty(ref _filterHireDateFrom, value);
        }

        private DateTime? _filterHireDateTo;
        public DateTime? FilterHireDateTo
        {
            get => _filterHireDateTo;
            set => SetProperty(ref _filterHireDateTo, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ApplyFilterCommand { get; }
        public ICommand ResetFilterCommand { get; }
        public ICommand ExportPersonalCardCommand { get; }
        public ICommand CreateOrderCommand { get; }

        public EmployeeViewModel()
        {
            _employeeRepository = new EmployeeRepository();
            _departmentRepository = new DepartmentRepository();
            _positionRepository = new PositionRepository();
            _historyRepository = new EmploymentHistoryRepository();
            _vacationRepository = new VacationRepository();

            Employees = new ObservableCollection<Employee>();
            Departments = new ObservableCollection<Department>();
            Positions = new ObservableCollection<Position>();

            AddCommand = new RelayCommand(AddEmployee);
            DeleteCommand = new RelayCommand(async (p) => await DeleteEmployeeAsync(p), p => SelectedEmployee != null);
            SaveCommand = new RelayCommand(async (p) => await SaveEmployeeAsync(p), CanSave);
            CancelCommand = new RelayCommand(CancelOperation);
            ApplyFilterCommand = new RelayCommand(async (p) => await ApplyFilterAsync(p));
            ResetFilterCommand = new RelayCommand(async (p) => await ResetFilterAsync(p));
            ExportPersonalCardCommand = new RelayCommand(async (p) => await ExportPersonalCardAsync(p), p => SelectedEmployee != null);
            CreateOrderCommand = new RelayCommand(async (p) => await CreateOrderAsync(p), p => SelectedEmployee != null);

            CurrentEmployee = new Employee();

            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                ErrorMessage = string.Empty;
                var departmentsTask = _departmentRepository.GetAllAsync();
                var positionsTask = _positionRepository.GetAllAsync();

                await Task.WhenAll(departmentsTask, positionsTask);

                Departments.Clear();
                foreach (var dept in departmentsTask.Result) Departments.Add(dept);

                Positions.Clear();
                foreach (var pos in positionsTask.Result) Positions.Add(pos);

                await ApplyFilterAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки справочников: {ex.Message}";
            }
        }

        private async Task ApplyFilterAsync(object parameter = null)
        {
            try
            {
                ErrorMessage = string.Empty;
                var filteredEmployees = await _employeeRepository.GetByFiltersAsync(
                    null, null,
                    FilterHireDateFrom, FilterHireDateTo,
                    FilterDepartmentID, FilterPositionID);

                Employees.Clear();
                foreach (var emp in filteredEmployees) Employees.Add(emp);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка фильтрации: {ex.Message}";
            }
        }

        private async Task ResetFilterAsync(object parameter)
        {
            FilterFirstName = string.Empty;
            FilterLastName = string.Empty;
            FilterHireDateFrom = null;
            FilterHireDateTo = null;
            FilterDepartmentID = null;
            FilterPositionID = null;
            await ApplyFilterAsync();
        }

        private void AddEmployee(object parameter)
        {
            SelectedEmployee = null;
            CurrentEmployee = new Employee();
        }

        private async Task DeleteEmployeeAsync(object parameter)
        {
            if (SelectedEmployee == null) return;

            var result = MessageBox.Show($"Удалить сотрудника '{SelectedEmployee.FullName}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.No) return;

            try
            {
                if (await _employeeRepository.DeleteAsync(SelectedEmployee.EmployeeID))
                {
                    await LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task SaveEmployeeAsync(object parameter)
        {
            if (!CurrentEmployee.IsValid)
            {
                MessageBox.Show("Пожалуйста, исправьте ошибки в форме перед сохранением.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isNew = CurrentEmployee.EmployeeID == 0;
                if (isNew)
                    await _employeeRepository.AddAsync(CurrentEmployee);
                else
                    await _employeeRepository.UpdateAsync(CurrentEmployee);

                await LoadDataAsync();
                CancelOperation(null);

                string message = isNew ? "Сотрудник успешно добавлен." : "Данные сотрудника успешно обновлены.";
                MessageBox.Show(message, "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- ЛОГИКА ГЕНЕРАЦИИ ПРИКАЗА В WORD (ФОРМА Т-1) ---
        private async Task CreateOrderAsync(object parameter)
        {
            if (SelectedEmployee == null) return;

            try
            {
                var emp = await _employeeRepository.GetFullEmployeeDataAsync(SelectedEmployee.EmployeeID);
                var position = await _positionRepository.GetByIdAsync(emp.PositionID);
                decimal salary = position != null ? position.BaseSalary : 0;

                // Разбиваем оклад на рубли и копейки
                int salaryRub = (int)salary;
                int salaryKop = (int)((salary - salaryRub) * 100);

                SaveFileDialog dlg = new SaveFileDialog
                {
                    FileName = $"Приказ_о_приеме_{emp.LastName}_{DateTime.Now:yyyyMMdd}.doc",
                    Filter = "Word Document (*.doc)|*.doc",
                    Title = "Сохранить приказ (Т-1)"
                };

                if (dlg.ShowDialog() == true)
                {
                    // HTML-верстка, имитирующая официальный бланк Т-1
                    string orderContent = $@"
                        <html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns='http://www.w3.org/TR/REC-html40'>
                        <head>
                            <meta charset='utf-8'>
                            <title>Приказ о приеме на работу</title>
                            <style>
                                body {{ font-family: 'Times New Roman', serif; font-size: 14px; margin: 20px; }}
                                table {{ width: 100%; border-collapse: collapse; border: none; margin-bottom: 5px; }}
                                td {{ padding: 2px; vertical-align: bottom; }}
                                .center {{ text-align: center; }}
                                .right {{ text-align: right; }}
                                .bold {{ font-weight: bold; }}
                                .bottom-line {{ border-bottom: 1px solid #000; text-align: center; }}
                                .caption {{ font-size: 10px; text-align: center; vertical-align: top; padding-top: 0; line-height: 1; }}
                                .box {{ border: 1px solid #000; text-align: center; padding: 5px; vertical-align: middle; }}
                                .code-block {{ width: 100px; }}
                            </style>
                        </head>
                        <body>
                            <!-- ШАПКА: Унифицированная форма -->
                            <table>
                                <tr>
                                    <td width='60%'></td>
                                    <td width='40%' class='right' style='font-size: 10px;'>
                                        Унифицированная форма № Т-1<br/>
                                        Утверждена Постановлением Госкомстата России<br/>
                                        от 05.01.2004 № 1
                                    </td>
                                </tr>
                            </table>

                            <!-- ШАПКА: Организация и Коды -->
                            <table>
                                <tr>
                                    <td width='85%' class='bottom-line bold' style='font-size: 16px;'>БрянскОблТехИнвентаризация</td>
                                    <td width='2%'></td>
                                    <td width='13%' class='box center' style='font-size: 12px;'>Код</td>
                                </tr>
                                <tr>
                                    <td class='caption'>наименование организации</td>
                                    <td></td>
                                    <td class='box center' style='font-size: 12px;'>0301001</td> <!-- ОКУД -->
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td class='box center' style='height: 20px;'></td> <!-- ОКПО -->
                                </tr>
                            </table>

                            <!-- ЗАГОЛОВОК: ПРИКАЗ -->
                            <table style='margin-top: 15px;'>
                                <tr>
                                    <td width='25%'></td>
                                    <td width='50%' class='center bold' style='font-size: 20px;'>ПРИКАЗ</td>
                                    <td width='25%'></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='center bold' style='font-size: 16px;'>(распоряжение)</td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='center bold' style='font-size: 16px;'>о приеме работника на работу</td>
                                    <td></td>
                                </tr>
                            </table>

                            <!-- НОМЕР И ДАТА -->
                            <table style='width: 60%; margin: 10px auto;'>
                                <tr>
                                    <td width='20%' class='right'>№</td>
                                    <td width='30%' class='bottom-line center bold'>{emp.EmployeeID}-К</td>
                                    <td width='20%' class='right'>от</td>
                                    <td width='30%' class='bottom-line center bold'>«{DateTime.Now:dd}» {DateTime.Now:MMMM} {DateTime.Now:yyyy} г.</td>
                                </tr>
                            </table>

                            <!-- ДАТЫ ПРИЕМА -->
                            <table style='margin-top: 15px;'>
                                <tr>
                                    <td width='65%' class='right' style='padding-right: 10px;'>Дата приема на работу</td>
                                    <td width='35%' class='box center' style='font-size: 14px; font-weight: bold;'>{emp.HireDate:dd.MM.yyyy}</td>
                                </tr>
                                <tr>
                                    <td class='right' style='padding-right: 10px;'>по</td>
                                    <td class='box center' style='font-size: 14px;'></td> <!-- Дата окончания пустая для постоянной -->
                                </tr>
                            </table>

                            <!-- ТАБЕЛЬНЫЙ НОМЕР -->
                            <table style='margin-top: 15px;'>
                                <tr>
                                    <td width='20%' class='right' style='padding-right: 10px;'>Табельный номер</td>
                                    <td width='20%' class='box center bold'>{emp.EmployeeID:D4}</td>
                                    <td width='60%'></td>
                                </tr>
                            </table>

                            <!-- ФИО -->
                            <table style='margin-top: 10px;'>
                                <tr>
                                    <td width='100%' class='bottom-line center bold' style='font-size: 16px;'>{emp.LastName} {emp.FirstName}</td>
                                </tr>
                                <tr>
                                    <td class='caption'>фамилия, имя, отчество</td>
                                </tr>
                            </table>

                            <!-- ПОДРАЗДЕЛЕНИЕ -->
                            <table style='margin-top: 5px;'>
                                <tr>
                                    <td width='5%' style='white-space: nowrap;'>в</td>
                                    <td width='95%' class='bottom-line center'>{emp.DepartmentName}</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='caption'>структурное подразделение</td>
                                </tr>
                            </table>

                            <!-- ДОЛЖНОСТЬ -->
                            <table style='margin-top: 5px;'>
                                <tr>
                                    <td width='100%' class='bottom-line center'>{emp.PositionTitle}</td>
                                </tr>
                                <tr>
                                    <td class='caption'>должность (специальность, профессия), разряд, класс (категория) квалификации</td>
                                </tr>
                            </table>

                            <!-- УСЛОВИЯ ПРИЕМА -->
                            <table style='margin-top: 5px;'>
                                <tr>
                                    <td width='20%'>условия приема,</td>
                                    <td width='80%' class='bottom-line center'>постоянно</td>
                                </tr>
                                <tr>
                                    <td style='vertical-align: top;'>характер работы</td>
                                    <td class='caption'>на постоянной основе, по совместительству и др.</td>
                                </tr>
                            </table>

                            <!-- ОКЛАД -->
                            <table style='margin-top: 10px;'>
                                <tr>
                                    <td width='35%'>с тарифной ставкой (окладом)</td>
                                    <td width='20%' class='bottom-line center'>{salaryRub}</td>
                                    <td width='10%' class='center'>руб.</td>
                                    <td width='20%' class='bottom-line center'>{salaryKop:D2}</td>
                                    <td width='15%' class='center'>коп.</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='caption'>цифрами</td>
                                    <td></td>
                                    <td class='caption'>цифрами</td>
                                    <td></td>
                                </tr>
                            </table>

                            <!-- НАДБАВКА -->
                            <table style='margin-top: 0px;'>
                                <tr>
                                    <td width='35%'>надбавкой</td>
                                    <td width='20%' class='bottom-line center'></td>
                                    <td width='10%' class='center'>руб.</td>
                                    <td width='20%' class='bottom-line center'></td>
                                    <td width='15%' class='center'>коп.</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='caption'>цифрами</td>
                                    <td></td>
                                    <td class='caption'>цифрами</td>
                                    <td></td>
                                </tr>
                            </table>

                            <!-- ИСПЫТАТЕЛЬНЫЙ СРОК -->
                            <table style='margin-top: 5px;'>
                                <tr>
                                    <td width='30%'>с испытанием на срок</td>
                                    <td width='70%' class='bottom-line center'>3 (три) месяца</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='caption'>месяцев</td>
                                </tr>
                            </table>

                            <!-- ОСНОВАНИЕ -->
                            <table style='margin-top: 20px;'>
                                <tr>
                                    <td width='15%'>Основание:</td>
                                    <td width='85%' class='bottom-line'>Трудовой договор от «{emp.HireDate:dd}» {emp.HireDate:MMMM} {emp.HireDate:yyyy} г. № {emp.EmployeeID}-{DateTime.Now.Year}</td>
                                </tr>
                            </table>

                            <!-- ПОДПИСИ -->
                            <table style='margin-top: 30px;'>
                                <tr>
                                    <td width='25%' class='bold'>Руководитель организации</td>
                                    <td width='20%' class='bottom-line center' style='font-size: 12px;'>Генеральный директор</td>
                                    <td width='5%'></td>
                                    <td width='15%' class='bottom-line center'></td>
                                    <td width='5%'></td>
                                    <td width='30%' class='bottom-line center'>Иванов И.И.</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class='caption'>должность</td>
                                    <td></td>
                                    <td class='caption'>личная подпись</td>
                                    <td></td>
                                    <td class='caption'>расшифровка подписи</td>
                                </tr>
                            </table>

                            <table style='margin-top: 20px;'>
                                <tr>
                                    <td width='25%' class='bold'>С приказом (распоряжением)</td>
                                    <td width='20%' class='bottom-line center'></td>
                                    <td width='5%'></td>
                                    <td width='50%'>«{DateTime.Now:dd}» {DateTime.Now:MMMM} {DateTime.Now:yyyy} г.</td>
                                </tr>
                                <tr>
                                    <td class='bold'>работника ознакомлен</td>
                                    <td class='caption'>личная подпись</td>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </body>
                        </html>";

                    File.WriteAllText(dlg.FileName, orderContent, Encoding.UTF8);

                    var openResult = MessageBox.Show(
                        $"Приказ успешно сформирован: {dlg.FileName}\nОткрыть файл сейчас?",
                        "Экспорт завершен",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (openResult == MessageBoxResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования приказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ExportPersonalCardAsync(object parameter)
        {
            if (SelectedEmployee == null) return;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF document (*.pdf)|*.pdf",
                FileName = $"Личная_карточка_{SelectedEmployee.LastName}_{DateTime.Now:yyyyMMdd}.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
                    PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    doc.Open();

                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "ARIAL.TTF");
                    BaseFont baseFont;
                    try
                    {
                        baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    }
                    catch (Exception)
                    {
                        baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, "CP1251", BaseFont.NOT_EMBEDDED);
                        ErrorMessage = "Предупреждение: Не найден шрифт ARIAL.TTF. Кириллица может отображаться некорректно.";
                    }

                    Font fontTitle = new Font(baseFont, 16, Font.BOLD);
                    Font fontHeader = new Font(baseFont, 12, Font.BOLD);
                    Font fontNormal = new Font(baseFont, 10, Font.NORMAL);
                    Font fontSmall = new Font(baseFont, 9, Font.NORMAL);

                    doc.Add(new Paragraph($"Личная карточка сотрудника (ID: {SelectedEmployee.EmployeeID})", fontTitle) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 10 });
                    doc.Add(new Paragraph($"ФИО: {SelectedEmployee.FullName}", fontHeader) { SpacingAfter = 20 });

                    var employee = await _employeeRepository.GetFullEmployeeDataAsync(SelectedEmployee.EmployeeID);
                    var history = await _historyRepository.GetByFiltersAsync(null, null, null, null);
                    var employeeHistory = history.Where(h => h.EmployeeID == SelectedEmployee.EmployeeID).ToList();
                    var vacations = await _vacationRepository.GetByFiltersAsync(null, null);
                    var employeeVacations = vacations.Where(v => v.EmployeeID == SelectedEmployee.EmployeeID).ToList();

                    doc.Add(new Paragraph("I. Общие сведения", fontHeader) { SpacingAfter = 5 });
                    doc.Add(new Paragraph($"Дата рождения: {employee.BirthDate:dd.MM.yyyy}", fontNormal));
                    doc.Add(new Paragraph($"Дата найма: {employee.HireDate:dd.MM.yyyy}", fontNormal));
                    doc.Add(new Paragraph($"Отдел: {employee.DepartmentName}", fontNormal));
                    doc.Add(new Paragraph($"Должность: {employee.PositionTitle}", fontNormal));
                    doc.Add(new Paragraph($"Контакты: {employee.Email}, {employee.Phone}", fontNormal));
                    doc.Add(new Paragraph($"Остаток отпускных дней: {employee.VacationDaysBalance}", fontNormal) { SpacingAfter = 15 });

                    doc.Add(new Paragraph("II. Трудовая история", fontHeader) { SpacingAfter = 5 });

                    if (employeeHistory.Any())
                    {
                        PdfPTable historyTable = new PdfPTable(5) { WidthPercentage = 100, SpacingBefore = 5f, SpacingAfter = 15f };
                        historyTable.SetWidths(new float[] { 2f, 3f, 3f, 2f, 4f });

                        historyTable.AddCell(new PdfPCell(new Phrase("Дата начала", fontHeader)));
                        historyTable.AddCell(new PdfPCell(new Phrase("Дата окончания", fontHeader)));
                        historyTable.AddCell(new PdfPCell(new Phrase("Организация", fontHeader)));
                        historyTable.AddCell(new PdfPCell(new Phrase("Должность", fontHeader)));
                        historyTable.AddCell(new PdfPCell(new Phrase("Тип записи", fontHeader)));

                        foreach (var item in employeeHistory.OrderBy(h => h.StartDate))
                        {
                            historyTable.AddCell(new PdfPCell(new Phrase(item.StartDate.ToString("dd.MM.yyyy"), fontSmall)));
                            historyTable.AddCell(new PdfPCell(new Phrase(item.EndDate.HasValue ? item.EndDate.Value.ToString("dd.MM.yyyy") : "по н.в.", fontSmall)));
                            historyTable.AddCell(new PdfPCell(new Phrase(item.Organization, fontSmall)));
                            historyTable.AddCell(new PdfPCell(new Phrase(item.PositionHeld, fontSmall)));
                            historyTable.AddCell(new PdfPCell(new Phrase(item.RecordTypeName, fontSmall)));
                        }
                        doc.Add(historyTable);
                    }
                    else
                    {
                        doc.Add(new Paragraph("Данные о трудовой истории отсутствуют.", fontNormal) { SpacingAfter = 15 });
                    }

                    doc.Add(new Paragraph("III. История отпусков", fontHeader) { SpacingAfter = 5 });

                    if (employeeVacations.Any())
                    {
                        PdfPTable vacationTable = new PdfPTable(4) { WidthPercentage = 100, SpacingBefore = 5f };
                        vacationTable.SetWidths(new float[] { 2f, 2f, 3f, 3f });

                        vacationTable.AddCell(new PdfPCell(new Phrase("Дата начала", fontHeader)));
                        vacationTable.AddCell(new PdfPCell(new Phrase("Дата окончания", fontHeader)));
                        vacationTable.AddCell(new PdfPCell(new Phrase("Тип отпуска", fontHeader)));
                        vacationTable.AddCell(new PdfPCell(new Phrase("Статус", fontHeader)));

                        foreach (var item in employeeVacations.OrderByDescending(v => v.StartDate))
                        {
                            vacationTable.AddCell(new PdfPCell(new Phrase(item.StartDate.ToString("dd.MM.yyyy"), fontSmall)));
                            vacationTable.AddCell(new PdfPCell(new Phrase(item.EndDate.ToString("dd.MM.yyyy"), fontSmall)));
                            vacationTable.AddCell(new PdfPCell(new Phrase(item.VacationTypeName, fontSmall)));
                            vacationTable.AddCell(new PdfPCell(new Phrase(item.StatusName, fontSmall)));
                        }
                        doc.Add(vacationTable);
                    }
                    else
                    {
                        doc.Add(new Paragraph("Данные об отпусках отсутствуют.", fontNormal));
                    }

                    doc.Close();
                    writer.Close();
                    MessageBox.Show($"Личная карточка успешно сохранена в {saveFileDialog.FileName}", "Экспорт завершен", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (IOException ioEx)
                {
                    MessageBox.Show($"Ошибка доступа к файлу: {ioEx.Message}. Возможно, файл открыт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Критическая ошибка экспорта в PDF: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CancelOperation(object parameter = null)
        {
            SelectedEmployee = null;
        }

        private bool CanSave(object parameter)
        {
            return CurrentEmployee != null && CurrentEmployee.IsValid;
        }
    }
}