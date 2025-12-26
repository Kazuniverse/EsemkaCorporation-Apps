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
    public partial class ProfileForm : Form
    {
        EsemkaCorporationEntities db = new EsemkaCorporationEntities();
        public ProfileForm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            var user = db.employee.FirstOrDefault(p => p.id == Session.UID);
            var position = db.position.FirstOrDefault(p => p.employee_id == Session.UID && p.deleted_at == null);
            var job = db.job.FirstOrDefault(p => p.id == position.job_id);
            var super = db.employee.FirstOrDefault(p => p.id == job.supervisor_job_id);
            textBox1.Text = user.name;
            textBox2.Text = user.email;
            textBox3.Text = user.phone_number;
            textBox4.Text = user.hire_date.ToString("yyyy-MM-dd");
            textBox5.Text = job.name;
            textBox6.Text = job.job_level.name;
            textBox7.Text = job.department.name;
            linkLabel1.Text = super?.name ?? "None";

            dataGridView1.DataSource = db.position
                .Where(p => p.employee_id == Session.UID)
                .OrderByDescending(p => p.job.job_level_id)
                .ToList();

            dataGridView2.DataSource = db.position
                .Where(p => p.job.job_level_id < position.job.job_level_id && p.deleted_at == null)
                .ToList();

            dataGridView3.DataSource = db.position
                .Where(p => p.employee_id != position.job.supervisor_job_id && p.job.department_id == job.department_id && p.deleted_at == null)
                .ToList();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is position p)
            {
                if (e.ColumnIndex == departmentDataGridViewTextBoxColumn.Index)
                {
                    e.Value = p.job?.department?.name;
                }
                if (e.ColumnIndex == positionDataGridViewTextBoxColumn.Index)
                {
                    e.Value = p.job?.name;
                }
            }
        }

        private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView2.Rows[e.RowIndex].DataBoundItem is position p)
            {
                if (e.ColumnIndex == nameDataGridViewTextBoxColumn1.Index)
                {
                    e.Value = p.employee.name;
                }
                if (e.ColumnIndex == positionDataGridViewTextBoxColumn2.Index)
                {
                    e.Value = p.job?.name;
                }
            }
        }

        private void dataGridView3_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView3.Rows[e.RowIndex].DataBoundItem is position p)
            {
                if (e.ColumnIndex == nameDataGridViewTextBoxColumn.Index)
                {
                    e.Value = p.employee.name;
                }
                if (e.ColumnIndex == positionDataGridViewTextBoxColumn1.Index)
                {
                    e.Value = p.job?.name;
                }
            }
        }

        private void Klik(object sender, EventArgs e)
        {

        }

        private void ProfileForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
