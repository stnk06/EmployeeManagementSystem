using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows;

namespace EmployeeManagementSystem.ViewModels
{
    public class EmploymentHistoryViewModel : BaseViewModel
    {
        private readonly EmploymentHistoryRepository _historyRepo;
        private readonly EmployeeRepository _employeeRepo;
        private readonly RecordTypeRepository _recordTypeRepo;
        private readonly PositionRepository _positionRepo;

        private List<EmploymentHistory> _allHistoryRecords;

        private ObservableCollection<EmploymentHistory> _employmentHistory;
        public ObservableCollection<EmploymentHistory> EmploymentHistory
        {
            get => _employmentHistory;
            set => SetProperty(ref _employmentHistory, value);
        }

        private EmploymentHistory _selectedRecord;
        public EmploymentHistory SelectedRecord
        {
            get => _selectedRecord;
            set
            {
                if (SetProperty(ref _selectedRecord, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    if (value != null)
                    {
                        CurrentRecord = new EmploymentHistory
                        {
                            RecordID = value.RecordID,
                            EmployeeID = value.EmployeeID,
                            EmployeeName = value.EmployeeName,
                            BookNumber = value.BookNumber,
                            Organization = value.Organization,
                            PositionHeld = value.PositionHeld,
                            StartDate = value.StartDate,
                            EndDate = value.EndDate,
                            RecordTypeID = value.RecordTypeID,
                            RecordTypeName = value.RecordTypeName,
                            Details = value.Details
                        };

                        if (CurrentRecord.RecordTypeName != null &&
                           (CurrentRecord.RecordTypeName.ToLower().Contains("фамил") ||
                            CurrentRecord.RecordTypeName.ToLower().Contains("персональн")))
                        {
                            NewSurname = CurrentRecord.EmployeeName;
                        }
                        else
                        {
                            NewSurname = string.Empty;
                        }
                    }
                }
            }
        }

        private EmploymentHistory _currentRecord;
        public EmploymentHistory CurrentRecord
        {
            get => _currentRecord;
            set
            {
                if (_currentRecord != null)
                    _currentRecord.PropertyChanged -= OnCurrentRecordPropertyChanged;

                SetProperty(ref _currentRecord, value);

                if (_currentRecord != null)
                    _currentRecord.PropertyChanged += OnCurrentRecordPropertyChanged;

                UpdateVisibilityLogic();

                if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        private string _newSurname;
        public string NewSurname
        {
            get => _newSurname;
            set
            {
                if (SetProperty(ref _newSurname, value))
                {
                    if (CurrentRecord != null)
                    {
                        CurrentRecord.EmployeeName = value;
                    }
                }
            }
        }

        private void OnCurrentRecordPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CurrentRecord.RecordTypeID))
            {
                var type = RecordTypes.FirstOrDefault(t => t.RecordTypeID == CurrentRecord.RecordTypeID);
                if (type != null)
                {
                    CurrentRecord.RecordTypeName = type.Name;
                }
                UpdateVisibilityLogic();
            }

            if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
        }

        private bool _isParametersVisible;
        public bool IsParametersVisible
        {
            get => _isParametersVisible;
            set => SetProperty(ref _isParametersVisible, value);
        }

        private bool _isNewSurnameVisible;
        public bool IsNewSurnameVisible
        {
            get => _isNewSurnameVisible;
            set => SetProperty(ref _isNewSurnameVisible, value);
        }

