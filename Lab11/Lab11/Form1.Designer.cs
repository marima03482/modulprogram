namespace Lab11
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
            this.btnSword = new System.Windows.Forms.Button();
            this.btnBow = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSword
            // 
            this.btnSword.Location = new System.Drawing.Point(154, 218);
            this.btnSword.Name = "btnSword";
            this.btnSword.Size = new System.Drawing.Size(75, 23);
            this.btnSword.TabIndex = 0;
            this.btnSword.Text = "щелчок";
            this.btnSword.UseVisualStyleBackColor = true;
            this.btnSword.Click += new System.EventHandler(this.btnSword_Click);
            // 
            // btnBow
            // 
            this.btnBow.Location = new System.Drawing.Point(154, 260);
            this.btnBow.Name = "btnBow";
            this.btnBow.Size = new System.Drawing.Size(75, 23);
            this.btnBow.TabIndex = 1;
            this.btnBow.Text = "щелк";
            this.btnBow.UseVisualStyleBackColor = true;
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(174, 101);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(58, 13);
            this.labelResult.TabIndex = 2;
            this.labelResult.Text = "результат";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.btnBow);
            this.Controls.Add(this.btnSword);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSword;
        private System.Windows.Forms.Button btnBow;
        private System.Windows.Forms.Label labelResult;
    }
}

