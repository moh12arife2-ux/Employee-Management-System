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
    public partial class Form2 : Form
    {
        List<ListViewItem> allEmployees = new List<ListViewItem>();



        public Form2()
        {
            InitializeComponent();
            pictureBox2.Parent = PanelAccounting;

            // 2. جعل خلفية الصورة شفافة تماماً
            pictureBox2.BackColor = Color.Transparent;
            linkLabel1.Parent = pictureBox1;
            linkLabel1.BackColor = Color.Transparent;
            pictureBox6.Parent = pictureBox1;
            pictureBox6.BackColor = Color.Transparent;
            pictureEmployye.Parent = pictureBox1;
            pictureEmployye.BackColor = Color.Transparent;
            pictureCal.Parent = pictureBox1;
            pictureCal.BackColor = Color.Transparent;
            linkLabel2Acc.Parent = pictureBox1;
            linkLabel2Acc.BackColor = Color.Transparent;
            pictureBox9.Parent = pictureBox1;
            pictureBox9.BackColor = Color.Transparent;
            linkLabel3.Parent = pictureBox1;
            linkLabel3.BackColor = Color.Transparent;

            pictureBox11.Parent = pictureBox1;
            pictureBox11.BackColor = Color.Transparent;



            ListViewItem item = new ListViewItem("Ali ", 0);
            item.SubItems.Add("12122");
            item.SubItems.Add("Network");
            item.SubItems.Add("10000");
            listView1.Items.Add(item);
            allEmployees.Add(item);
            item = new ListViewItem("Mohammed ", 0);
            item.SubItems.Add("1212211");
            item.SubItems.Add("Developer");
            item.SubItems.Add("10000");
            listView1.Items.Add(item);
            allEmployees.Add(item);
            item = new ListViewItem("Maher", 0);
            item.SubItems.Add("12314");
            item.SubItems.Add("barber");
            item.SubItems.Add("5000");
            listView1.Items.Add(item);
            allEmployees.Add(item);
            item = new ListViewItem("Fasil", 0);
            item.SubItems.Add("1212211");
            item.SubItems.Add("Developer Wep");
            item.SubItems.Add("15000");
            listView1.Items.Add(item);
            allEmployees.Add(item);
            item = new ListViewItem("Mohammed ", 0);
            item.SubItems.Add("1212211");
            item.SubItems.Add("Market");
            item.SubItems.Add("13000");
            listView1.Items.Add(item);
            allEmployees.Add(item);

            // ملاحظة: قد تحتاج لضبط مكان النص يدوياً بعد هذا السطر


        }

        private void button1_Click(object sender, EventArgs e)
        {
           



        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {




           
        }

        private void bnRemove_Click(object sender, EventArgs e)
        {
        






        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void panelStaf_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


            panelStaf.Visible = true;
            PanelAccounting.Visible = false;


        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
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

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PanelAccounting.Visible = true;
            panelStaf.Visible = false;
            panelSeeting.Visible = false;
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ListViewItem item = new ListViewItem(frm.EmpName, 0);
                item.SubItems.Add(frm.EmpID);
                item.SubItems.Add(frm.EmpActivity);
                item.SubItems.Add(frm.EmpSalary);
                listView1.Items.Add(item);
                allEmployees.Add(item);

            }


        }

        private void bnRemove_Click_1(object sender, EventArgs e)
        {

            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد موظف من القائمة أولاً!");
                return; // نتوقف هنا لأن لا يوجد شيء لنحذفه
            }
            DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذا الموظف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                ListViewItem selectedItem = listView1.SelectedItems[0];
                listView1.Items.Remove(selectedItem);
                allEmployees.Remove(selectedItem);
                MessageBox.Show("تم الحذف بنجاح!");






            }
            else
            {










            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                // 2. تحديد السطر المختار حالياً
                ListViewItem selectedRow = listView1.SelectedItems[0];

                Form4 frm = new Form4();

             

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // 4. هنا "نعدل" البيانات في نفس السطر ولا ننشئ واحداً جديداً
                    selectedRow.Text = frm.EmpName;
                    selectedRow.SubItems[1].Text = frm.EmpID;
                    selectedRow.SubItems[2].Text = frm.EmpSalary;
                    selectedRow.SubItems[3].Text = frm.EmpActivity;


                    MessageBox.Show("تم التعديل بنجاح!");
                }
            }
            else
            {
                MessageBox.Show("الرجاء اختيار موظف أولاً!");
            }
        }

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            //Count Of All Employees
            labelNumber.Text = allEmployees.Count.ToString();






            decimal total = 0;
            foreach (ListViewItem item in allEmployees)
            {
                if (decimal.TryParse(item.SubItems[3].Text, out decimal sal))
                {
                    total += sal;
                }
            }
            labelSalaries.Text = total.ToString("N0") + " SAR";

        }

        private void linkLabel2_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm1 = new Form5();
            frm1.Show();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


            PanelAccounting.Visible = false;

            panelStaf.Visible = false;
            panelSeeting.Visible = true;

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            string SearchId = textBox1.Text.Trim();

            listView1.BeginUpdate();
            listView1.Items.Clear();


            foreach (ListViewItem item in allEmployees)
            {

                if (item.SubItems[1].Text.Contains(SearchId))
                {
                    listView1.Items.Add(item);
                }
            }

            listView1.EndUpdate();
        }

        private void labelNumber_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void PanelAccounting_Paint(object sender, PaintEventArgs e)
        {

        }
    }
        } 

