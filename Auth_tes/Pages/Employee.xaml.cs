using System;
using System.Collections.Generic;
using System.Linq;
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
using Auth_tes.Models;
using Auth_tes.Services;

namespace Auth_tes.Pages
{
    /// <summary>
    /// Логика взаимодействия для Employee.xaml
    /// </summary>
    public partial class Employee : Page
    {
        private Users currentUser;
        private bool isWorkTime;
        public Employee(Users user, string role)
        {
            InitializeComponent();
            currentUser = user;
            isWorkTime = TimeServices.isWorkHours();
            if (isWorkTime)
            {
                DisplayUserInfo();
            }
            else
            {
                tbGreeting.Text = "Не рабочее время. ИДИ СПАТЬ!";
                ProfileButton.IsEnabled = false;
                ButtonShoes.IsEnabled = false;
                ButtonEmployees.IsEnabled = false;
            }
            

        }
        private void DisplayUserInfo()
        {
            string greeting = TimeServices.GetGreeting();
            tbGreeting.Text = greeting + "!";
            StrKompEntities db = StrKompEntities.GetContext();
            

            var Employeer = db.Employees.Where(e => e.UserID == currentUser.UserID).FirstOrDefault();

            string FirstName = Employeer.FirstName;
            string LastName = Employeer.LastName;
            string FullName = $"{LastName} {FirstName}";
            tbUserName.Text = FullName;


        }

        private void ButtonEmployees_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ButtonShoes_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
