using System;
using System.Text;
using System.Net;
using System.Xml;
using System.IO;
using System.Collections.Generic;

namespace _2CQR
{
    public class egranwebL1
    {
        HttpWebRequest httpWebRequest;

        public bool sendMsg(string type)
        {
            bool sts = false;
            DC.errMsg = "";

            if (!initConnection(type))
                return false;

            try
            {
                Stream s = FrameMsg(type);
                if (s == null) return false;

                s.Position = 0;

                string requestXml;
                using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
                {
                    requestXml = sr.ReadToEnd();
                }

                DC.ErrorLogFile(DC.SERVFILELOC, "Request XML:\n" + requestXml);

                byte[] requestBytes = Encoding.UTF8.GetBytes(requestXml);

                httpWebRequest.ContentLength = requestBytes.Length;
                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "text/xml; charset=utf-8";
                httpWebRequest.Accept = "*/*";

                // ✅ Match Postman
                httpWebRequest.UserAgent = "PostmanRuntime/7.51.1";
                httpWebRequest.KeepAlive = true;

                using (Stream reqStream = httpWebRequest.GetRequestStream())
                {
                    reqStream.Write(requestBytes, 0, requestBytes.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseXml = reader.ReadToEnd();

                    DC.ErrorLogFile(DC.SERVFILELOC, "Response:\n" + responseXml);

                    XmlReaderSettings settings = new XmlReaderSettings
                    {
                        IgnoreWhitespace = true,
                        IgnoreComments = true,
                        XmlResolver = null
                    };

                    using (XmlReader xmlReader = XmlReader.Create(new StringReader(responseXml), settings))
                    {
                        sts = getResponse(xmlReader, type);
                    }
                }

                return sts;
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        DC.ErrorLogFile(DC.ERRFILELOC, "SERVER ERROR:\n" + error);
                    }
                }
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                return false;
            }
        }

        // ✅ INIT CONNECTION (ONLY PLACE WHERE SOAPAction IS SET)
        public bool initConnection(string type)
        {
            try
            {
                ServicePointManager.Expect100Continue = false;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                httpWebRequest = (HttpWebRequest)WebRequest.Create(
                    DC.dAHolder[(int)DC.dAName.SIP]);

                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "text/xml; charset=utf-8";

                // ✅ IMPORTANT (ONLY HERE)
                httpWebRequest.Headers.Add("SOAPAction", "\"" + getAction(type) + "\"");

                httpWebRequest.Timeout = 20000;
                httpWebRequest.KeepAlive = true;

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Init Error: " + e.Message);
                return false;
            }
        }

        public string getAction(string type)
        {
            switch (type)
            {
                case "LookupUser": return "http://tempuri.org/LookupUser";
                // 🔥 IMPORTANT FIX (lowercase 'i')
                case "LookupItem": return "http://tempuri.org/Lookupitem";
                // ✅ fixed
                case "CheckOutItem": return "http://tempuri.org/CheckOutItem";
                case "CheckInItem": return "http://tempuri.org/CheckInItem";
                case "RenewItem": return "http://tempuri.org/RenewItem";
                default: return "";
            }
        }

        // =========================
        // SOAP MESSAGE BUILDERS
        // =========================

        public Stream FrameMsg(string type)
        {
            switch (type)
            {
                case "LookupUser": return FrameLookupUser();
                case "LookupItem": return FrameLookupItem();
                case "CheckOutItem": return FrameCheckOutItem();
                case "CheckInItem": return FrameCheckInItem();
                case "RenewItem": return FrameRenewItem();
                default: return null;
            }
        }

        // ✅ COMMON SOAP WRITER METHOD
        private XmlTextWriter GetWriter(MemoryStream ms)
        {
            XmlTextWriter xmlWriter = new XmlTextWriter(ms, new UTF8Encoding(false));
            xmlWriter.Formatting = Formatting.Indented;

            xmlWriter.WriteStartDocument();
            xmlWriter.WriteStartElement("soap", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");

            // Header
            xmlWriter.WriteStartElement("soap", "Header", null);
            xmlWriter.WriteStartElement("RFIDUserDetails", "http://tempuri.org/");
            xmlWriter.WriteElementString("userName", DC.dAHolder[(int)DC.dAName.SUN]);
            //xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass]);
            xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass].Trim());
            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();

