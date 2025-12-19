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
    public class TrainingViewModel : BaseViewModel
    {
        private readonly TrainingRepository _trainingRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly TrainingTypeRepository _trainingTypeRepository;

        private ObservableCollection<Training> _trainingRecords;
        public ObservableCollection<Training> TrainingRecords
        {
            get => _trainingRecords;
            set => SetProperty(ref _trainingRecords, value);
        }

        private Training _selectedTraining;
        public Training SelectedTraining
        {
            get => _selectedTraining;
            set
            {
                if (SetProperty(ref _selectedTraining, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    if (value != null)
                    {
                        CurrentTraining = new Training
                        {
                            TrainingID = value.TrainingID,
                            EmployeeID = value.EmployeeID,
                            EmployeeName = value.EmployeeName,
                            TrainingTypeID = value.TrainingTypeID,
                            TrainingTypeName = value.TrainingTypeName,
                            StartDate = value.StartDate,
                            EndDate = value.EndDate,
                            Description = value.Description,
                            Result = value.Result
                        };
                    }
                }
            }
        }

        private Training _currentTraining;
        public Training CurrentTraining
        {
            get => _currentTraining;
            set
            {
                if (_currentTraining != null)
                    _currentTraining.PropertyChanged -= OnCurrentTrainingPropertyChanged;

                SetProperty(ref _currentTraining, value);

                if (_currentTraining != null)
                    _currentTraining.PropertyChanged += OnCurrentTrainingPropertyChanged;

                if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        private void OnCurrentTrainingPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
        }

        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<TrainingType> TrainingTypes { get; set; }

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

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        private int? _filterTrainingTypeID;
        public int? FilterTrainingTypeID
        {
            get => _filterTrainingTypeID;
            set => SetProperty(ref _filterTrainingTypeID, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ApplyFilterCommand { get; }
        public ICommand ResetFilterCommand { get; }

        public TrainingViewModel()
        {
            _trainingRepository = new TrainingRepository();
            _employeeRepository = new EmployeeRepository();
            _trainingTypeRepository = new TrainingTypeRepository();

            TrainingRecords = new ObservableCollection<Training>();
            Employees = new ObservableCollection<Employee>();
            TrainingTypes = new ObservableCollection<TrainingType>();

            CurrentTraining = new Training { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(7) };

            AddCommand = new RelayCommand(AddTraining);
            DeleteCommand = new RelayCommand(DeleteTraining, p => SelectedTraining != null);
            SaveCommand = new RelayCommand(SaveTraining, CanSave);
            CancelCommand = new RelayCommand(p => { SelectedTraining = null; CurrentTraining = null; });
            ApplyFilterCommand = new RelayCommand(ApplyFilter);
            ResetFilterCommand = new RelayCommand(ResetFilter);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                ErrorMessage = string.Empty;

                var employees = _employeeRepository.GetAll();
                Employees.Clear();
                foreach (var e in employees) Employees.Add(e);

                var types = _trainingTypeRepository.GetAll();
                TrainingTypes.Clear();
                foreach (var t in types) TrainingTypes.Add(t);

                ApplyFilter();
                SelectedTraining = null;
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

                var filteredData = _trainingRepository.GetByFilters(FilterStartDateFrom, FilterStartDateTo, null);

                if (FilterTrainingTypeID.HasValue)
                {
                    filteredData = filteredData.Where(t => t.TrainingTypeID == FilterTrainingTypeID.Value).ToList();
                }

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    string search = SearchText.ToLower();
                    filteredData = filteredData.Where(t =>
                        (t.EmployeeName != null && t.EmployeeName.ToLower().Contains(search)) ||
                        (t.TrainingTypeName != null && t.TrainingTypeName.ToLower().Contains(search)) ||
                        (t.Description != null && t.Description.ToLower().Contains(search)) ||
                        (t.Result != null && t.Result.ToLower().Contains(search))
                    ).ToList();
                }

                TrainingRecords.Clear();
                foreach (var item in filteredData) TrainingRecords.Add(item);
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
            SearchText = null;
            FilterTrainingTypeID = null;
            ApplyFilter();
        }

        private void AddTraining(object parameter)
        {
            SelectedTraining = null;
            CurrentTraining = new Training
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(7)
            };
        }

        private void DeleteTraining(object parameter)
        {
            if (SelectedTraining == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту запись об обучении?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No) return;

            try
            {
                _trainingRepository.Delete(SelectedTraining.TrainingID);
                ApplyFilter();
                SelectedTraining = null;
                CurrentTraining = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SaveTraining(object parameter)
        {
            if (!CurrentTraining.IsValid)
            {
                MessageBox.Show("Пожалуйста, проверьте корректность заполнения полей (сотрудник, тип, даты).", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No) return;

            try
            {
                if (CurrentTraining.TrainingID == 0)
                {
                    _trainingRepository.Add(CurrentTraining);
                }
                else
                {
                    _trainingRepository.Update(CurrentTraining);
                }
                ApplyFilter();
                SelectedTraining = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private bool CanSave(object parameter)
        {
            return CurrentTraining != null && CurrentTraining.IsValid;
        }
    }
}