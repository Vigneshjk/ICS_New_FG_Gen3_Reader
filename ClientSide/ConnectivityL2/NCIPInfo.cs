using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class NCIPSt2 : InterConnectivity
    {
        public void logdata()
        {

        }
        public bool ServerConnection()
        {
            try
            {
                //  var ping = new System.Net.NetworkInformation.Ping();

                //  var result = ping.Send(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[0]);

                // if (result.Status != System.Net.NetworkInformation.IPStatus.Success)
                // {
                //    DC.ErrorLogFile(DC.ERRFILELOC, result.Status.ToString());
                //    return false;
                // }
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
                // var ping = new System.Net.NetworkInformation.Ping();

                //  var result = ping.Send(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[0]);

                //if (result.Status != System.Net.NetworkInformation.IPStatus.Success)
                //  return false;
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
            return new NCIPSt2L1().sendMsg("LookupUser");
        }

        public bool AuthenticateTrans()
        {
            if (DC.Functionality == 0)
            {
                return new NCIPSt2L1().sendMsg("CheckOutItem");
            }
            else if (DC.Functionality == 1)
            {
                return new NCIPSt2L1().sendMsg("CheckInItem");
            }
            else if (DC.Functionality == 3)
            {
                return new NCIPL1().sendMsg("RenewItem");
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
            return new NCIPSt2L1().sendMsg("LookupItem");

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
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | getLibAccIssue: Exception for ItemId:{itemId} - {ex.Message}");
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
                DC.ItemErr = "Book Overdue";
                DC.ItemSts = false;
                return true;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | getLibAccOverdue: Exception for ItemId:{itemId} - {ex.Message}");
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

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }
    }
}
