using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _2CQR
{
    public interface InterInputMethod
    {
        bool initInputMethod(Control control);
        bool readId();
        void unInitInputMethod();
        bool verifyEnroll();
        bool writeData(string data);
        void inputVarDeclaration();
        void getItemNo();
    }
}
