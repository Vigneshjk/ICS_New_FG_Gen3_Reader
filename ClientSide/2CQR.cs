using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _2CQR
{
    public partial class _2CQR : Form
    {
        private System.Windows.Forms.Timer FrmClosetmr = new System.Windows.Forms.Timer();
        public _2CQR()
        {
            InitializeComponent();
            FrmClosetmr.Interval = 2;
            FrmClosetmr.Tick += new EventHandler(this.formcloseTmr_Tick);
        }

        private void _2CQR_Activated(object sender, EventArgs e)
        {
            FrmClosetmr.Start();
        }
        private void formcloseTmr_Tick(object sender, EventArgs e)
        {
            try
            {
                if (this.WindowState == FormWindowState.Normal)
                {
                    FrmClosetmr.Stop();
                    DC.notify = "MainForm";
                    this.Close();
                }
            }
            catch(Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
            }
        }
    }
}