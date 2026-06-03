namespace _2CQR
{
    partial class FormCatalog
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBoxBackward = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.textBoxLiveURL = new System.Windows.Forms.TextBox();
            this.pictureBoxHome = new System.Windows.Forms.PictureBox();
            this.pictureBoxRefresh = new System.Windows.Forms.PictureBox();
            this.pictureBoxForward = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBackward)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRefresh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxForward)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(12, 60);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(768, 578);
            this.panel1.TabIndex = 3;
            // 
            // pictureBoxBackward
            // 
            this.pictureBoxBackward.Enabled = false;
            this.pictureBoxBackward.Location = new System.Drawing.Point(3, 3);
            this.pictureBoxBackward.Name = "pictureBoxBackward";
            this.pictureBoxBackward.Size = new System.Drawing.Size(41, 39);
            this.pictureBoxBackward.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxBackward.TabIndex = 4;
            this.pictureBoxBackward.TabStop = false;
            this.pictureBoxBackward.Visible = false;
            this.pictureBoxBackward.Click += new System.EventHandler(this.pictureBoxBackward_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.textBoxLiveURL);
            this.panel2.Controls.Add(this.pictureBoxHome);
            this.panel2.Controls.Add(this.pictureBoxRefresh);
            this.panel2.Controls.Add(this.pictureBoxForward);
            this.panel2.Controls.Add(this.pictureBoxBackward);
            this.panel2.Location = new System.Drawing.Point(12, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(768, 47);
            this.panel2.TabIndex = 4;
            // 
            // textBoxLiveURL
            // 
            this.textBoxLiveURL.Enabled = false;
            this.textBoxLiveURL.Location = new System.Drawing.Point(191, 20);
            this.textBoxLiveURL.Name = "textBoxLiveURL";
            this.textBoxLiveURL.Size = new System.Drawing.Size(574, 20);
            this.textBoxLiveURL.TabIndex = 5;
            // 
            // pictureBoxHome
            // 
            this.pictureBoxHome.Location = new System.Drawing.Point(144, 3);
            this.pictureBoxHome.Name = "pictureBoxHome";
            this.pictureBoxHome.Size = new System.Drawing.Size(41, 39);
            this.pictureBoxHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxHome.TabIndex = 4;
            this.pictureBoxHome.TabStop = false;
            this.pictureBoxHome.Click += new System.EventHandler(this.pictureBoxHome_Click);
            // 
            // pictureBoxRefresh
            // 
            this.pictureBoxRefresh.Location = new System.Drawing.Point(97, 3);
            this.pictureBoxRefresh.Name = "pictureBoxRefresh";
            this.pictureBoxRefresh.Size = new System.Drawing.Size(41, 39);
            this.pictureBoxRefresh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxRefresh.TabIndex = 4;
            this.pictureBoxRefresh.TabStop = false;
            this.pictureBoxRefresh.Click += new System.EventHandler(this.pictureBoxRefresh_Click);
            // 
            // pictureBoxForward
            // 
            this.pictureBoxForward.Enabled = false;
            this.pictureBoxForward.Location = new System.Drawing.Point(50, 3);
            this.pictureBoxForward.Name = "pictureBoxForward";
            this.pictureBoxForward.Size = new System.Drawing.Size(41, 39);
            this.pictureBoxForward.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxForward.TabIndex = 4;
            this.pictureBoxForward.TabStop = false;
            this.pictureBoxForward.Visible = false;
            this.pictureBoxForward.Click += new System.EventHandler(this.pictureBoxForward_Click);
            // 
            // FormCatalog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(792, 650);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormCatalog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBackward)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRefresh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxForward)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBoxBackward;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBoxHome;
        private System.Windows.Forms.PictureBox pictureBoxRefresh;
        private System.Windows.Forms.PictureBox pictureBoxForward;
        private System.Windows.Forms.TextBox textBoxLiveURL;
    }
}