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
    public partial class FormOrder : Form
    {
        private Product _product;
        public FormOrder(Product product)
        {
            InitializeComponent();
            _product = product;
            label1.Text = product.TovarName;
            label2.Text = product.Facrory;
            label3.Text = product.Description;
            label4.Text = product.Compound;
            label5.Text = product.Price.ToString();
            label6.Text = product.Category;
            label7.Text = product.Supcategory;
            using (User14dbDemoContext db = new User14dbDemoContext())
            {
                var tovar = db.Products.Join(db.Stocks,
                    c => c.TovarName,
                    d => d.TovarName,
                    (c, d) => new
                    {
                        SizeTovar = d.Size,
                        TovarName = d.TovarName,
                    });
                string rade = "";
                foreach (var item in tovar)
                {
                    if (item.TovarName == product.TovarName)
                    {
                        rade += item.SizeTovar.ToString() + " ";
                        comboBox1.Items.Add(item.SizeTovar);
                    }
                }
                label8.Text = rade;
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + product.Image);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Order order=new Order();
            order.DateOrder = DateOnly.FromDateTime(DateTime.Now);
            order.Login = ProductForm.loginUser.Login;
            order.TovarName = _product.TovarName;
            order.Size = int.Parse(comboBox1.SelectedItem!.ToString()!);
            order.Quantity = int.Parse(textBox1.Text);
            order.Price=_product.Price;
            using (User14dbDemoContext db = new User14dbDemoContext())
            {
                List<Order> orders=db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if(item.Number>max) max= item.Number;
                }
                order.Number= max+1;
            }
            ProductForm.order.Add(order);
            ProductForm.instance.UpdateCart();
            this.Close();
        }
    }
}
