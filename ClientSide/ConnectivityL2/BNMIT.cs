using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class BNMIT : InterConnectivity
    {
        BNMITL1 bnmit = new BNMITL1();
        private string baseUrl = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];//"https://bnmit.easylib.net/api/";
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
            try
            {
                string lookupResult = new BNMITL1().LookUpUser(baseUrl);
                if (lookupResult == "Success")
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "LookUpuser: " + DC.dpID + DC.userName);
                    if (DC.Functionality == 2)
                    {
                        lookupResult = new BNMITL1().Accounts(baseUrl);
                        if(lookupResult == "false")
                        {
                             DC.IssueBookDetails = new string[3];
                        }
                    }
                    return true;
                }
                else
                {
                    DC.errMsg = $"ErrCode 002: \r User Does Not Exist. {DC.dpID}\r Please Contact \r Library Staff";
                    DC.dpID = null;
                    return false;
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EBNMIT1001: LookUpuser. " + ex.ToString());
                return false;
            }

        }

        public bool AuthenticateTrans()
        {
            string lookupResult = null;

            if (DC.Functionality == 0)
            {
                if (DC.dAHolder[(int)DC.dAName.RenewalMode] == "M"  && DC.RenewCheck == true)
                {
                    lookupResult = bnmit.Renew(baseUrl, DC.ItemId);
                    if (lookupResult != "false")
                    {
                        string lookupResult1 = bnmit.RenewAccounts(baseUrl, DC.ItemId);
                    }
                }
                else {
                    lookupResult = bnmit.CheckOut(baseUrl, DC.ItemId); }
            }
            else if (DC.Functionality == 1)
            {
                lookupResult = bnmit.CheckIn(baseUrl, DC.ItemId);
            }
            else if (DC.Functionality == 3)
            {
             //  string baseUrl1 = "bnmit.easylib.net/index.php/api/";
                 lookupResult = bnmit.Renew(baseUrl, DC.ItemId);
                string lookupResult1 = bnmit.RenewAccounts(baseUrl, DC.ItemId);           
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
           string lookupResult = bnmit.LookUpItem(baseUrl,DC.ItemId);
            if (lookupResult == "Success")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(new string[] { "^^" }, StringSplitOptions.None);

                DC.ItemId = temp[0];
                DC.TitleId = temp[1];
                DC.ItemDueDate = temp[2];
                DC.PatronFineAmt = temp[3];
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
            return false;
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

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber,string bookid,string loginname)
        {
            return false;
        }

        public bool DetailedItemInformation()
        {
            return true;
        }
    }
}
