using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Demo : InterConnectivity
    {
        public bool ServerConnection()
        {
            return true;
        }

        public bool OnlineStsCheck()
        {
            return true;
        }

        public bool PatronBaseRetrieve()
        {
            int cnt = 0;
            for (cnt = 0; cnt < 10; cnt++)
            {
                string[] temp = DC.demoPatronID[cnt].Split(';');
                if (DC.dpID == temp[0])
                {
                    DC.userName = DC.demoPatronName[cnt];
                    DC.MaxLimit = "5";
                    DC.chargedItemCnt = int.Parse(temp[1]);
                    if (int.Parse(temp[1]) > 0)
                    {
                        DC.IssueBookDetails = new string[int.Parse(temp[1])];
                        for (int cnt1 = 0; cnt1 < DC.IssueBookDetails.Length; cnt1++)
                        {
                            DC.IssueBookDetails[cnt1] = temp[cnt1 + 2];
                        }
                    }
                    else
                        DC.IssueBookDetails = null;
                    return true;
                }
            }
            DC.errMsg = "User Does Not Exist";
            return false;
        }

        public bool AuthenticateTrans()
        {
            DC.serverConnect = true;
            try
            {
                int cnt = 0;
                for (cnt = 0; cnt < 10; cnt++)
                {
                    if (DC.ItemId == DC.demoID[cnt])
                    {
                        DC.TitleId = DC.demoTitle[cnt];
                        if (DC.Functionality == 0)
                        {
                            if (DC.issuedDemoBook[cnt].Split(';')[0] == "f")
                            {
                                for (int cnt1 = 0; cnt1 < 10; cnt1++)
                                {
                                    string[] temp = DC.demoPatronID[cnt1].Split(';');
                                    int temp1 = int.Parse(temp[1]);
                                    if (temp[0] == DC.dpID && temp1 < 5)
                                    {
                                        DC.ItemDueDate = DateTime.Now.AddDays(15).ToString("dd-MM-yy");
                                        DC.issuedDemoBook[cnt] = "t;" + DC.dpID + ";";
                                        string temper = "";
                                        for (int cnter = 2; cnter < temp.Length; cnter++)
                                        {
                                            if(temp[cnter] !="")
                                            temper += temp[cnter] + ";";
                                        }
                                        DC.demoPatronID[cnt1] = temp[0] + ";" + (temp1 + 1).ToString() + ";" + temper + DC.ItemId + ";";
                                        DC.ItemSts = true;
                                        DC.ItemErr = null;
                                        break;
                                    }
                                }

                            }
                            else
                            {
                                DC.ItemDueDate = "-";
                                DC.ItemSts = false;
                                DC.ItemErr = "Item Checked out to Patron";
                            }
                        }
                        else if(DC.Functionality == 1)
                        {
                            if (DC.issuedDemoBook[cnt].Split(';')[0] == "t")
                            {
                                string temp1 = DC.issuedDemoBook[cnt].Split(';')[1];
                                for(int cnt1 = 0; cnt1 < 10; cnt1++)
                                {
                                    string[] temp = DC.demoPatronID[cnt1].Split(';');
                                    if(temp[0] == temp1)
                                    {
                                        DC.demoPatronID[cnt1] = temp[0] + ";" + "0";
                                        DC.ItemDueDate = DC.dpLang[(int)dpH.dpE.dpTab3ResON];
                                        DC.issuedDemoBook[cnt] = "f;0";
                                        DC.ItemSts = true;
                                        DC.ItemErr = null;
                                        DC.PatronFineAmt = "-";
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                DC.ItemDueDate = "-";
                                DC.ItemSts = false;
                                DC.ItemErr = "Item in Stock";
                            }
                        }
                        else
                        {
                            DC.ItemErr = "-";
                            DC.ItemSts = true;
                            DC.ItemDueDate = DateTime.Now.AddDays(15).ToString("dd-MM-yy");
                        }
                        return true;
                    }
                }
                DC.TitleId = "-";
                DC.ItemDueDate = "-";
                DC.ItemSts = false;
                DC.ItemErr = "Item Not Found";
                return false;
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Demo" + e.ToString());
                DC.TitleId = "-";
                DC.ItemDueDate = "-";
                DC.ItemSts = false;
                DC.ItemErr = "Item Not Found";
                return false;
            }
        }

        public bool CheckAFI()
        {
            return true;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {

        }
        public bool DetailedItemInformation()
        {
            return true;
        }
        public bool ItemInformation()
        {
            int cnt = 0;
            for (cnt = 0; cnt < 10; cnt++)
            {
                if (DC.ItemId == DC.demoID[cnt])
                {
                    DC.TitleId = DC.demoTitle[cnt];
                    return true;
                }
            }
            return false;

        }
        public bool getLibAccIssue(string itemId)
        {

            for (int cnt = 0; cnt < 10; cnt++)
            {
                if (itemId== DC.demoID[cnt])
                {
                    DC.ItemId = itemId;
                    DC.TitleId = DC.demoTitle[cnt];
                    DC.ItemSts = true;
                    DC.ItemErr = "";
                    DC.ItemDueDate = DateTime.Now.AddDays(15).ToString("dd-MM-yy");
                    return true;
                }
            }
            return false;
        }

        public bool getLibAccOverdue(string itemId)
        {
            return false;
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
