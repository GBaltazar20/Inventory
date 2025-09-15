using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory
{
    public partial class Form1 : Form
    {
        private List<ProductClass> showProductList = new List<ProductClass>();

        public Form1()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] ListOfProductCategory = {
                "Beverages", "Bread/Bakery", "Canned/Jarred Goods",
                "Dairy", "Frozen Goods", "Meat", "Personal Care", "Other"
            };

            foreach (string category in ListOfProductCategory)
            {
                cbCategory.Items.Add(category);
            }
        }
        private string Product_Name(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || int.TryParse(name, out _))
                throw new StringFormatException("Product Name");
            return name;
        }

        private int Quantity(string qty)
        {
            if (!int.TryParse(qty, out int value))
                throw new NumberFormatException("Quantity");
            return value;
        }

        private double SellingPrice(string price)
        {
            if (!double.TryParse(price, out double value))
                throw new CurrencyFormatException("Selling Price");
            return value;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string _ProductName = Product_Name(txtProductName.Text);
                string _Category = cbCategory.Text;
                string _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
                string _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
                string _Description = richTxtDescription.Text;
                int _Quantity = Quantity(txtQuantity.Text);
                double _SellPrice = SellingPrice(txtSellPrice.Text);

                showProductList.Add(new ProductClass(_ProductName, _Category, _MfgDate, _ExpDate,
                                                     _SellPrice, _Quantity, _Description));

                gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridViewProductList.DataSource = null; // Reset
                gridViewProductList.DataSource = showProductList;
            }
            catch (NumberFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (StringFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (CurrencyFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected Error: " + ex.Message);
            }
            finally
            {
            }
        }
    }
}
