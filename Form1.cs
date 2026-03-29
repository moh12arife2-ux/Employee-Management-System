using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace اداره_موضفين
{
    public partial class Form1 : Form
    {
      
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            // استخدام sender يجعل الكود مرناً لأي أداة
            Control ctrl = (Control)sender;

            // تفعيل تنعيم الحواف (ضروري جداً للدوران القوي)
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 30; // القيمة التي اخترتها

            // الزاوية العلوية اليسرى
            path.AddArc(0, 0, radius, radius, 180, 90);

            // الزاوية العلوية اليمنى (نطرح 1 لضمان ظهور الحافة بالكامل)
            path.AddArc(ctrl.Width - radius - 1, 0, radius, radius, 270, 90);

            // الزاوية السفلية اليمنى
            path.AddArc(ctrl.Width - radius - 1, ctrl.Height - radius - 1, radius, radius, 0, 90);

            // الزاوية السفلية اليسرى
            path.AddArc(0, ctrl.Height - radius - 1, radius, radius, 90, 90);

            path.CloseFigure();

            // تطبيق الشكل الدائري على المنطقة
            ctrl.Region = new Region(path);

            // اختيارياً: رسم إطار خفيف جداً للتأكيد على الدوران
            using (Pen pen = new Pen(Color.LightGray, 1))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }
        private void TextBoxemail(object sender, EventArgs e)
        {




        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {







        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Control ctrl = (Control)sender;

            // تفعيل تنعيم الحواف (ضروري جداً للدوران القوي)
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 30; // القيمة التي اخترتها

            // الزاوية العلوية اليسرى
            path.AddArc(0, 0, radius, radius, 180, 90);

            // الزاوية العلوية اليمنى (نطرح 1 لضمان ظهور الحافة بالكامل)
            path.AddArc(ctrl.Width - radius - 1, 0, radius, radius, 270, 90);

            // الزاوية السفلية اليمنى
            path.AddArc(ctrl.Width - radius - 1, ctrl.Height - radius - 1, radius, radius, 0, 90);

            // الزاوية السفلية اليسرى
            path.AddArc(0, ctrl.Height - radius - 1, radius, radius, 90, 90);

            path.CloseFigure();

            // تطبيق الشكل الدائري على المنطقة
            ctrl.Region = new Region(path);

            // اختيارياً: رسم إطار خفيف جداً للتأكيد على الدوران
            using (Pen pen = new Pen(Color.LightGray, 1))
            {
                e.Graphics.DrawPath(pen, path);
            }

        }

        private void textBox3_Enter(object sender, EventArgs e)
        {


            if (textBox3.Text == "Passwerd")
            {
                textBox3.UseSystemPasswordChar = true;
                textBox3.Text = "";




            }



        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox3.Text))
            {

                textBox3.Text = "Passwerd";
                textBox3.UseSystemPasswordChar = false;
                textBox3.ForeColor = Color.Gray;
            }



        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Email")
            {

                textBox1.Text = "";




            }


        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Text = "Email";
                textBox1.ForeColor = Color.Gray;




            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {



        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Paint(object sender, PaintEventArgs e)
        {
            Control ctrl = (Control)sender;

            // تفعيل تنعيم الحواف (ضروري جداً لكي لا تظهر مشرشرة)
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();

            // --- السر هنا ---
            // لجعلها "كبسولة" تماماً، اجعل الـ radius يساوي الارتفاع (Height)
            int radius = ctrl.Height;

            // رسم الزوايا الدائرية الأربعة
            path.AddArc(0, 0, radius, radius, 180, 90); // العلوية اليسرى
            path.AddArc(ctrl.Width - radius - 1, 0, radius, radius, 270, 90); // العلوية اليمنى
            path.AddArc(ctrl.Width - radius - 1, ctrl.Height - radius - 1, radius, radius, 0, 90); // السفلية اليمنى
            path.AddArc(0, ctrl.Height - radius - 1, radius, radius, 90, 90); // السفلية اليسرى

            path.CloseFigure();

            // تطبيق الشكل على الأداة
            ctrl.Region = new Region(path);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // مثال: الدخول فقط إذا كان الباسورد 1234
            if (textBox3.Text ==Properties.Settings.Default.UserPassword&& textBox1.Text==Properties.Settings.Default.UserName)
            {
                Form2 mainForm = new Form2();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("كلمة المرور غير صحيحة!");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {






        }
    }

    }
