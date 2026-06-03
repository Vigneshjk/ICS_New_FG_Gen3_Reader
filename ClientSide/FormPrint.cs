using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace _2CQR
{
    public partial class FormPrint : Form
    {
        private System.Windows.Forms.Timer tmrLeft = new System.Windows.Forms.Timer();
        private int timeLeft = int.Parse(DC.dAHolder[(int)DC.dAName.WaitOnEachPage]);
        private bool firstTime = true;
        public FormPrint()
        {
            InitializeComponent();
            DoItFirst();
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


        // Do this functionality first        
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;
            ButtonShape();
            ButtonText();
            // Init Media Player
            MediaPlayerInit();
            // Load Images
            ImagesLoading();

            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                if (control == this.panelWiForm1)
                    DC.resizeFlag = true;
                DC.SelfServiceResize(control);
            }

            // Button back's visibility control
            if (DC.dAHolder[(int)DC.dAName.KeyBack] == "Y")
                this.buttonBack.Visible = true;

            tmrLeft.Tick += new EventHandler(tmrLeft_Tick);
            tmrLeft.Interval = 1000;
            tmrLeft.Start();

        }

        // Initialize MediaPlayer
        public void MediaPlayerInit()
        {
            this.axWindowsMediaPlayerForm1.uiMode = "none";
            this.axWindowsMediaPlayerForm1.fullScreen = false;
            this.axWindowsMediaPlayerForm1.settings.setMode("loop", true);
           // this.axWindowsMediaPlayerForm1.stretchToFit = true;

            try
            {
                this.axWindowsMediaPlayerForm1.URL = DC.VIDEOFOLLOC + "Print." + DC.dAHolder[(int)DC.dAName.VideoFormat];
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM21003:" + ex.ToString());
            }
        }

        private void tmrLeft_Tick(object sender, EventArgs e)
        {
            if(firstTime == true)
            {
                firstTime = false;
            }
            if (timeLeft > 0)
            {
                this.labelTmrLeft.Text = (--timeLeft).ToString() + DC.dpLang[(int)dpH.dpE.dpSecLeft];
            }
            else if (timeLeft <= 0)
                this.Close();
        }

        // Load Images
        public void ImagesLoading()
        {
            //Load Images
            try
            {
                // Load the image
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGPrint." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonBack.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButBack." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoPr1002:" + ex.ToString());

            }
        }
        public void ButtonText()
        {
            DC.setFontTextColor(DC.dpLang,this.labelPrintMessage, (int)dpH.dpE.dpLabPHed);
            DC.setFontTextColor(DC.dpLang,this.buttonBack, (int)dpH.dpE.dpButPBak);
            DC.setFontTextColor(DC.dpLang,this.labelTmrLeft, (int)dpH.dpE.dpTmeLeft);
        }

        public void ButtonShape()
        {

            if (DC.dAHolder[(int)DC.dAName.ButtonShape] == "Default")
            {
                // gp.Reset();
                // this.buttonIssue.Invalidate();
                // this.Refresh();
            }
            else
            {
               // DC.GraphicRound(new GraphicsPath(), this.panelWiForm1, true);
                DC.GraphicRound(new GraphicsPath(), this.buttonBack, false);
            }
        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormPrint_Load(object sender, EventArgs e)
        {
            DC.temp = true;
        }
    }
}
