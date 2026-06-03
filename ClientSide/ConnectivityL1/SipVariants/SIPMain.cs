using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class SIPMain : InterSIPVariants
    {
        SipL1 soc = new SipL1();
        public virtual int getSeq()
        {
            DC.seqNo = DC.seqNo == 9 ? 0 : ++DC.seqNo;
            return DC.seqNo;
        }

        public virtual bool recChkSum(string data)
        {
            if (DC.dAHolder[(int)DC.dAName.SIPChkSum].Substring(1,1) == "Y")
            {
                try
                {
                    char[] checkChar;
                    long tempCheckChar = 0;
                    ushort tempCheckSum = 0;
                    checkChar = data.Substring(0, data.Length - 6).ToCharArray();
                    // checkChar = data.toCharArray();
                    for (int cnt = 0; cnt < checkChar.Length; cnt++)
                    {
                        tempCheckChar += (checkChar[cnt]);
                    }
                    long temp = (long)Convert.ToUInt64(data.Substring(data.Length - 6, 4), 16);
                    tempCheckSum = (ushort)(tempCheckChar + temp);
                    if (data.Substring(0, 3) == "941")
                    {
                        return true;
                    }
                    else if (tempCheckSum != 0 && DC.dAHolder[(int)DC.dAName.LoginCheck] == "N" && (DC.GetResponse(data, "|AY").Substring(0, 1) == DC.seqNo.ToString()))
                    {                     
                        return true;
                    }
                    return ((tempCheckSum == 0) && ((DC.GetResponse(data, "|AY").Substring(0, 1)) == DC.seqNo.ToString()));
                }
                catch (Exception e)
                {
                    DC.errMsg = "EcoSi1007:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                    return false;
                }
            }
            return true;
        }

        public virtual bool PatronBaseRetrieve()
        {

            // Initialize sts as true,err as null
            bool sts = true;
            string err = null;

            // Try if the Date substring has been retreived properly
            try
            {
                DC.otherDetails = new string[2];
                DC.sipVariantTypeSel.getCrtNo();

                DC.sipVariantTypeSel.getDetails();
                // Get the Current Date
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                // Frame 63 SIP Message Format patron base
                DC.ErrorLogFile(DC.ERRFILELOC, "patron:63 ");

                // Frame 63 SIP Message Format
                //DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                //           + date.Substring(17, 2) + "  Y       " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";
                DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                             + date.Substring(17, 2) + "  Y       " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";

                //// Try if the result substring is retrieved properly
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
                    else if (result.Substring(0, 2) == "64")
                    {

                        // For iterating the loop
                        int cnt = 0;
                        // Check if the patron is blocked
                        for (cnt = 2; cnt < 16; cnt++)
                        {
                            if ((result.Substring(cnt, 1) != " ") && (DC.dAHolder[(int)DC.dAName.FineBlockIssue] == "Y"))
                            {
                                err += DC.patronStatus[cnt - 2] + "      ";
                                sts = false;
                            }
                        }
                        // If the patron is not valid
                        if (DC.GetResponse(result, "|BL") == "N")
                        {
                            // Make sts false
                            DC.errMsg = "ErrCode 002: \r " + DC.dpLang[(int)dpH.dpE.dpErrNtValPatn] + "\r" + DC.dpID;
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                            sts = false;
                        }
                        // If the pin is not matching
                        else if ((DC.dAHolder[(int)DC.dAName.PinRequire] == "Y") && DC.GetResponse(result, "|CQ") == "N")
                        {
                            // Make sts false
                            DC.errMsg = "ErrCode 003: \r Login credentials \r Failed";
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                            sts = false;
                        }
                        // If patron blocked
                        else if ((sts == false) && (DC.Functionality == 0))
                        {
                            // Set patron Login true
                            DC.patronLogin = true;
                            // Get the error message on why the pataron is blocked
                            DC.errMsg = DC.GetResponse(result, "|AF");
                            int index = DC.errMsg.IndexOf("Greetings From KOHA") + 21;
                            try
                            {
                                DC.errMsg = "ErrCode 004: \r" + DC.errMsg.Substring(index) + "\r";
                            }
                            catch
                            {
                                DC.errMsg = null;
                            }
                            // If no message, then put the reasons on why the patron is blocked manually
                            if (DC.errMsg == null)
                            {
                                DC.errMsg += err + "\r";
                            }
                            // else
                            else
                            {
                                DC.errMsg += "All Priviledges \r denied";
                            }
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        }
                        // If no issues with student
                        else
                        {
                            //DC.ErrorLogFile(DC.ERRFILELOC, "result" + "-" + result);
                            //DC.ErrorLogFile(DC.ERRFILELOC, "result 45" + "-" + result.Substring(45, 4));

                            //// Make patron login true
                            DC.patronLogin = true;
                            // Retreive the user name 
                            DC.userName = DC.GetResponse(result, "|AE");
                            if (DC.userName == null)
                                DC.userName = "User Name Not Found";
                            else
                                DC.userName = DC.LangTypeSel.TranslatedPatronname(DC.userName);
                            int chargedItemCnt = 0;

                            //included for malla reddy 

                            if (!int.TryParse(result.Substring(45, 4), out chargedItemCnt))
                            {
                                chargedItemCnt = 0;                                 
                            }
                            DC.chargedItemCnt = chargedItemCnt;
                            DC.MaxLimit = DC.GetResponse(result, "|CB");
                            DC.MaxLimit = DC.MaxLimit == null ? "-" : DC.MaxLimit;
                            DC.PatronFineAmt = DC.GetResponse(result, "|BV");
                            DC.sipVariantTypeSel.getPhoto();
                            sts = PatronDetailsRetrieve(result);
                        }
                    }
                    // If 63 is not success
                    else
                    {
                        // Make sts false
                        DC.errMsg = "EcoSi2005:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        sts = false;
                    }
                }
                // Catch if not retrieved properly 
                catch (Exception ex)
                {
                    // Make sts false;
                    DC.errMsg = "EcoSi2015:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
            }
            // Catch if not retrieved properly 
            catch (Exception ex)
            {
                //Make sts false
                DC.errMsg = "EcoSi2016:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            //return sts
            return sts;
        }



        public virtual bool PatronDetailsRetrieve(string result)
        {
            SipL1 soc = new SipL1();
            bool sts = true; 
            if ((DC.Functionality == 2) || (DC.Functionality == 3))
            {
               // sts = DC.sipVariantTypeSel.PatronDetailsRetrieve(result);
                sts = false;
                // Make number of tags to 0
                DC.noOfTags = 0;
                // Get the Books that are issued
                DC.IssueBookDetails = DC.GetAllResponse(result, "|AU");
                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPUOK" || DC.dAHolder[(int)DC.dAName.MeansOfComm].Contains("SIPSoul") || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPNalsar" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPAgaKhan")
                {
                    DC.OverdueBookDetails = null;
                    return true;
                }
                // Get the Current Date
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                // Frame 63 SIP Message Format for getting Overdue Items patron retrieve
                //DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                //                 + date.Substring(17, 2) + " Y         " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";
                  DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                                   + date.Substring(17, 2) + " Y        " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";

                // Try if the result substring is retrieved properly
                try
                {
                    // Send Msg and retrieve data
                    result = soc.SendMsg();
                    // If result is null
                    if (result == null)
                    {
                        // Make sts false to indicate error in communication
                        sts = false;
                    }
                    // else if success
                    else if (result.Substring(0, 2) == "64")
                    {
                        // Patron Login True
                        DC.patronLogin = true;

                        // Get the Book id of all the Overdue Books
                        DC.OverdueBookDetails = DC.GetAllResponse(result, "|AT");
                        sts = true;

                    }
                    // else
                    else
                    {
                        // Make sts false
                        DC.errMsg = "Errcode 011: \r Patron Details Retrieval Failed";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        sts = false;
                    }
                }
                catch (Exception ex)
                {
                    // Make sts false
                    DC.errMsg = "Errcode 012: \r Internal Sending Failed";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                    sts = false;
                }
            }
            return sts;
            
            //if ((DC.Functionality == 2) || (DC.Functionality == 3))
            //{
            //   
            //}
            //return sts;
        }

        private bool patronData(string result)
        {
            SipL1 soc = new SipL1();
            bool sts = false;
            // Make number of tags to 0
            DC.noOfTags = 0;
            // Get the Books that are issued
            DC.IssueBookDetails = DC.GetAllResponse(result, "|AU");
            //  if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPUOK" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPSoul" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPNalsar")
            if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPUOK" || DC.dAHolder[(int)DC.dAName.MeansOfComm].Contains("SIPSoul") || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPNalsar" || DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPAgaKhan")

            {
                DC.OverdueBookDetails = null;
                return true;
            }
            // Get the Current Date
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Frame 63 SIP Message Format for getting Overdue Items
            DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                                 + date.Substring(17, 2) + " Y         " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";
            // Try if the result substring is retrieved properly
            try
            {
                // Send Msg and retrieve data
                result = soc.SendMsg();
                // If result is null
                if (result == null)
                {
                    // Make sts false to indicate error in communication
                    sts = false;
                }
                // else if success
                else if (result.Substring(0, 2) == "64")
                {
                    // Patron Login True
                    DC.patronLogin = true;

                    // Get the Book id of all the Overdue Books
                    DC.OverdueBookDetails = DC.GetAllResponse(result, "|AT");
                    sts = true;

                }
                // else
                else
                {
                    // Make sts false
                    DC.errMsg = "Errcode 011: \r Patron Details Retrieval Failed";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                    sts = false;
                }
            }
            catch (Exception ex)
            {
                // Make sts false
                DC.errMsg = "Errcode 012: \r Internal Sending Failed";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                sts = false;
            }
            return sts;
        }

        public virtual void getLibAccIssue(string itemId)
        {
           if (DC.OverdueBookDetails != null)
            {
                for (int cntdup = 0; cntdup < DC.OverdueBookDetails.Length; cntdup++)
                {
                    if (DC.OverdueBookDetails[cntdup] != null)
                    {
                        if (itemId == DC.OverdueBookDetails[cntdup])
                        {
                            DC.ItemSts = false;
                            if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y" && DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha")
                            {
                                DC.ItemErr = DC.BookFine;//DC.dpLang[(int)dpH.dpE.dpErrBkODu];
                            }
                            else
                            {
                                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrBkODu];
                            }
                            break;
                        }
                    }
                }
           }
        }

        public virtual bool getLibOverdue(string itemId)
        {
            bool dupPresent = false;
            // Iterate the loop to find the Duplicate if any.
            for (int cntdup = 0; cntdup < DC.IssueBookDetails.Length; cntdup++)
            {
                if (itemId == DC.IssueBookDetails[cntdup])
                {
                    dupPresent = true;
                    break;
                }
            }
            // If entry not present
            if (dupPresent == false)
            {
                // Then get the Book id and information from the Database 
                DC.ItemId = itemId;
                DC.connTypeSel.ItemInformation();
                DC.ItemSts = false;
                if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "Y" && DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPKoha")
                {
                    DC.ItemErr = DC.BookFine;//DC.dpLang[(int)dpH.dpE.dpErrBkODu];

                }
                else
                {
                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrBkODu];
                }

                return true;
            }
            return false;
        }

        public virtual string parseDate(string temp)
        {
            try
            {
                if (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPAgaKhan")
                {
                    string[] date = temp.Split(',')[0].Split('/');
                    return date[0].PadLeft(2, '0') + "/" + date[1].PadLeft(2, '0') + "/" + date[2].Substring(2, 2);
                }
                return (temp.Substring(6, 2) + "/" + temp.Substring(4, 2) + "/" + temp.Substring(0, 4));

                //FOR IIT PALAKKAD
                //return (temp.Substring(6, 2) + "/" + temp.Substring(4, 2) + "/" + temp.Substring(0, 4));

                //for pulla reddy
                //04-07-2025  20/7-/-0  0,2 

                // return (temp.Substring(6, 2) + "/" + temp.Substring(4, 2) + "/" + temp.Substring(2, 2));
                //  string dateValue = temp.Substring(0, 2) + "/" + temp.Substring(3, 2) + "/" + temp.Substring(6, 4);
                //   DC.ErrorLogFile(DC.ERRFILELOC, "date" + dateValue);

                //   return dateValue;
                //  return (temp.Substring(0, 2) + "/" + temp.Substring(3, 2) + "/" + temp.Substring(6, 4));
            }
            catch
            {
                return "-";
            }
        }


        public virtual void getFine(string result)
        {
            try
            {
                string tempId = DC.GetResponse(result, "|AA");
                //DC.tempIDStoreDB[0] = tempId;
                //bool tempsts = false;
                //for (int cnter = 0; cnter < DC.tempIdStore.Length; cnter++)
                //{
                //    if (tempId == DC.tempIdStore[cnter])
                //    {
                //        tempsts = true;
                //        break;
                //    }
                //}
                //if (tempsts == false)
                //{
                    DC.dpID = tempId;
                    //  DC.connTypeSel.PatronBaseRetrieve();
                    PatronBaseRetrieve();
                    DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + DC.PatronFineAmt;
                //}
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "E0001SI001" + e.ToString());
                DC.ItemDueDate = "Err";
                DC.dpID = "Err";
            }
        }

        public virtual void getBeforeFine()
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

        public virtual bool PatronEligible()
        {
            return true;
        }

        public virtual void getCrtNo()
        {

        }

        public virtual void getDetails()
        {

        }

        public virtual void getPhoto()
        {

        }

        public virtual bool DetailedItemInformation(string result)
        {
            // Initialize sts as true,err as null
            bool sts = true;
            try
            {
                // Get the Books's complete Details
                string temp = DC.GetResponse(result, "|AH");
                string temp2 = DC.GetResponse(result, "|AJ");
                if (string.IsNullOrEmpty(temp2))
                    temp2 = "Item Not Found";
                else
                    temp2 = DC.LangTypeSel.Translated(temp2);


                //if (DC.dAHolder[(int)DC.dAName.RegionLang] == "T")
                //{
                //    byte[] temp3 = Encoding.Default.GetBytes(temp2);
                //    string temp4 = Encoding.UTF8.GetString(temp3);
                //    byte[] temp5 = Encoding.GetEncoding(57004).GetBytes(temp4);
                //    temp2 = Encoding.GetEncoding(57004).GetString(temp5);
                //}
                //else if (DC.dAHolder[(int)DC.dAName.RegionLang] == "DK")
                //{
                //    MySqlL1 mySql = new MySqlL1();
                //    if (mySql.initConnection())
                //    {
                //        if (mySql.MySqlFunction("select title from biblio where biblionumber in (select biblionumber from items where barcode = '" + DC.ItemId + "')", "SelectTitle"))
                //        {
                //            temp2 = DC.TitleId;
                //        }
                //        mySql.closeConnection();
                //    }
                //}
                //else
                //{
                //}
                string[] OrderArray = DC.dAHolder[(int)DC.dAName.LabelDefaultModRen].Split(';');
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
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = temp2;
                    }
                    else if ((OrderArrayIndexes[j] == "1"))
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = DC.circulationSts[Convert.ToInt32(result.Substring(2, 2))];
                    }
                    else if ((OrderArrayIndexes[j] == "2"))
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = temp == null ? "-" : temp.Substring(6, 2) + "/" + temp.Substring(4, 2) + "/" + temp.Substring(0, 4);
                    }
                    else if ((OrderArrayIndexes[j] == "3"))
                    {
                        detItemInfoList[int.Parse(OrderArrayIndexes[j])] = (DC.GetResponse(result, "|BV") == null ? "-" : DC.GetResponse(result, "|BV"));

                    }
                    else if ((OrderArrayIndexes[j] == "4"))
                    {
                        detItemInfoList[4] = DC.feeType[Convert.ToInt32(result.Substring(6, 2))];

                    }
                    else if ((OrderArrayIndexes[j] == "5"))
                    {
                        detItemInfoList[5] = DC.mediaType[Convert.ToInt32(DC.GetResponse(result, "|CK"))];

                    }
                    else if ((OrderArrayIndexes[j] == "6"))
                    {
                        detItemInfoList[6] = DC.GetResponse(result, "|BG");//book owner

                    }
                    else if ((OrderArrayIndexes[j] == "7"))
                    {
                        detItemInfoList[7] = DC.GetResponse(result, "|AP") == null ? "-" : DC.GetResponse(result, "|AP");//current location            

                    }
                    else if ((OrderArrayIndexes[j] == "8"))
                    {
                        detItemInfoList[8] = DC.GetResponse(result, "|AQ");//permanent location     

                    }
                    else if ((OrderArrayIndexes[j] == "9"))
                    {
                        detItemInfoList[9] = "";

                    }
                }
                DC.DetItemInfo = detItemInfoList.ToArray();

            }
            // Catch 
            catch (Exception ex)
            {
                DC.errMsg = "ECoSi201B:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            return sts;
        }
        public bool UpdateManualDueDate(string patronID, string AccNo, string DueDate)
        {
            return false;
        }
    }

}
