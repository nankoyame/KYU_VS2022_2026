using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _007.체크박스
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string checkstates = "";
            CheckBox[] cbox = { fruo, frut, fruth, fruf, frufi };
            foreach(var item in cbox)
            {
                checkstates += string.Format("{0}:{1}\n", item.Text, item.Checked);
            }
            MessageBox.Show(checkstates, "checkstates");
            string summery = string.Format("좋아하는 과일은 : ");
            foreach(var item in cbox)
            {
                if (item.Checked == true)
                    summery += item.Text + " ";
            }
            MessageBox.Show(summery, "summery");
        }
    }
    

}
