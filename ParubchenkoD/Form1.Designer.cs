
namespace ParubchenkoD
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
            this.formatButton = new System.Windows.Forms.Button();
            this.Out = new System.Windows.Forms.TextBox();
            this.Input = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // formatButton
            // 
            this.formatButton.Location = new System.Drawing.Point(322, 109);
            this.formatButton.Name = "formatButton";
            this.formatButton.Size = new System.Drawing.Size(150, 40);
            this.formatButton.TabIndex = 0;
            this.formatButton.Text = "Run";
            this.formatButton.UseVisualStyleBackColor = true;
            this.formatButton.Click += new System.EventHandler(this.formatButton_Click);
            // 
            // Out
            // 
            this.Out.Location = new System.Drawing.Point(12, 48);
            this.Out.Name = "Out";
            this.Out.ReadOnly = true;
            this.Out.Size = new System.Drawing.Size(460, 20);
            this.Out.TabIndex = 2;
            // 
            // Input
            // 
            this.Input.Location = new System.Drawing.Point(13, 13);
            this.Input.Name = "Input";
            this.Input.Size = new System.Drawing.Size(459, 20);
            this.Input.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 161);
            this.Controls.Add(this.Input);
            this.Controls.Add(this.Out);
            this.Controls.Add(this.formatButton);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Parubchenko DKIP-401";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button formatButton;
        private System.Windows.Forms.TextBox Out;
        private System.Windows.Forms.TextBox Input;
    }
}

