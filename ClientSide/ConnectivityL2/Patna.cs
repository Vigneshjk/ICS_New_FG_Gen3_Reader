using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Patna : InterConnectivity
    {
        // PatnaL1 patna = new PatnaL1();
        public void logdata()
        {

        }
        public bool ServerConnection()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1001:" + e.ToString());
                return false;
            }
        }

        public bool OnlineStsCheck()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1002:" + e.ToString());
                return false;
            }
        }

        public bool PatronBaseRetrieve()
        {
            // return true;
            return new PatnaL1().PostApi("lookupuser");
        }

        public bool AuthenticateTrans()
        {
            if (DC.Functionality == 0)
            {
                return new PatnaL1().PostApi("checkoutitem");
            }
            else if (DC.Functionality == 1)
            {
                return new PatnaL1().PostApi("checkinitem");
            }
            else if (DC.Functionality == 3)
            {
                return new PatnaL1().PostApi("renewitem");
            }
            return true;
        }

        public bool CheckAFI()
        {
            DC.Functionality = 1;
            bool sts = AuthenticateTrans();
            DC.Functionality = 0;
            return sts;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {

        }

        public bool ItemInformation()
        {
            return new PatnaL1().PostApi("lookupitem");
        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemSts = true;
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemSts = false;
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool PatronDetailRetreive()
        {
            return true;
        }

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }

        public bool DetailedItemInformation()
        {
            return true;
        }
        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }
    }
}
