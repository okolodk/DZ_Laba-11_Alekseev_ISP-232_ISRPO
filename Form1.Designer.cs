namespace DZ_Laba_11_Alekseev_ISP_232_ISRPO
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelCorrect = new System.Windows.Forms.Label();
            this.labelLncorrect = new System.Windows.Forms.Label();
            this.labelWord = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labelCorrect
            // 
            this.labelCorrect.AutoSize = true;
            this.labelCorrect.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.labelCorrect.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCorrect.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.labelCorrect.Location = new System.Drawing.Point(12, 25);
            this.labelCorrect.Name = "labelCorrect";
            this.labelCorrect.Size = new System.Drawing.Size(196, 22);
            this.labelCorrect.TabIndex = 0;
            this.labelCorrect.Text = "Правильные слова : 0";
            // 
            // labelLncorrect
            // 
            this.labelLncorrect.AutoSize = true;
            this.labelLncorrect.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLncorrect.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.labelLncorrect.Location = new System.Drawing.Point(285, 25);
            this.labelLncorrect.Name = "labelLncorrect";
            this.labelLncorrect.Size = new System.Drawing.Size(215, 21);
            this.labelLncorrect.TabIndex = 1;
            this.labelLncorrect.Text = "Не правильные слова : 0";
            // 
            // labelWord
            // 
            this.labelWord.AutoSize = true;
            this.labelWord.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWord.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.labelWord.Location = new System.Drawing.Point(219, 79);
            this.labelWord.Name = "labelWord";
            this.labelWord.Size = new System.Drawing.Size(57, 21);
            this.labelWord.TabIndex = 2;
            this.labelWord.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label4.Location = new System.Drawing.Point(84, 260);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(337, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Нажмите Enter для проверки слова";
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(125, 134);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(252, 20);
            this.textBoxInput.TabIndex = 4;
            this.textBoxInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxInput_KeyDown);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(512, 377);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.labelWord);
            this.Controls.Add(this.labelLncorrect);
            this.Controls.Add(this.labelCorrect);
            this.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Игра Набери слово";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCorrect;
        private System.Windows.Forms.Label labelLncorrect;
        private System.Windows.Forms.Label labelWord;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxInput;
    }
}

