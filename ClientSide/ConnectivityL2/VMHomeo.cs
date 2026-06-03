using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class VMHomeo : InterConnectivity
    {
        ODBCL1 sql = new ODBCL1();
        public void logdata()
        {

        }

        public bool ServerConnection()
        {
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
            sts = sql.OdbcFunctionCommit("VMH_PatronNameRetreive");
            if (sts && DC.userName == null)
            {
                DC.errMsg += "ErrCode 002: \r User Does Not Exist. " + DC.dpID + "\r Please Contact \r Library Staff";
                DC.dpID = null;
                sts = false;
            }
            else
            {
            }
            return sts;
        }

        public bool AuthenticateTrans()
        {
            DC.db2msg = "Err";
            DC.BookStatus2 = 2;
            if (DC.Functionality == 0)
            {
                if (sql.OdbcFunctionCommit("VMH_IssueFunc") == true)
                {
                    if (DC.db2msg == "Issued")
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
                if (sql.OdbcFunctionCommit("VMH_ReturnFunc") == true)
                {
                    if (DC.db2msg == "Returned")
                    {
                        DC.ItemSts = true;
                        DC.ItemErr = "";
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
            else if (DC.Functionality == 3)
            {
                /*  if (sql.sqlFunction(DC.ItemId, "SRMC_RenewFunc") == true)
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
                  {*/
                DC.serverConnect = false;
                DC.ItemErr = "Server Down";
                DC.ItemSts = false;
                return false;
                //}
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
            sql.closeConnection();
        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                ItemInformation();
                DC.ItemDueDate = temp[1];
                DC.ItemSts = true;
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECo2Do1001:" + e.ToString());
                return false;
            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                ItemInformation();
                DC.ItemDueDate = temp[1];
                DC.ItemSts = false;
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECo2Do1002:" + e.ToString());
                return false;
            }
        }

        public bool ItemInformation()
        {
            if (sql.OdbcFunctionCommit("VMH_BookRetrieve") == true)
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
            DC.IssueBookDetails = null;
            DC.OverdueBookDetails = null;
            if (sql.OdbcFunctionCommit("VMH_PatronDetailRetrieve") == true)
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
