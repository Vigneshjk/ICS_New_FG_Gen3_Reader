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
    public partial class FormEM : Form, InterEM
    {
        FormLoad myForm = new FormLoad("ScanErrInfo");
        private static int noOfPeople = 0;
        private static DateTime prevDate = DateTime.Now;
        public FormEM()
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

        public bool EMMode(string value, bool yesOrNo)
        {
            if (yesOrNo == true)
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
            return true;
        }
        public void thumbIt()
        {
            try
            {
                string relayOn = "";
                string relayOff = "";
                if (DC.Functionality == 0 || DC.Functionality == 3)
                {
                    relayOn = "ADD_CONTROL_ON\r";
                    relayOff = "ADD_CONTROL_OFF\r";
                }
                else
                {
                    relayOn = "MODE_CHANGE_ON\r";
                    relayOff = "MODE_CHANGE_OFF\r";
                }
                string[] temp = DC.dAHolder[(int)DC.dAName.EMInterval].Split(',');
                System.Threading.Thread.Sleep(int.Parse(temp[0]));
                EMMode(relayOn, DC.EMdAHolder[(int)EMHelper.dAName.thumbit1]);
                System.Threading.Thread.Sleep(int.Parse(temp[1]));
                EMMode(relayOff, DC.EMdAHolder[(int)EMHelper.dAName.thumbit2]);
                System.Threading.Thread.Sleep(int.Parse(temp[2]));
                EMMode(relayOn, DC.EMdAHolder[(int)EMHelper.dAName.thumbit3]);
                System.Threading.Thread.Sleep(int.Parse(temp[3]));
                EMMode(relayOff, DC.EMdAHolder[(int)EMHelper.dAName.thumbit4]);
                System.Threading.Thread.Sleep(int.Parse(temp[4]));
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EemFo1003:" + e.ToString());
            }
        }

        public void closeEM()
        {
            try
            {
                EMMode("ADD_CONTROL_OFF\r", DC.EMdAHolder[(int)EMHelper.dAName.closeem1]);
                EMMode("MODE_CHANGE_OFF\r", DC.EMdAHolder[(int)EMHelper.dAName.closeem2]);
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
                //    if (entered == false)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Detected");

                    byte[] buffer = new byte[9];
                    serialPortEM.Read(buffer, 0, 9);
                    DC.RecEm = System.Text.Encoding.ASCII.GetString(buffer);

                    if (DC.RecEm == "SNS_1_TRG")
                    {
                        if (DateTime.Now.Subtract(prevDate).TotalSeconds < 2)
                        {
                            noOfPeople++;
                        }
                        else
                            noOfPeople = 0;
                        prevDate = DateTime.Now;
                        if (noOfPeople == 3)
                        {
                            DC.noOfPeople++;
                            noOfPeople = 0;
                        }
                        //   entered = true;
                        DC.ErrorLogFile(DC.ERRFILELOC, "nOoFpe" + DC.noOfPeople.ToString());
                    }
                }
                serialPortEM.DiscardInBuffer();

            }
            catch { }
        }

        public bool CheckForSensor()
        {
            /*   try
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

               }*/
            return true;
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