using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05.Date_Time_Picker
{
    public partial class Date_Time_Piker : Form
    {
        public Date_Time_Piker()
        {
            InitializeComponent();
        }

        private void showbutton_Click(object sender, EventArgs e)
        {
            Dlabel1.Text = dateTimePicker.Value.ToString();
            Dlabel4.Text = dateTimePicker.Value.ToShortDateString();
            Dlabel2.Text = dateTimePicker.Value.ToString("yyyy/MM/dd");
            Dlabel3.Text = dateTimePicker.Value.ToLongDateString();
            Tlabel1.Text = dateTimePicker.Value.ToShortTimeString();
            Tlabel2.Text = dateTimePicker.Value.ToLongTimeString();
            
        }
    }
}
