using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public class BioMetric_Login : InterInputMethod
    {
        public zkemkeeper.CZKEM bio_e = new zkemkeeper.CZKEM();
        private static DemoSql sql = new DemoSql();

        public bool initInputMethod(Control control)
        {
            // Check for license with 
            SoftwareLicense.LicCheck lic = new SoftwareLicense.LicCheck();
            lic.SoftwareNo = 6;
            lic.SoftwareTypeDisplay = "2CQR_BioMetric";
            lic.PathWorkingDirectory = @"C:\2CQR\BioMetric\";
            lic.SInfo = DC.ReaderID;
            lic.OverLap = true;
            if (lic.LicChecker() == true)
            {
                if (bio_e.Connect_Net(DC.dAHolder[(int)DC.dAName.LoginBio_eIP], 4370))
                {
                    if (DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eF")
                    {
                        DC.enrollno_e = new string[5000];
                        DC.enrollname_e = new string[5000];
                        string sName = "";
                        string sPassword = "";
                        int iPrivilege = 0;
                        bool bEnabled = false;
                        int count = 0;
                        string sdwEnrollNumber = "";
                        bio_e.EnableDevice(0, false);
                        bio_e.ReadAllUserID(0);//read all the user information to the memory
                        while (bio_e.SSR_GetAllUserInfo(0, out sdwEnrollNumber, out sName, out sPassword, out iPrivilege, out bEnabled))//get all the users' information from the memory
                        {
                            DC.enrollno_e[count] = sdwEnrollNumber;
                            DC.enrollname_e[count] = sName;
                            count++;
                        }
                        bio_e.EnableDevice(0, true);
                    }
                    if (DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eFKCT")
                    {
                        bio_e.ClearGLog(0);
                    }
                    else
                    {
                        if (bio_e.RegEvent(0, 65535))//Here you can register the realtime events that you want to be triggered(the parameters 65535 means registering all)
                        {
                            bio_e.OnAttTransactionEx += Bio_e_OnAttTransactionEx;
                        }
                    }
                    DC.inputMethodFirstTime = true;
                    return true;
                }
                else
                {
                    int idwErrorCode = 0;
                    bio_e.GetLastError(ref idwErrorCode);
                    DC.ErrorLogFile(DC.ERRFILELOC, "EInBIe1001:" + idwErrorCode.ToString());
                    return false;
                }
            }
            else
            {
                DC.errMsg += "License Required for BioMetric \r" + lic.ResultData + " \r Err Msg - \r " + lic.ErrMsg;
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
        }

        /*  private void Bio_e_OnVerify(int iUserID)
          {
               ID = "-";
                if (iUserID != -1)
                {
                   ID = iUserID.ToString();
                }
                else
                {
                   ID = "Not Valid";
                }
          }*/

        private void Bio_e_OnAttTransactionEx(string sEnrollNumber, int iIsInValid, int iAttState, int iVerifyMethod, int iYear, int iMonth, int iDay, int iHour, int iMinute, int iSecond, int iWorkCode)
        {
            DC.Bio_eID = "-";
            if (DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eAll")
            {
                DC.Bio_eID = sEnrollNumber.ToString();
            }
            else if (iVerifyMethod == 1 && DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eF")
            {
                DC.Bio_eID = "Not Valid";
                for (int i = 0; i < DC.enrollno_e.Length; i++)
                {
                    if (sEnrollNumber == DC.enrollno_e[i])
                    {
                        DC.Bio_eID = DC.enrollname_e[i];
                        break;
                    }
                }
            }
            else if (iVerifyMethod == 1 && DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eFID")
            {
                if (Convert.ToInt32(sEnrollNumber) != -1)
                {
                    DC.Bio_eID = sEnrollNumber.ToString();
                }
                else
                {
                    DC.Bio_eID = "Not Valid";
                }
            }
            else if (iVerifyMethod == 10 && DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eFC")
            {
                if (Convert.ToInt32(sEnrollNumber) != -1)
                {
                    DC.Bio_eID = sEnrollNumber.ToString();
                }
                else
                {
                    DC.Bio_eID = "Not Valid";
                }
            }
        }

        // On clicking Identify Function
        public bool readId()
        {
            if (DC.inputMethodFirstTime == true)
            {
                if (DC.dAHolder[(int)DC.dAName.InputType2] != "BioMetric_eFKCT")
                {
                    if (DC.Bio_eID != "-")
                    {
                        if (DC.dAHolder[(int)DC.dAName.BioQueryNoKoha] != "")
                        {
                            DC.dpID = sql.getonestring(DC.dAHolder[(int)DC.dAName.BioQueryNoKoha] + "'" + DC.Bio_eID + "'", "");
                        }
                        else
                        {
                            DC.dpID = DC.Bio_eID;
                        }
                        DC.Bio_eID = "-";
                        return true;
                    }
                    return false;
                }
                else
                {
                    try
                    {
                        bool sts = false;
                        // bio_e.EnableDevice(0, false);//disable the device
                        string sdwEnrollNumber = "";
                        int idwInOutMode = 0;
                        int idwYear = 0;
                        int idwMonth = 0;
                        int idwDay = 0;
                        int idwHour = 0;
                        int idwMinute = 0;
                        int idwSecond = 0;
                        int idwVerifyMode = 0;
                        int idwWorkcode = 0;
                        if (bio_e.ReadGeneralLogData(0))//read all the attendance records to the memory
                        {
                            while (bio_e.SSR_GetGeneralLogData(0, out sdwEnrollNumber, out idwVerifyMode,
                                       out idwInOutMode, out idwYear, out idwMonth, out idwDay, out idwHour, out idwMinute, out idwSecond, ref idwWorkcode))//get records from the memory
                            {
                                DC.dpID = sdwEnrollNumber.ToString();
                            }
                            bio_e.ClearGLog(0);
                            sts = true;
                        }
                        else
                        {
                            DC.dpID = "";
                            int idwErrorCode = 0;
                            bio_e.GetLastError(ref idwErrorCode);
                            if (idwErrorCode != -2)
                                DC.ErrorLogFile(DC.ERRFILELOC, "EInBiE1002:" + idwErrorCode.ToString());
                            sts = false;
                        }
                        //   bio_e.EnableDevice(0, true);
                        return sts;
                    }
                    catch (Exception e)
                    {
                        DC.errMsg = "EInBie1003:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                        return false;
                    }
                }
            }
            return false;
        }

        // Verify Enroll
        public bool verifyEnroll()
        {
            return true;
        }

        // Uninit Input Method
        public void unInitInputMethod()
        {
            try
            {
                // Uninitialize scannner module
                bio_e.Disconnect();
            }
            catch (Exception ex)
            {
                DC.errMsg = "EInBie1004:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
            }
        }

        // Write Data
        public bool writeData(string data)
        {
            return true;
        }

        public void inputVarDeclaration()
        {
            if (DC.dAHolder[(int)DC.dAName.InputType2] == "BioMetric_eFKCT")
                bio_e.ClearGLog(0);
        }

        public void getItemNo()
        {
        }
    }
}
