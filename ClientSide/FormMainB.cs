using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Printing;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Media;

namespace _2CQR
{
    public partial class FormMainB : Form
    {
        #region Declaration 

        // Timer and dependencies used in the form
        private System.Windows.Forms.Timer inputTmr = new System.Windows.Forms.Timer();
        private bool isUserTyping = false;
        string lastScannedID = "";
        #endregion


        List<string> columnValueLabelNames = new List<string>();
        List<string> columnNameLabelNames = new List<string>();
        Panel panel = new Panel();

        // Field Constructor
        public FormMainB()
        {
            // Initialize Component
            InitializeComponent();
            DoItFirst();
        }

        // Do this functionality first        
        public void DoItFirst()
        {
            bool isBookDetailsDefault = (DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery] == "-");
            Controls.Add(panel);
            panel.AutoScroll = true;
            panel.Size = new Size(807, 580);
            panel.BackColor = Color.Transparent;
            int x = 150;
            int y = 120;
            int labelMargin = 100;

            string[] data;
            if (isBookDetailsDefault)
            {
              string[] DetItemInfoName = DC.dAHolder[(int)DC.dAName.RichDefaultBookDetails].Split(';');
                for (int i = 0; i < DetItemInfoName.Length; i++)
                {
                    DetItemInfoName[i] = DetItemInfoName[i].Replace(Environment.NewLine, "").Replace("\n", "");
                }
                string[] indexes = new string[DetItemInfoName.Length / 2];
                string[] labels = new string[DetItemInfoName.Length / 2];

                for (int i = 0, j = 0; i < DetItemInfoName.Length; i += 2, j++)
                {
                    indexes[j] = DetItemInfoName[i];
                    labels[j] = DetItemInfoName[i + 1];
                }

                data = labels;
            }
            else
            {
                string[] DetItemInfo = DC.dAHolder[(int)DC.dAName.RichTBBookDetails].Split(',');
                for (int i = 0; i < DetItemInfo.Length; i++)
                {
                    DetItemInfo[i] = DetItemInfo[i].Replace(Environment.NewLine, "").Replace("\n", "");
                }
                data = DetItemInfo;
                DC.DetItemInfo = DetItemInfo;
            }

            foreach (string columnName in data)
            {
                // Create and position label for name
                Label columnNameLabel = new Label();
                columnNameLabel.Location = new Point(x, y);
                columnNameLabel.Text = columnName;
                columnNameLabel.AutoSize = true;
                columnNameLabel.Font = new Font(columnNameLabel.Font.FontFamily, 14);
                columnNameLabel.BackColor = Color.Transparent;

                Label columnValueLabel = new Label();
                columnValueLabel.Name = "label" + columnName + "Value";
                columnValueLabel.Text = "-";
                columnValueLabel.Location = new Point(x + columnNameLabel.Width + labelMargin, y);
                columnValueLabel.Height = columnNameLabel.Height;
                y += columnNameLabel.Height + 15;
                columnValueLabel.AutoSize = false;
                columnValueLabel.Font = new Font(columnValueLabel.Font.FontFamily, 14);
                columnValueLabel.BackColor = Color.Transparent;
                columnValueLabel.ForeColor = Color.DarkRed;

                columnValueLabelNames.Add(columnValueLabel.Name); // Store the label name in the list

                panel.Controls.Add(columnNameLabel);
                panel.Controls.Add(columnValueLabel);
            }

