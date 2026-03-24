using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _001.BMI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double X = double.Parse(textBox1.Text);
            double Y = double.Parse(textBox2.Text);

            double z = X / 100;
            double BMI = Y / (z * z);

            if (BMI<20)
            {
                panjung.Text = "저체중";
                pjcolor.BackColor = Color.Yellow;
            }
            else if (BMI < 25)
            {
                panjung.Text = "정상체중";
                pjcolor.BackColor = Color.Green;
            }
            else if (BMI < 30)
            {
                panjung.Text = "경도비만";
                pjcolor.BackColor = Color.Yellow;
            }
            else if (BMI < 40)
            {
                panjung.Text = "비만";
                pjcolor.BackColor = Color.Orange;
            }
            else if (BMI >= 40)
            {
                panjung.Text = "고도비만";
                pjcolor.BackColor = Color.Red;
            }
            label3.Text = "BMI : " + BMI.ToString("0.00");
        }

    }
}
