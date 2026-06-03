using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class LibSoftSql: InterConnectivity
    {
        SqlL1 sql = new SqlL1();
        public bool ServerConnection()
        {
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
            sts = sql.sqlFunction(DC.dpID, "LibSoftPatronNameRetreive");
            if ((sts) && (DC.userName == null))
            {
                DC.errMsg+= "ErrCode 002: \r User Does Not Exist. " + DC.dpID + "\r Please Contact \r Library Staff";
                DC.dpID = null;
                sts = false;
            }
            return sts;
        }

        public bool PatronDetailRetreive()
        {
            DC.IssueBookDetails = null;
            DC.OverdueBookDetails = null;
            if (sql.sqlFunction("", "LibSoftPatronDetailRetreiveIssue"))
            {
                return true;
            }
            else
            { 
                DC.errMsg = "Patron Detail Retreive Failed";
                return false;
            }
        }
        public bool AuthenticateTrans()
        {
            SqlL1 sql = new SqlL1();
            DC.db2msg = "Err";
            DC.BookStatus2 = 2;
            DC.bookInternalId = 0;
            if ((sql.sqlFunction(DC.ItemId, "LibSoftBookRetreive") == true) && (DC.bookInternalId == 1))
            {
                if (DC.Functionality == 0)
                {
                    if (sql.sqlFunction("", "LibSoftValidIssue") && (DC.db2msg == "Yes" || DC.db2msg == "YES"))
                    {
                        DC.db2msg = "Server Down";
                        if ((sql.sqlFunction("", "LibSoftIssueFunc") == true) && (DC.db2msg == "Server Down"))
                        {
                            DC.db2msg = "Err3";
                            if (!sql.sqlFunction("", "LibSoftItemDueDate") == true)
                                DC.ItemDueDate = "Err";
                            DC.ItemSts = true;
                            DC.ItemErr = "-";
                            return true;
                        }
                        else
                        {
                            DC.ItemErr = DC.db2msg;
                            DC.ItemSts = false;
                            return false;
                        }
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = DC.db2msg;
                        return false;
                    }
                }
                else if (DC.Functionality == 1)
                {
                    DC.db2msg = "Server Down";
                    if (sql.sqlFunction("", "LibSoftBookIssued") && DC.db2msg == "Yes")
                    {
                        DC.db2msg = "Server Down";
                        if (sql.sqlFunction("RETURN", "LibSoftReturnRenewalFunc") == true)
                        {
                            sql.sqlFunction("", "LibsoftFine");
                            DC.ItemSts = true;
                            DC.ItemErr = "-";
                            return true;
                        }
                        else
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = DC.db2msg;
                            return false;
                        }
                    }
                    else
                    {
                        DC.ItemErr = DC.db2msg;
                        DC.ItemSts = false;
                        return false;
                    }
                }
                else if (DC.Functionality == 3)
                {
                    DC.db2msg = "Server Down";
                    if (sql.sqlFunction("RENEWAL", "LibSoftReturnRenewalFunc") == true)
                    {
                        DC.db2msg = "Err3";
                        if (!sql.sqlFunction("", "LibSoftItemDueDate") == true)
                            DC.ItemDueDate = "Err";
                        DC.ItemSts = true;
                        DC.ItemErr = "-";
                        return true;
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = DC.db2msg;
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                DC.TitleId = "-";
                DC.ItemErr = "Reference Item";
                DC.ItemSts = false;
                return false;
            }
        }

        public bool CheckAFI()
        {
            if (sql.sqlFunction("DELETE FROM [Circulation] where Access_No='" + DC.ItemId + "'", "LibSoftCancelIssue"))
            {
                DC.ItemSts = false;
                DC.ItemErr = "Book not issued properly.Please try again.";
                DC.ItemDueDate = "-";
                return false;
            }
            return true;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {
            SqlL1 sql = new SqlL1();
            sql.closeConnection();
        }


        public bool getLibAccIssue(string itemId)
        {
            if (itemId != null)
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.ItemDueDate = temp[1];
                DC.TitleId = temp[2];
                DC.ItemSts = true;
                DC.ItemErr = "-";
                return true;
            }
            return false;
        }
        public bool getLibAccOverdue(string itemId)
        {
            if (itemId != null)
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.ItemDueDate = temp[1];
                DC.TitleId = temp[2];
                DC.ItemSts = false;
                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrBkODu];
                return true;
            }
            return false;
        }

        public bool ItemInformation()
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
