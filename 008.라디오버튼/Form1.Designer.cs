namespace _008.라디오버튼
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
            this.coun1 = new System.Windows.Forms.RadioButton();
            this.coun2 = new System.Windows.Forms.RadioButton();
            this.coun3 = new System.Windows.Forms.RadioButton();
            this.gender1 = new System.Windows.Forms.RadioButton();
            this.gender2 = new System.Windows.Forms.RadioButton();
            this.country = new System.Windows.Forms.GroupBox();
            this.gender = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.coun4 = new System.Windows.Forms.RadioButton();
            this.country.SuspendLayout();
            this.gender.SuspendLayout();
            this.SuspendLayout();
            // 
            // coun1
            // 
            this.coun1.AutoSize = true;
            this.coun1.Font = new System.Drawing.Font("굴림", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.coun1.Location = new System.Drawing.Point(67, 55);
            this.coun1.Name = "coun1";
            this.coun1.Size = new System.Drawing.Size(123, 26);
            this.coun1.TabIndex = 0;
            this.coun1.TabStop = true;
            this.coun1.Text = "대한민국";
            this.coun1.UseVisualStyleBackColor = true;
            // 
            // coun2
            // 
            this.coun2.AutoSize = true;
            this.coun2.Font = new System.Drawing.Font("굴림", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.coun2.Location = new System.Drawing.Point(67, 122);
            this.coun2.Name = "coun2";
            this.coun2.Size = new System.Drawing.Size(79, 26);
            this.coun2.TabIndex = 1;
            this.coun2.TabStop = true;
            this.coun2.Text = "일본";
            this.coun2.UseVisualStyleBackColor = true;
            // 
            // coun3
            // 
            this.coun3.AutoSize = true;
            this.coun3.Font = new System.Drawing.Font("굴림", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.coun3.Location = new System.Drawing.Point(67, 181);
            this.coun3.Name = "coun3";
            this.coun3.Size = new System.Drawing.Size(79, 26);
            this.coun3.TabIndex = 2;
            this.coun3.TabStop = true;
            this.coun3.Text = "중국";
            this.coun3.UseVisualStyleBackColor = true;
            // 
            // gender1
            // 
            this.gender1.AutoSize = true;
            this.gender1.Font = new System.Drawing.Font("굴림", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gender1.Location = new System.Drawing.Point(51, 55);
            this.gender1.Name = "gender1";
            this.gender1.Size = new System.Drawing.Size(79, 26);
            this.gender1.TabIndex = 3;
            this.gender1.TabStop = true;
            this.gender1.Text = "남성";
            this.gender1.UseVisualStyleBackColor = true;
            // 
            // gender2
            // 
            this.gender2.AutoSize = true;
            this.gender2.Font = new System.Drawing.Font("굴림", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gender2.Location = new System.Drawing.Point(51, 122);
            this.gender2.Name = "gender2";
            this.gender2.Size = new System.Drawing.Size(79, 26);
            this.gender2.TabIndex = 4;
            this.gender2.TabStop = true;
            this.gender2.Text = "여성";
            this.gender2.UseVisualStyleBackColor = true;
            // 
            // country
            // 
            this.country.Controls.Add(this.coun4);
            this.country.Controls.Add(this.coun3);
            this.country.Controls.Add(this.coun2);
            this.country.Controls.Add(this.coun1);
            this.country.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.country.Location = new System.Drawing.Point(71, 43);
            this.country.Name = "country";
            this.country.Size = new System.Drawing.Size(282, 343);
            this.country.TabIndex = 5;
            this.country.TabStop = false;
            this.country.Text = "국적";
            // 
            // gender
            // 
            this.gender.Controls.Add(this.gender2);
            this.gender.Controls.Add(this.gender1);
            this.gender.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gender.Location = new System.Drawing.Point(469, 43);
            this.gender.Name = "gender";
            this.gender.Size = new System.Drawing.Size(270, 203);
            this.gender.TabIndex = 6;
            this.gender.TabStop = false;
            this.gender.Text = "성별";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(502, 285);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(226, 57);
            this.button1.TabIndex = 7;
            this.button1.Text = "제출";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // coun4
            // 
            this.coun4.AutoSize = true;
            this.coun4.Font = new System.Drawing.Font("굴림", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.coun4.Location = new System.Drawing.Point(67, 242);
            this.coun4.Name = "coun4";
            this.coun4.Size = new System.Drawing.Size(137, 26);
            this.coun4.TabIndex = 3;
            this.coun4.TabStop = true;
            this.coun4.Text = "그 외 국가";
            this.coun4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gender);
            this.Controls.Add(this.country);
            this.Name = "Form1";
            this.Text = "Form1";
            this.country.ResumeLayout(false);
            this.country.PerformLayout();
            this.gender.ResumeLayout(false);
            this.gender.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton coun1;
        private System.Windows.Forms.RadioButton coun2;
        private System.Windows.Forms.RadioButton coun3;
        private System.Windows.Forms.RadioButton gender1;
        private System.Windows.Forms.RadioButton gender2;
        private System.Windows.Forms.GroupBox country;
        private System.Windows.Forms.GroupBox gender;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton coun4;
    }
}

