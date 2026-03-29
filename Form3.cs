using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace اداره_موضفين
{
    public partial class Form3 : Form
    {
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public string EmpActivity { get; set; }
        public string EmpSalary { get; set; }
        public Form3()
        {
            InitializeComponent();






        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            EmpID = textIDD.Text;
            EmpName = textName.Text;
            EmpSalary = textSalary.Text;
            EmpActivity = textActivaty.Text;
            MessageBox.Show("تم حفظ بيانات الموظف بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
           
            this.Close();
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
