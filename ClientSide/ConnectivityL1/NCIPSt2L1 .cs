using System;
using System.Text;
using System.Net;
using System.Xml;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;

namespace _2CQR
{
    //working
    public class NCIPSt2L1
    {
        // To send http request
        HttpWebRequest httpWebRequest;

        // To get all the loaned items in a single string
        private string tempRec = "";
        public NCIPSt2L1()
        {
            xmltraverse();
        }

        private string ReplaceI(string text)
        {
            string text1 = text.Replace("<<BranchCode>>", DC.dAHolder[(int)DC.dAName.SInsID]);
            text1 = text1.Replace("<<PatronId>>", DC.dpID);
            text1 = text1.Replace("<<ItemId>>", DC.ItemId);
            return text1;
        }

        // To send message
        public bool sendMsg(string type)
        {
            bool sts = false;
            DC.errMsg = "";

            if (!initConnection())
                return false;

            try
            {
                // Load and prepare XML from file
                string xml = ReplaceI(File.ReadAllText("St2/" + type + ".txt"));
                byte[] xmlBytes = Encoding.UTF8.GetBytes(xml);

                // Create web request
                // HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("http://4.240.75.221:3011");
                // HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1]);

                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "application/xml";
                httpWebRequest.UserAgent = "PostmanRuntime/7.44.0";  // Match Postman User-Agent

                // Optional safety
                httpWebRequest.KeepAlive = false;
                httpWebRequest.AllowAutoRedirect = false;
                httpWebRequest.Timeout = 30000; // 30 seconds timeout

                // Set content length and write body
                httpWebRequest.ContentLength = xmlBytes.Length;

                using (Stream requestStream = httpWebRequest.GetRequestStream())
                {
                    requestStream.Write(xmlBytes, 0, xmlBytes.Length);
                }

                // Read and parse the response
                using (WebResponse response = httpWebRequest.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                {
                    XDocument xdoc = XDocument.Load(responseStream);

                    // Optional logging
                    DC.ErrorLogFile(DC.SERVFILELOC, "Raw XML Response:\n" + xdoc.ToString());

                    // Custom method to handle response content
                    sts = getResponse(xdoc, type);
                }

                return sts;
            }
            catch (WebException we)
            {
                DC.errMsg = "Web Exception";
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!WebException!!!");

                if (we.Response is HttpWebResponse httpResp)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1001:" + we.ToString() + "-Response Code:" + httpResp.StatusCode);
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1002:" + we.ToString() + "-" + we.Status);
                }

                return false;
            }
            catch (TimeoutException te)
            {
                DC.errMsg = "Timeout";
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!TimeoutException!!!");
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1003:" + te.ToString());
                return false;
            }
            catch (Exception ex)
            {
                DC.errMsg = "Exception";
                DC.ErrorLogFile(DC.SERVFILELOC, "!!!General Exception!!!");
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1004:" + ex.ToString());
                return false;
            }
        }

        //public bool sendMsg(string type)
        //{
        //    bool sts = false;
        //    DC.errMsg = "";
        //    if (!initConnection())
        //        return false;
        //    try
        //    {
        //        XmlDocument xmlDoc = new XmlDocument();
        //        string xml = ReplaceI(System.IO.File.ReadAllText("St2/" + type + ".txt"));
        //        xmlDoc.LoadXml(xml);
        //        MemoryStream xmlStream = new MemoryStream();
        //        xmlDoc.Save(xmlStream);
        //        httpWebRequest.ContentLength = xmlStream.Length;
        //        CopyStream(xmlStream, httpWebRequest.GetRequestStream());
        //        httpWebRequest.GetRequestStream().Flush();
        //        XmlReaderSettings xmlSettings = new XmlReaderSettings();
        //        xmlSettings.XmlResolver = (XmlResolver)null;
        //        xmlSettings.IgnoreComments = true;
        //        xmlSettings.IgnoreWhitespace = true;
        //        xmlSettings.DtdProcessing = DtdProcessing.Parse;
        //        using (WebResponse response = httpWebRequest.GetResponse())
        //        using (Stream responseStream = response.GetResponseStream())
        //        {
        //            XDocument xdoc = XDocument.Load(responseStream);
        //            // Now, you can pass xmlString to your getResponse method or perform any other processing
        //            sts = getResponse(xdoc, type);
        //            responseStream.Flush();
        //        }
        //        return sts;
        //    }
        //    catch (WebException e)
        //    {
        //        DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
        //        DC.errMsg = "Web Exception";
        //        if (e.Status == WebExceptionStatus.ProtocolError)
        //        {
        //            HttpWebResponse response = (HttpWebResponse)e.Response;
        //            DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1001:" + e.ToString() + "-Response Code:" + response.StatusCode.ToString());
        //        }
        //        else
        //        {
        //            DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1002:" + e.ToString() + "-" + e.Status.ToString());
        //        }
        //        return false;
        //    }
        //    catch (TimeoutException te)
        //    {
        //        DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
        //        DC.errMsg = "TimeOut";
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1003:" + te.ToString());
        //        return false;
        //    }
        //    catch (Exception e)
        //    {
        //        DC.ErrorLogFile(DC.SERVFILELOC, "!!!Exception!!!");
        //        DC.errMsg = "Exception";
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1004:" + e.ToString());
        //        return false;
        //    }
        //}

