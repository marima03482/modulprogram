namespace kompaziLab8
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
            this.btnShowRooms = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnShowRooms
            // 
            this.btnShowRooms.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowRooms.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnShowRooms.Location = new System.Drawing.Point(360, 278);
            this.btnShowRooms.Name = "btnShowRooms";
            this.btnShowRooms.Size = new System.Drawing.Size(123, 48);
            this.btnShowRooms.TabIndex = 0;
            this.btnShowRooms.Text = "кнопка";
            this.btnShowRooms.UseVisualStyleBackColor = true;
            this.btnShowRooms.Click += new System.EventHandler(this.btnShowRooms_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnShowRooms);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShowRooms;
    }
}

