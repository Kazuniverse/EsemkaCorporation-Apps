using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EsemkaCorporation
{
    public partial class LoginForm : Form
    {
        EsemkaCorporationEntities db = new EsemkaCorporationEntities();
        public LoginForm()
        {
            InitializeComponent();
        }

        public string hasher(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var user = db.employee.FirstOrDefault(p => p.email == textBox1.Text);
            var valid = user.password == textBox2.Text;

            if (valid)
            {
                Session.UID = user.id;

                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                label4.Enabled = true;
                label4.Text = "Invalid email or password";
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = "dmalley1o@reddit.com";
            textBox2.Text = "WFEzeP5Dyb9W";
        }
    }
}
