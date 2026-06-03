using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
   public  class DsfidAfi : InterSecurity
    {
       public int securityWriting(int cntNoOfTags)
       {
           int sts = 1, cnt = 0;
           while ((sts = DC.readerTypeSel.writeDsfid(cntNoOfTags)) != 0 && cnt < 5)
           {
               cnt++;
           }
           if(sts == 0)
               sts = new Default().securityWriting(cntNoOfTags);
           return sts;
       }

        public int securityWriting(string sno)
        {
            int sts = 1, cnt = 0;
            while ((sts = DC.readerTypeSel.writeDsfid(sno)) != 0 && cnt < 5)
            {
                cnt++;
            }
            if (sts == 0)
                sts = new Default().securityWriting(sno);
            return sts;
        }
    }
}
