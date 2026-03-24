using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _003.login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtID.Text=="abcd"&&txtPW.Text=="1234")
            {
                lbstats.Text = "로그인 성공";
            }
            else if (txtID.Text=="")
            {
                lbstats.Text = "아이디를 입력하세요";
            }
            else if(txtPW.Text=="")
            {
                lbstats.Text = "비밀번호를 입력하세요";
            }
            else
            {
                lbstats.Text = "로그인 실패";
            }
        }
    }
}
