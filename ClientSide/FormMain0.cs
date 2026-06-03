using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Data;

namespace _2CQR
{
    public partial class FormMain0 : Form
    {
        #region InitFormMain0
        private static bool firstTime = false;
        TaskBar.AppBarStates taskState;
        TaskBar task;
        FormMain1 myForm1;
        FormMain2 myForm2;
        FormMainR myFormMainR;
        FormMainSes myFormMainSes;
        FormMain3 myForm3;
        FormHelp myFormHelp;
        FormPassword myFormPass;
        FormPopUp myFormPopup;
        FormMainB myFormMainB;
        FormTagging myFormTag;
        FormCatalog myFormCatalog;
        FormMainPR myFormMainPR; // For Payment Reports
        FormPolicy myFormPolicy; 

        HotKey hk = new HotKey();
        private System.Windows.Forms.Timer notifyTmr = new System.Windows.Forms.Timer();
        // Field Constructor
        // Check if the links are valid (i.e., not "-")
        bool catalogLink = (DC.dAHolder[(int)DC.dAName.CatalogLink] != "-");
        bool bookDetailsLink = (DC.dAHolder[(int)DC.dAName.BookDetailsLink] != "-");
        bool reportsLink = (DC.dAHolder[(int)DC.dAName.ReportsLink] != "-");


        private Thread backgroundThread;
        private const int CheckIntervalMinutes = 15;

        public FormMain0(string readerId)
        {
            // Initialize component
            InitializeComponent();
            SetDoubleBuffered(this, true);
            // Do the configuration first,so that it will not delay while loading
            DoItFirst();
            // Get the Reader ID
            DC.ReaderID = readerId;
        }
        private void SetDoubleBuffered(Control control, bool value)
        {
            try
            {
                control.GetType().GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(control, value, null);
            }
            catch
            {
            }

            foreach (Control child in control.Controls)
            {
                SetDoubleBuffered(child, value);
            }
        }
        // Configuration Changes
        public void DoItFirst()
        {
            TaskBarState();
            hotKeyDeclartion();
            DC.formTriggerTmr.Interval = 2;
            DC.formTriggerTmr.Tick += new EventHandler(this.formTriggerTmr_Tick);
            notifyTmr.Interval = 2;
            notifyTmr.Tick += new EventHandler(this.notifyTmr_Tick);
            notifyTmr.Start();
            this.WindowState = FormWindowState.Maximized;
            foreach (Control control in this.Controls)
                DC.SelfServiceResize(control);
            new LogReport().checkIfFilePresent();
            // Copy the default value to the form
            ButtonTextLocation();
            // Image loading, initialize timers
            ImageLoadAndInitTimers();
            TipInstantiating();
            if (DC.dAHolder[(int)DC.dAName.QRPayfine] == "Y")
            {
                // Start the background thread
                backgroundThread = new Thread(BackgroundTask);
                backgroundThread.IsBackground = true;
                backgroundThread.Start();
            }
        }
        public void TaskBarState()
        {
            try
            {
                task= new TaskBar();
                taskState = task.GetTaskbarState();
                task.SetTaskbarState(TaskBar.AppBarStates.AutoHide);
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "TaskBarCannot Modulate" + e.ToString());
            }
        }

        public void hotKeyDeclartion()
        {
            try
            {
                hk.RegisterHotKeyFunc(this, 0);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM01001:" + e.ToString());
            }
        }

        // To get the button text and location
        public void ButtonTextLocation()
        {

            ButtonText();
            ButtonLocation();
            ButtonShape();
        }

        public void ButtonLocation()
        {
            // Button visibility and location based on category
            int cntY = 21;
            for (int cnt = 1; cnt < 12; cnt++)
            {
                if (((DC.categoryDB >> (cnt - 1)) & (UInt64)1) == 1)
                {
                    foreach (Control controls in this.panelButtons.Controls)
                    {
                        if (controls.Name == DC.ButtonTobeEnabled[cnt])
                        {
                            controls.Visible = true;
                            controls.Location = new Point(25, cntY);
                            cntY += 45;
                            break;
                        }
                    }
                }
            }
        }

