using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class UOKAFIEAS : InterSecurity
    {
        public int securityWriting(int cntNoOfTags)
        {
            int sts = 1;
            if (new reas().securityWriting(cntNoOfTags) == 0)
            {
                sts = 1;
                int cnt = 0;
                while ((sts = DC.readerTypeSel.writeAfiUOK(cntNoOfTags)) != 0 && cnt < 5)
                {
                    cnt++;
                }
            }
            return sts;
        }

        public int securityWriting(string sno)
        {
            int sts = 1;
            if (new reas().securityWriting(sno) == 0)
            {
                sts = 1;
                int cnt = 0;
                while ((sts = DC.readerTypeSel.writeAfiUOK(sno)) != 0 && cnt < 5)
                {
                    cnt++;
                }
            }
            return sts;
        }
    }
}
