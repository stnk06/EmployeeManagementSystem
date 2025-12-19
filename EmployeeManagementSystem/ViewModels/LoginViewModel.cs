using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using EmployeeManagementSystem.Views;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmployeeManagementSystem.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly UserRepository _userRepository;

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        private bool _isRememberMe;
        public bool IsRememberMe
        {
            get => _isRememberMe;
            set => SetProperty(ref _isRememberMe, value);
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private bool _isPasswordInvalid;
        public bool IsPasswordInvalid
        {
            get => _isPasswordInvalid;
            set => SetProperty(ref _isPasswordInvalid, value);
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _userRepository = new UserRepository();
            LoginCommand = new RelayCommand(async (p) => await LoginAsync(p), CanLogin);

            var config = ConfigManager.LoadConfig();
            if (!string.IsNullOrEmpty(config.Username))
            {
                Username = config.Username;
                IsRememberMe = config.IsRemembered;
            }
        }

        private bool CanLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Username) && !IsLoading;
        }

        private async Task LoginAsync(object parameter)
        {
            if (!(parameter is PasswordBox passwordBox))
                return;

            string password = passwordBox.Password;

            IsPasswordInvalid = false;
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                IsPasswordInvalid = true;
                ErrorMessage = "Пожалуйста, введите пароль.";
                return;
            }

            if (password.Length < 5)
            {
                IsPasswordInvalid = true;
                ErrorMessage = "Пароль должен содержать не менее 5 символов.";
                return;
            }

            try
            {
                IsLoading = true;

                User user = await _userRepository.GetByUsernameAsync(Username);

                if (user == null)
                {
                    ErrorMessage = "Пользователь с таким именем не найден.";
                    return;
                }

                bool isPasswordValid = PasswordHasher.VerifyPassword(password, user.PasswordHash);

                if (!isPasswordValid && user.Username == "admin" && password == "admin123" && user.PasswordHash == "admin123_hash_placeholder")
                {
                    string realHash = PasswordHasher.HashPassword("admin123");
                    user.PasswordHash = realHash;
                    if (string.IsNullOrWhiteSpace(user.Role)) user.Role = "Admin";
                    await _userRepository.UpdateAsync(user);
                    isPasswordValid = true;
                }

                if (!isPasswordValid)
                {
                    IsPasswordInvalid = true;
                    ErrorMessage = "Неверный пароль.";
                    return;
                }

                var config = new UserConfig
                {
                    Username = Username,
                    IsRemembered = IsRememberMe
                };
                ConfigManager.SaveConfig(config);

                OpenMainWindow(user);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка входа: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void OpenMainWindow(User user)
        {
            MainWindow mainWindow = new MainWindow();

            MainViewModel mainVM = new MainViewModel();
            mainVM.SetCurrentUser(user);

            mainWindow.DataContext = mainVM;
            mainWindow.Show();

            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = mainWindow;
        }
    }
}