        public void ButtonText()
        {
            try
            {
                DC.setFontTextColor(DC.dpLang, this.labelCollNameDp, (int)dpH.dpE.dpLabCol);
                DC.setFontTextColor(DC.dpLang,this.buttonIssue, (int)dpH.dpE.dpButIss);
                DC.setFontTextColor(DC.dpLang,this.buttonReturn, (int)dpH.dpE.dpButRet);
                DC.setFontTextColor(DC.dpLang, this.buttonRenewal, (int)dpH.dpE.dpButRene);
                DC.setFontTextColor(DC.dpLang,this.buttonLibraryAccounts, (int)dpH.dpE.dpButLibAcc);
                DC.setFontTextColor(DC.dpLang,this.buttonTagging, (int)dpH.dpE.dpButTag);
                DC.setFontTextColor(DC.dpLang,this.buttonBookInfo, (int)dpH.dpE.dpButBokD);
                DC.setFontTextColor(DC.dpLang,this.buttonKohaReport, (int)dpH.dpE.dpButRep);
                DC.setFontTextColor(DC.dpLang, this.buttonSession, (int)dpH.dpE.dpButSess);
                DC.setFontTextColor(DC.dpLang,this.buttonSettings, (int)dpH.dpE.dpButSet);
                DC.setFontTextColor(DC.dpLang, this.buttonCatalog, (int)dpH.dpE.dpButCatalog);
                DC.setFontTextColor(DC.dpLang, this.buttonpaymentReport, (int)dpH.dpE.dpButPayRep);
                // Get the Log in Name and college name and display in the form
                this.labelLogInName.Text = DC.usernameDB;

                //    
                //    DC.setFontTextColor(DC.dpLang,this.buttonHelp, (int)dpH.dpE.dpButHelp);
                //    DC.setFontTextColor(DC.dpLang,this.buttonLang2, (int)dpH.dpE.dpButEng);
                //    DC.setFontTextColor(DC.dpLang,this.buttonLang1, (int)dpH.dpE.dpButChi);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
            }
        }

        // To Instantiate TIP
        public void TipInstantiating()
        {
            // Instantate ToolTip
            ToolTip tip = new ToolTip();
            ToolTip tip1 = new ToolTip();
            ToolTip tip2 = new ToolTip();
            tip1.Active = true;
            tip.Active = true;
            tip2.Active = true;
            // Set the Item error to Tool Tip and load Info Image
            tip.SetToolTip(labelClose, "Close");
            tip1.SetToolTip(labelMininmize, "Minimize");
            tip2.SetToolTip(labelLogOut, "LogOut");
        }
        public void ButtonShape()
        {

            if (DC.dAHolder[(int)DC.dAName.ButtonShape] == "Default")
            {

            }
            else
            {
                if (firstTime == false)
                {
                    DC.GraphicRound(new GraphicsPath(), this.buttonIssue, true);
                    DC.GraphicRound(new GraphicsPath(), this.buttonReturn, true);
                   DC.GraphicRound(new GraphicsPath(), this.buttonRenewal, true);
                   DC.GraphicRound(new GraphicsPath(), this.buttonLibraryAccounts, true);
               //     DC.GraphicRound(new GraphicsPath(), this.buttonHelp, false);
                //    DC.GraphicRound(new GraphicsPath(), this.pictureBoxCenterImage,true);
               //     DC.GraphicRound(new GraphicsPath(), this.buttonLang2, false);
               //     DC.GraphicRound(new GraphicsPath(), this.buttonLang1, false);
                    firstTime = true;
                }
            }
        }

        public void ImageLoadAndInitTimers()
        {
              // If image loading succeeded
                ImageLoading();
                // Initialize the timer and start server timer alone
                InitializeTimers();         
        }

