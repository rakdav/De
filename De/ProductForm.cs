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
    public partial class ProductForm : Form
    {
        private List<Product> products;
        public static ProductForm instance;
        public static UserTable loginUser;
        public static List<Order> order = new List<Order>();
        public ProductForm()
        {
            InitializeComponent();
            instance = this;
            using (User14dbDemoContext db = new User14dbDemoContext())
            {
                products = db.Products.ToList();
                UpdateForm(products);
            }
            label3.Visible= false;
        }
        private void UpdateForm(List<Product> list)
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach (Product product in list)
            {
                ProductControl pc = new ProductControl(product, this);
                pc.Top = y;
                panel1.Controls.Add(pc);
                y += pc.Height;
            }
        }
        public void UpdateCart()
        {
            if(order.Count!=0) label3.Visible = true;
            else label3.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void ProductForm_Activated(object sender, EventArgs e)
        {
            if (loginUser != null)
            {
                label1.Visible = false;
                label2.Text = loginUser.FisstName + " " + loginUser.MidlleName + " " + loginUser.LastName;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ShoppingСartForm shoppingСartForm=new ShoppingСartForm();
            shoppingСartForm.Show();
        }
    }
}
