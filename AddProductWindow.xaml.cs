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
    /// Логика взаимодействия для AddProductWindow.xaml
    /// </summary>
    public partial class AddProductWindow : Window
    {
        public AddProductWindow()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var context = new MyContext();
            var newPur = new Product();
            newPur.Category = txtCat.Text;
            newPur.Name = txtName.Text;
            newPur.Description = txtDesc.Text;
            newPur.Creator = txtCrea.Text;
            newPur.Supplier = txtSupp.Text;
            newPur.Price = Convert.ToDecimal(txtPrice.Text);
            newPur.Sale = Convert.ToDecimal(txtSale.Text);
            newPur.Unit = txtUnit.Text;
            newPur.Available = Convert.ToInt32(txtAmount.Text);
            newPur.ImagePath = txtImage.Text;
            context.Products.Add(newPur);
            context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
