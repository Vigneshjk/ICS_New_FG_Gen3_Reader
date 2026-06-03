
namespace _2CQR
{
    partial class FormPolicy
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
            this.labelpolicyheader2 = new System.Windows.Forms.Label();
            this.comboBoxPolicyTypes = new System.Windows.Forms.ComboBox();
            this.panelpolicy = new System.Windows.Forms.Panel();
            this.buttonPolicySelect = new System.Windows.Forms.Button();
            this.panelPolicyConfirmation = new System.Windows.Forms.Panel();
            this.buttonPolicySelectNo = new System.Windows.Forms.Button();
            this.buttonPolicySelectYes = new System.Windows.Forms.Button();
            this.labelPolicyConfirmation = new System.Windows.Forms.Label();
            this.panelpolicy.SuspendLayout();
            this.panelPolicyConfirmation.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelpolicyheader2
            // 
            this.labelpolicyheader2.AutoSize = true;
            this.labelpolicyheader2.BackColor = System.Drawing.Color.Transparent;
            this.labelpolicyheader2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelpolicyheader2.Location = new System.Drawing.Point(289, 95);
            this.labelpolicyheader2.Name = "labelpolicyheader2";
            this.labelpolicyheader2.Size = new System.Drawing.Size(476, 36);
            this.labelpolicyheader2.TabIndex = 1;
            this.labelpolicyheader2.Text = "Please select the required policy";
            // 
            // comboBoxPolicyTypes
            // 
            this.comboBoxPolicyTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPolicyTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxPolicyTypes.FormattingEnabled = true;
            this.comboBoxPolicyTypes.Location = new System.Drawing.Point(314, 159);
            this.comboBoxPolicyTypes.Name = "comboBoxPolicyTypes";
            this.comboBoxPolicyTypes.Size = new System.Drawing.Size(277, 33);
            this.comboBoxPolicyTypes.TabIndex = 2;
            // 
            // panelpolicy
            // 
            this.panelpolicy.BackColor = System.Drawing.Color.Transparent;
            this.panelpolicy.Controls.Add(this.buttonPolicySelect);
            this.panelpolicy.Controls.Add(this.labelpolicyheader2);
            this.panelpolicy.Controls.Add(this.comboBoxPolicyTypes);
            this.panelpolicy.Location = new System.Drawing.Point(49, 40);
            this.panelpolicy.Name = "panelpolicy";
            this.panelpolicy.Size = new System.Drawing.Size(670, 255);
            this.panelpolicy.TabIndex = 3;
            // 
            // buttonPolicySelect
            // 
            this.buttonPolicySelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPolicySelect.Location = new System.Drawing.Point(567, 209);
            this.buttonPolicySelect.Name = "buttonPolicySelect";
            this.buttonPolicySelect.Size = new System.Drawing.Size(91, 43);
            this.buttonPolicySelect.TabIndex = 3;
            this.buttonPolicySelect.Text = "Select";
            this.buttonPolicySelect.UseVisualStyleBackColor = true;
            this.buttonPolicySelect.Click += new System.EventHandler(this.buttonPolicySelect_Click);
            // 
            // panelPolicyConfirmation
            // 
            this.panelPolicyConfirmation.BackColor = System.Drawing.Color.Transparent;
            this.panelPolicyConfirmation.Controls.Add(this.buttonPolicySelectNo);
            this.panelPolicyConfirmation.Controls.Add(this.buttonPolicySelectYes);
            this.panelPolicyConfirmation.Controls.Add(this.labelPolicyConfirmation);
            this.panelPolicyConfirmation.Location = new System.Drawing.Point(121, 319);
            this.panelPolicyConfirmation.Name = "panelPolicyConfirmation";
            this.panelPolicyConfirmation.Size = new System.Drawing.Size(724, 221);
            this.panelPolicyConfirmation.TabIndex = 45;
            this.panelPolicyConfirmation.Visible = false;
            // 
            // buttonPolicySelectNo
            // 
            this.buttonPolicySelectNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPolicySelectNo.Location = new System.Drawing.Point(430, 107);
            this.buttonPolicySelectNo.Name = "buttonPolicySelectNo";
            this.buttonPolicySelectNo.Size = new System.Drawing.Size(133, 51);
            this.buttonPolicySelectNo.TabIndex = 2;
            this.buttonPolicySelectNo.Text = "No";
            this.buttonPolicySelectNo.UseVisualStyleBackColor = true;
            this.buttonPolicySelectNo.Click += new System.EventHandler(this.buttonPolicySelectNo_Click);
            // 
            // buttonPolicySelectYes
            // 
            this.buttonPolicySelectYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPolicySelectYes.Location = new System.Drawing.Point(215, 107);
            this.buttonPolicySelectYes.Name = "buttonPolicySelectYes";
            this.buttonPolicySelectYes.Size = new System.Drawing.Size(128, 51);
            this.buttonPolicySelectYes.TabIndex = 1;
            this.buttonPolicySelectYes.Text = "Yes";
            this.buttonPolicySelectYes.UseVisualStyleBackColor = true;
            this.buttonPolicySelectYes.Click += new System.EventHandler(this.buttonPolicySelectYes_Click);
            // 
            // labelPolicyConfirmation
            // 
            this.labelPolicyConfirmation.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPolicyConfirmation.Location = new System.Drawing.Point(31, 41);
            this.labelPolicyConfirmation.Name = "labelPolicyConfirmation";
            this.labelPolicyConfirmation.Size = new System.Drawing.Size(718, 52);
            this.labelPolicyConfirmation.TabIndex = 0;
            this.labelPolicyConfirmation.Text = "Are you sure you want to select this policy?";
            this.labelPolicyConfirmation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormPolicy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(774, 603);
            this.Controls.Add(this.panelPolicyConfirmation);
            this.Controls.Add(this.panelpolicy);
            this.Name = "FormPolicy";
            this.Text = "FormPolicy";
            this.panelpolicy.ResumeLayout(false);
            this.panelpolicy.PerformLayout();
            this.panelPolicyConfirmation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelpolicyheader2;
        private System.Windows.Forms.ComboBox comboBoxPolicyTypes;
        private System.Windows.Forms.Panel panelpolicy;
        private System.Windows.Forms.Panel panelPolicyConfirmation;
        private System.Windows.Forms.Button buttonPolicySelectNo;
        private System.Windows.Forms.Button buttonPolicySelectYes;
        private System.Windows.Forms.Label labelPolicyConfirmation;
        private System.Windows.Forms.Button buttonPolicySelect;
    }
}