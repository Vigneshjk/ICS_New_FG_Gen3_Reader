using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class SIPAutoLib : InterSIPVariants
    {
        SIPMain sip = new SIPMain();

        public void getLibAccIssue(string itemId)
        {
            sip.getLibAccIssue(itemId);
        }

        public bool getLibOverdue(string itemId)
        {
            return (sip.getLibOverdue(itemId));
        }

        public int getSeq()
        {
            return sip.getSeq();
        }

        public string parseDate(string temp)
        {
            return (temp);
        }

        public bool PatronDetailsRetrieve(string result)
        {
            return sip.PatronDetailsRetrieve(result);
        }

        public bool PatronBaseRetrieve()
        {
            return sip.PatronBaseRetrieve();
        }

        public bool PatronEligible()
        {
            return sip.PatronEligible();
        }

        public bool recChkSum(string data)
        {
            return true;
        }
        public void getCrtNo()
        {

        }

        public void getPhoto()
        {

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

        public void getFine(string result)
        {
            string tempId = DC.GetResponse(result, "|AA");
            DC.dpID = tempId;
            DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + DC.GetResponse(result, "|PK");
            //DC.connTypeSel.PatronBaseRetrieve();
            DC.sipVariantTypeSel.PatronBaseRetrieve();
        }

        public void getBeforeFine()
        {
        }

        public void getDetails()
        {

        }

        public bool DetailedItemInformation(string result)
        {
            return sip.DetailedItemInformation(result);
        }
        public bool UpdateManualDueDate(string patronID, string AccNo, string DueDate)
        {
            return false;
        }
    }

}
