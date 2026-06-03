namespace _2CQR
{
    partial class FormBioEnroll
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBioEnroll));
            this.labelClose = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxBioUserId = new System.Windows.Forms.TextBox();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.labelSts = new System.Windows.Forms.Label();
            this.textBoxBioName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelClose
            // 
            this.labelClose.BackColor = System.Drawing.Color.Transparent;
            this.labelClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose.ForeColor = System.Drawing.Color.Transparent;
            this.labelClose.Image = ((System.Drawing.Image)(resources.GetObject("labelClose.Image")));
            this.labelClose.Location = new System.Drawing.Point(964, 0);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(41, 36);
            this.labelClose.TabIndex = 14;
            this.labelClose.Text = "      ";
            this.labelClose.Click += new System.EventHandler(this.labelClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(293, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 39);
            this.label1.TabIndex = 15;
            this.label1.Text = "Please Place Your Thumb";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(293, 183);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(476, 39);
            this.label2.TabIndex = 16;
            this.label2.Text = "Enter User ID(Demo 1- 10): ";
            // 
            // textBoxBioUserId
            // 
            this.textBoxBioUserId.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBioUserId.Location = new System.Drawing.Point(300, 241);
            this.textBoxBioUserId.Name = "textBoxBioUserId";
            this.textBoxBioUserId.Size = new System.Drawing.Size(371, 47);
            this.textBoxBioUserId.TabIndex = 17;
            this.textBoxBioUserId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxBioUserId_KeyDown);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRefresh.Location = new System.Drawing.Point(400, 493);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(164, 50);
            this.buttonRefresh.TabIndex = 19;
            this.buttonRefresh.Text = "Refresh";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // labelSts
            // 
            this.labelSts.AutoSize = true;
            this.labelSts.BackColor = System.Drawing.Color.Transparent;
            this.labelSts.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSts.Location = new System.Drawing.Point(293, 636);
            this.labelSts.Name = "labelSts";
            this.labelSts.Size = new System.Drawing.Size(0, 39);
            this.labelSts.TabIndex = 20;
            // 
            // textBoxBioName
            // 
            this.textBoxBioName.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBioName.Location = new System.Drawing.Point(300, 381);
            this.textBoxBioName.Name = "textBoxBioName";
            this.textBoxBioName.Size = new System.Drawing.Size(371, 47);
            this.textBoxBioName.TabIndex = 22;
            this.textBoxBioName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxBioName_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(293, 320);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(233, 39);
            this.label3.TabIndex = 21;
            this.label3.Text = "Enter Name: ";
            // 
            // FormBioEnroll
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.textBoxBioName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelSts);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.textBoxBioUserId);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelClose);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormBioEnroll";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FormBioEnroll";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormBioEnroll_FormClosing);
            this.Load += new System.EventHandler(this.FormBioEnroll_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxBioUserId;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label labelSts;
        private System.Windows.Forms.TextBox textBoxBioName;
        private System.Windows.Forms.Label label3;
    }
}