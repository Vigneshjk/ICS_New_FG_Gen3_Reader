namespace _2CQR
{
    partial class FormMain1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain1));
            this.textBoxStudentID = new System.Windows.Forms.TextBox();
            this.labelStudentID = new System.Windows.Forms.Label();
            this.labelStudentPin = new System.Windows.Forms.Label();
            this.textBoxStudentPin = new System.Windows.Forms.TextBox();
            this.buttonBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxStudentID
            // 
            this.textBoxStudentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxStudentID.Location = new System.Drawing.Point(229, 270);
            this.textBoxStudentID.Name = "textBoxStudentID";
            this.textBoxStudentID.Size = new System.Drawing.Size(309, 46);
            this.textBoxStudentID.TabIndex = 0;
            this.textBoxStudentID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxStudentID_KeyDown);
            // 
            // labelStudentID
            // 
            this.labelStudentID.AutoSize = true;
            this.labelStudentID.BackColor = System.Drawing.Color.Transparent;
            this.labelStudentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStudentID.Location = new System.Drawing.Point(223, 216);
            this.labelStudentID.Name = "labelStudentID";
            this.labelStudentID.Size = new System.Drawing.Size(251, 39);
            this.labelStudentID.TabIndex = 1;
            this.labelStudentID.Text = "Enter Patron ID";
            // 
            // labelStudentPin
            // 
            this.labelStudentPin.AutoSize = true;
            this.labelStudentPin.BackColor = System.Drawing.Color.Transparent;
            this.labelStudentPin.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStudentPin.Location = new System.Drawing.Point(223, 353);
            this.labelStudentPin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelStudentPin.Name = "labelStudentPin";
            this.labelStudentPin.Size = new System.Drawing.Size(266, 39);
            this.labelStudentPin.TabIndex = 4;
            this.labelStudentPin.Text = "Enter Patron Pin";
            this.labelStudentPin.Visible = false;
            // 
            // textBoxStudentPin
            // 
            this.textBoxStudentPin.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxStudentPin.Location = new System.Drawing.Point(229, 412);
            this.textBoxStudentPin.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textBoxStudentPin.Name = "textBoxStudentPin";
            this.textBoxStudentPin.PasswordChar = '*';
            this.textBoxStudentPin.Size = new System.Drawing.Size(309, 46);
            this.textBoxStudentPin.TabIndex = 5;
            this.textBoxStudentPin.Visible = false;
            this.textBoxStudentPin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxStudentPin_KeyDown);
            // 
            // buttonBack
            // 
            this.buttonBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.Location = new System.Drawing.Point(935, 691);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(80, 58);
            this.buttonBack.TabIndex = 2;
            this.buttonBack.Text = "Back";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Visible = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // FormMain1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(792, 650);
            this.Controls.Add(this.textBoxStudentPin);
            this.Controls.Add(this.labelStudentPin);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.labelStudentID);
            this.Controls.Add(this.textBoxStudentID);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormMain1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxStudentID;
        private System.Windows.Forms.Label labelStudentID;
        private System.Windows.Forms.Label labelStudentPin;
        private System.Windows.Forms.TextBox textBoxStudentPin;
        private System.Windows.Forms.Button buttonBack;
    }
}