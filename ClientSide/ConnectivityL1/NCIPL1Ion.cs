using System;
using System.Text;
using System.Net;
using System.Xml;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Xml.Linq;

namespace _2CQR
{
    public class NCIPL1Ion
    {
        // To send http request
        HttpWebRequest httpWebRequest;

        // To send message
        public bool sendMsg(string type)
        {
            bool sts = false;
            DC.errMsg = "";
            string s = FrameMsg(type);

            if (!initConnection(s.ToString()))
                return false;
            try
            {

                using (WebResponse response = httpWebRequest.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader streamReader = new StreamReader(responseStream))
                {
                    // Get the entire XML content as a string
                    string xmlString = streamReader.ReadToEnd();

                    // Now, you can pass xmlString to your getResponse method or perform any other processing
                    sts = getResponse(xmlString, type);
                }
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
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
                DC.errMsg = "Exception";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1004:" + e.ToString());
                return false;
            }
        }

        private bool getResponse(string xmlString, string type)
        {
            bool sts = false;

            switch (type)
            {
                case "LookupUser":
                    sts = getResponseLookupUser(xmlString);
                    break;
                case "LookupItem":
                    sts = getResponseLookupItem(xmlString);
                    break;
                case "CheckOutItem":
                    sts = getResponseCheckOutItem(xmlString);
                    break;
                case "CheckInItem":
                    sts = getResponseCheckInItem(xmlString);
                    break;
                case "RenewItem":
                    sts = getResponseRenewItem(xmlString);
                    break;

            }
            return sts;
        }
        // To frame messages
        public string FrameMsg(string type)
        {
            string sts = null;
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

        public string FrameLookupUser()
        {
            try
            {
                ////DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0023";
                //if (DC.dpID.StartsWith("BALLB") || DC.dpID.StartsWith("DY"))
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0028";
                //}
                //else
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0023";
                //}

                DC.ErrorLogFile(DC.SERVFILELOC, "63:AA" + DC.dpID + ";");
                // XmlTextWriter xmlWriter = new XmlTextWriter((Stream)new MemoryStream(8192), (Encoding)null);
                using (StringWriter stringWriter = new StringWriter())
                {
                    // Create an XmlTextWriter that writes to the StringWriter
                    using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
                    {
                        xmlWriter.WriteStartDocument(true);
                        xmlWriter.WriteStartElement("NCIPMessage");
                        xmlWriter.WriteAttributeString("version", "2.0");
                        xmlWriter.WriteStartElement("LookupUser");

                        xmlWriter.WriteStartElement("InitiationHeader");

                        xmlWriter.WriteStartElement("FromSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:6247");//DC.dAHolder[(int)DC.dAName.SUN]
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("FromAgencyId");

                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023" //DC.dAHolder[(int)DC.dAName.SInsID]
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ToSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:7685");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ToAgencyId");

                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("RCC");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("LoanedItemsDesired");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("RequestedItemsDesired");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserFiscalAccountDesired");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserId");

                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("RCC");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("card_number");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserIdentifierValue");
                        xmlWriter.WriteString(DC.dpID); //DC.dpID  "010AE414"
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Date Of Birth");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Name Information");//DC.userName
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("User Address Information");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("UserElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("User Privilege");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndDocument();
                        xmlWriter.Flush();

                        xmlWriter.Flush();

                        // Get the XML as a string from the StringWriter
                        return stringWriter.ToString();
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1005:" + e.ToString());
                return null;
            }
        }

        public string FrameLookupItem()
        {
            try
            {
                //if (DC.ItemId.StartsWith("SOL"))
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0028";
                //}
                //else
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0023";
                //}
                DC.ErrorLogFile(DC.SERVFILELOC, "17:AB" + DC.ItemId + ";");
                using (StringWriter stringWriter = new StringWriter())
                {
                    // Create an XmlTextWriter that writes to the StringWriter
                    using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
                    {

                        xmlWriter.WriteStartDocument(true);

                        xmlWriter.WriteStartElement("NCIPMessage");
                        xmlWriter.WriteAttributeString("version", "2.0");

                        xmlWriter.WriteStartElement("LookupItem");

                        xmlWriter.WriteStartElement("InitiationHeader");

                        xmlWriter.WriteStartElement("FromSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:6247");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("FromAgencyId");

                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ToSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:7685");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ToAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemId");

                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Barcode");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemIdentifierValue");
                        xmlWriter.WriteString(DC.ItemId);//DC.ItemId
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteElementString("CurrentBorrowerDesired", "");
                        xmlWriter.WriteElementString("CurrentRequestersDesired", "");

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Bibliographic Description");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Circulation Status");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Electronic Resource");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Hold Queue Length");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Item Description");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Item Use Restriction Type");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Location");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteStartElement("ItemElementType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Physical Condition");
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndDocument();
                        xmlWriter.Flush();

