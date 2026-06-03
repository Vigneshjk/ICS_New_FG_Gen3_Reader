using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DolSql : InterConnectivity
    {
        public bool ServerConnection()
        {
            SqlL1 sql = new SqlL1();
            if (sql.initConnection())
            {
                sql.closeConnection();
                if (sql.sqlFunction("", "ServerAuthenticate") && DC.Sqlsts == true)
                    return true;
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ECODO1001:");
                    return false;
                }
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
            sts = sql.sqlFunction(DC.dpID, "PatronNameRetreive2");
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
            SqlL1 sql = new SqlL1();
            DC.db2msg = "Err";
            DC.BookStatus2 = 2;
            if (sql.sqlFunction(DC.ItemId, "BookRetreive2") == true)
            {
                try
                {
                    if (DC.Functionality == 1)
                    {
                        if (float.Parse(DC.PatronFineAmt) > 0)
                        {
                            new ReaderL1().reWriteAFI(DC.opString);
                            DC.ItemSts = false;
                            DC.ItemErr = "Please pay fine and return in counter";
                            try
                            {
                                System.Media.SoundPlayer player = new System.Media.SoundPlayer(@"C:/2CQR/DropBox/Beep.wav");
                                player.Play();
                            }
                            catch { }
                            return false;
                        }
                    }
                }
                catch (Exception e)
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Fine Error";
                    DC.ErrorLogFile(DC.ERRFILELOC, "EReRe1013:" + e.ToString());

                    return false;
                }
            }
            else
            {
                DC.TitleId = "-";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECODO1002:");
            }
            if (DC.Functionality == 0)
            {
                if (DC.BookStatus2 == 0)
                {
                    if (sql.sqlFunction(DC.ItemId, "IssueFunc2") == true)
                    {
                        if (DC.db2msg == "Issued successfully.")
                        {
                            DC.ItemDueDate = DateTime.Now.AddDays(15).ToString("dd/MM/yy");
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
                    if (sql.sqlFunction(DC.ItemId, "ReturnFunc2") == true)
                    {
                        DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + "." + DC.PatronFineAmt;
                        if (DC.db2msg == "Returned successfully.")
                        {
                            DC.ItemSts = true;
                            DC.ItemErr = "";
                            DC.ErrorLogFile(DC.SERVFILELOC, "," + DC.ItemId + "," + DC.ItemDueDate + ",");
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

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber,string bookid, string loginname)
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
