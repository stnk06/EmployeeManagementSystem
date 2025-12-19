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
    public class VacationStatusViewModel : BaseViewModel
    {
        private readonly VacationStatusRepository _vacationStatusRepository;
        private List<VacationStatus> _allVacationStatuses;

        private ObservableCollection<VacationStatus> _vacationStatuses;
        public ObservableCollection<VacationStatus> VacationStatuses
        {
            get => _vacationStatuses;
            set => SetProperty(ref _vacationStatuses, value);
        }

        private VacationStatus _selectedVacationStatus;
        public VacationStatus SelectedVacationStatus
        {
            get => _selectedVacationStatus;
            set
            {
                if (SetProperty(ref _selectedVacationStatus, value))
                {
                    ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();

                    CurrentVacationStatus = value != null
                        ? new VacationStatus { StatusID = value.StatusID, Name = value.Name }
                        : new VacationStatus();
                }
            }
        }

        private VacationStatus _currentVacationStatus;
        public VacationStatus CurrentVacationStatus
        {
            get => _currentVacationStatus;
            set
            {
                SetProperty(ref _currentVacationStatus, value);
                if (SaveCommand != null) ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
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

        public VacationStatusViewModel()
        {
            _vacationStatusRepository = new VacationStatusRepository();
            _allVacationStatuses = new List<VacationStatus>();
            VacationStatuses = new ObservableCollection<VacationStatus>();

            CurrentVacationStatus = new VacationStatus();

            AddCommand = new RelayCommand(AddVacationStatus);
            DeleteCommand = new RelayCommand(DeleteVacationStatus, p => SelectedVacationStatus != null);
            SaveCommand = new RelayCommand(SaveVacationStatus, CanSave);
            CancelCommand = new RelayCommand(p => { SelectedVacationStatus = null; CurrentVacationStatus = null; });

            LoadVacationStatuses();
        }

        private void LoadVacationStatuses()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allVacationStatuses = _vacationStatusRepository.GetAll().ToList();

                VacationStatuses.Clear();
                foreach (var status in _allVacationStatuses)
                {
                    VacationStatuses.Add(status);
                }

                SelectedVacationStatus = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки статусов: {ex.Message}";
            }
        }

        private void AddVacationStatus(object parameter)
        {
            SelectedVacationStatus = null;
            CurrentVacationStatus = new VacationStatus();
        }

        private void DeleteVacationStatus(object parameter)
        {
            if (SelectedVacationStatus == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить статус '{SelectedVacationStatus.Name}'?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No) return;

            try
            {
                if (_vacationStatusRepository.Delete(SelectedVacationStatus.StatusID))
                {
                    LoadVacationStatuses();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить статус. Возможно, он используется.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SaveVacationStatus(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            try
            {
                if (CurrentVacationStatus.StatusID == 0)
                {
                    _vacationStatusRepository.Add(CurrentVacationStatus);
                }
                else
                {
                    _vacationStatusRepository.Update(CurrentVacationStatus);
                }
                LoadVacationStatuses();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private bool CanSave(object parameter)
        {
            return CurrentVacationStatus != null && !string.IsNullOrWhiteSpace(CurrentVacationStatus.Name);
        }
    }
}