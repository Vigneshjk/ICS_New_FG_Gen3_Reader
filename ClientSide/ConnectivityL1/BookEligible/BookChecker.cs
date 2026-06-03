using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2CQR
{
    public class BookEligible : InterBookChecker
    {
        public bool IsBookEligible()
        {
            string itemId = DC.ItemId;
            string uid = DC.curSerialNumber;
            bool sts = false;
            string uidQuery = DC.dAHolder[(int)DC.dAName.BookBlockDuplicateUidQuery].Replace("<<uid>>", DC.curSerialNumber);
            uidQuery = uidQuery.Replace("<<itemid>>", itemId);
            DemoSql sql = new DemoSql();
            DC.Sqlsts = false;
            if ((sql.sqlFunction(uidQuery, "Select") && DC.Sqlsts == true))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Book Not Duplicate: itemid - " + itemId + " ,uid - " + DC.curSerialNumber);
                DC.ItemSts = true;
                sts = true;
            }
            else
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Book Duplicate: itemid - " + itemId + " ,uid - " + DC.curSerialNumber);             
                sts = false;
            }
            return sts;

        }
    }
}
