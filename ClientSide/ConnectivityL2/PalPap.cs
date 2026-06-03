using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class PalPap : InterConnectivity
    {
        public bool ServerConnection()
        {
            //have to check for sona/jamal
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
            //need to check and have to change the name
            sts = sql.sqlFunction(DC.dpID, "PalPap_PatronNameRetreive");
            if ((sts) && (DC.userName == null))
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
            DC.db2msg = "Err";
            DC.BookStatus2 = 2;
            //if (sql.sqlFunction(DC.ItemId, "Sona_BookRetrieve") == true)
            //{
            //}
            //else
            //{
            //    DC.TitleId = "-";
            //    DC.ErrorLogFile(DC.ERRFILELOC, "ECODO1002:");
            //}
            if (DC.Functionality == 0)
            {
                if (sql.sqlFunction(DC.ItemId,  "PalPap_IssueFunc") == true)
                {
                  
                    if (DC.db2msg.Contains("Success"))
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
                if (sql.sqlFunction(DC.ItemId, "PalPap_ReturnFunc") == true)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "PalPapReturn" + DC.db2msg);
                    if (DC.db2msg.Contains("Success"))
                    {
                        ItemInformation();
                        DC.ItemDueDate = "-";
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
                if (sql.sqlFunction(DC.ItemId, "PalPap_RenewFunc") == true)
                {
                    if (DC.db2msg == "Success")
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

  

        //public bool AuthenticateTrans()
        //{
        //    SqlL1 sql = new SqlL1();
        //    DC.db2msg = "Err";
        //    bool sts = false;
        //    if (DC.Functionality == 0)
        //    {
        //        if (sql.sqlFunction(DC.ItemId, "Sona_IssueFunc") == true)
        //        {

        //            DC.ItemSts = true;
        //            DC.ItemErr = "-";
        //            return true;
        //        }
        //        else
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = DC.db2msg;
        //            return false;
        //        }

        //    }

        //    else if (DC.Functionality == 1)
        //    {
        //        if (sql.sqlFunction(DC.ItemId, "Sona_ReturnFunc") == true)
        //        {

        //            DC.ItemDueDate = "-";
        //            DC.ItemSts = true;
        //            DC.ItemErr = "";
        //            return true;
        //        }
        //        else
        //        {
        //            DC.ItemDueDate = "Fine/Block";
        //            DC.ItemSts = false;
        //            DC.ItemErr = DC.db2msg;                 
        //            return false;
        //        }

        //    }
        //    else if (DC.Functionality == 3)
        //    {
        //        if (sql.sqlFunction(DC.ItemId, "Sona_RenewFunc") == true)
        //        {                 
        //                DC.ItemSts = true;
        //                DC.ItemErr = "-";
        //                return true;
        //            }
        //            else
        //            {
        //                DC.ItemDueDate = "-";
        //                DC.ItemSts = false;
        //                DC.ItemErr = DC.db2msg;
        //                return false;
        //            }
        //        }          
        //}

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
            if (sql.sqlFunction("", "PalPap_BookRetrieve") == true)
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
            if (sql.sqlFunction("", "PalPap_PatronDetailRetrieve") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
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
