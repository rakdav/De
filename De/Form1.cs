using De.Models;

namespace De
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            using (User14dbDemoContext db=new User14dbDemoContext())
            {
                UserTable user = db.UserTables.FirstOrDefault(p=>p.Login==textBoxLogin.Text)!;
                if (user != null)
                {
                    ProductForm productForm = new ProductForm();
                    productForm.Show();
                    this.Hide();
                }
                else MessageBox.Show("Пользователя с таким логином не существует!");
            }
        }
    }
}
