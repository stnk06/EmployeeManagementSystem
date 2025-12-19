using EmployeeManagementSystem.DataAccess;
using EmployeeManagementSystem.DataAccess.Entities;
using EmployeeManagementSystem.DataAccess.Repositories;
using EmployeeManagementSystem.Utilities;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.SqlServer.Dac;

namespace EmployeeManagementSystem.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly DatabaseContext _dbContext;
        private readonly UserRepository _userRepository;

        private string _backupStatusMessage;
        public string BackupStatusMessage
        {
            get => _backupStatusMessage;
            set => SetProperty(ref _backupStatusMessage, value);
        }

        // --- Управление пользователями ---
        private ObservableCollection<User> _users;
        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                SetProperty(ref _selectedUser, value);
                ((RelayCommand)DeleteUserCommand).RaiseCanExecuteChanged();
            }
        }

        // Поля формы добавления
        private string _newUsername;
        public string NewUsername
        {
            get => _newUsername;
            set => SetProperty(ref _newUsername, value);
        }

        private string _newFullName;
        public string NewFullName
        {
            get => _newFullName;
            set => SetProperty(ref _newFullName, value);
        }

        private string _newUserRole;
        public string NewUserRole
        {
            get => _newUserRole;
            set => SetProperty(ref _newUserRole, value);
        }

        // Свойство для подсветки ошибки пароля нового пользователя
        private bool _isNewUserPasswordInvalid;
        public bool IsNewUserPasswordInvalid
        {
            get => _isNewUserPasswordInvalid;
            set => SetProperty(ref _isNewUserPasswordInvalid, value);
        }

        public List<string> AvailableRoles { get; } = new List<string> { "Admin", "HR" };

        public ICommand BackupDatabaseCommand { get; }
        public ICommand ExportDataCommand { get; }

        public ICommand AddUserCommand { get; }
        public ICommand DeleteUserCommand { get; }

        public SettingsViewModel()
        {
            _dbContext = new DatabaseContext();
            _userRepository = new UserRepository();

            Users = new ObservableCollection<User>();

            BackupDatabaseCommand = new RelayCommand(async (p) => await ExecuteBackupDatabaseAsync(p));
            ExportDataCommand = new RelayCommand(async (p) => await ExecuteExportDataAsync(p));

            AddUserCommand = new RelayCommand(async (p) => await AddUserAsync(p));
            DeleteUserCommand = new RelayCommand(async (p) => await DeleteUserAsync(p), CanDeleteUser);

            BackupStatusMessage = "Готов к администрированию.";

            NewUserRole = "HR";

            _ = LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var usersList = await _userRepository.GetAllAsync();
                Users.Clear();
                foreach (var user in usersList)
                {
                    Users.Add(user);
                }
            }
            catch (Exception ex)
            {
                BackupStatusMessage = $"Ошибка загрузки пользователей: {ex.Message}";
            }
        }

        private async Task AddUserAsync(object parameter)
        {
            var passwordBox = parameter as PasswordBox;
            string password = passwordBox?.Password;

            // Сброс ошибки перед проверкой
            IsNewUserPasswordInvalid = false;

            if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(NewUserRole))
            {
                MessageBox.Show("Пожалуйста, заполните логин, пароль и роль.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // ПРОВЕРКА ДЛИНЫ ПАРОЛЯ
            if (password.Length < 5)
            {
                IsNewUserPasswordInvalid = true;
                MessageBox.Show("Пароль должен содержать не менее 5 символов.", "Слабый пароль", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var existingUser = await _userRepository.GetByUsernameAsync(NewUsername);
                if (existingUser != null)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var newUser = new User
                {
                    Username = NewUsername,
                    FullName = NewFullName,
                    Role = NewUserRole,
                    PasswordHash = PasswordHasher.HashPassword(password)
                };

                await _userRepository.AddAsync(newUser);
                BackupStatusMessage = $"Пользователь {NewUsername} успешно добавлен.";

                NewUsername = string.Empty;
                NewFullName = string.Empty;
                if (passwordBox != null) passwordBox.Password = string.Empty;

                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                BackupStatusMessage = $"Ошибка добавления пользователя: {ex.Message}";
            }
        }

        private async Task DeleteUserAsync(object parameter)
        {
            if (SelectedUser == null) return;

            var mainWindow = Application.Current.MainWindow as Views.MainWindow;
            var mainVM = mainWindow?.DataContext as MainViewModel;

            if (mainVM?.CurrentUser != null && mainVM.CurrentUser.Username == SelectedUser.Username)
            {
                MessageBox.Show("Вы не можете удалить собственную учетную запись, так как вы сейчас авторизованы под ней.",
                                "Запрещено", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            var adminCount = Users.Count(u => u.Role == "Admin");
            if (SelectedUser.Role == "Admin" && adminCount <= 1)
            {
                MessageBox.Show("Нельзя удалить последнего администратора в системе.",
                                "Запрещено", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя '{SelectedUser.Username}'?",
                                         "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _userRepository.DeleteAsync(SelectedUser.UserID);
                    BackupStatusMessage = $"Пользователь {SelectedUser.Username} удален.";
                    await LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    BackupStatusMessage = $"Ошибка удаления: {ex.Message}";
                }
            }
        }

        private bool CanDeleteUser(object parameter)
        {
            return SelectedUser != null;
        }

        private async Task ExecuteBackupDatabaseAsync(object parameter)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "SQL Backup File (*.bak)|*.bak",
                FileName = $"EmployeeDB_Backup_{DateTime.Now:yyyyMMdd_HHmm}.bak",
                Title = "Выберите место для сохранения резервной копии"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;
                string backupCommand = $"BACKUP DATABASE EmployeeDB TO DISK = '{filePath}' WITH INIT, STATS = 10";
                var parameters = new Dictionary<string, object>();

                try
                {
                    BackupStatusMessage = $"Выполняется резервное копирование (формат BAK) в: {filePath}...";
                    await _dbContext.ExecuteNonQueryAsync(backupCommand, parameters);
                    BackupStatusMessage = $"✅ Резервное копирование BAK успешно завершено: {filePath}";
                }
                catch (Exception ex)
                {
                    BackupStatusMessage = $"❌ Ошибка резервного копирования BAK: {ex.Message}.";
                }
            }
        }

        private async Task ExecuteExportDataAsync(object parameter)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "BACPAC File (*.bacpac)|*.bacpac",
                FileName = $"EmployeeDB_Export_{DateTime.Now:yyyyMMdd_HHmm}.bacpac",
                Title = "Выберите место для сохранения BACPAC-файла"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;
                try
                {
                    BackupStatusMessage = $"Выполняется экспорт в BACPAC в: {filePath}...";
                    string connectionString = ConfigurationManager.ConnectionStrings["EmployeeDBConnection"].ConnectionString;
                    var builder = new SqlConnectionStringBuilder(connectionString);
                    string databaseName = builder.InitialCatalog;
                    DacServices service = new DacServices(connectionString);

                    await Task.Run(() =>
                    {
                        service.ExportBacpac(filePath, databaseName);
                    });

                    BackupStatusMessage = $"✅ Экспорт BACPAC успешно завершен: {filePath}";
                }
                catch (Exception ex)
                {
                    BackupStatusMessage = $"❌ Ошибка экспорта BACPAC: {ex.Message}";
                }
            }
        }
    }
}