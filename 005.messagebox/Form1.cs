using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _005.messagebox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (name.Text == "")
            {
                MessageBox.Show("이름을 입력하세요.", "Warning");
            }
            else
            {
                nametwo.Text = name.Text + "님 환영합니다.";
            }
        }
    }
}
