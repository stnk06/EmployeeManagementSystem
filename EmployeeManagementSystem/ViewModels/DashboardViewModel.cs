using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Statistics;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly StatisticsRepository _statisticsRepository;

        private int _totalEmployees;
        public int TotalEmployees
        {
            get => _totalEmployees;
            set => SetProperty(ref _totalEmployees, value);
        }

        private int _totalDepartments;
        public int TotalDepartments
        {
            get => _totalDepartments;
            set => SetProperty(ref _totalDepartments, value);
        }

        private double _averageTenure;
        public double AverageTenure
        {
            get => _averageTenure;
            set => SetProperty(ref _averageTenure, value);
        }

        private int _employeesOnVacation;
        public int EmployeesOnVacation
        {
            get => _employeesOnVacation;
            set => SetProperty(ref _employeesOnVacation, value);
        }

        private ObservableCollection<Employee> _upcomingBirthdays;
        public ObservableCollection<Employee> UpcomingBirthdays
        {
            get => _upcomingBirthdays;
            set => SetProperty(ref _upcomingBirthdays, value);
        }

        public DashboardViewModel()
        {
            _statisticsRepository = new StatisticsRepository();
            UpcomingBirthdays = new ObservableCollection<Employee>();
            _ = LoadStatisticsAsync();
        }

        private async Task LoadStatisticsAsync()
        {
            try
            {
                ErrorMessage = string.Empty;

                // Асинхронно запускаем все запросы
                var totalEmployeesTask = _statisticsRepository.GetTotalEmployeesAsync();
                var totalDepartmentsTask = _statisticsRepository.GetTotalDepartmentsAsync();
                var averageTenureTask = _statisticsRepository.GetAverageTenureYearsAsync();
                var employeesOnVacationTask = _statisticsRepository.GetEmployeesOnVacationNowAsync();
                var birthdaysTask = _statisticsRepository.GetUpcomingBirthdaysAsync();

                // Ожидаем завершения всех задач
                await Task.WhenAll(totalEmployeesTask, totalDepartmentsTask, averageTenureTask, employeesOnVacationTask, birthdaysTask);

                // Обновляем свойства
                TotalEmployees = totalEmployeesTask.Result;
                TotalDepartments = totalDepartmentsTask.Result;
                AverageTenure = averageTenureTask.Result;
                EmployeesOnVacation = employeesOnVacationTask.Result;

                UpcomingBirthdays.Clear();
                foreach (var emp in birthdaysTask.Result)
                {
                    UpcomingBirthdays.Add(emp);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки статистики: {ex.Message}";
                // Устанавливаем значения по умолчанию в случае ошибки
                TotalEmployees = 0;
                TotalDepartments = 0;
                AverageTenure = 0;
                EmployeesOnVacation = 0;
            }
        }
    }
}