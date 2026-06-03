using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class SRMCv2 : InterConnectivity
    {
      
        public bool ServerConnection()
        {
            ODBCL1 sql = new ODBCL1();
            if (sql.initConnection())
            {
                sql.closeConnection();
                return true;
            }
            else
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECOSRO1001:");
                return false;
            }
        }

        public bool OnlineStsCheck()
        {
            if (DC.enterCriticalArea == false)
            {
                ODBCL1 sql = new ODBCL1();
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
            ODBCL1 sql = new ODBCL1();
            sts = sql.OdbcFunctionCommit_SRMC("SRMC_PatronNameRetreive");
            if ((sts) && (DC.userName == null))
            {
                DC.errMsg += "ErrCode 002: \r User Does Not Exist. " + DC.dpID + "\r Please Contact \r Library Staff";
                DC.dpID = null;
                sts = false;
            }
            else
            {
                // DC.noOfBookAllowed = 0;
            }
            return sts;
        }

        public bool AuthenticateTrans()
        {
            ODBCL1 sql = new ODBCL1();
            DC.db2msg = "Err";
            DC.BookStatus2 = 2;
            if (sql.OdbcFunctionCommit_SRMC("SRMC_BookRetrieve") == true)
            {
            }
            else
            {
                DC.TitleId = "-";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECODO1002:");
            }
            if (DC.Functionality == 0)
            {
                if (sql.OdbcFunctionCommit_SRMC("SRMC_IssueFunc") == true)
                {
                    if (DC.db2msg.Contains("Issued"))
                    {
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
                    DC.serverConnect = false;
                    DC.ItemErr = "Server Down";
                    DC.ItemSts = false;
                    return false;
                }
            }
            else if (DC.Functionality == 1)
            {
                if (sql.OdbcFunctionCommit_SRMC("SRMC_ReturnFunc") == true)
                {
                    if (DC.db2msg.Contains("Returned"))
                    {
                        DC.ItemDueDate = "-";
                        DC.ItemSts = true;
                        DC.ItemErr = "";
                        return true;
                    }
                    else
                    {
                        DC.ItemDueDate = "Fine/Block";
                        DC.ItemSts = false;
                        DC.ItemErr = DC.db2msg;
                        DC.ReverseSecurity = false;
                        if (DC.db2msg.Contains("To be held 1 day by the borrower"))
                        {
                            DC.ReverseSecurity = true;
                        }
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
            else if (DC.Functionality == 3)
            {
                if (sql.OdbcFunctionCommit_SRMC("SRMC_RenewFunc") == true)
                {
                    if (DC.db2msg == "Renewed")
                    {
                        DC.ItemSts = true;
                        DC.ItemErr = "-";
                        return true;
                    }
                    else
                    {
                        DC.ItemDueDate = "-";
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
            ODBCL1 sql = new ODBCL1();
            sql.closeConnection();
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
            ODBCL1 sql = new ODBCL1();

            if (sql.OdbcFunctionCommit_SRMC("SRMC_BookRetrieve") == true)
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
            ODBCL1 sql = new ODBCL1();
            DC.IssueBookDetails = null;
            DC.OverdueBookDetails = null;
            if (sql.OdbcFunctionCommit_SRMC("SRMC_PatronDetailRetrieve") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }

        public bool DetailedItemInformation()
        {
            return false;
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }
    }
}
