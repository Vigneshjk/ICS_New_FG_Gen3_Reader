using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Printing;

namespace _2CQR
{
    public class OutOfPaper
    {
        public bool SpotTroubleUsingProperties(PrintQueue pq)
        {
            if (pq.IsOutOfPaper) 
            {
                DC.errMsg = ("Printer is Out of Paper ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1001:" + DC.errMsg);
                return false;
            }
            if (pq.IsInError)
            {
                DC.errMsg = ("Printer is in Error State ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1002:" + DC.errMsg);
                return false;
            }
            if (pq.IsNotAvailable)
            {
                DC.errMsg = ("Printer is Not Available ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1003:" + DC.errMsg);
                return false;
            }
            if (pq.IsOutputBinFull)
            {
                DC.errMsg = ("Printer has full Output Bin ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1004:" + DC.errMsg);
                return false;
            }
            if (pq.IsPaperJammed)
            {
                DC.errMsg = ("Printer Paper Jammed ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1005:" + DC.errMsg);
                return false;
            }
            if (pq.IsPaused)
            {
                DC.errMsg = ("Printer is in Pause state ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1006:" + DC.errMsg);
                return false;
            }
            if (pq.NeedUserIntervention)
            {
                DC.errMsg = ("Printer needs user Intervention ");
                DC.ErrorLogFile(DC.ERRFILELOC, "EPrOu1007:" + DC.errMsg);
                return false;
            }
            return true;
        }
    }
}
