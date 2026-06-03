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
    public partial class FormMainL : Form
    {
        public FormMainL()
        {
            InitializeComponent();
            DoItFirst();
        }

        public void DoItFirst()
        {
            try
            {
                LoadImages();
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "FoReCh1001:" + e.ToString());
            }
        }

        public void LoadImages()
        {
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG0." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "FoReCh1002:" + e.ToString());
            }
        }

        private void buttonoK_Click(object sender, EventArgs e)
        {
            if (this.radioButtonFeig.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "FEIG";
            else if (this.radioButtonFGUid.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "FEIGUid";
            else if (this.radioButtonFgGen3.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "FGGen3";
            else if (this.radioButtonZg.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "ZigZagee";
            else if (this.radioButtonUHFFeig.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "UHFFeig";
            else if (this.radioButtonUHFFG1.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "UHFFeig1";
            else if (this.radioButtonKeyboardreader.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "KeyBoardReader";
            else if (this.radioButtonH003.Checked == true)
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "H003";
            else
                DC.dAHolder[(int)DC.dAName.ReaderTypeN] = "DemoReader";
            new DESLoadStore().StoreConfiguration();
            this.Close();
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
