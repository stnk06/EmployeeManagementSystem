using System.Windows;
using EmployeeManagementSystem.Utilities;
using EmployeeManagementSystem.ViewModels;
using EmployeeManagementSystem.Views;
using EmployeeManagementSystem.DataAccess.Repositories;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var config = ConfigManager.LoadConfig();

            if (config.IsRemembered && !string.IsNullOrEmpty(config.Username))
            {
                UserRepository userRepo = new UserRepository();
                var user = await userRepo.GetByUsernameAsync(config.Username);

                if (user != null)
                {
                    MainWindow mainWindow = new MainWindow();
                    MainViewModel mainVM = new MainViewModel();
                    mainVM.SetCurrentUser(user);
                    mainWindow.DataContext = mainVM;
                    mainWindow.Show();
                    return;
                }
            }

            LoginView loginView = new LoginView();
            LoginViewModel loginViewModel = new LoginViewModel();
            loginView.DataContext = loginViewModel;
            loginView.Show();
        }
    }
}