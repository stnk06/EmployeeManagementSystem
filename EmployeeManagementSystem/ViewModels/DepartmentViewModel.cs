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

    public class DepartmentViewModel : BaseViewModel
    {
        private readonly DepartmentRepository _departmentRepository;
        private List<Department> _allDepartments;

        private ObservableCollection<Department> _departments;
        public ObservableCollection<Department> Departments
        {
            get => _departments;
            set => SetProperty(ref _departments, value);
        }

        private Department _selectedDepartment;
        public Department SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                SetProperty(ref _selectedDepartment, value);
                if (DeleteCommand is RelayCommand deleteCommand)
                {
                    deleteCommand.RaiseCanExecuteChanged();
                }
                CurrentDepartment = value != null
                    ? new Department
                    {
                        DepartmentID = value.DepartmentID,
                        Name = value.Name,
                        HeadEmployeeID = value.HeadEmployeeID,
                        HeadName = value.HeadName
                    }
                    : new Department();
            }
        }

        private Department _currentDepartment;
        public Department CurrentDepartment
        {
            get => _currentDepartment;
            set
            {
                SetProperty(ref _currentDepartment, value);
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

        public DepartmentViewModel()
        {
            _departmentRepository = new DepartmentRepository();
            _allDepartments = new List<Department>();
            Departments = new ObservableCollection<Department>();

            AddCommand = new RelayCommand(AddDepartment);
            DeleteCommand = new RelayCommand(DeleteDepartment, CanDelete);
            SaveCommand = new RelayCommand(SaveDepartment, CanSave);
            CancelCommand = new RelayCommand(CancelOperation);

            CurrentDepartment = new Department();
            SelectedDepartment = null;

            LoadDepartments();
        }

        private void LoadDepartments()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allDepartments = _departmentRepository.GetAll().ToList();

                // Заполняем коллекцию всеми записями (без фильтрации)
                Departments.Clear();
                foreach (var dept in _allDepartments)
                {
                    Departments.Add(dept);
                }

                SelectedDepartment = null;
                CurrentDepartment = new Department();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки отделов: {ex.Message}";
                _allDepartments.Clear();
                Departments.Clear();
            }
        }

        private void AddDepartment(object parameter)
        {
            SelectedDepartment = null;
            CurrentDepartment = new Department();
            ErrorMessage = string.Empty;
        }

        private void DeleteDepartment(object parameter)
        {
            if (SelectedDepartment == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить отдел '{SelectedDepartment.Name}'?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }

            ErrorMessage = string.Empty;
            try
            {
                if (_departmentRepository.Delete(SelectedDepartment.DepartmentID))
                {
                    LoadDepartments();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить отдел. Возможно, в нем числятся сотрудники.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления отдела: {ex.Message}";
            }
        }

        private void SaveDepartment(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }

            ErrorMessage = string.Empty;
            try
            {
                if (CurrentDepartment.DepartmentID == 0)
                {
                    _departmentRepository.Add(CurrentDepartment);
                }
                else
                {
                    _departmentRepository.Update(CurrentDepartment);
                }
                LoadDepartments();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения отдела: {ex.Message}";
            }
        }

        private void CancelOperation(object parameter)
        {
            SelectedDepartment = null;
            CurrentDepartment = new Department();
            ErrorMessage = string.Empty;
        }

        private bool CanDelete(object parameter)
        {
            return SelectedDepartment != null;
        }

        private bool CanSave(object parameter)
        {
            return CurrentDepartment != null && !string.IsNullOrWhiteSpace(CurrentDepartment.Name);
        }
    }
}