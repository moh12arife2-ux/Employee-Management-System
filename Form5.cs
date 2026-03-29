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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            if(TextCurrentPas.Text==Properties.Settings.Default.UserPassword)
            {


                MessageBox.Show("كلمه مرور صحيحه ");
                Form frm = new Form6();
                frm.Show();
                this.Close();


            }
            else
            {

                MessageBox.Show("كلمه مرور الحاليه خاطئه ");


            }




        }
    }
}
