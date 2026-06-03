using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class NCIP_TCP : InterConnectivity
    {
        public void logdata()
        {

        }
        public bool ServerConnection()
        {
            try
            {
                //  var ping = new System.Net.NetworkInformation.Ping();

                //  var result = ping.Send(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[0]);

                // if (result.Status != System.Net.NetworkInformation.IPStatus.Success)
                // {
                //    DC.ErrorLogFile(DC.ERRFILELOC, result.Status.ToString());
                //    return false;
                // }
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
            return new NCIP_TCP1().sendMsg("LookupUser");
        }

        public bool AuthenticateTrans()
        {
            if (DC.Functionality == 0)
            {
                return new NCIP_TCP1().sendMsg("CheckOutItem");
            }
            else if (DC.Functionality == 1)
            {
                return new NCIP_TCP1().sendMsg("CheckInItem");
            }
            else if (DC.Functionality == 3)
            {
                return new NCIP_TCP1().sendMsg("RenewItem");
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
            return new NCIP_TCP1().sendMsg("LookupItem");

        }
        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemSts = true;
                return true;

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | getLibAccIssue: Exception for ItemId:{itemId} - {ex.Message}");
                return false;
            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {

                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemErr = "Book Overdue";
                DC.ItemSts = false;
                return true;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | getLibAccOverdue: Exception for ItemId:{itemId} - {ex.Message}");
                return false;
            }
        }

        public bool PatronDetailRetreive()
        {
            return true;
        }
        public bool DetailedItemInformation()
        {
            if (new NCIP_TCP1().sendMsg("LookupItem"))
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
                //DC.TitleId = DC.ItemErr;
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

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }
    }
}
