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
    public class VacationTypeViewModel : BaseViewModel
    {
        private readonly VacationTypeRepository _vacationTypeRepository;
        private List<VacationType> _allVacationTypes;

        private ObservableCollection<VacationType> _vacationTypes;
        public ObservableCollection<VacationType> VacationTypes
        {
            get => _vacationTypes;
            set => SetProperty(ref _vacationTypes, value);
        }

        private VacationType _selectedVacationType;
        public VacationType SelectedVacationType
        {
            get => _selectedVacationType;
            set
            {
                if (SetProperty(ref _selectedVacationType, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    // Создаем копию для редактирования
                    CurrentVacationType = value != null
                        ? new VacationType { VacationTypeID = value.VacationTypeID, Name = value.Name }
                        : new VacationType();
                }
            }
        }

        private VacationType _currentVacationType;
        public VacationType CurrentVacationType
        {
            get => _currentVacationType;
            set
            {
                SetProperty(ref _currentVacationType, value);
                if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set => SetProperty(ref _filterText, value); // Используется только для подсветки
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public VacationTypeViewModel()
        {
            _vacationTypeRepository = new VacationTypeRepository();
            _allVacationTypes = new List<VacationType>();
            VacationTypes = new ObservableCollection<VacationType>();

            CurrentVacationType = new VacationType();

            AddCommand = new RelayCommand(AddVacationType);
            DeleteCommand = new RelayCommand(DeleteVacationType, p => SelectedVacationType != null);
            SaveCommand = new RelayCommand(SaveVacationType, CanSave);
            CancelCommand = new RelayCommand(p => { SelectedVacationType = null; CurrentVacationType = null; });

            LoadVacationTypes();
        }

        private void LoadVacationTypes()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allVacationTypes = _vacationTypeRepository.GetAll().ToList();

                VacationTypes.Clear();
                foreach (var type in _allVacationTypes)
                {
                    VacationTypes.Add(type);
                }

                SelectedVacationType = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки типов отпусков: {ex.Message}";
            }
        }

        private void AddVacationType(object parameter)
        {
            SelectedVacationType = null;
            CurrentVacationType = new VacationType();
        }

        private void DeleteVacationType(object parameter)
        {
            if (SelectedVacationType == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить тип отпуска '{SelectedVacationType.Name}'?",
                                          "Подтверждение удаления",
                                          MessageBoxButton.YesNo,
                                          MessageBoxImage.Warning);
            if (result == MessageBoxResult.No) return;

            try
            {
                if (_vacationTypeRepository.Delete(SelectedVacationType.VacationTypeID))
                {
                    LoadVacationTypes();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить тип отпуска. Возможно, он используется.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SaveVacationType(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            try
            {
                if (CurrentVacationType.VacationTypeID == 0)
                {
                    _vacationTypeRepository.Add(CurrentVacationType);
                }
                else
                {
                    _vacationTypeRepository.Update(CurrentVacationType);
                }
                LoadVacationTypes();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private bool CanSave(object parameter)
        {
            return CurrentVacationType != null && !string.IsNullOrWhiteSpace(CurrentVacationType.Name);
        }
    }
}