        /*
         * Patron fine amount
         * 
         */
        private enum traverse
        {
            username,
            username1,
            patronfineamt,
            problem,
            loaneditemscountvalue,
            maxlimit,
            title,
            issduedate,
            loaneditemitemid,
            loaneditemtitle,
            loaneditemduedate,
            problemissue,
            categorycode,
            library,
            photo,
            CirculationStatus,
        }

        private static string[] traversevalue = new string[51];

        private void xmltraverse()
        {
            switch (DC.dAHolder[(int)DC.dAName.MeansOfComm])
            {
                case "NCIPAlli":
                    traversevalue[(int)traverse.username] = "NameInformation,PersonalNameInformation,StructuredPersonalUserName,Givenname";
                    traversevalue[(int)traverse.username1] = "NameInformation,PersonalNameInformation,StructuredPersonalUserName,Surname";
                    traversevalue[(int)traverse.patronfineamt] = "UserFiscalAccount,AccountBalance,MonetaryValue";
                    traversevalue[(int)traverse.problem] = "Problem,ProblemDetail";
                    traversevalue[(int)traverse.problemissue] = "Problem,ProcessingError,ProcessingErrorType,Value";
                    traversevalue[(int)traverse.loaneditemscountvalue] = "LoanedItemsCount,LoanedItemCountValue";
                    traversevalue[(int)traverse.maxlimit] = "LoanedItemsCount,Limit";
                    traversevalue[(int)traverse.title] = "ItemOptionalFields,BibliographicDescription,Title";
                    traversevalue[(int)traverse.issduedate] = "DateDue";
                    traversevalue[(int)traverse.loaneditemitemid] = "LoanedItem,ItemId,ItemIdentifierValue";
                    traversevalue[(int)traverse.loaneditemtitle] = "LoanedItem,Title";
                    traversevalue[(int)traverse.loaneditemduedate] = "LoanedItem,DateDue";
                    traversevalue[(int)traverse.categorycode] = "UserPrivilege,UserPrivilegeStatus,UserPrivilegeStatusType";
                    traversevalue[(int)traverse.library] = "UserPrivilege,UserPrivilegeStatus,UserPrivilegeStatusType";
                    traversevalue[(int)traverse.photo] = "Ext,UserPhoto";
                    traversevalue[(int)traverse.CirculationStatus] = "LookupItemResponse,ItemOptionalFields,CirculationStatus";
                    break;
                default:
                    break;
            }
        }

        private string[] getResponsearraystring(XDocument reader, string value)
        {
            string returnvalue = "";
            string[] values = value.Split(',');
            XNamespace ns1 = reader.Root.GetDefaultNamespace();
            int i = 0;
            if (values.Length > 1)
            {
                IEnumerable<XElement> read = reader.Descendants(ns1 + values[0]);
                for (i = 1; i < values.Length - 1; i++)
                {
                    read = read.Descendants(ns1 + values[i]);
                }
                var token = (read.Descendants(ns1 + values[i]).Select(r => r));
                foreach (string s in token)
                {
                    returnvalue += s.Trim() + ";";
                }
            }
            else if (values.Length == 1)
            {
                var token = (reader.Descendants(ns1 + values[0]).Select(r => r));
                foreach (string s in token)
                {
                    returnvalue += s.Trim() + ";";
                }
            }
            return returnvalue.Split(';');
        }


