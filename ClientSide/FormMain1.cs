using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Printing;
using System.Diagnostics;

namespace _2CQR
{
    public partial class FormMain1 : Form
    {
        #region Declaration 
 
        // Timer and dependencies used in the form
        private System.Windows.Forms.Timer inputTmr = new System.Windows.Forms.Timer();
        private bool tmrSet = false;
        #endregion

        // Field Constructor
        public FormMain1()
        {
            // Initialize Component
            InitializeComponent();
            DoItFirst();
        }

        // Do this functionality first        
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            DC.chargedItemCnt = 0;
            DC.MaxLimit = "";
            // Check for Button Visibility
            ButtonVisibility();
            // Shape the Button
            ButtonShape();
            // Set Font, Text and colour of Button
            ButtonFont();
            // Load Images
            ImagesLoading();

            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);

            }// Initialize timer and Dependent variables
            TimerNDepInit();
        }

      

        // Button Visibility
        public void ButtonVisibility()
        {
            // Student ID TextBox Visibility Check
            if (DC.dAHolder[(int)DC.dAName.TextBoxStudentIDVisible] == "N")
                this.textBoxStudentID.Visible = false;
            // Button back's visibility control
            if (DC.dAHolder[(int)DC.dAName.KeyBack] == "Y")
                this.buttonBack.Visible = true;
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
                DC.GraphicRound(new GraphicsPath(), this.buttonBack, false);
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
                DC.setFontTextColor(DC.dpLang,this.buttonBack, (int)dpH.dpE.dpBut1Bak);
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
        }

        // On pressing a Key in Student ID Text Box
        private void textBoxStudentID_KeyDown(object sender, KeyEventArgs e)
        {
            // if the key pressed is enter
            if (e.KeyCode == Keys.Enter)
            {
                tmrSet = true;
                // Copy the student ID to DPid and call student key down functionality
                DC.dpID = this.textBoxStudentID.Text;
                chkPWDisplay();
            }
        }

        // Check if pin needs to be displayed
        public void chkPWDisplay()
        {
            if (DC.dpID == DC.dAHolder[(int)DC.dAName.ShutDownSeq])
            {
                shutDownSequence();
                this.Close();
            }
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

        public void shutDownSequence()
        {

            Process.Start("shutdown", "/s /t 15");    // starts the shutdown application 
                                                      // the argument /s is to shut down the computer
                                                      // the argument /t 0 is to tell the process that 
                                                      // the specified operation needs to be completed 
                                                      // after 0 seconds
            this.Owner?.Close();
        }


        // Process ID after retreiving
        public void ProcessID()
        {

            DC.inputTypeSel.getItemNo();
            DC.otherDetails = new string[2];
            DC.ErrorLogFile(DC.ERRFILELOC, "ProcessID:True ");

            // If patron details retreived
            if (DC.connTypeSel.PatronBaseRetrieve() == true)
            {
                if (DC.Functionality == 3 || DC.Functionality == 2)
                {
                    DC.errMsg = "";
                    if (!DC.connTypeSel.PatronDetailRetreive())
                    {
                        DC.OpenErrorForm();
                        this.Close();
                        return;
                    }
                }

                bool isPolicyRequired =
                    DC.dAHolder[(int)DC.dAName.PolicyRequired] == "Y";

                //// 🔹 POLICY FORM COMES FIRST
                // 🔹 POLICY FORM ONLY FOR FUNCTIONALITY 0
                if (isPolicyRequired && DC.Functionality == 0)
                {
                    DC.notify = "FormPolicy";
                }

                // If renew, open Form2
                else if ((DC.Functionality == 3) && (DC.dAHolder[(int)DC.dAName.RenewalMode] == "A"))
                {
                    DC.notify = "FormMain2";
                }
                // else if library accounts/ scan not require , open Form3
                else if ((DC.dAHolder[(int)DC.dAName.ScanRequire] == "N") || (DC.Functionality == 2))
                {
                    DC.notify = "FormMain3";
                }
                // Else open Form2
                else
                {
                    DC.opString = "";
                    DC.notify = "FormMain2";
                }
            }
            // else
            else
            {
                // Open Error Form
                DC.OpenErrorForm();
            }
            // Close the current form
            this.Close();
        }

        // On giving pin
        private void textBoxStudentPin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Get the Pin
                DC.pinNo = "|AD" + this.textBoxStudentPin.Text;
                this.textBoxStudentID.Text = "";
                this.textBoxStudentPin.Text = "";
                // Process ID if matches
                ProcessID();
            }
        }

        // On clicking the Back Button
        private void buttonBack_Click(object sender, EventArgs e)
        {
            // Clsoe the form
            this.Close();
        }

        // On closing the FormMain1
        private void FormMain1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop all the timers if it is running
            tmrSet = true;
            inputTmr.Stop();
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
    }
}
