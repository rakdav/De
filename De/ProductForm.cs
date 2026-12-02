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
        public ProductForm()
        {
            InitializeComponent();
            using (User14dbDemoContext db=new User14dbDemoContext())
            {
                products=db.Products.ToList();
                UpdateForm(products);
            }
        }
        private void UpdateForm(List<Product> list)
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach(Product product in list)
            {
                ProductControl pc=new ProductControl(product,this);
                pc.Top = y;
                panel1.Controls.Add(pc);
                y += pc.Height;
            }
        }
    }
}
