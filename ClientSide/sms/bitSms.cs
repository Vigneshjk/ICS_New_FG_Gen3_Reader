using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Threading.Tasks;
using System.Net.Http;



namespace _2CQR
{
    public class bitSms : InterSMS
    {
        // To send SMS
        public void sendSms()
        {
            int bookCnt = 0;
            // For iterating the loop
            bool sts = false;
            MySqlL1 sql = new MySqlL1();
            if (DC.stringAccNo != null)
            {
                bookCnt = DC.stringAccNo.Split(',').Length - 1;
                try
                {
                    DC.mobileNo = null;
                    if (DC.dAHolder[(int)DC.dAName.TableSelection] == "0")
                        sts = sql.MySqlFunction("SELECT mobile_no FROM lib_combined_users WHERE uid ='" + DC.dpID + "'", "SelectMob");
                    else if (DC.dAHolder[(int)DC.dAName.TableSelection] == "1")
                        sts = sql.MySqlFunction("SELECT mobile_no FROM lib_combined_users WHERE id ='" + DC.dpID + "'", "SelectMob");
                    else if (DC.dAHolder[(int)DC.dAName.TableSelection] == "2")
                        sts = sql.MySqlFunction("SELECT mobile_no FROM lib_combined_users WHERE uid ='" + DC.dpID + "' OR id ='" + DC.dpID + "'", "SelectMob");
                    else
                    {

                    }
                    if ((DC.mobileNo != null) && (sts) && ((DC.mobileNo != "")))
                    {
                        string temp = null;
                        if (DC.userType != 1)
                            temp = "Dear Faculty,You have borrowed " + bookCnt + " Nos of books bearing Acc.No " + DC.stringAccNo.Substring(0, DC.stringAccNo.Length - 1) + " on " + DateTime.Now.ToString("dd-MM-yy");
                        else
                            temp = "Dear Student,You have borrowed " + bookCnt + " Nos of books bearing Acc.Nos " + DC.stringAccNo.Substring(0, DC.stringAccNo.Length - 1) + " on " + DateTime.Now.ToString("dd-MM-yy");
                        //     HttpWebRequest request = null;
                        //     request = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.DefaultSMSLink] + DC.mobileNo + "&dcs=0&msgtxt=" + temp + "&state=4");
                        //     using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                        //     {

                        //     }
                        if (DC.dAHolder[(int)DC.dAName.UpdateSMS] == "1")
                        {
                            DateTime time = DateTime.Now;
                            if (!((sql.MySqlFunction("INSERT INTO sms_send (mobile_no,message,valid_till,TYPE,STATUS,inserted_by,inserted_date,updateed_date) VALUES ('" + DC.mobileNo + "','" + temp + "','" + time.AddDays(1).ToString("yyyy-MM-dd") + "',1,0,'" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "')", "Insert")) && (DC.Sqlsts == true)))
                            {
                                // DC.errMsg = "Update SMS Failed";
                                DC.ErrorLogFile(DC.ERRFILELOC,DC.errMsg);
                                DC.OpenErrorForm();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    DC.errMsg = "Exception occured while sending SMS";
                    DC.ErrorLogFile(DC.ERRFILELOC,DC.errMsg + ex.ToString());
                    DC.OpenErrorForm();
                }
            }
        }
        ////// To send SMS
        public string sendSmsFunc(string fineamount,string outdue)
        {
            bool sts = false;
            MySqlL1 sql = new MySqlL1();
            sql.initConnection();
            try
            {
                DC.mobileNo = null;
                if (DC.dAHolder[(int)DC.dAName.TableSelection] == "0")
                    sts = sql.MySqlFunction("SELECT phone FROM borrowers WHERE cardnumber ='" + DC.dpID + "'", "SelectMob");

                try
                {

                    if ((DC.mobileNo != null) && (sts) && ((DC.mobileNo != "")))
                    {
                        string format = System.IO.File.ReadAllText(@"C:\2CQR\ICS\Sms\PaymentSmsFormat.txt");
                        format = format.Replace("<<Name>>", DC.userName);
                        format = format.Replace("<<ID>>", DC.dpID);
                        format = format.Replace("<<Fee>>", fineamount);
                        format = format.Replace("<<Date>>", DateTime.Now.ToString("dd-MM-yyyy"));
                        format = format.Replace("<<Outdue>>", outdue);

                        string mainLink = DC.dAHolder[(int)DC.dAName.DefaultSMSLink];
                        mainLink = mainLink.Replace("<<phno>>", DC.mobileNo);
                        mainLink = mainLink.Replace("<<test>>", format);
                        string statusLink = DC.dAHolder[(int)DC.dAName.StatusLink];
                        statusLink = statusLink.Replace("<<Date>>", DateTime.Now.ToString("yyyyMMdd"));
                        statusLink = statusLink.Replace("<<phno>>", DC.mobileNo);
                        if (mainLink != null)
                        {
                           // SMSFunc(mainLink);
                           SMSFunc(mainLink, statusLink);
                            return "true"; ;
                        }
                        else
                        {
                            return "false";
                        }
                    }
                    //else
                    //  DC.ErrorLogFile(DC.ERRFILELOC, "SMS not sent. No valid phone number - " + memberid);
                }
                catch (Exception e)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
                }
                //if (DC.dAHolder[(int)DC.dAName.UpdateSMS] == "1")
                //{
                //    DateTime time = DateTime.Now;
                //    if (!((sql.MySqlFunction("INSERT INTO sms_send (mobile_no,message,valid_till,TYPE,STATUS,inserted_by,inserted_date,updateed_date) VALUES ('" + DC.mobileNo + "','" + temp + "','" + time.AddDays(1).ToString("yyyy-MM-dd") + "',1,0,'" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "')", "Insert")) && (DC.Sqlsts == true)))
                //    {
                //        // DC.errMsg = "Update SMS Failed";
                //        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                //        DC.OpenErrorForm();
                //    }
                //}

                sql.closeConnection();
            }

            catch (Exception ex)
            {
                DC.errMsg = "Exception occured while sending SMS";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                DC.OpenErrorForm();
            }
            return "true";
        }


        public string SMSFunc(string link, string statusLink)
        {
            bool isSuccess = false;

            try
            {
                Task.Run(async () =>
                {
                    using (HttpClient client = new HttpClient())
                    {
                        
                        string response1 = await client.GetStringAsync(link);

                        string response2 = statusLink.Replace("<<broadcasstid>>", response1);
                        string statusLinkResult = await client.GetStringAsync(response2);

                        if (statusLinkResult == "delivered" || statusLinkResult == "Submitted to SMSC")
                        {
                            isSuccess = true; // Set the flag to true for success
                        }
                        else
                        {
                            isSuccess = false; // Set the flag to false for failure
                        }
                    }
                }).Wait(); // Wait for the Task to complete
                if (isSuccess)
                    return link;
                else
                    return "Error ";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ESM00001:" + ex.ToString());
                return "Pending";
            }
        }
    }
    }
//}

