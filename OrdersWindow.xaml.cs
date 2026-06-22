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
    /// Логика взаимодействия для OrdersWindow.xaml
    /// </summary>
    public partial class OrdersWindow : Window
    {
        string rights = "";
        public OrdersWindow(string rights)
        {
            InitializeComponent();
            this.rights = rights;
            switch (rights)
            {
                case "admin":
                    break;
                default:
                    break;
            }
            var context = new MyContext();
            MyDataGrid.ItemsSource = context.Orders.ToList();
        }

        private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            MyContext context = new MyContext();
            string search = searchBar.Text;
            var searched = context.Orders.Where(s => s.Address.Contains(search) ||
                                                    s.Article.Contains(search)).ToList();
            MyDataGrid.ItemsSource = searched;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addOrder = new AddOrderWindow();
            if (addOrder.ShowDialog() == true)
            {
                MyContext context = new MyContext();
                MyDataGrid.ItemsSource = context.Orders.ToList();
            }

        }

        private void MyDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (rights == "admin")
            {
                var selectedCell = MyDataGrid.SelectedItem as Order;
                if (selectedCell != null)
                {
                    var editOrderWindow = new EditOrderWindow(selectedCell);
                    if (editOrderWindow.ShowDialog() == true)
                    {
                        MyContext context = new MyContext();
                        MyDataGrid.ItemsSource = context.Orders.ToList();
                    }
                }
            }
        }
    }
}
