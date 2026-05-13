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
using CompanySystem.PL;

namespace CompanySystem
{
    public partial class EmpWindow : Form
    {
        Employee emp;

        public EmpWindow()
        {
            InitializeComponent();
            emp = new Employee();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void EmpWindow_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = emp.GetAllEmployees();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DeptWindow deptWindow = new DeptWindow();
            deptWindow.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddEmployee addEmployee = new AddEmployee();
            addEmployee.ShowDialog();
        }
    }
}
