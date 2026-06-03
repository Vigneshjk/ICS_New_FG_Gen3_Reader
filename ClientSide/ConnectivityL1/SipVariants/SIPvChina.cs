using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class SIPvChina: InterSIPVariants
    {
        SIPMain sipMain = new SIPMain();

        public void getFine(string result)
        {
            try
            {
                if (int.Parse(DC.PatronFineAmt) > 0)
                    DC.ItemDueDate = DC.dpLang[(int)dpH.dpE.dpTab3ResOY];
                else

                    DC.ItemDueDate = DC.dpLang[(int)dpH.dpE.dpTab3ResON];
            }
            catch (Exception e)
            {
                DC.ItemDueDate = "-";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoSi1008:" + e.ToString());
            }
        }

        public void getLibAccIssue(string itemId)
        {
            ((InterSIPVariants)sipMain).getLibAccIssue(itemId);
        }
        public virtual void getAmountFine()
        {
        }

        public virtual void getOtherBookFine()
        {
        }

        public virtual bool getSpPayment()
        {
            return true;
        }

        public bool getLibOverdue(string itemId)
        {
            return ((InterSIPVariants)sipMain).getLibOverdue(itemId);
        }

        public int getSeq()
        {
            return 1;
        }

        public string parseDate(string temp)
        {
            return (temp.Substring(6, 2) + "/" + temp.Substring(4, 2) + "/" + temp.Substring(0, 4));
        }

        public bool PatronDetailsRetrieve(string result)
        {
            SipL1 soc = new SipL1();
            bool sts = false;
            // Make number of tags to 0
            DC.noOfTags = 0;
            // Get the Books that are issued
            DC.IssueBookDetails = DC.GetResponse(result, "|AS").Split(',');
            // Get the Current Date
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Frame 63 SIP Message Format for getting Overdue Items
            DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                                 + date.Substring(17, 2) + " Y         " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";
            // Try if the result substring is retrieved properly
            try
            {
                // Send Msg and retrieve data
                result = soc.SendMsg();
                // If result is null
                if (result == null)
                {
                    // Make sts false to indicate error in communication
                    sts = false;
                }
                // else if success
                else if (result.Substring(0, 2) == "64")
                {
                    // Patron Login True
                    DC.patronLogin = true;

                    // Get the Book id of all the Overdue Books
                    DC.OverdueBookDetails = DC.GetResponse(result, "|AT").Split(',');
                    sts = true;

                }
                // else
                else
                {
                    // Make sts false
                    DC.errMsg = "Errcode 011: \r Patron Details Retrieval Failed";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                    sts = false;
                }
            }
            catch (Exception ex)
            {
                // Make sts false
                DC.errMsg = "Errcode 012: \r Internal Sending Failed";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                sts = false;
            }
            return sts;
        }

        public bool PatronBaseRetrieve()
        {
            return ((InterSIPVariants)sipMain).PatronBaseRetrieve();
        }

        public bool PatronEligible()
        {
            return ((InterSIPVariants)sipMain).PatronEligible();
        }

        public bool recChkSum(string data)
        {
            try
            {
                char[] checkChar;
                long tempCheckChar = 0;
                ushort tempCheckSum = 0;
                checkChar = data.Substring(0, data.Length - 6).ToCharArray();
                // checkChar = data.toCharArray();
                for (int cnt = 0; cnt < checkChar.Length; cnt++)
                {
                    tempCheckChar += (checkChar[cnt]);
                }
                long temp = (long)Convert.ToUInt64(data.Substring(data.Length - 6, 4), 16);
                tempCheckSum = (ushort)(tempCheckChar + temp - 358);
                if (data.Substring(0, 3) == "941")
                {
                    return true;
                }
                return (tempCheckSum == 0);
            }
            catch (Exception e)
            {
                DC.errMsg = "EcoSi1007:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                return false;
            }
        }

        public void getCrtNo()
        {

        }

        public void getDetails()
        {

        }
        public void getPhoto()
        {

        }

        public void getBeforeFine()
        {
        }

        public bool DetailedItemInformation(string result)
        {
            return true;
        }
        public bool UpdateManualDueDate(string patronID, string AccNo, string DueDate)
        {
            return false;
        }
    }
}
