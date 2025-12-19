using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace EmployeeManagementSystem.DataAccess.Entities
{
    public class Employee : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _employeeId;
        private string _firstName;
        private string _lastName;
        private DateTime _birthDate = DateTime.Today.AddYears(-18);
        private DateTime _hireDate = DateTime.Today;
        private int _departmentId;
        private int _positionId;
        private string _email;
        private string _phone;
        private int _vacationDaysBalance;
        private bool _isArchived; // НОВОЕ ПОЛЕ

        public string DepartmentName { get; set; }
        public string PositionTitle { get; set; }

        public int EmployeeID
        {
            get => _employeeId;
            set => SetProperty(ref _employeeId, value);
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                string clean = string.Empty;
                if (!string.IsNullOrEmpty(value))
                {
                    clean = Regex.Replace(value, @"[^a-zA-Zа-яА-ЯёЁ]", "");
                    if (clean.Length > 0)
                        clean = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(clean.ToLower());
                }
                if (SetProperty(ref _firstName, clean))
                {
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                string clean = string.Empty;
                if (!string.IsNullOrEmpty(value))
                {
                    clean = Regex.Replace(value, @"[^a-zA-Zа-яА-ЯёЁ]", "");
                    if (clean.Length > 0)
                        clean = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(clean.ToLower());
                }
                if (SetProperty(ref _lastName, clean))
                {
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        public string FullName => $"{FirstName} {LastName}";

        public DateTime BirthDate
        {
            get => _birthDate;
            set => SetProperty(ref _birthDate, value);
        }

        public DateTime HireDate
        {
            get => _hireDate;
            set => SetProperty(ref _hireDate, value);
        }

        public int DepartmentID
        {
            get => _departmentId;
            set => SetProperty(ref _departmentId, value);
        }

        public int PositionID
        {
            get => _positionId;
            set => SetProperty(ref _positionId, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public int VacationDaysBalance
        {
            get => _vacationDaysBalance;
            set => SetProperty(ref _vacationDaysBalance, value);
        }

        // НОВОЕ СВОЙСТВО
        public bool IsArchived
        {
            get => _isArchived;
            set => SetProperty(ref _isArchived, value);
        }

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

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string error = null;
                switch (columnName)
                {
                    case nameof(FirstName):
                        if (string.IsNullOrWhiteSpace(FirstName))
                            error = "Имя обязательно для заполнения.";
                        break;
                    case nameof(LastName):
                        if (string.IsNullOrWhiteSpace(LastName))
                            error = "Фамилия обязательна для заполнения.";
                        break;
                    case nameof(Email):
                        if (string.IsNullOrWhiteSpace(Email))
                            error = "Email обязателен.";
                        else
                        {
                            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                            if (!emailRegex.IsMatch(Email))
                                error = "Некорректный формат Email (пример: user@mail.ru).";
                        }
                        break;
                    case nameof(Phone):
                        if (string.IsNullOrWhiteSpace(Phone))
                            error = "Телефон обязателен.";
                        else
                        {
                            if (Phone.Length != 16 || !Phone.StartsWith("+7("))
                                error = "Телефон должен быть в формате +7(XXX)XXX XX-XX";
                        }
                        break;
                    case nameof(DepartmentID):
                        if (DepartmentID <= 0) error = "Выберите отдел.";
                        break;
                    case nameof(PositionID):
                        if (PositionID <= 0) error = "Выберите должность.";
                        break;
                    case nameof(BirthDate):
                        if (BirthDate > DateTime.Today)
                            error = "Дата рождения не может быть в будущем.";
                        else
                        {
                            var today = DateTime.Today;
                            var age = today.Year - BirthDate.Year;
                            if (BirthDate.Date > today.AddYears(-age)) age--;
                            if (age < 14)
                                error = $"Сотрудник должен быть старше 14 лет (сейчас: {age}).";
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
                return string.IsNullOrEmpty(this[nameof(FirstName)]) &&
                       string.IsNullOrEmpty(this[nameof(LastName)]) &&
                       string.IsNullOrEmpty(this[nameof(Email)]) &&
                       string.IsNullOrEmpty(this[nameof(Phone)]) &&
                       string.IsNullOrEmpty(this[nameof(DepartmentID)]) &&
                       string.IsNullOrEmpty(this[nameof(PositionID)]) &&
                       string.IsNullOrEmpty(this[nameof(BirthDate)]);
            }
        }
    }
}