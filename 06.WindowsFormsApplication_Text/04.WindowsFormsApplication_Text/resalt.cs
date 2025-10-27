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
    public partial class resalt : Form
    {
        public resalt()
        {
            InitializeComponent();
        }

        private void resalt_Load(object sender, EventArgs e)
        {
            label.Text = BookPaying.Fname + " " + BookPaying.Lname;
            fromlabel.Text = BookPaying.TO;
            fnamelabel.Text = BookPaying.From;
            lnamelabel.Text = BookPaying.StartaTirpDate + " - " + BookPaying.EndTripDate;
            documentlabel.Text = BookPaying.Documectno;
            dissudatelabel.Text = BookPaying.Issuedate;
            dexpiydatelabel.Text = BookPaying.Expirydate;
            baggslabel.Text = BookPaying.weightBaggage;



            if (BookPaying.idcrad)
            {

                Dlabel1.Text = "ID Card No";
                Dlabel2.Text = "ID Card Issue Date";
                Dlabel3.Text = "ID Card Expiye Date";


            }

            if (BookPaying.passport)
            {

                Dlabel1.Text = "Paasport No";
                Dlabel2.Text = "Paasport Issue Date";
                Dlabel3.Text = "Paasport Expiye Date";

            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void donebutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
