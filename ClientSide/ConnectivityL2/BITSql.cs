using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class BITSql: InterConnectivity
    {
        public bool ServerConnection()
        {
            MySqlL1 sql = new MySqlL1();
            return (sql.initConnection());
        }

        public bool OnlineStsCheck()
        {
            if (DC.enterCriticalArea == false)
            {
                if (MySqlFunction("Select id FROM lib_combined_users WHERE id = '1'", "OnlineStsChk" ) == true)
                {
                    return true;
                }
                else
                    return false;
            }
            return true;
        }

        public bool MySqlFunction(string query, string func)
        {
            MySqlL1 sql = new MySqlL1();
            if (!sql.MySqlFunction(query, func))
            {
                DC.connInitialized = false;
                new Connectivity().stopTimer();
                new Connectivity().initTimers();
                return false;
            }
            return true;
        }

        public bool PatronBaseRetrieve()
        {
            bool sts = true;
            DC.userName = null;
            DC.userType = 0;
            if (DC.dAHolder[(int)DC.dAName.TableSelection] == "0")
                sts = MySqlFunction("SELECT id,name,user_type,id1 FROM lib_combined_users WHERE uid ='" + DC.dpID + "'", "SelectComb");
            else if (DC.dAHolder[(int)DC.dAName.TableSelection] == "1")
                sts = MySqlFunction("SELECT id,name,user_type,id1 FROM lib_combined_users WHERE id ='" + DC.dpID + "'", "SelectComb");
            else if (DC.dAHolder[(int)DC.dAName.TableSelection] == "2")
                sts = MySqlFunction("SELECT id,name,user_type,id1 FROM lib_combined_users WHERE uid ='" + DC.dpID + "' OR id ='" + DC.dpID + "'", "SelectComb");
            else
            {
            }
            if ((sts) && (DC.userName == null))
            {
                DC.errMsg = "ErrCode 002: \r User Does Not Exist. " + DC.dpID + "\r Please Contact \r Library Staff";
                DC.dpID = null;
                DC.dpID1 = null;
                sts = false;
            }
            else if (sts)
            {
                DC.patronEligible = null;
                DC.noOfBookAllowed = 0;
                sts = MySqlFunction("SELECT lib_check_issue('" + DC.dpID + "') as chkissue", "SelectRoutine");
                if (DC.patronEligible == null)
                {
                    DC.errMsg = "Server Down in Routine";
                    sts = false;
                }
                else if (DC.patronEligible.Substring(0, 1) == "0")
                {
                    DC.errMsg = "Patron Not Eligible \r To Borrow";
                    sts = false;
                }
                else
                {
                    DC.noOfBookAllowed = Convert.ToInt32(DC.patronEligible.Split(',')[1]);
                }
            }
            return sts;
        }

        public bool AuthenticateTrans()
        {
            bool sts = false;
            // Initialize the status and title 
            DC.BookStatus2 = 0;
             DC.TitleId  = null;
            sts = MySqlFunction("SELECT status,title from lib_bookmaster where access_no= '" + DC.ItemId + "'", "SelectStsTitBook");
            if (!sts)
            {
                DC.ItemErr = "Server Down";
                DC.ItemSts = false;
                return false;
            }
            else if (DC.BookStatus2 == 1)
            {
                DateTime time = DateTime.Now;
                DC.dbIssueTime = time.ToString("yyyy-MM-dd HH:mm:ss");
                DateTime time1 = time.AddDays(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.DueDate2]));
                DC.ItemDueDate = time1.ToString("dd-MM-yy");
                if (MySqlFunction("INSERT INTO lib_resource_transaction (library_id,resource_cat_id,user_type,member_id,resource_id,issue_date,due_date,inserted_by,date_created) VALUES (1,1,'" + DC.userType + "','" + DC.dpID1 + "','" + DC.ItemId + "','" + DC.dbIssueTime + "','" + time1.ToString("yyyy-MM-dd HH:mm:ss") + "','" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "')", "Insert") && (DC.Sqlsts == true))
                {
                    int i = 0;
                    for (i = 0; i < 5; i++)
                    {
                        if (MySqlFunction("UPDATE lib_bookmaster SET status='2' WHERE access_no = '" + DC.ItemId + "'", "Update") && (DC.Sqlsts == true))
                            break;
                    }
                    if (i == 5)
                    {
                        if ((MySqlFunction("UPDATE lib_resource_transaction SET return_date='" + time.ToString("yyyy-MM-dd") + "',modified_by='" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "', date_last_modified='" + time.ToString("yyyy-MM-dd HH:mm:ss") + "',fine_amt= 0 , fine_paid='0' WHERE return_date IS NULL and  resource_id='" + DC.ItemId + "'", "Update")) && (DC.Sqlsts == true))
                        {
                            DC.ItemErr = "The Book is not Issued.\r Please Contact Staff";
                            DC.ItemSts = false;
                            return false;
                        }
                        else
                        {
                            DC.ErrorLogFile(DC.WRNDBFILELOC,"Student ID: " + DC.dpID1 + "; ItemID :" + DC.ItemId + "; IssueTime :" + DC.dbIssueTime + "; TableName :1 ;");
                            DC.ItemErr = "The Book is not Issued properly.\r Please contact staff immediately";
                            DC.ItemSts = false;
                            return false;
                        }
                    }
                    else
                    {
                        DC.ItemErr = null;
                        DC.ItemSts = true;
                        return true;
                    }
                }
                else
                {
                    DC.ItemErr = "Entry update error";
                    DC.ItemSts = false;
                    return false;
                }
            }
            else if (DC.BookStatus2 == 2)
            {
                DC.ItemErr = "Item Already Checked Out";
                DC.ItemSts = false;
                return false;
            }
            else
            {
                DC.ItemErr = "Item Not Found";
                DC.ItemSts = false;
                return false;
            }
        }

        public bool CheckAFI()
        {
            MySqlL1 sql = new MySqlL1();
            DateTime time = DateTime.Now;
            int i = 0;
            for (i = 0; i < 5; i++)
            {
                if (sql.MySqlFunction("UPDATE lib_bookmaster SET status='1' WHERE access_no = '" + DC.ItemId + "'", "Update") && (DC.Sqlsts == true))
                    break;
            }
            if (i != 5)
            {
                if ((sql.MySqlFunction("UPDATE lib_resource_transaction SET return_date='" + time.ToString("yyyy-MM-dd") + "',modified_by='" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "', date_last_modified='" + time.ToString("yyyy-MM-dd HH:mm:ss") + "',fine_amt= 0 , fine_paid='0' WHERE return_date IS NULL and  resource_id='" + DC.ItemId + "'", "Update")) && (DC.Sqlsts == true))
                // if (sql.MySqlL1tion("DELETE FROM lib_resource_transaction WHERE library_id='1' AND resource_cat_id = '1' AND user_type = '" + DC.userType + "'AND member_id = '" + DC.dpID1 + "' AND resource_id = '" + DC.ItemId[cntNoOfTags] + "' AND issue_date = '" + DC.dbIssueTime[cntNoOfTags] + "' AND inserted_by ='" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "' AND date_created ='" + DC.dbIssueTime[cntNoOfTags] + "'", "Delete") && (DC.Sqlsts == true))
                {
                    DC.ItemErr = "The Book is not Issued.\r Please Contact Staff";
                    DC.ItemSts = false;
                    return false;
                }
                else
                {
                    DC.ErrorLogFile(DC.WRNDBFILELOC,"Student ID: " + DC.dpID1 + "; ItemID :" + DC.ItemId + "; IssueTime :" + DC.dbIssueTime + "; TableName :1 ;");
                    DC.ItemErr = "The Book is not Issued properly.\r Please contact staff immediately";
                    DC.ItemSts = false;
                    return false;
                }
            }
            else
            {
                DC.ErrorLogFile(DC.WRNDBFILELOC,"Student ID: " + DC.dpID1 + "; ItemID :" + DC.ItemId + "; IssueTime :" + DC.dbIssueTime + "; TableName :1 ;");
                DC.ErrorLogFile(DC.WRNDBFILELOC, "Student ID: " + DC.dpID + "; ItemID :" + DC.ItemId + "; IssueTime :" + DC.dbIssueTime + "; TableName :2 ;");
                DC.ItemErr = "The Book is not Issued properly.\r Please contact staff immediately";
                DC.ItemSts = false;
                DC.ErrorLogFile(DC.WRNDBFILELOC,"Wrong Entry deactivation :" + DC.ItemId + ":" + DC.dpID + ": Time Issued :" + DC.dbIssueTime);
                return false;
            }
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {
            MySqlL1 sql = new MySqlL1();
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