        private string getResponsestring(XDocument reader, string value)
        {
            string returnvalue = "-";
            string[] values = value.Split(',');
            XNamespace ns1 = reader.Root.GetDefaultNamespace();
            int i = 0;
            if (values.Length > 1)
            {
                IEnumerable<XElement> read = reader.Descendants(ns1 + values[0]);
                for (i = 1; i < values.Length - 1; i++)
                {
                    read = read.Descendants(ns1 + values[i]);
                }
                returnvalue = (read.Descendants(ns1 + values[i]).FirstOrDefault()?.Value);
            }
            else if (values.Length == 1)
            {
                returnvalue = reader.Descendants(ns1 + values[0]).FirstOrDefault()?.Value;
            }
            return returnvalue == null ? "-" : returnvalue;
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

        private string getResponseUserstring(XDocument reader, string value, string method)
        {
            Dictionary<string, string> libraryNameMappings = new Dictionary<string, string>()
            {
               {"AUCL", "Alliance University of Central Library"},
               {"AAC", "Alliance Ascent College"},
               {"ACED", "Alliance Colllege of Engineering and Design"},
               {"ASB", "Alliance School of Business"},
               {"ASL", "Alliance School of Law"},
               {"ASOLA", "Alliance School of Liberal Arts"},
               {"DC", "Department of Commercial Library"}
            };
            string returnvalue = "-";
            string[] values = value.Split(',');
            XNamespace ns1 = reader.Root.GetDefaultNamespace();
            var token = reader.Descendants(ns1 + "UserPrivilege").Select(n => n);
            string t = method;
            string LibraryName = "";
            string categoryCode = "";

            if (t == "DC.patron.Library")
            {
                foreach (string s in token)
                {
                    if (s.Contains("LIBRARY"))
                    {
                        LibraryName = s.Replace("LIBRARY", "");
                        if (libraryNameMappings.ContainsKey(LibraryName))
                        {
                            LibraryName = libraryNameMappings[LibraryName];
                        }
                        return LibraryName;
                    }
                }
            }


            if (t == "DC.patron.categorycode")
            {
                foreach (string s in token)
                {
                    if (s.Contains("PROFILE"))
                    {
                        categoryCode = s.Replace("PROFILE", "");
                        return categoryCode;
                    }
                }
            }
            return returnvalue == null ? "-" : returnvalue;

        }

        private bool getResponse(XDocument reader, string type)
        {
            bool sts = false;
            switch (type)
            {
                case "LookupUser":
                    sts = getResponseLookupUser(reader);
                    break;
                case "CheckOutItem":
                    sts = getResponseCheckOutItem(reader);
                    break;
                case "CheckInItem":
                    sts = getResponseCheckInItem(reader);
                    break;
                case "LookupItem":
                    sts = getResponseLookupItem(reader);
                    break;


            }
            return sts;
        }
        private bool getResponseLookupUser(XDocument reader)
        {
            bool sts = true;
            DC.IssueBookDetails = new string[3];
            DC.userName = "";

            if (reader.Root != null && reader.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                DC.errMsg = "Server Down.";
                DC.ItemSts = false;
                DC.ItemErr = DC.errMsg;

                string logEntry2 = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:Lookupuser | Type:ReceivedServerDown | Status:{ DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry2);

                return DC.ItemSts;
            }

            DC.errMsg = getResponsestring(reader, traversevalue[(int)traverse.problem]);
            DC.ErrorLogFile(DC.ERRFILELOC, "LookupUSER:" + DC.dpID + " Lookupusererrmsg:" + DC.errMsg);

            if (DC.errMsg == "-")
            {
                DC.userName = getResponsestring(reader, traversevalue[(int)traverse.username]);
                DC.userName += getResponsestring(reader, traversevalue[(int)traverse.username1]).Replace("-", "");

                if (DC.userName == "-" || string.IsNullOrWhiteSpace(DC.userName))
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "User does not exist.";
                    DC.errMsg = DC.ItemErr;

                    string logEntry1 = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedFailedUIDMissing | Status:{ DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry1);
                    return false;
                }

                DC.ItemSts = true;
                DC.ItemErr = DC.errMsg;
                DC.userName = getResponsestring(reader, traversevalue[(int)traverse.username]);
                DC.userName += getResponsestring(reader, traversevalue[(int)traverse.username1]).Replace("-", "");
                DC.PatronFineAmt = getResponsestring(reader, traversevalue[(int)traverse.patronfineamt]);

                if (string.IsNullOrWhiteSpace(DC.PatronFineAmt))
                {
                    DC.PatronFineAmt = "Rs:0";
                }

                DC.categorycode = getResponseUserstring(reader, traversevalue[(int)traverse.categorycode], "DC.patron.categorycode");
                DC.Library = getResponseUserstring(reader, traversevalue[(int)traverse.library], "DC.patron.Library");

                DC.PhotoShow = (DC.tempPath = getResponsestring(reader, traversevalue[(int)traverse.photo])) != "" ? true : false;

                if (!DC.PhotoShow)
                {
                    // optional default image logic
                }

                int temp = 0;
                int.TryParse(getResponsestring(reader, traversevalue[(int)traverse.loaneditemscountvalue]), out temp);
                DC.BooksCheckedOut = temp;

                temp = 0;
                int.TryParse(getResponsestring(reader, traversevalue[(int)traverse.maxlimit]), out temp);
                DC.TotalBooksAllowed = temp.ToString();

                if (DC.BooksCheckedOut > 0)
                {
                    List<string> issueList = new List<string>();
                    List<string> overdueList = new List<string>();

                    string[] itemid = getResponsearraystring(reader, traversevalue[(int)traverse.loaneditemitemid]);
                    string[] title = getResponsearraystring(reader, traversevalue[(int)traverse.loaneditemtitle]);
                    string[] duedate = getResponsearraystring(reader, traversevalue[(int)traverse.loaneditemduedate]);

                    for (int i = 0; i < DC.BooksCheckedOut; i++)
                    {
                        DateTime dueDateParsed;
                        string formattedDate = duedate[i];

                        if (DateTime.TryParse(duedate[i], out dueDateParsed))
                        {
                            formattedDate = dueDateParsed.ToString("dd-MM-yyyy");

                            string bookEntry = itemid[i] + ";" + formattedDate + ";" + title[i];

                            if (dueDateParsed.Date < DateTime.Now.Date)
                            {
                                overdueList.Add(bookEntry);
                                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Overdue Book: {bookEntry}");
                            }
                            else
                            {
                                issueList.Add(bookEntry);
                                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Current Issue Book: {bookEntry}");
                            }
                        }
                        else
                        {
                            // If parsing fails, assume not overdue
                            string bookEntry = itemid[i] + ";" + formattedDate + ";" + title[i];
                            issueList.Add(bookEntry);
                            DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Parsing failed, assumed current issue book: {bookEntry}");
                        }
                    }

                    DC.IssueBookDetails = issueList.ToArray();
                    DC.OverdueBookDetails = overdueList.ToArray();

                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | IssueBookDetails assigned with {DC.IssueBookDetails.Length} books.");
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | OverdueBookDetails assigned with {DC.OverdueBookDetails.Length} books.");

                }

                DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);

                string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:LookUpUser | Type:ReceivedSuccess | Status:{DC.ItemSts} | Error: {DC.ItemErr} | PatronFineAmount: {DC.ItemDueDate} | ErrMsg: {DC.errMsg}";
                DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);
            }
            else
            {
                DC.ItemDueDate = "-";
                //   DC.ItemDueDate = DC.ItemDueDate;
                DC.ItemSts = false;
                DC.ItemErr = DC.errMsg;

                string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:LookUpUser | Type:ReceivedFail | Status:{DC.ItemSts} | Error: {DC.ItemErr} | PatronFineAmount: {DC.ItemDueDate} | ErrMsg: {DC.errMsg}";
                DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);

