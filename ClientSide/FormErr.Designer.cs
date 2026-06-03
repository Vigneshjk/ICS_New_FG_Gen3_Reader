namespace _2CQR
{
    partial class FormErr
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
            this.labelErrSts = new System.Windows.Forms.Label();
            this.buttonReturnHomePage = new System.Windows.Forms.Button();
            this.labelHeading = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelErrSts
            // 
            this.labelErrSts.AutoSize = true;
            this.labelErrSts.BackColor = System.Drawing.Color.Transparent;
            this.labelErrSts.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelErrSts.Location = new System.Drawing.Point(437, 336);
            this.labelErrSts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelErrSts.Name = "labelErrSts";
            this.labelErrSts.Size = new System.Drawing.Size(426, 138);
            this.labelErrSts.TabIndex = 2;
            this.labelErrSts.Text = "ErrMsg ErrMsg ErrMsg\r\n\r\n\r\n";
            this.labelErrSts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonReturnHomePage
            // 
            this.buttonReturnHomePage.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReturnHomePage.Location = new System.Drawing.Point(1069, 746);
            this.buttonReturnHomePage.Margin = new System.Windows.Forms.Padding(4);
            this.buttonReturnHomePage.Name = "buttonReturnHomePage";
            this.buttonReturnHomePage.Size = new System.Drawing.Size(280, 185);
            this.buttonReturnHomePage.TabIndex = 3;
            this.buttonReturnHomePage.Text = "Go to\r\nHome Page";
            this.buttonReturnHomePage.UseVisualStyleBackColor = true;
            this.buttonReturnHomePage.Click += new System.EventHandler(this.buttonReturnHomePage_Click);
            // 
            // labelHeading
            // 
            this.labelHeading.AutoSize = true;
            this.labelHeading.BackColor = System.Drawing.Color.Transparent;
            this.labelHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeading.Location = new System.Drawing.Point(465, 111);
            this.labelHeading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHeading.Name = "labelHeading";
            this.labelHeading.Size = new System.Drawing.Size(287, 39);
            this.labelHeading.TabIndex = 4;
            this.labelHeading.Text = "Oops!! An Error!!!!";
            this.labelHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormErr
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1365, 945);
            this.Controls.Add(this.labelHeading);
            this.Controls.Add(this.buttonReturnHomePage);
            this.Controls.Add(this.labelErrSts);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormErr";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FormErr";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormErr_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelErrSts;
        private System.Windows.Forms.Button buttonReturnHomePage;
        private System.Windows.Forms.Label labelHeading;
    }
}