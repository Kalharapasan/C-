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
            tolabel.Text= BookPaying.to;
            fromlabel.Text =BookPaying.from ;
            fnamelabel.Text =BookPaying.Fname;
            lnamelabel.Text = BookPaying.Lname;
            docunolabel.Text= BookPaying.documectno;
            dissudatelabel.Text=BookPaying.docissuedate;
            dexpiydatelabel.Text=BookPaying.docexpirydate;
            baggslabel.Text=BookPaying.baggs;

            if (BookPaying.idcrad)
            {
                Dlabel1.Text = "Passport No:";
                Dlabel2.Text = "Passport Issue Date:";
                Dlabel3.Text = "Passport Expiry Date:";
                documentlabel.Text = "ID Crds";
            }

            if (BookPaying.passport)
            {
                Dlabel1.Text = "ID crad No:";
                Dlabel2.Text = "ID crad Issue Date:";
                Dlabel3.Text = "ID crad Expiry Date:";
                documentlabel.Text="Passport";
            }




        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
