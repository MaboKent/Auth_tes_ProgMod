using Auth_tes.Models;
using Auth_tes.Services;
using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Threading;


namespace Auth_tes.Pages
{
    public partial class Autho : Page
    {
        private int _failedAttempts;
        private int click;
        string role;
        DispatcherTimer blockTimer;
        int blockTimeRemaining;

        public Autho()
        {
            InitializeComponent();
            click = 0;
            _failedAttempts = 0;

            blockTimer = new DispatcherTimer();
            blockTimer.Interval = TimeSpan.FromSeconds(1);
            blockTimer.Tick += BlockTimer_Tick;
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

                    var Roles = db.Roles.FirstOrDefault(u => u.RoleID == user.RoleID);
                    role = Roles.RoleName;
                    ClearFields();
                    _failedAttempts = 0;
                    stackCaptcha.Visibility = Visibility.Collapsed;

                    // 5. Переход по ролям
                    RedirectByUserRole(user);
                }
                // Внутри метода btnEnter_Click, там где ошибка входа:
                else
                {
                    _failedAttempts++;
                    MessageBox.Show($"Логин или пароль введены неверно! Попыток: {_failedAttempts}");
                    pbPassword.Clear();

                    if (_failedAttempts >= 3)
                    {
                        // 1. Устанавливаем время блокировки (10 секунд)
                        blockTimeRemaining = 10;

                        // 2. Блокируем кнопки и поля
                        LockInterface();

                        // 3. Показываем надпись и запускаем таймер
                        tblTimer.Visibility = Visibility.Visible;
                        tblTimer.Text = $"Вход заблокирован: {blockTimeRemaining} сек.";
                        blockTimer.Start();
                    }
                    else
                    {
                        GenerateCaptcha(); // Если меньше 3 ошибок, просто даем капчу
                    }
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
                case 3: // Например, Клиент
                    NavigationService.Navigate(new Employee(user, role));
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
        private void LockInterface()
        {
            tbLogin.IsEnabled = false;
            pbPassword.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnGuest.IsEnabled = false;
        }
        private void UnlockInterface()
        {
            tbLogin.IsEnabled = true;
            pbPassword.IsEnabled = true;
            tbCaptcha.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnGuest.IsEnabled = true;

            tblTimer.Visibility = Visibility.Collapsed; // Скрываем надпись таймера
            _failedAttempts = 0; // Сбрасываем счетчик ошибок (по желанию)
        }
        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            if (blockTimeRemaining > 0)
            {
                tblTimer.Visibility = Visibility.Visible;
                tblTimer.Text = $"Вход заблокирован: {blockTimeRemaining} сек.";
                blockTimeRemaining--;
            }
            else
            {
                blockTimer.Stop();
                UnlockInterface();
            }
        }

    }
}
