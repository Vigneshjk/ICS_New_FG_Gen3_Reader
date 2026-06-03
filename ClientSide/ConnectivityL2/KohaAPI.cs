using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class KohaAPI : InterConnectivity
    {
        MySqlL1 mySql = new MySqlL1();
        SipL1 soc = new SipL1();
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

            
            sts = mySql.MySqlFunctionCommit1("KohaAPI_PatronNameRetreive");
            if ((sts == false) && (DC.userName == null))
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
                if (DC.dAHolder[(int)DC.dAName.RenewalMode] == "M" && DC.RenewCheck == true)
                {
                    if (mySql.MySqlFunctionCommit1("KohaAPI_RenewFunc") == true)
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
                           DC.ItemErr = DC.errMsg;
                            return false;
                        }
                    }
                    else
                    {
                        DC.serverConnect = false;
                        DC.ItemErr = DC.errMsg;
                        DC.ItemSts = false;
                        return false;
                    }
                }
                else
                {
                    if (mySql.MySqlFunctionCommit1("KohaAPI_IssueFunc") == true)
                    {
                        if (DC.errMsg.Contains("Item Issued Successfully"))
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
                        DC.ItemSts = false;
                        DC.ItemErr = DC.errMsg;
                        return false;
                    }
                }
                //mySql.MySqlFunctionCommit("PatronNameRetreiveNirmal");
               
            }
            else if (DC.Functionality == 1)
            {
                if (mySql.MySqlFunctionCommit1("KohaAPI_ReturnFunc") == true)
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
                    DC.ItemErr = DC.errMsg;
                    DC.ItemSts = false;
                    return false;
                }
            }

            else if (DC.Functionality == 3)
            {
                if (mySql.MySqlFunctionCommit1("KohaAPI_RenewFunc") == true)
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
                    DC.ItemErr = DC.errMsg;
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
            if (mySql.MySqlFunctionCommit1("KohaAPI_BookInformation"))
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
                    else { DC.ItemSts = true;
                        DC.BookFine = "Rs:0";
                    }
                }
                catch
                {

                }
                DC.ItemDueDate = temp[2];
                //DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + temp[2];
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
                        DC.ItemErr = DC.dAHolder[(int)DC.dAName.AmtSpec] + ": " +temp[3];//"Book overdue";//temp[3];
                        DC.BookFine = DC.ItemErr;
                    }
                    else { DC.ItemSts = true;
                        DC.BookFine = "Rs:0";
                    }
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
            DC.PatronFineAmt = fineAmt;
            if (mySql.MySqlFunctionCommit1("KohaAPI_FineUpdation"))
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
            if (mySql.MySqlFunctionCommit1("KohaAPI_BookInformation"))
            {//RichDefaultBookDetails
             //  string[] OrderArray = DC.dAHolder[(int)DC.dAName.LabelDefaultModRen].Split(';');
                string[] OrderArray = DC.dAHolder[(int)DC.dAName.RichDefaultBookDetails].Split(';');

                string[] OrderArrayIndexes = new string[OrderArray.Length / 2];
                string[] OrderArrayLabels = new string[OrderArray.Length / 2];
                for (int i = 0; i < OrderArray.Length; i++)
                {
                    OrderArray[i] = OrderArray[i].Replace(Environment.NewLine, "").Replace("\n", "");
                }

                for (int i = 0, j = 0; i < OrderArray.Length; i += 2, j++)
                {
                    OrderArrayIndexes[j] = OrderArray[i];
                    OrderArrayLabels[j] = OrderArray[i + 1];
                }
                List<string> detItemInfoList = DC.DetItemInfo.ToList();
                for (int j = 0; j < OrderArrayIndexes.Length; j++)
                {
                    if (OrderArrayIndexes[j] == "0")
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = DC.TitleId;
                    }
                    else if ((OrderArrayIndexes[j] == "1"))
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = DC.circulationStatus;
                    }
                    else if ((OrderArrayIndexes[j] == "2"))
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = "-";
                    }
                    else if ((OrderArrayIndexes[j] == "3"))
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = "-";

                    }
                    else if ((OrderArrayIndexes[j] == "4"))
                    {
                        detItemInfoList[4] = "-";

                    }
                    else if ((OrderArrayIndexes[j] == "5"))
                    {
                        detItemInfoList[5] = "-";

                    }
                    else if ((OrderArrayIndexes[j] == "6"))
                    {
                        detItemInfoList[6] = "-";//book owner

                    }
                    else if ((OrderArrayIndexes[j] == "7"))
                    {
                        detItemInfoList[7] =DC.Location;//current location            

                    }
                    else if ((OrderArrayIndexes[j] == "8"))
                    {
                        detItemInfoList[8] = DC.Location;//permanent location     

                    }
                    else if ((OrderArrayIndexes[j] == "9"))
                    {
                        detItemInfoList[9] = "";

                    }
                }
                DC.DetItemInfo = detItemInfoList.ToArray();
                return true;
            }
            else
            {
                //DC.TitleId = DC.ItemErr;
                return false;
            }
        }

        public virtual bool getSpPayment()
        {
            return true;
        }
    }
}
