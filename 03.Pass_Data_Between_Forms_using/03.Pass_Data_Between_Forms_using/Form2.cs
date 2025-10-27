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
    public partial class Form2 : Form
    {
       

        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            fnamelabel.Text=Login.Fname;
            lnamelabel.Text = Login.Lname;
            emaillabel.Text = Login.Email;


            if(Login.SmsNotifiction )
            {
                smslabel.Text = "OK";
            }
           
           

            if (Login.report )
            {
                reportlabel.Text = "OK";
            }       
           
           

            if (Login.Treports)
            {
                treportlabel.Text = "OK";
            }

            
           

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