            this.WindowState = FormWindowState.Maximized;
            ImagesLoading();

            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }

            
            InitTimers();
        }



        public void InitTimers()
        {
            inputTmr.Interval = 200;
            inputTmr.Tick += InputTmr_Tick;
            inputTmr.Start();
        }

        //private void InputTmr_Tick(object sender, EventArgs e)
        //{
        //    //inputTmr.Stop();
        //    //if (new ReaderL1().getBookDetailsScan())
        //    //{
        //    //    this.textBoxBookID.Text = DC.ItemId;
        //    //    SendKeys.Send("{ENTER}");
        //    //}
        //    inputTmr.Stop();
        //    if (new ReaderL1().getBookDetailsScan())
        //    {
        //        this.textBoxBookID.Text = DC.ItemId;
        //        SendKeys.Send("{ENTER}");
        //    }

        //    UpdateDetailValues();

        //    // Start the timer
        //    inputTmr.Start();
        //}

        //new
        private void InputTmr_Tick(object sender, EventArgs e)
        {
            try
            {

                inputTmr.Stop();  // Optionally stop the timer while processing

                if (isUserTyping)
                {
                    inputTmr.Start();
                    return;
                }
                string scannedID = "";

                DC.ItemId = "";
                // Retrieve book details
                if (new ReaderL1().getBookDetailsScan())
                {
                    // Check if the value is null or empty
                    if (!string.IsNullOrEmpty(DC.ItemId))
                    {
                        scannedID = DC.ItemId;
                    }
                }
                if (!string.IsNullOrEmpty(scannedID))
                {

                    textBoxBookID.Text = scannedID;
                    DC.ItemId = scannedID;
                    UpdateDetailValues();
                    lastScannedID = scannedID;

                }
                else
                {
                    if (!string.IsNullOrEmpty(lastScannedID))
                    {
                        lastScannedID = "";
                        textBoxBookID.Text = "";
                        DC.ItemId = "";
                        ClearDetailValues();
                    }
                }
                inputTmr.Start();  // Restart the timer for the next tick

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11002:" + e.ToString());
            }
        }


        //old
        //private void InputTmr_Tick(object sender, EventArgs e)
        //{
        //    inputTmr.Stop();
        //    if (new ReaderL1().getBookDetailsScan())
        //    {
        //        this.textBoxBookID.Text = DC.ItemId;
        //        SendKeys.Send("{ENTER}");
        //    }
        //}

        // Set the font,text and color of button
        public void ButtonFont()
        {
            try
            {
                //    DC.setFontTextColor(DC.dpLang,this.labelStudentID, (int)dpH.dpE.dpLab1PPC);
                //    DC.setFontTextColor(DC.dpLang,this.labelStudentPin, (int)dpH.dpE.dpLab1Pin);
                DC.setFontTextColor(DC.dpLang, this.buttonBack, (int)dpH.dpE.dpBut1Bak);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11001:" + e.ToString());
            }
        }

        // Load Images
        public void ImagesLoading()
        {
            //Load Images
            try
            {
                // Load the image
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonBack.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButBack." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11003:" + ex.ToString());
            }
        }


        // On clicking the Back Button
        private void buttonBack_Click(object sender, EventArgs e)
        {
            // Clsoe the form
            this.Close();
        }


        // To increase the painting speed of screen on loading
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }

        private void textBoxBookID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                isUserTyping = true;
                DC.ItemId = textBoxBookID.Text;
                UpdateDetailValues();
                isUserTyping = false;
            }
            

        }


        private void textBoxBookID_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxBookID.Text))
            {
                DC.ItemId = "";
                ClearDetailValues();
            }
        }

        //private void textBoxBookID_TextChanged(object sender, EventArgs e)      
        //{
        //    UpdateDetailValues();
        //}

        private void UpdateDetailValues()
        {
           
            List<string> detailValue = new List<string>();
            //if (DC.connTypeSel.DetailedItemInformation())
            //{
            //    for (int i = 0; i < DC.DetItemInfo.Length; i++)
            //    {
            //        string columnValueLabelName = DC.DetItemInfo[i];
            //        detailValue.Add(columnValueLabelName);
            //    }
            //}
            if (!string.IsNullOrWhiteSpace(DC.ItemId) && DC.connTypeSel.DetailedItemInformation())
            {
                for (int i = 0; i < DC.DetItemInfo.Length; i++)
                {
                    string columnValueLabelName = DC.DetItemInfo[i];
                    detailValue.Add(columnValueLabelName);
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(DC.ItemErr) && !string.IsNullOrWhiteSpace(DC.ItemId))
                {
                    DC.TitleId = DC.ItemErr;
                    if (!string.IsNullOrWhiteSpace(DC.ItemErr))
                    {
                        DC.DetItemInfo[0] = DC.ItemErr;
                        // detailValue.Add(DC.ItemErr); // Add the error info to the list
                        string columnValueLabelName = DC.DetItemInfo[0];
                        detailValue.Add(columnValueLabelName);
                    }
                }
                else
                {
                    detailValue.Clear();  // Clear the detailValue list if no detailed information is available
                }
            }
            for (int i = 0; i < columnValueLabelNames.Count; i++)
            {
                string columnValueLabelName = columnValueLabelNames[i];
                    Label columnValueLabel = (Label)panel.Controls[columnValueLabelName];
                    columnValueLabel.Text = i < detailValue.Count ? detailValue[i] : "-";
                    columnValueLabel.Width = TextRenderer.MeasureText(columnValueLabel.Text, columnValueLabel.Font).Width;
                    columnValueLabel.AutoSize = true; // Enable autosize for other labels
            }
        }


        private void ClearDetailValues()
        {

            try
            {
                foreach (string labelName in columnValueLabelNames)
                {
                    Label lbl = (Label)panel.Controls[labelName];
                    lbl.Text = "-";
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11004:" + ex.ToString());
            }

        }

        private void FormMainB_FormClosing(object sender, FormClosingEventArgs e)
        {
            inputTmr.Stop();
        }

    }
}
