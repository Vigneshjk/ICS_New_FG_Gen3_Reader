using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Globalization;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Data;

namespace _2CQR
{
    public partial class FormMain3 : Form
    {
        #region Declaration
        public System.Windows.Forms.Timer tmrTable = new System.Windows.Forms.Timer();
        public System.Windows.Forms.Timer tmrClose = new System.Windows.Forms.Timer();
        // Create a dynamic table
        TransDataGridView dynamicTable = new TransDataGridView();
        private bool tmrSet = false;
        private int timeLeft = 900;  // for QR code failed timer
        private string[] dpResultText = new string[2];
        int sno = 0;
        Font fonters;
        FormPopUp myFormPopUp;
        FormLoad myFormLoad = new FormLoad("Load");
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        private static extern int PostMessage(
        IntPtr hWnd, // handle to destination window 
        uint Msg, // message 
        uint wParam, // first message parameter 
        uint lParam // second message parameter 
        );
        public bool IsChecked { get; set; }
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        private static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, string data);
        [DllImport("User32.dll", EntryPoint = "FindWindow")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        private const int WM_PAYFINESUCCESS = 0x400 + 101;
        private const int WM_PAYFINEFAILED = 0x400 + 102;
        private const int WM_PAYFINEFAILEDDB = 0x400 + 103;
        private const int WM_PAYFINEPENDING = 0x400 + 104;
        private const int WM_PAYFINEERROR = 0x400 + 105;
   
        private int finepayattempt = 0;

        IntPtr ptrWnd = IntPtr.Zero;
        Thread payFineThread;
        private int payfineTmrStart = 0;
        private bool abort = true;
        PayFineReqVar finereq;

        public System.Windows.Forms.Timer tmrRefresh = new System.Windows.Forms.Timer();

        private static bool firstPrint = false;
        private string internalid;
        private int tmrcnt;
        private decimal totalFine;
        // Top of your Form class
        private bool isPaymentSuccess = false;
        #endregion

        // Field Constructor
        public FormMain3()
        {
            InitializeComponent();
            DoItFirst();
        }

        // Do It First Functionality
        public void DoItFirst()
        {
            if (!System.IO.File.Exists(DC.REPORTFILELOC))
                DC.ErrorLogFile(DC.REPORTFILELOC, ",PatronId,ItemId,Title,Overdue,Status,Remarks");
            this.WindowState = FormWindowState.Maximized;
            DC.temp = false;
            DC.RecEm = "";
            // Declare static variable
            DeclareStaticVar();
            // Button Visible
            ButtonVisibility();
            // Button Text
            ButtonText();
            //Button shape
            ButtonShape();
            dynamicTable.SuspendLayout();
            ImageLoading();
            // Initialize Dynamic table
            InitDynamicTable();
            // Image Loading
            dynamicTable.ResumeLayout();
            // Resize
            DC.resizeFlag = false;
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
            try
            {
                DC.PrintId = "";
                DC.PrintTitleId = new string[0];
                DC.PrintItemErr = new string[0];
                DC.PrintFine = "";
                DC.PrintFineAmount = "";
                DC.popUpMsg = "";
                DC.colSts = new int[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300001" + ex.ToString());
            }
        }

        // Button Visible
        public void ButtonVisibility()
        {
            try
            {
                // Check if extra button required
                if (DC.dAHolder[(int)DC.dAName.ReturnPrintReceipt] == "Y")
                {
                    this.buttonReturnHomePage.Location = new Point(700, 580);
                    this.buttonReturnHomePage.Size = new Size(80, 58);
                    this.buttonPrint.Visible = true;
                    this.buttonPrint.Location = new Point(614, 580);
                    this.buttonPrint.Size = new Size(80, 58);
                    if (DC.Functionality == 2)
                    {
                        if ((Convert.ToInt16(DC.dAHolder[(int)DC.dAName.ButtonVisible]) & 4) == 4)
                            this.buttonPrint.Visible = true;
                        else
                            this.buttonPrint.Visible = false;
                    }
                }
                if (DC.dAHolder[(int)DC.dAName.StudentNamePos] == "Left")
                {
                    this.labelStudentID.Location = new Point(19, 9);
                    this.labelStudentID.TextAlign = ContentAlignment.MiddleLeft;
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300002" + ex.ToString());
            }
        }

        // Button Text
        public void ButtonText()
        {

            try
            {
                if (DC.dAHolder[(int)DC.dAName.ChargedItemCnt] == "N")
                    this.labelChargedItemsCnt.Visible = false;
                TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
                DC.setFontTextColor(DC.dpLang, this.buttonPrint, (int)dpH.dpE.dpBut3Prt);
                DC.setFontTextColor(DC.dpLang, this.buttonReturnHomePage, (int)dpH.dpE.dpBut3RetHome);
                DC.setFontTextColor(DC.dpLang, this.labelChargedItemsCnt, (int)dpH.dpE.dpCrgItmCnt);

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
                    //if(DC.dAHolder[(int)DC.dAName.MeansOfComm] == "BNMIT" && DC.dAHolder[(int)DC.dAName.RenewalMode] == "M" && DC.RenewCheck == true)
                    string comm = DC.dAHolder[(int)DC.dAName.MeansOfComm];
                    string mode = DC.dAHolder[(int)DC.dAName.RenewalMode];

                    if ((comm == "BNMIT" || comm == "KohaAPI") && mode == "M" && DC.RenewCheck)
                    {
                        
                        DC.setFontTextColor(DC.dpLang, this.labelForm3Heading, (int)dpH.dpE.dpLab3HedRw);
                    }
                    else
                    {
                        DC.setFontTextColor(DC.dpLang, this.labelForm3Heading, (int)dpH.dpE.dpLab3HedI);
                    }
                    
                    DC.setFontTextColor(DC.dpLang, this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetail1, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetails2, (int)dpH.dpE.dpStuDep);
                    //  this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    if ((DC.dAHolder[(int)DC.dAName.CategorycodeLibrary]) == "N")
                    {
                        this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    }
                    else
                    {
                        this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower()) + "(" + DC.dpID + ")/" + "(" + DC.categorycode + ")\n" + DC.Library;

                    }
                    this.labelOtherDetail1.Text = DC.otherDetails[0];
                    this.labelOtherDetails2.Text = DC.otherDetails[1];
                    if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
                        this.labelChargedItemsCnt.Visible = false;
                    if (DC.dAHolder[(int)DC.dAName.showFineInIssue] == "Y")
                    {
                        if (DC.Functionality == 0)
                        {
                            if (float.Parse(DC.PatronFineAmt) > 0.0)
                            {
                                this.labelFineValueM3.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.PatronFineAmt;
                                this.labelFineValueM3.Visible = true;
                            }
                        }
                    }
                }
                else if (DC.Functionality == 1)
                {
                    // Display Heading
                    DC.setFontTextColor(DC.dpLang, this.labelForm3Heading, (int)dpH.dpE.dpLab3HedR);

                    if (DC.dAHolder[(int)DC.dAName.ReturnIDScreen] != "N")
                    {
                        DC.setFontTextColor(DC.dpLang, this.labelStudentID, (int)dpH.dpE.dpStuNam);
                        DC.setFontTextColor(DC.dpLang, this.labelOtherDetail1, (int)dpH.dpE.dpStuDep);
                        DC.setFontTextColor(DC.dpLang, this.labelOtherDetails2, (int)dpH.dpE.dpStuDep);
                        //   this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                        if ((DC.dAHolder[(int)DC.dAName.CategorycodeLibrary]) == "N")
                        {
                            this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                        }
                        else
                        {
                            this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower()) + "(" + DC.dpID + ")/" + "(" + DC.categorycode + ")\n" + DC.Library;

                        }
                        this.labelOtherDetail1.Text = DC.otherDetails[0];
                        this.labelOtherDetails2.Text = DC.otherDetails[1];
                        if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
                            this.labelChargedItemsCnt.Visible = false;
                    }
                    else
                    {
                        this.labelStudentID.Text = "";
                        this.labelOtherDetail1.Text = this.labelOtherDetails2.Text = "";
                        this.labelChargedItemsCnt.Visible = false;
                    }
                }
                else if (DC.Functionality == 2)
                {
                    // Display Heading, UserName, ChargedItems Count
                    DC.setFontTextColor(DC.dpLang, this.labelForm3Heading, (int)dpH.dpE.dpLab3HedPD);
                    DC.setFontTextColor(DC.dpLang, this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetail1, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetails2, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang, this.buttonPrint, (int)dpH.dpE.dpBut3PrtPD);
                    //  this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    if ((DC.dAHolder[(int)DC.dAName.CategorycodeLibrary]) == "N")
                    {
                        this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    }
                    else
                    {
                        this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower()) + "(" + DC.dpID + ")/" + "(" + DC.categorycode + ")\n" + DC.Library;

                    }
                    this.labelOtherDetail1.Text = DC.otherDetails[0];
                    this.labelOtherDetails2.Text = DC.otherDetails[1];

                    //   this.labelInfo.Visible = false;
                    FineAmtChecking();
                }
                else
                {
                    DC.setFontTextColor(DC.dpLang, this.labelForm3Heading, (int)dpH.dpE.dpLab3HedRw);
                    DC.setFontTextColor(DC.dpLang, this.labelStudentID, (int)dpH.dpE.dpStuNam);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetail1, (int)dpH.dpE.dpStuDep);
                    DC.setFontTextColor(DC.dpLang, this.labelOtherDetails2, (int)dpH.dpE.dpStuDep);

                   // this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    if ((DC.dAHolder[(int)DC.dAName.CategorycodeLibrary]) == "N")
                    {
                        this.labelStudentID.Text = DC.dpID + "-" + myTI.ToTitleCase(DC.userName.ToLower());
                    }
                    else
                    {
                        this.labelStudentID.Text = myTI.ToTitleCase(DC.userName.ToLower()) + "(" + DC.dpID + ")/" + "(" + DC.categorycode + ")\n" + DC.Library;

                    }
                    this.labelChargedItemsCnt.Visible = false;
                    this.labelOtherDetail1.Text = DC.otherDetails[0];
                    this.labelOtherDetails2.Text = DC.otherDetails[1];
                }
                if (DC.Functionality != 1 || (DC.Functionality == 1 && DC.dAHolder[(int)DC.dAName.ReturnIDScreen] == "Y"))
                {
                    if (DC.dAHolder[(int)DC.dAName.QPhoto] == "Y")
                    {
                        this.pictureBoxPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                        try { this.pictureBoxPhoto.Image = Image.FromFile(DC.PHOTOLOC + DC.dpID + ".jpg"); }
                        catch (Exception ex)
                        { }
                    }

                    else if (DC.dAHolder[(int)DC.dAName.QPhoto] == "B64")
                    {
                        this.pictureBoxPhoto.SizeMode = PictureBoxSizeMode.StretchImage;
                        try { this.pictureBoxPhoto.Image = Util.LoadImage(DC.tempPath); }
                        catch(Exception ex)
                        { }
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
                DC.setFontTextColor(DC.dpLang, this.buttonFineSubmit, (int)dpH.dpE.dpButPayviacash);
                DC.setFontTextColor(DC.dpLang, this.buttonpayviaQR, (int)dpH.dpE.dpButPayviaQR);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM31001:" + e.ToString());
            }
        }

