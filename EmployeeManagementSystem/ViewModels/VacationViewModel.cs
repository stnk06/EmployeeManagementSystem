using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace EmployeeManagementSystem.ViewModels
{
    public class VacationViewModel : BaseViewModel
    {
        private readonly VacationRepository _vacationRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly VacationTypeRepository _vacationTypeRepository;
        private readonly VacationStatusRepository _vacationStatusRepository;

        private ObservableCollection<Vacation> _vacations;
        public ObservableCollection<Vacation> Vacations
        {
            get => _vacations;
            set => SetProperty(ref _vacations, value);
        }

        private Vacation _selectedVacation;
        public Vacation SelectedVacation
        {
            get => _selectedVacation;
            set
            {
                if (SetProperty(ref _selectedVacation, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    if (value != null)
                    {
                        CurrentVacation = new Vacation
                        {
                            VacationID = value.VacationID,
                            EmployeeID = value.EmployeeID,
                            EmployeeName = value.EmployeeName,
                            VacationTypeID = value.VacationTypeID,
                            StartDate = value.StartDate,
                            EndDate = value.EndDate,
                            StatusID = value.StatusID
                        };
                    }
                }
            }
        }

        private Vacation _currentVacation;
        public Vacation CurrentVacation
        {
            get => _currentVacation;
            set
            {
                if (_currentVacation != null)
                    _currentVacation.PropertyChanged -= OnCurrentVacationPropertyChanged;

                SetProperty(ref _currentVacation, value);

                if (_currentVacation != null)
                    _currentVacation.PropertyChanged += OnCurrentVacationPropertyChanged;

                if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        private void OnCurrentVacationPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
        }

        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<VacationType> VacationTypes { get; set; }
        public ObservableCollection<VacationStatus> VacationStatuses { get; set; }

        private DateTime? _filterStartDateFrom;
        public DateTime? FilterStartDateFrom
        {
            get => _filterStartDateFrom;
            set => SetProperty(ref _filterStartDateFrom, value);
        }

        private DateTime? _filterStartDateTo;
        public DateTime? FilterStartDateTo
        {
            get => _filterStartDateTo;
            set => SetProperty(ref _filterStartDateTo, value);
        }

        private DateTime _calendarDate;
        public DateTime CalendarDate
        {
            get => _calendarDate;
            set
            {
                if (SetProperty(ref _calendarDate, value))
                {
                    OnPropertyChanged(nameof(CalendarTitle));
                    BuildGanttData();
                }
            }
        }

        public string CalendarTitle => _calendarDate.ToString("MMMM yyyy");

        private ObservableCollection<GanttRow> _ganttRows;
        public ObservableCollection<GanttRow> GanttRows
        {
            get => _ganttRows;
            set => SetProperty(ref _ganttRows, value);
        }

        private ObservableCollection<int> _calendarDays;
        public ObservableCollection<int> CalendarDays
        {
            get => _calendarDays;
            set => SetProperty(ref _calendarDays, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ApplyFilterCommand { get; }
        public ICommand ResetFilterCommand { get; }

        public ICommand PreviousMonthCommand { get; }
        public ICommand NextMonthCommand { get; }

        public VacationViewModel()
        {
            _vacationRepository = new VacationRepository();
            _employeeRepository = new EmployeeRepository();
            _vacationTypeRepository = new VacationTypeRepository();
            _vacationStatusRepository = new VacationStatusRepository();

            Vacations = new ObservableCollection<Vacation>();
            Employees = new ObservableCollection<Employee>();
            VacationTypes = new ObservableCollection<VacationType>();
            VacationStatuses = new ObservableCollection<VacationStatus>();
            GanttRows = new ObservableCollection<GanttRow>();
            CalendarDays = new ObservableCollection<int>();

            CurrentVacation = new Vacation { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(14) };
            CalendarDate = DateTime.Today;

            AddCommand = new RelayCommand(AddVacation);
            DeleteCommand = new RelayCommand(DeleteVacation, p => SelectedVacation != null);
            SaveCommand = new RelayCommand(SaveVacation, CanSave);
            CancelCommand = new RelayCommand(p => { SelectedVacation = null; CurrentVacation = null; });
            ApplyFilterCommand = new RelayCommand(ApplyFilter);
            ResetFilterCommand = new RelayCommand(ResetFilter);

            PreviousMonthCommand = new RelayCommand(p => CalendarDate = CalendarDate.AddMonths(-1));
            NextMonthCommand = new RelayCommand(p => CalendarDate = CalendarDate.AddMonths(1));

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                ErrorMessage = string.Empty;

                var emps = _employeeRepository.GetAll();
                Employees.Clear();
                foreach (var e in emps) Employees.Add(e);

                var types = _vacationTypeRepository.GetAll();
                VacationTypes.Clear();
                foreach (var t in types) VacationTypes.Add(t);

                var statuses = _vacationStatusRepository.GetAll();
                VacationStatuses.Clear();
                foreach (var s in statuses) VacationStatuses.Add(s);

                ApplyFilter();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки данных: {ex.Message}";
            }
        }

        private void ApplyFilter(object parameter = null)
        {
            try
            {
                ErrorMessage = string.Empty;
                var filteredData = _vacationRepository.GetByFilters(FilterStartDateFrom, FilterStartDateTo);
                Vacations.Clear();
                foreach (var item in filteredData) Vacations.Add(item);

                BuildGanttData();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка фильтрации: {ex.Message}";
            }
        }

        private void ResetFilter(object parameter)
        {
            FilterStartDateFrom = null;
            FilterStartDateTo = null;
            ApplyFilter();
        }

        private void AddVacation(object parameter)
        {
            SelectedVacation = null;
            CurrentVacation = new Vacation
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                StatusID = VacationStatuses.FirstOrDefault(s => s.Name == "Запланирован")?.StatusID ?? 0
            };
        }

        private void DeleteVacation(object parameter)
        {
            if (SelectedVacation == null) return;
            if (MessageBox.Show("Удалить эту запись об отпуске?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No) return;

            try
            {
                _vacationRepository.Delete(SelectedVacation.VacationID);
                ApplyFilter();
                SelectedVacation = null;
                CurrentVacation = null;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void SaveVacation(object parameter)
        {
            if (!CurrentVacation.IsValid)
            {
                MessageBox.Show("Пожалуйста, исправьте ошибки валидации (проверьте даты и длительность отпуска).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No) return;

            try
            {
                if (CurrentVacation.VacationID == 0)
                {
                    _vacationRepository.Add(CurrentVacation);
                }
                else
                {
                    _vacationRepository.Update(CurrentVacation);
                }
                ApplyFilter();

                SelectedVacation = null;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private bool CanSave(object parameter)
        {
            return CurrentVacation != null && CurrentVacation.IsValid;
        }

        private void BuildGanttData()
        {
            GanttRows.Clear();
            CalendarDays.Clear();

            int daysInMonth = DateTime.DaysInMonth(CalendarDate.Year, CalendarDate.Month);
            for (int i = 1; i <= daysInMonth; i++)
            {
                CalendarDays.Add(i);
            }

            DateTime monthStart = new DateTime(CalendarDate.Year, CalendarDate.Month, 1);
            DateTime monthEnd = monthStart.AddDays(daysInMonth - 1);

            var relevantVacations = Vacations.Where(v => v.StartDate <= monthEnd && v.EndDate >= monthStart).ToList();

            var employeeGroups = relevantVacations.GroupBy(v => v.EmployeeName);

            foreach (var group in employeeGroups)
            {
                var row = new GanttRow { EmployeeName = group.Key };

                foreach (var vac in group)
                {
                    DateTime visStart = vac.StartDate < monthStart ? monthStart : vac.StartDate;
                    DateTime visEnd = vac.EndDate > monthEnd ? monthEnd : vac.EndDate;

                    double dayWidth = 35;

                    int startDayIndex = visStart.Day - 1;
                    int durationDays = (visEnd - visStart).Days + 1;

                    row.Blocks.Add(new GanttBlock
                    {
                        Left = startDayIndex * dayWidth,
                        Width = durationDays * dayWidth,
                        Tooltip = $"{vac.VacationTypeName}: {vac.StartDate:dd.MM} - {vac.EndDate:dd.MM} ({vac.StatusName})",
                        Color = GetColorForType(vac.VacationTypeName)
                    });
                }
                GanttRows.Add(row);
            }
        }

        private Brush GetColorForType(string typeName)
        {
            if (string.IsNullOrEmpty(typeName)) return Brushes.Gray;
            typeName = typeName.ToLower();
            if (typeName.Contains("оплачиваемый")) return new SolidColorBrush(Color.FromRgb(76, 175, 80));
            if (typeName.Contains("свой") || typeName.Contains("админ")) return new SolidColorBrush(Color.FromRgb(255, 152, 0));
            if (typeName.Contains("больничный")) return new SolidColorBrush(Color.FromRgb(244, 67, 54));
            if (typeName.Contains("учебный")) return new SolidColorBrush(Color.FromRgb(33, 150, 243));
            return new SolidColorBrush(Color.FromRgb(158, 158, 158));
        }
    }


    public class GanttRow
    {
        public string EmployeeName { get; set; }
        public ObservableCollection<GanttBlock> Blocks { get; set; } = new ObservableCollection<GanttBlock>();
    }

    public class GanttBlock
    {
        public double Left { get; set; }
        public double Width { get; set; }
        public string Tooltip { get; set; }
        public Brush Color { get; set; }
    }
}