using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class NCIPIon : InterConnectivity
    {
        NCIPL1Ion ncip = new NCIPL1Ion();
     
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
            return new NCIPL1Ion().sendMsg("LookupUser");
        }

        public bool AuthenticateTrans()
        {
            if (DC.Functionality == 0)
            {
                return new NCIPL1Ion().sendMsg("CheckOutItem");
            }
            else if (DC.Functionality == 1)
            {
                return new NCIPL1Ion().sendMsg("CheckInItem");
            }
            else if (DC.Functionality == 3)
            {
                return new NCIPL1Ion().sendMsg("RenewItem");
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
            return new NCIPL1Ion().sendMsg("LookupItem");
        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemSts = true;
                DC.ItemErr = "";
                try
                {
                    DateTime result;
                    DateTime.TryParse(temp[1], out result);
                    if (result < DateTime.Now)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";
                    }
                }
                catch
                {

                }
                DC.ItemDueDate = temp[1];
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
                DC.ItemSts = true;
                DC.ItemErr = "";
                try
                {
                    DateTime result;
                    DateTime.TryParse(temp[1], out result);
                    if (result < DateTime.Now)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";
                    }
                }
                catch
                {

                }
                DC.ItemDueDate = temp[1];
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

        public bool DetailedItemInformation()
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
