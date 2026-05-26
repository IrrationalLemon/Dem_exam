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
using System.Windows.Shapes;
using WpfApp2.Class;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            var users = DB.db.Пользователи.ToList();

            bool isFound = false;

            foreach ( var user in users )
            {
                if(user.Логин == login && user.Пароль == password)
                {
                    if(user.Роль_сотрудника == "Администратор")
                    {
                        MessageBox.Show("Авторизация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        isFound = true;
                        AdminWindow admin = new AdminWindow();
                        admin.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Авторизация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        isFound = true;
                        UserWindow userWindow = new UserWindow();
                        userWindow.Show();
                        this.Close();
                    }
                }
            }

            if (!isFound)
            {
                MessageBox.Show("Логин или пароль введены неверно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
