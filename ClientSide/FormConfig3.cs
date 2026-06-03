using System;
using System.Windows.Forms;
using System.Drawing;
using System.Text;

namespace _2CQR
{
    public partial class FormConfig3 : Form
    {
        // To indicate if changes are made
        private bool changesMade = false;

        // Field Constructor
        public FormConfig3()
        {
            InitializeComponent();
            foreach (Control control in this.Controls)
            {
                DC.SelfServiceResize(control);
            }
        }

        // On clicking Cancel button
        private void labelCancel_Click(object sender, EventArgs e)
        {
            // Make changemade false and close the form
            changesMade = false;
            this.Close();
        }

        // On Clicking Save and Exit Button
        private void labelSavenExit_Click(object sender, EventArgs e)
        {
            // Make changeMade true and close the form
            changesMade = true;
            this.Close();
        }

        // On closing the form
        private void FormConfig3_FormClosing(object sender, FormClosingEventArgs e)
        {
            // If changes made
            if (changesMade == true)
            {
                DES des = new DES();
                // Set the value to the particular key
                DC.dAHolder[(int)DC.dAName.SIP] = this.textBoxServerIP.Text;
                DC.dAHolder[(int)DC.dAName.SUN] = this.textBoxServerUN.Text;
                DC.dAHolder[(int)DC.dAName.SPass] = this.textBoxServerPass.Text;
                DC.dAHolder[(int)DC.dAName.SInsID] = this.textBoxInstitutionId.Text;
                DC.dAHolder[(int)DC.dAName.SUNBio] = this.textBoxSUNBio.Text;
                //DC.dAHolder[(int)DC.dAName.PassBio] = this.textBoxPassBio.Text;
                //DC.dAHolder[(int)DC.dAName.DataBaseBio] = this.textBoxDataBaseBio.Text;
                DC.dAHolder[(int)DC.dAName.MeansOfComm] = this.comboBoxMeansOfComm.Text;
                DC.dAHolder[(int)DC.dAName.DataBaseICS] = this.textBoxDataBaseICS.Text;
                DC.dAHolder[(int)DC.dAName.AddDBDetails] = this.textBoxAddDetailsDB.Text;
                DC.dAHolder[(int)DC.dAName.DBPort] = this.textBoxDatabasePort.Text;
                DC.dAHolder[(int)DC.dAName.CentralAdminLink] = this.textBoxCentralAdminLink.Text;
                DC.dAHolder[(int)DC.dAName.CentralAdminSystem] = this.textBoxCentalAdminSystem.Text;
                DC.dAHolder[(int)DC.dAName.CentralAdminBranch] = this.textBoxCentralAdminBranch.Text;
                DC.dAHolder[(int)DC.dAName.CentralAdminUniversity] = this.textBoxCentralAdminUniversity.Text;
                DC.dAHolder[(int)DC.dAName.SIPHandShake] = this.comboBoxHandshake.Text;





                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.SIP], des.DesEncryption(DC.dAHolder[(int)DC.dAName.SIP], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.SUN], des.DesEncryption(DC.dAHolder[(int)DC.dAName.SUN], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.SPass], des.DesEncryption(DC.dAHolder[(int)DC.dAName.SPass], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.SInsID], des.DesEncryption(DC.dAHolder[(int)DC.dAName.SInsID], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.SUNBio], des.DesEncryption(DC.dAHolder[(int)DC.dAName.SUNBio], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.PassBio], des.DesEncryption(DC.dAHolder[(int)DC.dAName.PassBio], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.DataBaseBio], des.DesEncryption(DC.dAHolder[(int)DC.dAName.DataBaseBio], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.DataBaseICS], des.DesEncryption(DC.dAHolder[(int)DC.dAName.DataBaseICS], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.MeansOfComm], des.DesEncryption(DC.dAHolder[(int)DC.dAName.MeansOfComm], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.SIPHandShake], des.DesEncryption(DC.dAHolder[(int)DC.dAName.SIPHandShake], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.AddDBDetails], des.DesEncryption(DC.dAHolder[(int)DC.dAName.AddDBDetails], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.DBPort], des.DesEncryption(DC.dAHolder[(int)DC.dAName.DBPort], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.CentralAdminLink], des.DesEncryption(DC.dAHolder[(int)DC.dAName.CentralAdminLink], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.CentralAdminSystem], des.DesEncryption(DC.dAHolder[(int)DC.dAName.CentralAdminSystem], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.CentralAdminBranch], des.DesEncryption(DC.dAHolder[(int)DC.dAName.CentralAdminBranch], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.CentralAdminUniversity], des.DesEncryption(DC.dAHolder[(int)DC.dAName.CentralAdminUniversity], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));

                if ((DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eF") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eAll") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eFKCT") || (DC.dAHolder[(int)DC.dAName.InputType1] == "DemoBioAdmin"))
                {
                    DC.inputTypeSel.unInitInputMethod();
                }

                DC.tmrFormConfig3.Start();
                changesMade = false;
                MessageBox.Show("Saved Successfully.Please wait while the configuration is applied");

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

        // On loading the form
        private void FormConfig3_Load(object sender, EventArgs e)
        {
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGConfig3." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            catch(Exception ex)
            {
                DC.errMsg = "ErrCode 044: \r Images required for \r Loading Config3 Not \r Found";
                DC.ErrorLogFile(DC.ERRFILELOC,DC.errMsg + "-" + ex.ToString());
                DC.OpenErrorForm();
            }
            // Copy the default value to the form
            this.textBoxServerIP.Text = DC.dAHolder[(int)DC.dAName.SIP];
            this.textBoxServerUN.Text = DC.dAHolder[(int)DC.dAName.SUN];
            this.textBoxServerPass.Text = DC.dAHolder[(int)DC.dAName.SPass];
            this.textBoxInstitutionId.Text = DC.dAHolder[(int)DC.dAName.SInsID];
            this.textBoxSUNBio.Text = DC.dAHolder[(int)DC.dAName.SUNBio];
            //this.textBoxPassBio.Text = DC.dAHolder[(int)DC.dAName.PassBio];
            //this.textBoxDataBaseBio.Text = DC.dAHolder[(int)DC.dAName.DataBaseBio];
            this.textBoxDataBaseICS.Text = DC.dAHolder[(int)DC.dAName.DataBaseICS];
            this.comboBoxMeansOfComm.Text = DC.dAHolder[(int)DC.dAName.MeansOfComm]; 
            this.textBoxAddDetailsDB.Text = DC.dAHolder[(int)DC.dAName.AddDBDetails];
            this.textBoxDatabasePort.Text = DC.dAHolder[(int)DC.dAName.DBPort];
            this.textBoxCentralAdminLink.Text = DC.dAHolder[(int)DC.dAName.CentralAdminLink];
            this.textBoxCentalAdminSystem.Text = DC.dAHolder[(int)DC.dAName.CentralAdminSystem];
            this.textBoxCentralAdminBranch.Text = DC.dAHolder[(int)DC.dAName.CentralAdminBranch];
            this.textBoxCentralAdminUniversity.Text = DC.dAHolder[(int)DC.dAName.CentralAdminUniversity];
            this.comboBoxHandshake.Text = DC.dAHolder[(int)DC.dAName.SIPHandShake];

        }
    }
}
