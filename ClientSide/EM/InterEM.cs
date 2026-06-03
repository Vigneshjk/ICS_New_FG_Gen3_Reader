using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterEM
    {
        bool initEM();
        bool EMMode(string value,bool yesOrNo);
        void thumbIt();
        bool CheckForSensor();
        void closeErrForm();
        void HideErrForm();
        void closeEM();
    }
}
