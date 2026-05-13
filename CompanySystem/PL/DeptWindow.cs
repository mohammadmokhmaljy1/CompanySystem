using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CompanySystem.BL;

namespace CompanySystem.PL
{
    public partial class DeptWindow : Form
    {
        Department dept;

        public DeptWindow()
        {
            InitializeComponent();
            dept = new Department();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void DeptWindow_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dept.GetAllDepartments();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmpWindow empWindow = new EmpWindow();
            empWindow.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddDepartment add = new AddDepartment();
            add.ShowDialog();
        }

        private void DeptWindow_Activated(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dept.GetAllDepartments();
        }

        int id;
        string name, location;

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                id = Convert.ToInt32(row.Cells[0].Value);
                name = row.Cells[1].Value.ToString();
                location = row.Cells[2].Value.ToString();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            EditDepartment edit = new EditDepartment();
            edit.id = this.id;
            edit.name = this.name;
            edit.location = this.location;
            edit.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dept.SearchDepartment(textBox1.Text);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("هل أنت متأكد من أنك تريد حذف القسم؟", "عملية حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dept.DeleteDepartment(id);
                MessageBox.Show("تم الحذف بنجاح");
            }
        }
    }
}
