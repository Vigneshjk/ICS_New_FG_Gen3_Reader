using System;
using System.Windows.Forms;
using System.Drawing;
using System.Text;

namespace _2CQR
{
    public partial class FormConfig2 : Form
    {
        public bool changeMade = false;

        // Field Constructor
        public FormConfig2()
        {
            InitializeComponent();
            foreach (Control control in this.Controls)
            {
                DC.SelfServiceResize(control);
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
        private void FormAdvancedSettingsAdmin_Load(object sender, EventArgs e)
        {
            try
            {
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BGConfig2." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            catch (Exception ex)
            {
                DC.errMsg = "ErrCode 043: \r Images required for \r Loading Config2 Not \r Found";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                DC.OpenErrorForm();
            }
            // Get the default/ changed value of the TextBox, ComboBox
            this.comboBoxDataModel.Text = DC.dAHolder[(int)DC.dAName.DataModelN];
            this.comboBoxCountryCode.Text = DC.dAHolder[(int)DC.dAName.CountryCodeN];
            this.textBoxLibraryCode.Text = DC.dAHolder[(int)DC.dAName.LibraryCodeN];
            this.comboBoxInputType1.Text = DC.dAHolder[(int)DC.dAName.InputType1];
            this.textBoxShutDownSeq.Text = DC.dAHolder[(int)DC.dAName.ShutDownSeq];
            this.textBoxInTRPattern.Text = DC.dAHolder[(int)DC.dAName.TagReaderPattern];
            this.checkBox2CQRTagging.Checked = (DC.dAHolder[(int)DC.dAName._2CQRTagging] == "Y") ? true : false;
            this.textBoxUIDReaderLocalQuery.Text = DC.dAHolder[(int)DC.dAName.UIDReaderLocalLink];
            this.comboBoxTagType.Text = DC.dAHolder[(int)DC.dAName.TagTypeSecurity];
        }

        // On closing the form
        private void FormAdvancedSettingsAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            // If changes made
            if (changeMade == true)
            {
                DES des = new DES();
                // Set the value to the particular key
                DC.dAHolder[(int)DC.dAName.DataModelN] = this.comboBoxDataModel.Text;
                DC.dAHolder[(int)DC.dAName.CountryCodeN] = this.comboBoxCountryCode.Text;
                DC.dAHolder[(int)DC.dAName.LibraryCodeN] = this.textBoxLibraryCode.Text;
                DC.dAHolder[(int)DC.dAName.ShutDownSeq] = this.textBoxShutDownSeq.Text;
                DC.dAHolder[(int)DC.dAName.TagReaderPattern] = this.textBoxInTRPattern.Text;
                DC.dAHolder[(int)DC.dAName._2CQRTagging] = this.checkBox2CQRTagging.Checked == true ? "Y" : "N";
                DC.dAHolder[(int)DC.dAName.UIDReaderLocalLink] = this.textBoxUIDReaderLocalQuery.Text;
                DC.dAHolder[(int)DC.dAName.TagTypeSecurity] = this.comboBoxTagType.Text;

                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.ReaderTypeN], des.DesEncryption(DC.dAHolder[(int)DC.dAName.ReaderTypeN], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.DataModelN], des.DesEncryption(DC.dAHolder[(int)DC.dAName.DataModelN], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.CountryCodeN], des.DesEncryption(DC.dAHolder[(int)DC.dAName.CountryCodeN], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.LibraryCodeN], des.DesEncryption(DC.dAHolder[(int)DC.dAName.LibraryCodeN], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.ShutDownSeq], des.DesEncryption(DC.dAHolder[(int)DC.dAName.ShutDownSeq], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.TagReaderPattern], des.DesEncryption(DC.dAHolder[(int)DC.dAName.TagReaderPattern], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName._2CQRTagging], des.DesEncryption(DC.dAHolder[(int)DC.dAName._2CQRTagging], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.UIDReaderLocalLink], des.DesEncryption(DC.dAHolder[(int)DC.dAName.UIDReaderLocalLink], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.TagTypeSecurity], des.DesEncryption(DC.dAHolder[(int)DC.dAName.TagTypeSecurity], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));

                if ((DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eF") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eAll") || (DC.dAHolder[(int)DC.dAName.InputType1] == "BioMetric_eFKCT") || (DC.dAHolder[(int)DC.dAName.InputType1] == "DemoBioAdmin"))
                {
                    DC.inputTypeSel.unInitInputMethod();
                }
                DC.tmrFormConfig2.Start();
                DC.dAHolder[(int)DC.dAName.InputType1] = this.comboBoxInputType1.Text;
                AppSetting.SetAppSetting(DC.dAKeys[(int)DC.dAName.InputType1], des.DesEncryption(DC.dAHolder[(int)DC.dAName.InputType1], UTF8Encoding.UTF8.GetBytes("BuMdFerf34poKVM1".ToCharArray()), UTF8Encoding.UTF8.GetBytes("78RTrtRT".ToCharArray())));

                changeMade = false;

                MessageBox.Show("Saved Successfully.Please wait while the configuration is applied");
            }
        }

        // On Clicking Cancel button
         private void labelCancel_Click(object sender, EventArgs e)
         {
             // Close the form after discarding the changes
             changeMade = false;
             this.Close();
         }

        // On clicking Save and Exit button
         private void labelSavenExit_Click(object sender, EventArgs e)
         {
             // Close the form after saving the changes
             changeMade = true;
             //mainForm.ChangesMade();
             this.Close();
         }

        private void buttonBackup_Click_1(object sender, EventArgs e)
        {
            backup();
        }

        private string backup()
        {
            try
            {
                string diskLocation = @"C:\2CQR\ICS\Sync\ICS" + DateTime.Now.ToString("yyyy_MM_ddHHmmss") + ".bak";

                DemoSql sql = new DemoSql();
                if (sql.initConnection())
                {
                    string backupCommand = $"BACKUP DATABASE {DC.dAHolder[(int)DC.dAName.DataBaseICS]} TO DISK = '{diskLocation}'";

                    sql.sqlFunction(backupCommand, "Backup");
                    MessageBox.Show("Backup successful");
                    sql.closeConnection();
                    return "Backup successful";
                }
                else
                {
                    return "Backup Failed";
                }

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Backup Failed " + ex.ToString());
                return "Backup Failed";                
            }
        }

    }
}
