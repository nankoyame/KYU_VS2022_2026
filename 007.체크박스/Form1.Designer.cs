namespace _007.체크박스
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.fruo = new System.Windows.Forms.CheckBox();
            this.frut = new System.Windows.Forms.CheckBox();
            this.fruth = new System.Windows.Forms.CheckBox();
            this.fruf = new System.Windows.Forms.CheckBox();
            this.frufi = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(52, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(317, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "좋아하는 과일을 모두 선택하세요.";
            // 
            // fruo
            // 
            this.fruo.AutoSize = true;
            this.fruo.Location = new System.Drawing.Point(56, 144);
            this.fruo.Name = "fruo";
            this.fruo.Size = new System.Drawing.Size(70, 22);
            this.fruo.TabIndex = 1;
            this.fruo.Text = "사과";
            this.fruo.UseVisualStyleBackColor = true;
            // 
            // frut
            // 
            this.frut.AutoSize = true;
            this.frut.Location = new System.Drawing.Point(56, 220);
            this.frut.Name = "frut";
            this.frut.Size = new System.Drawing.Size(52, 22);
            this.frut.TabIndex = 2;
            this.frut.Text = "배";
            this.frut.UseVisualStyleBackColor = true;
            // 
            // fruth
            // 
            this.fruth.AutoSize = true;
            this.fruth.Location = new System.Drawing.Point(56, 294);
            this.fruth.Name = "fruth";
            this.fruth.Size = new System.Drawing.Size(70, 22);
            this.fruth.TabIndex = 3;
            this.fruth.Text = "딸기";
            this.fruth.UseVisualStyleBackColor = true;
            // 
            // fruf
            // 
            this.fruf.AutoSize = true;
            this.fruf.Location = new System.Drawing.Point(56, 366);
            this.fruf.Name = "fruf";
            this.fruf.Size = new System.Drawing.Size(88, 22);
            this.fruf.TabIndex = 4;
            this.fruf.Text = "바나나";
            this.fruf.UseVisualStyleBackColor = true;
            // 
            // frufi
            // 
            this.frufi.AutoSize = true;
            this.frufi.Location = new System.Drawing.Point(56, 442);
            this.frufi.Name = "frufi";
            this.frufi.Size = new System.Drawing.Size(88, 22);
            this.frufi.TabIndex = 5;
            this.frufi.Text = "오렌지";
            this.frufi.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(485, 403);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(107, 98);
            this.button1.TabIndex = 6;
            this.button1.Text = "제출";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 578);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.frufi);
            this.Controls.Add(this.fruf);
            this.Controls.Add(this.fruth);
            this.Controls.Add(this.frut);
            this.Controls.Add(this.fruo);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "checkbox";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox fruo;
        private System.Windows.Forms.CheckBox frut;
        private System.Windows.Forms.CheckBox fruth;
        private System.Windows.Forms.CheckBox fruf;
        private System.Windows.Forms.CheckBox frufi;
        private System.Windows.Forms.Button button1;
    }
}

