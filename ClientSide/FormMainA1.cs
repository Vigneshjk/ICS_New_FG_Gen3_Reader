using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Printing;
using System.IO;

namespace _2CQR
{
    public partial class FormMainA1 : Form
    {
        #region Declaration 
        FormMainA3 myForm3;
        FormPassword myFormPass;
        // Timer and dependencies used in the form
        private System.Windows.Forms.Timer inputTmr = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer refreshScreenTmr = new System.Windows.Forms.Timer();
        private bool tmrSet = false;
        // To denote timeLeft
        private static int timeLeft = int.Parse(DC.dAHolder[(int)DC.dAName.WaitOnEachPage]);
        TaskBar.AppBarStates taskState;
       
        TaskBar task;
        HotKey hk = new HotKey();
        #endregion

        // Field Constructor
        public FormMainA1()
        {
            // Initialize Component
            InitializeComponent();
            DoItFirst();
        }

        // Do this functionality first        
        public void DoItFirst()
        {
            DC.Functionality = 0;
            TaskBarState();
            hotKeyDeclartion();
        //    PeopleC();
            DC.formTriggerTmr.Interval = 2;
            DC.formTriggerTmr.Tick += new EventHandler(this.formTriggerTmr_Tick);
            //    new LogReport().checkIfFilePresent();
            this.WindowState = FormWindowState.Maximized;
            DC.chargedItemCnt = 0;
            DC.MaxLimit = "";
            // Check for Button Visibility
            ButtonVisibility();
            // Shape the Button
            ButtonShape();
            // Set Font, Text and colour of Button
            ButtonFont();
            // Initialize MediaPlayer
            MediaPlayerInit();
            InitializeTimers();
            // Load Images
            //  ImagesLoading();

            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                if (control == this.panelWiForm1)
                    DC.resizeFlag = true;
                DC.SelfServiceResize(control);

            }// Initialize timer and Dependent variables
            TimerNDepInit();
        }


