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
    /// Логика взаимодействия для ProductsWindow.xaml
    /// </summary>
    public partial class ProductsWindow : Window
    {
        string rights = "";
        public ProductsWindow(string fio, string rights)
        {
            InitializeComponent();
            txtGreet.Content = $"Здравствуйте, {fio}";
            this.rights = rights;
            switch (rights)
            {
                case "admin":
                    break;
                case "manager":
                    btnAdd.Visibility = Visibility.Collapsed;
                    btnDeleteProd.Visibility = Visibility.Collapsed;
                    break;
                case "user":
                default:
                    btnAdd.Visibility = Visibility.Collapsed;
                    btnDeleteProd.Visibility = Visibility.Collapsed;
                    btnOrders.Visibility = Visibility.Collapsed;
                    break;
            }
            var context = new MyContext();
            dgProduce.ItemsSource = context.Products.ToList();
        }

        private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            var context = new MyContext();
            string search = searchBar.Text;
            var searched = context.Products.Where(s =>  s.Name.Contains(search) || s.Creator.Contains(search)).ToList();
            dgProduce.ItemsSource = searched;
        }

        private void SaleCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var context = new MyContext();
            switch (SaleCB.SelectedIndex)
            {
                case 0:
                    dgProduce.ItemsSource = context.Products.ToList();
                    break;
                case 1:
                    var sales = context.Products.Where(s => s.Sale > 7 && s.Sale < 13).ToList();
                    dgProduce.ItemsSource = sales;
                    break;
                case 2:
                    var sales2 = context.Products.Where(s => s.Sale > 12 && s.Sale < 26).ToList();
                    dgProduce.ItemsSource = sales2;
                    break;
                default:
                    break;

            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void dgProduce_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (rights == "admin")
            {
                var selectedCell = dgProduce.SelectedItem as Product;
                if (selectedCell != null)
                {
                    var editWindow = new EditProductWindow(selectedCell);
                    if (editWindow.ShowDialog() == true)
                    {
                        var context = new MyContext();
                        dgProduce.ItemsSource = context.Products.ToList();
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (rights == "admin")
            {
                var addWindow = new AddProductWindow();
                if(addWindow.ShowDialog() == true)
                {
                    var context = new MyContext();
                    dgProduce.ItemsSource = context.Products.ToList();
                }
            }
        }

        private void btnDeleteProd_Click(object sender, RoutedEventArgs e)
        {
            var selectedCell = dgProduce.SelectedItem as Product;
            var context = new MyContext();
            context.Products.Remove(selectedCell);
            context.SaveChanges();
            dgProduce.ItemsSource = context.Products.ToList();
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new OrdersWindow(rights);
            ordersWindow.Show();
        }
    }
}
