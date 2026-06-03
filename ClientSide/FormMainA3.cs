using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Globalization;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace _2CQR
{
    public partial class FormMainA3 : Form
    {
        #region Declaration
        public System.Windows.Forms.Timer tmrTable = new System.Windows.Forms.Timer();
        public System.Windows.Forms.Timer tmrRefresh = new System.Windows.Forms.Timer();
        // Create a dynamic table
        TransDataGridView dynamicTable = new TransDataGridView();
        private int attempts = 0;
        private bool tmrSet = false;
        private int timeLeft = int.Parse(DC.dAHolder[(int)DC.dAName.WaitOnEachPage]);
        private string[] dpResultText = new string[2];
        int sno = 0;
        Font fonters;
        FormMain2 myForm2;
        FormPopUp myFormPopUp;
        FormPrint myFormPrint;
        FormLoad myFormLoad = new FormLoad("Load");
        #endregion

        // Field Constructor
        public FormMainA3()
        {
            InitializeComponent();
            DoItFirst();
        }

        // Do It First Functionality
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            DC.EmTypeSel.EMMode("MODE_CHANGE_ON\r", DC.EMdAHolder[(int)EMHelper.dAName.scanload1]);
            DC.temp = false;
            DC.RecEm = "";
             // Declare static variable
            DeclareStaticVar();
            // Button Visible
            ButtonVisibility();
            // Button Text
            ButtonText();
            dynamicTable.SuspendLayout();
            ImageLoading();
            // Initialize Dynamic table
            InitDynamicTable();
            // Image Loading
            dynamicTable.ResumeLayout();
            // Resize
            DC.resizeFlag = false;
            if (!File.Exists(DC.REPORTFILELOC))
                DC.ErrorLogFile(DC.REPORTFILELOC, ",PatronId,ItemId,Title,Overdue,Status,Remarks");
            foreach (Control control in this.Controls)
            {
                DC.SelfServiceResize(control);
            }
            // Init Timer
            InitTimer(); 
        }

        // Declare Static variable
        public void DeclareStaticVar()
        {
            DC.PrintId = "";
            DC.PrintTitleId = new string[0];
            DC.PrintFine = "";
            DC.popUpMsg = "";
            DC.colSts = new int[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
        }

        // Button Visible
        public void ButtonVisibility()
        {
            // Check if extra button required
            if (DC.dAHolder[(int)DC.dAName.StudentNamePos] == "Left")
            {
                this.labelStudentID.Location = new Point(19, 9);
                this.labelStudentID.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        // Button Text
        public void ButtonText()
        {
            if (DC.dAHolder[(int)DC.dAName.ChargedItemCnt] == "N")
                this.labelChargedItemsCnt.Visible = false;
            try
            {
                TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
                DC.setFontTextColor(DC.dpLang,this.labelNoOFboKS, (int)dpH.dpE.dpBut3RetHome);
                DC.setFontTextColor(DC.dpLang,this.labelInfo, (int)dpH.dpE.dpLab3Info);
                DC.setFontTextColor(DC.dpLang,this.labelChargedItemsCnt, (int)dpH.dpE.dpCrgItmCnt);

                try
                {
                    this.labelChargedItemsCnt.Text = DC.dpLang[(int)dpH.dpE.dpCrgItmCnt].Split('*')[0] + ":" + DC.MaxLimit.ToString() + "," + DC.dpLang[(int)dpH.dpE.dpCrgItmCnt].Split('*')[1] + ":" + DC.chargedItemCnt.ToString();
                }
                catch
                { }
                // If issue
                if (DC.Functionality == 0)
                {
                    // Display Heading, UserName, ChargedItems Count
                    DC.setFontTextColor(DC.dpLang,this.labelForm3Heading, (int)dpH.dpE.dpLab3HedI);
                    DC.setFontTextColor(DC.dpLang,this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    this.labelStudentID.Text = DC.dpLang[(int)dpH.dpE.dpWelcme] + myTI.ToTitleCase(DC.userName.ToLower());

                    if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
                        this.labelChargedItemsCnt.Visible = false;
                }
                else if (DC.Functionality == 1)
                {
                    // Display Heading
                    this.labelStudentID.Text = "";
                    this.labelChargedItemsCnt.Visible = false;
                    DC.setFontTextColor(DC.dpLang,this.labelForm3Heading, (int)dpH.dpE.dpLab3HedR);
                }
                else if (DC.Functionality == 2)
                {
                    // Display Heading, UserName, ChargedItems Count
                    DC.setFontTextColor(DC.dpLang,this.labelForm3Heading, (int)dpH.dpE.dpLab3HedPD);
                    DC.setFontTextColor(DC.dpLang,this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    this.labelStudentID.Text = DC.dpLang[(int)dpH.dpE.dpWelcme] + myTI.ToTitleCase(DC.userName.ToLower());
                    this.labelInfo.Visible = false;
                    FineAmtChecking();
                }
                else
                {
                    DC.setFontTextColor(DC.dpLang,this.labelForm3Heading, (int)dpH.dpE.dpLab3HedRw);
                    DC.setFontTextColor(DC.dpLang,this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    this.labelStudentID.Text = DC.dpLang[(int)dpH.dpE.dpWelcme] + myTI.ToTitleCase(DC.userName.ToLower());
                    this.labelChargedItemsCnt.Visible = false;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM31001:" + e.ToString());
            }
        } 

        // Init Dynamic Table
        public void InitDynamicTable()
        {
            // Design the Table accordingly
            DynamicTableDesign(dynamicTable);
            // Create First Row
            DynamicTableFirstRowCreate(dynamicTable);
            // Add dynamic table to Form
            this.Controls.Add(dynamicTable);
        }

        // Design the Dynamic Table
        public void DynamicTableDesign(TransDataGridView dynamicTable)
        {
            // Design the dynamic table accordingly
            this.dynamicTable.DoubleBuffered(true);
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
            Font fonters1 = new System.Drawing.Font(DC.dpLang[(int)dpH.dpE.dpTab3Hed1 + 1], int.Parse(DC.dpLang[(int)dpH.dpE.dpTab3Hed1 + 2]), System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fonters1 = new Font(fonters1.FontFamily, fonters1.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
            dynamicTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromName(DC.dpLang[(int)dpH.dpE.dpTab3Hed1 + 3]);
            dynamicTable.ColumnHeadersDefaultCellStyle.Font = fonters1;
            fonters = new System.Drawing.Font(DC.dpLang[(int)dpH.dpE.dpTab3Con + 1], int.Parse(DC.dpLang[(int)dpH.dpE.dpTab3Con + 2]), System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fonters = new Font(fonters.FontFamily, fonters.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
            dynamicTable.DefaultCellStyle.ForeColor = Color.FromName(DC.dpLang[(int)dpH.dpE.dpTab3Con + 3]);
            dynamicTable.DefaultCellStyle.Font = fonters;
            dynamicTable.DefaultCellStyle.SelectionBackColor = dynamicTable.DefaultCellStyle.BackColor;
            dynamicTable.DefaultCellStyle.SelectionForeColor = dynamicTable.DefaultCellStyle.ForeColor;
            dynamicTable.Location = new System.Drawing.Point((int)(28), (int)(150));
            dynamicTable.Size = new System.Drawing.Size((int)(972), (int)(492));
            dynamicTable.Visible = false;
            dynamicTable.TabIndex = 20;
            dynamicTable.MouseClick += new MouseEventHandler(dynamicTable_MouseClick);
        }

        // Create First Row
        public void DynamicTableFirstRowCreate(TransDataGridView dynamicTable)
        {
            dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed1], DC.dpLang[(int)dpH.dpE.dpTab3Hed1]);
            if(DC.Functionality == 1 && DC.dAHolder[(int)DC.dAName.IDDpRet] == "Y")
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed9], DC.dpLang[(int)dpH.dpE.dpTab3Hed9]);
            dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed2], DC.dpLang[(int)dpH.dpE.dpTab3Hed2]);
            dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed3], DC.dpLang[(int)dpH.dpE.dpTab3Hed3]);
            if ((DC.Functionality == 0) || (DC.Functionality == 2) || (DC.Functionality == 3))
            {
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed4], DC.dpLang[(int)dpH.dpE.dpTab3Hed4]);
            }
            else if (DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y")
            {
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed5], DC.dpLang[(int)dpH.dpE.dpTab3Hed5]);
            }
            if (DC.Functionality == 0 || DC.Functionality == 1 || DC.Functionality == 3)
            {
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed6], DC.dpLang[(int)dpH.dpE.dpTab3Hed6]);
                dpResultText[0] = DC.dpLang[(int)dpH.dpE.dpTab3ResIF];
                dpResultText[1] = DC.dpLang[(int)dpH.dpE.dpTab3ResIS];
            }
            else
            {
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed7], DC.dpLang[(int)dpH.dpE.dpTab3Hed7]);
                dpResultText[0] = DC.dpLang[(int)dpH.dpE.dpTab3ResOY];
                dpResultText[1] = DC.dpLang[(int)dpH.dpE.dpTab3ResON];
            }
            dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dbTab3Hed8], DC.dpLang[(int)dpH.dpE.dbTab3Hed8]);
            if ((DC.dAHolder[(int)DC.dAName.IDDpRet] == "N") || (DC.dAHolder[(int)DC.dAName.IDDpRet] == "Y" && DC.Functionality != 1))
            {
                dynamicTable.Columns[0].Width = 52;
                dynamicTable.Columns[1].Width = 140;
                dynamicTable.Columns[3].Width = 143;
                dynamicTable.Columns[4].Width = 100;
                if ((DC.Functionality != 1) && (DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y"))
                    dynamicTable.Columns[5].Width = 100;
                dynamicTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                dynamicTable.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            else
            {
                dynamicTable.Columns[0].Width = 52;
                dynamicTable.Columns[1].Width = 120;
                dynamicTable.Columns[2].Width = 123;
                dynamicTable.Columns[4].Width = 80;
                dynamicTable.Columns[5].Width = 80;
                if (DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y")
                    dynamicTable.Columns[6].Width = 80;
                dynamicTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                dynamicTable.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            dynamicTable.ReadOnly = true;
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

        // Mouse Click Event
        void dynamicTable_MouseClick(object sender, MouseEventArgs e)
        {

            if (myFormPopUp != null)
                myFormPopUp.Close();
            if (DC.popUpMsg != "")
            {
                myFormPopUp = new FormPopUp();
                myFormPopUp.Show();
            }
        }

        // Cell Paint
        void dynamicTable_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {

            
        }

        // Image Loading
        public void ImageLoading()
        {
            // Try Loading the Background Image
            try
            {
                // Load the Images
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG3." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // Catch if image not found
            catch (Exception ex)
            {
                // Set the Error Msg
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM31002:" + ex.ToString());
            }
        }

        // InitTimer
        public void InitTimer()
        {
            // Initialize timer for doing issue and ret
            tmrTable.Interval = 2;
            tmrTable.Tick += new EventHandler(tmrTable_Tick);
            int TEMP = int.Parse(DC.dAHolder[(int)DC.dAName.AIssueInterval]) * 1000;
            try { tmrRefresh.Interval = TEMP; } catch { tmrRefresh.Interval = 2000; }
            tmrRefresh.Tick += new EventHandler(tmrRefresh_Tick);
            tmrSet = false;
            tmrTable.Start();
            tmrRefresh.Start();
        }
        private void tmrRefresh_Tick(object sender, EventArgs e)
        {
            tmrRefresh.Stop();
            tmrTable.Stop();
            // Load the book transaction in Log file
            DC.smsTypeSel.sendSms();
            DC.printTypeSel.Print();
            DC.EmTypeSel.EMMode("MODE_CHANGE_OFF\r", DC.EMdAHolder[(int)EMHelper.dAName.tmrrefresh1]);
            DC.EmTypeSel.EMMode("ADD_CONTROL_OFF\r", DC.EMdAHolder[(int)EMHelper.dAName.tmrrefresh2]);
            new SelectFunc().variableDeclaration();
            this.Close();
        }
        // Timer Trigger Event
        private void tmrTable_Tick(object sender, EventArgs e)
        {
            if (tmrSet == false)
            {
                tmrSet = true;
                if ((DC.Functionality != 2))
                {
                    if (((DC.dAHolder[(int)DC.dAName.ScanRequire] == "N") && (DC.Functionality != 3)) || (DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.RenewalMode] == "M"))
                    {
                        if (DC.EmTypeSel.CheckForSensor())
                        {
                            if (new ReaderL1().getSelfServiceAissueItemNo() == true)
                            {
                               // this.Enabled = false;
                               // myFormLoad.Show();
                                DC.TitleId = "-";
                                DC.ItemDueDate = "-";
                                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                                DC.ItemSts = false;
                                DC.holdSts = false;
                                if (DC.connTypeSel.AuthenticateTrans())
                                {
                                    CheckAfiSts();
                                }
                                else
                                {
                                    DC.EmTypeSel.EMMode("ADD_CONTROL_ON\r", DC.EMdAHolder[(int)EMHelper.dAName.error2]);
                                     
                                }
                                DC.ErrorLogFile(DC.REPORTFILELOC, "," + DC.dpID + "," + DC.ItemId + "," + DC.TitleId + "," + DC.ItemDueDate + "," + DC.ItemSts + "," + DC.ItemErr + ",");
                                designNewRow();
                                DC.SoundTypeSel.PlaySound();
                              //  this.Enabled = true;
                              //  myFormLoad.Hide();
                                this.Refresh();
                                tmrRefresh.Stop();
                                tmrRefresh.Start();
                            }
                            else
                            {
                            }
                         
                        }
                    }
                    else
                    {
                            if (DC.opString != "")
                            {
                                this.Enabled = false;
                                myFormLoad.Show();
                                string[] temp = DC.opString.Split(';');
                                DC.ItemId = temp[0].Split(',')[0];
                                DC.TitleId = "-";
                                DC.ItemDueDate = "-";
                                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                                DC.ItemSts = false;
                                DC.holdSts = false;
                                if (DC.connTypeSel.AuthenticateTrans())
                                {
                                    if (DC.Functionality != 3)
                                        DC.serialNumber[0] = temp[0].Split(',')[1];
                                    DC.CntNoTags = 0;
                                    CheckAfiSts();
                                  //  new LogReport().LogReportMethod();
                                    DC.SoundTypeSel.PlaySound();
                                }
                                DC.ItemId = temp[0].Split(',')[0];
                                DC.TitleId = temp[0].Split(',')[2];
                                designNewRow();
                                DC.opString = DC.opString.Remove(0, temp[0].Length + 1);
                                this.Enabled = true;
                                myFormLoad.Hide();
                            }
                    }
                    if (DC.Functionality == 3 && dynamicTable.RowCount == 0 && DC.dAHolder[(int)DC.dAName.RenewalMode] == "A")
                    {
                        this.labelPatronNoBooksDisplay.Text = DC.dpLang[(int)dpH.dpE.dpErrNoBksRw];
                        this.labelPatronNoBooksDisplay.Visible = true;
                    }
                    else
                        dynamicTable.Visible = true;
                    tmrSet = false;
                }
                else if (DC.Functionality == 2)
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
                        this.Enabled = false;
                        myFormLoad.Show();
                        // Get the details of the Issued Books
                        for (cnt1 = 0; cnt1 < DC.IssueBookDetails.Length; cnt1++)
                        {
                            DC.ItemId = "";
                            DC.TitleId = "-";
                            DC.ItemDueDate = "-";
                            DC.ItemErr = "";
                            DC.ItemSts = true;
                            if (DC.connTypeSel.getLibAccIssue(DC.IssueBookDetails[cnt1]))
                                designNewRow();
                        }
                        this.Enabled = true;
                        myFormLoad.Hide();

                    }
                    // If any of the book is overdue
                    if (DC.OverdueBookDetails != null)
                    {
                        this.Enabled = false;
                        myFormLoad.Show();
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
                        this.Enabled = true;
                        myFormLoad.Hide();
                    }
                    if (dynamicTable.RowCount == 0)
                    {
                        this.labelPatronNoBooksDisplay.Text = DC.dpLang[(int)dpH.dpE.dpErrNoBks];
                        this.labelPatronNoBooksDisplay.Visible = true;
                    }
                    else
                        dynamicTable.Visible = true;
                }
            }
          
            attempts++;
        }

        // To check if AFI is written properly
        public void CheckAfiSts()
        {
            int temp = DC.Functionality;
            if ((DC.Functionality == 0) || (DC.Functionality == 3) && (DC.dAHolder[(int)DC.dAName.RenewalMode] == "M"))
            {
                DC.eas = 0xA2;
                DC.afi = 194;
                DC.reas = 0xA3;
                //  if (new ReaderL1().writeAFI(DC.CntNoTags) != 0)
                if (DC.secTypeSel.securityWriting(DC.CntNoTags) != 0)
                {
                    if (DC.connTypeSel.CheckAFI() == true)
                    {
                        DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrNotIss];
                        DC.ItemSts = false;
                        DC.ItemDueDate = null;
                        DC.Functionality = temp;
                        DC.ErrorLogFile(DC.ERRFILELOC, "The Book issue security Failed - " + DC.ItemId);
                    }
                }
                else
                {
                    DC.EmTypeSel.thumbIt();
                }
               
            }
            else if(DC.Functionality == 1)
            {
                DC.EmTypeSel.thumbIt();
            }
        }

        // Design New Row
        public void designNewRow()
        {
            dynamicTable.SuspendLayout();
            if (DC.holdSts == true)
            {
                DC.PrintId += DC.ItemId + ",";
                DC.PrintTitleId = DC.PrintTitleId.Concat(new[] { DC.TitleId }).ToArray();
                DC.PrintFine += DC.ItemDueDate + ",";
                DC.colSts[dynamicTable.RowCount] = 2;
                DC.popUpMsg += (sno + 1).ToString() + ")" + DC.ItemErr + "\r";
            }
            else if (DC.ItemSts == false)
            {
                DC.colSts[dynamicTable.RowCount] = 1;
                DC.popUpMsg += (sno + 1).ToString() + ")" + DC.ItemErr + "\r";
            }
            else
            {
                DC.PrintId += DC.ItemId + ",";
                DC.PrintTitleId = DC.PrintTitleId.Concat(new[] { DC.TitleId }).ToArray();
                DC.PrintFine += DC.ItemDueDate + ",";
            }
            DC.ItemErr = DC.ItemErr == null ? "-" : DC.ItemErr.Length > 20 ? DC.ItemErr.Substring(0, 18) + ".." : DC.ItemErr;
            //   dynamicTable.ScrollBars = ScrollBars.None;

            List<string> list = new List<string>();
            list.Add((++sno).ToString());
            if ((DC.dAHolder[(int)DC.dAName.IDDpRet] == "Y") && (DC.Functionality == 1))
            {
                if (DC.userName == null)
                    list.Add("-");
                else
                    list.Add(DC.userName.Length > 15 ? DC.userName.Substring(0, 13) + ".." : DC.userName);
            }
            list.Add(DC.ItemId);
            list.Add(DC.TitleId);
            if ((DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y") || (DC.Functionality != 1))
                list.Add(DC.ItemDueDate);
            list.Add(DC.ItemSts == false ? dpResultText[0] : dpResultText[1]);
            list.Add(DC.ItemErr);
            dynamicTable.Rows.Add(list.ToArray());
            try
            {
                dynamicTable.FirstDisplayedScrollingRowIndex = dynamicTable.FirstDisplayedScrollingRowIndex + 1;
            }
            catch
            {

            }
            this.labelNoOFboKS.Text = sno.ToString();
            dynamicTable.ResumeLayout();
        }

        // Title Adjust
        public float TitleAdjust()
        {
            float gap = 30F;
            if (DC.TitleId != null)
            {
                if(DC.TitleId.Length > 180)
                    DC.TitleId = DC.TitleId.Substring(0, 180);
            }
            return gap;
        }

        // On clicking ReturnHomePage
        private void buttonReturnHomePage_Click(object sender, EventArgs e)
        {
            tmrTable.Stop();
            // If library accounts clicked, go to home page as print is not required
            if ((DC.Functionality == 2) || (DC.dAHolder[(int)DC.dAName.ReturnPrintReceipt] == "Y"))
            {
                this.Close();
            }
            else
            {
                // Load the book transaction in Log file
                DC.ErrorLogFile(DC.DBLOGFILE, DC.dpID + " -" + DC.stringAccNo);
                DC.smsTypeSel.sendSms();
                DC.printTypeSel.Print();
                if (DC.dAHolder[(int)DC.dAName.Print] == "O")
                {
                }
                else
                    this.Close();
            }
        }

        // On clicking Print
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (DC.Functionality != 2)
            {
                new PrintL1().PrintFunctionality();
                if (myFormPrint != null)
                    myFormPrint.Close();
                myFormPrint = new FormPrint();
                myFormPrint.Show();
            }
            else
            {
                DC.Functionality = 3;
                if (myForm2 != null)
                    myForm2.Close();
                // Show Form2
                myForm2 = new FormMain2();
                // Show Form2
                myForm2.Show();
                this.Close();
            }
          
        }

        // On clicking yes button
        private void buttonYes_Click(object sender, EventArgs e)
        {
            DC.printTypeSel.PrintSub();
            this.Close();
        }

        // On clicking No button
        private void buttonNo_Click(object sender, EventArgs e)
        {
            // Close all the forms
            this.Close();
        }
      
        // To check if fine is present
        public void FineAmtChecking()
        {
            try
            {
                if (float.Parse(DC.PatronFineAmt) > 0.0)
                {
                    // If there is any fine, then make it visible and display the fine amount
                    this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.PatronFineAmt;
                    this.labelFineToBePaid.Visible = true;
                }
            }
            catch
            {

            }
        }

        public void logInLocDB()
        {
            /*LocalSql locSql = new LocalSql();
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if ((DC.Functionality == 0) && (DC.ItemSts == true))
            {
                if (!locSql.MySqlL1tion("INSERT INTO stats (patronid, bookid, issuedate) VALUES ('" + DC.dpID + "','" + DC.ItemId + "','" + time + "')", "Insert", 0))
                {
                    DC.ErrorLogFile(DC.ERRFILELOC,"Not inserted IssueStats in Database" + DC.dpID + DC.ItemId + time);
                }
            }
            else if((DC.Functionality == 1) && (DC.ItemSts == true))
                {
                    if (!locSql.MySqlL1tion("INSERT INTO stats (patronid, bookid, returndate) VALUES ('" + DC.dpID + "','" + DC.ItemId + "','" + time + "')", "Insert",0))
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,"Not inserted ReturnStats in Database" + DC.dpID + DC.ItemId + time);
                    }
                }*/
        }

        // On closing Form 3
        private void FormMain3_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrTable.Stop();
            tmrSet = true;
            DC.EmTypeSel.HideErrForm();
            if (myFormLoad != null)
                myFormLoad.Close();
            if (myFormPopUp != null)
                myFormPopUp.Close();
            DC.connTypeSel.EndPatronSession();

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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonReturnHomePage_Click_1(object sender, EventArgs e)
        {

        }
    }
}