        public void PeopleC()
        {
            if (DC.dAHolder[(int)DC.dAName.EMMode] == "P")
            {
                this.labelNoOfPeople.Visible = true;
                this.labelNoOfPeople.Text = DC.noOfPeople.ToString();
            }
        }
         public void TaskBarState()
        {
            try
            {
                task = new TaskBar();
                taskState = task.GetTaskbarState();
                task.SetTaskbarState(TaskBar.AppBarStates.AutoHide);
            }
            catch (Exception e)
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
                    DC.rfidfirsttime = true;
                }
                else
                {
                    DC.loadImages(this, DC.IMAGEFOLLOC + "BGRFIDDown.");
                }
                if (DC.inputMethodFirstTime == false)
                {
                    if (DC.inputTypeSel.initInputMethod(this) == false)
                        DC.OpenErrorForm();
                    else
                        DC.inputMethodFirstTime = true;
                }
                if (DC.EMFirstTime == false)
                {

                    if (DC.EmTypeSel.initEM() == false)
                        DC.OpenErrorForm();
                    else
                        DC.EMFirstTime = true;
                }
            }
            else
            {
                DC.loadImages(this, DC.IMAGEFOLLOC + "BGServerDown.");
            }
            DC.printTypeSel.OutOfPaper();
        }

        // Button Visibility
        public void ButtonVisibility()
        {
            // Student ID TextBox Visibility Check
            if (DC.dAHolder[(int)DC.dAName.TextBoxStudentIDVisible] == "N")
                this.textBoxStudentID.Visible = false;
        }

        // Shaping the Button
        public void ButtonShape()
        {
            // If default
            if (DC.dAHolder[(int)DC.dAName.ButtonShape] == "Default")
            {
                // Do Nothing
            }
            //else change to rounded rectangle
            else
            {
              //  DC.GraphicRound(new GraphicsPath(), this.panelWiForm1, true);
                DC.GraphicRound(new GraphicsPath(), this.textBoxStudentID, false);
                DC.GraphicRound(new GraphicsPath(), this.textBoxStudentPin, false);
            }
        }

        // Set the font,text and color of button
        public void ButtonFont()
        {
            try
            {
                DC.setFontTextColor(DC.dpLang,this.labelStudentID, (int)dpH.dpE.dpLab1PPC);
                DC.setFontTextColor(DC.dpLang,this.labelStudentPin, (int)dpH.dpE.dpLab1Pin);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11001:" + e.ToString());
            }
        }

        // Initialize MediaPlayer
        public void MediaPlayerInit()
        {
            this.axWindowsMediaPlayerForm1.uiMode = "none";
            this.axWindowsMediaPlayerForm1.fullScreen = false;
            this.axWindowsMediaPlayerForm1.settings.setMode("loop", true);
            this.axWindowsMediaPlayerForm1.windowlessVideo = false;
            try
            {
                this.axWindowsMediaPlayerForm1.URL = DC.VIDEOFOLLOC + "Card." + DC.dAHolder[(int)DC.dAName.VideoFormat];
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11002:" + ex.ToString());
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
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11003:" + ex.ToString());
            }
        }

        // Timer and Dependency initialization
        public void TimerNDepInit()
        {
            // Initialize timers based on input method
            switch (DC.dAHolder[(int)DC.dAName.InputType1])
            {
                case "BioMetric":
                    inputTmr.Interval = 100;
                    break;
                case "TagReader":
                    inputTmr.Interval = 100;
                    break;
                case "BioMetric_eF":
                case "BioMetric_eAll":
                    inputTmr.Interval = 100;
                    break;
                case "BioMetric_eFKCT":
                    inputTmr.Interval = 100;
                    break;
                case "CardReader":
                    inputTmr.Interval = 10;
                    break;
                case "CardReader1":
                    inputTmr.Interval = 10;
                    break;
                case "UH001":
                    inputTmr.Interval = 10;
                    break;
                default:
                    inputTmr.Interval = 1000;
                    break;
            }
            // Attempts Count Initialization
          //  attemptsLength = 1000 / inputTmr.Interval;
            // Start the InputTimer
            inputTmr.Tick += new EventHandler(inputTmr_Tick);
            inputTmr.Start();
        }

        // On triggering Input Timer
        private void inputTmr_Tick(object sender, EventArgs e)
        {
            // Input method timer
            if (tmrSet == false)
            {
                tmrSet = true;
                if (DC.inputMethodFirstTime == true && DC.inputTypeSel.readId() == true)
                    chkPWDisplay();
                else
                    tmrSet = false;
            }
            // Check for time left and close accordingly
         //   if ((timeLeft > 0) && attempts % attemptsLength == 0)
       //         this.labelTmrLeft.Text = (--timeLeft).ToString() + DC.dpLang[(int)dpH.dpE.dpSecLeft];
        //    else if(timeLeft <= 0)
       //          ResetFunc();
      //      attempts++;
        }
        public void ResetFunc()
        {
            
        }
        // On pressing a Key in Student ID Text Box
        private void textBoxStudentID_KeyDown(object sender, KeyEventArgs e)
        {

        }

        public void shutDownSequence()
        {
           
            Process.Start("shutdown", "/s /t 15");    // starts the shutdown application 
                                                     // the argument /s is to shut down the computer
                                                     // the argument /t 0 is to tell the process that 
                                                     // the specified operation needs to be completed 
                                                     // after 0 seconds
            this.Close();
        }

        // Check if pin needs to be displayed
        public void chkPWDisplay()
        {
            // If Pin not required
            if (DC.dAHolder[(int)DC.dAName.PinRequire] == "N")
            {
                this.textBoxStudentID.Text = "";
                ProcessID();
            }
            // If pin required
            else
            {
                // Display
                this.labelStudentPin.Visible = true;
                this.textBoxStudentPin.Visible = true;
                this.textBoxStudentPin.Focus();
            }
        }

        // Process ID after retreiving
        public void ProcessID()
        {
          //  timeLeft = int.Parse(DC.dAHolder[(int)DC.dAName.WaitOnEachPage]);

            // If patron details retreived
            if (DC.connTypeSel.PatronBaseRetrieve() == true)
            {
                // else if library accounts/ scan not require , open Form3
                    if (myForm3 != null)
                        myForm3.Close();
                    myForm3 = new FormMainA3();
                    myForm3.Show();
            }
            // else
            else
            {
                // Open Error Form
                DC.OpenErrorForm();
            }
            // Close the current form
           // this.Close();
        }

        // On giving pin
        private void textBoxStudentPin_KeyDown(object sender, KeyEventArgs e)
        {

        }

        // On closing the FormMain1
        private void FormMain1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Stop all the timers if it is running
                tmrSet = true;
                inputTmr.Stop();
                refreshScreenTmr.Stop();
            //    AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.NoOfPeople], DC.dAHolder[(int)DC.dAName.NoOfPeople]);
                // Stop Media Player
                if (this.axWindowsMediaPlayerForm1.playState == WMPLib.WMPPlayState.wmppsPlaying)
                    this.axWindowsMediaPlayerForm1.Ctlcontrols.stop();
                task.SetTaskbarState(taskState);
                DC.formTriggerTmr.Stop();
                DC.connTypeSel.ClosingComm();
                DC.readerTypeSel.closeRFIDReader();
                DC.EmTypeSel.closeEM();
                hk.UnRegisterHotKeyFunc(this, 0);
            }
            catch
            {

            }
            if ((DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eF") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eAll") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eFKCT") || (DC.dAHolder[(int)DC.dAName.InputType1] == "DemoBioAdmin"))
            {
                DC.inputTypeSel.unInitInputMethod();
            }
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
                    DC.FormConfig = 1;
                    if (myFormPass != null)
                    {
                        myFormPass.Close();
                    }
                    myFormPass = new FormPassword();
                    myFormPass.Show();
                }
            }
            base.WndProc(ref m);
        }
        public void InitializeTimers()
        {
            // The timer that is used when settings are getting changed
            DC.tmrFormMain0.Interval = 2;
            DC.tmrFormMain0.Tick += new EventHandler(this.tmrFormMain0SettingsChange);

            DC.tmrFormConfig3.Interval = 2;
            DC.tmrFormConfig3.Tick += new EventHandler(this.tmrFormConfig3SettingsChange);

            DC.tmrFormConfig2.Interval = 2;
            DC.tmrFormConfig2.Tick += new EventHandler(this.tmrFormConfig2SettingsChange);

            refreshScreenTmr.Interval = 3000;
            refreshScreenTmr.Tick += new EventHandler(this.refreshScreenTmr_Tick);
            refreshScreenTmr.Start();
        }

        private void tmrFormMain0SettingsChange(object sender, EventArgs e)
        {
            DC.tmrFormMain0.Stop();
            Form fc = Application.OpenForms["FormMainA1"];
            if (fc != null)
            {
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
        private void refreshScreenTmr_Tick(object sender,EventArgs e)
        {
            refreshScreenTmr.Stop();
            PeopleC();
            refreshScreenTmr.Start();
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
    }
}
