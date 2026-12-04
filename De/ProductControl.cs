using De.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace De
{
    public partial class ProductControl : UserControl
    {
        private Product product;
        private ProductForm productForm;
        public ProductControl(Product _product, ProductForm _productForm)
        {
            InitializeComponent();
            this.productForm = _productForm;
            product = _product;
            try
            {
                label1.Text = product.Facrory + " | " + product.TovarName;
                label2.Text = product.Category;
                using (User14dbDemoContext db = new User14dbDemoContext())
                {
                    var tovars = db.Products.Join(db.Stocks,
                        u => u.TovarName,
                        c => c.TovarName,
                        (u, c) => new
                        {
                            NameTovar = c.TovarName,
                            Quantity = c.Quantity
                        });
                    foreach (var p in tovars)
                    {
                        if (p.NameTovar == product.TovarName)
                        {
                            if (p.Quantity <= 3) this.BackColor = Color.Red;
                            label3.Text = p.Quantity.ToString();
                        }
                    }
                }
                label4.Text = product.Compound;
                using (User14dbDemoContext db = new User14dbDemoContext())
                {
                    var tovars = db.Products.Join(db.Orders,
                        u => u.TovarName,
                        c => c.TovarName,
                        (u, c) => new
                        {
                            NameTovar = c.TovarName,
                            DateOrder = c.DateOrder
                        });
                    foreach (var p in tovars)
                    {
                        if (DateTime.Now.Month - p.DateOrder.Month > 1)
                        {
                            var price = product.Price * 0.75;
                            label5.Text = product.ToString();
                        }
                        else label5.Text = product.Price.ToString();
                    }
                }
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + product.Image);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductControl_DoubleClick(object sender, EventArgs e)
        {
            if (ProductForm.loginUser != null)
            {
                FormOrder formOrder = new FormOrder(product);
                formOrder.ShowDialog();
            }
        }
    }
}
