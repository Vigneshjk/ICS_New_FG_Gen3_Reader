using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace _2CQR
{
    public class _2CQRSms : InterSMS
    {
        public void sendSms()
        {
            try
            {
                if (DC.PrintId == "")
                {
                }
                else
                {
                    string temp = "";
                    if (DC.Functionality == 0)
                        temp = System.IO.File.ReadAllText(DC.SMSFOLLOC + "\\checkout.txt", Encoding.Default);
                    else if (DC.Functionality == 1)
                        temp = System.IO.File.ReadAllText(DC.SMSFOLLOC + "\\checkin.txt", Encoding.Default);
                    else
                        return;
                    temp = temp.Replace("<<Date>>", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                    temp = temp.Replace("<<Name>>", DC.userName);
                    temp = temp.Replace("<<ID>>", DC.dpID);
                    temp = temp.Replace("<<Book No>>", DC.PrintId.Remove(DC.PrintId.Length - 1, 1));
                    temp = temp.Replace("<<Due Date>>", DC.PrintFine.Split(',')[0]);
                    string mainLink = DC.dAHolder[(int)DC.dAName.DefaultSMSLink];
                    mainLink = mainLink.Replace("<<phno>>", DC.mobileNo);
                    mainLink = mainLink.Replace("<<test>>", temp);
                    if (DC.mobileNo != "")
                        SMSFunc(mainLink);
                    else
                        DC.ErrorLogFile(DC.ERRFILELOC, "SMS not sent. No valid phone number - " + DC.dpID);
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "E2CSM1001" + e.ToString());
            }
        }

        public string SMSFunc(string link)
        {
            try
            {
                WebClient client = new WebClient();
                //  DC.ErrorLogFile(DC.ERRFILELOC, link);
                client.DownloadString(link);
                return link;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESMS001:" + ex.ToString());
                return "Error ";
            }
        }

        public string sendSmsFunc(string fineamount,string outdue)
        {
            return "TRUE";
        }
    }
}