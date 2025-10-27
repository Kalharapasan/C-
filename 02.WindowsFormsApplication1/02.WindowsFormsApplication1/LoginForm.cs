using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02.WindowsFormsApplication1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            login();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            resetfrom();
        }

        private void loginbutton_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }


        private void login()
        {
            String uname = unameText.Text;
            String pass = passwordText.Text;

            if (uname == "Kalhara" && pass == "welcome32")
            {
                this.Hide();
                Form1 f = new Form1();
                f.Show();


            }
            else
            {
                MessageBox.Show("Incerect user name or password");
            }

        }
        private void resetfrom()
        {

            unameText.Text = "";
            passwordText.Text = "";
        }

        private void LoginForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                login();
            }
            if (e.KeyChar == (char)Keys.F1)
            {
                resetfrom();
            }
        }

        private void passwordText_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                login();
            }
            if (e.KeyChar == (char)Keys.F1)
            {
                resetfrom();
            }
        }
    }
}
