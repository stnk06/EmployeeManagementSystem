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

    public class PositionViewModel : BaseViewModel
    {
        private readonly PositionRepository _positionRepository;
        private List<Position> _allPositions;

        private ObservableCollection<Position> _positions;
        public ObservableCollection<Position> Positions
        {
            get => _positions;
            set => SetProperty(ref _positions, value);
        }

        private Position _selectedPosition;
        public Position SelectedPosition
        {
            get => _selectedPosition;
            set
            {
                SetProperty(ref _selectedPosition, value);
                if (DeleteCommand is RelayCommand deleteCommand)
                {
                    deleteCommand.RaiseCanExecuteChanged();
                }
                CurrentPosition = value != null
                    ? new Position
                    {
                        PositionID = value.PositionID,
                        Title = value.Title,
                        BaseSalary = value.BaseSalary
                    }
                    : new Position();
            }
        }

        private Position _currentPosition;
        public Position CurrentPosition
        {
            get => _currentPosition;
            set
            {
                SetProperty(ref _currentPosition, value);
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

        public PositionViewModel()
        {
            _positionRepository = new PositionRepository();
            _allPositions = new List<Position>();
            Positions = new ObservableCollection<Position>();

            AddCommand = new RelayCommand(AddPosition);
            DeleteCommand = new RelayCommand(DeletePosition, CanDelete);
            SaveCommand = new RelayCommand(SavePosition, CanSave);
            CancelCommand = new RelayCommand(CancelOperation);

            CurrentPosition = new Position();
            SelectedPosition = null;

            LoadPositions();
        }

        private void LoadPositions()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allPositions = _positionRepository.GetAll().ToList();

                Positions.Clear();
                foreach (var pos in _allPositions)
                {
                    Positions.Add(pos);
                }

                SelectedPosition = null;
                CurrentPosition = new Position();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки должностей: {ex.Message}";
                _allPositions.Clear();
                Positions.Clear();
            }
        }

        private void AddPosition(object parameter)
        {
            SelectedPosition = null;
            CurrentPosition = new Position();
            ErrorMessage = string.Empty;
        }

        private void DeletePosition(object parameter)
        {
            if (SelectedPosition == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить должность '{SelectedPosition.Title}'?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (_positionRepository.Delete(SelectedPosition.PositionID))
                {
                    LoadPositions();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить должность. Возможно, она используется.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SavePosition(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (CurrentPosition.PositionID == 0)
                {
                    _positionRepository.Add(CurrentPosition);
                }
                else
                {
                    _positionRepository.Update(CurrentPosition);
                }
                LoadPositions();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void CancelOperation(object parameter)
        {
            SelectedPosition = null;
            CurrentPosition = new Position();
            ErrorMessage = string.Empty;
        }

        private bool CanDelete(object parameter)
        {
            return SelectedPosition != null;
        }

        private bool CanSave(object parameter)
        {
            return CurrentPosition != null &&
                   !string.IsNullOrWhiteSpace(CurrentPosition.Title) &&
                   CurrentPosition.BaseSalary > 0;
        }
    }
}