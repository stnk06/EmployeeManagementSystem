using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EmployeeManagementSystem.DataAccess.Entities
{
    public class Training : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _trainingID;
        private int _employeeID;
        private string _employeeName;
        private int _trainingTypeID;
        private string _trainingTypeName;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _description;
        private string _result;

        public int TrainingID
        {
            get => _trainingID;
            set => SetProperty(ref _trainingID, value);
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

        public int TrainingTypeID
        {
            get => _trainingTypeID;
            set => SetProperty(ref _trainingTypeID, value);
        }

        public string TrainingTypeName
        {
            get => _trainingTypeName;
            set => SetProperty(ref _trainingTypeName, value);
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

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Result
        {
            get => _result;
            set => SetProperty(ref _result, value);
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

                    case nameof(TrainingTypeID):
                        if (TrainingTypeID <= 0)
                            error = "Выберите тип обучения/курс.";
                        break;

                    case nameof(StartDate):
                        if (StartDate > EndDate)
                            error = "Дата начала не может быть позже даты окончания.";
                        break;

                    case nameof(EndDate):
                        if (EndDate < StartDate)
                            error = "Дата окончания не может быть раньше даты начала.";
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
                       TrainingTypeID > 0 &&
                       string.IsNullOrEmpty(this[nameof(StartDate)]) &&
                       string.IsNullOrEmpty(this[nameof(EndDate)]);
            }
        }

        #endregion
    }
}