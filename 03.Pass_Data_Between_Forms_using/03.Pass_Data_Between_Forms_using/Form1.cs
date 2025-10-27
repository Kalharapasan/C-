using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03.Pass_Data_Between_Forms_using
{

    

    public partial class Login : Form
    {
        Form2 c = new Form2();
        public static string Fname;
        public static string Lname;
        public static string Email;
        public static Boolean report;
        public static Boolean SmsNotifiction;
        public static Boolean Treports;



        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void smscheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (smscheckBox.Checked)

            {
                SmsNotifiction = true;
                
                SNlabel.Text ="Sevices changes my apply";
            }
            else
            {
                SmsNotifiction = false;
                SNlabel.Text = "...........";
            }
        }

        private void treportcheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (treportcheckBox.Checked)

            {
                Treports = true;

                Trlabel.Text = "Sevices changes my apply";
            }
            else
            {
                Treports = false;
                Trlabel.Text = "...........";
            }

        }

        private void reportscheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (reportscheckBox.Checked)

            {
                report = true;    
            }
            else
            {
                report = false;
                
            }
        }

        private void singupbutton_Click(object sender, EventArgs e)
        {
            Fname = fnameText.Text;
            Lname = lnameText.Text;
            Email = emailText.Text;
            c.Show(); 
            this.Hide();
        }
    }
}
