namespace buoi4
{
    partial class chaomungcs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblchaomung = new System.Windows.Forms.Label();
            this.lbluser = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblchaomung
            // 
            this.lblchaomung.AutoSize = true;
            this.lblchaomung.Location = new System.Drawing.Point(191, 162);
            this.lblchaomung.Name = "lblchaomung";
            this.lblchaomung.Size = new System.Drawing.Size(75, 16);
            this.lblchaomung.TabIndex = 0;
            this.lblchaomung.Text = "Chào Mừng";
            this.lblchaomung.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Location = new System.Drawing.Point(309, 162);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(0, 16);
            this.lbluser.TabIndex = 1;
            // 
            // chaomungcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbluser);
            this.Controls.Add(this.lblchaomung);
            this.Name = "chaomungcs";
            this.Text = "chaomungcs";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblchaomung;
        private System.Windows.Forms.Label lbluser;
    }
}