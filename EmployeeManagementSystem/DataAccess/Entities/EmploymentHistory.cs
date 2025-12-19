using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace EmployeeManagementSystem.DataAccess.Entities
{
    public class EmploymentHistory : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _recordID;
        private int _employeeID;
        private string _employeeName;
        private string _bookNumber;
        private string _organization;
        private string _positionHeld;
        private DateTime _startDate;
        private DateTime? _endDate;
        private int _recordTypeID;
        private string _recordTypeName;
        private string _details;

        public int RecordID
        {
            get => _recordID;
            set => SetProperty(ref _recordID, value);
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

        public string BookNumber
        {
            get => _bookNumber;
            set => SetProperty(ref _bookNumber, value);
        }

        public string Organization
        {
            get => _organization;
            set => SetProperty(ref _organization, value);
        }

        public string PositionHeld
        {
            get => _positionHeld;
            set => SetProperty(ref _positionHeld, value);
        }

        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (SetProperty(ref _startDate, value))
                {
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                if (SetProperty(ref _endDate, value))
                {
                    OnPropertyChanged(nameof(StartDate));
                }
            }
        }

        public int RecordTypeID
        {
            get => _recordTypeID;
            set => SetProperty(ref _recordTypeID, value);
        }

        public string RecordTypeName
        {
            get => _recordTypeName;
            set
            {
                if (SetProperty(ref _recordTypeName, value))
                {
                    OnPropertyChanged(nameof(Organization));
                    OnPropertyChanged(nameof(PositionHeld));
                }
            }
        }

        public string Details
        {
            get => _details;
            set => SetProperty(ref _details, value);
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

                    case nameof(RecordTypeID):
                        if (RecordTypeID <= 0)
                            error = "Выберите тип записи.";
                        break;

                    case nameof(Organization):
                        if (IsStandardRecord() && string.IsNullOrWhiteSpace(Organization))
                            error = "Укажите название организации.";
                        break;

                    case nameof(PositionHeld):
                        if (IsStandardRecord() && string.IsNullOrWhiteSpace(PositionHeld))
                            error = "Укажите должность.";
                        break;

                    case nameof(BookNumber):
                        if (string.IsNullOrWhiteSpace(BookNumber) || BookNumber == "ТК-")
                            error = "Укажите номер трудовой книжки.";
                        else if (!Regex.IsMatch(BookNumber, @"^ТК-\d{1,7}$"))
                            error = "Формат: ТК- и до 7 цифр (без букв).";
                        break;

                    case nameof(StartDate):
                        if (StartDate == default(DateTime))
                            error = "Укажите дату начала.";
                        if (EndDate.HasValue && EndDate < StartDate)
                            error = "Дата начала не может быть позже окончания.";
                        break;

                    case nameof(EndDate):
                        if (EndDate.HasValue && EndDate < StartDate)
                            error = "Дата окончания не может быть раньше начала.";
                        break;
                }

                return error;
            }
        }

        private bool IsStandardRecord()
        {
            if (string.IsNullOrEmpty(RecordTypeName)) return true;

            string type = RecordTypeName.ToLower();

            return type.Contains("прием") || type.Contains("перевод") || type.Contains("увольнение");
        }

        public bool IsValid
        {
            get
            {
                return string.IsNullOrEmpty(this[nameof(EmployeeID)]) &&
                       string.IsNullOrEmpty(this[nameof(RecordTypeID)]) &&
                       string.IsNullOrEmpty(this[nameof(Organization)]) &&
                       string.IsNullOrEmpty(this[nameof(PositionHeld)]) &&
                       string.IsNullOrEmpty(this[nameof(BookNumber)]) &&
                       string.IsNullOrEmpty(this[nameof(StartDate)]) &&
                       string.IsNullOrEmpty(this[nameof(EndDate)]);
            }
        }

        #endregion
    }
}