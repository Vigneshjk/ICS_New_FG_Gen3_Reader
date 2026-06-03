using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class eGrantalaya : InterConnectivity
    {
        public bool ServerConnection()
        {
            SqlL1 sql = new SqlL1();
            if (sql.initConnection())
            {
                sql.closeConnection();
                return true;
            }
            else
                return false;
        }

        public bool OnlineStsCheck()
        {
            if (DC.enterCriticalArea == false)
            {
                SqlL1 sql = new SqlL1();
                if (sql.initConnection())
                {
                    sql.closeConnection();
                    return true;
                }
                else
                    return false;
            }
            else
                return true;
        }

        public bool PatronBaseRetrieve()
        {
            bool sts = true;
            DC.userName = null;
            DC.userType = 0;
            SqlL1 sql = new SqlL1();
            DC.dpID1 = null;
            sts = sql.sqlFunction(DC.dpID, "eGrantalaya_PatronName");
            if ((sts) && (DC.dpID1 == null))
            {
                DC.errMsg += "ErrCode 002: \r User Does Not Exist. " + DC.dpID + "\r Please Contact \r Library Staff";
                DC.dpID = null;
                sts = false;
            }
            return sts;
        }
        public bool AuthenticateTrans()
        {
            SqlL1 sql = new SqlL1();
            bool sts = false;
            for (int i = 0; i < 5; i++)
            {
                DC.serverConnect = true;
               sts = sql.SqlFunctionCommit();
                if (DC.serverConnect == true)
                    break;
            }
            return sts;
        }

        public bool CheckAFI()
        {
            return true;
            //throw new NotImplementedException();
        }

        public void ClosingComm()
        {
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                if (itemId != "")
                {
                    string[] temp = itemId.Split(';');
                    DC.ItemId = temp[0];
                    ItemInformation();
                    DC.ItemDueDate = temp[1];
                    DC.ItemSts = true;
                    return true;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECo2Do1001:" + e.ToString());
            }
            return false;
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                if (itemId != "")
                {
                    string[] temp = itemId.Split(';');
                    DC.ItemId = temp[0];
                    ItemInformation();
                    DC.ItemDueDate = temp[1];
                    DC.ItemSts = false;
                    return true;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECo2Do1002:" + e.ToString());
            }
            return false;
        }

        public bool ItemInformation()
        {
            DC.TitleId = "";
            SqlL1 sql = new SqlL1();
            if (sql.sqlFunction("", "eGrantalaya_ItemName") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool PatronDetailRetreive()
        {
            SqlL1 sql = new SqlL1();
            DC.IssueBookDetails = null;
            DC.OverdueBookDetails = null;
            if (sql.sqlFunction("", "eGrantalaya_PatronDetailRetrieve") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

   public bool DetailedItemInformation()
        {
            SqlL1 sql = new SqlL1();
            DC.DetItemInfo = new string[10];
            if (sql.sqlFunction("", "eGrantalaya_ItemDetailName") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
        	return false;
        }

        public bool Start()
        {
            return true;
            // throw new NotImplementedException();
        }

        public void Stop()
        {
            // throw new NotImplementedException();
        }
    }
}