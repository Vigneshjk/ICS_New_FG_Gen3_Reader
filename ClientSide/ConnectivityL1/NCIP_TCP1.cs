using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;

namespace _2CQR
{
    public class NCIP_TCP1
    {
        private static TcpListener listener;
        private static bool listenerStarted = false;   // prevent multiple listeners
        private static readonly object ncipSendLock = new object();

        private int SERVER_PORT = 0;

        // Ports & Config
        private static string SERVER_IP => DC.dAHolder[(int)DC.dAName.SIP].Split('*')[0]; // e.g. "192.168.2.62"
        private static int CLIENT_PORT => 65534; // Local callback listener port

        public NCIP_TCP1()
        {
            xmltraverse();
        }

        // --------------------------------------------------------------------
        //  Initialize / validate TCP configuration
        // --------------------------------------------------------------------
        public bool initConnection()
        {
            try
            {
                string[] sipParts = DC.dAHolder[(int)DC.dAName.SIP].Split('*');
                string baseIp = sipParts[0];
                SERVER_PORT = sipParts.Length > 1 ? int.Parse(sipParts[1]) : 7685;

                IPAddress.Parse(baseIp); // Validate IP address format

                DC.ErrorLogFile(DC.SERVFILELOC, $"✅ TCP configuration validated: {baseIp}:{SERVER_PORT}");
                return true;
            }
            catch (Exception ex)
            {
                DC.errMsg = "Invalid TCP configuration";
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC_TCP_InitConnection:" + ex);
                return false;
            }
        }

        // --------------------------------------------------------------------
        //  Replace placeholders inside XML templates
        // --------------------------------------------------------------------
        // private string ReplaceI(string text, string type)
        private string ReplaceI(string text)
        {
            try
            {
                string result = text;

                // Extract IP & Port from configuration (e.g. 192.168.2.62*65534)
                string[] sipParts = DC.dAHolder[(int)DC.dAName.SIP].Split('*');
                string baseIp = sipParts[0];
                string fromPort = CLIENT_PORT.ToString();

                string fromSystemId = $"{baseIp}:{fromPort}";
                string toSystemId = $"{baseIp}:{SERVER_PORT}";

                result = result.Replace("<<FromSystemId>>", fromSystemId);
                result = result.Replace("<<ToSystemId>>", toSystemId);
                result = result.Replace("<<BranchCode>>", DC.dAHolder[(int)DC.dAName.SInsID]);
                result = result.Replace("<<UserId>>", DC.dpID);
                result = result.Replace("<<ItemId>>", DC.ItemId);

                return result;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNC_TCP_Replace:" + e);
                return text;
            }
        }

