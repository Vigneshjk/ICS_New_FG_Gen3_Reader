using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _2CQR
{
    public class KeyBoardInput:InterInputMethod
    {
        public bool initInputMethod(Control control)
        {
            return true;
        }
        public void inputVarDeclaration()
        {

        }
        public bool readId()
        {
            return false;
        }
        public void unInitInputMethod()
        {
        }
        public bool verifyEnroll()
        {
            return true;
        }
        public bool writeData(string data)
        {
            return true;
        }

        public void getItemNo()
        {
        }
    }
}
