using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace _2CQR
{
    public partial class FormErr : Form
    {
        public System.Windows.Forms.Timer tmrClose = new System.Windows.Forms.Timer();
        // Field constructor
        public FormErr()
        {
            // Initialize component
            InitializeComponent();
           
            this.WindowState = FormWindowState.Maximized;
            foreach (Control control in this.Controls)
            {
                DC.SelfServiceResize(control);
            }
            ButtonText();
         //   if ((DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "AIssue") || (DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "Demo"))
            {
                tmrClose.Interval = 10000;
                tmrClose.Tick += new EventHandler(tmrClose_Tick);
                tmrClose.Start();
            }
        }

        private void tmrClose_Tick(object sender, EventArgs e)
        {
            tmrClose.Stop();
            this.Close();
        }

        public void ButtonText()
        {
            // Display Heading, UserName, ChargedItems Count
            DC.setFontTextColor(DC.dpLang,this.labelHeading, (int)dpH.dpE.dpLabEHed);
            DC.setFontTextColor(DC.dpLang,this.buttonReturnHomePage, (int)dpH.dpE.dpButEHme);
        }

        // On clicking Go to Home Page
        private void buttonReturnHomePage_Click(object sender, EventArgs e)
        {
            DC.errMsg = "";
            this.labelErrSts.Text = "";
            // Close all the forms
            //  this.Close();
            // Close error form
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

        // On loading the Error Form
        private void FormErr_Load(object sender, EventArgs e)
        {
           
            // If image is found in particular location
            try
            {
                // Load
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGErr." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.buttonReturnHomePage.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "ButErrHomePage." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // Catch if image not found
            catch(Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrCode 030: \r Images required for \r Loading Error Form \r Not Found" + "-" + ex.ToString());
            }

            // Display the error message in Error Form
            this.labelErrSts.Text = DC.errMsg;
        }
    }
}
