using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace EmployeeManagementSystem.ViewModels
{
    public class TrainingTypeViewModel : BaseViewModel
    {
        private readonly TrainingTypeRepository _trainingTypeRepository;
        private List<TrainingType> _allTrainingTypes;

        private ObservableCollection<TrainingType> _trainingTypes;
        public ObservableCollection<TrainingType> TrainingTypes
        {
            get => _trainingTypes;
            set => SetProperty(ref _trainingTypes, value);
        }

        private TrainingType _selectedTrainingType;
        public TrainingType SelectedTrainingType
        {
            get => _selectedTrainingType;
            set
            {
                if (SetProperty(ref _selectedTrainingType, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    CurrentTrainingType = value != null
                        ? new TrainingType { TrainingTypeID = value.TrainingTypeID, Name = value.Name }
                        : new TrainingType();
                }
            }
        }

        private TrainingType _currentTrainingType;
        public TrainingType CurrentTrainingType
        {
            get => _currentTrainingType;
            set
            {
                SetProperty(ref _currentTrainingType, value);
                if (SaveCommand is RelayCommand saveCommand)
                {
                    saveCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set => SetProperty(ref _filterText, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public TrainingTypeViewModel()
        {
            _trainingTypeRepository = new TrainingTypeRepository();
            _allTrainingTypes = new List<TrainingType>();
            TrainingTypes = new ObservableCollection<TrainingType>();

            AddCommand = new RelayCommand(AddTrainingType);
            DeleteCommand = new RelayCommand(DeleteTrainingType, CanDelete);
            SaveCommand = new RelayCommand(SaveTrainingType, CanSave);
            CancelCommand = new RelayCommand(CancelOperation);

            CurrentTrainingType = new TrainingType();
            SelectedTrainingType = null;

            LoadTrainingTypes();
        }

        private void LoadTrainingTypes()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allTrainingTypes = _trainingTypeRepository.GetAll().ToList();

                TrainingTypes.Clear();
                foreach (var type in _allTrainingTypes)
                {
                    TrainingTypes.Add(type);
                }

                SelectedTrainingType = null;
                CurrentTrainingType = new TrainingType();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки типов обучения: {ex.Message}";
                _allTrainingTypes.Clear();
                TrainingTypes.Clear();
            }
        }

        private void AddTrainingType(object parameter)
        {
            SelectedTrainingType = null;
            CurrentTrainingType = new TrainingType();
            ErrorMessage = string.Empty;
        }

        private void DeleteTrainingType(object parameter)
        {
            if (SelectedTrainingType == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить тип обучения '{SelectedTrainingType.Name}'?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (_trainingTypeRepository.Delete(SelectedTrainingType.TrainingTypeID))
                {
                    LoadTrainingTypes();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить тип обучения. Возможно, он используется.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SaveTrainingType(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (CurrentTrainingType.TrainingTypeID == 0)
                {
                    _trainingTypeRepository.Add(CurrentTrainingType);
                }
                else
                {
                    _trainingTypeRepository.Update(CurrentTrainingType);
                }
                LoadTrainingTypes();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void CancelOperation(object parameter)
        {
            SelectedTrainingType = null;
            CurrentTrainingType = new TrainingType();
            ErrorMessage = string.Empty;
        }

        private bool CanDelete(object parameter)
        {
            return SelectedTrainingType != null;
        }

        private bool CanSave(object parameter)
        {
            return CurrentTrainingType != null && !string.IsNullOrWhiteSpace(CurrentTrainingType.Name);
        }
    }
}