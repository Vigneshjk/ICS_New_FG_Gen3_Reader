using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class eranweb : InterConnectivity
    {
        public bool ServerConnection()
        {
                return true;
        }

        public bool OnlineStsCheck()
        {
            return true;
        }

        public bool PatronBaseRetrieve()
        {
            return new egranwebL1().sendMsg("LookupUser");
        }

        public bool AuthenticateTrans()
        {
            if (DC.Functionality == 0)
            {
                return new egranwebL1().sendMsg("CheckOutItem");
            }
            else if (DC.Functionality == 1)
            {
                if(DC.dAHolder[(int)DC.dAName.ScanRequire] == "N") ItemInformation();
                return new egranwebL1().sendMsg("CheckInItem");
            }
            else if (DC.Functionality == 3)
            {
                return new egranwebL1().sendMsg("RenewItem");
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
            return new egranwebL1().sendMsg("LookupItem");
        }

        public bool DetailedItemInformation()
        {
            return true;
        }
        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[1];
                DC.ItemDueDate = temp[2];
                DC.ItemSts = true;
                return true;
            }
            catch
            {
                return false;

            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            return false;
        }

        public bool PatronDetailRetreive()
        {
            return true;
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }
    }
}
