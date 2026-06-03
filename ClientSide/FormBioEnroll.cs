using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Suprema;
using System.Threading;

namespace _2CQR
{
    public partial class FormBioEnroll : Form
    {

        // Timer Declaration - Used for Scanner Check Routine
        private System.Windows.Forms.Timer Biotmr;

        public BioMetric bio = new BioMetric();
        public FormBioEnroll()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            DC.resizeFlag = false;
            foreach (Control control in this.Controls)
            {
                DC.SelfServiceResize(control);
            }
            this.textBoxBioName.Enabled = false;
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

        private void labelClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Timer Tick
        private void BioTimerTick(object sender, EventArgs e)
        {
            Biotmr.Stop();
            // Stop the Timer, Identify the Pattern and Send the User ID
            if (DC.inputMethodFirstTime == true)
            {
                if (DC.inputTypeSel.readId())
                {
                    if (DC.dpID != "User Does Not Exist")
                    {
                        this.labelSts.Text = "Duplicate Entry: " + DC.dpID;
                    }
                    else
                    {
                        DC.VerifyTemplate = DC.IdentifyTemplate;
                        DC.VerifyTemplateSize = DC.IdentifyTemplateSize;
                        if (DC.bioConnTypeSel.AddDatabase(this.textBoxBioUserId.Text))
                        {
                            this.labelSts.Text = "Patron Enrolled";
                            try
                            {
                                DC.demoPatronName[int.Parse(this.textBoxBioUserId.Text) - 1] = this.textBoxBioName.Text;
                            }
                            catch
                            {

                            }
                            if (!(DC.bioConnTypeSel.GetDataCount() && DC.bioConnTypeSel.GetDataBaseData()))
                                MessageBox.Show("Server Not Connected");
                        }
                        else
                        {
                            this.labelSts.Text = DC.errMsg;
                            DC.ErrorLogFile(DC.ERRFILELOC, "Enroll Data Failed");
                        }
                    }
                }
                else
                    Biotmr.Start();
            }
        }

        private void FormBioEnroll_Load(object sender, EventArgs e)
        {
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGBioEnroll." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            catch
            {

            }
            // Initialize timer with eventHandler and time interval
            Biotmr = new System.Windows.Forms.Timer();
            Biotmr.Tick += new EventHandler(this.BioTimerTick);
            Biotmr.Interval = 1000;
        //    Biotmr.Start();

        }
         private void buttonRefresh_Click(object sender, EventArgs e)
        {
            Biotmr.Stop();
            this.textBoxBioUserId.Enabled = true;
            this.textBoxBioName.Enabled = false;
            this.textBoxBioUserId.Text = "";
            this.textBoxBioName.Text = "";
           // Biotmr.Start();
        }

        private void textBoxBioUserId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    int temp = int.Parse(this.textBoxBioUserId.Text);
                    if (temp <= 10 && temp >= 0)
                    {
                        this.textBoxBioUserId.Enabled = false;
                        this.textBoxBioName.Enabled = true;
                        this.textBoxBioName.Focus();
                    }
                }
                catch
                {
                    this.textBoxBioUserId.Text = "";
                    MessageBox.Show("Enter ID Between 1 and 10");
                }
            }
        }

        private void FormBioEnroll_FormClosing(object sender, FormClosingEventArgs e)
        {
            Biotmr.Stop();
        }

        private void textBoxBioName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.textBoxBioName.Enabled = false;
                Biotmr.Stop();
                Biotmr.Start();
            }
        }
    }
}