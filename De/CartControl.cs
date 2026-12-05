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
    public partial class CartControl : UserControl
    {
        private Order _order;
        private ShoppingСartForm shoppingСartForm;
        public CartControl(Order order, ShoppingСartForm shoppingСart)
        {
            InitializeComponent();
            _order = order;
            shoppingСartForm = shoppingСart;
            label1.Text = order.TovarName;
            label2.Text = order.Size.ToString();
            label3.Text = order.Quantity.ToString();
            label4.Text = order.Price.ToString();
            using (User14dbDemoContext db = new User14dbDemoContext())
            {
                string image = db.Products.FirstOrDefault(p => p.TovarName == order.TovarName)!.Image;
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + image);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ProductForm.order.Remove(_order);
            shoppingСartForm.UpdateForm();
            ProductForm.instance.UpdateCart();
        }
    }
}
