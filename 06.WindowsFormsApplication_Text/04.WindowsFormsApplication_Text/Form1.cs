using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04.WindowsFormsApplication_Text
{
    public partial class BookPaying : Form
    {
        public static string TO,From,StartaTirpDate,EndTripDate, Fname,Lname, Documectno, Issuedate, Expirydate,weightBaggage;
        public static Boolean idcrad, passport;
        

        resalt from2 = new resalt();
        public BookPaying()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            baggsNumber.Increment = 5;
            baggsNumber.ReadOnly = true;


            monthCalendar1.MaxSelectionCount=100;
            monthCalendar1.ShowToday = true;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void passportradio_CheckedChanged(object sender, EventArgs e)
        {
            if (passportradio.Checked)
            {
                Dlabel1.Text = "Passport No:";
                Dlabel2.Text = "Passport Issue Date:";
                Dlabel3.Text = "Passport Expiry Date:";

                passport = true;
            }
        }

        private void idcardradio_CheckedChanged(object sender, EventArgs e)
        {
            if (idcardradio.Checked)
            {
                Dlabel1.Text = "ID crad No:";
                Dlabel2.Text = "ID crad Issue Date:";
                Dlabel3.Text = "ID crad Expiry Date:";

                idcrad = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            StartaTirpDate = monthCalendar1.SelectionStart.ToString("yyyy/MM/dd");
            EndTripDate = monthCalendar1.SelectionEnd.ToString("yyyy/MM/dd");

            TO = toText.Text;
            From = fromText.Text;
            Fname = fnameText.Text;
            Lname = textBox3.Text;
            Documectno = documentText.Text;

            Issuedate = Dissuedate.Value.ToString("yyyy/MM/dd");
            Expirydate = Dexpirydate.Value.ToString("yyyy/MM/dd");

            weightBaggage = baggsNumber.Value.ToString();
            this.Hide();
            from2.Show();

        }
    }
}
