using System.Linq;
using System.Windows;
using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredLogin = LoginTextBox.Text.Trim();

            if (string.IsNullOrEmpty(enteredLogin))
            {
                MessageBox.Show(
                    "Поле логина не заполнено.\nПожалуйста, введите ваш логин из списка пользователей системы и повторите попытку.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                LoginTextBox.Focus();
                return;
            }

            using AppDbContext db = new AppDbContext();
            DbUser? dbUser = db.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Login == enteredLogin);

            if (dbUser == null)
            {
                MessageBox.Show(
                    $"Пользователь с логином «{enteredLogin}» не найден в системе.\nПроверьте правильность раскладки клавиатуры и регистра символов или войдите как гость.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                LoginTextBox.SelectAll();
                LoginTextBox.Focus();
                return;
            }

            AppSession.CurrentUser = new User
            {
                UserId = dbUser.UserId,
                Login = dbUser.Login,
                LastName = dbUser.LastName,
                FirstName = dbUser.FirstName,
                MiddleName = dbUser.MiddleName,
                RoleName = dbUser.Role.RoleName
            };

            AppSession.CurrentCart.Clear();
            OpenCatalogWindow();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            AppSession.CurrentCart.Clear();
            OpenCatalogWindow();
        }

        private void OpenCatalogWindow()
        {
            MainWindow catalogWindow = new MainWindow();
            catalogWindow.Show();
            Close();
        }
    }
}
