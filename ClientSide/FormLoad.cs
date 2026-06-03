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
    public partial class FormLoad : Form
    {
        public FormLoad(string imgName)
        {
            InitializeComponent();
            this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGLoad." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            this.label1.Image = Image.FromFile(DC.IMAGEFOLLOC + imgName + "." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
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
    }
}