            // Body start
            xmlWriter.WriteStartElement("soap", "Body", null);

            return xmlWriter;
        }

        public Stream FrameLookupUser()
        {
            MemoryStream ms = new MemoryStream();
            XmlTextWriter xmlWriter = GetWriter(ms);
            DC.ErrorLogFile(DC.ERRFILELOC, "ID: " + DC.dpID);

            xmlWriter.WriteStartElement("LookupUser", "http://tempuri.org/");
            xmlWriter.WriteElementString("Cluster", DC.dAHolder[(int)DC.dAName.EgrantalayaCluster]);
            xmlWriter.WriteElementString("agencyCode", DC.dAHolder[(int)DC.dAName.SInsID]);
            xmlWriter.WriteElementString("memberCode", DC.dpID);
            xmlWriter.WriteEndElement();

            xmlWriter.WriteEndElement(); // Body
            xmlWriter.WriteEndElement(); // Envelope
            xmlWriter.Flush();

            ms.Position = 0;
            return ms;
        }

        public Stream FrameLookupItem()
        {
            try
            {
                MemoryStream ms = new MemoryStream();

                XmlTextWriter xmlWriter = new XmlTextWriter(ms, new UTF8Encoding(false));
                xmlWriter.Formatting = Formatting.Indented;

                xmlWriter.WriteStartDocument();

                // Envelope
                xmlWriter.WriteStartElement("soap", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");

                // Header
                xmlWriter.WriteStartElement("soap", "Header", null);
                xmlWriter.WriteStartElement("RFIDUserDetails", "http://tempuri.org/");
                xmlWriter.WriteElementString("userName", DC.dAHolder[(int)DC.dAName.SUN]);
                //  xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass]);
                xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass].Trim());// erfid123
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();

                // Body
                xmlWriter.WriteStartElement("soap", "Body", null);

                // 🔥 IMPORTANT FIX (Lookupitem NOT LookupItem)
                xmlWriter.WriteStartElement("Lookupitem", "http://tempuri.org/");

                xmlWriter.WriteElementString("Cluster", DC.dAHolder[(int)DC.dAName.EgrantalayaCluster]);
                xmlWriter.WriteElementString("agencyCode", DC.dAHolder[(int)DC.dAName.SInsID]);
                xmlWriter.WriteElementString("itemCode", DC.ItemId);

                xmlWriter.WriteEndElement(); // Lookupitem

                xmlWriter.WriteEndElement(); // Body
                xmlWriter.WriteEndElement(); // Envelope

                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();

                ms.Position = 0;
                return ms;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupItem Error: " + e.ToString());
                return null;
            }
        }
        public Stream FrameCheckOutItem()
        {
            MemoryStream ms = new MemoryStream();
            XmlTextWriter xmlWriter = GetWriter(ms);

            xmlWriter.WriteStartElement("CheckOutItem", "http://tempuri.org/");
            xmlWriter.WriteElementString("Cluster", DC.dAHolder[(int)DC.dAName.EgrantalayaCluster]);
            xmlWriter.WriteElementString("agencyCode", DC.dAHolder[(int)DC.dAName.SInsID]);
            xmlWriter.WriteElementString("memberCode", DC.dpID);
            xmlWriter.WriteElementString("itemCode", DC.ItemId);
            //   xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass].Trim());xmlWriter.WriteElementString("userName", DC.dAHolder[(int)DC.dAName.SUN]);
            // xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass]);
            //xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass].Trim());

            xmlWriter.WriteEndElement();

            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();
            xmlWriter.Flush();

            ms.Position = 0;
            return ms;
        }

        public Stream FrameCheckInItem()
        {
            MemoryStream ms = new MemoryStream();
            XmlTextWriter xmlWriter = GetWriter(ms);

            xmlWriter.WriteStartElement("CheckInItem", "http://tempuri.org/");
            xmlWriter.WriteElementString("userName", DC.dAHolder[(int)DC.dAName.SUN]);
            //  xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass]);
            xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass].Trim());
            xmlWriter.WriteElementString("Cluster", DC.dAHolder[(int)DC.dAName.EgrantalayaCluster]);
            xmlWriter.WriteElementString("agencyCode", DC.dAHolder[(int)DC.dAName.SInsID]);
            xmlWriter.WriteElementString("itemCode", DC.ItemId);
            xmlWriter.WriteEndElement();

            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();
            xmlWriter.Flush();

            ms.Position = 0;
            return ms;
        }

        public Stream FrameRenewItem()
        {
            MemoryStream ms = new MemoryStream();
            XmlTextWriter xmlWriter = GetWriter(ms);

            xmlWriter.WriteStartElement("RenewItem", "http://tempuri.org/");
         //   xmlWriter.WriteElementString("userName", DC.dAHolder[(int)DC.dAName.SUN]);
            ////  xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass]);
            //xmlWriter.WriteElementString("password", DC.dAHolder[(int)DC.dAName.SPass].Trim());
            xmlWriter.WriteElementString("Cluster", DC.dAHolder[(int)DC.dAName.EgrantalayaCluster]);
            xmlWriter.WriteElementString("agencyCode", DC.dAHolder[(int)DC.dAName.SInsID]);
            xmlWriter.WriteElementString("memberCode", DC.dpID);
            xmlWriter.WriteElementString("itemCode", DC.ItemId);
            xmlWriter.WriteEndElement();

            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();
            xmlWriter.Flush();

            ms.Position = 0;
            return ms;
        }

        // =========================
        // RESPONSE HANDLER (UNCHANGED)
        // =========================

        private bool getResponse(XmlReader reader, string type)
        {
            switch (type)
            {
                case "LookupUser": return getResponseLookupUser(reader);
                case "LookupItem": return getResponseLookupItem(reader);
                case "CheckOutItem": return getResponseCheckOutItem(reader);
                case "CheckInItem": return getResponseCheckInItem(reader);
                case "RenewItem": return getResponseRenewItem(reader);
                default: return false;
            }
        }

        private bool getResponseLookupUser(XmlReader reader)
        {
            DC.IssueBookDetails = new string[0];
            DC.userName = "";
            bool sts = true;

            List<string> resultList = new List<string>();

            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Result")
                    {
                        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Name == "Result"))
                        {
                            if (reader.NodeType == XmlNodeType.Element && reader.Name == "IsSuccess")
                            {
                                string val = reader.ReadString();
                                DC.patronLogin = val.Contains("true");

                                if (!DC.patronLogin)
                                {
                                    DC.errMsg = "Not a Valid Patron";
                                    DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AF" + DC.errMsg);
                                    return false;
                                }
                            }
                        }
                    }

                    else if (reader.NodeType == XmlNodeType.Element && reader.Name == "MemberDetails")
                    {
                        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Name == "MemberDetails"))
                        {
                            if (reader.NodeType == XmlNodeType.Element)
                            {
                                if (reader.Name == "membername")
                                    DC.userName = reader.ReadString();

                                else if (reader.Name == "amount_due")
                                    DC.PatronFineAmt = reader.ReadString();
                            }
                        }
                    }

                    else if (reader.NodeType == XmlNodeType.Element && reader.Name == "LoanedItems")
                    {
                        string s = "";

                        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Name == "LoanedItems"))
                        {
                            if (reader.NodeType == XmlNodeType.Element)
                            {
                                if (reader.Name == "accession")
                                    s += reader.ReadString() + ";";

                                else if (reader.Name == "title")
                                    s += reader.ReadString() + ";";

                                else if (reader.Name == "due_date")
                                    s += reader.ReadString();
                            }
                        }

                        if (!string.IsNullOrEmpty(s))
                            resultList.Add(s);
                    }
                }

                DC.IssueBookDetails = resultList.ToArray();
            }
            catch (Exception e)
            {
                DC.errMsg = "Format Error";
                DC.ErrorLogFile(DC.ERRFILELOC, "Egw00001:" + e.ToString());
                sts = false;
            }

            DC.ErrorLogFile(DC.SERVFILELOC,
                "64:AA" + DC.dpID +
                ":AE" + DC.userName +
                ":AUM" + DC.MaxLimit +
                ":AUC" + DC.IssueBookDetails.Length +
                ":BV" + DC.PatronFineAmt +
                ":AF" + DC.errMsg);

            return sts;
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

                DC.ErrorLogFile(DC.SERVFILELOC,
                    "12:AA" + DC.dpID +
                    ":AB" + DC.ItemId +
                    ":AJ" + DC.TitleId +
                    ":AH" + DC.ItemDueDate +
                    ":AF" + DC.ItemErr);

                return sts;
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoeW1011:" + e.ToString());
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

                DC.ErrorLogFile(DC.SERVFILELOC,
                    "30:AA" + DC.dpID +
                    ":AB" + DC.ItemId +
                    ":AJ" + DC.TitleId +
                    ":AH" + DC.ItemDueDate +
                    ":AF" + DC.ItemErr);

                return sts;
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoeW1012:" + e.ToString());
                return false;
            }
        }
        public bool getSubCheckOutRenew(XmlReader reader)
        {
            bool sts = true;
            try
            {
                if (reader.Name.Equals("ProblemType"))
                {
                    DC.ItemErr = reader.ReadString();
                    DC.ItemSts = false;
                    return false;
                }
                else if (reader.Name.Equals("checkOutItem"))
                {
                    while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("checkOutItem")))
                    {
                        if (reader.Name.Equals("due_date"))
                        {
                            DC.ItemDueDate = reader.ReadString();
                        }
                        else if (reader.Name.Equals("title"))
                        {
                            DC.TitleId = reader.ReadString();
                        }
                        DC.ItemErr = "";
                        DC.ItemSts = true;
                    }
                }
                else if (reader.Name.Equals("RenewItemResult"))
                {
                    while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("RenewItem")))
                    {
                        if (reader.Name.Equals("due_date"))
                        {
                            DC.ItemDueDate = reader.ReadString();
                        }
                        else if (reader.Name.Equals("title"))
                        {
                            DC.TitleId = reader.ReadString();
                        }
                        DC.ItemErr = "";
                        DC.ItemSts = true;
                    }
                }
            }
            catch (Exception e)
            {
                DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                DC.ItemSts = false;
                DC.errMsg = "Format Error";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECo10eW17:" + e.ToString());
                sts = false;
            }
            return sts;
        }
        //public bool getSubCheckOutRenew(XmlReader reader)
        //{
        //    try
        //    {
        //        if (reader.Name == "ProblemType")
        //        {
        //            DC.ItemErr = reader.ReadString();
        //            DC.ItemSts = false;
        //            return false;
        //        }

        //        while (reader.Read())
        //        {
        //            if (reader.Name == "due_date")
        //                DC.ItemDueDate = reader.ReadString();

        //            else if (reader.Name == "title")
        //                DC.TitleId = reader.ReadString();
        //        }

        //        DC.ItemErr = "";
        //        DC.ItemSts = true;

        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Format Error";
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ECo10eW17:" + e.ToString());
        //        return false;
        //    }
        //}
        private bool getResponseLookupItem(XmlReader reader)
        {
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "itemDetail")
                    {
                        while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Name == "itemDetail"))
                        {
                            if (reader.Name == "title")
                                DC.TitleId = reader.ReadString();

                            else if (reader.Name == "due_date")
                                DC.ItemDueDate = reader.ReadString();
                        }
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoeW1016:" + e.ToString());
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
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
                        if (reader.Name == "ProblemType")
                        {
                            DC.ItemErr = reader.ReadString();
                            DC.ItemSts = false;
                            return false;
                        }
                        else if (reader.Name == "CheckInItem")
                        {
                            while (reader.Read() && !(reader.NodeType == XmlNodeType.EndElement && reader.Name == "CheckInItem"))
                            {
                                if (reader.Name == "MemberCode")
                                {
                                    DC.dpID = reader.ReadString();
                                }
                            }

                            DC.ItemErr = "";
                            DC.ItemSts = true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Format Error";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoeW1013:" + e.ToString());
                sts = false;
            }

            return sts;
        }
    }
}
