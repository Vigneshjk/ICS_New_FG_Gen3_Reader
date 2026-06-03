namespace _2CQR
{
    partial class FormMain0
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain0));
            this.labelbut2 = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.panelButtons = new System.Windows.Forms.Panel();
            this.buttonLibraryAccounts = new System.Windows.Forms.Button();
            this.buttonRenewal = new System.Windows.Forms.Button();
            this.buttonKohaReport = new System.Windows.Forms.Button();
            this.buttonTagging = new System.Windows.Forms.Button();
            this.buttonBookInfo = new System.Windows.Forms.Button();
            this.buttonReturn = new System.Windows.Forms.Button();
            this.buttonIssue = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelLogOut = new System.Windows.Forms.Label();
            this.labelMininmize = new System.Windows.Forms.Label();
            this.labelClose = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelCollNameDp = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.labelLogInName = new System.Windows.Forms.Label();
            this.panelSub = new System.Windows.Forms.Panel();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonCatalog = new System.Windows.Forms.Button();
            this.buttonSession = new System.Windows.Forms.Button();
            this.buttonpaymentReport = new System.Windows.Forms.Button();
            this.panelButtons.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelbut2
            // 
            this.labelbut2.BackColor = System.Drawing.Color.Transparent;
            this.labelbut2.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelbut2.ForeColor = System.Drawing.Color.Transparent;
            this.labelbut2.Location = new System.Drawing.Point(832, 60);
            this.labelbut2.Name = "labelbut2";
            this.labelbut2.Size = new System.Drawing.Size(191, 82);
            this.labelbut2.TabIndex = 13;
            this.labelbut2.Click += new System.EventHandler(this.labelbut2_Click);
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 115200;
            this.serialPort1.ReadTimeout = 2000;
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.Transparent;
            this.panelButtons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelButtons.Controls.Add(this.buttonSession);
            this.panelButtons.Controls.Add(this.buttonCatalog);
            this.panelButtons.Controls.Add(this.buttonLibraryAccounts);
            this.panelButtons.Controls.Add(this.buttonRenewal);
            this.panelButtons.Controls.Add(this.buttonpaymentReport);
            this.panelButtons.Controls.Add(this.buttonKohaReport);
            this.panelButtons.Controls.Add(this.buttonSettings);
            this.panelButtons.Controls.Add(this.buttonTagging);
            this.panelButtons.Controls.Add(this.buttonBookInfo);
            this.panelButtons.Controls.Add(this.buttonReturn);
            this.panelButtons.Controls.Add(this.buttonIssue);
            this.panelButtons.Location = new System.Drawing.Point(2, 60);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(212, 650);
            this.panelButtons.TabIndex = 14;
            // 
            // buttonLibraryAccounts
            // 
            this.buttonLibraryAccounts.BackColor = System.Drawing.Color.Transparent;
            this.buttonLibraryAccounts.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLibraryAccounts.Location = new System.Drawing.Point(25, 115);
            this.buttonLibraryAccounts.Name = "buttonLibraryAccounts";
            this.buttonLibraryAccounts.Size = new System.Drawing.Size(152, 39);
            this.buttonLibraryAccounts.TabIndex = 13;
            this.buttonLibraryAccounts.Text = "Patron Details";
            this.buttonLibraryAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonLibraryAccounts.UseVisualStyleBackColor = false;
            this.buttonLibraryAccounts.Visible = false;
            this.buttonLibraryAccounts.Click += new System.EventHandler(this.buttonLibraryAccounts_Click);
            // 
            // buttonRenewal
            // 
            this.buttonRenewal.BackColor = System.Drawing.Color.Transparent;
            this.buttonRenewal.Enabled = false;
            this.buttonRenewal.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRenewal.Location = new System.Drawing.Point(25, 160);
            this.buttonRenewal.Name = "buttonRenewal";
            this.buttonRenewal.Size = new System.Drawing.Size(152, 39);
            this.buttonRenewal.TabIndex = 18;
            this.buttonRenewal.Text = "Renewal";
            this.buttonRenewal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonRenewal.UseVisualStyleBackColor = false;
            this.buttonRenewal.Visible = false;
            this.buttonRenewal.Click += new System.EventHandler(this.buttonRenew_Click);
            // 
            // buttonKohaReport
            // 
            this.buttonKohaReport.BackColor = System.Drawing.Color.Transparent;
            this.buttonKohaReport.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonKohaReport.Location = new System.Drawing.Point(25, 295);
            this.buttonKohaReport.Name = "buttonKohaReport";
            this.buttonKohaReport.Size = new System.Drawing.Size(152, 39);
            this.buttonKohaReport.TabIndex = 24;
            this.buttonKohaReport.Text = "Reports";
            this.buttonKohaReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonKohaReport.UseVisualStyleBackColor = false;
            this.buttonKohaReport.Visible = false;
            this.buttonKohaReport.Click += new System.EventHandler(this.buttonKohaReport_Click);
            // 
            // buttonTagging
            // 
            this.buttonTagging.BackColor = System.Drawing.Color.Transparent;
            this.buttonTagging.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTagging.Location = new System.Drawing.Point(25, 250);
            this.buttonTagging.Name = "buttonTagging";
            this.buttonTagging.Size = new System.Drawing.Size(152, 39);
            this.buttonTagging.TabIndex = 16;
            this.buttonTagging.Text = "Tagging";
            this.buttonTagging.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonTagging.UseVisualStyleBackColor = false;
            this.buttonTagging.Visible = false;
            this.buttonTagging.Click += new System.EventHandler(this.buttonTagging_Click);
            // 
            // buttonBookInfo
            // 
            this.buttonBookInfo.BackColor = System.Drawing.Color.Transparent;
            this.buttonBookInfo.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBookInfo.Location = new System.Drawing.Point(25, 205);
            this.buttonBookInfo.Name = "buttonBookInfo";
            this.buttonBookInfo.Size = new System.Drawing.Size(152, 39);
            this.buttonBookInfo.TabIndex = 15;
            this.buttonBookInfo.Text = "Book Details";
            this.buttonBookInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonBookInfo.UseVisualStyleBackColor = false;
            this.buttonBookInfo.Visible = false;
            this.buttonBookInfo.Click += new System.EventHandler(this.buttonBookInfo_Click);
            // 
            // buttonReturn
            // 
            this.buttonReturn.BackColor = System.Drawing.Color.Transparent;
            this.buttonReturn.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReturn.Location = new System.Drawing.Point(25, 66);
            this.buttonReturn.Name = "buttonReturn";
            this.buttonReturn.Size = new System.Drawing.Size(152, 39);
            this.buttonReturn.TabIndex = 11;
            this.buttonReturn.Text = "Return";
            this.buttonReturn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonReturn.UseVisualStyleBackColor = false;
            this.buttonReturn.Visible = false;
            this.buttonReturn.Click += new System.EventHandler(this.buttonReturn_Click);
            // 
            // buttonIssue
            // 
            this.buttonIssue.BackColor = System.Drawing.Color.Transparent;
            this.buttonIssue.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonIssue.Location = new System.Drawing.Point(25, 21);
            this.buttonIssue.Name = "buttonIssue";
            this.buttonIssue.Size = new System.Drawing.Size(152, 39);
            this.buttonIssue.TabIndex = 10;
            this.buttonIssue.Text = "Issue";
            this.buttonIssue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonIssue.UseVisualStyleBackColor = false;
            this.buttonIssue.Visible = false;
            this.buttonIssue.Click += new System.EventHandler(this.buttonIssue_Click);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Transparent;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.panel1);
            this.panel6.Controls.Add(this.panel2);
            this.panel6.Controls.Add(this.panel3);
            this.panel6.Location = new System.Drawing.Point(2, 3);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1023, 54);
            this.panel6.TabIndex = 15;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.labelLogOut);
            this.panel1.Controls.Add(this.labelMininmize);
            this.panel1.Controls.Add(this.labelClose);
            this.panel1.Location = new System.Drawing.Point(909, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(113, 35);
            this.panel1.TabIndex = 7;
            // 
            // labelLogOut
            // 
            this.labelLogOut.BackColor = System.Drawing.Color.Transparent;
            this.labelLogOut.ForeColor = System.Drawing.Color.Silver;
            this.labelLogOut.Image = ((System.Drawing.Image)(resources.GetObject("labelLogOut.Image")));
            this.labelLogOut.Location = new System.Drawing.Point(5, 5);
            this.labelLogOut.Name = "labelLogOut";
            this.labelLogOut.Size = new System.Drawing.Size(30, 26);
            this.labelLogOut.TabIndex = 7;
            this.labelLogOut.Text = " ";
            this.labelLogOut.Click += new System.EventHandler(this.labelLogOut_Click);
            // 
            // labelMininmize
            // 
            this.labelMininmize.BackColor = System.Drawing.Color.Transparent;
            this.labelMininmize.ForeColor = System.Drawing.Color.Silver;
            this.labelMininmize.Image = ((System.Drawing.Image)(resources.GetObject("labelMininmize.Image")));
            this.labelMininmize.Location = new System.Drawing.Point(41, 5);
            this.labelMininmize.Name = "labelMininmize";
            this.labelMininmize.Size = new System.Drawing.Size(30, 26);
            this.labelMininmize.TabIndex = 5;
            this.labelMininmize.Text = " ";
            this.labelMininmize.Click += new System.EventHandler(this.labelMininmize_Click);
            // 
            // labelClose
            // 
            this.labelClose.BackColor = System.Drawing.Color.Transparent;
            this.labelClose.ForeColor = System.Drawing.Color.Silver;
            this.labelClose.Image = ((System.Drawing.Image)(resources.GetObject("labelClose.Image")));
            this.labelClose.Location = new System.Drawing.Point(79, 6);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(30, 26);
            this.labelClose.TabIndex = 6;
            this.labelClose.Text = " ";
            this.labelClose.Click += new System.EventHandler(this.labelClose_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel2.Controls.Add(this.labelCollNameDp);
            this.panel2.Location = new System.Drawing.Point(3, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(597, 35);
            this.panel2.TabIndex = 8;
            // 
            // labelCollNameDp
            // 
            this.labelCollNameDp.AutoSize = true;
            this.labelCollNameDp.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCollNameDp.Location = new System.Drawing.Point(4, 3);
            this.labelCollNameDp.Name = "labelCollNameDp";
            this.labelCollNameDp.Size = new System.Drawing.Size(307, 29);
            this.labelCollNameDp.TabIndex = 0;
            this.labelCollNameDp.Text = "2CQR Automation Pvt Ltd";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.labelLogInName);
            this.panel3.Location = new System.Drawing.Point(600, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(309, 35);
            this.panel3.TabIndex = 9;
            // 
            // labelLogInName
            // 
            this.labelLogInName.BackColor = System.Drawing.Color.Transparent;
            this.labelLogInName.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLogInName.ForeColor = System.Drawing.Color.DarkRed;
            this.labelLogInName.Location = new System.Drawing.Point(1, 7);
            this.labelLogInName.Name = "labelLogInName";
            this.labelLogInName.Size = new System.Drawing.Size(308, 29);
            this.labelLogInName.TabIndex = 1;
            this.labelLogInName.Text = "admin";
            this.labelLogInName.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // panelSub
            // 
            this.panelSub.BackColor = System.Drawing.Color.Transparent;
            this.panelSub.Location = new System.Drawing.Point(220, 60);
            this.panelSub.Name = "panelSub";
            this.panelSub.Size = new System.Drawing.Size(792, 650);
            this.panelSub.TabIndex = 16;
            // 
            // buttonSettings
            // 
            this.buttonSettings.BackColor = System.Drawing.Color.Transparent;
            this.buttonSettings.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSettings.Location = new System.Drawing.Point(25, 476);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(152, 39);
            this.buttonSettings.TabIndex = 19;
            this.buttonSettings.Text = "Settings";
            this.buttonSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonSettings.UseVisualStyleBackColor = false;
            this.buttonSettings.Visible = false;
            this.buttonSettings.Click += new System.EventHandler(this.buttonSettings_Click);
            // 
            // buttonCatalog
            // 
            this.buttonCatalog.BackColor = System.Drawing.Color.Transparent;
            this.buttonCatalog.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCatalog.Location = new System.Drawing.Point(25, 431);
            this.buttonCatalog.Name = "buttonCatalog";
            this.buttonCatalog.Size = new System.Drawing.Size(152, 39);
            this.buttonCatalog.TabIndex = 16;
            this.buttonCatalog.Text = "Catalog";
            this.buttonCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonCatalog.UseVisualStyleBackColor = false;
            this.buttonCatalog.Visible = false;
            this.buttonCatalog.Click += new System.EventHandler(this.buttonCatalog_Click);
            // 
            // buttonSession
            // 
            this.buttonSession.BackColor = System.Drawing.Color.Transparent;
            this.buttonSession.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSession.Location = new System.Drawing.Point(25, 386);
            this.buttonSession.Name = "buttonSession";
            this.buttonSession.Size = new System.Drawing.Size(152, 39);
            this.buttonSession.TabIndex = 25;
            this.buttonSession.Text = "Session";
            this.buttonSession.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonSession.UseVisualStyleBackColor = false;
            this.buttonSession.Visible = false;
            this.buttonSession.Click += new System.EventHandler(this.buttonSession_Click);
            // 
            // buttonpaymentReport
            // 
            this.buttonpaymentReport.BackColor = System.Drawing.Color.Transparent;
            this.buttonpaymentReport.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonpaymentReport.Location = new System.Drawing.Point(25, 340);
            this.buttonpaymentReport.Name = "buttonpaymentReport";
            this.buttonpaymentReport.Size = new System.Drawing.Size(152, 39);
            this.buttonpaymentReport.TabIndex = 24;
            this.buttonpaymentReport.Text = "Payment Reports";
            this.buttonpaymentReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonpaymentReport.UseVisualStyleBackColor = false;
            this.buttonpaymentReport.Visible = false;
            this.buttonpaymentReport.Click += new System.EventHandler(this.buttonpaymentReport_Click);
            // 
            // FormMain0
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.panelSub);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.labelbut2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormMain0";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Activated += new System.EventHandler(this.FormMain0_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain0_FormClosing);
            this.Load += new System.EventHandler(this.FormMain0_Load);
            this.panelButtons.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelbut2;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button buttonKohaReport;
        private System.Windows.Forms.Button buttonRenewal;
        private System.Windows.Forms.Button buttonTagging;
        private System.Windows.Forms.Button buttonBookInfo;
        private System.Windows.Forms.Button buttonLibraryAccounts;
        private System.Windows.Forms.Button buttonReturn;
        private System.Windows.Forms.Button buttonIssue;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelLogOut;
        private System.Windows.Forms.Label labelMininmize;
        private System.Windows.Forms.Label labelClose;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelCollNameDp;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label labelLogInName;
        private System.Windows.Forms.Panel panelSub;
        private System.Windows.Forms.Button buttonSession;
        private System.Windows.Forms.Button buttonCatalog;
        private System.Windows.Forms.Button buttonpaymentReport;
        private System.Windows.Forms.Button buttonSettings;
    }
}