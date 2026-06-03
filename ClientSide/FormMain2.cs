using System;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace _2CQR
{
    public partial class FormMain2 : Form
    {
        #region Declaration
        TransDataGridView dynamicTable = new TransDataGridView();
        public System.Windows.Forms.Timer tmrTable = new System.Windows.Forms.Timer();
        private bool tmrSet = false;
        private ReaderL1 readerl1 = new ReaderL1();
        private int timeLeft = int.Parse(DC.dAHolder[(int)DC.dAName.WaitOnEachPage]);
        public bool[] rowSelected = new bool[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
        int sno = 0;
        Font fonters;
        private bool isClickLocked = false; // Flag to lock clicks
        private System.Windows.Forms.Timer clickLockoutTimer;

        FormPopUp myFormPopUp;

        #endregion 

        // Field Constructor
        public FormMain2()
        {
            InitializeComponent();
            DoItFirst();
        }

        // Do It First
        public void DoItFirst()
        {
            DC.textboxvalue = "";
            this.WindowState = FormWindowState.Maximized;
            // Button Text
            ButtonText();
            // Button Shape
            ButtonShape();
            // 
            DC.storSerialNumber = new string[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
            // Initialize or retrieve the list (if not already done)
            DC.manualDueDatesList = new List<DC.ManualDueDates>();

            for (int counter = 0; counter < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]); counter++)
                rowSelected[counter] = false;
            // Load Images
            ImageLoading();
            // Initialize Dynamic Table
            InitDynamicTable();
            //Resize
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }
            // Initialize Timer
            InitTimer();
            DC.colSts = new int[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
            for (int count = 0; count < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]); count++)
                DC.colSts[count] = 9;
        }

        // Button Text
        public void ButtonText()
        {
            if(DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "KeyBoardReader" && (DC.Functionality == 0 || DC.Functionality == 1))
            {
                DC.setFontColor (DC.dpLang, this.textBoxbookno, (int)dpH.dpE.dpNoRFTB);
                DC.setFontTextColor(DC.dpLang, this.labellabelBarcode, (int)dpH.dpE.dpNoRFLb);
                this.labellabelBarcode.Visible = true;
                this.textBoxbookno.Visible = true;
                this.textBoxbookno.Focus();
            }
            if (DC.dAHolder[(int)DC.dAName.ChargedItemCnt] == "N")
                this.labelChargedItemsCnt.Visible = false;
            if (DC.dAHolder[(int)DC.dAName.StudentNamePos] == "Left")
            {
                this.labelStudentID.Location = new Point(19, 9);
                this.labelStudentID.TextAlign = ContentAlignment.MiddleLeft;
            }
            try
            {
                TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
                // If issue
                if ((DC.Functionality == 0) || (DC.Functionality == 3 && (DC.dAHolder[(int)DC.dAName.RenewalMode] == "M")) || (DC.Functionality == 1 && DC.dAHolder[(int)DC.dAName.ReturnIDScreen] == "Y"))
                {
                    // Display Heading, UserName, ChargedItems Count
                    DC.setFontTextColor(DC.dpLang,this.labelForm3Heading, (int)dpH.dpE.dpLab2PPB);
                    DC.setFontTextColor(DC.dpLang,this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    DC.setFontTextColor(DC.dpLang,this.labelOtherDetails1, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang,this.labelOtherDetails2, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang,this.labelChargedItemsCnt, (int)dpH.dpE.dpCrgItmCnt);
                    //this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower());
                    if ((DC.dAHolder[(int)DC.dAName.CategorycodeLibrary]) == "N")
                    {
                        this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower());
                    }
                    else
                    {
                        this.labelStudentID.Text =  myTI.ToTitleCase(DC.userName.ToLower()) + "(" + DC.dpID + ")/" + "(" + DC.categorycode + ")\n" + DC.Library;
                       
                    }
                    this.labelOtherDetails1.Text = DC.otherDetails[0];
                    this.labelOtherDetails2.Text = DC.otherDetails[1];
                    this.labelChargedItemsCnt.Text = DC.dpLang[(int)dpH.dpE.dpCrgItmCnt].Split('*')[0] + ":" + DC.MaxLimit.ToString() + "," + DC.dpLang[(int)dpH.dpE.dpCrgItmCnt].Split('*')[1] + ":" + DC.chargedItemCnt.ToString();
                    if (DC.dAHolder[(int)DC.dAName.showFineInIssue] == "Y")
                    {
                        if (DC.Functionality == 0)
                        {
                            if (float.Parse(DC.PatronFineAmt) > 0.0)
                            {
                                this.labelFineValue.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.PatronFineAmt;
                                this.labelFineValue.Visible = true;
                            }
                        }
                    }
                }
                // else if return
                else if (DC.Functionality == 1)
                {
                    // Display Heading
                    this.labelStudentID.Text = "";
                    this.labelOtherDetails1.Text = "";
                    this.labelOtherDetails2.Text = "";
                    this.labelChargedItemsCnt.Visible = false;
                    DC.setFontTextColor(DC.dpLang,this.labelForm3Heading, (int)dpH.dpE.dpLab2PPB);
                }
                // else if renew
                else if (DC.Functionality == 3)
                {
                    DC.setFontTextColor(DC.dpLang, this.labelRenwHeading, (int)dpH.dpE.dpLab2HedRw);
                    DC.setFontTextColor(DC.dpLang, this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetails1, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetails2, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang,this.labelChargedItemsCnt, (int)dpH.dpE.dpCrgItmCnt);
                    //this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    if ((DC.dAHolder[(int)DC.dAName.CategorycodeLibrary]) == "N")
                    {
                        this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    }
                    else
                    {
                        this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower()) + "(" + DC.dpID + ")/" + "(" + DC.categorycode + ")\n" + DC.Library;

                    }
                    this.labelOtherDetails1.Text = DC.otherDetails[0];
                    this.labelOtherDetails2.Text = DC.otherDetails[1];
                    this.labelChargedItemsCnt.Location = new Point(0, 627);
                    this.labelChargedItemsCnt.TextAlign = ContentAlignment.MiddleLeft;
                    try
                    {
                        this.labelChargedItemsCnt.Text = DC.dpLang[(int)dpH.dpE.dpCrgItmCnt].Split('*')[0] + ":" + DC.MaxLimit.ToString() + "," + DC.dpLang[(int)dpH.dpE.dpCrgItmCnt].Split('*')[1] + ":" + DC.chargedItemCnt.ToString();
                    }
                    catch
                    { }
                    this.labelForm3Heading.Visible = false;
                    this.labelRenwHeading.Visible = true;
                }
                if (DC.Functionality != 1 || (DC.Functionality == 1 && DC.dAHolder[(int)DC.dAName.ReturnIDScreen] == "Y"))
                {
                    if (DC.dAHolder[(int)DC.dAName.QPhoto] == "Y")
                    {
                        this.pictureBoxPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                        try { this.pictureBoxPhoto.Image = Image.FromFile(DC.PHOTOLOC + DC.dpID + ".jpg"); }
                        catch { }
                    }

                    else if (DC.dAHolder[(int)DC.dAName.QPhoto] == "B64")
                    {
                        this.pictureBoxPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                        try { this.pictureBoxPhoto.Image = Util.LoadImage(DC.tempPath); }
                        catch { }
                    }
                    else if (DC.dAHolder[(int)DC.dAName.QPhoto].Length > 2 && DC.dAHolder[(int)DC.dAName.QPhoto].Substring(0, 2) == "Y;")
                    {
                        if (DC.PhotoShow == true)
                        {
                            this.pictureBoxPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                            try
                            {
                                Image imgTemp = Image.FromFile(DC.tempPath + "test.jpg");
                                this.pictureBoxPhoto.Image = new System.Drawing.Bitmap(imgTemp);
                                imgTemp.Dispose();
                            }
                            catch { }
                        }
                    }
                }
                // Set the remaining text for controls
                DC.setFontTextColor(DC.dpLang,this.buttonBack, (int)dpH.dpE.dpBut2Bak);
                DC.setFontTextColor(DC.dpLang,this.buttonConfirm, (int)dpH.dpE.dpBut2Con);
                DC.setFontTextColor(DC.dpLang,this.labelLabelScanned, (int)dpH.dpE.dpLab2Scn);
                DC.setFontTextColor(DC.dpLang,this.labelNoOfBooksScanned, (int)dpH.dpE.dpLab2Scn);
                this.labelNoOfBooksScanned.Text = "0";
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM21002:" + e.ToString());
            }
        }

        // Button Shaping
        public void ButtonShape()
        { 
            // If default
            if (DC.dAHolder[(int)DC.dAName.ButtonShape] == "Default")
            {
                // Do Nothing
            }
            else
            {
            //    DC.GraphicRound(new GraphicsPath(), this.panelWiForm2, true);
                DC.GraphicRound(new GraphicsPath(), this.buttonBack, false);
                DC.GraphicRound(new GraphicsPath(), this.buttonConfirm, false);
            }
        }

        // LoadImages
        public void ImageLoading()
        {
            // Try Loading the Background Image
            try
            {
                // Load the Images
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG2." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonBack.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButBack." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonConfirm.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButConfirm." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // Catch if image not found
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM21001:" + ex.ToString());
            }
        }

        // Initialize DynamicTable
        public void InitDynamicTable()
        {
            // Design the Table accordingly
            DynamicTableDesign(dynamicTable);
            // Create First Row
            DynamicTableFirstRowCreate(dynamicTable);
            // Add dynamic table to Form
            this.Controls.Add(dynamicTable);
        }

        // Design of Dynamic Table
        public void DynamicTableDesign(TransDataGridView dynamicTable)
        {
         //   dynamicTable.
            dynamicTable.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.dynamicTable.DoubleBuffered(true);
            // Design the dynamic table accordingly
            dynamicTable.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dynamicTable.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dynamicTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dynamicTable.BorderStyle = BorderStyle.None;
            dynamicTable.AllowUserToAddRows = false;
            dynamicTable.AllowUserToDeleteRows = false;
            dynamicTable.AllowUserToResizeColumns = false;
            dynamicTable.AllowUserToResizeRows = false;
            dynamicTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dynamicTable.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dynamicTable.RowHeadersVisible = false;
            dynamicTable.BringToFront();
            Font fonters1 = new System.Drawing.Font(DC.dpLang[(int)dpH.dpE.dpTab2Hed1 + 1], int.Parse(DC.dpLang[(int)dpH.dpE.dpTab2Hed1 + 2]), System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fonters1 = new Font(fonters1.FontFamily, fonters1.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
            dynamicTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromName(DC.dpLang[(int)dpH.dpE.dpTab2Hed1 + 3]);
            dynamicTable.ColumnHeadersDefaultCellStyle.Font = fonters1;
            fonters = new System.Drawing.Font(DC.dpLang[(int)dpH.dpE.dpTab2Con + 1], int.Parse(DC.dpLang[(int)dpH.dpE.dpTab2Con + 2]), System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fonters = new Font(fonters.FontFamily, fonters.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
            dynamicTable.DefaultCellStyle.ForeColor = Color.FromName(DC.dpLang[(int)dpH.dpE.dpTab2Con + 3]);
            dynamicTable.DefaultCellStyle.Font = fonters;
            dynamicTable.DefaultCellStyle.SelectionBackColor = dynamicTable.DefaultCellStyle.BackColor;
            dynamicTable.DefaultCellStyle.SelectionForeColor = dynamicTable.DefaultCellStyle.ForeColor;
            dynamicTable.CellContentClick += new DataGridViewCellEventHandler(dynamicTable_CellContentClick);

            // If renew add 4 columns
            if ((DC.Functionality == 3) && (DC.dAHolder[(int)DC.dAName.RenewalMode] == "A"))
            {
                dynamicTable.Location = new System.Drawing.Point((int)(13), (int)(200));
                dynamicTable.Size = new System.Drawing.Size((int)(756), (int)(300));
                dynamicTable.Visible = false;
            }
            // else add two columns
            else
            {
                // this.panel2.Location = new System.Drawing.Point((int)(509), (int)(279));
                dynamicTable.Location = new Point(13, 220);
                dynamicTable.Size = new System.Drawing.Size((int)(756), (int)(300));
            }
        }
        private FormManualDueDate openFormManualDueDate = null;

        private void dynamicTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dynamicTable.SuspendLayout();
                // Ensure a valid row and column index
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    DataGridViewRow row = dynamicTable.Rows[e.RowIndex];

                    // Handle the "ChangeConfirm" column click
                    if (e.ColumnIndex == dynamicTable.Columns["ChangeConfirm"]?.Index)
                    {
                        DataGridViewButtonCell imageCell = (DataGridViewButtonCell)row.Cells["ChangeConfirm"];  
                        
                        string currentImagePath = imageCell.Value.ToString();
                        if (currentImagePath == "Change")
                        {
                            // Ignore the click if it's locked
                            if (isClickLocked)
                            {
                                return;
                            }
                            // Ensure only one form is open at a time
                            if (openFormManualDueDate != null)
                            {
                                return;
                            }

                            // Lock clicks
                            isClickLocked = true;
                            clickLockoutTimer.Start();
                            if (DC.manualDueDatesList != null && e.RowIndex >= 0 && e.RowIndex < DC.manualDueDatesList.Count)
                            {
                                // Retrieve the selected ManualDueDates entry from the list
                                var selectedEntry = DC.manualDueDatesList[e.RowIndex];

                                // Extract values from the selected entry
                                string barcode = selectedEntry.ItemId;
                                // Ensure only one form is open at a time
                                if (openFormManualDueDate != null)
                                {
                                    openFormManualDueDate.Close();
                                    openFormManualDueDate.Dispose();
                                    openFormManualDueDate = null;
                                }

                                // Create and show the FormManualDueDate form
                                openFormManualDueDate = new FormManualDueDate(DC.dpID, barcode, "", "")
                                {
                                    Owner = this // Set the parent form
                                };
                                openFormManualDueDate.Show();
                                // Handle form closure and continue after it's closed
                                openFormManualDueDate.FormClosed += (s, args) =>
                                {
                                // Check if the form was closed with OK result
                                if (openFormManualDueDate.DialogResult == DialogResult.OK)
                                    {
                                        // Get the selected due date from the form and replace "-" with "/"
                                        string formattedDueDate = openFormManualDueDate.SelectedDueDate.Replace("-", "/");

                                        // Check if the column exists
                                        if (dynamicTable.Columns.Contains(DC.dpLang[(int)dpH.dpE.dpTab2Hed4]))
                                        {
                                            // Update the cell value using the column name
                                            dynamicTable.Rows[e.RowIndex].Cells[DC.dpLang[(int)dpH.dpE.dpTab2Hed4]].Value = formattedDueDate;
                                        }
                                    }
                                openFormManualDueDate = null;
                                };
                            }
                            else
                            {
                                return;
                            }
                        }
                    }
                    else if (e.ColumnIndex == 4)
                    {
                        // Handle image change for selection/unselection
                        if (e.RowIndex != -1)
                        {
                            if (rowSelected[e.RowIndex] == false)
                            {
                                dynamicTable.Rows[e.RowIndex].Cells[4].Value = Image.FromFile(DC.IMAGEFOLLOC + "Check." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                                rowSelected[e.RowIndex] = true;
                            }
                            else
                            {
                                dynamicTable.Rows[e.RowIndex].Cells[4].Value = Image.FromFile(DC.IMAGEFOLLOC + "Uncheck." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                                rowSelected[e.RowIndex] = false;
                            }
                        }
                    }

                    //// Handle clicking on "NoOfDays" column to start editing
                    //if (dynamicTable.Columns[e.ColumnIndex].Name == "NoOfDays")
                    //{
                    //    dynamicTable.BeginEdit(true);
                    //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dynamicTable.ResumeLayout();
            }
        }
        private void popuperr()
        {
            // Handle clicks on failed rows
            if (!string.IsNullOrEmpty(DC.popUpMsg))
            {
                // Only show the popup if there is a failure message
                if (myFormPopUp != null)
                {
                    myFormPopUp.Close();
                }
                myFormPopUp = new FormPopUp();
                myFormPopUp.Show();
            }
        }


        // Create FirstRow
        public void DynamicTableFirstRowCreate(TransDataGridView dynamicTable)
        {
            dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab2Hed1] , DC.dpLang[(int)dpH.dpE.dpTab2Hed1]);

            if ((DC.Functionality == 3) &&  (DC.dAHolder[(int)DC.dAName.RenewalMode] == "A"))
            {
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab2Hed2], DC.dpLang[(int)dpH.dpE.dpTab2Hed2]);
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab2Hed3], DC.dpLang[(int)dpH.dpE.dpTab2Hed3]);
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab2Hed4], DC.dpLang[(int)dpH.dpE.dpTab2Hed4]);
                DataGridViewImageColumn img = new DataGridViewImageColumn();
                img.ImageLayout = DataGridViewImageCellLayout.Stretch;
                dynamicTable.Columns.Add(img);
                img.HeaderText = DC.dpLang[(int)dpH.dpE.dpTab2Hed5];
                img.Name = DC.dpLang[(int)dpH.dpE.dpTab2Hed5];
                dynamicTable.Columns[0].Width = 70;
                dynamicTable.Columns[1].Width = 150;
                dynamicTable.Columns[3].Width = 120;
                dynamicTable.Columns[4].Width = 130;
                dynamicTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                dynamicTable.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dynamicTable.Columns[0].ReadOnly = true;
                dynamicTable.Columns[1].ReadOnly = true;
                dynamicTable.Columns[2].ReadOnly = true;
                dynamicTable.Columns[3].ReadOnly = true;
                dynamicTable.Columns[4].ReadOnly = false;
            }
            else
            {
                if (DC.dAHolder[(int)DC.dAName.BarcodeScanRequired] == "Y")
                {
                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed2], DC.dpLang[(int)dpH.dpE.dpTab3Hed2]);
                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed3], DC.dpLang[(int)dpH.dpE.dpTab3Hed3]);
                    dynamicTable.Columns[0].Width = 70;
                    dynamicTable.Columns[1].Width = 150;
                    dynamicTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dynamicTable.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dynamicTable.Columns[0].ReadOnly = true;
                    dynamicTable.Columns[1].ReadOnly = true;
                    dynamicTable.Columns[2].ReadOnly = true;
                }
                else
                {
                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab2Hed3], DC.dpLang[(int)dpH.dpE.dpTab2Hed3]);
                    dynamicTable.Columns[0].Width = 97;
                    dynamicTable.Columns[1].Width = dynamicTable.Width - dynamicTable.Columns[0].Width;
                    dynamicTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dynamicTable.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dynamicTable.ReadOnly = true;
                }
            }
            if (DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] == "Y" && DC.Functionality == 0)
            {
                // Check and add columns once
                if (!dynamicTable.Columns.Contains(DC.dpLang[(int)dpH.dpE.dpTab2Hed4]))
                {
                    DataGridViewTextBoxColumn txtBoxColumn = new DataGridViewTextBoxColumn
                    {
                        Name = DC.dpLang[(int)dpH.dpE.dpTab2Hed4],
                        HeaderText = DC.dpLang[(int)dpH.dpE.dpTab2Hed4],
                        Width = 80,
                        ValueType = typeof(int)
                    };
                    dynamicTable.Columns.Add(txtBoxColumn);
                }

                if (!dynamicTable.Columns.Contains("ChangeConfirm"))
                {
                    DataGridViewButtonColumn changeConfirmColumn = new DataGridViewButtonColumn
                    {
                        HeaderText = "Action",
                        Name = "ChangeConfirm",
                        Text = "Change", // Default text
                        UseColumnTextForButtonValue = true, // Display text as button label
                        Width = 100,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            BackColor = Color.Transparent,
                            ForeColor = Color.Black
                        }
                    };
                    dynamicTable.Columns.Add(changeConfirmColumn);
                }
            }
            // dynamicTable.GridColor = Color.AliceBlue;
            foreach (DataGridViewColumn column in dynamicTable.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (DC.dAHolder[(int)DC.dAName.TableAlign] == "Center")
                {
                    dynamicTable.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        // InitTimers
        public void InitTimer()
        {
            // Initialize timer for doing issue and ret
            tmrTable.Interval = 1000;
            tmrTable.Tick += new EventHandler(tmrTable_Tick);
            tmrSet = false;
            tmrTable.Start();
            // Initialize the Timer
            clickLockoutTimer = new System.Windows.Forms.Timer();
            clickLockoutTimer.Interval = 500; // 2500 milliseconds = 3 seconds
            clickLockoutTimer.Tick += (s, e) =>
            {
                isClickLocked = false; // Release the lock after 3 seconds
                clickLockoutTimer.Stop();
            };
        }

        // On trigger timer event
        private void tmrTable_Tick(object sender, EventArgs e)
        {
            if (DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "KeyBoardReader") this.textBoxbookno.Focus();
            if (tmrSet == false)
            {
                dynamicTable.SuspendLayout();
                tmrSet = true;
                DC.oopString = "";
                if ((DC.Functionality != 3) || (DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.RenewalMode] == "M"))
                {
                    sno = 0;
                    //if (readerl1.getSelfServiceScanNoSec())
                    DC.bookCheckerFlag = false;
                    readerl1.getSelfServiceScanNoSec();
                        string[] temp = DC.readerOpString.Split(new string[] { ";@" }, StringSplitOptions.None);

                        for (int i = 0; i < temp.Length; i++)
                        {
                            if (temp[i].Contains("Present@%"))
                            {
                                DC.oopString += temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[2] + "^" +
                temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[1] + "^" +
                temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[3] + "^" +  temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[4] +";@";
                            }
                        }
                        if (DC.oopString != DC.opString)
                        {
                            dynamicTable.Rows.Clear();
                            this.labelNoOfBooksScanned.Text = "0";

                            for (int i = 0; i < temp.Length; i++)
                            {                               
                                if (temp[i].Contains("Present@%"))
                                {
                                    // Present@%00000000003033393531@%15930@%Technical Manual Plastics Materials;@
                                    DC.curSerialNumber = temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[1];
                                    DC.TitleId = temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[3];                                  
                                    DC.ItemId = temp[i].Split(new string[] { "@%" }, StringSplitOptions.None)[2];
                                    designNewRow();
                                }
                            }
                                DC.opString = DC.oopString;


                            this.labelNoOfBooksScanned.Text = sno.ToString();
                        }
                    
                    tmrSet = false;
                }
                else
                {
                    int cnt1 = 0;
                    DC.ItemId = "";
                    DC.TitleId = "-";
                    DC.ItemDueDate = "-";
                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                    DC.ItemSts = false;
                    // If any of the book is issued
                    if (DC.IssueBookDetails != null)
                    {
                        // Get the details of the Issued Books
                        for (cnt1 = 0; cnt1 < DC.IssueBookDetails.Length; cnt1++)
                        {
                            DC.ItemId = "";
                            DC.TitleId = "-";
                            DC.ItemDueDate = "-";
                            DC.ItemErr = "";
                            DC.ItemSts = true;
                            if (DC.connTypeSel.getLibAccIssue(DC.IssueBookDetails[cnt1]))
                            {
                                if (DC.TitleId.Contains("&#124;"))
                                {
                                    DC.TitleId = DC.TitleId.Replace("&#124;", "|");
                                }
                                designNewRow();
                            }
                        }
                    }
                    // If any of the book is overdue
                    if (DC.OverdueBookDetails != null)
                    {
                        DC.ItemId = "";
                        DC.TitleId = "-";
                        DC.ItemDueDate = "-";
                        DC.ItemErr = "";
                        DC.ItemSts = true;
                        // Iterate the loop to get the overdue book detail
                        for (cnt1 = 0; cnt1 < DC.OverdueBookDetails.Length; cnt1++)
                        {
                            if (DC.connTypeSel.getLibAccOverdue(DC.OverdueBookDetails[cnt1]))
                                designNewRow();
                        }

                    }
                    if (dynamicTable.RowCount == 0)
                    {
                        this.labelNoOfBooksScanned.Text = "0";
                        this.labelForm3Heading.Location = new Point(57, 145);
                        this.labelForm3Heading.Visible = true;
                        this.labelForm3Heading.Text = DC.dpLang[(int)dpH.dpE.dpErrNoBks];
                    }
                    else
                    {
                        dynamicTable.Visible = true;
                        this.labelNoOfBooksScanned.Text = (dynamicTable.RowCount).ToString();
                        this.labelRenwHeading.Text = DC.dpLang[(int)dpH.dpE.dpLab2HedRw];
                        this.labelForm3Heading.Visible = false;
                        this.labelRenwHeading.Visible = true;
                    }
                }
                dynamicTable.ResumeLayout();
            }
        }

        // Design New Row
        public void designNewRow()
        {
            try
            {
                this.buttonConfirm.Enabled = true;

                float temp = TitleAdjust();
                dynamicTable.ScrollBars = ScrollBars.None;
                //  dynamicTable.Size = new Size(dynamicTable.Size.Width, dynamicTable.Size.Height + (int)temp);
                Image im = Image.FromFile(DC.IMAGEFOLLOC + "Uncheck.png");
                // Add columns and handle rows only when ScanReqScManualDueDate = "Y"

                if (DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.RenewalMode] == "A")
                {
                    dynamicTable.Rows.Add(++sno, DC.ItemId, DC.TitleId, DC.ItemDueDate, im);
                }
                else if ((DC.dAHolder[(int)DC.dAName.BarcodeScanRequired] == "Y") || DC.dAHolder[(int)DC.dAName.BarcodeScanRequired] == "Y" && (DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] == "Y" && DC.Functionality == 0))
                {
                    dynamicTable.Rows.Add(++sno, DC.ItemId, DC.TitleId);
                }
                else
                {
                    dynamicTable.Rows.Add(++sno, DC.TitleId);
                }
                if (DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] == "Y" && DC.Functionality == 0)
                {
                    // Create a new entry
                    var newEntry = new DC.ManualDueDates
                    {
                        sno = sno,  // Your dynamic value
                        ItemId = DC.ItemId,
                    };

                    // Add the new entry to the list
                    DC.manualDueDatesList.Add(newEntry);
                }

             
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Design New row : {ex.ToString()}");
            }
        }

        // Adjust title to length
        public float TitleAdjust()
        {
            return 25F;
        }

        // On clicking Confirm button
        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            tmrTable.Stop();
            if (DC.Functionality == 3)
            {
                DC.opString = "";
                int i = 0;
                DC.noOfTags = 0;
                for(i = 0; i < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]); i++)
                {                 
                    if (rowSelected[i] == true)
                    {
                        // DC.opString += dynamicTable.Rows[i].Cells[1].Value + "^ ^" + dynamicTable.Rows[i].Cells[2].Value + ";@";
                        DC.opString += dynamicTable.Rows[i].Cells[1].Value + "^ ^" + dynamicTable.Rows[i].Cells[2].Value + "^ ^" + ";@";

                        DC.noOfTags++;
                    }
                }
            }
            //  DC.noOfBookAllowed = DC.noOfTags;
            DC.notify = "FormMain3";
            this.Close();
        }

        // On clicking Back Button
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // On closing form
        private void FormMain2_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrSet = true;
            tmrTable.Stop();
            dynamicTable.Dispose();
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

        private void textBoxbookno_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                DC.textboxvalue += this.textBoxbookno.Text + ";";
                this.textBoxbookno.Clear();
                this.textBoxbookno.Focus();
            }
        }
    }

    public static class ExtMethod
    {
        public static void DoubleBuffered(this DataGridView dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgv, setting, null);
        }
    }
}
