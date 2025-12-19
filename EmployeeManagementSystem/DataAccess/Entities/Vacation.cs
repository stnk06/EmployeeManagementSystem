using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EmployeeManagementSystem.DataAccess.Entities
{
    public class Vacation : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _vacationID;
        private int _employeeID;
        private string _employeeName;
        private int _vacationTypeID;
        private string _vacationTypeName;
        private DateTime _startDate;
        private DateTime _endDate;
        private int _statusID;
        private string _statusName;

        public int VacationID
        {
            get => _vacationID;
            set => SetProperty(ref _vacationID, value);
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

        public int VacationTypeID
        {
            get => _vacationTypeID;
            set => SetProperty(ref _vacationTypeID, value);
        }

        public string VacationTypeName
        {
            get => _vacationTypeName;
            set => SetProperty(ref _vacationTypeName, value);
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

        public DateTime EndDate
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

        public int StatusID
        {
            get => _statusID;
            set => SetProperty(ref _statusID, value);
        }

        public string StatusName
        {
            get => _statusName;
            set => SetProperty(ref _statusName, value);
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

                    case nameof(VacationTypeID):
                        if (VacationTypeID <= 0)
                            error = "Выберите тип отпуска.";
                        break;

                    case nameof(StatusID):
                        if (StatusID <= 0)
                            error = "Укажите статус заявки.";
                        break;

                    case nameof(StartDate):
                        if (StartDate > EndDate)
                            error = "Дата начала не может быть позже даты окончания.";
                        break;

                    case nameof(EndDate):
                        if (EndDate < StartDate)
                            error = "Дата окончания не может быть раньше даты начала.";
                        else
                        {
                            int duration = (EndDate - StartDate).Days + 1;
                            if (duration < 5)
                                error = $"Минимальная продолжительность отпуска — 5 дней (сейчас: {duration}).";
                        }
                        break;
                }

                return error;
            }
        }

        public bool IsValid
        {
            get
            {
                return EmployeeID > 0 &&
                       VacationTypeID > 0 &&
                       StatusID > 0 &&
                       string.IsNullOrEmpty(this[nameof(StartDate)]) &&
                       string.IsNullOrEmpty(this[nameof(EndDate)]);
            }
        }

        #endregion
    }
}