                        return stringWriter.ToString();
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1006:" + e.ToString());
                return null;
            }
        }


        public string FrameCheckOutItem()
        {
            try
            {
                //if (DC.ItemId.StartsWith("SOL"))
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0028";
                //}
                //else
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0023";
                //}
                DC.ErrorLogFile(DC.SERVFILELOC, "11:AA" + DC.dpID + ":AB" + DC.ItemId + ";");
                using (StringWriter stringWriter = new StringWriter())
                {
                    // Create an XmlTextWriter that writes to the StringWriter
                    using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
                    {
                        xmlWriter.WriteStartDocument(true);

                        // NCIPMessage
                        xmlWriter.WriteStartElement("NCIPMessage");
                        xmlWriter.WriteAttributeString("version", "2.0");

                        // CheckOutItem
                        xmlWriter.WriteStartElement("CheckOutItem");

                        // InitiationHeader
                        xmlWriter.WriteStartElement("InitiationHeader");

                        // FromSystemId
                        xmlWriter.WriteStartElement("FromSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:6247");
                        xmlWriter.WriteEndElement();

                        // FromAgencyId
                        xmlWriter.WriteStartElement("FromAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        // ToSystemId
                        xmlWriter.WriteStartElement("ToSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:7685");
                        xmlWriter.WriteEndElement();

                        // ToAgencyId
                        xmlWriter.WriteStartElement("ToAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        // Close InitiationHeader
                        xmlWriter.WriteEndElement();

                        // ItemId
                        xmlWriter.WriteStartElement("ItemId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        // ItemIdentifierType
                        xmlWriter.WriteStartElement("ItemIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Barcode");
                        xmlWriter.WriteEndElement();

                        // ItemIdentifierValue
                        xmlWriter.WriteStartElement("ItemIdentifierValue");
                        xmlWriter.WriteString(DC.ItemId);
                        xmlWriter.WriteEndElement();

                        // Close ItemId
                        xmlWriter.WriteEndElement();

                        // UserId
                        xmlWriter.WriteStartElement("UserId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        // UserIdentifierType
                        xmlWriter.WriteStartElement("UserIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Barcode");
                        xmlWriter.WriteEndElement();

                        // UserIdentifierValue
                        xmlWriter.WriteStartElement("UserIdentifierValue");
                        xmlWriter.WriteString(DC.dpID);
                        xmlWriter.WriteEndElement();

                        // Close UserId
                        xmlWriter.WriteEndElement();

                        // Close CheckOutItem
                        xmlWriter.WriteEndElement();

                        // Close NCIPMessage
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndDocument();
                        xmlWriter.Flush();
                        return stringWriter.ToString();
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1007:" + e.ToString());
                return null;
            }
        }

        public string FrameCheckInItem()
        {
            try
            {
                //if (DC.ItemId.StartsWith("SOL"))
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0028";
                //}
                //else
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0023";
                //}
                DC.ErrorLogFile(DC.SERVFILELOC, "11:AA" + DC.dpID + ":AB" + DC.ItemId + ";");
                using (StringWriter stringWriter = new StringWriter())
                {
                    // Create an XmlTextWriter that writes to the StringWriter
                    using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
                    {

                        xmlWriter.WriteStartDocument(true);

                        // NCIPMessage
                        xmlWriter.WriteStartElement("NCIPMessage");
                        xmlWriter.WriteAttributeString("version", "2.0");

                        // CheckInItem
                        xmlWriter.WriteStartElement("CheckInItem");

                        // InitiationHeader
                        xmlWriter.WriteStartElement("InitiationHeader");

                        // FromSystemId
                        xmlWriter.WriteStartElement("FromSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:6247");
                        xmlWriter.WriteEndElement();

                        // FromAgencyId
                        xmlWriter.WriteStartElement("FromAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        // ToSystemId
                        xmlWriter.WriteStartElement("ToSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:7685");
                        xmlWriter.WriteEndElement();

                        // ToAgencyId
                        xmlWriter.WriteStartElement("ToAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        // Close InitiationHeader
                        xmlWriter.WriteEndElement();

                        // ItemId
                        xmlWriter.WriteStartElement("ItemId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        // ItemIdentifierType
                        xmlWriter.WriteStartElement("ItemIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Barcode");
                        xmlWriter.WriteEndElement();

                        // ItemIdentifierValue
                        xmlWriter.WriteStartElement("ItemIdentifierValue");
                        xmlWriter.WriteString(DC.ItemId);
                        xmlWriter.WriteEndElement();

                        // Close ItemId
                        xmlWriter.WriteEndElement();

                        // Returneddate
                        xmlWriter.WriteStartElement("Returneddate");
                        xmlWriter.WriteString("0001-01-01 00:00:00");//due date
                        xmlWriter.WriteEndElement();

                        // Close CheckInItem
                        xmlWriter.WriteEndElement();

                        // Close NCIPMessage
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndDocument();
                        xmlWriter.Flush();
                        return stringWriter.ToString();
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1007:" + e.ToString());
                return null;
            }
        }


        public string FrameRenewItem()
        {
            try
            {
                //if (DC.ItemId.StartsWith("SOL"))
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0028";
                //}
                //else
                //{
                //    DC.dAHolder[(int)DC.dAName.SInsID] = "RESGRM0023";
                //}
                DC.ErrorLogFile(DC.SERVFILELOC, "11:AA" + DC.dpID + ":AB" + DC.ItemId + ";");
                using (StringWriter stringWriter = new StringWriter())
                {
                    // Create an XmlTextWriter that writes to the StringWriter
                    using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
                    {
                        xmlWriter.WriteStartDocument(true);

                        // NCIPMessage
                        xmlWriter.WriteStartElement("NCIPMessage");
                        xmlWriter.WriteAttributeString("version", "2.0");

                        // RenewItem
                        xmlWriter.WriteStartElement("RenewItem");

                        // InitiationHeader
                        xmlWriter.WriteStartElement("InitiationHeader");

                        // FromSystemId
                        xmlWriter.WriteStartElement("FromSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:6247");
                        xmlWriter.WriteEndElement();

                        // FromAgencyId
                        xmlWriter.WriteStartElement("FromAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        // ToSystemId
                        xmlWriter.WriteStartElement("ToSystemId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("192.168.1.10:7685");
                        xmlWriter.WriteEndElement();

                        // ToAgencyId
                        xmlWriter.WriteStartElement("ToAgencyId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndElement();

                        // Close InitiationHeader
                        xmlWriter.WriteEndElement();

                        // ItemId
                        xmlWriter.WriteStartElement("ItemId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        // ItemIdentifierType
                        xmlWriter.WriteStartElement("ItemIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Barcode");
                        xmlWriter.WriteEndElement();

                        // ItemIdentifierValue
                        xmlWriter.WriteStartElement("ItemIdentifierValue");
                        xmlWriter.WriteString(DC.ItemId);
                        xmlWriter.WriteEndElement();

                        // Close ItemId
                        xmlWriter.WriteEndElement();

                        // UserId
                        xmlWriter.WriteStartElement("UserId");
                        xmlWriter.WriteStartElement("AgencyId");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString(DC.dAHolder[(int)DC.dAName.SInsID]);//"RESGRM0023"
                        xmlWriter.WriteEndElement();

                        // UserIdentifierType
                        xmlWriter.WriteStartElement("UserIdentifierType");
                        xmlWriter.WriteAttributeString("Scheme", "");
                        xmlWriter.WriteString("Barcode");
                        xmlWriter.WriteEndElement();

                        // UserIdentifierValue
                        xmlWriter.WriteStartElement("UserIdentifierValue");
                        xmlWriter.WriteString(DC.dpID);
                        xmlWriter.WriteEndElement();

                        // Close UserId
                        xmlWriter.WriteEndElement();

                        // Close RenewItem
                        xmlWriter.WriteEndElement();

                        // Close NCIPMessage
                        xmlWriter.WriteEndElement();

                        xmlWriter.WriteEndDocument();
                        xmlWriter.Flush();
                        return stringWriter.ToString();
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1007:" + e.ToString());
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

        // private bool getResponseLookupUser(XmlReader reader)
        private bool getResponseLookupUser(string xmlString)
        {

            DC.IssueBookDetails = new string[3];
            DC.userName = "";
            bool sts = true;
            string tempIbd = "";
            List<string> resultList = new List<string>();
            try
            {
                using (XmlReader reader = XmlReader.Create(new StringReader(xmlString)))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                        {
                            if (reader.Name.Equals("Problem"))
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
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("UserOptionalFields"))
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
                                                    if (reader.Name.Equals("UnstructuredPersonalUserName"))
                                                    {
                                                        DC.userName = reader.ReadString();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            //UserAddressInformation phone
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("UserAddressInformation"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("UserAddressInformation")))
                                {
                                    if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("ElectronicAddress"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ElectronicAddress")))
                                        {
                                            if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("ElectronicAddressData"))
                                            {
                                                DC.mobileNo = reader.ReadString();
                                            }
                                        }
                                    }
                                }
                            }

                            //user privilege
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("UserPrivilege"))
                            {

                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("UserPrivilege")))
                                {

                                    if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("ValidToDate"))
                                    {

                                        // validToDate = reader.ReadString();
                                    }
                                }

                            }
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("Ext"))
                            {
                                string userPhoto = "";

                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Ext")))
                                {
                                    if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("UserPhoto"))
                                    {
                                        userPhoto = reader.ReadString();
                                    }
                                }
                            }

                            else if (reader.Name.Equals("UserFiscalAccount"))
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
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("LoanedItem"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LoanedItem")))
                                {
                                    if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("ItemId"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemId")))
                                        {
                                            if (reader.Name.Equals("ItemIdentifierValue"))
                                            {
                                                tempIbd += reader.ReadString() + ";";
                                            }
                                        }

                                    }
                                    else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("DateDue"))
                                    {
                                        tempIbd += reader.ReadString() + ";";
                                    }
                                    else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("Title"))
                                    {
                                        tempIbd += reader.ReadString() + "|";
                                    }
                                }
                            }
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("LoanedItemsCount"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LoanedItemsCount")))
                                {
                                    if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("LoanedItemCountValue"))
                                    {
                                        if (reader.Name.Equals("LoanedItemCountValue"))
                                        {
                                            int temp = reader.ReadElementContentAsInt();
                                            DC.IssueBookDetails = new string[temp];
                                            DC.chargedItemCnt = temp;
                                        }

                                    }
                                }
                            }
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("Ext"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Ext")))
                                {
                                    if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("Limit"))
                                    {
                                        if (reader.Name.Equals("Limit"))
                                        {
                                            DC.MaxLimit = reader.ReadString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Format Error";
                DC.ErrorLogFile(DC.ERRFILELOC, "Egw00001:" + e.ToString());
                sts = false;
            }
            DC.IssueBookDetails = tempIbd.Split('|');
            DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AE" + DC.userName + ":AUM" + DC.MaxLimit + ":AUC" + DC.IssueBookDetails.Length + ":BV" + DC.PatronFineAmt + ":AF" + DC.errMsg);
            return sts;
        }

        private bool getResponseCheckOutItem(string xmlString)
        {
            bool sts = true;
            try
            {
                using (XmlReader reader = XmlReader.Create(new StringReader(xmlString)))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                        {
                            sts = getSubCheckOutRenew(reader, "CheckOutItemResponse");
                        }
                    }
                    DC.ErrorLogFile(DC.SERVFILELOC, "12:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr);
                    return sts;
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "12:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1011:" + e.ToString());
                return false;
            }
        }

        private bool getResponseRenewItem(string xmlString)
        {
            bool sts = true;
            try
            {
                using (XmlReader reader = XmlReader.Create(new StringReader(xmlString)))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                        {
                            sts = getSubCheckOutRenew(reader, "RenewItemResponse");
                        }
                    }
                    DC.ErrorLogFile(DC.SERVFILELOC, "30:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr);
                    return sts;
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "30:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1012:" + e.ToString());
                return false;
            }
        }

        private bool getResponseCheckInItem(string xmlString)
        {
            bool sts = true;
            try
            {
                using (XmlReader reader = XmlReader.Create(new StringReader(xmlString)))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                        {
                            if (reader.Name.Equals("CheckInItemResponse"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("CheckInItemResponse")))
                                {
                                    if (reader.Name.Equals("Problem"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
                                        {
                                            if (reader.Name.Equals("ProblemDetail"))
                                            {
                                                DC.ItemSts = false;
                                                DC.ItemErr = reader.ReadString();
                                            }
                                        }
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                    DC.ItemErr = "";
                    DC.ItemSts = true;
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, "10:AB" + DC.ItemId + ":AF" + DC.errMsg);
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1014:" + e.ToString());
                sts = false;
            }
            DC.ErrorLogFile(DC.SERVFILELOC, "10:AB" + DC.ItemId + ":AJ" + DC.TitleId + ":BV" + DC.ItemDueDate + ":AF" + DC.ItemErr);
            return sts;
        }

        private bool getResponseLookupItem(string xmlString)
        {
            try
            {
                //  string xmlContent = ReadXmlAsString(reader);

                // Replace ampersands in the string
                XmlReaderSettings settings = new XmlReaderSettings
                {
                    XmlResolver = null,
                    DtdProcessing = DtdProcessing.Ignore,
                    CheckCharacters = false,
                    IgnoreWhitespace = true // You can add this line to ignore whitespace if needed
                };


                xmlString = xmlString.Replace("&", "&amp;");

                using (XmlReader reader = XmlReader.Create(new StringReader(xmlString), settings))
                {

                    while (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                        {
                            if (reader.Name.Equals("Problem"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
                                {
                                    if (reader.Name.Equals("ProblemDetail"))
                                    {
                                        DC.TitleId = reader.ReadString();
                                    }
                                }
                                return false;
                            }
                            if (reader.Name.Equals("DateRecalled"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("DateRecalled")))
                                {

                                }
                            }
                            else if (reader.Name.Equals("HoldPickupDate"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("HoldPickupDate")))
                                {

                                }
                            }
                            else if (reader.Name.Equals("ItemOptionalFields"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemOptionalFields")))
                                {
                                    if (reader.Name.Equals("BibliographicDescription"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("BibliographicDescription")))
                                        {
                                            if (reader.Name.Equals("Publisher"))
                                            {
                                                string Publisher = reader.ReadString();
                                            }
                                            else if (reader.Name.Equals("Author"))
                                            {
                                                string Author = reader.ReadString();
                                            }
                                            else if (reader.Name.Equals("Title"))
                                            {
                                                DC.TitleId = reader.ReadString();
                                            }
                                        }
                                    }
                                    else if (reader.Name.Equals("CirculationStatus"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("CirculationStatus")))
                                        {
                                            // available
                                        }
                                    }
                                    else if (reader.Name.Equals("HoldQueueLength"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("HoldQueueLength")))
                                        {
                                            // 1
                                        }
                                    }
                                    else if (reader.Name.Equals("ItemDescription"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemDescription")))
                                        {
                                            if (reader.Name.Equals("CallNumber"))
                                            {
                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("CallNumber")))
                                                {
                                                    //202
                                                }
                                            }
                                            else if (reader.Name.Equals("CopyNumber"))
                                            {
                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("CopyNumber")))
                                                {
                                                    // 2
                                                }
                                            }
                                        }
                                    }
                                    else if (reader.Name.Equals("ItemUseRestrictionType"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemUseRestrictionType")))
                                        {

                                        }
                                    }
                                    else if (reader.Name.Equals("Location"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Location")))
                                        {
                                            if (reader.Name.Equals("LocationType"))
                                            {
                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationType")))
                                                {
                                                    // 4
                                                }
                                            }
                                            else if (reader.Name.Equals("LocationName"))
                                            {
                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationName")))
                                                {
                                                    if (reader.Name.Equals("LocationNameInstance"))
                                                    {
                                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameInstance")))
                                                        {
                                                            if (reader.Name.Equals("LocationNameLevel"))
                                                            {
                                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameLevel")))
                                                                {
                                                                    // 2
                                                                }
                                                            }
                                                            else if (reader.Name.Equals("LocationNameValue"))
                                                            {
                                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameValue")))
                                                                {
                                                                    // 1
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else if (reader.Name.Equals("LocationNameInstances"))
                                                    {
                                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameInstances")))
                                                        {
                                                            if (reader.Name.Equals("LocationNameInstance"))
                                                            {
                                                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameInstance")))
                                                                {
                                                                    if (reader.Name.Equals("LocationNameLevel"))
                                                                    {
                                                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameLevel")))
                                                                        {
                                                                            // 0
                                                                        }
                                                                    }
                                                                    else if (reader.Name.Equals("LocationNameValue"))
                                                                    {
                                                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("LocationNameValue")))
                                                                        {
                                                                            // Main
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else if (reader.Name.Equals("ItemTransaction"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("ItemTransaction")))
                                {

                                }
                            }


                        }
                    }
                    DC.ErrorLogFile(DC.SERVFILELOC, "18:AB" + DC.ItemId + ":AJ" + DC.TitleId);
                    return true;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "18:AB" + DC.ItemId + ":AFException!!!");
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1016:" + e.ToString());
                return false;
            }
        }


        public bool getSubCheckOutRenew(XmlReader reader, string type)
        {
            bool sts = true;
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals(type)))
                        {
                            if (reader.Name.Equals("Problem"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Problem")))
                                {
                                    if (reader.Name.Equals("ProblemDetail"))
                                    {
                                        DC.ItemSts = false;
                                        DC.ItemErr = reader.ReadString();
                                    }
                                }
                                return false;
                            }
                            else if (reader.Name.Equals("DateDue"))
                            {
                                DC.ItemDueDate = reader.ReadString();
                                DC.ItemErr = "";
                                DC.ItemSts = true;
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

        public bool initConnection(string data)
        {
            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //Creates an HttpWebRequest for the specified URL.
                httpWebRequest = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1] + data);
                //  httpWebRequest = (HttpWebRequest)WebRequest.Create("https://g01.tcsion.com/iONBizServices/iONWebService?servicekey=b0qt3C9Unxm35ReSpiK5mQ==&usrloginid=chieflibrarian.coe@dypatil.edu&usrpassword=Library@2023&lLibraryserviceId=1&inputXml=" /*DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1]*/ + data);
                //Set HttpWebRequest properties
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = 20000;
                httpWebRequest.KeepAlive = true;
                httpWebRequest.ContentType = "text/plain";
                return true;
            }
            catch (Exception e)
            {
                DC.errMsg = "Cannot create instance";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1018:" + e.ToString());
                return false;
            }
        }
    }
}