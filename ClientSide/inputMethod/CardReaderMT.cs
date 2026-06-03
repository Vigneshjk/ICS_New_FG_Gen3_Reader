using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using System.Threading;

namespace _2CQR
{
    public partial class CardReaderMT : Form,InterInputMethod
    {
        String s1;
        string carddata = "FF";
        String card_read_buffer = "R 01";
        string cardNo = null;
        string cardUid = null;
        string lastUID = "";

        public CardReaderMT()
        {
            InitializeComponent();
        }

        // Initialize Card Reader
        public bool initInputMethod(Control control)
        {
            SoftwareLicense.LicCheck lic = new SoftwareLicense.LicCheck();
            lic.SoftwareNo = 3;
            lic.SoftwareTypeDisplay = "2CQR_CardReader";
            lic.PathWorkingDirectory = @"C:\2CQR\CardReader\";
            lic.SInfo = DC.ReaderID;
            lic.OverLap = true;
            if (lic.LicChecker() == true)
            {
                return initCardReader();
            }
            else
            {
                DC.errMsg += "License Required for CardReader \r" + lic.ResultData + " \r Err Msg - \r " + lic.ErrMsg;
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
        }

        public bool initCardReader()
        {
            bool sts = true;
            List<string> serialPort1_name = ComPortNames("0403", "6001");
            if (serialPort1_name.Count > 0)
            {
                foreach (String s in SerialPort.GetPortNames())
                {
                    if (serialPort1_name.Contains(s))
                        DC.com_no = s.Substring(3);
                }
            }
            SetSerialPortSettings();
            sts = CheckReaderConnected();
            DC.cardReaderFunc = "ReadData";
            return sts;
        }

        // Get the Com Port Names
        List<string> ComPortNames(String VID, String PID)
        {
            String pattern = String.Format("^VID_{0}.PID_{1}", VID, PID);
            Regex _rx = new Regex(pattern, RegexOptions.IgnoreCase);
            List<string> comports = new List<string>();
            RegistryKey rk1 = Registry.LocalMachine;
            RegistryKey rk2 = rk1.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum");
            foreach (String s3 in rk2.GetSubKeyNames())
            {
                RegistryKey rk3 = rk2.OpenSubKey(s3);
                foreach (String s in rk3.GetSubKeyNames())
                {
                    if (_rx.Match(s).Success)
                    {
                        RegistryKey rk4 = rk3.OpenSubKey(s);
                        foreach (String s2 in rk4.GetSubKeyNames())
                        {
                            RegistryKey rk5 = rk4.OpenSubKey(s2);
                            try
                            {
                                RegistryKey rk6 = rk5.OpenSubKey("Device Parameters");
                                comports.Add((string)rk6.GetValue("PortName"));
                            }
                            catch
                            {

                            }
                        }
                    }
                }
            }
            // DC.SSNErrorLogFile(comports.ToString());
            return comports;
        }

        // To check if the reader is connected
        public bool CheckReaderConnected()
        {
            bool sts = true;
            try
            {
                DC.cardReaderFunc = "Initial";
                if (serialPort1.IsOpen == false)
                    serialPort1.Open();
                if (serialPort1.IsOpen == true)
                {
                    serialPort1.Write("I\r\n");
                    Thread.Sleep(500);
                    if (s1.Substring(0, 11) == "00 02 12 34")
                    {
                    }
                    else
                    {
                        DC.errMsg += "MT650 Reader not responding!\n Please disconnect, reconnect \r and restart application \r to try again";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        sts = false;
                    }
                    //  serialPort1.Close();
                }
            }
            catch (System.IO.IOException ex)
            {
                DC.errMsg += "Error occured when communicating \r with your serial port. \r Please try again  \r after reconnecting";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                sts = false;
            }
            catch (UnauthorizedAccessException ex)
            {
                DC.errMsg += "Serial Port cannot be \r used by more than 1 application.\n Please close any application \r using it";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                sts = false;
            }
            catch (Exception ex)
            {
                DC.errMsg += "Unable to communicate using \r Serial Port. Please disconnect,\r reconnect and restart application \r to try again";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                sts = false;
            }
            return sts;
        }

        public void SetSerialPortSettings()
        {
            if (!serialPort1.IsOpen)
            {
                serialPort1.PortName = "COM" + DC.com_no;
                serialPort1.BaudRate = Int32.Parse("115200");
                serialPort1.Open();
            }
        }

        public void ResetPrevCardData()
        {
            cardUid = "";
            cardNo = "";
            lastUID = "";
            DC.cardReaderFunc = "ReadData";
        }
        // To inquire if card is present
        public bool readId()
        {
            try
            {
                if (DC.cardReaderFunc == "ReadData")
                {
                    cardNo = "";
                    cardUid = "";
                    serialPort1.Write("V\r\n");
                    CardReaderReadData();
                }
                else if (DC.cardReaderFunc == "ReadUID")
                {
                    CardReaderReadUID();
                }
                else if (DC.cardReaderFunc == "ReadDataBlock1")
                {
                    CardReaderReadDataBlock1();
                }
                else if (DC.cardReaderFunc == "ReadDataBlock2")
                {
                    if (CardReaderReadDataBlock2())
                        return true;
                }
                else
                {
                    //Do Nothing
                }
                return false;
            }
            catch
            {
                try
                {
                    if (serialPort1.IsOpen)
                        serialPort1.Close();
                    serialPort1.Open();
                    return false;

                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                    DC.errMsg += "Card Reader Disconne \r cted. Please try aga \r in after connecting. ";
                    return false;
                    //  DC.OpenErrorForm();
                }
            }
        }

        // To check if alpha numeric
        public static Boolean isAlphaNumeric(string strToCheck)
        {
            Regex rg = new Regex("[^a-zA-Z0-9]");

            //if has non AlpahNumeric char, return false, else return true.
            return rg.IsMatch(strToCheck) == true ? false : true;
        }

        // To catch the card reader exception
        public void CardReaderException(Exception ex, string errMsg)
        {
            DC.ErrorLogFile(DC.ERRFILELOC, errMsg + ex.ToString());
            try
            {
                if (serialPort1.IsOpen)
                    serialPort1.Close();
                serialPort1.Open();
            }
            catch (Exception ex1)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, errMsg + "1" + ex1.ToString());
            }
            DC.cardReaderFunc = "ReadData";
        }

