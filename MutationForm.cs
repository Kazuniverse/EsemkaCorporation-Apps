using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EsemkaCorporation
{
    public partial class MutationForm : Form
    {
        EsemkaCorporationEntities db = new EsemkaCorporationEntities(); 
        public MutationForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void MutationForm_Load(object sender, EventArgs e)
        {
            var user = db.employee.FirstOrDefault(p => p.id == Session.UID);
            var position = db.position.FirstOrDefault(p => p.employee_id == user.id && p.deleted_at == null);
            textBox1.Text = user.name;
            textBox2.Text = position.job?.department?.name;
            textBox3.Text = position.job.name;
            textBox4.Text = position.job.job_level.name;

            dataGridView1.DataSource = db.job
                .Where(p => p.job_level_id == position.job.job_level_id)
                .ToList();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is job j)
            {
                if (e.ColumnIndex == departmentDataGridViewTextBoxColumn.Index)
                {
                    e.Value = j.department.name;
                }
                if (e.ColumnIndex == positionDataGridViewTextBoxColumn.Index)
                {
                    e.Value = j.name;
                }
                if (e.ColumnIndex == actionCol.Index)
                {
                    var muta = db.mutation.FirstOrDefault(p => p.job_id == j.id && p.employee_id == Session.UID && p.status == "P");
                    if (muta != null)
                    {
                        e.Value = "PENDING";
                    }
                    else
                    {
                        e.Value = "APPLY";
                    }
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is job j)
            {
                if (e.ColumnIndex == actionCol.Index)
                {
                    var muta = db.mutation.FirstOrDefault(p => p.job_id == j.id && p.employee_id == Session.UID && p.status == "P");
                    if (muta == null)
                    {
                        var mut = new mutation
                        {
                            job_id = j.id,
                            employee_id = Session.UID,
                            status = "P",
                            created_at = DateTime.Now,
                            deleted_at = null
                        };

                        Text = "Pending";
                        db.mutation.Add(mut);
                        db.SaveChanges();
                        OnLoad(EventArgs.Empty);
                        MessageBox.Show("Mutation Applied!");
                    }
                    else
                    {
                        MessageBox.Show("Waiting For Agreement!");
                        return;
                    }
                }
            }
        }

        private void Klik(object sender, EventArgs e)
        {

        }

        private void MutationForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
