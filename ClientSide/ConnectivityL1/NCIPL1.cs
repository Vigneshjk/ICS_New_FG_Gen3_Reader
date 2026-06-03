using System;
using System.Text;
using System.Net;
using System.Xml;
using System.IO;
using Newtonsoft.Json.Linq;

namespace _2CQR
{
    public class NCIPL1
    {
        // To send http request
        HttpWebRequest httpWebRequest;
        // To send http request for Belgaum specific
        HttpWebRequest httpWebRequestBel;
        // To get all the loaned items in a single string
        private string tempRec = "";

        // To send message
        public bool sendMsg(string type)
        {
            bool sts = false;
            DC.errMsg = "";
            if (!initConnection())
                return false;
            try
            {
                Stream s = FrameMsg(type);
                httpWebRequest.ContentLength = s.Length;
                CopyStream(s, httpWebRequest.GetRequestStream());
                httpWebRequest.GetRequestStream().Flush();
                XmlReaderSettings xmlSettings = new XmlReaderSettings();
                xmlSettings.XmlResolver = (XmlResolver)null;
                xmlSettings.IgnoreComments = true;
                xmlSettings.IgnoreWhitespace = true;
                xmlSettings.DtdProcessing = DtdProcessing.Parse;
                tempRec = "";
                using (XmlReader reader = XmlReader.Create(httpWebRequest.GetResponse().GetResponseStream(), xmlSettings))
                {
                   sts = getResponse(reader,type);
                }
                httpWebRequest.GetResponse().GetResponseStream().Flush();
                return sts;    
            }
            catch (WebException e)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
                DC.errMsg = "Web Exception";
                if (e.Status == WebExceptionStatus.ProtocolError)
                {
                    HttpWebResponse response = (HttpWebResponse)e.Response;
                    DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1001:" + e.ToString() + "-Response Code:" + response.StatusCode.ToString());
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1002:" + e.ToString() + "-" + e.Status.ToString());
                }
                return false;
            }
            catch (TimeoutException te)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
                DC.errMsg = "TimeOut";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1003:" + te.ToString());
                return false;
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
                DC.errMsg = "Exception";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1004:" + e.ToString());
                return false;
            }
        }

        // To frame messages
        public Stream FrameMsg(string type)
        {
            Stream sts = null;
            switch (type)
            {
                case "LookupUser":
                    sts = FrameLookupUser();
                    break;
                case "LookupItem":
                    sts = FrameLookupItem();
                    break;
                case "CheckOutItem":
                    sts = FrameCheckOutItem();
                    break;
                case "CheckInItem":
                    sts = FrameCheckInItem();
                    break;
                case "RenewItem":
                    sts = FrameRenewItem();
                    break;
            }
            return sts;
        }

        public Stream FrameLookupUser()
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "63:AA" + DC.dpID + ";");
                XmlTextWriter xmlWriter = new XmlTextWriter((Stream)new MemoryStream(8192), (Encoding)null);
                xmlWriter.WriteStartDocument(true);
                xmlWriter.WriteStartElement("NCIPMessage");
                xmlWriter.WriteStartElement("LookupUser");
                xmlWriter.WriteStartElement("UserId");
                xmlWriter.WriteStartElement("UserIdentifierValue");
                xmlWriter.WriteString(DC.dpID);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("LoanedItemsDesired");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("UserFiscalAccountDesired");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();
                return xmlWriter.BaseStream;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1005:" + e.ToString());
                return null;
            }
        }

        public Stream FrameLookupItem()
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "17:AB" + DC.ItemId + ";");
                XmlTextWriter xmlWriter = new XmlTextWriter((Stream)new MemoryStream(8192), (Encoding)null);
                xmlWriter.WriteStartDocument(true);
                xmlWriter.WriteStartElement("NCIPMessage");
                xmlWriter.WriteStartElement("LookupItem");
                xmlWriter.WriteStartElement("ItemId");
                xmlWriter.WriteStartElement("ItemIdentifierValue");
                xmlWriter.WriteString(DC.ItemId);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("ItemElementType");
                xmlWriter.WriteString("Bibliographic Description");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();
                return xmlWriter.BaseStream;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1006:" + e.ToString());
                return null;
            }
        }

        public Stream FrameCheckOutItem()
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "11:AA" + DC.dpID + ":AB" + DC.ItemId + ";");
                XmlTextWriter xmlWriter = new XmlTextWriter((Stream)new MemoryStream(8192), (Encoding)null);
                xmlWriter.WriteStartDocument(true);
                xmlWriter.WriteStartElement("NCIPMessage");
                xmlWriter.WriteStartElement("CheckOutItem");
                xmlWriter.WriteStartElement("UserId");
                xmlWriter.WriteStartElement("UserIdentifierValue");
                xmlWriter.WriteString(DC.dpID);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("ItemId");
                xmlWriter.WriteStartElement("ItemIdentifierValue");
                xmlWriter.WriteString(DC.ItemId);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("ItemElementType");
                xmlWriter.WriteString("Bibliographic Description");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();
                return xmlWriter.BaseStream;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1007:" + e.ToString());
                return null;
            }
        }

        public Stream FrameCheckInItem()
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "09:AB" + DC.ItemId + ";");
                XmlTextWriter xmlWriter = new XmlTextWriter((Stream)new MemoryStream(8192), (Encoding)null);
                xmlWriter.WriteStartDocument(true);
                xmlWriter.WriteStartElement("NCIPMessage");
                xmlWriter.WriteStartElement("CheckInItem");
                xmlWriter.WriteStartElement("ItemId");
                xmlWriter.WriteStartElement("ItemIdentifierValue");
                xmlWriter.WriteString(DC.ItemId);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("ItemElementType");
                xmlWriter.WriteString("Bibliographic Description");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();
                return xmlWriter.BaseStream;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1008:" + e.ToString());
                return null;
            }
        }

        public Stream FrameRenewItem()
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "29:AA" + DC.dpID + ":AB" + DC.ItemId + ";");
                XmlTextWriter xmlWriter = new XmlTextWriter((Stream)new MemoryStream(8192), (Encoding)null);
                xmlWriter.WriteStartDocument(true);
                xmlWriter.WriteStartElement("NCIPMessage");
                xmlWriter.WriteStartElement("RenewItem");
                xmlWriter.WriteStartElement("UserId");
                xmlWriter.WriteStartElement("UserIdentifierValue");
                xmlWriter.WriteString(DC.dpID);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("ItemId");
                xmlWriter.WriteStartElement("ItemIdentifierValue");
                xmlWriter.WriteString(DC.ItemId);
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteStartElement("ItemElementType");
                xmlWriter.WriteString("Bibliographic Description");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();
                return xmlWriter.BaseStream;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1009:" + e.ToString());
                return null;
            }
        }

        private void CopyStream(Stream src, Stream dest)
        {
            if (src.CanSeek)
                src.Seek(0L, SeekOrigin.Begin);
            byte[] data = new byte[16384];
            int count = 0;
            for (count = src.Read(data, 0, 16384); count > 0; count = src.Read(data, 0, 16384))
                dest.Write(data, 0, count);
            dest.Flush();
            if (!dest.CanSeek)
                return;
            dest.Seek(0L, SeekOrigin.Begin);
        }

        private bool getResponse(XmlReader reader,string type)
        {
            bool sts = false;
            switch(type)
            {
                case "LookupUser":
                 sts =  getResponseLookupUser(reader);
                    break;
                case "LookupItem":
                    sts = getResponseLookupItem(reader);
                    break;
                case "CheckOutItem":
                    sts = getResponseCheckOutItem(reader);
                    break;
                case "CheckInItem":
                    sts = getResponseCheckInItem(reader);
                    break;
                case "RenewItem":
                    sts = getResponseRenewItem(reader);
                    break;
            }
            return sts;
        }

        private bool getResponseLookupUser(XmlReader reader)
        {
            DC.IssueBookDetails = new string[3];
            DC.userName = "";
            bool sts = true;
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
                        try
                        {
                            if (reader.Name.Equals("UserFiscalAccount"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("UserFiscalAccount")))
                                {
                                    if (reader.Name.Equals("AccountBalance"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("AccountBalance")))
                                        {
                                            if (reader.Name.Equals("MonetaryValue"))
                                            {
                                                DC.PatronFineAmt = reader.ReadString();
                                            }
                                        }
                                    }
                                }
                            }
                            else if (reader.Name.Equals("UserOptionalFields"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("UserOptionalFields")))
                                {
                                    if (reader.Name.Equals("NameInformation"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("NameInformation")))
                                        {
                                            if (reader.Name.Equals("PersonalNameInformation"))
                                            {
                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("PersonalNameInformation")))
                                                {
                                                    if (reader.Name.Equals("StructuredPersonalUserName"))
                                                    {
                                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("StructuredPersonalUserName")))
                                                        {
                                                            if (reader.Name.Equals("GivenName"))
                                                             DC.userName = reader.ReadString();
                                                            if (reader.Name.Equals("Surname"))
                                                                DC.userName += reader.ReadString();
                                                        }
                                                    }
                                                    else if (reader.Name.Equals("UnstructuredPersonalUserName"))
                                                    {
                                                        DC.userName = reader.ReadString();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else if (reader.Name.Equals("Problem"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
                                {
                                    if (reader.Name.Equals("ProblemDetail"))
                                    {
                                        DC.errMsg = reader.ReadString();
                                    }
                                }
                                return false;
                            }
                            else if (reader.Name.Equals("LoanedItemsCount"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LoanedItemsCount")))
                                {
                                    if (reader.Name.Equals("LoanedItemCountValue"))
                                    {
                                        int temp = reader.ReadElementContentAsInt();
                                        DC.IssueBookDetails = new string[temp];
                                        DC.chargedItemCnt = temp;
                                    }

                                    else if (reader.Name.Equals("Limit"))
                                    {
                                        DC.MaxLimit = reader.ReadString();
                                    }
                                }
                            }
                            else if (reader.Name.Equals("LoanedItem"))
                            {
                                int i = -1;
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LoanedItems")))
                                {
                                    if (reader.Name.Equals("ItemId"))
                                    {
                                        i++;
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemId")))
                                        {
                                            if (reader.Name.Equals("ItemIdentifierValue"))
                                            {
                                                tempRec += DC.IssueBookDetails[i] = reader.ReadString() + ";";
                                            }
                                        }
                                    }
                                    else if (reader.Name.Equals("DateDue"))
                                    {
                                        tempRec += DC.IssueBookDetails[i] += reader.ReadString().Substring(0, 10) + ";";
                                    }
                                    else if (reader.Name.Equals("Title"))
                                    {
                                        tempRec += DC.IssueBookDetails[i] += reader.ReadString() + ";";
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.errMsg = "Format Error";
                            DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
                            sts = false;
                            break;
                        }
                    }
                }
                DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AE" + DC.userName + ":AUM" + DC.MaxLimit + ":AUC" + DC.IssueBookDetails.Length + ":AU" + tempRec + ":BV" + DC.PatronFineAmt + ":AF" + DC.errMsg);
                return sts;
            }
            catch(Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1010:" + e.ToString());
                return false;
            }

        }

        private bool getResponseCheckOutItem(XmlReader reader)
        {
            bool sts = true;
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
                        sts = getSubCheckOutRenew(reader);
                    }
                }
                DC.ErrorLogFile(DC.SERVFILELOC, "12:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr);
                return sts;
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "12:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1011:" + e.ToString());
                return false;
            }
        }

        private bool getResponseRenewItem(XmlReader reader)
        {
            bool sts = true;
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
                       sts = getSubCheckOutRenew(reader);
                    }
                }
                DC.ErrorLogFile(DC.SERVFILELOC, "30:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr);
                return sts;
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "30:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1012:" + e.ToString());
                return false;
            }
        }

        private bool getResponseCheckInItem(XmlReader reader)
        {
            bool sts = true;

            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType != XmlNodeType.Element)
                        continue;

                    try
                    {
                        // ================= PROBLEM =================
                        if (reader.Name == "Problem")
                        {
                            DC.ItemErr = "Problem";

                            while (reader.Read())
                            {
                                if (reader.NodeType == XmlNodeType.Element &&
                                    reader.Name == "ProblemDetail")
                                {
                                    DC.ItemErr = reader.ReadElementContentAsString();
                                }

                                if (reader.NodeType == XmlNodeType.EndElement &&
                                    reader.Name == "Problem")
                                    break;
                            }

                            DC.ItemSts = false;
                            return false;
                        }

                        // ================= ITEM ID =================
                        else if (reader.Name == "ItemIdentifierValue")
                        {
                            DC.ItemId = reader.ReadElementContentAsString();
                            DC.ErrorLogFile(DC.ERRFILELOC, "ItemId:" + DC.ItemId);
                        }

                        // ================= USER ID =================
                        else if (reader.Name == "UserIdentifierValue")
                        {
                            DC.dpID = reader.ReadElementContentAsString();
                            DC.ErrorLogFile(DC.ERRFILELOC, "patronId:" + DC.dpID);
                        }

                        // ================= TITLE =================
                        else if (reader.Name == "Title")
                        {
                            DC.TitleId = reader.ReadElementContentAsString();
                            DC.ErrorLogFile(DC.ERRFILELOC, "title:" + DC.TitleId);
                        }

                        //// ================= DATE DUE (if LMS sends) =================
                        //else if (reader.Name == "DateDue")
                        //{
                        //    string due = reader.ReadElementContentAsString();
                        //    DC.ItemDueDate = due;                         
                        //}

                        // ================= FINE INFORMATION (if any) =================
                        ////else if (reader.Name == "FiscalTransactionInformation")
                        ////{
                        ////    while (reader.Read())
                        ////    {
                        ////        if (reader.NodeType == XmlNodeType.Element &&
                        ////            reader.Name == "MonetaryValue")
                        ////        {
                        ////            DC.ItemDueDate = "Rs." + reader.ReadElementContentAsString();
                        ////        }

                        ////        if (reader.NodeType == XmlNodeType.EndElement &&
                        ////            reader.Name == "FiscalTransactionInformation")
                        ////            break;
                        ////    }
                        ////}
                    }
                    catch (Exception e)
                    {
                        DC.ItemErr = e.ToString();
                        DC.ItemSts = false;
                        DC.errMsg = "Format Error";
                        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1013:" + e.ToString());
                        sts = false;
                    }
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "10:AB" + DC.ItemId + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1014:" + e.ToString());
                sts = false;
            }

            // ================= FINAL SUCCESS =================
            if (sts)
            {
                DC.ItemErr = "";
                DC.ItemSts = true;
            }

            // ================= FINAL LOG =================
            DC.ErrorLogFile(
                DC.SERVFILELOC,
                "10:AB" + DC.ItemId +
                ":AJ" + DC.TitleId +
                 ":AA" + DC.dpID +
                ":BV" + DC.ItemDueDate +
                ":AF" + DC.ItemErr
            );

            return sts;
        }

        ////private bool getResponseCheckInItem(XmlReader reader)
        ////{
        ////    bool sts = true;
        ////    try
        ////    {
        ////        while (reader.Read())
        ////        {
        ////            if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
        ////            {
        ////                try
        ////                {
        ////                    if (reader.Name.Equals("Problem"))
        ////                    {
        ////                        DC.ItemErr = "Problem";
        ////                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
        ////                        {
        ////                            if (reader.Name.Equals("ProblemDetail"))
        ////                            {
        ////                                DC.ItemErr = reader.ReadString();
        ////                            }
        ////                        }
        ////                        DC.ItemSts = false;
        ////                        return false;
        ////                    }
        ////                    else if (reader.Name.Equals("DateDue"))
        ////                    {
        ////                        DC.ItemDueDate = reader.ReadString();
        ////                    }
        ////                    else if (reader.Name.Equals("ItemOptionalFields"))
        ////                    {
        ////                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemOptionalFields")))
        ////                        {
        ////                            if (reader.Name.Equals("BibliographicDescription"))
        ////                            {
        ////                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("BibliographicDescription")))
        ////                                {
        ////                                    if (reader.Name.Equals("Title"))
        ////                                    {
        ////                                        DC.TitleId = reader.ReadString();
        ////                                    }
        ////                                }
        ////                            }
        ////                        }
        ////                    }
        ////                    else if (reader.Name.Equals("FiscalTransactionInformation"))
        ////                    {
        ////                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("FiscalTransactionInformation")))
        ////                        {
        ////                            if (reader.Name.Equals("Amount"))
        ////                            {
        ////                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Amount")))
        ////                                {
        ////                                    if (reader.Name.Equals("MonetaryValue"))
        ////                                    {
        ////                                        DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + "." + reader.ReadString();
        ////                                    }
        ////                                }
        ////                            }
        ////                        }
        ////                    }
        ////                    DC.ItemErr = "";
        ////                    DC.ItemSts = true;

        ////                }
        ////                catch (Exception e)
        ////                {
        ////                    DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
        ////                    DC.ItemSts = false;
        ////                    DC.errMsg = "Format Error";
        ////                    DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1013:" + e.ToString());
        ////                    sts = false;
        ////                }
        ////            }
        ////        }
        ////    }
        ////    catch (Exception e)
        ////    {
        ////        DC.errMsg = "Not a Valid Patron";
        ////        DC.ErrorLogFile(DC.SERVFILELOC, "10:AB" + DC.ItemId + ":AF" + DC.errMsg);
        ////        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1014:" + e.ToString());
        ////        sts = false;
        ////    }
        ////    DC.ErrorLogFile(DC.SERVFILELOC, "10:AB" + DC.ItemId + ":AJ" + DC.TitleId + ":BV" + DC.ItemDueDate + ":AF" + DC.ItemErr);
        ////    return sts;
        ////}

        private bool getResponseLookupItem(XmlReader reader)
        {
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
                        try
                        {
                            if (reader.Name.Equals("ItemOptionalFields"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemOptionalFields")))
                                {
                                    if (reader.Name.Equals("BibliographicDescription"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("BibliographicDescription")))
                                        {
                                            if (reader.Name.Equals("Title"))
                                            {
                                                DC.TitleId = reader.ReadString();
                                            }
                                        }
                                    }
                                }
                            }
                            else if (reader.Name.Equals("Problem"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
                                {
                                    if (reader.Name.Equals("ProblemDetail"))
                                    {
                                        DC.TitleId = reader.ReadString();
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1015:" + e.ToString());
                        }
                    }
                }
                DC.ErrorLogFile(DC.SERVFILELOC, "18:AB" + DC.ItemId + ":AJ" + DC.TitleId);
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "18:AB" + DC.ItemId + ":AFException!!!");
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1016:" + e.ToString());
                return false;
            }
        }

        public bool getSubCheckOutRenew(XmlReader reader)
        {
            bool sts = true;
            try
            {
                if (reader.Name.Equals("Problem"))
                {
                    DC.ItemErr = "Problem";
                    while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
                    {
                        if (reader.Name.Equals("ProblemDetail"))
                        {
                            DC.ItemErr = reader.ReadString();
                        }
                    }
                    DC.ItemSts = false;
                    sts = false;
                }
                else if (reader.Name.Equals("DateDue"))
                {
                    DC.ItemDueDate = reader.ReadString();
                    DC.ItemErr = "";
                    DC.ItemSts = true;
                }
                else if (reader.Name.Equals("ItemOptionalFields"))
                {
                    while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemOptionalFields")))
                    {
                        if (reader.Name.Equals("BibliographicDescription"))
                        {
                            while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("BibliographicDescription")))
                            {
                                if (reader.Name.Equals("Title"))
                                {
                                    DC.TitleId = reader.ReadString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                DC.ItemSts = false;
                DC.errMsg = "Format Error";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1017:" + e.ToString());
                sts = false;
            }
            return sts;
        }

        public bool initConnection()
        {
            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //Creates an HttpWebRequest for the specified URL.
                httpWebRequest = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1]);
                //Set HttpWebRequest properties
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 20000;
                httpWebRequest.KeepAlive = true;
                httpWebRequest.ContentType = "text/plain";
                return true;
            }
            catch(Exception e)
            {
                DC.errMsg = "Cannot create instance";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1018:" + e.ToString());
                return false;
            }
        }


        public bool LookupItemBel()
        {
            try
            {
                DC.TitleId = "-";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //Creates an HttpWebRequest for the specified URL.
                httpWebRequestBel = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1].Replace("NCIPServiceApi","") + "BookDetailsCt?accn_num=" + DC.ItemId);
                //Set HttpWebRequest properties
                httpWebRequestBel.Method = "GET";
                httpWebRequestBel.Timeout = 20000;
                var httpResponseQR = (HttpWebResponse)httpWebRequestBel.GetResponse();

                if (httpResponseQR.StatusCode.ToString() == "OK")
                {
                    using (var streamReader = new StreamReader(httpResponseQR.GetResponseStream()))
                    {
                        var resultQR = streamReader.ReadToEnd();
                        JToken token = JObject.Parse(resultQR);
                        JArray arr = (JArray)token.SelectToken("book");
                        if(arr!= null)
                        DC.TitleId = (string)arr[0].SelectToken("Fld_Title");
                        else
                        {
                            arr = (JArray)token.SelectToken("error");
                            DC.TitleId = (string)arr[0];
                        }
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                DC.errMsg = "Cannot create instance";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC2018:" + e.ToString());
                return false;
            }
        }

        public void getPhoneNoBel()
        {
            try
            {
                DC.mobileNo = "";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //Creates an HttpWebRequest for the specified URL.
                // To send http request
                var temphttpWebRequestBel = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1].Replace("NCIPServiceApi", "") + "MemberDetailsCt?memberId=" + DC.dpID);
                //Set HttpWebRequest properties
                temphttpWebRequestBel.Method = "GET";
                temphttpWebRequestBel.Timeout = 20000;
                temphttpWebRequestBel.KeepAlive = true;
                var httpResponseQR = (HttpWebResponse)temphttpWebRequestBel.GetResponse();
                {
                    using (var streamReader = new StreamReader(httpResponseQR.GetResponseStream()))
                    {
                        var resultQR = streamReader.ReadToEnd();

                        JToken token = JObject.Parse(resultQR);
                        DC.mobileNo = (string)token.SelectToken("Fld_Phone_No");

                        if (DC.mobileNo == "" || DC.mobileNo == null || DC.mobileNo == "null")
                        {
                            DC.mobileNo = (string)token.SelectToken("Fld_Mobile_No");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC2019:" + e.ToString());
            }
        }


    }
}
