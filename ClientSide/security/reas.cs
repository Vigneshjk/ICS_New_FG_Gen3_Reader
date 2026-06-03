using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class reas : InterSecurity
    {
        public int securityWriting(int cntNoOfTags)
        {
            int sts = 1, cnt = 0;
            while ((sts = DC.readerTypeSel.writeReas(cntNoOfTags)) != 0 && cnt < 5)
            {
                cnt++;
            }
            return sts;
        }

        public int securityWriting(string sno)
        {
            int sts = 1, cnt = 0;
            DC.ErrorLogFile(DC.ERRFILELOC, "securitytype-serialno calling");
            while ((sts = DC.readerTypeSel.writeReas(sno)) != 0 && cnt < 5)
            {
                cnt++;
            }
            return sts;
        }
    }
}
