using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DolSql1: InterConnectivity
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
            sts = sql.sqlFunction(DC.dpID, "PatronNameRetreive");
            if ((sts) && (DC.userName == null))
            {
                
                DC.errMsg+= "ErrCode 002: \r User Does Not Exist. " + DC.dpID + "\r Please Contact \r Library Staff";
                DC.dpID = null;
                sts = false;
            }
            else
            {
                DC.noOfBookAllowed = 0;
            }
            return sts;
        }

        public bool AuthenticateTrans()
        {
            SqlL1 sql = new SqlL1();
            DC.db2msg = "Err";
            DC.BookStatus2 = 2;
            if (sql.sqlFunction(DC.ItemId, "BookRetreive") == true)
            { 
            }
            else
                DC.TitleId = "-";
            if (DC.Functionality == 0)
            {
                if (DC.BookStatus2 == 0)
                {
                    if (sql.sqlFunction(DC.ItemId, "IssueFunc") == true)
                    {
                        if (DC.db2msg == "Issued successfully.")
                        {
                            DC.ItemDueDate = DateTime.Now.AddDays(15).ToString("dd/MM/yy");
                            DC.ItemSts = true;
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
                        DC.serverConnect = false;
                        DC.ItemErr = "Server Down";
                        DC.ItemSts = false;
                        return false;
                    }
                }
                else
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Item checked out to another patron";
                    return false;
                }
            }
            else if (DC.Functionality == 1)
            {
                if (DC.BookStatus2 == 1)
                {
                    if (sql.sqlFunction(DC.ItemId, "ReturnFunc") == true)
                    {
                        if (DC.db2msg == "Returned successfully")
                        {
                            DC.ItemDueDate = "-";
                            DC.ItemSts = true;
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
                        DC.serverConnect = false;
                        DC.ItemErr = "Server Down";
                        DC.ItemSts = false;
                        return false;
                    }
                }
                else
                {
                    DC.ItemErr = "Item Not Checked Out";
                    DC.ItemSts = false;
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool CheckAFI()
        {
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
            return false;
        }
        public bool getLibAccOverdue(string itemId)
        {
            return false;
        }

        public bool ItemInformation()
        {
            return true;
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