                sts = false;
            }

            return sts;
        }

        //private bool getResponseLookupUser(XDocument reader)
        //{
        //    bool sts = true;
        //    DC.IssueBookDetails = new string[3];
        //    DC.userName = "";
        //    DC.errMsg = getResponsestring(reader, traversevalue[(int)traverse.problem]);
        //    if (DC.errMsg == "-")
        //    {
        //        DC.ItemSts = true;
        //        DC.userName = getResponsestring(reader, traversevalue[(int)traverse.username]).Replace("-", "");
        //        DC.userName += getResponsestring(reader, traversevalue[(int)traverse.username1]).Replace("-", "");
        //        // DC.userName += getResponsestring(reader, traversevalue[(int)traverse.username])

        //        DC.PatronFineAmt = getResponsestring(reader, traversevalue[(int)traverse.patronfineamt]);

        //        DC.categorycode = getResponseUserstring(reader, traversevalue[(int)traverse.categorycode], "DC.patron.categorycode");
        //        DC.Library = getResponseUserstring(reader, traversevalue[(int)traverse.library], "DC.patron.Library");

        //        DC.PhotoShow = (DC.tempPath = getResponsestring(reader, traversevalue[(int)traverse.photo])) != "" ? true : false;

        //        if (DC.PhotoShow == false)
        //        {
        //            // if needed we can add default image when image not there
        //        }

        //        int temp = 0;
        //        int.TryParse((getResponsestring(reader, traversevalue[(int)traverse.loaneditemscountvalue])), out temp);
        //        DC.BooksCheckedOut = temp;
        //        temp = 0;
        //        int.TryParse(getResponsestring(reader, traversevalue[(int)traverse.maxlimit]), out temp);
        //        DC.TotalBooksAllowed = temp.ToString();
        //        DC.ItemErr = "";
        //        if (DC.BooksCheckedOut > 0)
        //        {
        //            DC.IssueBookDetails = new string[DC.BooksCheckedOut];
        //            string[] itemid = getResponsearraystring(reader, traversevalue[(int)traverse.loaneditemitemid]);
        //            string[] title = getResponsearraystring(reader, traversevalue[(int)traverse.loaneditemtitle]);
        //            string[] duedate = getResponsearraystring(reader, traversevalue[(int)traverse.loaneditemduedate]);
        //            for (int i = 0; i < DC.BooksCheckedOut; i++)
        //            {
        //                DC.IssueBookDetails[i] = itemid[i] + ";" + duedate[i] + ";" + title[i];
        //            }
        //        }
        //        else
        //        {
        //            DC.IssueBookDetails = null;
        //        }

        //        DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
        //        return sts;
        //    }
        //    else
        //    {
        //        DC.ItemSts = false;
        //        DC.ItemErr = DC.errMsg;
        //        DC.ErrorLogFile(DC.SERVFILELOC, "64N:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
        //        sts = false;
        //    }
        //    return sts;

        //}
        private bool getResponseCheckOutItem(XDocument reader)
        {
            bool sts = true;

            try
            {
                // ✅ Server down check
                if (reader.Root != null && reader.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DC.errMsg = "Server Down.";
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;

                    string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckOutItem | Type:ReceivedServerDown | Status:{DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);

                    return false;
                }

                // 🔴 STEP 1: Check if <Problem> exists
                var problemNode = reader.Descendants()
                                        .FirstOrDefault(x => x.Name.LocalName == "Problem");

                if (problemNode != null)
                {
                    // ✅ Extract error message correctly (avoid wrong <Value>)
                    var errorValue = reader.Descendants()
                        .Where(x => x.Name.LocalName == "ProcessingErrorType")
                        .SelectMany(x => x.Descendants())
                        .FirstOrDefault(x => x.Name.LocalName == "Value" && !string.IsNullOrWhiteSpace(x.Value))
                        ?.Value;

                    if (string.IsNullOrWhiteSpace(errorValue))
                    {
                        errorValue = "Transaction failed";
                    }

                    // ❌ FAILURE
                    DC.errMsg = errorValue;
                    DC.ItemSts = false;
                    DC.ItemErr = errorValue;
                    sts = false;

                    // Log failure
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        "120:AA" + DC.dpID +
                        ":AB" + DC.ItemId +
                        ":AJ" + DC.TitleId +
                        ":AH" + DC.ItemDueDate +
                        ":AF" + DC.ItemErr +
                        ":Status" + DC.ItemSts);

                    string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckOutItem | Type:ReceivedFailFromServer | Status:{DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);

                    return false; // 🔴 STOP execution
                }

                // ✅ STEP 2: SUCCESS case (no Problem node)
                DC.errMsg = "-";
                DC.ItemSts = true;

                // Extract Due Date if available
                var dueDate = reader.Descendants()
                                    .FirstOrDefault(x => x.Name.LocalName == "DateDue")?.Value;

                DC.ItemDueDate = string.IsNullOrWhiteSpace(dueDate) ? "-" : dueDate;
                DC.ItemErr = "";

                // Log success
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "121:AA" + DC.dpID +
                    ":AB" + DC.ItemId +
                    ":AJ" + DC.TitleId +
                    ":AH" + DC.ItemDueDate +
                    ":AF" + DC.ItemErr +
                    ":Status" + DC.ItemSts);

                string successLog = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckOutItem | Type:ReceivedSuccess | Status:{DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                DC.ErrorLogFile(DC.FLOWLOGLOC, successLog);

                return true;
            }
            catch (Exception e)
            {
                DC.errMsg = "Exception";
                DC.ItemSts = false;
                DC.ItemErr = "Transaction failed.";

                DC.ErrorLogFile(DC.SERVFILELOC,
                    "12Exc:AA" + DC.dpID +
                    ":AB" + DC.ItemId +
                    ":AF" + DC.errMsg +
                    ":Status" + DC.ItemSts);

                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1011:" + e.ToString());

                return false;
            }
        }
        //private bool getResponseCheckOutItem(XDocument reader)
        //{
        //    bool sts = true;
        //    try
        //    {
        //        if (reader.Root != null && reader.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
        //        {
        //            DC.errMsg = "Server Down.";
        //            DC.ItemSts = false;
        //            DC.ItemErr = DC.errMsg;
        //            string logEntry1 = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedServerDown | Status:{ DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
        //            DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry1);

        //            return DC.ItemSts;
        //        }
        //        DC.errMsg = getResponsestring(reader, traversevalue[(int)traverse.problemissue]);
        //        if (DC.errMsg == "-")
        //        {
        //            DC.ItemSts = true;
        //            DC.ItemDueDate = getResponsestring(reader, traversevalue[(int)traverse.issduedate]);
        //            DC.ItemErr = "";
        //            DC.ErrorLogFile(DC.SERVFILELOC, "121:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
        //        }
        //        else
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = DC.errMsg;
        //            sts = false;
        //            DC.ErrorLogFile(DC.SERVFILELOC, "120:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);

        //        }
        //        //   DC.ErrorLogFile(DC.SERVFILELOC, "121:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
        //        return sts;
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Not a Valid Patron";
        //        DC.ErrorLogFile(DC.SERVFILELOC, "12Exc:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg + ":Status" + DC.ItemSts);
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1011:" + e.ToString());
        //        return false;
        //    }
        //}

        //private bool getResponseRenewItem(XmlReader reader)
        //{
        //    bool sts = true;
        //    try
        //    {
        //        while (reader.Read())
        //        {
        //            if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
        //            {
        //                sts = getSubCheckOutRenew(reader);
        //            }
        //        }
        //        DC.ErrorLogFile(DC.SERVFILELOC, "30:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr);
        //        return sts;
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Not a Valid Patron";
        //        DC.ErrorLogFile(DC.SERVFILELOC, "30:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg);
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1012:" + e.ToString());
        //        return false;
        //    }
        //}

        private bool getResponseCheckInItem(XDocument reader)
        {
            bool sts = true;

            try
            {
                // ✅ Extract directly from XML (namespace safe)
                var userIdValue = reader.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "UserIdentifierValue")?.Value;

                var itemIdValue = reader.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "ItemIdentifierValue")?.Value;

                // 🔴 STRICT BLOCK CONDITION
                if (string.IsNullOrWhiteSpace(userIdValue) || string.IsNullOrWhiteSpace(itemIdValue))
                {

                    DC.ItemSts = false;
                    DC.ItemErr = "Item is not checked out";

                    string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{itemIdValue ?? "-"} | Patronno:{userIdValue ?? "-"} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:MissingItemOrUserId | Status:{DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);

                    return false; // ❌ BLOCK
                }

                // ✅ Assign ONLY after validation
                DC.dpID = userIdValue;
                DC.ItemId = itemIdValue;

                // ✅ Continue normal processing
                DC.errMsg = getResponsestring(reader, traversevalue[(int)traverse.problemissue]);

                if (DC.errMsg == "-")
                {
                    DC.ItemSts = true;
                    DC.ItemDueDate = "";
                    DC.ItemErr = "";

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        "101:AA" + DC.dpID +
                        ":AB" + DC.ItemId +
                        ":AJ" + DC.TitleId +
                        ":BV" + DC.ItemDueDate +
                        ":AF" + DC.ItemErr +
                        ":Status" + DC.ItemSts);

                    string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedSuccess | Status:{DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);
                }
                else
                {
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    sts = false;

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        "100:AA" + DC.dpID +
                        ":AB" + DC.ItemId +
                        ":AJ" + DC.TitleId +
                        ":BV" + DC.ItemDueDate +
                        ":AF" + DC.ItemErr +
                        ":Status" + DC.ItemSts);

                    string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedFailFromServer | Status:{DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);
                }

                return sts;
            }
            catch (Exception e)
            {
                DC.errMsg = "Exception";
                DC.ItemSts = false;
                DC.ItemErr = "Transaction failed.";

                DC.ErrorLogFile(DC.SERVFILELOC,
                    "100Exc:AA" + DC.dpID +
                    ":AB" + DC.ItemId +
                    ":AF" + DC.errMsg +
                    ":Status" + DC.ItemSts);

                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1011:" + e.ToString());

                return false;
            }
        }
        //private bool getResponseCheckInItem(XDocument reader)
        //{
        //    bool sts = true;
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(DC.ItemId) || string.IsNullOrWhiteSpace(DC.dpID))
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = "Transaction failed.";
        //            string logEntry1 = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedFailedUIDMissing | Status:{ DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
        //            DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry1);
        //            return false;
        //        }

        //        //// Extract UserIdentifierValue (dpID)
        //        var userIdValue = reader.Descendants("UserIdentifierValue").FirstOrDefault()?.Value;
        //        if (!string.IsNullOrWhiteSpace(userIdValue))
        //        {
        //            DC.dpID = userIdValue;
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"Extracted UserIdentifierValue as dpID: {DC.dpID}");
        //        }
        //        else
        //        {
        //            DC.ErrorLogFile(DC.SERVFILELOC, "UserIdentifierValue (dpID) not found in XML.");
        //        }

        //        // Extract ItemIdentifierValue
        //        var itemIdValue = reader.Descendants("ItemIdentifierValue").FirstOrDefault()?.Value;


        //        DC.errMsg = getResponsestring(reader, traversevalue[(int)traverse.problemissue]);
        //        if (DC.errMsg == "-")
        //        {
        //            if (string.IsNullOrWhiteSpace(DC.ItemId) || string.IsNullOrWhiteSpace(DC.dpID))
        //            {
        //                DC.ItemSts = false;
        //                DC.ItemErr = "Transaction failed.";
        //                string logEntry1 = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedFailedUIDMissing | Status:{ DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
        //                DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry1);
        //                return false;
        //            }
        //            DC.ItemSts = true;
        //            DC.ItemDueDate = "";
        //            DC.ItemErr = "";
        //            DC.ErrorLogFile(DC.SERVFILELOC, "101:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":BV" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
        //        }
        //        else
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = DC.errMsg;
        //            sts = false;
        //            DC.ErrorLogFile(DC.SERVFILELOC, "100:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":BV" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);

        //        }
        //        // DC.ErrorLogFile(DC.SERVFILELOC, "10:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr);
        //        return sts;
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Not a Valid Patron";
        //        DC.ErrorLogFile(DC.SERVFILELOC, "100Exc:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.errMsg + ":Status" + DC.ItemSts);
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1011:" + e.ToString());
        //        return false;
        //    }
        //}

        private bool getResponseCheckInItem(XmlReader reader)
        {
            bool sts = true;
            try
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                    {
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
                                return false;
                            }
                            else if (reader.Name.Equals("DateDue"))
                            {
                                DC.ItemDueDate = reader.ReadString();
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
                            else if (reader.Name.Equals("FiscalTransactionInformation"))
                            {
                                while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("FiscalTransactionInformation")))
                                {
                                    if (reader.Name.Equals("Amount"))
                                    {
                                        while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals("Amount")))
                                        {
                                            if (reader.Name.Equals("MonetaryValue"))
                                            {
                                                DC.ItemDueDate = "Rs." + reader.ReadString();
                                            }
                                        }
                                    }
                                }
                            }
                            DC.ItemErr = "";
                            DC.ItemSts = true;

                        }
                        catch (Exception e)
                        {
                            DC.ItemErr = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                            DC.ItemSts = false;
                            DC.errMsg = "Format Error";
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC1013:" + e.ToString());
                            sts = false;
                        }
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
            DC.ErrorLogFile(DC.SERVFILELOC, "10:AB" + DC.ItemId + ":AJ" + DC.TitleId + ":BV" + DC.ItemDueDate + ":AF" + DC.ItemErr);
            return sts;
        }

        private bool getResponseLookupItem(XDocument reader)
        {
            bool sts = false;
            DC.TitleId = "-";
            if (reader.Root != null && reader.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                DC.errMsg = "Server Down or Invalid NCIP Response";
                DC.ItemSts = false;
                DC.ItemErr = DC.errMsg;
                sts = false;
                DC.ErrorLogFile(DC.SERVFILELOC, "125IW:AA" + DC.dpID + ":AB" + DC.ItemId + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
                return false;
            }
            DC.errMsg = getResponsestring(reader, traversevalue[(int)traverse.problem]);
            if (DC.errMsg == "-")
            {
                DC.TitleId = getResponsestring(reader, traversevalue[(int)traverse.title]);

                if (string.IsNullOrWhiteSpace(DC.ItemId) || string.IsNullOrWhiteSpace(DC.TitleId))
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Transaction failed.";
                    string logEntry1 = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:CheckInItem | Type:ReceivedFailedUIDMissing | Status:{ DC.ItemSts} | Error:{DC.ItemErr} | ErrMsg: {DC.errMsg}";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry1);
                    return false;
                }
                DC.CirculationStatus = getResponsestring(reader, traversevalue[(int)traverse.CirculationStatus]);
                DC.ItemSts = true;
                DC.ItemErr = "";
                sts = true;
                if (!string.IsNullOrWhiteSpace(DC.CirculationStatus) &&
                DC.CirculationStatus.Trim().Equals("On Shelf", StringComparison.OrdinalIgnoreCase))
                {
                    DC.ItemErr = "Item is not checked out, Please Contact Library Staff";
                    DC.ItemSts = false;
                    sts = false;
                    // DC.AuthorizeBook = "YNY";
                    DC.ErrorLogFile(DC.SERVFILELOC, "18Check-in skipped: Item already on shelf Err::AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
                    return false;
                }
                //DC.ItemSts = true;
                //DC.ItemErr = "";
                //DC.TitleId = getResponsestring(reader, traversevalue[(int)traverse.title]);
                DC.ErrorLogFile(DC.SERVFILELOC, "18:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
                string logEntry = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} |  Bookno:{DC.ItemId} | Patronno:{DC.dpID} | BookTitile:{DC.TitleId} | Request:LookUpItem | Type:LookupitemSuccessReceived | Status:{DC.ItemSts} | Error: {DC.ItemErr} | PatronFineAmount: {DC.ItemDueDate} | ErrMsg: {DC.errMsg}";
                DC.ErrorLogFile(DC.FLOWLOGLOC, logEntry);
            }
            else
            {
                DC.ItemSts = false;
                DC.ItemErr = DC.errMsg;
                DC.ErrorLogFile(DC.SERVFILELOC, "18N:AA" + DC.dpID + ":AB" + DC.ItemId + ":AJ" + DC.TitleId + ":AH" + DC.ItemDueDate + ":AF" + DC.ItemErr + ":Status" + DC.ItemSts);
                sts = false;
            }
            return sts;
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
                httpWebRequest.Timeout = 40000;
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