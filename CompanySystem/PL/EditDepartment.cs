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
    public partial class EditDepartment : Form
    {
        Department dept;

        public EditDepartment()
        {
            InitializeComponent();

            dept = new Department();
        }

        public int id;
        public string name, location;

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "" && textBox2.Text != "")
            {
                dept.UpdateDepartment(id, textBox1.Text, textBox2.Text);
                MessageBox.Show("تم تعديل بيانات القسم");
                Close();
            }
        }

        private void EditDepartment_Load(object sender, EventArgs e)
        {
            textBox1.Text = name;
            textBox2.Text = location;
        }
    }
}
