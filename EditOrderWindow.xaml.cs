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
    /// Логика взаимодействия для EditOrderWindow.xaml
    /// </summary>
    public partial class EditOrderWindow : Window
    {
        private Order ogOrder;
        private Order edOrder;
        public EditOrderWindow(Order order)
        {
            InitializeComponent();
            ogOrder = order;
            edOrder = order;
            txtAddress.Text = edOrder.Address;
            txtArticle.Text = edOrder.Article;
            txtId.Text = edOrder.Id.ToString();
            DateTime? dateTimeNullable = edOrder.DeliveryDate.ToDateTime(TimeOnly.MinValue);
            dpDelivery.SelectedDate = dateTimeNullable;
            DateTime? dateTimeNullable1 = edOrder.OrderDate.ToDateTime(TimeOnly.MinValue);
            dpOrder.SelectedDate = dateTimeNullable1;
            foreach (ComboBoxItem item in cbStatus.Items)
            {
                if (item.Content.ToString() == edOrder.Status)
                {
                    cbStatus.SelectedItem = item;
                    break;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            //try
            //{
                MyContext context = new MyContext();
                var edit = context.Orders.Find(ogOrder.Id);
                if (edit != null)
                {
                    edit.Status = (cbStatus.SelectedItem as ComboBoxItem)?.Content.ToString(); ;
                    edit.Address = txtAddress.Text;
                    edit.Article = txtArticle.Text;
                    edit.ProductId = Convert.ToInt32(txtId.Text);
                    edit.OrderDate = DateOnly.FromDateTime(dpOrder.SelectedDate.Value);
                    edit.DeliveryDate = DateOnly.FromDateTime(dpDelivery.SelectedDate.Value);
                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            //}
            //catch { MessageBox.Show("Проверьте введённые данные!"); }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
