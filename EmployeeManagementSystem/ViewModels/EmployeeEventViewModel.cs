using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace EmployeeManagementSystem.ViewModels
{
    public class EmployeeEventViewModel : BaseViewModel
    {
        private readonly EmployeeEventRepository _eventRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly DepartmentRepository _departmentRepository;
        private readonly PositionRepository _positionRepository;
        private readonly EventTypeRepository _eventTypeRepository;

        private ObservableCollection<EmployeeEvent> _employeeEvents;
        public ObservableCollection<EmployeeEvent> EmployeeEvents
        {
            get => _employeeEvents;
            set => SetProperty(ref _employeeEvents, value);
        }

        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<EventType> EventTypes { get; set; }
        public ObservableCollection<Department> Departments { get; set; }
        public ObservableCollection<Position> Positions { get; set; }

        private EmployeeEvent _selectedEmployeeEvent;
        public EmployeeEvent SelectedEmployeeEvent
        {
            get => _selectedEmployeeEvent;
            set
            {
                if (SetProperty(ref _selectedEmployeeEvent, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    if (value != null)
                    {
                        CurrentEmployeeEvent = new EmployeeEvent
                        {
                            EventID = value.EventID,
                            EmployeeID = value.EmployeeID,
                            EmployeeName = value.EmployeeName,
                            EventTypeID = value.EventTypeID,
                            EventTypeName = value.EventTypeName,
                            EventDate = value.EventDate,
                            Details = value.Details,
                            NewDepartmentID = value.NewDepartmentID,
                            NewPositionID = value.NewPositionID
                        };
                    }
                    else
                    {
                        CurrentEmployeeEvent = new EmployeeEvent { EventDate = DateTime.Today };
                    }
                }
            }
        }

        private EmployeeEvent _currentEmployeeEvent;
        public EmployeeEvent CurrentEmployeeEvent
        {
            get => _currentEmployeeEvent;
            set
            {
                if (_currentEmployeeEvent != null)
                    _currentEmployeeEvent.PropertyChanged -= OnCurrentEventPropertyChanged;

                SetProperty(ref _currentEmployeeEvent, value);

                if (_currentEmployeeEvent != null)
                    _currentEmployeeEvent.PropertyChanged += OnCurrentEventPropertyChanged;

                UpdateParametersVisibility();

                if (SaveCommand != null)
                {
                    ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private DateTime? _filterEventDateFrom;
        public DateTime? FilterEventDateFrom
        {
            get => _filterEventDateFrom;
            set => SetProperty(ref _filterEventDateFrom, value);
        }

        private DateTime? _filterEventDateTo;
        public DateTime? FilterEventDateTo
        {
            get => _filterEventDateTo;
            set => SetProperty(ref _filterEventDateTo, value);
        }

        private int? _filterEventTypeID;
        public int? FilterEventTypeID
        {
            get => _filterEventTypeID;
            set => SetProperty(ref _filterEventTypeID, value);
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        private int? _filterNewDepartmentID;
        public int? FilterNewDepartmentID
        {
            get => _filterNewDepartmentID;
            set => SetProperty(ref _filterNewDepartmentID, value);
        }

        private int? _filterNewPositionID;
        public int? FilterNewPositionID
        {
            get => _filterNewPositionID;
            set => SetProperty(ref _filterNewPositionID, value);
        }

        private bool _isParametersVisible;
        public bool IsParametersVisible
        {
            get => _isParametersVisible;
            set => SetProperty(ref _isParametersVisible, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ApplyFilterCommand { get; }
        public ICommand ResetFilterCommand { get; }

        public EmployeeEventViewModel()
        {
            _eventRepository = new EmployeeEventRepository();
            _employeeRepository = new EmployeeRepository();
            _departmentRepository = new DepartmentRepository();
            _positionRepository = new PositionRepository();
            _eventTypeRepository = new EventTypeRepository();

            EmployeeEvents = new ObservableCollection<EmployeeEvent>();
            Employees = new ObservableCollection<Employee>();
            EventTypes = new ObservableCollection<EventType>();
            Departments = new ObservableCollection<Department>();
            Positions = new ObservableCollection<Position>();

            AddCommand = new RelayCommand(AddEvent);
            DeleteCommand = new RelayCommand(async (p) => await DeleteEventAsync(p), p => SelectedEmployeeEvent != null);
            SaveCommand = new RelayCommand(async (p) => await SaveEventAsync(p), CanSave);
            CancelCommand = new RelayCommand(p => { SelectedEmployeeEvent = null; CurrentEmployeeEvent = new EmployeeEvent { EventDate = DateTime.Today }; });
            ApplyFilterCommand = new RelayCommand(ApplyFilter);
            ResetFilterCommand = new RelayCommand(ResetFilter);

            CurrentEmployeeEvent = new EmployeeEvent { EventDate = DateTime.Today };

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

                var types = _eventTypeRepository.GetAll();
                EventTypes.Clear();
                foreach (var t in types) EventTypes.Add(t);

                var depts = _departmentRepository.GetAll();
                Departments.Clear();
                foreach (var d in depts) Departments.Add(d);

                var pos = _positionRepository.GetAll();
                Positions.Clear();
                foreach (var p in pos) Positions.Add(p);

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

                var events = _eventRepository.GetByFilters(
                    FilterEventDateFrom,
                    FilterEventDateTo,
                    SearchText,
                    FilterEventTypeID,
                    FilterNewDepartmentID,
                    FilterNewPositionID
                );

                EmployeeEvents.Clear();
                foreach (var ev in events.OrderByDescending(e => e.EventDate))
                {
                    EmployeeEvents.Add(ev);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка фильтрации: {ex.Message}";
            }
        }

        private void ResetFilter(object parameter)
        {
            FilterEventDateFrom = null;
            FilterEventDateTo = null;
            FilterEventTypeID = null;
            SearchText = null;
            FilterNewDepartmentID = null;
            FilterNewPositionID = null;
            ApplyFilter();
        }

        private void AddEvent(object parameter)
        {
            SelectedEmployeeEvent = null;
            CurrentEmployeeEvent = new EmployeeEvent
            {
                EventDate = DateTime.Today
            };
        }

        private async Task DeleteEventAsync(object parameter)
        {
            if (SelectedEmployeeEvent == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту запись о событии?",
                                         "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.No) return;

            try
            {
                await _eventRepository.DeleteAsync(SelectedEmployeeEvent.EventID);
                ApplyFilter();
                SelectedEmployeeEvent = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private async Task SaveEventAsync(object parameter)
        {
            if (!CurrentEmployeeEvent.IsValid)
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var emp = Employees.FirstOrDefault(e => e.EmployeeID == CurrentEmployeeEvent.EmployeeID);
                if (emp != null) CurrentEmployeeEvent.EmployeeName = emp.FullName;

                var type = EventTypes.FirstOrDefault(t => t.EventTypeID == CurrentEmployeeEvent.EventTypeID);
                if (type != null) CurrentEmployeeEvent.EventTypeName = type.Name;

                if (CurrentEmployeeEvent.NewDepartmentID.HasValue)
                {
                    var d = Departments.FirstOrDefault(dp => dp.DepartmentID == CurrentEmployeeEvent.NewDepartmentID);
                    if (d != null) CurrentEmployeeEvent.NewDepartmentName = d.Name;
                }

                if (CurrentEmployeeEvent.NewPositionID.HasValue)
                {
                    var p = Positions.FirstOrDefault(pos => pos.PositionID == CurrentEmployeeEvent.NewPositionID);
                    if (p != null) CurrentEmployeeEvent.NewPositionTitle = p.Title;
                }

                if (CurrentEmployeeEvent.EventID == 0)
                {
                    await _eventRepository.AddAsync(CurrentEmployeeEvent);
                }
                else
                {
                    await _eventRepository.UpdateAsync(CurrentEmployeeEvent);
                }

                if (IsDismissal(CurrentEmployeeEvent))
                {
                    var result = MessageBox.Show(
                        "Запись об увольнении создана.\n\n" +
                        "Удалить сотрудника из таблицы сотрудников?\n" +
                        "Внимание: Сотрудник будет удален из модуля персонала.",
                        "Подтверждение увольнения",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        await _employeeRepository.DeleteAsync(CurrentEmployeeEvent.EmployeeID);

                        var empToRemove = Employees.FirstOrDefault(e => e.EmployeeID == CurrentEmployeeEvent.EmployeeID);
                        if (empToRemove != null) Employees.Remove(empToRemove);

                        MessageBox.Show("Сотрудник успешно удален из базы данных.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else if (IsTransferOrPromotion(CurrentEmployeeEvent))
                {
                    if (MessageBox.Show("Обновить должность/отдел в карточке сотрудника?", "Синхронизация", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        var employeeToUpdate = await _employeeRepository.GetByIdAsync(CurrentEmployeeEvent.EmployeeID);
                        if (employeeToUpdate != null)
                        {
                            if (CurrentEmployeeEvent.NewDepartmentID.HasValue)
                                employeeToUpdate.DepartmentID = CurrentEmployeeEvent.NewDepartmentID.Value;

                            if (CurrentEmployeeEvent.NewPositionID.HasValue)
                                employeeToUpdate.PositionID = CurrentEmployeeEvent.NewPositionID.Value;

                            await _employeeRepository.UpdateAsync(employeeToUpdate);
                        }
                    }
                }

                ApplyFilter();
                SelectedEmployeeEvent = null; 
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private bool CanSave(object parameter)
        {
            return CurrentEmployeeEvent != null && CurrentEmployeeEvent.IsValid;
        }

        private void OnCurrentEventPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CurrentEmployeeEvent.EventTypeID))
            {
                var type = EventTypes.FirstOrDefault(t => t.EventTypeID == CurrentEmployeeEvent.EventTypeID);
                if (type != null) CurrentEmployeeEvent.EventTypeName = type.Name;

                UpdateParametersVisibility();
            }

            if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
        }

        private void UpdateParametersVisibility()
        {
            if (CurrentEmployeeEvent == null || string.IsNullOrEmpty(CurrentEmployeeEvent.EventTypeName))
            {
                IsParametersVisible = false;
                return;
            }

            IsParametersVisible = IsTransferOrPromotion(CurrentEmployeeEvent);
        }

        private bool IsTransferOrPromotion(EmployeeEvent ev)
        {
            if (string.IsNullOrEmpty(ev.EventTypeName)) return false;
            string name = ev.EventTypeName.ToLower();
            return name.Contains("перевод") || name.Contains("назначение") || name.Contains("повышение") || name.Contains("прием");
        }

        private bool IsDismissal(EmployeeEvent ev)
        {
            if (string.IsNullOrEmpty(ev.EventTypeName)) return false;
            string name = ev.EventTypeName.ToLower();
            return name.Contains("увольнение") || name.Contains("расторжение") || name.Contains("прекращение");
        }
    }
}