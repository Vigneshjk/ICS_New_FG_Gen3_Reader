using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterSIPVariants
    {
        void getPhoto();
        int getSeq();
        bool recChkSum(string data);
        bool PatronDetailsRetrieve(string result);
        bool PatronBaseRetrieve();
        void getLibAccIssue(string itemId);

        bool getLibOverdue(string itemId);

        string parseDate(string temp);

        void getFine(string result);
        void getBeforeFine();

        bool PatronEligible();

        void getCrtNo();

        void getDetails();

        bool DetailedItemInformation(string result);
        bool UpdateManualDueDate(string patronID, string AccNo, string DueDate);
        void getAmountFine();
        void getOtherBookFine();

        bool getSpPayment();

    }

}