        // On func ReadData
        public void CardReaderReadData()
        {
            try
            {
                ReadCardDataFromSerial();
                if (carddata.Substring(0, 2).ToString() == "00")
                {
                    card_read_buffer = "R 00";
                    DC.cardReaderFunc = "ReadUID";
                    serialPort1.Write((card_read_buffer + "\r\n"));
                }
                else if (carddata.Substring(0, 2).ToString() == "FF")
                {
                    cardUid = "";
                    cardNo = "";
                    lastUID = "";
                    DC.cardReaderFunc = "ReadData";
                }
            }
            catch (Exception ex)
            {
                CardReaderException(ex, "CardReaderReadData");
            }
        }

        // On func ReadUID
        public void CardReaderReadUID()
        {
            try
            {
                ReadCardDataFromSerial();
                if (carddata.Substring(0, 2).ToString() == "00")
                {
                    for (int i = Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalI1]); i < 52 && i < carddata.Length; i += 3)  // SRM  I = 6 CHANGED FOR bIT - 0
                    {
                        cardUid += carddata.Substring(i, 2);
                    }
                    cardUid = cardUid.Substring(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalC1]), Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalCn]));// SRM 2,10 CHANGED FOR BIT  0 AND 10
                    cardUid = cardUid.ToUpper();
                    if (lastUID != cardUid)
                    {
                        lastUID = cardUid;
                        // Make ID Null
                        cardNo = null;
                        card_read_buffer = "R 01";
                        DC.cardReaderFunc = "ReadDataBlock1";
                        serialPort1.Write((card_read_buffer + "\r\n"));
                    }
                    else
                    {
                        DC.cardReaderFunc = "ReadData";
                    }
                }
                else if (carddata.Substring(0, 2).ToString() == "FF")
                {
                    cardUid = "";
                    cardNo = "";
                    lastUID = "";
                    DC.cardReaderFunc = "ReadData";
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "( " + DateTime.Now.ToString() + " ) - " + ex.ToString());
                DC.cardReaderFunc = "ReadData";
            }
            catch (Exception ex)
            {
                CardReaderException(ex, "CardReaderReadUID");
            }

        }

        // On func ReadDataBlock1
        public void CardReaderReadDataBlock1()
        {
            try
            {
                ReadCardDataFromSerial();
                if (carddata.Substring(0, 2).ToString() == "00")
                {
                    for (int i = Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalI1]); i < 52; i += 3)
                    {
                        cardNo += HexOperations.HexString2Ascii(carddata.Substring(i, 2));
                    }
                    cardNo = cardNo.Replace("PATRON", "");
                    cardNo = cardNo.Replace("patron", "");
                    cardNo = cardNo.Replace("__", "");
                    card_read_buffer = "R 02";
                    DC.cardReaderFunc = "ReadDataBlock2";
                    serialPort1.Write((card_read_buffer + "\r\n"));
                }
                else if (carddata.Substring(0, 2).ToString() == "FF")
                {
                    cardUid = "";
                    cardNo = "";
                    lastUID = "";
                    DC.cardReaderFunc = "ReadData";
                }
            }
            catch (Exception ex)
            {
                CardReaderException(ex, "ReadDataBlock1");
            }
        }

        // On func ReadDataBlock2
        public bool CardReaderReadDataBlock2()
        {
            try
            {
                ReadCardDataFromSerial();
                if (carddata.Substring(0, 2).ToString() == "00")
                {
                    for (int i = Convert.ToInt16(DC.dAHolder[(int)DC.dAName.InternalI1]); i < 40; i += 3)
                    {
                        cardNo += HexOperations.HexString2Ascii(carddata.Substring(i, 2));
                    }
                    cardNo = cardNo.Replace("PATRON", "");
                    cardNo = cardNo.Replace("patron", "");
                    cardNo = cardNo.Replace("__", "");
                    dpIDSelect();
                    DC.cardReaderFunc = "ReadData";
                    return true;
                }
                else if (carddata.Substring(0, 2).ToString() == "FF")
                {
                    cardUid = "";
                    cardNo = "";
                    DC.dpID = "";
                    lastUID = "";
                    DC.cardReaderFunc = "ReadData";
                    return false;
                }
                return false;
            }
            catch (Exception ex)
            {
                CardReaderException(ex, "ReadDataBlock2");
                return false;
            }
        }

        // To read carddata from serial port
        public void ReadCardDataFromSerial()
        {
            carddata = serialPort1.ReadLine().ToString();
            Thread.Sleep(100);
            carddata = serialPort1.ReadLine().ToString();
            serialPort1.DiscardInBuffer();
        }

        // Function to select display id
        public void dpIDSelect()
        {
            switch (DC.dAHolder[(int)DC.dAName.CardReaderDetails])
            {
                case "0":
                    DC.dpID = cardNo;
                    break;
                case "1":
                    DC.dpID = DC.dAHolder[(int)DC.dAName.CardNoPre] + cardUid;
                    break;
                default:
                    DC.dpID = cardUid;
                    break;
            }
        }

        public void unInitInputMethod()
        {
            try
            {
                if (serialPort1.IsOpen)
                    serialPort1.Close();
            }
            catch
            {
            }
        }

        public bool verifyEnroll()
        {
            return true;
        }
        public bool writeData(string data)
        {
            return true;
        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                if (DC.cardReaderFunc == "Initial")
                {
                    try
                    {
                        s1 = serialPort1.ReadLine();
                        Thread.Sleep(100);
                        s1 = serialPort1.ReadLine();
                    }
                    catch (TimeoutException)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Error occured when communicating with your serial port. Please try again after reconnecting");
                    }
                    catch (Exception)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Error occured when communicating with your serial port. Please try again after reconnecting");
                    }
                }

            }
            catch (Exception ex)
            {
                CardReaderException(ex, "CardReaderInquire");
            }

        }
        public void inputVarDeclaration()
        {

        }

        public void getItemNo()
        {
        }
    }
}
