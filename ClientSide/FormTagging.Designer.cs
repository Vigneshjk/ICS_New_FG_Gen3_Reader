namespace _2CQR
{
    partial class FormTagging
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
            this.buttonBack = new System.Windows.Forms.Button();
            this.pictureBoxSound = new System.Windows.Forms.PictureBox();
            this.groupBoxPIIA = new System.Windows.Forms.GroupBox();
            this.richTextBoxAccNo = new System.Windows.Forms.RichTextBox();
            this.labelTagVerification = new System.Windows.Forms.Label();
            this.labelTagStatusTitle = new System.Windows.Forms.Label();
            this.buttonClear = new System.Windows.Forms.Button();
            this.labelTagStatus = new System.Windows.Forms.Label();
            this.labelPiecesToWrite = new System.Windows.Forms.Label();
            this.labelLibraryModel = new System.Windows.Forms.Label();
            this.labelTitleLibraryModel = new System.Windows.Forms.Label();
            this.comboBoxPiecesToWrite = new System.Windows.Forms.ComboBox();
            this.richTextBoxLastItemItinerary = new System.Windows.Forms.RichTextBox();
            this.buttonTagReport = new System.Windows.Forms.Button();
            this.buttonTagBook = new System.Windows.Forms.Button();
            this.buttonTagCard = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSound)).BeginInit();
            this.groupBoxPIIA.SuspendLayout();
            this.SuspendLayout();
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
            // pictureBoxSound
            // 
            this.pictureBoxSound.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.pictureBoxSound.BackColor = System.Drawing.Color.Bisque;
            this.pictureBoxSound.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBoxSound.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxSound.Location = new System.Drawing.Point(22, 44);
            this.pictureBoxSound.Name = "pictureBoxSound";
            this.pictureBoxSound.Size = new System.Drawing.Size(748, 244);
            this.pictureBoxSound.TabIndex = 26;
            this.pictureBoxSound.TabStop = false;
            // 
            // groupBoxPIIA
            // 
            this.groupBoxPIIA.Controls.Add(this.richTextBoxAccNo);
            this.groupBoxPIIA.Controls.Add(this.labelTagVerification);
            this.groupBoxPIIA.Controls.Add(this.labelTagStatusTitle);
            this.groupBoxPIIA.Controls.Add(this.buttonClear);
            this.groupBoxPIIA.Controls.Add(this.labelTagStatus);
            this.groupBoxPIIA.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxPIIA.Location = new System.Drawing.Point(39, 65);
            this.groupBoxPIIA.Name = "groupBoxPIIA";
            this.groupBoxPIIA.Size = new System.Drawing.Size(714, 200);
            this.groupBoxPIIA.TabIndex = 27;
            this.groupBoxPIIA.TabStop = false;
            this.groupBoxPIIA.Text = "Barcode / Accession Number";
            // 
            // richTextBoxAccNo
            // 
            this.richTextBoxAccNo.Cursor = System.Windows.Forms.Cursors.Default;
            this.richTextBoxAccNo.Font = new System.Drawing.Font("Times New Roman", 50.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxAccNo.Location = new System.Drawing.Point(16, 44);
            this.richTextBoxAccNo.Name = "richTextBoxAccNo";
            this.richTextBoxAccNo.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.richTextBoxAccNo.Size = new System.Drawing.Size(681, 81);
            this.richTextBoxAccNo.TabIndex = 11;
            this.richTextBoxAccNo.Text = " Add 1 Item";
            this.richTextBoxAccNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.richTextBoxAccNo_KeyDown);
            // 
            // labelTagVerification
            // 
            this.labelTagVerification.AutoSize = true;
            this.labelTagVerification.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTagVerification.Location = new System.Drawing.Point(519, 6);
            this.labelTagVerification.Name = "labelTagVerification";
            this.labelTagVerification.Size = new System.Drawing.Size(0, 31);
            this.labelTagVerification.TabIndex = 7;
            // 
            // labelTagStatusTitle
            // 
            this.labelTagStatusTitle.AutoSize = true;
            this.labelTagStatusTitle.Location = new System.Drawing.Point(11, 148);
            this.labelTagStatusTitle.Name = "labelTagStatusTitle";
            this.labelTagStatusTitle.Size = new System.Drawing.Size(186, 31);
            this.labelTagStatusTitle.TabIndex = 10;
            this.labelTagStatusTitle.Text = "Tag(s) Status:";
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(620, 144);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(77, 33);
            this.buttonClear.TabIndex = 8;
            this.buttonClear.Text = "Clear";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // labelTagStatus
            // 
            this.labelTagStatus.AutoSize = true;
            this.labelTagStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTagStatus.Location = new System.Drawing.Point(156, 148);
            this.labelTagStatus.Name = "labelTagStatus";
            this.labelTagStatus.Size = new System.Drawing.Size(103, 31);
            this.labelTagStatus.TabIndex = 6;
            this.labelTagStatus.Text = "No Tag";
            // 
            // labelPiecesToWrite
            // 
            this.labelPiecesToWrite.AutoSize = true;
            this.labelPiecesToWrite.BackColor = System.Drawing.Color.Transparent;
            this.labelPiecesToWrite.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPiecesToWrite.Location = new System.Drawing.Point(356, 301);
            this.labelPiecesToWrite.Name = "labelPiecesToWrite";
            this.labelPiecesToWrite.Size = new System.Drawing.Size(130, 31);
            this.labelPiecesToWrite.TabIndex = 29;
            this.labelPiecesToWrite.Text = "# pieces :";
            // 
            // labelLibraryModel
            // 
            this.labelLibraryModel.BackColor = System.Drawing.Color.Transparent;
            this.labelLibraryModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLibraryModel.Location = new System.Drawing.Point(142, 301);
            this.labelLibraryModel.Name = "labelLibraryModel";
            this.labelLibraryModel.Size = new System.Drawing.Size(217, 25);
            this.labelLibraryModel.TabIndex = 28;
            this.labelLibraryModel.Text = "Default";
            // 
            // labelTitleLibraryModel
            // 
            this.labelTitleLibraryModel.AutoSize = true;
            this.labelTitleLibraryModel.BackColor = System.Drawing.Color.Transparent;
            this.labelTitleLibraryModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitleLibraryModel.Location = new System.Drawing.Point(17, 301);
            this.labelTitleLibraryModel.Name = "labelTitleLibraryModel";
            this.labelTitleLibraryModel.Size = new System.Drawing.Size(167, 31);
            this.labelTitleLibraryModel.TabIndex = 31;
            this.labelTitleLibraryModel.Text = "DataModel : ";
            // 
            // comboBoxPiecesToWrite
            // 
            this.comboBoxPiecesToWrite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPiecesToWrite.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxPiecesToWrite.FormattingEnabled = true;
            this.comboBoxPiecesToWrite.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9"});
            this.comboBoxPiecesToWrite.Location = new System.Drawing.Point(467, 298);
            this.comboBoxPiecesToWrite.Name = "comboBoxPiecesToWrite";
            this.comboBoxPiecesToWrite.Size = new System.Drawing.Size(41, 38);
            this.comboBoxPiecesToWrite.TabIndex = 30;
            this.comboBoxPiecesToWrite.SelectedIndexChanged += new System.EventHandler(this.comboBoxPiecesToWrite_SelectedIndexChanged);
            // 
            // richTextBoxLastItemItinerary
            // 
            this.richTextBoxLastItemItinerary.Cursor = System.Windows.Forms.Cursors.Default;
            this.richTextBoxLastItemItinerary.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxLastItemItinerary.Location = new System.Drawing.Point(22, 337);
            this.richTextBoxLastItemItinerary.Name = "richTextBoxLastItemItinerary";
            this.richTextBoxLastItemItinerary.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richTextBoxLastItemItinerary.Size = new System.Drawing.Size(748, 301);
            this.richTextBoxLastItemItinerary.TabIndex = 32;
            this.richTextBoxLastItemItinerary.Text = "";
            this.richTextBoxLastItemItinerary.TextChanged += new System.EventHandler(this.richTextBoxLastItemItinerary_TextChanged);
            // 
            // buttonTagReport
            // 
            this.buttonTagReport.BackColor = System.Drawing.Color.Transparent;
            this.buttonTagReport.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTagReport.Location = new System.Drawing.Point(657, 4);
            this.buttonTagReport.Name = "buttonTagReport";
            this.buttonTagReport.Size = new System.Drawing.Size(113, 34);
            this.buttonTagReport.TabIndex = 33;
            this.buttonTagReport.Text = "Tag Report";
            this.buttonTagReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonTagReport.UseVisualStyleBackColor = false;
            this.buttonTagReport.Click += new System.EventHandler(this.buttonTagReport_Click);
            // 
            // buttonTagBook
            // 
            this.buttonTagBook.BackColor = System.Drawing.Color.Transparent;
            this.buttonTagBook.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTagBook.Location = new System.Drawing.Point(538, 4);
            this.buttonTagBook.Name = "buttonTagBook";
            this.buttonTagBook.Size = new System.Drawing.Size(113, 34);
            this.buttonTagBook.TabIndex = 34;
            this.buttonTagBook.Text = "Book";
            this.buttonTagBook.UseVisualStyleBackColor = false;
            this.buttonTagBook.Visible = false;
            this.buttonTagBook.Click += new System.EventHandler(this.buttonTagBook_Click);
            // 
            // buttonTagCard
            // 
            this.buttonTagCard.BackColor = System.Drawing.Color.Transparent;
            this.buttonTagCard.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTagCard.Location = new System.Drawing.Point(419, 4);
            this.buttonTagCard.Name = "buttonTagCard";
            this.buttonTagCard.Size = new System.Drawing.Size(113, 34);
            this.buttonTagCard.TabIndex = 35;
            this.buttonTagCard.Text = "Card";
            this.buttonTagCard.UseVisualStyleBackColor = false;
            this.buttonTagCard.Visible = false;
            this.buttonTagCard.Click += new System.EventHandler(this.buttonTagCard_Click);
            // 
            // FormTagging
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(792, 650);
            this.Controls.Add(this.buttonTagCard);
            this.Controls.Add(this.buttonTagBook);
            this.Controls.Add(this.buttonTagReport);
            this.Controls.Add(this.richTextBoxLastItemItinerary);
            this.Controls.Add(this.labelPiecesToWrite);
            this.Controls.Add(this.labelLibraryModel);
            this.Controls.Add(this.labelTitleLibraryModel);
            this.Controls.Add(this.comboBoxPiecesToWrite);
            this.Controls.Add(this.groupBoxPIIA);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.pictureBoxSound);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormTagging";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSound)).EndInit();
            this.groupBoxPIIA.ResumeLayout(false);
            this.groupBoxPIIA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.PictureBox pictureBoxSound;
        private System.Windows.Forms.GroupBox groupBoxPIIA;
        private System.Windows.Forms.RichTextBox richTextBoxAccNo;
        private System.Windows.Forms.Label labelTagVerification;
        private System.Windows.Forms.Label labelTagStatusTitle;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Label labelTagStatus;
        private System.Windows.Forms.Label labelPiecesToWrite;
        private System.Windows.Forms.Label labelLibraryModel;
        private System.Windows.Forms.Label labelTitleLibraryModel;
        private System.Windows.Forms.ComboBox comboBoxPiecesToWrite;
        private System.Windows.Forms.RichTextBox richTextBoxLastItemItinerary;
        private System.Windows.Forms.Button buttonTagReport;
        private System.Windows.Forms.Button buttonTagBook;
        private System.Windows.Forms.Button buttonTagCard;
    }
}