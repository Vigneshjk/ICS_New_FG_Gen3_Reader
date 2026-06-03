using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class AfiEas : InterSecurity
    {
        public int securityWriting(int cntNoOfTags)
        {
            int sts = 1;
            if (new Default().securityWriting(cntNoOfTags) == 0)
                sts = new Eas().securityWriting(cntNoOfTags);
            return sts;
        }

        public int securityWriting(string sno)
        {
            int sts = 1;
            if (new Default().securityWriting(sno) == 0)
                sts = new Eas().securityWriting(sno);
            return sts;
        }
    }
}
