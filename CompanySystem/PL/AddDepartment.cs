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
    public partial class AddDepartment : Form
    {
        Department dept;

        public AddDepartment()
        {
            InitializeComponent();
            dept = new Department();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "" && textBox2.Text != "")
            {
                dept.AddDepartment(textBox1.Text, textBox2.Text);
                MessageBox.Show("تمت إضافة القسم بنجاح");
                this.Close();
            }
            else
            {
                MessageBox.Show("يرجى ملئ الحقول أولاً");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
