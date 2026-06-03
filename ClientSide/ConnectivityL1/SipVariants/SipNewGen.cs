using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class SipNewGen : SIPMain,InterSIPVariants   
    {
        SipL1 soc = new SipL1();

        public override bool recChkSum(string data)
        {
            return true;
        }
        public virtual void getAmountFine()
        {
        }

        public virtual void getOtherBookFine()
        {
        }
        public override bool PatronDetailsRetrieve(string result)
        {                 
            // Make number of tags to 0
            DC.noOfTags = 0;
          
            DC.IssueBookDetails = DC.GetAllResponse(result, "|AU");            
            DC.OverdueBookDetails = DC.GetAllResponse(result, "|AT");  
            DC.HoldBookDetails = DC.GetAllResponse(result, "|AS");
            return true;
        }


        public override bool PatronBaseRetrieve()
        {

            // Initialize sts as true,err as null
            bool sts = true;

            // Try if the Date substring has been retreived properly
            try
            {
                DC.otherDetails = new string[2];
                // Get the Current Date
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                // Frame 63 SIP Message Format
                DC.messSendData = "63001" + date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + "    " + date.Substring(11, 2) + date.Substring(14, 2)
                         + date.Substring(17, 2) + "  Y       " + "AO" + DC.dAHolder[(int)DC.dAName.SInsID] + "|" + "AA" + DC.dpID + "|" + "AC" + DC.dAHolder[(int)DC.dAName.SPass] + DC.pinNo + "|BP1|BQ999";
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
                    else if (result.Substring(0, 2) == "64")
                    {

                        // If the patron is not valid
                        if ((result.Substring(2, 6)) != "Active")
                            
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + result.Substring(2, 6));
                            // Make sts false
                            DC.errMsg = "ErrCode 002: \r " + DC.dpLang[(int)dpH.dpE.dpErrNtValPatn] + "\r" + DC.dpID;
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                            sts = false;
                        }  
                      
                        // If no issues with student
                        else
                        {
                            string[] parts = result.Split('|');
                            //// Make patron login true
                            DC.patronLogin = true;
                            // Retreive the user name 
                            DC.userName = DC.GetResponse(result, "|AE");
                            int chargedItemCnt = 0;

                            //included for malla reddy sip1
                            if (int.TryParse(parts[5], out chargedItemCnt))
                            {
                                DC.chargedItemCnt = chargedItemCnt;
                            }
                            DC.chargedItemCnt = chargedItemCnt;
                            DC.MaxLimit = DC.GetResponse(result, "|CB");
                            DC.MaxLimit = DC.MaxLimit == null ? "-" : DC.MaxLimit;
                            DC.PatronFineAmt = DC.GetResponse(result, "|BV");
                            getPhoto();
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
    }
}
