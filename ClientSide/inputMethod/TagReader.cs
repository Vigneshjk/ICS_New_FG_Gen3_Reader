using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using Suprema;

namespace _2CQR
{

    public class TagReader : InterInputMethod
    {
        private ReaderL1 readerl1 = new ReaderL1();
        public bool initInputMethod(Control control)
        {
            if (DC.rfidfirsttime == true)
            {
                DC.inputMethodFirstTime = true;
                return true;
            }
            return false;
        }

        // On clicking Identify Function
        public bool readId()
        {
            try
            {
                DC.dpID = "-";
                return (readerl1.getSelfServicePatronNo());
            }
            catch (Exception e)
            {
                DC.errMsg = "EInTR1013:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                return false;
            }
        }

        // Verify Enroll
        public bool verifyEnroll()
        {
            return true;
        }

        // Uninit Input Method
        public void unInitInputMethod()
        {

        }

        // Write Data
        public bool writeData(string data)
        {
            return true;
        }

        public void inputVarDeclaration()
        {

        }

        public void getItemNo()
        {
        }
    }
}