        // --------------------------------------------------------------------
        //  Start TCP listener to receive NCIP server callback responses
        // --------------------------------------------------------------------
        public async Task StartResponseListenerAsync()
        {
            try
            {
                // prevent multiple listeners binding to the same port
                if (listenerStarted && listener != null)
                    return;

                if (listener == null)
                {
                    listener = new TcpListener(IPAddress.Any, CLIENT_PORT);
                    // allow quick restart after crash / close
                    listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                    listener.Start();
                    listenerStarted = true;

                    DC.ErrorLogFile(DC.SERVFILELOC, $"👂 Listening for NCIP responses on port {CLIENT_PORT}");
                }

                _ = Task.Run(async () =>
                {
                    // while (true)
                    while (listenerStarted)
                    {
                        TcpClient responseClient = await listener.AcceptTcpClientAsync();
                        string remote = ((IPEndPoint)responseClient.Client.RemoteEndPoint).ToString();
                        DC.ErrorLogFile(DC.SERVFILELOC, $"Incoming NCIP response from {remote}");

                        using (NetworkStream ns = responseClient.GetStream())
                        {
                            byte[] buffer = new byte[16384];
                            int bytesRead = await ns.ReadAsync(buffer, 0, buffer.Length);

                            if (bytesRead > 0)
                            {
                                string xml = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                                DC.ErrorLogFile(DC.SERVFILELOC, "📥 Received XML:\n" + xml);

                                try
                                {
                                    XDocument xdoc = XDocument.Parse(xml);
                                    ProcessResponse(xdoc);
                                }
                                catch (Exception ex)
                                {
                                    DC.ErrorLogFile(DC.ERRFILELOC, "ParseError:" + ex);
                                }
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ListenerError:" + ex);
            }
        }

        // Optional: call this on application exit if you want a clean shutdown
        public static void StopListener()
        {
            try
            {
                listenerStarted = false;
                listener?.Stop();

                listener = null;
                DC.ErrorLogFile(DC.SERVFILELOC, "🛑 TCP listener stopped.");
            }
            catch { }
        }

        // --------------------------------------------------------------------
        //  Send NCIP message via TCP
        // --------------------------------------------------------------------
        public async Task<bool> SendMsgAsync(string type)
        {
            bool sts = false;

            // 🔒 ENSURE ONLY ONE NCIP REQUEST AT A TIME
            lock (ncipSendLock)
            {
                try
                {
                    if (!initConnection())
                        return false;

                    // ✅ Start listener FIRST (callback mode)
                    StartResponseListenerAsync().GetAwaiter().GetResult();

                    string filePath = Path.Combine("St8", type + ".txt");
                    if (!File.Exists(filePath))
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Template Missing: " + filePath);
                        return false;
                    }

                    string xmlTemplate = File.ReadAllText(filePath);
                    string xml = ReplaceI(xmlTemplate);   // no type needed
                    byte[] xmlBytes = Encoding.UTF8.GetBytes(xml + "\r\n");

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"🔐 NCIP LOCK ACQUIRED | Sending {type}");

                    using (TcpClient client = new TcpClient())
                    {
                        DC.ErrorLogFile(DC.SERVFILELOC,
                            $"⏳ Connecting to {SERVER_IP}:{SERVER_PORT}");

                        // ⏱ Timeout-safe connect
                        var connectTask = client.ConnectAsync(
                            IPAddress.Parse(SERVER_IP), SERVER_PORT);

                        if (!connectTask.Wait(5000))
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"⛔ Connect timeout to {SERVER_IP}:{SERVER_PORT}");
                            return false;
                        }

                        if (!client.Connected)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"❌ TCP connect failed {SERVER_IP}:{SERVER_PORT}");
                            return false;
                        }

                        DC.ErrorLogFile(DC.SERVFILELOC,
                            $"✅ Connected to {SERVER_IP}:{SERVER_PORT}");

                        using (NetworkStream stream = client.GetStream())
                        {
                            stream.Write(xmlBytes, 0, xmlBytes.Length);
                            stream.Flush();

                            DC.ErrorLogFile(DC.SERVFILELOC,
                                $"📤 Sent XML ({xmlBytes.Length} bytes)\n{xml}");
                        }
                    }

                    // ⏳ WAIT FOR CALLBACK RESPONSE
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        "⏳ Waiting for LMS callback response (8s)");

                    Task.Delay(8000).Wait();

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"🔓 NCIP LOCK RELEASED | {type}");