        // Button Shape
        public void ButtonShape()
        {
            try
            { 
            if (DC.dAHolder[(int)DC.dAName.ButtonShape] == "Default")
            {
            }
            else
            {
                DC.GraphicRound(new GraphicsPath(), this.buttonPrint, false);
                DC.GraphicRound(new GraphicsPath(), this.buttonReturnHomePage, false);
            }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300003" + ex.ToString());
            }
        }

        // Init Dynamic Table
        public void InitDynamicTable()
        {
            try
            { 
            // Design the Table accordingly
            DynamicTableDesign(dynamicTable);
            // Create First Row
            DynamicTableFirstRowCreate(dynamicTable);
            // Add dynamic table to Form
            this.Controls.Add(dynamicTable);
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300004" + ex.ToString());
            }
        }

        // Design the Dynamic Table
        public void DynamicTableDesign(TransDataGridView dynamicTable)
        {
            try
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
            dynamicTable.Location = new System.Drawing.Point((int)(13), (int)(147));
            dynamicTable.Size = new System.Drawing.Size((int)(748), (int)(412));
            dynamicTable.Visible = false;
            dynamicTable.TabIndex = 20;
            dynamicTable.MouseClick += new MouseEventHandler(dynamicTable_MouseClick);
                dynamicTable.CellContentClick += new DataGridViewCellEventHandler(dynamicTable_CellContentClick);
               
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300005" + ex.ToString());
            }
        }

        // Create First Row
        public void DynamicTableFirstRowCreate(TransDataGridView dynamicTable)
        {
            try
            {
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed1], DC.dpLang[(int)dpH.dpE.dpTab3Hed1]);
                if (DC.Functionality == 1 && DC.dAHolder[(int)DC.dAName.IDDpRet] == "Y")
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
                /*old
                 *  else
                {
                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed7], DC.dpLang[(int)dpH.dpE.dpTab3Hed7]);
                    dpResultText[0] = DC.dpLang[(int)dpH.dpE.dpTab3ResOY];
                    dpResultText[1] = DC.dpLang[(int)dpH.dpE.dpTab3ResON];
                }
                dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dbTab3Hed8], DC.dpLang[(int)dpH.dpE.dbTab3Hed8]);

                 */
                else
                {

                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3Hed7], DC.dpLang[(int)dpH.dpE.dpTab3Hed7]);
                    dpResultText[0] = DC.dpLang[(int)dpH.dpE.dpTab3ResOY];
                    dpResultText[1] = DC.dpLang[(int)dpH.dpE.dpTab3ResON];
                   // if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha" &&
                     if( DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")
                    {
                        dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dpTab3AccFine], DC.dpLang[(int)dpH.dpE.dpTab3AccFine]);
                    }
                }

                if (DC.Functionality != 2)
                {
                    // Add the column when DC.Functionality is not equal to 2
                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dbTab3Hed8], DC.dpLang[(int)dpH.dpE.dbTab3Hed8]);
                }
                else if (DC.Functionality == 2 &&
   
                         DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "M")
                {
                    // Add the column when DC.Functionality is 2 and the other conditions are met
                    dynamicTable.Columns.Add(DC.dpLang[(int)dpH.dpE.dbTab3Hed8], DC.dpLang[(int)dpH.dpE.dbTab3Hed8]);
                }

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
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300006" + ex.ToString());
            }
        }

        // Mouse Click Event
        void dynamicTable_MouseClick(object sender, MouseEventArgs e)
        {
            if (DC.Functionality != 2)
            {
                try
                {
                    if (myFormPopUp != null)
                        myFormPopUp.Close();
                    if (DC.popUpMsg != "")
                    {
                        myFormPopUp = new FormPopUp();
                        myFormPopUp.Show();
                    }
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300001" + ex.ToString());
                }
            }
        }

        // Image Loading
        public void ImageLoading()
        {
            // Try Loading the Background Image
            try
            {
                // Load the Images
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG3." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
               // this.panel1.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG3." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonReturnHomePage.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButPrint." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonPrint.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButPrint0." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                // Load the images
                this.buttonYes.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButPTick." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonNo.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButPWrong." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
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
            try
            {
                // Initialize timer for doing issue and ret
                tmrTable.Interval = 10;
                tmrTable.Tick += new EventHandler(tmrTable_Tick);
                tmrSet = false;
                tmrTable.Start();
                tmrClose.Interval = 10;
                tmrClose.Tick += new EventHandler(tmrClose_Tick);
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300006" + ex.ToString());
            }

}
        private void tmrClose_Tick(object sender, EventArgs e)
        {
            tmrClose.Stop();
            this.Close();
        }
        // Timer Trigger Event
        private void tmrTable_Tick(object sender, EventArgs e)
        {
            try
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
                                DC.bookCheckerFlag = false;
                                if (new ReaderL1().getSelfServiceItemNo() == true)
                                {
                                    this.Enabled = false;
                                    myFormLoad.Show();
                                    DC.TitleId = "-";
                                    DC.ItemDueDate = "-";
                                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                                    DC.ItemSts = false;
                                    DC.holdSts = false;

                                    if (DC.bookCheckerFlag == true)
                                    {
                                        DC.ErrorLogFile(DC.ERRFILELOC, "authM3 - " + DC.reas);

                                        if (DC.connTypeSel.AuthenticateTrans())
                                        {
                                            CheckAfiSts(DC.curSerialNumber);
                                            DC.ErrorLogFile(DC.REPORTFILELOC, "," + DC.dpID + "," + DC.ItemId + "," + DC.TitleId + "," + DC.ItemDueDate + "," + DC.ItemSts + "," + DC.ItemErr + ",");
                                            if (DC.TitleId.Contains("&#124;"))
                                            {
                                                DC.TitleId = DC.TitleId.Replace("&#124;", "|");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DC.ItemSts = false;
                                        DC.connTypeSel.ItemInformation();
                                        DC.ItemDueDate = "-";
                                        DC.ItemErr = "Book Is Duplicate";
                                    }

                                    if (DC.Functionality != 1 && DC.connTypeSel.ItemInformation())
                                    {
                                    }

                                    designNewRow();
                                    DC.SoundTypeSel.PlaySound();
                                    this.Enabled = true;
                                    myFormLoad.Hide();
                                }
                            }
                        }
                        else
                        {
                            if (DC.opString != "")
                            {
                                if (this.Enabled == true)
                                {
                                    this.Enabled = false;
                                    myFormLoad.Show();
                                }

                                string[] temp = DC.opString.Split(new string[] { ";@" }, StringSplitOptions.None);
                                DC.ItemId = temp[0].Split('^')[0];
                                DC.TitleId = "-";
                                DC.ItemDueDate = "-";
                                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                                DC.ItemSts = false;
                                DC.holdSts = false;

                                string curSerialNo = temp[0].Split('^')[1];
                                string bookCheckerStatus = temp[0].Split('^')[3];

                                if (bookCheckerStatus == "True" || (DC.Functionality == 3))
                                {
                                    if ((DC.Functionality == 1 && Activatetag(curSerialNo) && DC.connTypeSel.AuthenticateTrans()) ||
                                        (DC.Functionality != 1 && DC.connTypeSel.AuthenticateTrans()))
                                    {
                                        if (DC.Functionality != 3 ||
                                            (DC.dAHolder[(int)DC.dAName.MeansOfComm] != "BNMIT" &&
                                             DC.dAHolder[(int)DC.dAName.RenewalMode] == "M"))
                                        {
                                            DC.serialNumber[0] = curSerialNo;
                                        }

                                        DC.CntNoTags = 0;
                                        CheckAfiSts(curSerialNo);
                                        DC.ErrorLogFile(DC.REPORTFILELOC, "," + DC.dpID + "," + DC.ItemId + "," + DC.TitleId + "," + DC.ItemDueDate + "," + DC.ItemSts + "," + DC.ItemErr + ",");
                                        DC.SoundTypeSel.PlaySound();
                                    }
                                    else
                                    {
                                        if (DC.ReverseSecurity == true)
                                            CheckAfiSts(curSerialNo);
                                    }
                                }
                                else
                                {
                                    DC.ItemSts = false;
                                    DC.connTypeSel.ItemInformation();
                                    DC.ItemDueDate = "-";
                                    DC.ItemErr = "Book Is Duplicate";
                                }

                                DC.ItemId = temp[0].Split('^')[0];
                                DC.TitleId = temp[0].Split('^')[2];
                                if (DC.TitleId.Contains("&#124;"))
                                {
                                    DC.TitleId = DC.TitleId.Replace("&#124;", "|");
                                }

                                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] != "KohaAPI" && DC.dAHolder[(int)DC.dAName.MeansOfComm] != "JSSLibSoft" &&
                                    DC.dAHolder[(int)DC.dAName.MeansOfComm] != "Nirmals" &&
                                    DC.dAHolder[(int)DC.dAName.MeansOfComm] != "NCIPAlli" &&
                                    DC.dAHolder[(int)DC.dAName.MeansOfComm] != "Patna" &&
                                    DC.dAHolder[(int)DC.dAName.MeansOfComm] != "BNMIT" &&
                                    DC.dAHolder[(int)DC.dAName.MeansOfComm] != "LNCT" &&
                                    DC.dAHolder[(int)DC.dAName.MeansOfComm] != "Oriental" && DC.dAHolder[(int)DC.dAName.MeansOfComm] != "NCIP_TCP" && DC.dAHolder[(int)DC.dAName.MeansOfComm] != "NCIPAlli" && DC.dAHolder[(int)DC.dAName.MeansOfComm] != "LawCollege")
                                {
                                    if (DC.Functionality != 1 && DC.connTypeSel.ItemInformation())
                                    {
                                    }
                                }

                                designNewRow();
                                DC.opString = DC.opString.Remove(0, temp[0].Length + 2);
                            }
                            else
                            {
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
                        DC.BookFine = "-";
                        DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                        DC.ItemSts = false;

                        if (DC.IssueBookDetails != null)
                        {
                            this.Enabled = false;
                            myFormLoad.Show();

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

                            this.Enabled = true;
                            myFormLoad.Hide();
                        }

                        if (DC.OverdueBookDetails != null)
                        {
                            this.Enabled = false;
                            myFormLoad.Show();
                            DC.ItemId = "";
                            DC.TitleId = "-";
                            DC.ItemDueDate = "-";
                            DC.ItemErr = "";
                            DC.ItemSts = true;

                            for (cnt1 = 0; cnt1 < DC.OverdueBookDetails.Length; cnt1++)
                            {
                                if (DC.connTypeSel.getLibAccOverdue(DC.OverdueBookDetails[cnt1]))
                                {
                                    designNewRow();
                                }
                            }

                            this.Enabled = true;
                            myFormLoad.Hide();
                        }

                        if (dynamicTable.RowCount == 0)
                        {
                            this.labelPatronNoBooksDisplay.Text = DC.dpLang[(int)dpH.dpE.dpErrNoBks];
                            this.labelPatronNoBooksDisplay.Visible = true;

                            if (DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "M")
                            {
                                int fine = 0;
                                if (int.TryParse(DC.PatronFineAmt, out fine) && fine > 0)
                                {
                                    this.buttonPayFineACL.Visible = true;
                                    this.labelFineToBePaid.Visible = true;
                                }
                                else
                                {
                                    this.buttonPayFineACL.Visible = false;
                                    this.labelFineToBePaid.Visible = false;
                                }
                            }
                            else
                            {
                                this.buttonPayFineACL.Visible = false;
                                this.labelFineToBePaid.Visible = false;
                            }
                        }
                        else
                            dynamicTable.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Exception in tmrTable_Tick: " + ex.ToString());
                this.Enabled = true;
                myFormLoad.Hide();
              //  MessageBox.Show("An error occurred while processing. Please check the logs.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tmrSet = false; // reset flag to allow next execution
            }
        }
    
        public void CheckAfiSts(string serialno)
        {
            if (DC.Functionality == 0)
            {
                DC.eas = 0xA2;
                DC.afi = 194;
                DC.reas = 0xA3;
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckAfiSts01 - " + DC.reas);

                //   if (new ReaderL1().writeAFI(serialno) != 0)
                if (DC.secTypeSel.securityWriting(serialno) != 0)
                {
                    DC.connTypeSel.CheckAFI();
                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrNotIss];
                    DC.ItemSts = false;
                    DC.ItemDueDate = null;
                    DC.ErrorLogFile(DC.ERRFILELOC, "The Book issue security Failed - " + DC.ItemId);
                }
                else
                {
                    DC.EmTypeSel.thumbIt();
                    DC.ErrorLogFile(DC.ERRFILELOC, "CheckAfiSts0 - " + DC.reas);

                }
            }
            else if (DC.Functionality == 1)
            {
                if (DC.ReverseSecurity == true)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "CheckAfiSts1 - " + DC.reas);

                    DC.eas = 0xA2;
                    DC.afi = 194;
                    DC.reas = 0xA3;
                   // if (new ReaderL1().writeAFI(serialno) != 0)
                   if(DC.secTypeSel.securityWriting(serialno)!=0)
                    {
                        DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrNotIss];
                        DC.ItemSts = false;
                        DC.ItemDueDate = null;
                        DC.ErrorLogFile(DC.ERRFILELOC, "The Book security Failed - " + DC.ItemId);
                    }
                    DC.ReverseSecurity = false;
                }
                else
                {
                    DC.EmTypeSel.thumbIt();
                    DC.ErrorLogFile(DC.ERRFILELOC, "CheckAfiSts10 - " + DC.reas);

                }
            }
        }

        public bool Activatetag(string sno)
        {
            DC.eas = 0xA3;
            DC.afi = 7;
            DC.reas = 0xA2;
            DC.afiNalsar = 1;
            DC.afiUOK = 158;
            return (DC.secTypeSel.securityWriting(sno) == 0 ? true : false);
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
              //  DC.PrintFine += DC.ItemDueDate + ",";
                DC.PrintItemErr = DC.PrintItemErr.Concat(new[] { DC.ItemErr }).ToArray();
                //  DC.PrintItemErr = DC.PrintItemErr.Concat(new[] { DC.BookFine }).ToArray();

                DC.colSts[dynamicTable.RowCount] = 2;
                DC.popUpMsg += (sno + 1).ToString() + ")" + DC.ItemErr + "\r";
            }
            else if (DC.ItemSts == false && DC.Functionality != 2)
            {
                DC.colSts[dynamicTable.RowCount] = 1;
                DC.popUpMsg += (sno + 1).ToString() + ")" + DC.ItemErr + "\r";
            }
            else
            {
                DC.PrintId += DC.ItemId + ",";
                DC.PrintTitleId = DC.PrintTitleId.Concat(new[] { DC.TitleId }).ToArray();
                DC.PrintFine += DC.ItemDueDate + ",";
                if (DC.ItemErr == "" && DC.Functionality==2 && DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")
                {
                    DC.ItemErr = "Rs: 0";
                }
                else if (DC.ItemErr == "" && DC.Functionality == 2 && DC.dAHolder[(int)DC.dAName.FineInRemarks] == "N")
                {
                    DC.ItemErr = "-";
                }
                else if (DC.ItemErr == "")
                {
                    DC.ItemErr = "-";
                }

                DC.ItemErr_FullText = DC.ItemErr;


                if (DC.Functionality == 2 && DC.ItemSts == false)
                {
                    DC.colSts[dynamicTable.RowCount] = 1;
                    DC.popUpMsg += (sno + 1).ToString() + ")" + DC.ItemErr + "\r";
                }

            }

            DC.ItemErr_FullText = DC.ItemErr;// == null ? "-" : DC.ItemErr.Length > 20 ? DC.ItemErr.Substring(0, 18) + ".." : DC.ItemErr;
            if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y" && DC.Functionality==2)
            {
                DC.PrintItemErr = DC.PrintItemErr.Concat(new[] { DC.BookFine }).ToArray();
            }
            else
            {
                DC.PrintItemErr = DC.PrintItemErr.Concat(new[] { DC.ItemErr }).ToArray();
            }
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
            // Check if ItemDueDate should be added
            if ((DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y") || (DC.Functionality != 1))
            {
                if (DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] == "Y" && DC.Functionality == 0)
                {
                    // Parse the DC.manualduedates JSON to check if it contains the current DC.ItemId
                    JObject manualDueDates = JObject.Parse(string.IsNullOrEmpty(DC.manualduedates) ? "{}" : DC.manualduedates);

                    if (manualDueDates.ContainsKey(DC.ItemId))
                    {
                        // Get the number of days from the JSON for the current ItemId
                        int daysToAdd = int.Parse(manualDueDates[DC.ItemId]?.ToString());

                        // Calculate the new due date based on the current day + daysToAdd
                        DateTime newDueDate = DateTime.Now.AddDays(daysToAdd);
                        string formattedDueDate = newDueDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                        // Call the UpdateManualDueDate method with the new due date
                        bool isSuccessful = DC.sipVariantTypeSel.UpdateManualDueDate(DC.dpID, DC.ItemId, formattedDueDate);

                        if (isSuccessful)
                        {
                            DC.ItemDueDate = newDueDate.ToString("dd/MM/yy", CultureInfo.InvariantCulture);

                            // Add the new due date to the list in the specified format
                            list.Add(DC.ItemDueDate);
                        }
                        else
                        {
                            list.Add(DC.ItemDueDate);
                            string newMessage = " Error in Update ManualDueDate\r";
                            // Check if the message already exists in DC.popUpMsg
                            if (!DC.popUpMsg.Contains(newMessage))
                            {
                                // If not, add it to DC.popUpMsg
                                DC.popUpMsg += newMessage;
                            }
                            popuperr();
                            DC.ErrorLogFile(DC.ERRFILELOC, "Error in UpdateManualDueDate : " + DC.dpID + " BK: " + DC.ItemId);

                            //return;
                        }
                    }
                    else
                    {
                        list.Add(DC.ItemDueDate);
                    }
                }
                else if (DC.dAHolder[(int)DC.dAName.ReturnFineDp] == "Y")
                {
                    // If ScanReqScManualDueDate is not "Y", use the existing ItemDueDate
                    list.Add(DC.ItemDueDate);
               }
            }            
            list.Add(DC.ItemSts == false ? dpResultText[0] : dpResultText[1]);// overdueyesno
            if (DC.Functionality != 2)
            {
                list.Add(DC.ItemErr);//remarks
            }
            //if (DC.Functionality == 2)
            if (DC.Functionality == 2 &&
        DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A" && DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")

            {
                list.Add(DC.BookFine);
            }
           else if (DC.Functionality == 2 &&
               
               DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "M")
            {
                list.Add(DC.ItemErr);
            }
            dynamicTable.Rows.Add(list.ToArray());
           
            if (DC.Functionality == 2 &&
         
          DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")

            {
                if (dynamicTable.Columns[DC.dpLang[(int)dpH.dpE.dpTab3AccFineCB]] == null)
                {
                    DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();

                    checkBoxColumn.Name = DC.dpLang[(int)dpH.dpE.dpTab3AccFineCB];
                    checkBoxColumn.TrueValue = true;
                    checkBoxColumn.FalseValue = false;
                    dynamicTable.Columns.Insert(6, checkBoxColumn);

                }
                if (DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")
                {
                    DC.PatronFineAmtTemp = "0";
                    this.labelFineToBePaid.Visible = true;
                    this.buttonPayFineACL.Visible = true;
                    this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + "0";
                    DC.ErrorLogFile(DC.ERRFILELOC, "labelfine" + this.labelFineToBePaid.Text);
                }
            }
           // if (DC.Functionality == 2)
                if (DC.Functionality == 2 && DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y" &&
                DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")

            {
                bool hasFine = false;

                if (dynamicTable.Rows.Count > 0)
                {
                    // Check each row for a fine value greater than 0
                    foreach (DataGridViewRow row in dynamicTable.Rows)
                    {
                        string Finevalue = row.Cells[DC.dpLang[(int)dpH.dpE.dpTab3AccFine]].Value.ToString();

                        if (Finevalue != "Rs:0")
                        {
                            hasFine = true;
                            break; // Exit loop as soon as a fine greater than 0 is found
                        }
                    }

                    // Set visibility based on whether any fine value is greater than 0
                    this.buttonPayFineACL.Visible = hasFine;
                    this.labelFineToBePaid.Visible = hasFine;
                }
                else
                {
                    // If there are no rows, hide the button and label
                    this.buttonPayFineACL.Visible = false;
                    this.labelFineToBePaid.Visible = false;
                }
            }

            if (DC.Functionality == 0 || DC.Functionality == 1 || DC.Functionality == 3)
                DC.logtypesel.logdata("");
            try
            {
                dynamicTable.FirstDisplayedScrollingRowIndex = dynamicTable.FirstDisplayedScrollingRowIndex + 1;
            }
            catch
            {

            }
            dynamicTable.ResumeLayout();
            this.buttonReturnHomePage.Focus();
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
            try
            {
                tmrTable.Stop();
                pictureBoxQRCode.Visible = false;
                DC.errMsg = "";
                pictureBoxSuccessFail.Visible = false;
                panelFine.Visible = false;
                panelOtherFine.Visible = false;
                if (DC.dAHolder[(int)DC.dAName.ReturnPrintReceipt] == "Y")
                {
                    tmrClose.Start();
                }
                else
                {
                    // Load the book transaction in Log file
                    DC.ErrorLogFile(DC.DBLOGFILE, DC.dpID + " -" + DC.stringAccNo);
                    DC.smsTypeSel.sendSms();
                    bool printRequired = DC.dAHolder[(int)DC.dAName.PrintCustomisation] == "Y";
                    string printOption = DC.dAHolder[(int)DC.dAName.Print];

                    if (printRequired)
                    {
                         HandlePrintByFunctionality(DC.Functionality, printOption);
                     
                    }
                    else
                    {
                        DC.printTypeSel.Print();
                        CheckPrintOption(printOption);
                     
                    }
                }

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300008" + ex.ToString());
            }
        }

        // private List<string> checkedItemIds = new List<string>();
        private List<Tuple<string, string>> checkedItemIds = new List<Tuple<string, string>>();
        private void dynamicTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dynamicTable.SuspendLayout();
                pictureBoxSuccessFail.Visible = false;
                string fineString = dynamicTable.Rows[e.RowIndex].Cells[5].Value?.ToString() ?? "Rs:0";

                // Parse the fine amount from the string
                string fineValueStr = fineString.Replace("Rs:", "").Trim(); // Remove "Rs:" and trim any spaces
                decimal fineAmount = 0;
                decimal.TryParse(fineValueStr, out fineAmount);
                if (fineAmount == 0)
                {
                    // Reset the checkbox value to false if it is currently true
                    dynamicTable.Rows[e.RowIndex].Cells[6].Value = false;
                    return; // Exit the method since no further processing is needed
                }
                // Get the current patron fine from DC.PatronFineAmt
                decimal patronFine = 0;
                bool isChecked = dynamicTable.Rows[e.RowIndex].Cells[6].Value is bool value && value;

                if (DC.PatronFineAmtTemp == null)
                {
                    DC.PatronFineAmtTemp = "0";
                }
                

                decimal temper = 0;
                decimal.TryParse(DC.PatronFineAmtTemp, out temper); // Use PatronFineAmtTemp for further calculations

                // Update total fine based on the checked state
                if (!isChecked)
                {
                    dynamicTable.Rows[e.RowIndex].Cells[6].Value = true; // Set as checked
                    temper += fineAmount; // Add fine if checked
                }
                else
                {
                    dynamicTable.Rows[e.RowIndex].Cells[6].Value = false; // Set as unchecked
                    temper -= fineAmount; // Subtract fine if unchecked
                }

                // Update the DC.PatronFineAmtTemp with the new temper value to persist the updated fine amount
                DC.PatronFineAmtTemp = temper.ToString();

                // Update the label based on the new value of temper
                if (temper > 0)
                {
                    DC.FineValue = temper.ToString();
                    this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.FineValue;
                }
                else
                {
                    // Show "No Outstanding fines" if temper is 0 or less
                    this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + "0";
                    temper = 0; // Ensure the temper is set to 0
                }
                 // Only update checkedItemIds once after the checkbox has been checked or unchecked
                UpdateCheckedItemIds();
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., logging)
                DC.ErrorLogFile(DC.ERRFILELOC, "An error occurred: " + ex.Message);
            }
            finally
            {
                dynamicTable.ResumeLayout();
            }
        }

        // Separate method to update checked item IDs
        private void UpdateCheckedItemIds()
        {
            checkedItemIds.Clear(); // Clear the list first before adding the checked items

            for (int i = 0; i < dynamicTable.Rows.Count; i++)
            {
                bool isChecked = dynamicTable.Rows[i].Cells[6].Value != null && (bool)dynamicTable.Rows[i].Cells[6].Value;
                string itemId = dynamicTable.Rows[i].Cells[1].Value?.ToString(); // Assuming ItemID is in the 1st column
                string bookFine = dynamicTable.Rows[i].Cells[5].Value?.ToString(); // Assuming ItemID is in the 1st column
                bookFine = bookFine.Replace("Rs:", "").Trim(); // Remove "Rs:" and trim any spaces

                // If the checkbox is checked, add the ItemID to the list
                if (isChecked)
                {
                    checkedItemIds.Add(new Tuple<string, string>(itemId, bookFine));
                }
            }
        }

        private void HandlePrintByFunctionality(int functionality, string printOption)
        {
            // string[] functionalityPrintOptions = { "IssuePrint", "ReturnPrint", "RenewalPrint", "AccountPrint" };
            DC.dAName[] functionalityPrintOptions =
            {
        DC.dAName.IssuePrint,
        DC.dAName.ReturnPrint,
        DC.dAName.AccountPrint,
        DC.dAName.RenewalPrint,
       
    };
            //if (DC.dAHolder[(int)DC.dAName.GetValue(functionalityPrintOptions[functionality])] == "Y")
            if (DC.dAHolder[(int)functionalityPrintOptions[functionality]] == "Y")
            {
                DC.printTypeSel.Print();
                CheckPrintOption(printOption);
            }
            else
            {
                // DC.printTypeSel = new NoPrint();
                this.Close();
            }
        }

        private void CheckPrintOption(string printOption)
        {
            if (printOption == "O")
            {
                this.panel2.Visible = true;
            }
            else
            {
                tmrClose.Start();
            }
        }
        // On clicking Print
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (DC.Functionality != 2)
                {
                    if (DC.dAHolder[(int)DC.dAName.PrintACL] == "Y")
                    {
                        DC.printTypeSel = new OptionPrint();
                    }
                    else
                    {
                        DC.printTypeSel.PrintSub();
                    }
                  //  new PrintL1().PrintFunctionality();
                    /*   if (myFormPrint != null)
                           myFormPrint.Close();
                       myFormPrint = new FormPrint();
                       myFormPrint.Show();*/
                    tmrClose.Start();
                }
                else
                {
                    DC.Functionality = 3;
                    DC.notify = "FormMain2";
                    this.Close();
                }

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300007" + ex.ToString());
            }
            pictureBoxQRCode.Visible = false;
            pictureBoxSuccessFail.Visible = false;
        }

        // On clicking yes button
        private void buttonYes_Click(object sender, EventArgs e)
        {
            if (DC.Functionality == 0 && (DC.dAHolder[(int)DC.dAName.ScanReqScManualDueDate] == "Y"))
            {
                DC.PrintFine = string.Empty; // Initialize if necessary

                foreach (DataGridViewRow row in dynamicTable.Rows)
                {
                    // Example condition to check for rows with due dates
                    if (row.Cells[DC.dpLang[(int)dpH.dpE.dpTab3Hed4]].Value != null && row.Cells[DC.dpLang[(int)dpH.dpE.dpTab3Hed6]].Value.ToString() != DC.dpLang[(int)dpH.dpE.dpTab3ResIF])
                    {
                        string dueDate = row.Cells[DC.dpLang[(int)dpH.dpE.dpTab3Hed4]].Value.ToString();
                        DC.PrintFine += dueDate + ","; // Append due date to PrintFine
                    }
                }
            }
            DC.smsTypeSel.sendSms();  
            DC.printTypeSel.PrintSub();
            //if (DC.Functionality == 2)
            //{
            //   // float temper = float.Parse(DC.TotalFineAmount) - float.Parse(DC.TotalBookFine);
            //    //new PrintL1().PrintFeeReceipt(DC.TotalFineAmount, DC.TotalBookFine, temper.ToString());
            //    DC.printTypeSel.PrintSub();
            //}
            //else
            //{
            //    DC.printTypeSel.PrintSub();
            //}
            this.Close();
        }

        // On clicking No button
        private void buttonNo_Click(object sender, EventArgs e)
        {
            try
            {
                // Close all the forms
                this.Close();
            }
            catch(Exception ex)
            {

            }
        }
      
        // To check if fine is present
        public void FineAmtChecking()
        {
            try
            {
                if (DC.Functionality == 2)
                {
                    if (float.Parse(DC.PatronFineAmt) > 0.0 &&
    (DC.dAHolder[(int)DC.dAName.PayFine] == "Y" || DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y"))
                    {
                        if(DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")
                        {
                           // DC.PatronFineAmt = "0";
                           //this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.PatronFineAmt;
                            if (DC.dAHolder[(int)DC.dAName.OtherBookFine] == "Y")
                            {
                                DC.sipVariantTypeSel.getOtherBookFine();
                                this.panelOtherFine.Visible = true;
                                this.labelOtherBooksFine.Text = DC.dpLang[(int)dpH.dpE.dpPatOtherBooksFine] + DC.OtherBooksFine;
                            }
                        }
                        else
                        {
                            this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.PatronFineAmt;
                        }
                        // If there is any fine, then make it visible and display the fine amount
                        if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "Oriental")
                        {
                            this.labelFineToBePaid.Visible = true;
                            this.buttonPayFineACL.Visible = false;
                        }
                        else
                        {
                            this.labelFineToBePaid.Visible = true;
                            this.buttonPayFineACL.Visible = true;
                        }
                        
                    }
                }
            }

            catch(Exception ex)
            {

            }
        }

        // On closing Form 3
        private void FormMain3_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrTable.Stop();
            tmrClose.Stop();
            tmrSet = true;
            DC.EmTypeSel.HideErrForm();
            if (myFormLoad != null)
                myFormLoad.Close();
            if (myFormPopUp != null)
                myFormPopUp.Close();
            DC.connTypeSel.EndPatronSession();
            tmrSet = true;
            try
            {
                if (DC.payment_sts != "PENDING" && finereq != null)
                {
                    DemoSql sql = new DemoSql();
                    DC.Sqlsts = false;

                    sql.sqlFunction("Insert into payment (cardnumber,name,fine,paymentid,payment_sts,last_modified_at,last_modified_by) values ('" + DC.dpID + "',N'" + DC.userName + "',N'" + finereq.fine.ToString() + "','" + finereq.paymentid?.ToString() + "','" + DC.payment_sts + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "')", "Insert");

                }
            }
            catch (Exception ex)
            {

            }
            if (payfineTmrStart != 0)
                DC.ErrorLogFile(DC.FINELOC, "Closed:Screen");
            abort = false;
            if (payFineThread != null && payFineThread.IsAlive)
            {
                payFineThread.Join(2000);
                payFineThread.Abort();
            }
            DC.manualduedates = "{}";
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

        public string LookUp()
        {
            string input = "Overdue";          
            return "04";
        }

        private void buttonPayFineACL_Click(object sender, EventArgs e)
        {
            try
            {
                if (DC.dAHolder[(int)DC.dAName.PayFine] == "Y" && DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A")
                {
                    this.buttonPayFineACL.Enabled = true;
                    panelFine.Visible = false;
                  //  DC.payment_mode = "Cash";
                    PaymentFine(DC.PatronFineAmtTemp);
                }

                 if ((DC.dAHolder[(int)DC.dAName.PayFine] == "Y" &&
     DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "M") &&
     DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y")
                {
                    this.buttonpayviaQR.Enabled = true;
                    this.buttonpayviaQR.BackColor = System.Drawing.Color.Transparent;
                    this.buttonFineSubmit.Enabled = true;
                    this.buttonFineSubmit.BackColor = System.Drawing.Color.Transparent;
                    this.textBoxFineAmount.Focus();
                    // this.comboBoxFeeType.Text = "Overdue";
                    this.panelFine.Visible = true;
                    this.textBoxFineAmount.Text = DC.PatronFineAmt;
                }
                if ((DC.dAHolder[(int)DC.dAName.PayFine] == "Y" &&
   DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "M") &&
   DC.dAHolder[(int)DC.dAName.QRPayfine] == "N")
                {
                    this.textBoxFineAmount.Focus();
                    this.panelFine.Visible = true;
                    this.buttonpayviaQR.BackColor = System.Drawing.Color.Transparent;
                    this.textBoxFineAmount.Text = DC.PatronFineAmt;
                    this.buttonFineSubmit.BackColor = System.Drawing.Color.Transparent;

                    this.buttonFineSubmit.Enabled = true;
                    this.buttonpayviaQR.Enabled = false;
                    this.textBoxFineAmount.Focus();
                    //this.panelFine.Visible = true;
                    //this.textBoxFineAmount.Text = DC.PatronFineAmt;
                    this.textBoxFineAmount.Enabled = true;

                }
                    if (DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y") { 
                    if (DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y" && DC.dAHolder[(int)DC.dAName.PayFine] == "N" && DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "M")
                    {
                        this.textBoxFineAmount.Focus();
                        this.panelFine.Visible = true;
                        this.textBoxFineAmount.Text = DC.PatronFineAmt;
                        this.buttonFineSubmit.Enabled = false;
                        this.buttonpayviaQR.Enabled = true;
                        //this.textBoxFineAmount.Focus();
                        //this.panelFine.Visible = true;
                        this.textBoxFineAmount.Text = DC.PatronFineAmt;
                        this.textBoxFineAmount.Enabled = true;
                       }
                    }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300010" + ex.ToString());
            }
        }

        private void PaymentFine(string patronFineAmt)
        {
            if (float.TryParse(patronFineAmt, out float parsedFineAmt) && parsedFineAmt == 0)
            {
                MessageBox.Show("Please select at least one field for payment.");
                return;
            }

            float n;
            if (!float.TryParse(DC.PatronFineAmt, out n))
            {
                MessageBox.Show("Enter Valid Number");
                this.textBoxFineAmount.Text = "";
                return;
            }

            string transactionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            DemoSql sql = new DemoSql();
            DC.Sqlsts = false;

            int checkedCount = 0;

            for (int i = 0; i < dynamicTable.Rows.Count; i++)
            {
                bool isChecked = dynamicTable.Rows[i].Cells[6].Value != null &&
                                 (bool)dynamicTable.Rows[i].Cells[6].Value;

                if (isChecked)
                {
                    checkedCount++;
                }
            }

            if (checkedCount == 0)
            {
                MessageBox.Show("Please select at least one fine to pay.");
                return;
            }

            DC.ErrorLogFile(DC.ERRFILELOC, "MultiplePaymentInitiate: count:" + checkedCount);

            ProcessMultiplePayments(n, sql, transactionTime);
        }

    
        private void ProcessMultiplePayments(float n, DemoSql sql, string transactionTime)
        {
            UpdateCheckedItemIds();
           
            float totalBookFine = 0;
            DC.TotalFineAmount = DC.PatronFineAmt;

            foreach (var item in checkedItemIds)
            {
                if (float.TryParse(item.Item2, out float bookFineValue))
                {
                    totalBookFine += bookFineValue;
                }
            }

            bool isQRPay = DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y";

            if (isQRPay)
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    DC.payment_sts = "PENDING";

                    this.textBoxFineAmount.Enabled = false;
                    this.buttonFineSubmit.Enabled = false;
                    this.buttonpayviaQR.Enabled = false;
                    this.buttonpayviaQR.BackColor = Color.Green;

                    float fine = totalBookFine;

                    if (fine > float.Parse(DC.PatronFineAmt))
                    {
                        MessageBox.Show("Fine amount is greater than fine");
                        return;
                    }
                    else if (fine <= 0)
                    {
                        MessageBox.Show("Enter a valid fine amount.", "Invalid Amount",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    finereq = DC.PayFineTypeSel.IsFineChecking(fine);

                    if (finereq.status)
                    {
                        DC.ErrorLogFile(DC.FINELOC,
                            $"QRGeneration:Initiated.Cardnumber:{DC.dpID}.Fine:{fine}.PaymentId:{finereq.paymentid}");

                        DC.payment_sts = "QRCode_Initiated";

                        if (OpenQrCodePicBox(finereq.qrPath))
                        {
                            DC.ErrorLogFile(DC.FINELOC,
                                $"QRGeneration:Success:{DC.dpID}.Fine:{fine}.PaymentId:{finereq.paymentid}");

                            payfineTmrStart = 1;
                        }
                        else
                        {
                            //DC.payment_sts = "QRCodeInitiated_Failed";
                            //SetFineLabelText("Error Occurs");

                            DC.ErrorLogFile(DC.FINELOC, "QRCodeInitiated_FailedAutoatic:Failed:" + DC.dpID + ".Name" + DC.userName + ".Fine:" + fine.ToString() + ".PaymentId:" + finereq.paymentid);
                            DC.payment_sts = "QRCodeInitiated_Failed";
                            SetFineLabelText("QR failed");
                        }
                    }
                    else
                    {
                        //DC.payment_sts = "QRCodeInitiated_Failed";
                        //SetFineLabelText("Error Occurs");

                        DC.ErrorLogFile(DC.FINELOC, "QRCodeInitiated_FailedAutomaticFinrReqFalse:Failed:" + DC.dpID + ".Name" + DC.userName + ".Fine:" + fine.ToString() + ".PaymentId:" + finereq.paymentid);
                        DC.payment_sts = "QRCodeInitiated_Failed";
                        SetFineLabelText("QR failed");
                    }
                }
                catch (Exception ex)
                {
                    //this.labelFineToBePaid.Text = "Error Occurs";
                    DC.payment_sts = "QRCodeInitiated_Error";
                    DC.ErrorLogFile(DC.ERRFILELOC, $"QR Payment Error: {ex}");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
            {
                if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")
                {
                    //HandleSpPaymentsForItems(sql, transactionTime);
                    isPaymentSuccess = HandleSpPaymentsForItems(sql, transactionTime);
                }
            }

            //   if (DC.dAHolder[(int)DC.dAName.FineFeeReceipt] == "Y")
            // ✅ PRINT ONLY IF SUCCESS
            if (isPaymentSuccess && DC.dAHolder[(int)DC.dAName.FineFeeReceipt] == "Y")
            {
                if (DC.FineValue == null)
                {
                    DC.FineValue = "0";
                }

                //MessageBox.Show("Fine amount of Rs:" + totalBookFine.ToString() + " is paid successfully");

                decimal fineAmountFromPatron = 0;
                decimal calculatedTotalBookFine = 0;

                decimal.TryParse(DC.TotalFineAmount, out fineAmountFromPatron);
                decimal.TryParse(totalBookFine.ToString(), out calculatedTotalBookFine);

                decimal outstandingFineAmount = fineAmountFromPatron - calculatedTotalBookFine;

                string outstandingValue = outstandingFineAmount.ToString();

                new PrintL1().PrintFeeReceipt(
                    DC.TotalFineAmount,
                    totalBookFine.ToString(),
                    outstandingValue);

                DC.PatronFineAmt = outstandingValue;
            }
        }

        
        private bool HandleSpPaymentsForItems(DemoSql sql, string transactionTime)
        {
            bool allSuccess = true; // ✅ Track overall status

            foreach (var item in checkedItemIds)
            {
                string itemId = item.Item1;
                string bookFine = item.Item2;

                DC.ItemId = itemId;
                DC.BookFine = bookFine;

                DC.ErrorLogFile(DC.ERRFILELOC,
                    "SpPaymentInitiate: " + DC.ItemId + "  " + DC.BookFine);

                bool status = false;

                // OLD SIP PAYMENT (Koha special case)
                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha" &&
                    DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")
                {
                    status = DC.sipVariantTypeSel.getSpPayment();
                }
                else
                {
                    // NEW API PAYMENT
                    status = DC.connTypeSel.FinePayment(
                                LookUp(),
                                DC.BookFine,
                                DC.dpID,
                                DC.ItemId,
                                DC.Systemname);
                }

                if (status)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC,
                        "SpPaymentSuccess: " + DC.ItemId + "  " + DC.BookFine);

                    UpdateBookFine(itemId);

                    InsertFineLog(
                        sql,
                        transactionTime,
                        DC.PatronFineAmt,
                        DC.BookFine,
                        0,
                        DC.ItemId);
                }
                else
                {
                    allSuccess = false; // ❌ Mark failure
                    this.labelFineToBePaid.Font = new Font(
       this.labelFineToBePaid.Font.FontFamily,
       20,
      this.labelFineToBePaid.Font.Style
  );
this.labelFineToBePaid.Text = DC.ItemErr;
DC.ErrorLogFile(DC.ERRFILELOC,
    $"SpPayment failed for Item ID: {DC.ItemId}. Error: {DC.ItemErr}");
                }
            }

            return allSuccess; // ✅ FINAL RESULT
        }
    
        private void UpdateBookFine(string itemid)
        {
            // Iterate through all rows in the dynamicTable
            foreach (DataGridViewRow row in dynamicTable.Rows)
            {
                string rowItemId = row.Cells[1].Value?.ToString(); // Assuming itemid is in the second column

                if (rowItemId == itemid)
                {
                    // If the row matches the provided itemid, set the fine to Rs:0 and uncheck the checkbox
                    row.Cells[5].Value = "Rs:0"; // Assuming fine is in the 6th column
                    row.Cells[6].Value = false;  // Uncheck the checkbox (assuming it's in the 7th column)

                    // Enable the button for paying fine
                    this.buttonPayFineACL.Enabled = true;
                }
            }

            // Now check if any row still has an outstanding fine
            bool hasOutstandingFine = false;

            foreach (DataGridViewRow row in dynamicTable.Rows) // Assuming this is dynamicTable
            {
                // Check if the value in column 5 (fine amount) is not equal to "Rs:0"
                if (row.Cells[5].Value != null && row.Cells[5].Value.ToString() != "Rs:0")
                {
                    hasOutstandingFine = true;
                    break;
                }
            }

            // Show appropriate message based on outstanding fines
            if (hasOutstandingFine)
            {
                // Check if the checkbox in column 6 is unchecked
                bool allUnchecked = true;
                foreach (DataGridViewRow row in dynamicTable.Rows)
                {
                    if (row.Cells[6].Value is bool isChecked && isChecked)
                    {
                        allUnchecked = false;
                        break;
                    }
                }
                if (allUnchecked)
                {
                    if (this.labelFineToBePaid.InvokeRequired)
                    {
                        this.labelFineToBePaid.Invoke(new MethodInvoker(delegate
                        {
                            this.labelFineToBePaid.Text = "Select a checkbox for further pay";
                            this.labelFineToBePaid.Font = new Font(this.labelFineToBePaid.Font.FontFamily, 20, this.labelFineToBePaid.Font.Style);
                        }));
                    }
                    else
                    {
                        this.labelFineToBePaid.Text = "Select a checkbox for further pay";
                        this.labelFineToBePaid.Font = new Font(this.labelFineToBePaid.Font.FontFamily, 20, this.labelFineToBePaid.Font.Style);
                    }

                    DC.PatronFineAmtTemp = "0";
                    // DC.PatronFineAmt = "0";
                }

            }
            else
            {
                this.labelFineToBePaid.Text = "No Outstanding fine";
                DC.PatronFineAmtTemp = "0";
            }
        }

        private void InsertFineLog(DemoSql sql, string transactionTime, string totalamount, string n, float temper, string itemId)
        {
            sql.sqlFunction("Insert into ICSFineLog (patronid, patronname, transtime, username, accessionno, fineamount, feepaid, outdue) values ('" +
                            DC.dpID + "', N'" +
                            DC.userName + "', N'" +
                            transactionTime + "', '" +
                            DC.Systemname + "', '" +
                            (string.IsNullOrEmpty(itemId) ? "-" : itemId) + "', '" +
                            totalamount + "', '" +
                            n.ToString() + "', '" +
                            temper.ToString() + "')", "Insert");
        }

        private void payFineThreadFunc()
        {
            while (abort)
            {
                try
                {
                    if (payfineTmrStart == 1)
                    {
                        tmrcnt = 1;
                        DC.ErrorLogFile(DC.FINELOC, "payfineTmrStart.1: " + tmrcnt + " " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());
                        payfineTmrStart = 2;
                    }

                    if (payfineTmrStart == 2)
                    {
                        DC.ErrorLogFile(DC.FINELOC, "payfineTmrStart.2: " + tmrcnt + " " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());

                        tmrcnt += 7;
                        if (tmrcnt < timeLeft)
                        {
                            DC.ErrorLogFile(DC.FINELOC, "requery.init.CardNumber: " + tmrcnt + " " + timeLeft + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());

                            if (finereq.paymentid != null)
                            {
                                DC.ErrorLogFile(DC.FINELOC, "requery.init1.CardNumber: " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());

                                string result = DC.PayFineTypeSel.requery(finereq.paymentid);
                                if (result == "SUCCESS")
                                {
                                    isPaymentSuccess = true;
                                    payfineTmrStart = 0;
                                    DC.payment_sts = "Payment_Success";
                                    DC.ErrorLogFile(DC.FINELOC, "Transaction:SUCCESS.CardNumber: " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());
                                    DC.ErrorLogFile(DC.FINELOC, "DBUpdate:Initiated.CardNumber: " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());

                                    DC.payment_sts = "DB_Initiated";
                                    finepayattempt = 0;

                                    string transactionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    DemoSql sql = new DemoSql();
                                    DC.Sqlsts = false;

                                    
                                    if (DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A" && DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y")
                                    {
                                        HandleSpPaymentsForItems(sql, transactionTime);
                                    }

                                    bool isSpPayment =
    DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha" &&
    DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y" &&
    DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y" && DC.dAHolder[(int)DC.dAName.FinePayCustomisation] == "A";

                                    bool dbStatus = true; // default success for SP case

                                    // 👉 Call DB only if NOT SP
                                    if (!isSpPayment)
                                    {
                                        dbStatus = finePayDB();
                                    }

                                    // 👉 COMMON LOGIC (runs for BOTH cases)
                                    if (dbStatus)
                                    {
                                        float n;
                                        if (float.TryParse(this.textBoxFineAmount.Text, out n))
                                        {
                                            float temper = float.Parse(DC.PatronFineAmt) - n;
                                            DC.PatronFineAmt = temper.ToString();

                                            int totalamount = (int)(n + temper);

                                            if (temper > 0.0)
                                            {
                                                SetFineLabelText(DC.dpLang[(int)dpH.dpE.dpPatFineLab] + temper.ToString());
                                            }
                                            else
                                            {
                                                SetFineLabelText("No Outstanding fines");
                                                temper = 0;
                                            }
                                        }

                                        DC.payment_sts = "DB_Success";
                                        SendMessage(ptrWnd, WM_PAYFINESUCCESS, IntPtr.Zero, "WM_PAYFINE" + result);
                                    }
                                    else
                                    {
                                        DC.payment_sts = "DB_Failed";
                                        SendMessage(ptrWnd, WM_PAYFINEFAILEDDB, IntPtr.Zero, "WM_PAYFINE" + result);
                                    }
                                  
                                }
                                else if (result == "FAILED")
                                {
                                    payfineTmrStart = 0;
                                    DC.ErrorLogFile(DC.FINELOC, "Transaction:Failed.CardNumber: " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());
                                    DC.payment_sts = "Payment_Failed";
                                    SendMessage(ptrWnd, WM_PAYFINEFAILED, IntPtr.Zero, "WM_PAYFINE" + result);
                                }
                                else if (result == "PENDING")
                                {
                                    SendMessage(ptrWnd, WM_PAYFINEPENDING, IntPtr.Zero, "WM_PAYFINE" + result);
                                }

                                Thread.Sleep(7000);
                            }
                            else
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain3Thread001  finereq.paymentid is NULL");
                            }
                        }
                        else
                        {
                            payfineTmrStart = 0;
                            DC.ErrorLogFile(DC.FINELOC, "Transaction:TimeOut.CardNumber: " + DC.dpID + ".Name: " + DC.userName + ".Fine amount: " + finereq.fine.ToString() + ".PaymentId: " + finereq.paymentid.ToString());
                            DC.payment_sts = "Payment_TimeoutFailed";
                            SendMessage(ptrWnd, WM_PAYFINEFAILED, IntPtr.Zero, "WM_PAYFINEFAILED");
                        }
                    }
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain3Thread001" + ex.ToString());
                }
            }
        }
   
        public void UpdatePictureBoxImage(PictureBox pic, string image)
        {
            try
            {
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.Image = Image.FromFile(image);
                pic.Visible = true;
                pic.BringToFront();
                pic.Show();
            }
            catch
            {
            }
        }

        public void UpdatePictureBoxImage(PictureBox pic, Image image)
        {
            try
            {
                pic.Image = image;
                pic.Visible = true;
                pic.BringToFront();
                pic.Show();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300011" + ex.ToString());
            }
        }

        private bool OpenQrCodePicBox(string url)
        {
            try
            {
                if (url != null)
                {

                    WebClient client = new WebClient();
                    byte[] imageData = client.DownloadData(url);

                    if (imageData != null)
                    {
                        // Convert image data to Image
                        Image qrCodeImage;
                        using (var ms = new System.IO.MemoryStream(imageData))
                        {
                            qrCodeImage = Image.FromStream(ms);
                        }
                        UpdatePictureBoxImage(this.pictureBoxQRCode, qrCodeImage);
                        return true;
                    }
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "EFM3X10001: " + "URL Cannot Be Null");
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Handle any exceptions
                DC.ErrorLogFile(DC.ERRFILELOC, "EFM3X10001: " + ex.Message.ToString());
            }
            return false;
        }
        protected override void DefWndProc(ref Message m)
        {
            if (m.Msg == WM_PAYFINESUCCESS)
            {
                this.buttonReturnHomePage.Enabled = true;
                this.buttonPrint.Enabled = true;
                UpdatePictureBoxImage(this.pictureBoxSuccessFail, DC.PHOTOLOC + "PaymentSuccess.jpg");
                this.pictureBoxQRCode.Visible = false;
               
            }
            else if (m.Msg == WM_PAYFINEFAILED)
            {
                this.buttonReturnHomePage.Enabled = true;
                this.buttonPrint.Enabled = true;
                UpdatePictureBoxImage(this.pictureBoxSuccessFail, DC.PHOTOLOC + "PaymentFailed.jpg");
                this.pictureBoxQRCode.Visible = false;
            }
            else if (m.Msg == WM_PAYFINEFAILEDDB)
            {
                this.buttonReturnHomePage.Enabled = true;
                this.buttonPrint.Enabled = true;
                //this.buttonReturnHomePage.Enabled = true;
                //this.buttonPrint.Enabled = true;
                // Need to show a panel with fine paying failed to update in DB, Plz contact library staff immediately
            }
            else if (m.Msg == WM_PAYFINEPENDING)
            {
                this.buttonReturnHomePage.Enabled = true;
                this.buttonPrint.Enabled = true;
                //UpdatePictureBoxImage(this.pictureBoxSuccessFail, DC.PHOTOLOC + "PaymentPending.gif");
            }
            base.DefWndProc(ref m);
        }
        private bool finePayDB()
        {
            try
            { 
            if (DC.connTypeSel.FinePayment("04", finereq.fine.ToString(),DC.dpID,DC.ItemId,DC.Systemname))
            {
                return true;
            }
            else
            {
                if (finepayattempt == 0)
                {
                    finepayattempt++;
                    return finePayDB();
                }
                SetFineLabelText(DC.dAHolder[(int)DC.dAName.AmtSpec] + finereq.fine.ToString());
            }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300012" + ex.ToString());
            }
            return false;
        }
        private void SetFineLabelText(string text)
        {
            if (labelFineToBePaid.InvokeRequired)
            {
                labelFineToBePaid.BeginInvoke((MethodInvoker)delegate
                {
                    labelFineToBePaid.Text = text;
                });
            }
            else
            {
                labelFineToBePaid.Text = text;
            }
        }

        private void FormMain3_Load(object sender, EventArgs e)
        {
            try
            {
                if (DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y")
                {
                    List<IntPtr> allChildWindows = null;
                    try
                    {
                        allChildWindows = new WindowHandleInfo(DC.mainwindowhandle).GetAllChildHandles();
                    }
                    catch (Exception ex)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300013" + ex.ToString());
                        
                    }

                    if (allChildWindows != null)
                    {
                        foreach (var childWindowHandle in allChildWindows)
                        {
                            try
                            {
                                Control control = Control.FromHandle(childWindowHandle);
                                if (control != null && control.Name == "FormMain3")
                                {
                                    ptrWnd = childWindowHandle;
                                    break;
                                }
                            }
                            catch (Exception ex)
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300014" + ex.ToString());
                                
                            }
                        }

                        try
                        {
                            payFineThread = new Thread(new ThreadStart(payFineThreadFunc))
                            {
                                IsBackground = true
                            };
                            payFineThread.Start();
                        }
                        catch (Exception ex)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300015" + ex.ToString());
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300016" + ex.ToString());
                
            }
        }
        private void buttonFineSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                this.buttonFineSubmit.Enabled = false;
                this.buttonFineSubmit.BackColor = Color.Green;
                this.buttonpayviaQR.Enabled = false;

                float enteredFine;

                // Updated condition: invalid, empty, or negative → else
                if (!float.TryParse(this.textBoxFineAmount.Text, out enteredFine) || enteredFine <= 0)
                {
                    MessageBox.Show("Enter a valid  number");
                    buttonPayFineACL_Click(null, null);
                    SetFineLabelText(DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.PatronFineAmt);
                    return; // Stop further execution
                }

                try
                {
                    float patronFine = float.Parse(DC.PatronFineAmt);

                    // If entered fine is greater than patron fine → block payment
                    if (enteredFine > patronFine)
                    {
                        MessageBox.Show("Fine amount is greater than fine");
                        this.textBoxFineAmount.Clear();
                        this.panelFine.Visible = false;
                        return; // Stop here, no payment call
                    }

                    // Proceed with payment if enteredFine <= patronFine
                    if (DC.connTypeSel.FinePayment(LookUp(), this.textBoxFineAmount.Text, DC.dpID,DC.ItemId,DC.Systemname))
                    {
                        try
                        {
                            float temper = patronFine - enteredFine;
                            DC.PatronFineAmt = temper.ToString();
                            int totalamount = (int)(enteredFine + temper);

                            if (temper > 0.0)
                            {
                                SetFineLabelText(DC.dpLang[(int)dpH.dpE.dpPatFineLab] + temper);
                            }
                            else
                            {
                                SetFineLabelText("No Outstanding fines");
                                temper = 0;
                            }

                            DemoSql sql = new DemoSql();
                            DC.Sqlsts = false;
                            sql.sqlFunction(
                                "Insert into ICSFineLog (patronId,patronName,transtime,username,fineamount,feepaid,outdue) " +
                                "values ('" + DC.dpID + "',N'" + DC.userName + "',N'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" +
                                DC.Systemname + "','" + totalamount + "','" + enteredFine + "','" + temper + "')", "Insert");

                            if (DC.dAHolder[(int)DC.dAName.PrintACL] == "Y" || DC.dAHolder[(int)DC.dAName.FineFeeReceipt] == "Y")
                            {
                                new PrintL1().PrintFeeReceipt(totalamount.ToString(), enteredFine.ToString(), temper.ToString());
                            }
                            if (DC.dAHolder[(int)DC.dAName.SmsACL] == "Y")
                            {
                                DC.smsTypeSel = new bitSms();
                                DC.smsTypeSel.sendSmsFunc(enteredFine.ToString(), temper.ToString());
                            }

                        }
                        catch (Exception ex)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ErrpayCasht" + DC.dpID + DC.ItemId + "---" + ex.ToString());
                           // SetFineLabelText("Error Occurs");
                        }
                    }
                    else
                    {
                        // Payment failed (0, -1, etc.)
                        this.labelFineToBePaid.Font = new Font(
                            this.labelFineToBePaid.Font.FontFamily,
                            20,
                            this.labelFineToBePaid.Font.Style
                        );
                        this.labelFineToBePaid.Text = DC.ItemErr;
                    }

                    this.textBoxFineAmount.Clear();

                    // Keep all your existing KohaAPI/DB logic unchanged
                    if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "KohaAPI" && DC.dAHolder[(int)DC.dAName.FineInRemarks] == "N")
                    {
                        // Refresh patron details
                        if (DC.connTypeSel.PatronBaseRetrieve())
                        {
                            foreach (DataGridViewRow row in dynamicTable.Rows)
                            {
                                if (!row.IsNewRow && row.Cells[1].Value != null)
                                {
                                    string barcode = row.Cells[1].Value.ToString().Trim();
                                    var item = DC.OverdueBookDetails
    .Select(x => x.Split(new[] { ";/" }, StringSplitOptions.None))
    .FirstOrDefault(parts => parts[0] == barcode);
                                    row.Cells[5].Value = item != null
     ? (item[3].ToString().StartsWith("Rs:") ? item[3] : "Rs:" + item[3])
     : "Rs:0";
                                }
                            }
                        }
                    }
                    if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")
                    {
                        MySqlL1 mySql = new MySqlL1();

                        // Reset the array
                        DC.OverdueBookDetails = new string[0];

                        foreach (DataGridViewRow row in dynamicTable.Rows)
                        {
                            if (!row.IsNewRow && row.Cells[1].Value != null)
                            {
                                string barcode = row.Cells[1].Value.ToString().Trim();

                                // Send barcode to SP by setting DC.ItemId
                                DC.ItemId = barcode;

                                if (mySql.MySqlFunctionCommit("FineAmount"))
                                {
                                    // Add this book’s fine into OverdueBookDetails
                                    Array.Resize(ref DC.OverdueBookDetails, DC.OverdueBookDetails.Length + 1);
                                    DC.OverdueBookDetails[DC.OverdueBookDetails.Length - 1] =
                                        $"{barcode};-; ;{DC.BookFine}";
                                }
                                else
                                {
                                    // Add 0 fine if SP failed
                                    Array.Resize(ref DC.OverdueBookDetails, DC.OverdueBookDetails.Length + 1);
                                    DC.OverdueBookDetails[DC.OverdueBookDetails.Length - 1] =
                                        $"{barcode};-; ;{DC.dAHolder[(int)DC.dAName.AmtSpec]}:0";
                                }
                            }
                        }

                        // Now loop as before (unchanged)
                        foreach (DataGridViewRow row in dynamicTable.Rows)
                        {
                            if (!row.IsNewRow && row.Cells[1].Value != null)
                            {
                                string barcode = row.Cells[1].Value.ToString().Trim();

                                var item = DC.OverdueBookDetails
                                    .Select(x => x.Split(';'))
                                    .FirstOrDefault(parts => parts[0] == barcode);

                                if (item != null)
                                {
                                    row.Cells[5].Value = item[3];
                                }
                                else
                                {
                                    row.Cells[5].Value = $"-";
                                }
                            }
                        }
                    }
                    // Assign every row.Cells[5].Value to DC.PrintItemErr
                    List<string> printErrList = new List<string>();

                    foreach (DataGridViewRow row in dynamicTable.Rows)
                    {
                        if (!row.IsNewRow && row.Cells[5].Value != null)
                        {
                            printErrList.Add(row.Cells[5].Value.ToString());
                        }
                    }

                    // Store into DC
                    DC.PrintItemErr = printErrList.ToArray();

                    this.panelFine.Visible = false;
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Not inserted ReturnStats in Database" + DC.dpID + DC.ItemId + "---" + ex.ToString());
                   // SetFineLabelText("Error Occurs");
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Manual Payment Error: {ex}");
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }
       
        private void buttonpayviaQR_Click(object sender, EventArgs e)
        {
            try
            {
                // Set cursor to waiting state
                Cursor.Current = Cursors.WaitCursor;

                DC.payment_sts = "PENDING"; // Payment status default to PENDING

                // Check if QR Pay Fine is enabled
                if (DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y")
                {
                    this.textBoxFineAmount.Enabled = false;
                    this.buttonFineSubmit.Enabled = false;
                    this.buttonPayFineACL.Enabled = false;
                    //this.buttonFineSubmit.BackColor = Color.Green;
                    this.buttonpayviaQR.Enabled = false;
                    this.buttonpayviaQR.BackColor = Color.Green;
                    finereq = new PayFineReqVar();
                    float fine = 0;

                    if (float.TryParse(this.textBoxFineAmount.Text, out fine))
                    {
                        if (fine > float.Parse(DC.PatronFineAmt))
                        {
                            MessageBox.Show("Fine amount is greater than fine");
                            buttonPayFineACL_Click(null, null);
                        }
                        else
                        {
                            //DC.patron.PatronFineAmount = temper.ToString();
                            // int totalamount = (int)(n + temper);
                            if (fine > 0.0)
                            {
                                finereq = DC.PayFineTypeSel.IsFineChecking(fine);
                                if (finereq.status == true)
                                {
                                    //this.buttonPrint.Enabled = false;
                                    DC.ErrorLogFile(DC.FINELOC, "QRGeneration:Initiated.Cardnumber:" + DC.dpID + ".Name" + DC.userName + ".Fine:" + fine.ToString() + ".PaymentId:" + finereq.paymentid);
                                    DC.payment_sts = "QRCode_Initiated";
                                    if (OpenQrCodePicBox(finereq.qrPath))
                                    {
                                        DC.ErrorLogFile(DC.FINELOC, "QRGeneration:Success:" + DC.dpID + ".Name" + DC.userName + ".Fine:" + fine.ToString() + ".PaymentId:" + finereq.paymentid);
                                        //DC.payment_sts = "QRPayment_Success";
                                        payfineTmrStart = 1;
                                        //this.textBoxFineAmount.Clear();
                                        //this.panelFine.Visible = false;
                                    }
                                    else
                                    {
                                        DC.ErrorLogFile(DC.FINELOC, "QRGenerationQRB:Failed:" + DC.dpID + ".Name" + DC.userName + ".Fine:" + fine.ToString() + ".PaymentId:" + finereq.paymentid);
                                        DC.payment_sts = "QRCodeInitiated_Failed";
                                        //SetFineLabelText("Error Occurs");
                                        SetFineLabelText("QR failed");
                                        // show qr not generating , contact staff image
                                    }
                                }
                                else
                                {
                                    DC.ErrorLogFile(DC.FINELOC, "QRGenerationQRBFineReqFalse:Failed:" + DC.dpID + ".Name" + DC.userName + ".Fine:" + fine.ToString() + ".PaymentId:" + finereq.paymentid);
                                    DC.payment_sts = "QRCodeInitiated_Failed";
                                    //SetFineLabelText("Error Occurs");
                                    SetFineLabelText("QR failed");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Enter a valid fine amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                buttonPayFineACL_Click(null, null);
                            }
                          
                        }
                    }
                    else
                    {
                        MessageBox.Show("Enter Valid Number");
                        buttonPayFineACL_Click(null,null);
                        this.textBoxFineAmount.Text = "";
                    }
                }
             

            }
            catch (Exception ex)
            {
                // Log any exceptions
                //this.labelFineToBePaid.Text = "Error Occurs";
                DC.payment_sts = "QRCodeInitiated_Error";
                DC.ErrorLogFile(DC.ERRFILELOC, $"QR Payment Error: {ex}");
            }
            finally
            {
                // Reset cursor to default
                Cursor.Current = Cursors.Default;
               // pictureBoxSuccessFail.Visible = false;  newly added
            }
        }
        private void checkBoxOtherFineNo_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure that both DC.patronfineamount and DC.OtherBooksFine are valid float numbers
                float patronFineAmount = float.Parse(DC.PatronFineAmtTemp.ToString());
                float otherBooksFine = float.Parse(DC.OtherBooksFine.ToString());

                // Check if the checkbox is checked
                if (!checkBoxOtherFineNo.Checked)
                {
                    // If checked, subtract otherBooksFine from patronFineAmount
                    DC.ReductionFineValue = (patronFineAmount - otherBooksFine).ToString();
                    DC.PatronFineAmtTemp = DC.ReductionFineValue;
                   // DC.PatronFineAmtTemp = DC.PatronFineAmt;
                    // Update the patronfineamount to reflect the new result
                    this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + DC.ReductionFineValue;

                }
                else
                {
                    // Convert DC.ReductionFineValue to a float (or int, depending on the type)
                    float reductionFineValue = float.Parse(DC.ReductionFineValue);

                    // Perform the numeric addition
                    float result = reductionFineValue + otherBooksFine;

                    // If you need the result as a string afterward, you can convert it back:
                    string resultAsString = result.ToString();
                    DC.PatronFineAmtTemp = resultAsString;
                   // DC.PatronFineAmtTemp = DC.PatronFineAmt;
                    // Optional: display or store the result
                    //MessageBox.Show($"Fine restored: {result}");
                    this.labelFineToBePaid.Text = DC.dpLang[(int)dpH.dpE.dpPatFineLab] + resultAsString;
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Error: Invalid fine amount format.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
    public class WindowHandleInfo
    {
        private delegate bool EnumWindowProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumChildWindows(IntPtr window, EnumWindowProc callback, IntPtr lParam);

        private IntPtr _mainHandle;

        public WindowHandleInfo(IntPtr handle)
        {
            try
            {
                _mainHandle = handle;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300017" + ex.ToString());
                
            }
        }

        public List<IntPtr> GetAllChildHandles()
        {
            var childHandles = new List<IntPtr>();
            GCHandle gcChildHandlesList = default;

            try
            {
                gcChildHandlesList = GCHandle.Alloc(childHandles);
                IntPtr pointerChildHandlesList = GCHandle.ToIntPtr(gcChildHandlesList);

                try
                {
                    EnumChildWindows(_mainHandle, EnumWindow, pointerChildHandlesList);
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300018" + ex.ToString());
                    
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300019" + ex.ToString());
                
            }
            finally
            {
                if (gcChildHandlesList.IsAllocated)
                {
                    gcChildHandlesList.Free();
                }
            }

            return childHandles;
        }

        private bool EnumWindow(IntPtr hWnd, IntPtr lParam)
        {
            try
            {
                GCHandle gcChildHandlesList = GCHandle.FromIntPtr(lParam);
                if (gcChildHandlesList.Target is List<IntPtr> childHandles)
                {
                    childHandles.Add(hWnd);
                    return true;
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRFormMain300019" + ex.ToString());
                
            }
            return false;
        }
    }
}