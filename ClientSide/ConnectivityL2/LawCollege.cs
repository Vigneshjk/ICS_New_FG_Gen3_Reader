using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class LawCollege : InterConnectivity
    {

        private LawCollegeL1 lawCollege = new LawCollegeL1();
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
                // var ping = new System.Net.NetworkInformation.Ping();

                //  var result = ping.Send(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[0]);

                //if (result.Status != System.Net.NetworkInformation.IPStatus.Success)
                //  return false;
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
            string result = lawCollege.LookUpUser(DC.dpID);
            if (result == "Success")
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    $"LawCollege LookupItem: {DC.ItemId} - {DC.TitleId}"
                );
                return true;
            }
            else
            {
                DC.errMsg = $"ErrCode 002: \r User Does Not Exist. {DC.dpID}\r Please Contact \r Library Staff";
                DC.dpID = null;
                return false;
            }
        }

        public bool AuthenticateTrans()
        {
            if (DC.Functionality == 0)
            {
                string result = lawCollege.CheckOutItem(DC.dpID,DC.ItemId);
                if (result == "Success")
                {
                    DC.ErrorLogFile(
                        DC.ERRFILELOC,
                        $"LawCollege checkout: {DC.ItemId} - {DC.TitleId}"
                    );
                    return true;
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "LawCollege LookupItem Failed");
                    return false;
                }
            }
            else if (DC.Functionality == 1)
            {
                string result = lawCollege.CheckInItem(DC.ItemId);
                if (result == "Success")
                {
                    DC.ErrorLogFile(
                        DC.ERRFILELOC,
                        $"LawCollege checkout: {DC.ItemId} - {DC.TitleId}"
                    );
                    return true;
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "LawCollege LookupItem Failed");
                    return false;
                }
            }
            else if (DC.Functionality == 3)
            {
                string result = lawCollege.RenewItem(DC.ItemId);
                if (result == "Success")
                {
                    DC.ErrorLogFile(
                        DC.ERRFILELOC,
                        $"LawCollege checkout: {DC.ItemId} - {DC.TitleId}"
                    );
                    return true;
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "LawCollege LookupItem Failed");
                    return false;
                }
            }
            return true;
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
            string result = lawCollege.LookUpItem(DC.ItemId);
            if (result == "Success")
            {
                return true;
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    $"LawCollege LookupItem: {DC.ItemId} - {DC.TitleId}"
                );
            }
            else
            {
                return false;
                //DC.lmsBookVar.circulationstatus = "-";
                DC.ErrorLogFile(DC.ERRFILELOC, "LawCollege LookupItem Failed");
            }

        }

        public bool DetailedItemInformation()
        {
            //return true;
            if (lawCollege.LookUpItem(DC.ItemId) == "Success")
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
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = DC.ItemDueDate;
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
                        detItemInfoList[7] = DC.Location;//current location            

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
                DC.TitleId = DC.errMsg;
                return false;
            }
        }
        public bool getLibAccIssue(string itemId)
        {
            try
            {
                if (string.IsNullOrEmpty(itemId))
                {
                    return false; // or handle accordingly
                }
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemSts = true;
                return true;
            }
            catch
            {
                return false;

            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                if (string.IsNullOrEmpty(itemId))
                {
                    return false; // or handle accordingly
                }
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemSts = true;
                return true;
            }
            catch
            {
                return false;

            }
        }

        public bool PatronDetailRetreive()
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