                    sts = true;
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC,
                        "❌ SendMsgAsync Error: " + ex);
                    sts = false;
                }
            }

            return sts;
        }

        //public async Task<bool> SendMsgAsync(string type)
        //{
        //    bool sts = false;
        //    try
        //    {
        //        if (!initConnection())
        //            return false;

        //        await StartResponseListenerAsync(); // Ensure listener is active

        //        string filePath = Path.Combine("St8/", type + ".txt");
        //        if (!File.Exists(filePath))
        //        {
        //            DC.ErrorLogFile(DC.ERRFILELOC, "Template Missing: " + filePath);
        //            return false;
        //        }

        //        string xmlTemplate = File.ReadAllText(filePath);
        //        //  string xml = ReplaceI(xmlTemplate, type);
        //        string xml = ReplaceI(xmlTemplate);

        //        byte[] xmlBytes = Encoding.UTF8.GetBytes(xml + "\r\n");

        //        using (TcpClient client = new TcpClient())
        //        {
        //            // Log connection attempt
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"⏳ Attempting TCP connection to {SERVER_IP}:{SERVER_PORT}...");

        //            // Connection timeout logic (5 seconds)
        //            var connectTask = client.ConnectAsync(IPAddress.Parse(SERVER_IP), SERVER_PORT);
        //            var timeoutTask = Task.Delay(5000); // 5 seconds timeout

        //            var completed = await Task.WhenAny(connectTask, timeoutTask);

        //            if (completed == timeoutTask)
        //            {
        //                DC.ErrorLogFile(DC.ERRFILELOC, $"⛔ Connection Timeout: Unable to connect to {SERVER_IP}:{SERVER_PORT} within 5 seconds.");
        //                return false;
        //            }

        //            if (!client.Connected)
        //            {
        //                DC.ErrorLogFile(DC.ERRFILELOC, $"❌ TCP Connection Failed: {SERVER_IP}:{SERVER_PORT} not reachable.");
        //                return false;
        //            }

        //            DC.ErrorLogFile(DC.SERVFILELOC, $"✅ TCP Connection Established: {SERVER_IP}:{SERVER_PORT}");

        //            // Send XML over stream
        //            using (NetworkStream stream = client.GetStream())
        //            {
        //                try
        //                {
        //                    await stream.WriteAsync(xmlBytes, 0, xmlBytes.Length);
        //                    await stream.FlushAsync();
        //                    DC.ErrorLogFile(DC.SERVFILELOC, $"📤 Sent XML ({xmlBytes.Length} bytes):\n{xml}");
        //                }
        //                catch (IOException ioEx)
        //                {
        //                    DC.ErrorLogFile(DC.ERRFILELOC, $"⚠️ NetworkStream IO Error while sending: {ioEx}");
        //                    return false;
        //                }
        //            }
        //        }

        //        // Wait for LMS callback response (via listener)
        //        DC.ErrorLogFile(DC.SERVFILELOC, "⏳ Waiting for LMS response (up to 8 seconds)...");
        //        await Task.Delay(8000);
        //        DC.ErrorLogFile(DC.SERVFILELOC, "⌛ Response wait period complete.");

        //        sts = true;
        //    }
        //    catch (SocketException se)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"⚠️ SocketException: {se.SocketErrorCode} - {se.Message}");
        //        sts = false;
        //    }
        //    catch (TimeoutException te)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"⏰ TimeoutException: {te.Message}");
        //        sts = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "❌ SendMsgError:" + ex);
        //        sts = false;
        //    }

        //    return sts;
        //}

        // --------------------------------------------------------------------
        //  Wrapper for backward compatibility (sync call)
        // --------------------------------------------------------------------
        public bool sendMsg(string type)
        {
            try
            {
                // Call async method synchronously
                return SendMsgAsync(type).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "sendMsg Wrapper Error:" + ex);
                return false;
            }
        }

        // --------------------------------------------------------------------
        //  Parse received NCIP response
        // --------------------------------------------------------------------
        private void ProcessResponse(XDocument xdoc)
        {
            try
            {
                string root = xdoc.Root?.Elements()?.FirstOrDefault()?.Name.LocalName ?? "Unknown";
                DC.ErrorLogFile(DC.SERVFILELOC, $"Response Type Detected: {root}");

                switch (root)
                {
                    case "LookupUserResponse": HandleLookupUserResponse(xdoc); break;
                    case "LookupItemResponse": HandleLookupItemResponse(xdoc); break;
                    case "CheckOutItemResponse": HandleCheckOutResponse(xdoc); break;
                    case "CheckInItemResponse": HandleCheckInResponse(xdoc); break;
                    case "RenewItemResponse": HandleRenewResponse(xdoc); break;
                    default:
                        DC.ErrorLogFile(DC.SERVFILELOC, "⚠️ Unknown response type.");
                        break;
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ProcessResponseError:" + ex);
            }
        }

        // --------------------------------------------------------------------
        //  Response handlers
        // --------------------------------------------------------------------
        private void HandleLookupUserResponse(XDocument xdoc)
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "📥 LookupUserResponse received:\n" + xdoc);  // RAW XML LOG

                // Reset data
                DC.IssueBookDetails = new string[0];
                DC.OverdueBookDetails = new string[0];
                DC.userName = string.Empty;
                DC.ItemErr = "-";
                DC.ItemSts = false;

                //
                // STEP 1 — SERVER CHECK
                //
                if (xdoc.Root != null && xdoc.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DC.errMsg = "Server Down.";
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP1 ServerDown | rawValueFound={xdoc.Root.Value}");
                    return;
                }

                //
                // STEP 2 — PROBLEM CHECK
                //
                if (xdoc.Descendants("Problem").Any())
                {
                    DC.errMsg = getResponsestring(xdoc, traversevalue[(int)traverse.problem]);

                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP2 ProblemDetected | ProblemDetail='{DC.errMsg}'");

                    if (string.IsNullOrWhiteSpace(DC.errMsg) || DC.errMsg == "-")
                        DC.errMsg = "Unknown User Error";

                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP2A ProblemFinal | ItemErr='{DC.ItemErr}'");
                    return;
                }

                //
                // STEP 3 — USERNAME EXTRACTION
                //
                string given = getResponsestring(xdoc, traversevalue[(int)traverse.username]);
                string surname = getResponsestring(xdoc, traversevalue[(int)traverse.username1]);
                string unstructured = getResponsestring(xdoc, traversevalue[(int)traverse.username_unstructured]);

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP3 UsernameRaw | given='{given}' | surname='{surname}' | unstructured='{unstructured}'");

                DC.userName = $"{given} {surname}".Replace("-", "").Trim();

                if (string.IsNullOrWhiteSpace(DC.userName))
                    DC.userName = unstructured;

                if (string.IsNullOrWhiteSpace(DC.userName) || DC.userName == "-")
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "User does not exist.";
                    DC.errMsg = DC.ItemErr;
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP3A UsernameFail | UserNameEmpty={DC.userName}");
                    return;
                }

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP3B UsernameOK | FinalUserName='{DC.userName}'");

                DC.ItemSts = true;
                DC.ItemErr = "-";

                //
                // STEP 4 — FINE CHECK
                //
                DC.PatronFineAmt = getResponsestring(xdoc, traversevalue[(int)traverse.patronfineamt]);
                if (string.IsNullOrWhiteSpace(DC.PatronFineAmt) || DC.PatronFineAmt == "-")
                    DC.PatronFineAmt = "Rs:0.00";

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP4 FineStatus | PatronFineAmt='{DC.PatronFineAmt}'");

                //
                // STEP 5 — LOAN COUNT
                //
                int.TryParse(getResponsestring(xdoc, traversevalue[(int)traverse.loaneditemscountvalue]), out int booksCheckedOut);
                DC.BooksCheckedOut = booksCheckedOut;

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP5 BooksCheckedOut | Count={DC.BooksCheckedOut}");

                //
                // STEP 6 — LOANED ITEMS PROCESSING
                //
                if (DC.BooksCheckedOut > 0)
                {
                    var issued = new List<string>();
                    var overdue = new List<string>();

                    string[] itemid = getResponsearraystring(xdoc, traversevalue[(int)traverse.loaneditemitemid]);
                    string[] title = getResponsearraystring(xdoc, traversevalue[(int)traverse.loaneditemtitle]);
                    string[] duedate = getResponsearraystring(xdoc, traversevalue[(int)traverse.loaneditemduedate]);

                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP6 LoanItemsRaw | Ids={itemid.Length} | Titles={title.Length} | DueDates={duedate.Length}");

                    for (int i = 0; i < Math.Min(DC.BooksCheckedOut, itemid.Length); i++)
                    {
                        //string id = itemid[i] ?? "0";
                        //string t = title[i] ?? "-";
                        //string dd = duedate[i] ?? "1900-01-01";
                        string id = itemid[i];
                        string t = title[i];
                        string dd = duedate[i];


                        if (DateTime.TryParse(dd, out DateTime dueDateParsed))
                        {
                            string formattedDate = dueDateParsed.ToString("dd-MM-yyyy");
                            string entry = $"{id};{formattedDate};{t}";

                            if (dueDateParsed.Date < DateTime.Now.Date)
                            {
                                overdue.Add(entry);
                                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP6A OVERDUE | {entry}");
                            }
                            else
                            {
                                issued.Add(entry);
                                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | LookupUser | STEP6B CURRENT | {entry}");
                            }
                        }
                    }

                    DC.IssueBookDetails = issued.ToArray();
                    DC.OverdueBookDetails = overdue.ToArray();
                }

                //
                // STEP 7 — SUCCESS FINAL LOG
                //
                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | LookupUser | STEP7 SUCCESS | User='{DC.userName}' | BooksOut={DC.BooksCheckedOut} | Fine={DC.PatronFineAmt}");

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"⛔ HandleLookupUserResponse Error: {ex}");
            }
        }

        private void HandleLookupItemResponse(XDocument xdoc)
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "📥 LookupItemResponse received:\n" + xdoc.ToString());

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP0 START LookupItem handling");

                // Reset state
                DC.TitleId = "-";
                DC.CirculationStatus = "-";
                DC.ItemErr = "-";
                DC.ItemSts = false;

                //
                // STEP 1 — SERVER CHECK
                //
                if (xdoc.Root != null && xdoc.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DC.errMsg = "Server Down";
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;

                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP1 ServerDown detected | RawValue={xdoc.Root.Value}");
                    return;
                }

                //
                // STEP 2 — PROBLEM DETECTION
                //
                bool hasProblem = xdoc.Descendants("Problem").Any();

                if (hasProblem)
                {
                    DC.errMsg = getResponsestring(xdoc, traversevalue[(int)traverse.problem]);
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP2 Problem found | ProblemDetail='{DC.errMsg}'");

                    if (string.IsNullOrWhiteSpace(DC.errMsg) || DC.errMsg == "-")
                        DC.errMsg = "Unknown item error";

                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    DC.TitleId = "";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP2A Problem Finalized | Status={DC.ItemSts} | ItemErr='{DC.ItemErr}'");
                    return;
                }

                //
                // STEP 3 — TITLE FETCH
                //
                DC.TitleId = getResponsestring(xdoc, traversevalue[(int)traverse.title]);
                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP3 TitleRaw | Title='{DC.TitleId}'");

                // if not available in BibliographicDescription
                if (string.IsNullOrWhiteSpace(DC.TitleId) || DC.TitleId == "-")
                {
                    // fallback: maybe LMS returns Title in different field
                    DC.TitleId = getResponsestring(xdoc, "Title");

                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP3A TitleFallback | Title='{DC.TitleId}'");
                }

                if (string.IsNullOrWhiteSpace(DC.TitleId) || DC.TitleId == "-")
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Title not found";

                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP3B ERROR Title Missing | Status={DC.ItemSts}");
                    return;
                }

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP3C Title OK | Title='{DC.TitleId}'");

                //
                // STEP 4 — CIRCULATION STATUS
                //
                DC.CirculationStatus = getResponsestring(xdoc, traversevalue[(int)traverse.CirculationStatus]);

                DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP4 CirculationRaw | CirculationStatus='{DC.CirculationStatus}'");

                //
                // STEP 4A — If status missing
                //
                if (string.IsNullOrWhiteSpace(DC.CirculationStatus) || DC.CirculationStatus == "-")
                {
                    DC.CirculationStatus = "-";
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP4A CirculationFallback | Final='{DC.CirculationStatus}'");
                }

                //
                // STEP 5 — STATUS LOGIC
                //
                if (DC.CirculationStatus.Equals("Issued", StringComparison.OrdinalIgnoreCase))
                {
                    DC.ItemSts = true;
                   // DC.ItemErr = "Item is currently issued";

                    // Try reading borrower
                    string borrower = getResponsestring(xdoc, "ItemTransaction,CurrentBorrower,UserId,UserIdentifierValue");
                    DC.ErrorLogFile(DC.FLOWLOGLOC, $"{DateTime.Now} | STEP5A IssuedBook | Borrower={borrower}");

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | Bookno:{DC.ItemId} | Title:{DC.TitleId} | Status=ISSUED | Borrower:{borrower}");
                }
                else if (DC.CirculationStatus.Equals("Available", StringComparison.OrdinalIgnoreCase))
                {
                    DC.ItemSts = true;
                    DC.ItemErr = "-";

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP5B AvailableBook | Bookno:{DC.ItemId} | Title:{DC.TitleId}");
                }
                else
                {
                    DC.ItemSts = true;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP5C OtherStatus | Bookno:{DC.ItemId} | Title:{DC.TitleId} | CirculationStatus={DC.CirculationStatus}");
                }

                //
                // STEP 6 — SUCCESS FINAL
                //
                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP6 SUCCESS | Bookno:{DC.ItemId} | Title:{DC.TitleId} | Circulation:{DC.CirculationStatus} | Status:{DC.ItemSts}");
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "⛔ HandleLookupItemResponse Error: " + ex);
            }
        }

        private void HandleCheckOutResponse(XDocument xdoc)
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "📥 CheckOutItemResponse received:\n" + xdoc.ToString());

                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP0 START CheckOut");

                // Reset defaults
                DC.ItemSts = false;
                DC.ItemErr = "-";

                // -------------------------------------------------
                // STEP 1 — SERVER DOWN CHECK
                // -------------------------------------------------
                if (xdoc.Root != null &&
                    xdoc.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DC.ItemErr = "Server Down.";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP1 ServerDown");

                    return;
                }

                // -------------------------------------------------
                // STEP 2 — PROBLEM CHECK (PASS-THROUGH)
                // -------------------------------------------------
                if (xdoc.Descendants("Problem").Any())
                {
                    // ✅ EXACT LMS MESSAGE
                    DC.ItemErr = getResponsestring(xdoc, "Problem,ProblemDetail");

                    if (string.IsNullOrWhiteSpace(DC.ItemErr) || DC.ItemErr == "-")
                        DC.ItemErr = "Checkout failed";

                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP2 LMS Problem | Message='{DC.ItemErr}'");

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"120:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:Status{DC.ItemSts}");

                    return;
                }

                // -------------------------------------------------
                // STEP 3 — SUCCESS CHECKOUT
                // -------------------------------------------------
                DC.ItemSts = true;
                DC.ItemErr = "-";

                // Due date (if provided)
                DC.ItemDueDate = getResponsestring(xdoc, traversevalue[(int)traverse.issduedate]);
                if (DC.ItemDueDate == "-")
                    DC.ItemDueDate = "";

                // Circulation status
                string circ = getResponsestring(xdoc, traversevalue[(int)traverse.CirculationStatus]);
                if (!string.IsNullOrWhiteSpace(circ) && circ != "-")
                    DC.CirculationStatus = circ;

                // Borrower confirmation (optional)
                string borrower = getResponsestring(xdoc, "UserId,UserIdentifierValue");

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"121:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:Status{DC.ItemSts}");

                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP3 SUCCESS | Patron:{DC.dpID} | Book:{DC.ItemId} | Due:{DC.ItemDueDate}");
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Checkout failed due to exception.";
                DC.ItemSts = false;

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"12Exc:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}:Status{DC.ItemSts}");

                DC.ErrorLogFile(DC.ERRFILELOC,
                    "⛔ HandleCheckOutResponse Error: " + ex);
            }
        }

        private void HandleCheckInResponse(XDocument xdoc)
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "📥 CheckInItemResponse received:\n" + xdoc.ToString());

                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP0 START CheckIn");

                // Default reset
                DC.ItemSts = false;
                DC.ItemErr = "-";

                // -------------------------------------------------
                // STEP 1 — SERVER DOWN CHECK
                // -------------------------------------------------
                if (xdoc.Root != null &&
                    xdoc.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DC.ItemErr = "Server Down.";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP1 ServerDown");

                    return;
                }

                // -------------------------------------------------
                // STEP 2 — PROBLEM CHECK (EXACT LMS MESSAGE)
                // -------------------------------------------------
                if (xdoc.Descendants("Problem").Any())
                {
                    // ✅ EXACT LMS ProblemDetail
                    DC.ItemErr = getResponsestring(xdoc, "Problem,ProblemDetail");

                    if (string.IsNullOrWhiteSpace(DC.ItemErr) || DC.ItemErr == "-")
                        DC.ItemErr = "Check-in failed";

                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP2 LMS Problem | Message='{DC.ItemErr}'");

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"100Fail:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}:Status{DC.ItemSts}");

                    return;
                }

                // -------------------------------------------------
                // STEP 3 — SUCCESS CHECK-IN
                // -------------------------------------------------
                DC.ItemSts = true;
                DC.ItemErr = "";
                DC.ItemDueDate = "";   // cleared on return

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"101Success:AA{DC.dpID}:AB{DC.ItemId}:Status{DC.ItemSts}");

                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP3 SUCCESS | Book:{DC.ItemId}");
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Check-in failed due to exception.";
                DC.ItemSts = false;

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"100Exc:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}:Status{DC.ItemSts}");

                DC.ErrorLogFile(DC.ERRFILELOC,
                    "⛔ HandleCheckInResponse Error: " + ex);
            }
        }

        private void HandleRenewResponse(XDocument xdoc)
        {
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "📥 RenewItemResponse received:\n" + xdoc.ToString());

                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP0 START Renew");

                // Reset defaults
                DC.ItemSts = false;
                DC.ItemErr = "-";

                // -------------------------------------------------
                // STEP 1 — SERVER DOWN CHECK
                // -------------------------------------------------
                if (xdoc.Root != null &&
                    xdoc.Root.Value.IndexOf("It works!", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DC.ItemErr = "Server Down.";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP1 ServerDown");

                    return;
                }

                // -------------------------------------------------
                // STEP 2 — PROBLEM CHECK (EXACT LMS MESSAGE)
                // -------------------------------------------------
                if (xdoc.Descendants("Problem").Any())
                {
                    // ✅ EXACT LMS MESSAGE
                    DC.ItemErr = getResponsestring(xdoc, "Problem,ProblemDetail");

                    if (string.IsNullOrWhiteSpace(DC.ItemErr) || DC.ItemErr == "-")
                        DC.ItemErr = "Renew failed";

                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now} | STEP2 LMS Problem | Message='{DC.ItemErr}'");

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"130Fail:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:Status{DC.ItemSts}");

                    return;
                }

                // -------------------------------------------------
                // STEP 3 — SUCCESS RENEW
                // -------------------------------------------------
                DC.ItemSts = true;
                DC.ItemErr = "-";

                // New due date
                DC.ItemDueDate = getResponsestring(xdoc, traversevalue[(int)traverse.issduedate]);
                if (DC.ItemDueDate == "-")
                    DC.ItemDueDate = "";

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"131Success:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:Status{DC.ItemSts}");

                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    $"{DateTime.Now} | STEP3 SUCCESS | Book:{DC.ItemId} | NewDue:{DC.ItemDueDate}");
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Renew failed due to exception.";
                DC.ItemSts = false;

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"130Exc:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}:Status{DC.ItemSts}");

                DC.ErrorLogFile(DC.ERRFILELOC,
                    "⛔ HandleRenewResponse Error: " + ex);
            }
        }

        // --------------------------------------------------------------------
        //  XML traversal helpers
        // --------------------------------------------------------------------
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
                var token = read.Descendants(ns1 + values[i]).Select(r => r);
                foreach (var s in token)
                {
                    returnvalue += (s.Value ?? "").Trim() + ";";
                }
            }
            else if (values.Length == 1)
            {
                var token = reader.Descendants(ns1 + values[0]).Select(r => r);
                foreach (var s in token)
                {
                    returnvalue += (s.Value ?? "").Trim() + ";";
                }
            }
            return returnvalue.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private string getResponsestring(XDocument reader, string value)
        {
            string returnvalue = "-";
            if (string.IsNullOrWhiteSpace(value))
                return "-";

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
                returnvalue = read.Descendants(ns1 + values[i]).FirstOrDefault()?.Value;
            }
            else if (values.Length == 1)
            {
                returnvalue = reader.Descendants(ns1 + values[0]).FirstOrDefault()?.Value;
            }
            return returnvalue == null ? "-" : returnvalue;
        }

        // --------------------------------------------------------------------
        //  Traverse enum / mapping
        // --------------------------------------------------------------------
        private enum traverse
        {
            username_unstructured,
            username,
            username1,
            patronfineamt,
            patronfineamt_alt,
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

        private static string[] traversevalue = new string[52];

        private void xmltraverse()
        {
            switch (DC.dAHolder[(int)DC.dAName.MeansOfComm])
            {
                case "NCIP_TCP":
                    traversevalue[(int)traverse.username_unstructured] = "NameInformation,PersonalNameInformation,UnstructuredPersonalUserName";
                    traversevalue[(int)traverse.username] = "NameInformation,PersonalNameInformation,StructuredPersonalUserName,GivenName";
                    traversevalue[(int)traverse.username1] = "NameInformation,PersonalNameInformation,StructuredPersonalUserName,Surname";
                    traversevalue[(int)traverse.patronfineamt] = "UserPrivilege,UserPrivilegeFee,Amount,MonetaryValue";//total fine
                    traversevalue[(int)traverse.patronfineamt_alt] = "UserFiscalAccount,AccountBalance,MonetaryValue";//book per fine
                    traversevalue[(int)traverse.problem] = "Problem,ProblemDetail";
                    traversevalue[(int)traverse.loaneditemscountvalue] = "LoanedItemsCount,LoanedItemCountValue";
                    traversevalue[(int)traverse.loaneditemitemid] = "LoanedItem,ItemId,ItemIdentifierValue";
                    traversevalue[(int)traverse.loaneditemtitle] = "LoanedItem,Title";
                    traversevalue[(int)traverse.loaneditemduedate] = "LoanedItem,DateDue";
                    // CirculationStatus for LookupItem / CheckOutItem lives under ItemOptionalFields
                    traversevalue[(int)traverse.CirculationStatus] = "ItemOptionalFields,CirculationStatus";
                    traversevalue[(int)traverse.issduedate] = "DateDue";
                    traversevalue[(int)traverse.title] = "ItemOptionalFields,BibliographicDescription,Title";
                    traversevalue[(int)traverse.problemissue] = "Problem,ProcessingError,ProcessingErrorType,Value";
                    break;
                default:
                    break;
            }
        }
    }
}
