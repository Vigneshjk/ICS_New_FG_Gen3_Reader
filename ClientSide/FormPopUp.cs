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
    public partial class FormPopUp : Form
    {
        public FormPopUp()
        {
            InitializeComponent();
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormPopUp_Load(object sender, EventArgs e)
        {
            this.Location = new Point(Screen.PrimaryScreen.Bounds.Width - 590, Screen.PrimaryScreen.Bounds.Height - 300);
            this.label2.Text = DC.popUpMsg;
        }
    }
}
