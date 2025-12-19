using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.Utilities;
using EmployeeManagementSystem.Views;
using System;
using System.Windows;
using System.Windows.Input;

namespace EmployeeManagementSystem.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentViewModel;
        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        private User _currentUser;
        public User CurrentUser
        {
            get => _currentUser;
            private set
            {
                if (SetProperty(ref _currentUser, value))
                {
                    OnPropertyChanged(nameof(IsAdmin));
                    OnPropertyChanged(nameof(UserNameAndRole));
                }
            }
        }

        public bool IsAdmin => _currentUser?.Role == "Admin";
        public string UserNameAndRole => _currentUser != null ? $"{_currentUser.FullName} ({_currentUser.Role})" : string.Empty;

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenHelpCommand { get; }

        public MainViewModel()
        {
            CurrentViewModel = new DashboardViewModel();
            NavigateCommand = new RelayCommand(ExecuteNavigateCommand);
            LogoutCommand = new RelayCommand(ExecuteLogout);
            OpenHelpCommand = new RelayCommand(OpenHelp);
        }

        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
        }

        private void ExecuteNavigateCommand(object parameter)
        {
            if (parameter is Type viewModelType)
            {
                if (_currentViewModel?.GetType() == viewModelType)
                {
                    return;
                }

                try
                {
                    // Создаем экземпляр ViewModel
                    CurrentViewModel = Activator.CreateInstance(viewModelType) as BaseViewModel;
                }
                catch (Exception ex)
                {
                    if (CurrentViewModel is BaseViewModel vm)
                    {
                        vm.ErrorMessage = $"Ошибка навигации: {ex.Message}";
                    }
                }
            }
        }

        private void ExecuteLogout(object parameter)
        {
            var result = MessageBox.Show(
                "Вы действительно хотите выйти из аккаунта? \nАвтоматический вход будет отключен.",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.No) return;

            ConfigManager.ClearAutoLogin();

            LoginView loginView = new LoginView();
            LoginViewModel loginViewModel = new LoginViewModel();
            loginView.DataContext = loginViewModel;
            loginView.Show();

            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = loginView;
        }

        private void OpenHelp(object parameter)
        {
            string section = parameter as string ?? "General";
            var helpVM = new HelpViewModel(section);
            var helpWindow = new HelpView
            {
                DataContext = helpVM,
                Owner = Application.Current.MainWindow
            };
            helpWindow.Show();
        }
    }
}