using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _002.temperature
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void turnC_Click(object sender, EventArgs e)
        {
            double F = double.Parse(textBox2.Text);
            double ConedC = (F - 32) / 1.8;
            textBox1.Text = ConedC.ToString("F2");
        }

        private void turnF_Click(object sender, EventArgs e)
        {
            double C = double.Parse(textBox1.Text);
            double ConedF = (C * 1.8) + 32;
            textBox2.Text = ConedF.ToString("F2");
        }
    }
}
