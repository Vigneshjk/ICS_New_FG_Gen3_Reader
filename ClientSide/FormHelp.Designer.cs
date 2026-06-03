namespace _2CQR
{
    partial class FormHelp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHelp));
            this.labelHelp = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.labelHelpHead = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.labelClose = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelHelp
            // 
            this.labelHelp.AutoSize = true;
            this.labelHelp.BackColor = System.Drawing.Color.Transparent;
            this.labelHelp.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHelp.Location = new System.Drawing.Point(8, 128);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(274, 152);
            this.labelHelp.TabIndex = 5;
            this.labelHelp.Text = "For any support please e-mail\r\nsupport@2cqr.in <mailto:support@2cqr.in>\r\nor\r\nRais" +
    "e a ticket by logging onto\r\nSupport.2cqr.in\r\n\r\nAlternatively you can call us on " +
    "\r\n044-42019491\r\n";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Location = new System.Drawing.Point(12, 88);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(89, 26);
            this.label21.TabIndex = 4;
            this.label21.Text = "RFID SelfService\r\nVersion: 3.97";
            // 
            // labelHelpHead
            // 
            this.labelHelpHead.AutoSize = true;
            this.labelHelpHead.BackColor = System.Drawing.Color.Transparent;
            this.labelHelpHead.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHelpHead.ForeColor = System.Drawing.Color.Red;
            this.labelHelpHead.Location = new System.Drawing.Point(12, 20);
            this.labelHelpHead.Name = "labelHelpHead";
            this.labelHelpHead.Size = new System.Drawing.Size(109, 37);
            this.labelHelpHead.TabIndex = 6;
            this.labelHelpHead.Text = "2CQR";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.BackColor = System.Drawing.Color.Transparent;
            this.label23.Location = new System.Drawing.Point(-22, 52);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(433, 13);
            this.label23.TabIndex = 7;
            this.label23.Text = "_______________________________________________________________________";
            // 
            // labelClose
            // 
            this.labelClose.BackColor = System.Drawing.Color.Transparent;
            this.labelClose.ForeColor = System.Drawing.Color.Transparent;
            this.labelClose.Image = ((System.Drawing.Image)(resources.GetObject("labelClose.Image")));
            this.labelClose.Location = new System.Drawing.Point(374, 7);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(30, 26);
            this.labelClose.TabIndex = 14;
            this.labelClose.Click += new System.EventHandler(this.labelClose_Click);
            // 
            // FormHelp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(412, 300);
            this.Controls.Add(this.labelClose);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.labelHelpHead);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.label21);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormHelp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormHelp";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormHelp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label labelHelpHead;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label labelClose;
    }
}