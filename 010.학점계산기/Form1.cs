using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _010.학점계산기
{
    public partial class Form1 : Form//부분적인 클래스, form1이란 이름을 갖고 form에서 상속받는 클래스
    {
        TextBox[] titles;
        ComboBox[] crds;
        ComboBox[] grds;//배열선언
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double totalscore = 0;//토탈점수(학점수*성적)
            int totalcredit = 0;//학점수의 합

            for (int i = 0; i < titles.Length; i++)
            {
                if (titles[i].Text != "")
                {
                    //int crd = int.Parse(crds[i].SelectedItem.ToString());
                    int crd = int.Parse(crds[i].Text);
                    totalcredit += crd;
                    totalscore += crd * Getgrade(grds[i].Text);
                }
                txtGrade.Text = (totalscore / totalcredit).ToString("F2");
            }
        }

        private double Getgrade(string text)
        {
            double g = 0;
            if (text == "A+")
                return 4.5;
            else if (text == "A0")
                return 3.5;
            else if (text == "B+")
                return 3.0;
            else if (text == "B0")
                return 2.5;
            else if (text == "C+")
                return 2.0;
            else if (text == "C0")
                return 1.5;
            else if (text == "D+")
                return 1.0;
            else g = 0;
            return g;
        }

        //form1이 로드될 때(프로그램이 시작될 때)시작됨
        private void Form1_Load(object sender, EventArgs e)
        {
            txt1.Text = "비주얼프로그래밍";
            txt2.Text = "기업가정신과리더십";
            txt3.Text = "전기전자공학및실험";
            txt4.Text = "생활속첨단과학";
            txt5.Text = "경영자성공스토리";
            txt6.Text = "인체구조와기능";
            txt7.Text = "설계및프로젝트심화";
            crds = new ComboBox[] { crd1, crd2, crd3, crd4, crd5, crd6, crd7 };
            grds = new ComboBox[] { grd1, grd2, grd3, grd4, grd5, grd6, grd7 };
            titles = new TextBox[] { txt1, txt2, txt3, txt4, txt5, txt6, txt7 };

            int[] arrCredits = { 1, 2, 3, 4, 5 };
            List<string> LstGrade = new List<string>{ "A+", "A0", "B+", "B0", "C+", "C0", "D+", "D0", "F" };

            //이중반복문으로 crd1.....crd7.dp 1,2,3,4,5를 등록함
            foreach (var combo in crds)
            {
                foreach (var i in arrCredits)
                {
                    combo.Items.Add(i);
                    combo.SelectedItem = 2;
                    //2학점 디폴트로 설정
                }
            }
            foreach(var combo in grds)
            {
                foreach (var gr in LstGrade)
                    combo.Items.Add(gr);
                combo.SelectedItem = "A+";
            }

        }
    }
}
