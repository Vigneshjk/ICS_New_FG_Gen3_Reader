namespace _2CQR
{
    partial class FormPrint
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrint));
            this.panelWiForm1 = new System.Windows.Forms.Panel();
            this.axWindowsMediaPlayerForm1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.labelPrintMessage = new System.Windows.Forms.Label();
            this.labelTmrLeft = new System.Windows.Forms.Label();
            this.buttonBack = new System.Windows.Forms.Button();
            this.panelWiForm1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayerForm1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelWiForm1
            // 
            this.panelWiForm1.AutoSize = true;
            this.panelWiForm1.BackColor = System.Drawing.Color.Transparent;
            this.panelWiForm1.Controls.Add(this.axWindowsMediaPlayerForm1);
            this.panelWiForm1.Enabled = false;
            this.panelWiForm1.Location = new System.Drawing.Point(103, 240);
            this.panelWiForm1.Name = "panelWiForm1";
            this.panelWiForm1.Size = new System.Drawing.Size(422, 317);
            this.panelWiForm1.TabIndex = 4;
            // 
            // axWindowsMediaPlayerForm1
            // 
            this.axWindowsMediaPlayerForm1.Enabled = true;
            this.axWindowsMediaPlayerForm1.Location = new System.Drawing.Point(3, 2);
            this.axWindowsMediaPlayerForm1.Name = "axWindowsMediaPlayerForm1";
            this.axWindowsMediaPlayerForm1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayerForm1.OcxState")));
            this.axWindowsMediaPlayerForm1.Size = new System.Drawing.Size(416, 312);
            this.axWindowsMediaPlayerForm1.TabIndex = 35;
            // 
            // labelPrintMessage
            // 
            this.labelPrintMessage.AutoSize = true;
            this.labelPrintMessage.BackColor = System.Drawing.Color.Transparent;
            this.labelPrintMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPrintMessage.Location = new System.Drawing.Point(587, 367);
            this.labelPrintMessage.Name = "labelPrintMessage";
            this.labelPrintMessage.Size = new System.Drawing.Size(305, 31);
            this.labelPrintMessage.TabIndex = 5;
            this.labelPrintMessage.Text = "Please take your receipt";
            // 
            // labelTmrLeft
            // 
            this.labelTmrLeft.BackColor = System.Drawing.Color.Transparent;
            this.labelTmrLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTmrLeft.Location = new System.Drawing.Point(806, 32);
            this.labelTmrLeft.Name = "labelTmrLeft";
            this.labelTmrLeft.Size = new System.Drawing.Size(206, 39);
            this.labelTmrLeft.TabIndex = 42;
            this.labelTmrLeft.Text = "100 Seconds left";
            this.labelTmrLeft.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // buttonBack
            // 
            this.buttonBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.Location = new System.Drawing.Point(932, 698);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(80, 58);
            this.buttonBack.TabIndex = 43;
            this.buttonBack.Text = "Back";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Visible = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click_1);
            // 
            // FormPrint
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.labelTmrLeft);
            this.Controls.Add(this.labelPrintMessage);
            this.Controls.Add(this.panelWiForm1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormPrint";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FormPrint";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormPrint_Load);
            this.panelWiForm1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayerForm1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelWiForm1;
        private System.Windows.Forms.Label labelPrintMessage;
        private System.Windows.Forms.Label labelTmrLeft;
        private System.Windows.Forms.Button buttonBack;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayerForm1;
    }
}