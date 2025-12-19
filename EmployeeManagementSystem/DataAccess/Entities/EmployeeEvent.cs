using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EmployeeManagementSystem.DataAccess.Entities
{
    public class EmployeeEvent : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _eventID;
        private int _employeeID;
        private string _employeeName;
        private int _eventTypeID;
        private string _eventTypeName;
        private DateTime _eventDate;
        private string _details;
        private int? _newDepartmentID;
        private string _newDepartmentName;
        private int? _newPositionID;
        private string _newPositionTitle;

        public int EventID
        {
            get => _eventID;
            set => SetProperty(ref _eventID, value);
        }

        public int EmployeeID
        {
            get => _employeeID;
            set => SetProperty(ref _employeeID, value);
        }

        public string EmployeeName
        {
            get => _employeeName;
            set => SetProperty(ref _employeeName, value);
        }

        public int EventTypeID
        {
            get => _eventTypeID;
            set => SetProperty(ref _eventTypeID, value);
        }

        public string EventTypeName
        {
            get => _eventTypeName;
            set
            {
                if (SetProperty(ref _eventTypeName, value))
                {
                    OnPropertyChanged(nameof(NewDepartmentID));
                    OnPropertyChanged(nameof(NewPositionID));
                }
            }
        }

        public DateTime EventDate
        {
            get => _eventDate;
            set => SetProperty(ref _eventDate, value);
        }

        public string Details
        {
            get => _details;
            set => SetProperty(ref _details, value);
        }

        public int? NewDepartmentID
        {
            get => _newDepartmentID;
            set => SetProperty(ref _newDepartmentID, value);
        }

        public string NewDepartmentName
        {
            get => _newDepartmentName;
            set => SetProperty(ref _newDepartmentName, value);
        }

        public int? NewPositionID
        {
            get => _newPositionID;
            set => SetProperty(ref _newPositionID, value);
        }

        public string NewPositionTitle
        {
            get => _newPositionTitle;
            set => SetProperty(ref _newPositionTitle, value);
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        #endregion

        #region IDataErrorInfo

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string error = null;

                switch (columnName)
                {
                    case nameof(EmployeeID):
                        if (EmployeeID <= 0)
                            error = "Выберите сотрудника.";
                        break;

                    case nameof(EventTypeID):
                        if (EventTypeID <= 0)
                            error = "Выберите тип события.";
                        break;

                    case nameof(EventDate):
                        if (EventDate == default(DateTime))
                            error = "Укажите дату события.";
                        break;

                    case nameof(NewDepartmentID):
                        if (IsTransferOrHiring() && (NewDepartmentID == null || NewDepartmentID <= 0))
                            error = "Для этого события необходимо указать новый отдел.";
                        break;

                    case nameof(NewPositionID):
                        if (IsTransferOrHiring() && (NewPositionID == null || NewPositionID <= 0))
                            error = "Для этого события необходимо указать новую должность.";
                        break;
                }

                return error;
            }
        }


        private bool IsTransferOrHiring()
        {
            if (string.IsNullOrEmpty(EventTypeName)) return false;

            string type = EventTypeName.ToLower();
            return type.Contains("прием") || type.Contains("перевод") || type.Contains("изменение должности");
        }

        public bool IsValid
        {
            get
            {
                return string.IsNullOrEmpty(this[nameof(EmployeeID)]) &&
                       string.IsNullOrEmpty(this[nameof(EventTypeID)]) &&
                       string.IsNullOrEmpty(this[nameof(EventDate)]) &&
                       string.IsNullOrEmpty(this[nameof(NewDepartmentID)]) &&
                       string.IsNullOrEmpty(this[nameof(NewPositionID)]);
            }
        }

        #endregion
    }
}