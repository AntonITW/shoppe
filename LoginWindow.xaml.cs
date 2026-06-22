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
using argh1.Contexts;
using argh1.Models;

namespace argh1
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MyContext context = new MyContext();
                var user = context.Users.FirstOrDefault(u => u.Username == txtLogin.Text && u.Password == txtPass.Text);
                if (user != null)
                {
                    OpenForm(user);
                    Close();
                }
            }
            catch
            {
                MessageBox.Show("Проверьте введённые данные!");
            }
        }
        private void OpenForm(User user)
        {
            var productsWindow = new ProductsWindow(user.Fio, user.Rights);
            productsWindow.Show();
            Close();
        }
    }
}
