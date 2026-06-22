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
    /// Логика взаимодействия для AddOrderWindow.xaml
    /// </summary>
    public partial class AddOrderWindow : Window
    {
        public AddOrderWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var context = new MyContext();
            var newOrder = new Order();
            newOrder.Status = (cbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
            newOrder.Address = txtAddress.Text;
            newOrder.Article = txtArticle.Text;
            newOrder.ProductId = Convert.ToInt32(txtId.Text);
            //newOrder.OrderDate = (DateOnly)dpOrder.SelectedDate;
            newOrder.OrderDate = DateOnly.FromDateTime(dpOrder.SelectedDate.Value);
            newOrder.DeliveryDate = DateOnly.FromDateTime(dpDelivery.SelectedDate.Value);
            context.Orders.Add(newOrder);
            context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
