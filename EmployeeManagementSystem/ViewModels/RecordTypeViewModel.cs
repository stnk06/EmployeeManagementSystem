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

    public class RecordTypeViewModel : BaseViewModel
    {
        private readonly RecordTypeRepository _recordTypeRepository;
        private List<RecordType> _allRecordTypes;

        private ObservableCollection<RecordType> _recordTypes;
        public ObservableCollection<RecordType> RecordTypes
        {
            get => _recordTypes;
            set => SetProperty(ref _recordTypes, value);
        }

        private RecordType _selectedRecordType;
        public RecordType SelectedRecordType
        {
            get => _selectedRecordType;
            set
            {
                SetProperty(ref _selectedRecordType, value);
                if (DeleteCommand is RelayCommand deleteCommand)
                {
                    deleteCommand.RaiseCanExecuteChanged();
                }

                CurrentRecordType = value != null
                    ? new RecordType { RecordTypeID = value.RecordTypeID, Name = value.Name }
                    : new RecordType();
            }
        }

        private RecordType _currentRecordType;
        public RecordType CurrentRecordType
        {
            get => _currentRecordType;
            set
            {
                SetProperty(ref _currentRecordType, value);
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

        public RecordTypeViewModel()
        {
            _recordTypeRepository = new RecordTypeRepository();
            _allRecordTypes = new List<RecordType>();
            RecordTypes = new ObservableCollection<RecordType>();

            AddCommand = new RelayCommand(AddRecordType);
            DeleteCommand = new RelayCommand(DeleteRecordType, CanDelete);
            SaveCommand = new RelayCommand(SaveRecordType, CanSave);
            CancelCommand = new RelayCommand(CancelOperation);

            CurrentRecordType = new RecordType();
            SelectedRecordType = null;

            LoadRecordTypes();
        }

        private void LoadRecordTypes()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allRecordTypes = _recordTypeRepository.GetAll().ToList();

                RecordTypes.Clear();
                foreach (var type in _allRecordTypes)
                {
                    RecordTypes.Add(type);
                }

                SelectedRecordType = null;
                CurrentRecordType = new RecordType();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки типов записей: {ex.Message}";
                _allRecordTypes.Clear();
                RecordTypes.Clear();
            }
        }

        private void AddRecordType(object parameter)
        {
            SelectedRecordType = null;
            CurrentRecordType = new RecordType();
            ErrorMessage = string.Empty;
        }

        private void DeleteRecordType(object parameter)
        {
            if (SelectedRecordType == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить тип записи '{SelectedRecordType.Name}'?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (_recordTypeRepository.Delete(SelectedRecordType.RecordTypeID))
                {
                    LoadRecordTypes();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить тип записи. Возможно, он используется в трудовой истории.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SaveRecordType(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (CurrentRecordType.RecordTypeID == 0)
                {
                    _recordTypeRepository.Add(CurrentRecordType);
                }
                else
                {
                    _recordTypeRepository.Update(CurrentRecordType);
                }
                LoadRecordTypes();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void CancelOperation(object parameter)
        {
            SelectedRecordType = null;
            CurrentRecordType = new RecordType();
            ErrorMessage = string.Empty;
        }

        private bool CanDelete(object parameter)
        {
            return SelectedRecordType != null;
        }

        private bool CanSave(object parameter)
        {
            return CurrentRecordType != null && !string.IsNullOrWhiteSpace(CurrentRecordType.Name);
        }
    }
}