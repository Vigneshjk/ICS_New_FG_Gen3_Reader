using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Beichuang : InterSIPVariants
    {
        public int getSeq()
        {
            string temp = DC.messSendData.Substring(0, 2);
            int temp1 = -1;
            switch (temp)
            {
                case "93":
                    temp1 = 1;
                    break;
                case "99":
                    temp1 = 1;
                    break;
                case "17":
                    temp1 = 4;
                    break;
                case "63":
                    temp1 = 3;
                    break;
                case "11":
                    temp1 = 4;
                    break;
                case "09":
                    temp1 = 1;
                    break;
                case "29":
                    temp1 = 3;
                    break;
                case "35":
                    temp1 = 1;
                    break;
                case "83":
                    temp1 = 3;
                    break;
            }
            return temp1;
        }

        public bool recChkSum(string data)
        {
            try
            {
                string temp = DC.messSendData.Substring(0, 2);
                string temp1 = null;
                switch (temp)
                {
                    case "93":
                        temp1 = null;
                        break;
                    case "99":
                        temp1 = "1AZDA74";
                        break;
                    case "17":
                        temp1 = "0AZC05B";
                        break;
                    case "63":
                        temp1 = "4AZ608F";
                        break;
                    case "11":
                        temp1 = "3AZD2A1";
                        break;
                    case "09":
                        temp1 = "2AZA3FF";
                        break;
                    case "29":
                        temp1 = "3AZD2A1";
                        break;
                    case "35":
                        temp1 = "1AZDA74";
                        break;
                    case "83":
                        temp1 = "3AZD2A1";
                        break;
                }
                if (temp == "93")
                    return true;
                if (DC.GetResponse(data, "|AY").Substring(0,7) == temp1)
                {
                    bool temp3 = false;
                    try
                    {
                        string temp2 = data.Substring(0, 2);
                        switch (temp2)
                        {
                            case "98":
                                temp3 = true;
                                break;
                            case "18":
                                temp3 = DC.ItemId == DC.GetResponse(data, "|AB") ? true : false;
                                break;
                            case "64":
                                temp3 = DC.dpID == DC.GetResponse(data, "|AA") ? true : false;
                                break;
                            case "12":
                                temp3 = DC.ItemId == DC.GetResponse(data, "|AB") ? true : false;
                                break;
                            case "10":
                                temp3 = DC.ItemId == DC.GetResponse(data, "|AB") ? true : false;
                                break;
                            case "30":
                                temp3 = DC.ItemId == DC.GetResponse(data, "|AB") ? true : false;
                                break;
                            case "36":
                                temp3 = DC.dpID == DC.GetResponse(data, "|AA") ? true : false;
                                break;
                            case "84":
                                temp3 = DC.ItemId == DC.GetResponse(data, "|AB") ? true : false;
                                break;
                        }
                        return temp3;
                    }
                    catch { return false; }
                }
                return false;
            }
            catch (Exception e)
            {
                DC.errMsg = "ECoSiBe1001:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + e.ToString());
                return false;
            }
        }

        public bool PatronDetailsRetrieve(string result)
        {
            // Make number of tags to 0
            DC.noOfTags = 0;
            // Get the Books that are issued
            DC.IssueBookDetails = DC.GetAllResponse(result, "|AS");
            return true;
        }

        public bool PatronBaseRetrieve()
        {
            return true;
        }


        public void getLibAccIssue(string itemId)
        {
            if (DateParsing(DC.ItemDueDate).Subtract(DateTime.Now).CompareTo(TimeSpan.Zero) < 0)
            {
                DC.ItemSts = false;
                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrBkODu];
            }
        }

        public bool getLibOverdue(string itemId)
        {
            return true;
        }

        public DateTime DateParsing(string date)
        {
            try
            {
                int tempYear;
                int.TryParse("20" + date.Substring(6, 2), out tempYear);
                int tempMonth;
                int.TryParse(date.Substring(3, 2), out tempMonth);
                int tempDay;
                int.TryParse(date.Substring(0, 2), out tempDay);

                return (new DateTime(tempYear, tempMonth, tempDay, 0, 0, 0));
            }
            catch
            {
                return (new DateTime(1990, 1, 1, 0, 0, 0));
            }
        }

        public string parseDate(string temp)
        {
            return (temp.Substring(8, 2) + "/" + temp.Substring(5, 2) + "/" + temp.Substring(2, 2));
        }
        public void getBeforeFine()
        {
        }
        public virtual void getAmountFine()
        {
        }
        public virtual void getOtherBookFine()
        {
        }

        public virtual bool getSpPayment()
        {
            return true;
        }

        public void getFine(string result)
        {
            try
            {
                string temp = DC.GetResponse(result, "|AH");
                if ((temp != "") && (temp != null))
                    DC.ItemDueDate = parseDate(temp);
                else
                    DC.ItemDueDate = null;
                if (DateParsing(DC.ItemDueDate).Subtract(DateTime.Now).CompareTo(TimeSpan.Zero) < 0)
                {
                    DC.ItemDueDate = DC.dpLang[(int)dpH.dpE.dpTab3ResOY];
                }
                else
                {
                    DC.ItemDueDate = DC.dpLang[(int)dpH.dpE.dpTab3ResON];
                }
            }
            catch
            {
                DC.ItemDueDate = "-";
            }
        }

        public bool PatronEligible()
        {
            // Initialize return status 
            // Get the current Date
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Try if the Date substring has been retreived properly
            try
            {
                // Frame the Issue SIP protocol to send
                DC.messSendData = "83YY" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                        + date.Substring(17, 2) + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                        + date.Substring(17, 2) + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|AA" + DC.dpID + "|AB" + DC.ItemId + "|AC" + DC.dAHolder[(int)DC.dAName.SPass];
                #region SendMsg
                // Send Msg
                // Initialize a socket Init class
                SipL1 soc = new SipL1();
                string result = soc.SendMsg();
                // If the result is null
                if ((result == null) || (result == "xxx"))
                {
                    DC.serverConnect = false;
                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                    DC.ItemSts = false;
                    return false;
                }
                // If the received message is success
                else if (result.Substring(0, 3) == "841")
                {
                    return true;
                }
                // else
                else if (result.Substring(0, 3) == "840")
                {
                    DC.ItemErr = DC.GetResponse(result, "|AF");
                    DC.ItemSts = false;
                    return false;
                }
                else
                {
                    // Make the sts as false and get the error message from result
                    DC.serverConnect = false;
                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                    DC.ItemSts = false;
                    return false;
                }
            }
            // If result not retrieved properly
            catch (Exception ex)
            {
                DC.serverConnect = false;
                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                DC.ItemSts = false;
                DC.errMsg = "EcoSi2010:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return false;
            }
            #endregion
        }

        public void getCrtNo()
        {

        }

        public void getDetails()
        {

        }
        public void getPhoto()
        {

        }

        public bool DetailedItemInformation(string result)
        {
            return true;
        }
        public bool UpdateManualDueDate(string patronID, string AccNo, string DueDate)
        {
            return false;
        }
    }
}
