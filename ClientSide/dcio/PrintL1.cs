using System;
using System.Drawing;
using System.Text;
using System.Net;
using System.Drawing.Printing;
using System.Globalization;

namespace _2CQR
{
    public class PrintL1
    {
        string replaceString = "";
        string[] tempId, tempFine, tempTitleId, tempItemErr;
        int k = 0;
        string[] temper1;
        // To print
        public void PrintFunctionality()
        {
            try
            {
                k = 0;
                string printTex3 = "";
                string temp = "";

                if (DC.Functionality == 0)
                {
                    temp = System.IO.File.ReadAllText(DC.PRINTFOLLOC + DC.lang + "\\IssueReceipt.txt", Encoding.Default);
                }
                else if (DC.Functionality == 1)
                    temp = System.IO.File.ReadAllText(DC.PRINTFOLLOC + DC.lang + "\\ReturnReceipt.txt", Encoding.Default);
                else if (DC.Functionality == 2)
                    temp = System.IO.File.ReadAllText(DC.PRINTFOLLOC + DC.lang + "\\AccountReceipt.txt", Encoding.Default);
                else
                    temp = System.IO.File.ReadAllText(DC.PRINTFOLLOC + DC.lang + "\\RenewalReceipt.txt", Encoding.Default);
                if (temp == "" || temp == null)
                    return;
                if (DC.PrintId == "" && DC.serverConnect == true)
                {
                    return;
                    // temp = "<r12>" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + "\r\n" + "<r12>No Valid Transaction Made\r\n";
                }
                else
                {
                    try
                    {
                        temp = temp.Replace("<<Date>>", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                        temp = temp.Replace("<<Name>>", DC.userName);
                        temp = temp.Replace("<<ID>>", DC.dpID);
                        temp = temp.Replace("<<TotalFine>>", DC.PatronFineAmt);
                        string tempFont = temp.Substring(temp.IndexOf("<<TableStructure>>") - 4, 3);
                        if (temp.Contains("<<TableStructure>>"))
                        {
                            int i = 0;
                            replaceString = "";
                            try
                            {
                                tempId = DC.PrintId.Split(',');
                                tempTitleId = DC.PrintTitleId;
                                tempFine = DC.PrintFine.Split(',');
                                tempItemErr = DC.PrintItemErr;//.Split(',');
                                if (temp.Contains("<<H1,H2,H3,H4>>"))
                                {
                                    temper1 = new string[] { "MMMMM", "0000000000", "WWWWW", "0000000000" };
                                    for (i = 0; i < tempId.Length - 1; i++)
                                    {
                                        if (i != 0)
                                        {
                                            replaceString += "<" + tempFont + ">";
                                        }
                                        replaceString += (i + 1) + "." + tempTitleId[i] + "|" + tempId[i] + "|" + (DC.Functionality == 0 ? DC.dpLang[(int)dpH.dpE.dpPrinChkOut] + "|" : DC.Functionality == 1 ? DC.dpLang[(int)dpH.dpE.dpPrinChkIn] + "|" : DC.dpLang[(int)dpH.dpE.dpPrinRnw] + "|") + tempFine[i] + "\r\n";
                                    }
                                    temp = temp.Replace("<<H1,H2,H3,H4>>", "");
                                }
                                else if (temp.Contains("<<H1,H2,H3>>"))
                                {
                                    temper1 = new string[] { "MMMMMMMMM", "00000000000", "WWWWWww" };
                                    for (i = 0; i < tempId.Length - 1; i++)
                                    {
                                        if (i != 0)
                                        {
                                            replaceString += "<" + tempFont + ">";
                                        }
                                        replaceString += (i + 1) + "." + tempTitleId[i] + "|" + tempId[i] + "|" + (DC.Functionality == 0 ? DC.dpLang[(int)dpH.dpE.dpPrinChkOut] : DC.Functionality == 1 ? DC.dpLang[(int)dpH.dpE.dpPrinChkIn] : DC.dpLang[(int)dpH.dpE.dpPrinRnw]) + "\r\n";
                                    }
                                    temp = temp.Replace("<<H1,H2,H3>>", "");
                                }
                                else if (temp.Contains("<<H1,H2>>"))
                                {
                                    temper1 = new string[] { "MMMMMMMMMMMMMM", "00000000000000" };
                                    for (i = 0; i < tempId.Length - 1; i++)
                                    {
                                        if (i != 0)
                                        {
                                            replaceString += "<" + tempFont + ">";
                                        }
                                        replaceString += (i + 1) + "." + tempTitleId[i] + "|*" + tempId[i] + "|*" + (DC.Functionality == 0 ? DC.dpLang[(int)dpH.dpE.dpPrinChkOut] + "|*" : DC.Functionality == 1 ? DC.dpLang[(int)dpH.dpE.dpPrinChkIn] + "|*" : DC.dpLang[(int)dpH.dpE.dpPrinRnw] + "|*") + tempFine[i] + "\r\n";
                                    }
                                    temp = temp.Replace("<<H1,H2>>", "");
                                }
                                else
                                {
                                    temper1 = new string[] { "MMMMM", "0000000000", "WWWWW", "0000000000" };
                                    for (i = 0; i < tempId.Length - 1; i++)
                                    {
                                        if (i != 0)
                                        {
                                            replaceString += "<" + tempFont + ">";
                                        }
                                        // replaceString += (i + 1) + "." + tempTitleId[i] + "|*" + tempId[i] + "|*" + (DC.Functionality == 0 ? DC.dpLang[(int)dpH.dpE.dpPrinChkOut] + "|*" : DC.Functionality == 1 ? DC.dpLang[(int)dpH.dpE.dpPrinChkIn] + "|*" : DC.dpLang[(int)dpH.dpE.dpPrinRnw] + "|*") + tempFine[i] + "\r\n";
                                        replaceString += (i + 1) + "." + tempTitleId[i] + "|*" + tempId[i] + "|*" + (DC.Functionality == 0 ? DC.dpLang[(int)dpH.dpE.dpPrinChkOut] + "|*" : DC.Functionality == 1 ? DC.dpLang[(int)dpH.dpE.dpPrinChkIn] + "|*" : DC.Functionality == 3 ? DC.dpLang[(int)dpH.dpE.dpPrinRnw] + "|*" : tempItemErr[i] + "|*") + tempFine[i] + "\r\n";
                                        // replaceString += (i + 1) + "." + tempTitleId[i] + "|*" + tempId[i] + "|*" + (DC.Functionality == 0 ? DC.dpLang[(int)dpH.dpE.dpPrinChkOut] + "|*" : DC.Functionality == 1 ? DC.dpLang[(int)dpH.dpE.dpPrinChkIn] + "|*" : DC.dpLang[(int)dpH.dpE.dpPrinRnw] + "|*") + tempFine[i] + "\r\n";

                                    }
                                    temp = temp.Replace("<<H1,H2,H3,H4>>", "");
                                }
                            }
                            catch { replaceString = "Error in Data Retreiving"; };
                            temp = temp.Replace("<<SuNo>>", i.ToString());
                            temp = temp.Replace("<<FaNo>>", (DC.noOfTags - i) >= 0 ? (DC.noOfTags - i).ToString() : 0.ToString());
                            if (DC.serverConnect == false && DC.PrintId == "") //kohaapi returning return book going to serverdown
                                temp = temp.Replace("<<TableStructure>>", replaceString + "\r\n<" + tempFont + ">" + DC.dpLang[(int)dpH.dpE.dpPrinSerDown]);
                            else
                                temp = temp.Replace("<<TableStructure>>", replaceString);
                        }
                        else
                        {
                            temp = temp.Replace("<<AccNo>>", DC.PrintId.Remove(DC.PrintId.Length - 1));
                            try
                            {
                                if (DC.serverConnect == false && DC.PrintId == "")
                                    temp = temp.Replace("<<Fine/Due>>", DC.dpLang[(int)dpH.dpE.dpPrinSerDown]);
                                else if (DC.Functionality == 0)
                                    temp = temp.Replace("<<Fine/Due>>", DC.ItemDueDate);
                                else
                                    temp = temp.Replace("<<Fine/Due>>", DC.PrintFine.Remove(DC.PrintFine.Length - 1));
                            }
                            catch
                            {
                                temp = temp.Replace("<<Fine/Due>>", "");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        DC.errMsg = "Exception Occured While Printing";
                        DC.ErrorLogFile(DC.ERRFILELOC, "ERRICSPRINT0004 - Exception Occured While Printing" + ex.ToString());
                    }

                }
                PrintDocument printDocument1 = new PrintDocument();
                // printDocument1.PrinterSettings.PrinterName = DC.dAHolder[(int)DC.dAName.PrinterName];
                printDocument1.PrintPage += delegate (object sender1, PrintPageEventArgs e1)
                {
                    int printareaCnt = 0;
                    while (temp != "")
                    {
                        printTex3 = temp.Split(new string[] { "\r\n" }, StringSplitOptions.None)[0];
                        temp = temp.Remove(0, printTex3.Length + 2);
                        if (printTex3 == "")
                        {
                            e1.Graphics.DrawString(printTex3, new Font("Times New Roman", 12, FontStyle.Regular), new SolidBrush(Color.Black), new RectangleF(0, printareaCnt, printDocument1.DefaultPageSettings.PrintableArea.Width, printDocument1.DefaultPageSettings.PrintableArea.Height));
                            printareaCnt += 7;
                        }
                        else
                        {
                            int size = int.Parse(printTex3.Substring(2, 2));
                            Font drawFont;

                            if (printTex3.Substring(1, 1) == "r")
                                drawFont = new Font("Times New Roman", size, FontStyle.Regular);
                            else
                                drawFont = new Font("Times New Roman", size, FontStyle.Bold);
                            printTex3 = printTex3.Remove(0, 5);
                            while (printTex3 != "")
                            {
                                string tempPrintTxt = printTex3;
                                SizeF stringSize = new SizeF();
                                stringSize = e1.Graphics.MeasureString(printTex3, drawFont);

                                // Draw rectangle representing size of string.
                                //  e1.Graphics.DrawRectangle(new Pen(Color.Black, 1), 0.0F, printareaCnt, stringSize.Width, stringSize.Height);

                                // Draw string to screen.
                                try
                                {
                                    if (printTex3.Contains(tempTitleId[k]))
                                    {

                                        // string[] temper = printTex3.Split('|');
                                        string[] temper = printTex3.Split(new string[] { "|*" }, StringSplitOptions.None);
                                        SizeF s;
                                        float printAreaHCnt = 0;
                                        for (int j = 0; j < temper.Length; j++)
                                        {
                                            s = e1.Graphics.MeasureString(temper1[j], drawFont);
                                            e1.Graphics.DrawString(temper[j], drawFont, Brushes.Black, new RectangleF(printAreaHCnt, printareaCnt, s.Width, s.Height));
                                            printAreaHCnt += s.Width;
                                        }
                                        if (k < tempId.Length - 2)
                                            k++;
                                    }
                                    else
                                        e1.Graphics.DrawString(printTex3, drawFont, Brushes.Black, new RectangleF(0, printareaCnt, stringSize.Width, stringSize.Height));
                                }
                                catch
                                {
                                    e1.Graphics.DrawString(printTex3, drawFont, Brushes.Black, new RectangleF(0, printareaCnt, stringSize.Width, stringSize.Height));
                                }
                                printTex3 = printTex3.Remove(0, tempPrintTxt.Length);
                                printareaCnt += size + 7;
                            }

                        }
                    }
                };
                try
                {
                    printDocument1.Print();
                }
                catch (Exception ex)
                {
                    DC.errMsg = "Exception Occured While Printing";
                    DC.ErrorLogFile(DC.ERRFILELOC, "ERRICSPRINT0001 - Exception Occured While Printing" + ex.ToString());
                }
            }
            catch (Exception ex)
            {
                DC.errMsg = "Exception Occured While Printing Fee";
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRICSPRINT0002 - Exception Occured While Printing" + ex.ToString());
            }
        }

        public void PrintFeeReceipt(string totalfine, string feepaid, string outdue)
        {
            try
            {
                string printTex3 = "";
                string temp = "";
                temp = System.IO.File.ReadAllText(DC.PRINTFOLLOC + DC.lang + "\\Payment Receipt.txt", Encoding.Default);
                if (temp == "" || temp == null)
                    return;

                temp = temp.Replace("<<Date>>", DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                temp = temp.Replace("<<Name>>", DC.userName);
                temp = temp.Replace("<<ID>>", DC.dpID);
                temp = temp.Replace("<<SystemName>>", DC.Systemname);
                temp = temp.Replace("<<Fee>>", totalfine);
                temp = temp.Replace("<<FinePaid>>", feepaid);
                temp = temp.Replace("<<Outdue>>", outdue);

                PrintDocument printDocument1 = new PrintDocument();
                printDocument1.PrintPage += delegate (object sender1, PrintPageEventArgs e1)
                {
                    int printareaCnt = 0;
                    while (temp != "")
                    {
                       
                        printTex3 = temp.Split(new string[] { "\r\n" }, StringSplitOptions.None)[0];
                        temp = temp.Remove(0, printTex3.Length + 2);
                        if (printTex3 == "")
                        {
                            e1.Graphics.DrawString(printTex3, new Font("Times New Roman", 12, FontStyle.Regular), new SolidBrush(Color.Black), new RectangleF(0, printareaCnt, printDocument1.DefaultPageSettings.PrintableArea.Width, printDocument1.DefaultPageSettings.PrintableArea.Height));
                            printareaCnt += 7;
                        }
                        else
                        {
                            int size = int.Parse(printTex3.Substring(2, 2));
                            Font drawFont;

                            if (printTex3.Substring(1, 1) == "r")
                                drawFont = new Font("Times New Roman", size, FontStyle.Regular);
                            else
                                drawFont = new Font("Times New Roman", size, FontStyle.Bold);
                            printTex3 = printTex3.Remove(0, 5);
                            while (printTex3 != "")
                            {
                                string tempPrintTxt = printTex3;
                                SizeF stringSize = new SizeF();
                                stringSize = e1.Graphics.MeasureString(printTex3, drawFont);

                                // Draw rectangle representing size of string.
                                //  e1.Graphics.DrawRectangle(new Pen(Color.Black, 1), 0.0F, printareaCnt, stringSize.Width, stringSize.Height);

                                // Draw string to screen.
                                try
                                {
                                    if (printTex3.Contains(tempId[k]))
                                    {

                                        string[] temper = printTex3.Split('|');
                                    //    tempTitleId = DC.PrintTitleId;
                                    ////k = 0;
                                    //if (printTex3.Contains(tempTitleId[k]))
                                    //{

                                    //    string[] temper = printTex3.Split('|');
                                        SizeF s;
                                        float printAreaHCnt = 0;
                                        for (int j = 0; j < temper.Length; j++)
                                        {
                                            s = e1.Graphics.MeasureString(temper1[j], drawFont);
                                            e1.Graphics.DrawString(temper[j], drawFont, Brushes.Black, new RectangleF(printAreaHCnt, printareaCnt, s.Width, s.Height));
                                            printAreaHCnt += s.Width;
                                        }
                                        //if (k < tempId.Length - 2)
                                        //    k++;
                                    }
                                    else

                                        e1.Graphics.DrawString(printTex3, drawFont, Brushes.Black, new RectangleF(0, printareaCnt, stringSize.Width, stringSize.Height));
                                }
                                catch
                                {
                                    e1.Graphics.DrawString(printTex3, drawFont, Brushes.Black, new RectangleF(0, printareaCnt, stringSize.Width, stringSize.Height));
                                }
                                printTex3 = printTex3.Remove(0, tempPrintTxt.Length);
                                printareaCnt += size + 7;
                            }
                        }
                    }
                };
                try
                {
                    printDocument1.Print();
                }
                catch (Exception ex)
                {
                    DC.errMsg = "Exception Occured While Printing Fee";
                    DC.ErrorLogFile(DC.ERRFILELOC, "ERRICSPRINT0003 - Exception Occured While Printing" + ex.ToString());
                }
            }
            catch (Exception ex)
            {
                DC.errMsg = "Exception Occured While Printing Fee";
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRICSPRINT0004 - Exception Occured While Printing" + ex.ToString());
            }
        }
    }
}
