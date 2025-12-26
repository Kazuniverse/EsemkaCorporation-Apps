using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EsemkaCorporation
{
    public partial class Dashboard : Form
    {
        EsemkaCorporationEntities db = new EsemkaCorporationEntities();
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProfileForm profileForm = new ProfileForm();
            profileForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MutationForm mutationForm = new MutationForm();
            mutationForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PromotionForm promotionForm = new PromotionForm();
            promotionForm.Show();
            this.Hide();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            var user = db.employee.FirstOrDefault(p => p.id == Session.UID);
            label1.Text = "Welcome, " + user.name;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Session.UID = 0;
            LoginForm log = new LoginForm();
            log.Show();
            this.Hide();
        }

        private void Dashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
