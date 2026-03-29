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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();





        }
        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {







        }

        private void button1_Click(object sender, EventArgs e)
        {




            if(textBoxPaswored.Text ==textBox2confirm.Text)
            {
                Properties.Settings.Default.UserPassword = textBoxPaswored.Text;
                Properties.Settings.Default.Save();
                MessageBox.Show("The saving process was successful.!");

                this.Close();

            }
            else
            {

                MessageBox.Show("You have an error confirming your password.");



            }
          








        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
