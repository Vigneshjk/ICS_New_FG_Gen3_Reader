using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Sip : InterConnectivity
    {
        // Initialize a socket Init class
        SipL1 soc = new SipL1();

        public virtual bool ServerConnection()
        {
            return connectRoutine();
        }

        public bool ServerConnectionNoHandShake()
        {
            // Connect socket
            if (soc.ConnectSocket() == false)
            {
                soc.ReleaseSocket();
                return false;
            }
            return true;
        }

        public bool OnlineStsCheck()
        {
            if (DC.enterCriticalArea == false)
            {
                // Frame 99 SIP Message format
                DC.messSendData = "99" + "00522.10";
                // Try retreiving the result substring
                try
                {
                    // Send Message
                    string result = soc.SendMsg();
                    // If result is null
                    if (result == null)
                    {
                        return false;
                    }
                    // If Online sts is success
                    else if (result.Substring(2, 3) == "YYY")
                    {
                        return true;
                    }
                    // Else if online sts failuare
                    else
                    {
                        DC.errMsg = "EcoSi2003:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        return false;
                    }
                }
                // Catch if result substring is not retreived properly
                catch (Exception ex)
                {
                    DC.errMsg = "EcoSi2004:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    return false;
                }
            }
            return true;
        }

        // Func to retreive Patron Name

        public bool CheckAFI()
        {
            DC.Functionality = 1;
            bool sts = AuthenticateTrans();
            DC.Functionality = 0;
            return sts;
        }
        // Func to End Patron session
        public bool EndPatronSession()
        {
            // Intialize the status as true
            bool sts = true;
            // If patron login is true
            if (DC.patronLogin == true)
            {
                // Try if the date substring is retreived properly
                try
                {
                    // Get the current date
                    string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    // Frame SIP 35 Message format
                    if (DC.dAHolder[(int)DC.dAName.MeansOfComm] != "SIPUOK" && (DC.dAHolder[(int)DC.dAName.MeansOfComm].Contains("SIPSoul") == false) && DC.dAHolder[(int)DC.dAName.MeansOfComm] != "SIPNalsar")
                    {
                        DC.messSendData = "35" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                              + date.Substring(17, 2) + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo;
                        // Try if the result substring is retrieved properly
                        try
                        {
                            // Send message
                            string result = soc.SendMsg();
                            // If result is null
                            if (result == null)
                            {
                                // Make sts false to indicate error in communication
                                sts = false;
                            }
                            // If 35 is not success
                            else if (result.Substring(0, 3) == "36N")
                            {
                                // Make sts false
                                DC.errMsg = "EcoSi2006:";
                                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                                sts = false;
                            }
                            // else
                            else
                            {
                                //Do Nothing
                            }
                            // Make patron Login false to indicate end of session
                            DC.patronLogin = false;
                        }
                        // Catch if result substring is not retreived properly
                        catch (Exception ex)
                        {
                            // Make sts false
                            DC.errMsg = "EcoSi2007:";
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                            sts = false;
                        }
                    }
                    else
                    {
                        sts = true;
                    }
                }
                // Catch if result substring is not retreived properly
                catch (Exception ex)
                {
                    // Make sts false
                    DC.errMsg = "EcoSi2008:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
            }
            // return sts
            return sts;
        }

        // Func to Handle Book Transaction
        public bool AuthenticateTrans()
        {

            // Initialize return status 
            bool sts = true;
            // Get the current Date
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Try if the Date substring has been retreived properly
            try
            {
                // If functionality is Issue
                if (DC.Functionality == 0 || (DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.KOHARenewalPatch] == "Y"))
                {
                    if (!DC.sipVariantTypeSel.PatronEligible())
                        return false;
                    string id = DC.dAHolder[(int)DC.dAName.MeansOfComm].Contains("SIPSoul") ? DC.dpID.ToLower() : DC.dpID;
                    // Frame the Issue SIP protocol to send
                    DC.messSendData = "11Y" + DC.dAHolder[(int)DC.dAName.ReturnSIPNoBlock] + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                            + date.Substring(17, 2) + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                            + date.Substring(17, 2) + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|AA" + id + "|AB" + DC.ItemId + "|AC" + DC.dAHolder[(int)DC.dAName.SPass];
                }// If the functionality is return
                else if (DC.Functionality == 1)
                {
                    DC.sipVariantTypeSel.getBeforeFine();
                    // Frame the Return SIP protocol to send
                    DC.messSendData = "09" + DC.dAHolder[(int)DC.dAName.ReturnSIPNoBlock] + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                        + date.Substring(17, 2) + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                        + date.Substring(17, 2) + "AP" + DC.dAHolder[(int)DC.dAName.CurLoc] + "|AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|AB" + DC.ItemId + "|AC" + DC.dAHolder[(int)DC.dAName.SPass];
                }// else
                else if (DC.Functionality == 3)
                {
                    DC.messSendData = "29Y" + DC.dAHolder[(int)DC.dAName.RenewalSipNoBlock] + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                             + date.Substring(17, 2) + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                             + date.Substring(17, 2) + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|AA" + DC.dpID + "|AB" + DC.ItemId + "|AC" + DC.dAHolder[(int)DC.dAName.SPass];
                }// else
                else
                {
                    // Do Nothing
                }
                #region SendMsg
                // Try if the retrieved result from server is complete
                try
                {
                    // Send Msg
                    string result = soc.SendMsg();
                    // If the result is null
                    if ((result == null) || (result == "xxx"))
                    {
                        DC.serverConnect = false;
                        DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                        DC.ItemSts = false;
                        sts = false;
                    }
                    // If the received message is success
                    else if ((result.Substring(0, 3) == "121") || (result.Substring(0, 3) == "101") || (result.Substring(0, 3) == "301"))
                    {
                        if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPIIHS")
                        {
                            ItemInformation();
                        }
                        // Make the sts as True and Err as null
                        DC.ItemErr = null;
                        DC.ItemSts = true;
                        if (DC.Functionality == 1)
                        {
                            DC.sipVariantTypeSel.getFine(result);
                            CheckForHold(result);
                        }
                    }
                    // else
                    else if ((result.Substring(0, 3) == "120") || (result.Substring(0, 3) == "100") || (result.Substring(0, 3) == "300"))
                    {
                        // Make the sts as false and get the error message from result
                        DC.ItemErr = DC.GetResponse(result, "|AF");
                        //  DC.ItemErr = System.Text.Encoding.Default.GetString(System.Text.Encoding.Default.GetBytes(DC.ItemErr));
                        DC.ItemSts = false;
                        sts = false;
                    }
                    else
                    {
                        // Make the sts as false and get the error message from result
                        DC.serverConnect = false;
                        DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                        DC.ItemSts = false;
                        sts = false;
                    }
                    #region TableDataRetreive
                    // Try if Date substring is retreived properly
                    try
                    {
                        if (DC.Functionality != 1 && DC.dAHolder[(int)DC.dAName.MeansOfComm] != "SIPIIHS")
                        {
                            // Get the Item Due Date from result
                            string temp = DC.GetResponse(result, "|AH");
                            if ((temp != "") && (temp != null))
                                DC.ItemDueDate = DC.sipVariantTypeSel.parseDate(temp);
                            else
                                DC.ItemDueDate = null;
                        }
                        // Get the Book title and ID

                        string temp2 = (DC.GetResponse(result, "|AJ"));
                        if (temp2 == null)
                            DC.TitleId = "Item Title Not Found";
                        else
                            DC.TitleId = DC.LangTypeSel.Translated(temp2);
                        if (DC.TitleId.Contains("&#124;"))
                        {
                            DC.TitleId = DC.TitleId.Replace("&#124;", "|");
                        }
                        
                        //if (DC.dAHolder[(int)DC.dAName.RegionLang] == "T")
                        //{
                        //    byte[] temp3 = Encoding.Default.GetBytes(temp2);
                        //    string temp4 = Encoding.UTF8.GetString(temp3);

                        //    byte[] temp5 = Encoding.GetEncoding(57004).GetBytes(temp4);
                        //    DC.TitleId = Encoding.GetEncoding(57004).GetString(temp5);

                        //}
                        //else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "DK")
                        //{
                        //    MySqlL1 mySql = new MySqlL1();
                        //    if (mySql.initConnection())
                        //    {
                        //        if (mySql.MySqlFunction("select title from biblio where biblionumber in (select biblionumber from items where barcode = '" + DC.ItemId + "')", "SelectTitle"))
                        //        {
                        //            //DC.DetItemInfo[0] = DC.TitleId;
                        //        }
                        //        mySql.closeConnection();
                        //    }
                        //}
                        //else
                        //    DC.TitleId = temp2;
                        DC.ItemId = DC.GetResponse(result, "|AB");
                    }
                    // If Date not retreived properly
                    catch (Exception ex)
                    {
                        DC.serverConnect = false;
                        DC.errMsg = "EcoSi2009:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                        sts = false;
                    }
                    #endregion
                }
                // If result not retrieved properly
                catch (Exception ex)
                {
                    DC.serverConnect = false;
                    DC.errMsg = "EcoSi2010:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
                #endregion
            }
            // If date not retrieved properly
            catch (Exception ex)
            {
                DC.serverConnect = false;
                DC.errMsg = "EcoSi2011:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            // return the status
            return sts;
        }

        public bool PatronBaseRetrieve()
        {
            return (DC.sipVariantTypeSel.PatronBaseRetrieve());
        }

        //public bool PatronDetailsRetrieve(string result)
        //{
        //    bool sts = true;
        //    if ((DC.Functionality == 2) || (DC.Functionality == 3))
        //    {
        //        sts = DC.sipVariantTypeSel.PatronDetailsRetrieve(result);
        //    }
        //    return sts;
        //}

        public bool CheckForHold(string result)
        {
            try
            {
                if (result.Substring(5, 1) == "Y")
                {
                    DC.ItemErr = "Book on Hold. Please Hand Over to Staff";
                    DC.ItemSts = true;
                    DC.holdSts = true;
                }
                return true;
            }
            catch (Exception ex)
            {
                DC.errMsg = "EcoSi2017:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return false;
            }
        }

        // Function to get the Book Information
        public bool ItemInformation()
        {
            // Initialize sts as true,err as null
            bool sts = true;
            // Try if the Date substring has been retreived properly
            try
            {
                // Get the Current Date
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                // Frame 17 SIP Message Format
                DC.messSendData = "17" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                         + date.Substring(17, 2) + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AB" + DC.ItemId + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass];
                // Try if the result substring is retrieved properly
                try
                {
                    // Send Msg and retrieve data
                    string result = soc.SendMsg();
                  //  result = "1804020120250805    105009AB1562|AJαñòαñ╛αñªαñéαñ¼αñ░αÑÇ|AQ2CQR|BG2CQR|AH20250807    235900|AY2AZDF69";
                    // If result is null
                    if (result == null)
                    {
                        // Make sts false to indicate error in communication
                        sts = false;
                    }
                    else if (result.Substring(2, 2) == "01")
                    {
                        DC.TitleId = "Item Not Found";
                        DC.ItemDueDate = "-";
                    }
                    // else if success
                    else if (result.Substring(0, 2) == "18")
                    {
                        // Get the Books's complete Details
                        string temp = DC.GetResponse(result, "|AH");
                        if (temp == null && (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPUOK" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPNalsar" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPAgaKhan" || DC.dAHolder[(int)DC.dAName.MeansOfComm].Contains("SIPSoul")))
                            temp = DC.GetResponseEx(result, "AH");
                        if (temp == null)
                            DC.ItemDueDate = "-";
                        else
                            DC.ItemDueDate = (temp == null ? "-" : DC.sipVariantTypeSel.parseDate(temp));
                        string temp2 = (DC.GetResponse(result, "|AJ"));
                        if (temp2 == null)
                        {
                            DC.TitleId = "Item Title Not Found";
                        }
                        else
                        {
                            DC.TitleId = DC.LangTypeSel.Translated(temp2);
                            if (DC.TitleId.Contains("&#124;"))
                            {
                                DC.TitleId = DC.TitleId.Replace("&#124;", "|");
                            }
                        }
                        }

                    // else
                    else
                    {
                        DC.errMsg = "ECoSi2012:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        // Make the sts as false
                        sts = false;
                    }
                }
                // Catch 
                catch (Exception ex)
                {
                    // Make sts false
                    DC.errMsg = "ECoSi2013:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
            }
            // If date substring retreival failed
            catch (Exception ex)
            {
                //Make sts false
                DC.errMsg = "ECoSi2014:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            return sts;
        }
        // Function to get the Book Information
        public bool DetailedItemInformation()
        {
            // Initialize sts as true,err as null
            bool sts = true;
            // Try if the Date substring has been retreived properly
            try
            {
                // Get the Current Date
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                // Frame 17 SIP Message Format
                DC.messSendData = "17" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                         + date.Substring(17, 2) + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AB" + DC.ItemId + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass];
                // Try if the result substring is retrieved properly
                try
                {
                    // Send Msg and retrieve data
                    string result = soc.SendMsg();
                    // If result is null
                    if (result == null)
                    {
                        // Make sts false to indicate error in communication
                        sts = false;
                    }
                    // else if success
                    else if (result.Substring(0, 2) == "18")
                    {
                        sts = DC.sipVariantTypeSel.DetailedItemInformation(result);
                    }
                    // else
                    else
                    {
                        DC.errMsg = "ECoSi201A:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        sts = false;
                    }
                }
                // Catch 
                catch (Exception ex)
                {
                    DC.errMsg = "ECoSi201B:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
            }
            // If date substring retreival failed
            catch (Exception ex)
            {
                DC.errMsg = "ECoSi201C:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            return sts;
        }

        public void ClosingComm()
        {
            //Release Socket
            soc.ReleaseSocket();
        }

        public bool getLibAccIssue(string itemId)
        {
            if ((itemId != null) && (itemId != ""))
            {
                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPAgaKhan")
                {
                    DC.ItemId = itemId;
                    if (ItemInformation())
                    {
                        if (DC.ItemDueDate != "-" && new DateTime(int.Parse("20" + DC.ItemDueDate.Substring(6, 2)), int.Parse(DC.ItemDueDate.Substring(3, 2)), int.Parse(DC.ItemDueDate.Substring(0, 2)), 23, 59, 59).Subtract(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59)).CompareTo(TimeSpan.Zero) < 0)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "Book overdue";
                        }
                    }
                }
                //old
                //else
                //{
                //    // DC.VisibleItemInfo[cnt2] = true;
                //    // Copy the Book ID to the respective variables for Getting Item info and Table dp
                //    DC.ItemId = itemId;
                //    // If book details has been retrieved properly
                //    if (ItemInformation())
                //        DC.sipVariantTypeSel.getLibAccIssue(itemId);
                //}

                //new
                else
                {
                    // DC.VisibleItemInfo[cnt2] = true;
                    // Copy the Book ID to the respective variables for Getting Item info and Table dp
                    DC.ItemId = itemId;
                    if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha")
                    {
                        // If book details has been retrieved properly
                        if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y")
                        {
                            if (DC.Functionality == 2)
                            {
                                DC.sipVariantTypeSel.getAmountFine();
                                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha")
                                {
                                    DC.ItemErr = DC.BookFine;//"Book overdue";
                                }
                                else
                                {
                                    DC.ItemErr = "Book overdue";
                                }
                                //   
                            }
                        }
                        //else
                        //{
                        //    if (ItemInformation())
                        //        DC.sipVariantTypeSel.getLibAccIssue(itemId);
                        //}
                        if (ItemInformation())
                            DC.sipVariantTypeSel.getLibAccIssue(itemId);
                    }
                    // if sip no need to excute this
                    //if (DC.Functionality == 2)
                    //{
                    //    DC.sipVariantTypeSel.getAmountFine();
                    //    if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha")
                    //    {
                    //        DC.ItemErr = DC.BookFine;//"Book overdue";
                    //    }
                    //    else
                    //    {
                    //        DC.ItemErr = "Book overdue";
                    //    }
                    //    //   
                    //}
                    else
                    {
                        if (ItemInformation())
                            DC.sipVariantTypeSel.getLibAccIssue(itemId);
                    }
                }
                return true;
            }
            return false;
        }

        public bool getLibAccOverdue(string itemId)
        {
            if ((itemId != "") && (itemId != null))
            {
                // To check if the book is in issued Details
                return (DC.sipVariantTypeSel.getLibOverdue(itemId));
            }
            return false;
        }

        public bool PatronDetailRetreive()
        {
            return true;
        }

        // Funtion to pay the fines
        public bool FinePayment(string feeTypeInt,string fineAmt, string cardumber, string bookid, string loginname)
        {
            // Initialize return status 
            bool sts = true;
            // Get the current Date
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Try if the Date substring has been retreived properly
            try
            {
                // Frame the Pay Fines SIP Protocol Message format
                DC.messSendData = "37" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                        + date.Substring(17, 2) + feeTypeInt + "00INR" + "BV" + fineAmt + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|AA" + cardumber + "|AC" + DC.dAHolder[(int)DC.dAName.SPass];
                #region SendMsg
                // Try if the retrieved result from server is complete
                try
                {
                    // Send Msg
                    string result = soc.SendMsg();
                   // DC.PatronFineAmt = null;
                    // If the result is null
                    if (result == null)
                    {
                        sts = false;
                    }
                    // If the received message is success
                    else if ((result.Substring(0, 3) == "38Y"))
                    {
                        // Get the Fine Amount
                        sts = true;
                    }
                    else
                    {
                        DC.ItemErr = DC.GetResponse(result, "|AF");
                        // Make sts false and get the fine amount
                        sts = false;
                    }
                }
                // If result not retrieved properly
                catch (Exception ex)
                {
                    // Make Status false
                    DC.errMsg = "E020: Internal Error 2";
                    DC.ErrorLogFile(DC.ERRFILELOC,DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
                #endregion
            }
            // If date not retrieved properly
            catch (Exception ex)
            {
                // Make status false
                DC.errMsg = "E021: Internal Error 1";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            // return the status
            return sts;
        }

        public bool connectRoutine()
        {
            // Connect socket
            bool sts = soc.ConnectSocket();
            // If the sts is true
            if (sts == true)
            {
                if ((DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIP1" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SipNewGen") || (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPUOK") || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPNalsar")
                {
                    sts = true;
                }
                else
                {
                    if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPIIHS")
                    {
                        int attempts = 0;
                        bool iterate = true;
                        string temp = DC.dAHolder[(int)DC.dAName.SIPChkSum];
                        DC.dAHolder[(int)DC.dAName.SIPChkSum] = "DN";
                        DC.messSendData = DC.dAHolder[(int)DC.dAName.SUN];
                        // Send Msg and get the result
                        string result = soc.SendMsg();
                        while (iterate == true && attempts < 10)
                        {
                            if (result.Contains("login"))
                            {
                                DC.messSendData = DC.dAHolder[(int)DC.dAName.SPass];
                                result = soc.SendMsg();
                            }
                            else if(result.Contains("password"))
                            {
                                DC.dAHolder[(int)DC.dAName.SIPChkSum] = temp.Substring(0,1) + "N";
                                DC.messSendData = "9300CN" + DC.dAHolder[(int)DC.dAName.SUN] + "|CO" + DC.dAHolder[(int)DC.dAName.SPass] + "|CP" + DC.dAHolder[(int)DC.dAName.SInsID];
                                result = soc.SendMsg();
                            }
                            else if (result.Contains("Login OK") || attempts > 10)
                            {
                                iterate = false;
                            }
                            attempts++;
                        }
                        DC.dAHolder[(int)DC.dAName.SIPChkSum] = temp;
                        if (attempts > 10)
                        {
                            soc.ReleaseSocket();
                            return false;
                        }
                    }
                    // Send the HandShake Message 93 with IP, UN, Pass and InsId
                    DC.messSendData = "9300CN" + DC.dAHolder[(int)DC.dAName.SUN] + "|CO" + DC.dAHolder[(int)DC.dAName.SPass] + "|CP" + DC.dAHolder[(int)DC.dAName.SInsID];
                    // Try if the result substring is retreived properly
                    try
                    {
                        // Send Msg and get the result
                        string result = soc.SendMsg();
                        if (result == null)
                        {
                            // return the sts as false to show communication error
                            sts = false;
                        }
                        // If the obtainer result is not success
                        else if (result.Substring(0, 3) != "941")
                        {
                            // Display the Error message and make the sts as false
                            DC.errMsg = "Server Connection Problem";
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSi2001: " + DC.errMsg);
                            sts = false;
                        }
                        //else
                        else
                        {
                            //sts = false;
                            //Do Nothing
                        }

                    }
                    // Catch if substring not retreived properly
                    catch (Exception ex)
                    {
                        // Make sts false and set the err msg
                        DC.errMsg = "Server Connection Problem";
                        DC.ErrorLogFile(DC.ERRFILELOC, "ECoSi2001:" + DC.errMsg + " - " + ex.ToString());
                        sts = false;
                    }
                }
            }
            if (sts == false)
            {
                soc.ReleaseSocket();
            }
            // return sts
            return sts;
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
