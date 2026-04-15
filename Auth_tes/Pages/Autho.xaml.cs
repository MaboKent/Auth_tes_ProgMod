using Auth_tes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Auth_tes.Services;


namespace Auth_tes.Pages
{
    public partial class Autho : Page
    {
        private int _failedAttempts = 0;

        public Autho()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password.Trim();

            // 1. Проверка на заполнение полей
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            // 2. Если капча видима, проверяем её
            if (stackCaptcha.Visibility == Visibility.Visible)
            {
                if (tbCaptcha.Text != tblCaptcha.Text)
                {
                    MessageBox.Show("Неверная капча!");
                    GenerateCaptcha();
                    return;
                }
            }

            // 3. Хешируем введенный пароль
            string hashedPassword = HashPassword.HashPass(password);

            // 4. Поиск в БД (замени InsuranceEntities на имя своего контекста)
            using (var db = new StrKompEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == hashedPassword);

                if (user != null)
                {
                    // Успех! Очищаем поля и переходим дальше
                    ClearFields();
                    _failedAttempts = 0;
                    stackCaptcha.Visibility = Visibility.Collapsed;

                    // 5. Переход по ролям
                    RedirectByUserRole(user);
                }
                else
                {
                    _failedAttempts++;
                    MessageBox.Show("Логин или пароль введены неверно!");
                    pbPassword.Clear(); // Очищаем пароль при ошибке

                    // Показываем капчу после первой неудачи
                    GenerateCaptcha();
                }
            }
        }

        private void RedirectByUserRole(Users user)
        {
            // Используем навигацию в зависимости от RoleID или RoleName из твоей БД
            switch (user.RoleID)
            {
                case 1: // Например, Администратор
                    NavigationService.Navigate(new AdminPage(user));
                    break;
                case 2: // Например, Клиент
                    NavigationService.Navigate(new ClientPage(user));
                    break;
                default:
                    MessageBox.Show("Роль не распознана.");
                    break;
            }
        }

        private void GenerateCaptcha()
        {
            stackCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Text = Captcha.GenerateCaptchaText(4);
            tbCaptcha.Clear();
        }

        private void ClearFields()
        {
            tbLogin.Clear();
            pbPassword.Clear();
            tbCaptcha.Clear();
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            // Переход для гостя (без пользователя)
            NavigationService.Navigate(new ClientPage(null));
        }
    }
}
