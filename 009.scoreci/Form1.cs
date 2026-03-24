using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _009.scoreci
{
    public partial class scorecalc : Form
    {
        public scorecalc()
        {
            InitializeComponent();
        }

        private void btncalc_Click(object sender, EventArgs e)
        {
            double sum = double.Parse(txtscore1.Text) +
                Convert.ToDouble(txtscore2.Text) +
                Convert.ToDouble(txtscore3.Text);

            double avg = sum / 3;
            txtsum.Text = sum.ToString();
            txtavg.Text = avg.ToString("F1");
        }
    }
}
