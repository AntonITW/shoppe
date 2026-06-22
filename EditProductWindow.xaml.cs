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
    /// Логика взаимодействия для EditProductWindow.xaml
    /// </summary>
    public partial class EditProductWindow : Window
    {
        private Product ogProduct;
        private Product edProduct;

        public EditProductWindow(Product product)
        {
            InitializeComponent();
            ogProduct = product;
            edProduct = product;
            txtCat.Text = edProduct.Category;
            txtName.Text = edProduct.Name;
            txtDesc.Text = edProduct.Description;
            txtCrea.Text = edProduct.Creator;
            txtSupp.Text = edProduct.Supplier;
            txtPrice.Text = edProduct.Price.ToString();
            txtSale.Text = edProduct.Sale.ToString();
            txtUnit.Text = edProduct.Unit;
            txtAmount.Text = edProduct.Available.ToString();
            txtImage.Text = edProduct.ImagePath;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var context = new MyContext();
                var edit = context.Products.Find(ogProduct.Id);
                if(edit != null)
                {
                    edit.Category = txtCat.Text;
                    edit.Name = txtName.Text;
                    edit.Description = txtDesc.Text;
                    edit.Creator = txtCrea.Text;
                    edit.Supplier = txtSupp.Text;
                    edit.Price = Convert.ToDecimal(txtPrice.Text);
                    edit.Sale = Convert.ToDecimal(txtSale.Text);
                    edit.Unit = txtUnit.Text;
                    edit.Available = Convert.ToInt32(txtAmount.Text);
                    edit.ImagePath = txtImage.Text;
                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            }
            catch { MessageBox.Show("Проверьте введённые данные!"); }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
