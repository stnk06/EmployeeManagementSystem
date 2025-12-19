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

    public class EventTypeViewModel : BaseViewModel
    {
        private readonly EventTypeRepository _eventTypeRepository;
        private List<EventType> _allEventTypes;

        private ObservableCollection<EventType> _eventTypes;
        public ObservableCollection<EventType> EventTypes
        {
            get => _eventTypes;
            set => SetProperty(ref _eventTypes, value);
        }

        private EventType _selectedEventType;
        public EventType SelectedEventType
        {
            get => _selectedEventType;
            set
            {
                SetProperty(ref _selectedEventType, value);
                if (DeleteCommand is RelayCommand deleteCommand)
                {
                    deleteCommand.RaiseCanExecuteChanged();
                }

                CurrentEventType = value != null
                    ? new EventType { EventTypeID = value.EventTypeID, Name = value.Name }
                    : new EventType();
            }
        }

        private EventType _currentEventType;
        public EventType CurrentEventType
        {
            get => _currentEventType;
            set
            {
                SetProperty(ref _currentEventType, value);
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

        public EventTypeViewModel()
        {
            _eventTypeRepository = new EventTypeRepository();
            _allEventTypes = new List<EventType>();
            EventTypes = new ObservableCollection<EventType>();

            AddCommand = new RelayCommand(AddEventType);
            DeleteCommand = new RelayCommand(DeleteEventType, CanDelete);
            SaveCommand = new RelayCommand(SaveEventType, CanSave);
            CancelCommand = new RelayCommand(CancelOperation);

            CurrentEventType = new EventType();
            SelectedEventType = null;

            LoadEventTypes();
        }

        private void LoadEventTypes()
        {
            try
            {
                ErrorMessage = string.Empty;
                _allEventTypes = _eventTypeRepository.GetAll().ToList();

                EventTypes.Clear();
                foreach (var type in _allEventTypes)
                {
                    EventTypes.Add(type);
                }

                SelectedEventType = null;
                CurrentEventType = new EventType();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки типов событий: {ex.Message}";
                _allEventTypes.Clear();
                EventTypes.Clear();
            }
        }

        private void AddEventType(object parameter)
        {
            SelectedEventType = null;
            CurrentEventType = new EventType();
            ErrorMessage = string.Empty;
        }

        private void DeleteEventType(object parameter)
        {
            if (SelectedEventType == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить тип события '{SelectedEventType.Name}'?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (_eventTypeRepository.Delete(SelectedEventType.EventTypeID))
                {
                    LoadEventTypes();
                }
                else
                {
                    ErrorMessage = "Не удалось удалить тип события. Возможно, он используется в журнале событий.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void SaveEventType(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите сохранить изменения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (CurrentEventType.EventTypeID == 0)
                {
                    _eventTypeRepository.Add(CurrentEventType);
                }
                else
                {
                    _eventTypeRepository.Update(CurrentEventType);
                }
                LoadEventTypes();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void CancelOperation(object parameter)
        {
            SelectedEventType = null;
            CurrentEventType = new EventType();
            ErrorMessage = string.Empty;
        }

        private bool CanDelete(object parameter)
        {
            return SelectedEventType != null;
        }

        private bool CanSave(object parameter)
        {
            return CurrentEventType != null && !string.IsNullOrWhiteSpace(CurrentEventType.Name);
        }
    }
}