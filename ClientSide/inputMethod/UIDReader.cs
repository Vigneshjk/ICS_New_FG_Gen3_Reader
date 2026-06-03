using System;
using System.Windows.Forms;

namespace _2CQR
{
    public class UIDReader : InterInputMethod
    {
        private static DemoSql sql = new DemoSql();
        // Init input method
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
                DC.errMsg = "License Required for CardReader \r" + lic.ResultData + " \r Err Msg - \r " + lic.ErrMsg;
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
        }

        // Read Id
        public bool readId()
        {
            return false;
        }

        // Init card reader
        public bool initCardReader()
        {
            return true;
        }


        // Function to check if card is inserted/removed
        public bool CheckCardStatus()
        {
            return false;
        }

        public void unInitInputMethod()
        {
        }

        public bool verifyEnroll()
        {
            return false;
        }

        public bool writeData(string data)
        {
            return true;
        }
        public void variableDeclaration()
        {

        }
        public void getItemNo()
        {
            if (DC.dAHolder[(int)DC.dAName.UIDReaderLocalLink] != "")
                DC.dpID = sql.getonestring(DC.dAHolder[(int)DC.dAName.UIDReaderLocalLink] + "'" + DC.dpID + "' or itemid ='" + DC.dpID + "'", "");
        }

        public void inputVarDeclaration()
        {
        }
    }
}