        private void UpdateVisibilityLogic()
        {
            if (CurrentRecord == null || string.IsNullOrEmpty(CurrentRecord.RecordTypeName))
            {
                IsParametersVisible = true;
                IsNewSurnameVisible = false;
                return;
            }

            string type = CurrentRecord.RecordTypeName.ToLower();

            IsParametersVisible = type.Contains("прием") || type.Contains("перевод") || type.Contains("увольнение");

            IsNewSurnameVisible = type.Contains("смена фамилии") || type.Contains("изменение персональных");
        }

        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<RecordType> RecordTypes { get; set; }
        public ObservableCollection<Position> Positions { get; set; }

        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set
            {
                SetProperty(ref _filterText, value);
                ApplyFilter();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public EmploymentHistoryViewModel()
        {
            _historyRepo = new EmploymentHistoryRepository();
            _employeeRepo = new EmployeeRepository();
            _recordTypeRepo = new RecordTypeRepository();
            _positionRepo = new PositionRepository();

            EmploymentHistory = new ObservableCollection<EmploymentHistory>();
            Employees = new ObservableCollection<Employee>();
            RecordTypes = new ObservableCollection<RecordType>();
            Positions = new ObservableCollection<Position>();
            _allHistoryRecords = new List<EmploymentHistory>();

            AddCommand = new RelayCommand(AddRecordAction);
            DeleteCommand = new RelayCommand(DeleteRecordAction, p => SelectedRecord != null);
            SaveCommand = new RelayCommand(SaveRecordAction, CanSaveRecord);
            CancelCommand = new RelayCommand(p => { SelectedRecord = null; CurrentRecord = null; });

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                ErrorMessage = string.Empty;

                var emps = _employeeRepo.GetAll();
                Employees.Clear();
                foreach (var e in emps) Employees.Add(e);

                var rTypes = _recordTypeRepo.GetAll();
                RecordTypes.Clear();
                foreach (var t in rTypes) RecordTypes.Add(t);

                var positions = _positionRepo.GetAll();
                Positions.Clear();
                foreach (var p in positions) Positions.Add(p);

                _allHistoryRecords = _historyRepo.GetAll();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private void ApplyFilter()
        {
            EmploymentHistory.Clear();
            var query = FilterText?.ToLower() ?? "";

            var filtered = _allHistoryRecords.Where(r =>
                string.IsNullOrWhiteSpace(query) ||
                (r.EmployeeName != null && r.EmployeeName.ToLower().Contains(query)) ||
                (r.Organization != null && r.Organization.ToLower().Contains(query)) ||
                (r.PositionHeld != null && r.PositionHeld.ToLower().Contains(query))
            ).OrderBy(r => r.EmployeeName).ThenByDescending(r => r.StartDate);

            foreach (var item in filtered) EmploymentHistory.Add(item);
        }

        private void AddRecordAction(object parameter)
        {
            SelectedRecord = null;
            CurrentRecord = new EmploymentHistory
            {
                StartDate = DateTime.Today,
                BookNumber = "ТК-"
            };
            NewSurname = string.Empty;
        }

        private void DeleteRecordAction(object parameter)
        {
            if (SelectedRecord == null) return;
            if (MessageBox.Show("Удалить эту запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No) return;

            try
            {
                _historyRepo.Delete(SelectedRecord.RecordID);
                _allHistoryRecords.RemoveAll(r => r.RecordID == SelectedRecord.RecordID);
                ApplyFilter();
                CurrentRecord = null;
                SelectedRecord = null;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private void SaveRecordAction(object parameter)
        {
            UpdateVisibilityLogic();

            if (!CurrentRecord.IsValid)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля корректно.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsNewSurnameVisible && string.IsNullOrWhiteSpace(NewSurname))
            {
                MessageBox.Show("Пожалуйста, введите новую фамилию.", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (!IsNewSurnameVisible)
                {
                    var emp = Employees.FirstOrDefault(e => e.EmployeeID == CurrentRecord.EmployeeID);
                    if (emp != null) CurrentRecord.EmployeeName = emp.FullName;
                }
                else
                {
                    CurrentRecord.EmployeeName = NewSurname;
                }

                var rType = RecordTypes.FirstOrDefault(rt => rt.RecordTypeID == CurrentRecord.RecordTypeID);
                if (rType != null) CurrentRecord.RecordTypeName = rType.Name;

         
                bool syncSuccess = SyncEmployeeData(CurrentRecord);

                if (CurrentRecord.RecordID == 0)
                {
                    int newId = _historyRepo.Add(CurrentRecord);
                    CurrentRecord.RecordID = newId;
                    _allHistoryRecords.Add(CurrentRecord);
                }
                else
                {
                    _historyRepo.Update(CurrentRecord);
                    var index = _allHistoryRecords.FindIndex(r => r.RecordID == CurrentRecord.RecordID);
                    if (index >= 0) _allHistoryRecords[index] = CurrentRecord;
                }

                ApplyFilter();
                MessageBox.Show("Запись истории сохранена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                SelectedRecord = null;
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        private bool SyncEmployeeData(EmploymentHistory historyRecord)
        {
            if (historyRecord == null || historyRecord.EmployeeID == 0) return true;

            var employee = _employeeRepo.GetById(historyRecord.EmployeeID);
            if (employee == null) return true;

            string type = historyRecord.RecordTypeName?.ToLower() ?? "";

            StringBuilder changeLog = new StringBuilder();
            bool changesDetected = false;

            string newLastName = null;
            int? newPositionID = null;
            DateTime? newHireDate = null;

            if (type.Contains("смена фамилии") || type.Contains("изменение персональных"))
            {
                if (!string.IsNullOrWhiteSpace(NewSurname))
                {

                    string currentLast = employee.LastName;
                    var parts = NewSurname.Trim().Split(' ');
                    string proposedLast = parts.Length > 0 ? parts[0] : NewSurname;

                    if (!string.Equals(currentLast, proposedLast, StringComparison.OrdinalIgnoreCase))
                    {
                        changeLog.AppendLine($"• Фамилия: {currentLast} -> {proposedLast}");
                        newLastName = proposedLast;
                        changesDetected = true;
                    }
                }
            }

            if (type.Contains("прием") || type.Contains("перевод"))
            {
                var pos = Positions.FirstOrDefault(p => p.Title.Equals(historyRecord.PositionHeld, StringComparison.OrdinalIgnoreCase));
                if (pos != null && pos.PositionID != employee.PositionID)
                {
                    var oldPosName = Positions.FirstOrDefault(p => p.PositionID == employee.PositionID)?.Title ?? "Нет";
                    changeLog.AppendLine($"• Должность: {oldPosName} -> {pos.Title}");
                    newPositionID = pos.PositionID;
                    changesDetected = true;
                }

                if (type.Contains("прием"))
                {
                    if (employee.HireDate != historyRecord.StartDate)
                    {
                        changeLog.AppendLine($"• Дата приема: {employee.HireDate:d} -> {historyRecord.StartDate:d}");
                        newHireDate = historyRecord.StartDate;
                        changesDetected = true;
                    }
                }
            }


            if (!changesDetected) return true;

            var result = MessageBox.Show(
                $"Внимание! На основании этой записи будут внесены изменения в карточку сотрудника:\n\n{changeLog}\nПрименить эти изменения?",
                "Синхронизация данных",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.No) return true; 

            try
            {
                bool needUpdate = false;
                if (newLastName != null)
                {
                    employee.LastName = newLastName;
                    needUpdate = true;
                }
                if (newPositionID != null)
                {
                    employee.PositionID = newPositionID.Value;
                    needUpdate = true;
                }
                if (newHireDate != null)
                {
                    employee.HireDate = newHireDate.Value;
                    needUpdate = true;
                }

                if (needUpdate)
                {
                    _employeeRepo.Update(employee);

                    var localEmp = Employees.FirstOrDefault(e => e.EmployeeID == employee.EmployeeID);
                    if (localEmp != null)
                    {
                        if (newLastName != null) localEmp.LastName = newLastName;
                        if (newPositionID != null) localEmp.PositionID = newPositionID.Value;
                        if (newHireDate != null) localEmp.HireDate = newHireDate.Value;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private bool CanSaveRecord(object parameter)
        {
            return CurrentRecord != null && CurrentRecord.IsValid;
        }
    }
}