namespace _2CQR
{
    partial class FormMainR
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.label47 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBoxAttributeKoha = new System.Windows.Forms.ComboBox();
            this.dataGridViewKohaDataBase = new System.Windows.Forms.DataGridView();
            this.label57 = new System.Windows.Forms.Label();
            this.labelCountKoha = new System.Windows.Forms.Label();
            this.buttonExportKoha = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.buttonGo = new System.Windows.Forms.Button();
            this.buttonExportExcel = new System.Windows.Forms.Button();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKohaDataBase)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.Transparent;
            this.groupBox5.Controls.Add(this.dateTimePickerTo);
            this.groupBox5.Controls.Add(this.dateTimePickerFrom);
            this.groupBox5.Controls.Add(this.label47);
            this.groupBox5.Controls.Add(this.label46);
            this.groupBox5.Controls.Add(this.textBox2);
            this.groupBox5.Controls.Add(this.textBox1);
            this.groupBox5.Controls.Add(this.comboBoxAttributeKoha);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(22, 33);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(627, 93);
            this.groupBox5.TabIndex = 57;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Specific Statistics";
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.CustomFormat = "yyyy-MM-dd";
            this.dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerTo.Location = new System.Drawing.Point(299, 48);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(122, 26);
            this.dateTimePickerTo.TabIndex = 37;
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.CustomFormat = "yyyy-MM-dd";
            this.dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerFrom.Location = new System.Drawing.Point(299, 16);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(122, 26);
            this.dateTimePickerFrom.TabIndex = 36;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(249, 50);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(27, 20);
            this.label47.TabIndex = 35;
            this.label47.Text = "To";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(247, 16);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(46, 20);
            this.label46.TabIndex = 34;
            this.label46.Text = "From";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(441, 50);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(173, 26);
            this.textBox2.TabIndex = 2;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(441, 16);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(173, 26);
            this.textBox1.TabIndex = 1;
            // 
            // comboBoxAttributeKoha
            // 
            this.comboBoxAttributeKoha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAttributeKoha.FormattingEnabled = true;
            this.comboBoxAttributeKoha.Location = new System.Drawing.Point(28, 37);
            this.comboBoxAttributeKoha.Name = "comboBoxAttributeKoha";
            this.comboBoxAttributeKoha.Size = new System.Drawing.Size(203, 28);
            this.comboBoxAttributeKoha.TabIndex = 0;
            this.comboBoxAttributeKoha.SelectedIndexChanged += new System.EventHandler(this.comboBoxAttributeKoha_SelectedIndexChanged);
            // 
            // dataGridViewKohaDataBase
            // 
            this.dataGridViewKohaDataBase.AllowUserToAddRows = false;
            this.dataGridViewKohaDataBase.AllowUserToDeleteRows = false;
            this.dataGridViewKohaDataBase.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewKohaDataBase.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dataGridViewKohaDataBase.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewKohaDataBase.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.DarkRed;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewKohaDataBase.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewKohaDataBase.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewKohaDataBase.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewKohaDataBase.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridViewKohaDataBase.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewKohaDataBase.Location = new System.Drawing.Point(22, 163);
            this.dataGridViewKohaDataBase.Name = "dataGridViewKohaDataBase";
            this.dataGridViewKohaDataBase.ReadOnly = true;
            this.dataGridViewKohaDataBase.Size = new System.Drawing.Size(751, 466);
            this.dataGridViewKohaDataBase.TabIndex = 58;
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.BackColor = System.Drawing.Color.Transparent;
            this.label57.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label57.Location = new System.Drawing.Point(18, 140);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(77, 20);
            this.label57.TabIndex = 59;
            this.label57.Text = " Count : ";
            // 
            // labelCountKoha
            // 
            this.labelCountKoha.AutoSize = true;
            this.labelCountKoha.BackColor = System.Drawing.Color.Transparent;
            this.labelCountKoha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCountKoha.Location = new System.Drawing.Point(87, 140);
            this.labelCountKoha.Name = "labelCountKoha";
            this.labelCountKoha.Size = new System.Drawing.Size(19, 20);
            this.labelCountKoha.TabIndex = 60;
            this.labelCountKoha.Text = "0";
            // 
            // buttonExportKoha
            // 
            this.buttonExportKoha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportKoha.Location = new System.Drawing.Point(655, 83);
            this.buttonExportKoha.Name = "buttonExportKoha";
            this.buttonExportKoha.Size = new System.Drawing.Size(59, 47);
            this.buttonExportKoha.TabIndex = 61;
            this.buttonExportKoha.Text = "PDF";
            this.buttonExportKoha.UseVisualStyleBackColor = true;
            this.buttonExportKoha.Click += new System.EventHandler(this.buttonExportKoha_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.FileName = "l";
            // 
            // buttonGo
            // 
            this.buttonGo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGo.Location = new System.Drawing.Point(655, 30);
            this.buttonGo.Name = "buttonGo";
            this.buttonGo.Size = new System.Drawing.Size(125, 47);
            this.buttonGo.TabIndex = 62;
            this.buttonGo.Text = "Go";
            this.buttonGo.UseVisualStyleBackColor = true;
            this.buttonGo.Click += new System.EventHandler(this.buttonGo_Click);
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportExcel.Location = new System.Drawing.Point(721, 83);
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(59, 47);
            this.buttonExportExcel.TabIndex = 63;
            this.buttonExportExcel.Text = "Excel";
            this.buttonExportExcel.UseVisualStyleBackColor = true;
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // FormMainR
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(792, 650);
            this.Controls.Add(this.buttonGo);
            this.Controls.Add(this.buttonExportExcel);
            this.Controls.Add(this.buttonExportKoha);
            this.Controls.Add(this.labelCountKoha);
            this.Controls.Add(this.dataGridViewKohaDataBase);
            this.Controls.Add(this.label57);
            this.Controls.Add(this.groupBox5);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormMainR";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMainR_FormClosing);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKohaDataBase)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView dataGridViewKohaDataBase;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.Label labelCountKoha;
        private System.Windows.Forms.Button buttonExportKoha;
        private System.Windows.Forms.ComboBox comboBoxAttributeKoha;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Button buttonGo;
        private System.Windows.Forms.Button buttonExportExcel;
    }
}