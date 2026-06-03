using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text;

namespace _2CQR
{
    public partial class FormHelp : Form
    {
        public FormHelp()
        {
            InitializeComponent();
            DoItFirst();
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

        public void DoItFirst()
        {
            try
            {
                DC.setFontTextColor(DC.dpLang,this.labelHelpHead, (int)dpH.dpE.dpLabHepHed);
                if (DC.lang == "Lang1")
                    this.labelHelp.Text = System.IO.File.ReadAllText(DC.tempPath +"Help//Lang1.txt", Encoding.Default);
                else
                    this.labelHelp.Text = System.IO.File.ReadAllText(DC.tempPath +"Help//Lang2.txt", Encoding.Default);
            }
            catch
            {

            }
        }
        private void labelClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormHelp_Load(object sender, EventArgs e)
        {
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGHelp." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            catch(Exception ex)
            {
                DC.errMsg = "ErrCode 045: \r Images required for \r Loading Form Help \r Not Found";
                DC.ErrorLogFile(DC.ERRFILELOC,DC.errMsg + "-" + ex.ToString());
                DC.OpenErrorForm();
            }

        }
    }
}
