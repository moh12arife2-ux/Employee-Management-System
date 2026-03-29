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

namespace اداره_موضفين
{
    public partial class Form4 : Form
    {
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public string EmpActivity { get; set; }
        public string EmpSalary { get; set; }
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            
        



        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
             

          



        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmpID = textBox1.Text;
            EmpName = textBox2.Text;
            EmpActivity = textBox3.Text;
            EmpSalary = textBox4.Text;
            MessageBox.Show("تم حفظ تعديل بيانات الموظف بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;

            this.Close();



        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
