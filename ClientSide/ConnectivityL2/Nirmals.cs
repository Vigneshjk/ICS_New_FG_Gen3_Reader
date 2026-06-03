using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Nirmals : InterConnectivity
    {
        MySqlL1 mySql = new MySqlL1();
        //private string baseUrl = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];//"https://bnmit.easylib.net/api/";
        public void logdata()
        {

        }
        public bool ServerConnection()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1001:" + e.ToString());
                return false;
            }
        }

        public bool OnlineStsCheck()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1002:" + e.ToString());
                return false;
            }
        }

        public bool PatronBaseRetrieve()
        {
            bool sts = true;
            DC.userName = null;
            DC.userType = 0;
                      
            sts = mySql.MySqlFunctionCommit("Nirmals_PatronNameRetreive");
            if ((sts==false) && (DC.userName == null))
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
            if (DC.Functionality == 0)
            {
                //mySql.MySqlFunctionCommit("PatronNameRetreiveNirmal");
                if (mySql.MySqlFunctionCommit("Nirmals_IssueFunc") == true)
                {
                    if (DC.errMsg.Contains("Item Checked Out Successfully"))
                    {
                        DC.ItemSts = true;
                        DC.ItemErr = "-";
                        return true;
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = DC.errMsg;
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
                if (mySql.MySqlFunctionCommit("Nirmals_ReturnFunc") == true)
                {
                    if (DC.errMsg.Contains("Item Returned Successfully"))
                    {
                        //DC.ItemDueDate = "-";
                        DC.ItemSts = true;
                        DC.ItemErr = "";
                        return true;
                    }
                    else
                    {
                        //DC.ItemDueDate = "Fine/Block";
                        DC.ItemSts = false;
                        //DC.ItemErr = DC.db2msg;
                        DC.ReverseSecurity = false;
                        //if (DC.db2msg.Contains("To be held 1 day by the borrower"))
                        //{
                        //    DC.ReverseSecurity = true;
                        //}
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
                if (mySql.MySqlFunctionCommit("Nirmals_RenewFunc") == true)
                {
                    //if (DC.errMsg.Contains("Item Renewed Successfully"))
                    if (DC.errMsg.Contains("Item Renewed Successfully"))
                    {
                        DC.ItemSts = true;
                        DC.ItemErr = "-";
                        return true;
                    }
                    else
                    {
                        DC.ItemDueDate = "-";
                        DC.ItemSts = false;
                        //DC.ItemErr = DC.db2msg;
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
            DC.Functionality = 1;
            bool sts = AuthenticateTrans();
            DC.Functionality = 0;
            return sts;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {

        }

        public bool ItemInformation()
        {
            if (mySql.MySqlFunctionCommit("Nirmals_BookInformation"))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                //   string[] temp = itemId.Split(';');
                string[] temp = itemId.Split(new string[] { ";/" }, StringSplitOptions.None);
                DC.ItemId = temp[0];
                DC.TitleId = temp[1];
                DC.ItemSts = true;
                DC.ItemErr = "";
                try
                {
                    DateTime result;
                    DateTime.TryParse(temp[2].Split('T')[0], out result);
                    if (result.Date < DateTime.Now.Date)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";
                      
                    }
                    else { DC.ItemSts = true; }
                }
                catch
                {

                }
                DC.ItemDueDate = temp[2];
                
                return true;
            }
            catch (Exception e)
            {
                return false;

            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                //   string[] temp = itemId.Split(';');
                string[] temp = itemId.Split(new string[] { ";/" }, StringSplitOptions.None);
                DC.ItemId = temp[0];
                DC.TitleId = temp[1];
                DC.ItemSts = true;
                DC.ItemErr = "";
                try
                {
                    DateTime result;
                    DateTime.TryParse(temp[2].Split('T')[0], out result);
                    if (result.Date < DateTime.Now.Date)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";

                    }
                    else { DC.ItemSts = true; }
                }
                catch
                {

                }
                DC.ItemDueDate = temp[2];

                return true;
            }
            catch (Exception e)
            {
                return false;

            }
        }


        public bool PatronDetailRetreive()
        {
           // DC.IssueBookDetails = null;
            //DC.OverdueBookDetails = null;
            //// if (sql.OdbcFunctionCommit_SRMC("SRMC_PatronDetailRetrieve") == true)
            //if (mySql.MySqlFunctionCommit("Nirmals_PatronDetailRetrieve") == true)
            //{
                return true;
            //}
            //else
            //{
            //    return false;
            //}
        }

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }

        public bool DetailedItemInformation()
        {
            return true;
        }
    }
}
