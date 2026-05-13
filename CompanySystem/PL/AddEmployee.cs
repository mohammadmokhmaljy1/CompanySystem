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
    public partial class AddEmployee : Form
    {
        Employee emp;
        Department dept;

        public AddEmployee()
        {
            InitializeComponent();
            emp = new Employee();
            dept = new Department();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "")
            {
                emp.InsertEmployee(textBox1.Text, textBox2.Text, textBox3.Text, numericUpDown1.Value, dateTimePicker1.Value.Date, Convert.ToInt32(comboBox1.SelectedValue));
                MessageBox.Show("تمت إضافة الموظف بنجاح.");
            }
            else
            {
                MessageBox.Show("يرجى ملئ جميع الحقول");
            }
        }

        private void AddEmployee_Load(object sender, EventArgs e)
        {
            var dt = dept.GetAllDepartments();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = dt.Columns[0].ColumnName;
            comboBox1.ValueMember = dt.Columns[0].ColumnName;
        }
    }
}
