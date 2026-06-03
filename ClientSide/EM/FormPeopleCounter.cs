using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace _2CQR
{
    public partial class FormPeopleCounter : Form
    {
        FormLoad myForm = new FormLoad("ScanErrInfo");
        private static bool firstTimeEnter = false;
        public FormPeopleCounter()
        {
            InitializeComponent();
        }

        public bool initEM()
        {
            try
            {
                serialPortEM.PortName = "COM" + DC.dAHolder[(int)DC.dAName.EMComPortNo];
                serialPortEM.BaudRate = 115200;
                serialPortEM.Open();
                return true;
            }
            catch (Exception e)
            {
                DC.errMsg = "EEmFo1001 - EM Mode not activated";
                DC.ErrorLogFile(DC.ERRFILELOC, "EEmFo1001" + e.ToString());
                return false;
            }
        }

        public bool EMMode(string value)
        {
            return true;
        }

        public void thumbIt()
        {
           
        }

        public bool SetOutput(string value)
        {
            if (DC.EMFirstTime == true)
            {
                try
                {
                    serialPortEM.Write(value);
                    return true;
                }
                catch (Exception e)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "EemFo1002:" + e.ToString());
                    return false;
                }
            }
            return false;
        }

        public string PeopleCounter()
        {
            try
            {
                string datePeople = DC.dAHolder[(int)DC.dAName.NoOfPeople].Split('-')[0];
                string noPeople = DC.dAHolder[(int)DC.dAName.NoOfPeople].Split('-')[1];
                if (noPeople != "0")
                {
                    if (DateTime.Now.ToString("dd/MM/yyyy") == datePeople)
                    {
                        DC.noOfPeople = UInt64.Parse(noPeople);
                        return noPeople;
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.PEOPLECOUNTERLOC, DC.dAHolder[(int)DC.dAName.NoOfPeople]);
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM01002:" + e.ToString());
            }
            return "0";
        }
        public void closeEM()
        {
            try
            {
                serialPortEM.Close();
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EemFo1004:" + e.ToString());
            }
        }

        private void serialPortEM_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Enter Seriap port");
                try
                {
                    byte[] buffer = new byte[9];
                    serialPortEM.Read(buffer, 0, 9);
                    DC.RecEm = System.Text.Encoding.ASCII.GetString(buffer);
                    DC.ErrorLogFile(DC.ERRFILELOC, "RECeM" + DC.RecEm);
                }
                catch { }
                serialPortEM.DiscardInBuffer();
                if (DC.RecEm == "SNS_1_TRG")
                {
                    if (firstTimeEnter == true)
                    {
                        firstTimeEnter = false;
                    }
                    else
                    {
                        DC.noOfPeople++;
                        DC.dAHolder[(int)DC.dAName.NoOfPeople] = DC.dAHolder[(int)DC.dAName.NoOfPeople].Split('-')[0] + DC.noOfPeople + ";";
                        firstTimeEnter = true;
                    }
                }
                DC.RecEm = "";

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EM-Sens" + ex.ToString());
            }
        }

        public void CheckForPeople()
        {
            
        }
        public bool CheckForSensor()
        {
            try
            {
                if ((DC.dAHolder[(int)DC.dAName.Sensor] == "Y" && DC.RecEm == "SNS_1_TRG\r") || (DC.dAHolder[(int)DC.dAName.Sensor] == "N"))
                {
                    DC.RecEm = "";
                    int tempTags = DC.readerTypeSel.getNoOfTags();
                    if (tempTags == 1)
                    {
                        myForm.Hide();
                        return true;
                    }
                    else if (tempTags == 0)
                    {
                        myForm.Hide();
                        return false;
                    }
                    else
                        myForm.Show();
                }
                return false;
            }
            catch
            {
                return false;

            }
        }

        public void closeErrForm()
        {
            if (myForm != null)
                myForm.Close();
        }

        public void HideErrForm()
        {
            myForm.Hide();
        }
    }
}