        // To load the Images
        public bool ImageLoading()
        {
            // Try loading Images
            try
            {
                this.buttonIssue.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButIssue." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonReturn.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButReturn." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonLibraryAccounts.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButLibraryAccount." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonRenewal.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButRenew." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonBookInfo.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButBookD." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
               this.buttonTagging.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButTagging." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonKohaReport.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButReports." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonSettings.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButSettings." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonSession.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButSession." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonCatalog.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButSettings." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonpaymentReport.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButPayReports." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                //   this.pictureBoxCenterImage.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "PicCenter." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                //   this.buttonHelp.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButHelp." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonIssue.FlatAppearance.BorderSize = 0;
                this.buttonReturn.FlatAppearance.BorderSize = 0;
                this.buttonLibraryAccounts.FlatAppearance.BorderSize = 0;
                this.buttonRenewal.FlatAppearance.BorderSize = 0;
               this.buttonTagging.FlatAppearance.BorderSize = 0;
                this.buttonBookInfo.FlatAppearance.BorderSize = 0;
                this.buttonKohaReport.FlatAppearance.BorderSize = 0;
                this.buttonSettings.FlatAppearance.BorderSize = 0;
                this.buttonSession.FlatAppearance.BorderSize = 0;
                this.buttonCatalog.FlatAppearance.BorderSize = 0;
                this.buttonpaymentReport.FlatAppearance.BorderSize = 0;
                //       this.buttonHelp.FlatAppearance.BorderSize = 0;
                //       this.pictureBoxCenterImage.BorderStyle = BorderStyle.None;
                //       this.buttonLang2.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButEnglish." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                //      this.buttonLang1.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButChinese." + DC.dAHolder[(int)DC.dAName.ImageFormat]);

                return true;
            }
            // If some failure occurs, catch exception
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC,ex.ToString());
                return false;
            }
        }
        private void notifyTmr_Tick(object sender, EventArgs e)
        {
            if(DC.notify != null)
            {
                if (DC.notify == "FormMain2")
                {
                    // Open Form2
                    if (myForm2 != null)
                    {
                        myForm2.Close();
                    }
                    myForm2 = new FormMain2();
                    myForm2.TopMost = true;
                    myForm2.TopLevel = false;
                    this.panelSub.Controls.Add(myForm2);
                    myForm2.Show();
                }
               else if (DC.notify == "FormMainR")
                {
                    bool MiddlewareBookDetails = (DC.dAHolder[(int)DC.dAName.ReportsLink] == "-");

                    if (MiddlewareBookDetails)
                    {
                        // Open Form2
                        if (myFormMainR != null)
                        {
                            myFormMainR.Close();
                        }
                        myFormMainR = new FormMainR();
                        myFormMainR.TopMost = true;
                        myFormMainR.TopLevel = false;
                        this.panelSub.Controls.Add(myFormMainR);
                        myFormMainR.Show();
                    }
                    else
                    {
                        //// Open FormMainCatalog
                        //if (myFormCatalog != null)
                        //{
                        //    myFormCatalog.Close();
                        //}
                        //myFormCatalog = new FormCatalog(); 
                        //myFormCatalog.TopMost = true;
                        //myFormCatalog.TopLevel = false;
                        //this.panelSub.Controls.Add(myFormCatalog);
                        //myFormCatalog.Show();
                        // Open FormMainCatalog without closing it first
                        ShowFormCatalog();
                    }
                }
                else if (DC.notify == "FormMainSes")
                {
                    // Open Form2
                    if (myFormMainSes != null)
                    {
                        myFormMainSes.Close();
                    }
                    myFormMainSes = new FormMainSes();
                    myFormMainSes.TopMost = true;
                    myFormMainSes.TopLevel = false;
                    this.panelSub.Controls.Add(myFormMainSes);
                    myFormMainSes.Show();
                }
                /* else if (DC.notify == "_2CQR")
                 {
                     // Open Form2
                     if (myForm2CQR != null)
                     {
                         myForm2CQR.Close();
                     }
                     myForm2CQR = new _2CQR();
                     // myForm2CQR.TopMost = true;
                     //myForm2CQR.TopLevel = false;
                     //this.panelSub.Controls.Add(myForm2);
                     myForm2CQR.Show();
                 }*/
                else if(DC.notify == "MainForm")
                {
                    this.Show();
                }
                else if (DC.notify == "FormMain1")
                {
                    // Open Form2
                    if (myForm1 != null)
                    {
                        myForm1.Close();
                    }
                    myForm1 = new FormMain1();
                    myForm1.TopMost = true;
                    myForm1.TopLevel = false;
                    this.panelSub.Controls.Add(myForm1);
                    myForm1.Show();
                }
                else if (DC.notify == "FormMain3")
                {
                    // Open Form2
                    if (myForm3 != null)
                    {
                        myForm3.Close();
                    }
                    myForm3 = new FormMain3();
                    myForm3.TopMost = true;
                    myForm3.TopLevel = false;
                    this.panelSub.Controls.Add(myForm3);
                    myForm3.Show();
                }
                else if (DC.notify == "FormPopUp")
                {
                    // Open Form2
                    if (myFormPopup != null)
                    {
                        myFormPopup.Close();
                    }
                    myFormPopup = new FormPopUp();
                    myFormPopup.TopMost = true;
                    myFormPopup.TopLevel = false;
                    this.panelSub.Controls.Add(myFormPopup);
                    myFormPopup.Show();
                }
                else if (DC.notify == "FormMainB")
                {
                    bool MiddlewareBookDetails = (DC.dAHolder[(int)DC.dAName.BookDetailsLink] == "-");

                    if (MiddlewareBookDetails)
                    {
                        // Open Form2
                        if (myFormMainB != null)
                        {
                            myFormMainB.Close();
                        }
                        myFormMainB = new FormMainB();
                        myFormMainB.TopMost = true;
                        myFormMainB.TopLevel = false;
                        this.panelSub.Controls.Add(myFormMainB);
                        myFormMainB.Show();
                    }
                    else
                    {
                        // Open FormMainCatalog
                        //if (myFormCatalog != null)
                        //{
                        //    myFormCatalog.Close();
                        //}
                        //myFormCatalog = new FormCatalog(); // Replace with the actual class name of FormMainCatalog
                        //myFormCatalog.TopMost = true;
                        //myFormCatalog.TopLevel = false;
                        //this.panelSub.Controls.Add(myFormCatalog);
                        //myFormCatalog.Show();
                        // Open FormMainCatalog without closing it first
                        ShowFormCatalog();
                    }
                }
              
                if (DC.notify == "FormTagging")
                {
                    // Open Form2
                    if (myFormTag != null)
                    {
                        myFormTag.Close();
                    }
                    myFormTag = new FormTagging();
                    myFormTag.TopMost = true;
                    myFormTag.TopLevel = false;
                    this.panelSub.Controls.Add(myFormTag);
                    myFormTag.Show();
                }
                if (DC.notify == "FormCatalog")
                {
                    // Open Catalog
                    //if (myFormCatalog != null)
                    //{
                    //    myFormCatalog.Close();
                    //}
                    //myFormCatalog = new FormCatalog();
                    //myFormCatalog.TopMost = true;
                    //myFormCatalog.TopLevel = false;
                    //this.panelSub.Controls.Add(myFormCatalog);
                    //myFormCatalog.Show();
                    // Open FormMainCatalog without closing it first
                    ShowFormCatalog();
                }
                if (DC.notify == "FormMainPR")
                {
                    // Open Catalog
                    if (myFormMainPR != null)
                    {
                        myFormMainPR.Close();
                    }
                    myFormMainPR = new FormMainPR();
                    myFormMainPR.TopMost = true;
                    myFormMainPR.TopLevel = false;
                    this.panelSub.Controls.Add(myFormMainPR);
                    myFormMainPR.Show();
                }
                if (DC.notify == "FormPolicy")
                {
                    // Open Catalog
                    if (myFormPolicy != null)
                    {
                        myFormPolicy.Close();
                    }
                    myFormPolicy = new FormPolicy();
                    myFormPolicy.TopMost = true;
                    myFormPolicy.TopLevel = false;
                    this.panelSub.Controls.Add(myFormPolicy);
                    myFormPolicy.Show();
                }
                DC.notify = null;
            }
        }
       
        private void formTriggerTmr_Tick(object sender, EventArgs e)
        {
            DC.formTriggerTmr.Stop();
            if (DC.connInitialized == true)
            {
                DC.loadImages(this, DC.IMAGEFOLLOC + "BG0.");
                if (DC.rfidfirsttime == false)
                {
                    DC.rfidSts = DC.readerTypeSel.initRfidReader();
                }
                if (DC.rfidSts)
                {
                    EnDisFunctionality(true);
                    DC.rfidfirsttime = true;
                }
                else
                {
                    EnDisFunctionality(DC.rfidSts);
                    DC.loadImages(this, DC.IMAGEFOLLOC + "BGRFIDDown.");
                }
                if (DC.inputMethodFirstTime == false)
                {
                    if (DC.inputTypeSel.initInputMethod(this) == false)
                        DC.OpenErrorForm();
                    else
                        DC.inputMethodFirstTime = true;
                }
                if(DC.EMFirstTime == false)
                {
                    
                    if (DC.EmTypeSel.initEM() == false)
                        DC.OpenErrorForm();
                    else
                        DC.EMFirstTime = true;
                }
            }
            else
            {
                EnDisFunctionality(false);
                DC.loadImages(this, DC.IMAGEFOLLOC + "BGServerDown.");
            }
            if (DC.settingsChange == true)
            {
                
           //     ButtonFont();
                DC.settingsChange = false;
            }
            DC.printTypeSel.OutOfPaper();
        }
         
        // Initializes the timer necessary and starts server timer
        public void InitializeTimers()
        {
            // The timer that is used when settings are getting changed
            DC.tmrFormMain0.Interval = 2;
            DC.tmrFormMain0.Tick += new EventHandler(this.tmrFormMain0SettingsChange);

            DC.tmrFormConfig3.Interval = 2;
            DC.tmrFormConfig3.Tick += new EventHandler(this.tmrFormConfig3SettingsChange);

            DC.tmrFormConfig2.Interval = 2;
            DC.tmrFormConfig2.Tick += new EventHandler(this.tmrFormConfig2SettingsChange);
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


        #endregion

        #region ClickMainButtonEvent

        // On clicking Issue Button
        private void buttonIssue_Click(object sender, EventArgs e)
        {
            buttonIssueClickFunc();
            if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "BNMIT" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "KohaAPI")
            { DC.RenewCheck = false; }
        }

        public void buttonIssueClickFunc()
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
         //    DC.EmTypeSel.EMMode("MODE_CHANGE_ON\r", DC.EMdAHolder[(int)EMHelper.dAName.issue1]);
            DC.serverConnect = true;
            // Make the functionality as Issue
            DC.Functionality = 0;
            // Open Form1
            DC.notify = "FormMain1";
        }

        // On button Return click
        private void buttonReturn_Click(object sender, EventArgs e)
        {
            buttonReturnClick();
        }
        public void buttonReturnClick()
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
            DC.serverConnect = true;
            //DC.EmTypeSel.EMMode("MODE_CHANGE_OFF\r", DC.EMdAHolder[(int)EMHelper.dAName.return2]);

            // Make the functionality as Return
            DC.Functionality = 1;
            bool isPolicyRequired = DC.dAHolder[(int)DC.dAName.PolicyRequired] == "Y";

            // POLICY FIRST
            //if (isPolicyRequired)
            //{
            //    DC.notify = "FormPolicy";
            //}
            //else
            if (DC.dAHolder[(int)DC.dAName.ReturnIDScreen] == "Y")
            {
                DC.notify = "FormMain1";
            }
            else if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "N")
            {
                DC.notify = "FormMain3";
            }
            else
            {
                DC.notify = "FormMain2";
            }
        }
        // On clicking Library Account Click
        private void buttonLibraryAccounts_Click(object sender, EventArgs e)
        {
            DC.serverConnect = true;
            buttonLibraryAccountsClick();    
        }

        private void buttonLibraryAccountsClick()
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
            // Make the functionality as Library Account
            DC.Functionality = 2;
            DC.PatronFineAmt = null;
            DC.PatronFineAmtTemp = null;
            DC.FineValue = null;
            DC.notify = "FormMain1";
        }

        // On clicking Help Button
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            if (myFormHelp != null)
                myFormHelp.Close();
            myFormHelp = new FormHelp();
            myFormHelp.Show();
        }

        #endregion

        #region ButInvisible

        private void labelBut1_Click(object sender, EventArgs e)
        {
            DC.ConfigOpen = "";
            DC.ConfigOpen = "A";
        }

        private void labelbut2_Click(object sender, EventArgs e)
        {
            if (DC.ConfigOpen == "A")
                DC.ConfigOpen = "AB";
            else
                DC.ConfigOpen = null;
        }

        private void labelbut3_Click(object sender, EventArgs e)
        {
            if (DC.ConfigOpen == "AB")
                DC.ConfigOpen = "ABC";
            else
                DC.ConfigOpen = null;
        }

        private void labelbut4_Click(object sender, EventArgs e)
        {
            // If matches 
            if (DC.ConfigOpen == "ABC")
            {
                DC.ConfigOpen = null;
                // To conform Form Config 1 to be opened
                DC.FormConfig = 1;
                if (myFormPass != null)
                {
                    myFormPass.Close();
                }
                myFormPass = new FormPassword();
                myFormPass.Show();
            }
            else
                DC.ConfigOpen = null;
        }

        #endregion

        #region TimerTickEvents

        private void tmrFormMain0SettingsChange(object sender, EventArgs e)
        {
            DC.tmrFormMain0.Stop();
            Form fc = Application.OpenForms["FormMain0"];
            if (fc != null)
            {
                ButtonTextLocation();
                new SelectFunc().selectSms();
                new SelectFunc().selectPrint();
                new SelectFunc().selectEM();
                new SelectFunc().selectSound();
                
               
            }
        }

        private void tmrFormConfig3SettingsChange(object sender, EventArgs e)
        {
            DC.tmrFormConfig3.Stop();
            DC.connTypeSel.ClosingComm();
            new SelectFunc().selectConnectivity();
            DC.connInitialized = false;
            new Connectivity().stopTimer();
            new Connectivity().initTimers();
        }

        private void tmrFormConfig2SettingsChange(object sender, EventArgs e)
        {
            DC.tmrFormConfig2.Stop();
            DC.inputTypeSel.unInitInputMethod();
            new SelectFunc().selectInputMethod();
            DC.inputMethodFirstTime = false;
            DC.readerTypeSel.closeRFIDReader();
            new SelectFunc().selectReader();
            DC.rfidfirsttime = false;
            new SelectFunc().selectDataModel();
            new Connectivity().stopTimer();
            new Connectivity().initTimers();
        }

        #endregion

        #region SIPMainServerOnlineFunc


       // To Enable/Disable functionality
        public void EnDisFunctionality(bool value)
        {
            // Enable/Disable all the functionalities
            this.buttonIssue.Enabled = value;
            this.buttonReturn.Enabled = value;
            this.buttonLibraryAccounts.Enabled = value;
            this.buttonRenewal.Enabled = value;
        }

        #endregion

        //public void FormsClosing()
        //{
        //    string[] temp = { "FormMain1", "FormMain2", "FormMain3", "FormPopUp", "FormMainB", "FormTagging","FormMainR", "FormMainSes", "FormCatalog", "FormMainPR" };
        //    Form[] Forms = { myForm1, myForm2, myForm3, myFormPopup, myFormMainB, myFormTag, myFormMainR, myFormMainSes,myFormCatalog,myFormMainPR };
        //    for (int cnt = 0; cnt < 10; cnt++)
        //    {
        //        Form fc = Application.OpenForms[temp[cnt]];
        //        if (fc != null)
        //        {
        //            try
        //            {
        //                Forms[cnt].Close();
        //            }
        //            catch//(Exception e)
        //            {
        //               // MessageBox.Show(e.ToString());
        //            }
        //        }
        //    }
        //}
        public void FormsClosing()
        {
            string[] temp = { "FormMain1", "FormMain2", "FormMain3", "FormPopUp", "FormMainB", "FormTagging", "FormMainR", "FormMainSes", "FormCatalog", "FormMainPR" };
            Form[] Forms = { myForm1, myForm2, myForm3, myFormPopup, myFormMainB, myFormTag, myFormMainR, myFormMainSes, myFormCatalog, myFormMainPR };

            for (int cnt = 0; cnt < 10; cnt++)
            {
                Form fc = Application.OpenForms[temp[cnt]];

                if (fc != null)
                {
                    // Add conditions to prevent closing specific forms if their respective links are true
                    if ((temp[cnt] == "FormCatalog" && catalogLink) ||
                        (temp[cnt] == "FormMain3" && bookDetailsLink) ||
                        (temp[cnt] == "FormMainR" && reportsLink))
                    {

                        Forms[cnt].SendToBack();
                        Forms[cnt].Visible = false;
                        // Skip closing these forms if the respective link is active
                        continue;
                    }

                    try
                    {
                        Forms[cnt].Close();
                    }
                    catch //(Exception e)
                    {
                        // Handle the exception silently or log it if needed
                        // MessageBox.Show(e.ToString());
                    }
                }
            }
        }


        // On Form Closing
        private void FormMain0_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
            //    DC.open = false;
                task.SetTaskbarState(taskState);
                DC.formTriggerTmr.Stop();
                DC.connTypeSel.ClosingComm();
                DC.readerTypeSel.closeRFIDReader();
                DC.EmTypeSel.closeEM();
                hk.UnRegisterHotKeyFunc(this,0);
                DC.logtypesel.onlinests(false);
                notifyTmr.Stop();
                //       new OSqlL1().closeConnection();
            }
            catch
            {

            }
            if ((DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eF") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eAll") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eFKCT") || (DC.dAHolder[(int)DC.dAName.InputType1] == "DemoBioAdmin"))
            {
                DC.inputTypeSel.unInitInputMethod();
            }
        }

         private void labelDirectClose_Click(object sender, EventArgs e)
        {
            // To conform Form Config 1 to be opened
            DC.FormConfig = 400;
            // Open FormPassword
            if (myFormPass != null)
            {
                myFormPass.Close();
            }
            myFormPass = new FormPassword();
            myFormPass.Show();
        }

        private void buttonRenew_Click(object sender, EventArgs e)
        {

            if (DC.dAHolder[(int)DC.dAName.RenewalMode] == "M")
            {               
                buttonIssueClickFunc();
                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "BNMIT" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "KohaAPI")
                { DC.RenewCheck = true; }
            }
            else
                buttonRenewClick();
        }

        public void buttonRenewClick()
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
            // DC.EmTypeSel.EMMode("MODE_CHANGE_ON\r", DC.EMdAHolder[(int)EMHelper.dAName.renew1]);
            DC.serverConnect = true;
            // Make the functionality as Library Account
            DC.Functionality = 3;
            // And open Form 1

            DC.notify = "FormMain1";
        }

        private void buttonLang2_Click(object sender, EventArgs e)
        {
            try
            {
                DC.dpLang = System.IO.File.ReadAllText(DC.tempPath +"Languages\\Lang2.txt", Encoding.Default).Split(new string[] { "::" }, StringSplitOptions.None);
                DC.lang = "Lang2";
                DC.IMAGEFOLLOC = DC.tempPath +"Images\\Lang2\\";
                ImageLoading();
                BG0Loading();
                ButtonText();
            }
            catch(Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Particular language not supported" + ex.ToString());
            }

        }

        private void buttonLang1_Click(object sender, EventArgs e)
        {
            DC.dpLang = System.IO.File.ReadAllText(DC.tempPath +"Languages\\Lang1.txt",Encoding.Default).Split(new string[] { "::" }, StringSplitOptions.None);
            DC.lang = "Lang1";
            DC.IMAGEFOLLOC = DC.tempPath +"Images\\Lang1\\";
            ImageLoading();
            BG0Loading();
            ButtonText();
        }

        public void BG0Loading()
        {
            if (DC.connInitialized == true)
            {
                DC.loadImages(this, DC.IMAGEFOLLOC + "BG0.");
                if (!DC.rfidSts)
                   DC.loadImages(this, DC.IMAGEFOLLOC + "BGRFIDDown.");
            }
            else
            {
                DC.loadImages(this, DC.IMAGEFOLLOC + "BGServerDown.");
            }
        }


        // To check if the key pressed is registered hot key
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312)
            {
                // The key of the hotkey that was pressed.
                Keys key = (Keys)(((int)m.LParam >> 16) & 0xFFFF);
                // The modifier of the hotkey that was pressed.
                Int32 modifier = (Int32)((int)m.LParam & 0xFFFF);
                // The id of the hotkey that was pressed.
                int id = m.WParam.ToInt32();
               if ((key == ((Keys)Enum.Parse(typeof(Keys), "F1", true))) && (id == 0))
                {
                    buttonIssueClickFunc();
                }
                else if ((key == ((Keys)Enum.Parse(typeof(Keys), "F2", true))) && (id == 1))
                {
                    buttonReturnClick();
                }
                else if ((key == ((Keys)Enum.Parse(typeof(Keys), "F3", true))) && (id == 2))
                {
                    buttonRenewClick();
                }
                if ((key == ((Keys)Enum.Parse(typeof(Keys), "F4", true))) && (id == 4))
                {
                    buttonLibraryAccountsClick();
                }

            }
            base.WndProc(ref m);
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            DC.FormConfig = 1;
            if (myFormPass != null)
                myFormPass.Close();
            myFormPass = new FormPassword();
            myFormPass.Show();
        }

        private void labelClose_Click(object sender, EventArgs e)
        {
            DC.open = false;
            UpdateLogOutDetails();
            this.Close();
        }
        private void UpdateLogOutDetails()
        {
            this.labelCollNameDp.Text = "Saving .. Please dont shutdown";
            this.Refresh();
            Cursor.Current = Cursors.WaitCursor;

            if (DC.categoryDB != 0xFFFF)
            {
                DemoSql sql = new DemoSql();
                if (sql.initConnection())
                {
                    string query =
                        "UPDATE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + ".dbo.logindetail " +
                        "SET logout = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' " +
                        "WHERE cardnumber = '" + DC.cardnumberDB + "' " +
                        "AND logout = '1900-01-01 00:00:00'";

                    // Debug: print the final SQL (optional, but useful)
                    Console.WriteLine(query);

                    sql.sqlFunction(query, "Update");
                    sql.closeConnection();
                }
            }

            Cursor.Current = Cursors.Default;
        }
        //private void UpdateLogOutDetails()
        //{
        //    this.labelCollNameDp.Text = "Saving .. Please dont shutdown";
        //    this.Refresh();
        //    Cursor.Current = Cursors.WaitCursor;
        //    if (DC.categoryDB != 0xFFFF)
        //    {
        //        DemoSql sql = new DemoSql();
        //        if (sql.initConnection())
        //        {
        //            sql.sqlFunction("UPDATE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail SET " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.logout = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'WHERE " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.cardnumber = '" + DC.cardnumberDB + "' AND " + DC.dAHolder[(int)DC.dAName.DataBaseICS] + "..logindetail.logout = '01/01/1900 00:00:00'", "Update");
        //            sql.closeConnection();
        //        }
        //    }
        //    Cursor.Current = Cursors.Default;
        //}
        private void buttonBookInfo_Click(object sender, EventArgs e)
        {
            
            FormsClosing();
            new SelectFunc().variableDeclaration();
            DC.serverConnect = true;
            // Make the functionality as Issue
            DC.Functionality = 4;
                // Open Form1
            DC.notify = "FormMainB";
        }
          
       
            
        

        private void labelMininmize_Click(object sender, EventArgs e)
        {
            //SendKeys.SendWait("^{ESC}");

            //this.ShowInTaskbar = true;
          //  if (myFormCatalog != null)
          //  {
          //      myFormCatalog.Close();
          //  }
            this.Hide();
            _2CQR my2cqr = new _2CQR();
           
            my2cqr.Show();
            my2cqr.WindowState = FormWindowState.Minimized;
              }

        private void labelLogOut_Click(object sender, EventArgs e)
        {
            DC.open = true;
            UpdateLogOutDetails();
            this.Close();
        }

        private void buttonTagging_Click(object sender, EventArgs e)
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
            DC.serverConnect = true;

            // Make the functionality as Return
            DC.Functionality = 5;

            DC.notify = "FormTagging";

        }

        private void FormMain0_Activated(object sender, EventArgs e)
        {
            
         //   this.Show();
        }

        private void buttonKohaReport_Click(object sender, EventArgs e)
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
            DC.serverConnect = true;

            // Make the functionality as Return
            DC.Functionality = 6;
           DC.notify = "FormMainR";

        }

        private void buttonSession_Click(object sender, EventArgs e)
        {
            DC.Functionality = 7;
            DC.notify = "FormMainSes";
        }

        private void buttonCatalog_Click(object sender, EventArgs e)
        {
            try
            {
                // Process chromeProcess = Process.Start(DC.dAHolder[(int)DC.dAName.Browsertype], DC.dAHolder[(int)DC.dAName.CatalogLink]);
                //chromeProcess.WaitForExit();
                //SetForegroundWindow(this.Handle);
                FormsClosing();
                DC.Functionality = 8;
                DC.notify = "FormCatalog";
            }
            catch
            {

            }
        }

        private void FormMain0_Load(object sender, EventArgs e)
        {
            DC.mainwindowhandle = this.Handle;
        }

        private void BackgroundTask()
        {
            while (true)
            {
                try
                {
                    CheckAndUpdatePayments();
                    Thread.Sleep(CheckIntervalMinutes * 60);
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void CheckAndUpdatePayments()
        {
            DemoSql sql = new DemoSql();
            DC.Sqlsts = false;
            string query1 = "SELECT paymentautoid,cardnumber, fine FROM payment WHERE payment_sts IN('Payment_Success', 'DB_Initiated', 'DB_Failed')";
            DataTable dt = sql.sqlFunction1(query1, "selectPaymentDetails");
            if (dt != null && DC.Sqlsts == true)
            {
                int paymentAutoId = 0;
                string cardNumber = "";
                string fine = "";
                string bookid = "";
                string loginname = DC.Systemname;
                foreach (DataRow row in dt.Rows)
                {
                    paymentAutoId = (int)(long)row["PaymentAutoId"];
                    cardNumber = (string)row["CardNumber"];
                    fine = (string)row["Fine"];
                    if (DC.connTypeSel.FinePayment("04", fine.ToString(), cardNumber,bookid,loginname) == true)
                    {
                        string updateStatusQuery = "UPDATE payment SET payment_sts = 'DB_Success' WHERE paymentautoid = " + paymentAutoId;
                        sql.sqlFunction(updateStatusQuery, "Update");
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.FINELOC, "ERFormMain0ConnFinePyment: " + "****FAILED****");
                    }
                }
            }
        }

        private void buttonpaymentReport_Click(object sender, EventArgs e)
        {
            FormsClosing();
            new SelectFunc().variableDeclaration();
            DC.serverConnect = true;

            // Make the functionality as Return
            DC.Functionality = 9;
            DC.notify = "FormMainPR";
        }

        // Method to show or create FormCatalog
        private void ShowFormCatalog()
        {
            if (myFormCatalog == null || myFormCatalog.IsDisposed)
            {
                myFormCatalog = new FormCatalog();
                myFormCatalog.TopMost = true;
                myFormCatalog.TopLevel = false;
                this.panelSub.Controls.Add(myFormCatalog);
            }

            myFormCatalog?.BringToFront();
            myFormCatalog.Visible = true;
            myFormCatalog?.Action_Click(null,null);
        }
    }
}
