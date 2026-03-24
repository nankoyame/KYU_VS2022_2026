using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _008.라디오버튼
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string result = "";
            if (coun1.Checked)
                result += "국적 : 대한민국\n";
            else if (coun2.Checked)
                result += "국적 : 일본\n";
            else if (coun3.Checked)
                result += "국적 : 중국\n";
            else if (coun4.Checked)
                result += "국적 : 그 외 국가\n";

            if (gender1.Checked)
                result += "성별 : 남성";
            else if (gender2.Checked)
                result += "성별 : 여성";

            MessageBox.Show(result, "result");
        }
    }
}
