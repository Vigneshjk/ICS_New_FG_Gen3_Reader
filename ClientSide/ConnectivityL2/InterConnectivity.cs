using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public interface InterConnectivity
    {
         bool ServerConnection();
         bool OnlineStsCheck();
         bool PatronBaseRetrieve();
         bool AuthenticateTrans();
         bool CheckAFI();
         bool getLibAccIssue(string itemId);
         bool getLibAccOverdue(string itemId);
         bool EndPatronSession();
         void ClosingComm();
        bool ItemInformation();
        bool DetailedItemInformation();
        bool FinePayment(string feeTypeInt, string fineAmt, string cardumber,string bookid,string loginname);
        bool PatronDetailRetreive();
        bool Start();
        void Stop();
    }
}
