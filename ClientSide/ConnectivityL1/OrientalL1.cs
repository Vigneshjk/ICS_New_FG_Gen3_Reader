using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace _2CQR
{
    public class OrientalL1
    {     
        private readonly string baseUrl = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];
        //  "1*https://portal.vmedulife.com/api/library/libraryPublicIntegration.php";

        // ⚠️ Ideally load from config
        private readonly string secretKey = DC.dAHolder[(int)DC.dAName.SInsID];
        //"jtzTXK2aZ3v7tHSTXQJ8tlKKvKmUaQkB";
        private static string BaseUrl
        {
            get
            {
                return DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];
            }
        }

        // ---------------- LOOKUP ITEM ----------------
        public string LookUpItem(string accessionText)
        {
            DC.ErrorLogFile(DC.SERVFILELOC,
    $"===== LookupItem START | Accession:{accessionText} =====");

            if (string.IsNullOrWhiteSpace(accessionText))
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "Oriental LookupItem: Empty accession number");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string json =
                    "{ \"AccessionDetails\": \"" + accessionText + "\" }\n";

                string base64Data =
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "LookupItem JSON   : " + json);

                DC.ErrorLogFile(DC.SERVFILELOC,
                    "LookupItem Base64: " + base64Data);

                string boundary =
                    "------------------------" + DateTime.Now.Ticks.ToString("x");

                HttpWebRequest request =
                    (HttpWebRequest)WebRequest.Create(baseUrl);

                request.Method = "POST";
                request.ContentType =
                    "multipart/form-data; boundary=" + boundary;
                request.KeepAlive = true;

                StringBuilder body = new StringBuilder();

                void AppendField(string name, string value)
                {
                    body.Append("--").Append(boundary).Append("\r\n");
                    body.Append($"Content-Disposition: form-data; name=\"{name}\"")
                        .Append("\r\n");
                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
                    body.Append(value).Append("\r\n");
                }

                AppendField("library_public_getResourceDetails", "true");
                AppendField("data", base64Data);
                AppendField("secretKey", secretKey);

                body.Append("--").Append(boundary).Append("--\r\n");

                string requestBody = body.ToString();

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    "===== ORIENTAL LOOKUPITEM REQUEST =====\n" +
                    "JSON   : " + json +
                    "BASE64 : " + base64Data + "\n" +
                    requestBody +
                    "\n======================================");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);
                request.ContentLength = bodyBytes.Length;

                using (Stream rs = request.GetRequestStream())
                {
                    rs.Write(bodyBytes, 0, bodyBytes.Length);
                }

                using (HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse())
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        "Oriental LookupItem Raw Response: " + responseText);

                    JObject obj = JObject.Parse(responseText);

                    // =====================================================
                    // 🔹 STATUS FAIL CHECK (ONLY ADDITION)
                    // =====================================================
                    string status = obj["status"]?.ToString() ?? "";
                    string message = obj["message"]?.ToString() ?? "";
                    DC.ErrorLogFile(DC.SERVFILELOC,
     $"LookupItem Status:{status} | Message:{message}");

                    if (status.ToLower() == "fail")
                    {
                        DC.errMsg = message;
                        DC.TitleId = "Item Not Found";
                        DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupItem Failed: " + message + "UI error Msg" + DC.TitleId);
                        return "false";
                    }


                    // =================================================
                    // 🔹 Extract data (UNCHANGED)
                    // =================================================
                    JToken dataNode = obj["data"]?.FirstOrDefault();

                    if (dataNode == null)
                    {
                        DC.ErrorLogFile(
                            DC.ERRFILELOC,
                            "Oriental LookupItem: No data returned");
                        return "false";
                    }

                    string title =
                        (obj["data"] as JObject)?
                            .Properties()
                            .FirstOrDefault()?
                            .Value?["title"]?
                            .ToString() ?? "";

                    DC.TitleId = title;

                    string circulationStatus =
                        (obj["data"] as JObject)?
                            .Properties()
                            .FirstOrDefault()?
                            .Value?["resource_status"]?
                            .ToString() ?? ""; //isIssued

                    DC.circulationStatus = circulationStatus;
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"LookupItem Parsed | Title:{DC.TitleId} | Circulation:{DC.circulationStatus}");

                   
                    DC.ErrorLogFile(DC.SERVFILELOC,
     $"LookupItem SUCCESS | Accession:{accessionText} | Title:{DC.TitleId}");

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        "===== LookupItem END =====");

                    return "Success";
                }
            }
            catch (WebException wex)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "Oriental WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "Oriental LookupItem Exception: " + ex);
                return "false";
            }
        }
        public static List<PolicyItem> GetAllPolicies(string patronid)
        {
            List<PolicyItem> policies = new List<PolicyItem>();

            DC.ErrorLogFile(DC.SERVFILELOC,
                $"===== GetAllPolicies START | Patron:{patronid} =====");

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // =====================================================
                // JSON → Base64
                // =====================================================
                string json = "{ \"userId\": \"" + patronid + "\" }\n";

                string base64Data =
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

                DC.ErrorLogFile(DC.SERVFILELOC,
                    "GetAllPolicies JSON:\n" + json +
                    "\nGetAllPolicies Base64:\n" + base64Data);

                // =====================================================
                // Multipart boundary
                // =====================================================
                string boundary =
                    "------------------------" + DateTime.Now.Ticks.ToString("x");

                HttpWebRequest request =
                    (HttpWebRequest)WebRequest.Create(BaseUrl);

                request.Method = "POST";
                request.ContentType =
                    "multipart/form-data; boundary=" + boundary;
                request.KeepAlive = true;

                StringBuilder body = new StringBuilder();

                void AppendField(string name, string value)
                {
                    body.Append("--").Append(boundary).Append("\r\n");
                    body.Append($"Content-Disposition: form-data; name=\"{name}\"")
                        .Append("\r\n");
                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
                    body.Append(value).Append("\r\n");
                }

                AppendField("library_public_getAllPolicyDetails", "true");
                AppendField("data", base64Data);
                AppendField("secretKey", DC.dAHolder[(int)DC.dAName.SInsID]);

                body.Append("--").Append(boundary).Append("--\r\n");

                string requestBody = body.ToString();

                // =====================================================
                // REQUEST LOG
                // =====================================================
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "===== GET ALL POLICIES REQUEST =====\n" +
                    "URL        : " + BaseUrl + "\n" +
                    "Method     : POST\n" +
                    "ContentType: " + request.ContentType + "\n" +
                    "Boundary   : " + boundary + "\n\n" +
                    "BODY:\n" + requestBody +
                    "\n==================================");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);
                request.ContentLength = bodyBytes.Length;

                using (Stream rs = request.GetRequestStream())
                {
                    rs.Write(bodyBytes, 0, bodyBytes.Length);
                }

                // =====================================================
                // RESPONSE
                // =====================================================
                using (HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse())
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        "ALL POLICY RESPONSE:\n" + responseText);

                    JObject root = JObject.Parse(responseText);
                    JObject dataObj = root["data"] as JObject;

                    string status = root["status"]?.ToString() ?? "";

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"GetAllPolicies Status:{status} | DataPresent:{dataObj != null}");

                    if (dataObj == null)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "GetAllPolicies: Data object NULL");
                        return policies;
                    }

                    // =====================================================
                    // CLEAR POLICY MAP
                    // =====================================================
                    DC.PolicyLimitMap.Clear();

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        "PolicyLimitMap cleared");

                    // =====================================================
                    // PARSE POLICIES
                    // =====================================================
                    foreach (var prop in dataObj.Properties())
                    {
                        string policyId = prop.Name;

                        int resourceLimit = 0;
                        int.TryParse(
                            prop.Value["NumberOfResources"]?.ToString(),
                            out resourceLimit
                        );

                        string name =
                            prop.Value["name"]?
                                .ToString()
                                .Replace("\n", " ")
                                .Trim();

                        string days = prop.Value["NumberOfDays"]?.ToString();
                        string fine = prop.Value["PerDayFine"]?.ToString();

                        policies.Add(new PolicyItem
                        {
                            PolicyId = policyId,
                            name = name,
                            NumberOfDays = days,
                            PerDayFine = fine,
                            NumberOfResources = resourceLimit.ToString()
                        });

                        // Dictionary<string,int>
                        DC.PolicyLimitMap[policyId] = resourceLimit;

                        DC.ErrorLogFile(DC.SERVFILELOC,
                            $"Policy Parsed | Id:{policyId} | Name:{name} | Days:{days} | Fine:{fine} | Limit:{resourceLimit}");
                    }

                    // =====================================================
                    // FINAL SUMMARY
                    // =====================================================
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"Total Policies Loaded:{policies.Count}");

                    foreach (var kv in DC.PolicyLimitMap)
                    {
                        DC.ErrorLogFile(DC.SERVFILELOC,
                            $"PolicyLimitMap → {kv.Key} = {kv.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "GetAllPolicies Exception: " + ex);
            }

            DC.ErrorLogFile(DC.SERVFILELOC,
                "===== GetAllPolicies END =====");

            return policies;
        }

        //lastly working
        //        public static List<PolicyItem> GetAllPolicies(string patronid)
        //        {
        //            DC.ErrorLogFile(DC.SERVFILELOC,
        //$"===== GetAllPolicies START | Patron:{patronid} =====");

        //            List<PolicyItem> policies = new List<PolicyItem>();

        //            try
        //            {
        //                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        //                string json = "{ \"userId\": \"" + patronid + "\" }\n";

        //                string base64Data =
        //                    Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

        //                string boundary =
        //                    "------------------------" + DateTime.Now.Ticks.ToString("x");
        //                DC.ErrorLogFile(DC.SERVFILELOC,
        //                "GetAllPolicies JSON:\n" + json +
        //                "\nGetAllPolicies Base64:\n" + base64Data);

        //                HttpWebRequest request =
        //                    (HttpWebRequest)WebRequest.Create(BaseUrl);

        //                request.Method = "POST";
        //                request.ContentType =
        //                    "multipart/form-data; boundary=" + boundary;
        //                request.KeepAlive = true;

        //                StringBuilder body = new StringBuilder();

        //                void AppendField(string name, string value)
        //                {
        //                    body.Append("--").Append(boundary).Append("\r\n");
        //                    body.Append($"Content-Disposition: form-data; name=\"{name}\"")
        //                        .Append("\r\n");
        //                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
        //                    body.Append(value).Append("\r\n");
        //                }

        //                AppendField("library_public_getAllPolicyDetails", "true");
        //                AppendField("data", base64Data);
        //                AppendField("secretKey", DC.dAHolder[(int)DC.dAName.SInsID]);

        //                body.Append("--").Append(boundary).Append("--\r\n");

        //                byte[] bodyBytes = Encoding.UTF8.GetBytes(body.ToString());
        //                request.ContentLength = bodyBytes.Length;
        //                // Log multipart body (human readable)
        //                DC.ErrorLogFile(DC.SERVFILELOC,
        //                    "Get Policy Request Body:\n" + body.ToString());
        //                using (Stream rs = request.GetRequestStream())
        //                {
        //                    rs.Write(bodyBytes, 0, bodyBytes.Length);
        //                }

        //                using (HttpWebResponse response =
        //                    (HttpWebResponse)request.GetResponse())
        //                using (StreamReader reader =
        //                    new StreamReader(response.GetResponseStream()))
        //                {
        //                    string responseText = reader.ReadToEnd();

        //                    DC.ErrorLogFile(
        //                        DC.SERVFILELOC,
        //                        "ALL POLICY RESPONSE:\n" + responseText);

        //                    JObject root = JObject.Parse(responseText);
        //                    JObject dataObj = root["data"] as JObject;

        //                    if (dataObj == null)
        //                        return policies;

        //                    // ✅ CLEAR ONCE
        //                    DC.PolicyLimitMap.Clear();

        //                    DC.PolicyLimitMap.Clear();

        //                    foreach (var prop in dataObj.Properties())
        //                    {
        //                        string policyId = prop.Name;

        //                        int resourceLimit = 0;
        //                        int.TryParse(
        //                            prop.Value["NumberOfResources"]?.ToString(),
        //                            out resourceLimit
        //                        );

        //                        policies.Add(new PolicyItem
        //                        {
        //                            PolicyId = policyId,
        //                            name = prop.Value["name"]?
        //                                    .ToString()
        //                                    .Replace("\n", " ")
        //                                    .Trim(),
        //                            NumberOfDays = prop.Value["NumberOfDays"]?.ToString(),
        //                            PerDayFine = prop.Value["PerDayFine"]?.ToString(),
        //                            NumberOfResources = resourceLimit.ToString()
        //                        });

        //                        // ✅ Now matches Dictionary<string,int>
        //                        DC.PolicyLimitMap[policyId] = resourceLimit;
        //                    }

        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                DC.ErrorLogFile(
        //                    DC.ERRFILELOC,
        //                    "GetAllPolicies Exception: " + ex);
        //            }

        //            return policies;
        //        }
        //no
        ////public static List<PolicyItem> GetAllPolicies(string patronid)
        ////{
        ////    List<PolicyItem> policies = new List<PolicyItem>();

        ////    try
        ////    {
        ////        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        ////        // EXACT same as Postman (empty JSON)
        ////        string json =
        ////             "{ \"userId\": \"" + patronid + "\" }\n";

        ////        string base64Data =
        ////            Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
        ////        string boundary =
        ////            "------------------------" + DateTime.Now.Ticks.ToString("x");

        ////        HttpWebRequest request =
        ////            (HttpWebRequest)WebRequest.Create(BaseUrl);

        ////        request.Method = "POST";
        ////        request.ContentType =
        ////            "multipart/form-data; boundary=" + boundary;
        ////        request.KeepAlive = true;

        ////        StringBuilder body = new StringBuilder();

        ////        void AppendField(string name, string value)
        ////        {
        ////            body.Append("--").Append(boundary).Append("\r\n");
        ////            body.Append($"Content-Disposition: form-data; name=\"{name}\"")
        ////                .Append("\r\n");
        ////            body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
        ////            body.Append(value).Append("\r\n");
        ////        }

        ////        // ✅ MUST MATCH POSTMAN
        ////        AppendField("library_public_getAllPolicyDetails", "true");
        ////        AppendField("data", base64Data);
        ////        AppendField("secretKey", DC.dAHolder[(int)DC.dAName.SInsID]);

        ////        body.Append("--").Append(boundary).Append("--\r\n");

        ////        byte[] bodyBytes = Encoding.UTF8.GetBytes(body.ToString());
        ////        request.ContentLength = bodyBytes.Length;

        ////        using (Stream rs = request.GetRequestStream())
        ////        {
        ////            rs.Write(bodyBytes, 0, bodyBytes.Length);
        ////        }

        ////        using (HttpWebResponse response =
        ////            (HttpWebResponse)request.GetResponse())
        ////        using (StreamReader reader =
        ////            new StreamReader(response.GetResponseStream()))
        ////        {
        ////            string responseText = reader.ReadToEnd();

        ////            DC.ErrorLogFile(
        ////                DC.SERVFILELOC,
        ////                "ALL POLICY RESPONSE:\n" + responseText);

        ////            JObject root = JObject.Parse(responseText);
        ////            JObject dataObj = root["data"] as JObject;

        ////            if (dataObj == null)
        ////                return policies;
        ////           // DC.PolicyLimitMap.Clear();

        ////            foreach (var prop in dataObj.Properties())
        ////            {
        ////                policies.Add(new PolicyItem
        ////                {
        ////                    PolicyId = prop.Name,
        ////                    name = prop.Value["name"]?
        ////                        .ToString()
        ////                        .Replace("\n", " ")
        ////                        .Trim(),
        ////                    NumberOfDays =
        ////                        prop.Value["NumberOfDays"]?.ToString(),
        ////                    PerDayFine =
        ////                        prop.Value["PerDayFine"]?.ToString(),
        ////                    // ✅ FETCH NumberOfResources
        ////                    NumberOfResources =
        ////    prop.Value["NumberOfResources"]?.ToString()
        ////                });

        ////                //// 🌟 GLOBAL policy per item
        ////                //// 🌟 Store PolicyId → NumberOfResources
        ////                //// ✅ PolicyId → NumberOfResources
        ////                //DC.PolicyLimitMap[policyId] = numberOfResources;
        ////            }
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        DC.ErrorLogFile(
        ////            DC.ERRFILELOC,
        ////            "GetAllPolicies Exception: " + ex);
        ////    }

        ////    return policies;
        ////}




        public string LookUpUser(string patronNo)
        {
            if (string.IsNullOrWhiteSpace(patronNo))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupUser: Empty patron number");
                DC.errMsg = "Patron number empty";
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // =====================================================
                // JSON → Base64
                // =====================================================
                string json = "{ \"userId\": \"" + patronNo + "\" }\n";
                string base64Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                // JSON → Base64 log
                DC.ErrorLogFile(DC.SERVFILELOC, "LookupUser JSON: " + json);
                DC.ErrorLogFile(DC.SERVFILELOC, "LookupUser Base64: " + base64Data);
                // =====================================================
                // Multipart boundary
                // =====================================================
                string boundary = "------------------------" + DateTime.Now.Ticks.ToString("x");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(baseUrl);
                request.Method = "POST";
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                request.Timeout = 60000;
                request.KeepAlive = true;

                StringBuilder body = new StringBuilder();
                DC.ErrorLogFile(DC.SERVFILELOC, $"===== LookupUser START | Patron:{patronNo} =====");

                void AppendField(string name, string value)
                {
                    body.Append("--").Append(boundary).Append("\r\n");
                    body.Append($"Content-Disposition: form-data; name=\"{name}\"").Append("\r\n");
                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
                    body.Append(value).Append("\r\n");
                }

                AppendField("library_public_getResourceIssuerDetails", "true");
                AppendField("data", base64Data);
                AppendField("secretKey", secretKey);

                body.Append("--").Append(boundary).Append("--\r\n");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(body.ToString());
                request.ContentLength = bodyBytes.Length;
                // Log multipart body (human readable)
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "Lookupuser - Request Body:\n" + body.ToString());
                using (Stream rs = request.GetRequestStream())
                {
                    rs.Write(bodyBytes, 0, bodyBytes.Length);
                }

                // =====================================================
                // RESPONSE
                // =====================================================
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    DC.ErrorLogFile(DC.SERVFILELOC, "Oriental LookupUser Raw Response:\n" + responseText);

                    JObject root = JObject.Parse(responseText);

                    string status = root["status"]?.ToString() ?? "";
                    string message = root["message"]?.ToString() ?? "";

                    // =====================================================
                    // FAILURE CHECK
                    // =====================================================
                    // =====================================================
                    // STATUS HANDLING
                    // =====================================================
                    DC.ErrorLogFile(DC.SERVFILELOC,
     $"LookupUser Status:{status} | Message:{message}");

                    if (status.ToLower() == "fail")
                    {
                        // 🔴 REAL FAILURE → Patron invalid
                        if (message.ToLower().Contains("invalid"))
                        {
                            DC.errMsg = message;
                            DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupUser Invalid Patron: " + message);
                            return "false";
                        }

                        // 🟡 USER EXISTS BUT NO BOOKS → ACCEPT
                        if (message.ToLower().Contains("no issued"))
                        {
                            DC.BooksCheckedOut = 0;
                            DC.IssueBookDetails = null;

                            DC.ErrorLogFile(DC.SERVFILELOC,
                                "Oriental LookupUser: Patron valid, no issued books");
                        }
                    }

                    //if (status.ToLower() == "fail")
                    //{
                    //    DC.errMsg = message;
                    //    DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupUser Failed: " + message);
                    //    return "false";
                    //}

                    // =====================================================
                    // DATA OBJECT
                    // =====================================================
                    JObject dataObj = root["data"] as JObject;

                    // Scenario 2 safety
                    if (dataObj == null || !dataObj.HasValues)
                    {
                        DC.errMsg = "User invalid";
                        DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupUser: User invalid / empty data");
                        return "false";
                    }


                    // =====================================================
                    // USER DETAILS
                    // =====================================================
                    DC.userName = dataObj["name"]?.ToString() ?? "";
                    DC.emailId = dataObj["student_email_id"]?.ToString() ?? "";
                    DC.dpID = dataObj["user_text_id"]?.ToString() ?? "";
                    DC.ErrorLogFile(DC.SERVFILELOC,
     $"LookupUser Parsed | Name:{DC.userName} | Email:{DC.emailId} | DpId:{DC.dpID}");

                    // =====================================================
                    // BOOK COUNT
                    // =====================================================
                    DC.BooksCheckedOut =
                        dataObj["TotalIssuedResources"] != null
                        ? Convert.ToInt32(dataObj["TotalIssuedResources"])
                        : 0;
                 
                    // =====================================================
                    // TOTAL FINE
                    // =====================================================
                    ////DC.PatronFineAmt =
                    ////    root["totalLateFine"]?.ToString() ?? "0.00";
                    decimal totalFine = 0;
                    decimal.TryParse(dataObj["totalLateFine"]?.ToString() ?? "0.00", out totalFine);

                    DC.PatronFineAmt = totalFine.ToString("0.00");

                    DC.ErrorLogFile(DC.SERVFILELOC,
     $"Lookupuser - BooksCheckedOut:{DC.BooksCheckedOut} | TotalFine:{DC.PatronFineAmt}");

                    // =====================================================
                    // 🌟 CLEAR GLOBAL POLICY MAP
                    // =====================================================
                   
                    DC.ItemPolicyMap.Clear();
                    DC.ItemFineMap.Clear();   // 🌟 ADD THIS

                    // =====================================================
                    // ISSUE BOOK DETAILS
                    // accessionnumber;duedate;title
                    // =====================================================
                    DC.IssueBookDetails = null;

                    JObject issuedResources = dataObj["issuedResources"] as JObject;

                    if (issuedResources != null && DC.BooksCheckedOut > 0)
                    {

                        List<string> issueList = new List<string>();

                        foreach (var book in issuedResources)
                        {

                            JObject obj = (JObject)book.Value;

                            // string itemId = obj["accessionnumber"]?.ToString() ?? "";
                            string series = obj["accession_series"]?.ToString() ?? "";
                            string accNo = obj["accessionnumber"]?.ToString() ?? "";

                            string itemId = series + "_" + accNo;

                            string title = obj["title"]?.ToString() ?? "";
                            string due = obj["dueDate"]?.ToString() ?? "";

                            DateTime dt;
                            if (DateTime.TryParse(due, out dt))
                                due = dt.ToString("dd-MM-yyyy");
                            string policyId = obj["policy_id"]?.ToString() ?? "";
                            // 🌟 PER BOOK FINE
                            decimal fine = 0;
                            decimal.TryParse(obj["lateFine"]?.ToString() ?? "0", out fine);
                            DC.ErrorLogFile(DC.SERVFILELOC,
     $"Lookupuser - IssuedBook → Item:{itemId} | Title:{title} | Due:{due} | Policy:{policyId} | Fine:{fine}");

                            issueList.Add(itemId + ";" + due + ";" + title);
                            // 🌟 GLOBAL policy per item
                            if (!DC.ItemPolicyMap.ContainsKey(itemId))
                                DC.ItemPolicyMap.Add(itemId, policyId);
                            // 🌟 fine map
                            if (!DC.ItemFineMap.ContainsKey(itemId))
                                DC.ItemFineMap.Add(itemId, fine);
                        }

                        DC.IssueBookDetails = issueList.ToArray();
                    }


                    DC.ErrorLogFile(
     DC.SERVFILELOC,
     $"LookupUser SUCCESS | Patron:{patronNo} | Name:{DC.userName} | Books:{DC.BooksCheckedOut} | Fine:{DC.PatronFineAmt}");

                    DC.ErrorLogFile(DC.SERVFILELOC, $"===== LookupUser END =====");


                    return "Success";
                }
            }
            catch (WebException wex)
            {
                DC.errMsg = "Server communication error";
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupUser WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.errMsg = ex.Message;
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupUser Exception: " + ex);
                return "false";
            }
        }

        public string CheckoutItem(string patronNo, string accessionNo, string policyId)
        {
            DC.ErrorLogFile(DC.SERVFILELOC,
$"===== {nameof(CheckoutItem)} START | Patron:{patronNo} | Accession:{accessionNo} | Policy:{policyId} =====");

            if (string.IsNullOrWhiteSpace(patronNo) || string.IsNullOrWhiteSpace(accessionNo))
            {
                DC.errMsg = "Invalid Patron / Accession";
                    DC.ErrorLogFile(DC.SERVFILELOC,
$"checkout not valid: {DC.errMsg}");

                return "false";
            }
            // =====================================================
            // POLICY LIMIT VALIDATION (BEFORE API CALL)
            // =====================================================

            // Ensure policy limit exists
            if (!DC.PolicyLimitMap.ContainsKey(policyId))
            {
                DC.errMsg = "Policy limit not found";
                DC.ErrorLogFile(DC.ERRFILELOC, "Checkout blocked: Policy not found " + policyId);
                return "false";
            }

            int policyLimit = DC.PolicyLimitMap[policyId];      // max allowed
            int currentIssued = DC.BooksCheckedOut;            // already issued

            DC.ErrorLogFile(
                DC.SERVFILELOC,
                $"Checkout Validation | Current:{currentIssued} | Limit:{policyLimit}"
            );

            // 🚫 EXCEED CHECK
            if ((currentIssued + 1) > policyLimit)
            {
                DC.errMsg = "Book issue limit exceeded";
                DC.ItemErr = "Limit exceeded";

                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    $"Checkout blocked: Limit exceeded | Patron:{patronNo} | Current:{currentIssued} | Limit:{policyLimit}"
                );

                return "false";
            }

            if (DC.dAHolder[(int)DC.dAName.FineBlockIssue] == "Y")
            {
                decimal fineAmt = 0;
                //DC.PatronFineAmt = "5";   // Hardcoded fine for testing

                if (decimal.TryParse(DC.PatronFineAmt, out fineAmt))
                {

                    // 🔴 BLOCK CHECKIN IF FINE > 1
                    if (fineAmt > 1)
                    {
                        DC.ItemSts = false;
                        DC.errMsg = "Rs: " + fineAmt;
                        DC.ItemDueDate ="-";
                        DC.ItemErr = $"Patron has Fine {DC.errMsg}";

                        DC.ErrorLogFile(
                            DC.ERRFILELOC,
                            $"Checkout - Return Blocked | Fine:{fineAmt} | Accession:{accessionNo}");

                        return "false";
                    }
                }
            }

            try
            {

               
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // =====================================================
                // JSON → Base64
                // =====================================================

                //Please follow the same format
                string json =
                    "{ \"userId\": \"" + patronNo + "\"," +
                    " \"AccessionDetails\": \"" + accessionNo + "\"," +
                    " \"policyId\": \"" + policyId + "\" }";

                string base64Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                DC.ErrorLogFile(DC.SERVFILELOC,
"checkout- JSON:\n" + json +
"\nBASE64:\n" + base64Data);

                // =====================================================
                // Multipart boundary
                // =====================================================
                string boundary = "------------------------" + DateTime.Now.Ticks.ToString("x");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(baseUrl);
                request.Method = "POST";
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                request.Timeout = 60000;
                request.KeepAlive = true;

                StringBuilder body = new StringBuilder();

                void AppendField(string name, string value)
                {
                    body.Append("--").Append(boundary).Append("\r\n");
                    body.Append($"Content-Disposition: form-data; name=\"{name}\"").Append("\r\n");
                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
                    body.Append(value).Append("\r\n");
                }

                // =====================================================
                // FORM FIELDS
                // =====================================================
                AppendField("library_public_IssueLibraryResourceToUser", "true");
                AppendField("data", base64Data);
                AppendField("secretKey", secretKey);

                body.Append("--").Append(boundary).Append("--\r\n");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(body.ToString());
                request.ContentLength = bodyBytes.Length;

                using (Stream rs = request.GetRequestStream())
                {
                    rs.Write(bodyBytes, 0, bodyBytes.Length);
                }

                // =====================================================
                // RESPONSE
                // =====================================================
                // ✅ Now matches Dictionary<string,int>
              
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    DC.ErrorLogFile(DC.SERVFILELOC, "Oriental Checkout Raw:\n" + responseText);

                    JObject root = JObject.Parse(responseText);

                    string status = root["status"]?.ToString()?.ToLower() ?? "";
                    DC.ErrorLogFile(DC.SERVFILELOC,
 $"checkout Parsed Status: {status}");

                    // ============================
                    // SUCCESS
                    // ============================
                    if (status == "success")
                    {
                        string dueDate = root["resourceDueDate"]?.ToString() ?? "";

                        DC.ItemDueDate = dueDate;
                        DC.errMsg = "";
                        // 🌟 CRITICAL: increment local count
                        DC.BooksCheckedOut++;

                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"Checkout Success | Patron:{patronNo} | Accession:{accessionNo} | DueDate:{dueDate}");
                        DC.ItemSts = true;
                        DC.ItemErr = "";
                        DC.ErrorLogFile(DC.SERVFILELOC,
$"Checkout SUCCESS | Patron:{patronNo} | Accession:{accessionNo} | Due:{DC.ItemDueDate} | NewBookCount:{DC.BooksCheckedOut}");

                        return "Success";
                    }

                    // ============================
                    // FAIL
                    // ============================
                    else if (status == "fail")
                    {
                        string message = root["message"]?.ToString() ?? "Unknown error";
                        DC.ItemSts = false;
                        DC.errMsg = message;
                        DC.ItemErr = "Item is already checkedout";
                        DC.ErrorLogFile(DC.ERRFILELOC, "Checkout Failed: " + message);

                        return "false";
                    }

                    // ============================
                    // UNKNOWN
                    // ============================
                    DC.errMsg = "Unexpected server response";
                    DC.ErrorLogFile(DC.ERRFILELOC, "Unknown Checkout Response");
                    
                    return "false";
                }
            }
            catch (WebException wex)
            {
                DC.errMsg = "Server communication error";
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental Checkout WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.errMsg = ex.Message;
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental Checkout Exception: " + ex);
                return "false";
            }
        }

        public string CheckinItem(string patronNo, string accessionNo, string policyId)
        {
            DC.ErrorLogFile(DC.SERVFILELOC,
$"===== {nameof(CheckinItem)} START | Patron:{patronNo} | Accession:{accessionNo} | Policy:{policyId} =====");

            if (string.IsNullOrWhiteSpace(patronNo) || string.IsNullOrWhiteSpace(accessionNo))
            {
                DC.errMsg = "Invalid Patron / Accession";
                DC.ErrorLogFile(DC.SERVFILELOC,
$"checkin not valid: {DC.errMsg}");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                // ============================
                // VALIDATE ITEM EXISTS
                // ============================ 
                accessionNo = accessionNo?.ToUpperInvariant();

                if (DC.ItemPolicyMap == null || !DC.ItemPolicyMap.ContainsKey(accessionNo))
                {
                    DC.ItemSts = false;
                    DC.errMsg = "Item not checked out";
                    DC.ItemErr = "Item not checked out";

                    DC.ErrorLogFile(DC.ERRFILELOC,
                        $"checkin Failed | Item not issued | Accession:{accessionNo}");

                    return "false";
                }

                policyId = DC.ItemPolicyMap[accessionNo];
               if (DC.dAHolder[(int)DC.dAName.FineBlockReturn] == "Y")
                {
                    decimal lookupFine = 0;

                    if (DC.ItemFineMap != null && DC.ItemFineMap.ContainsKey(accessionNo))
                    {
                        lookupFine = DC.ItemFineMap[accessionNo];
//lookupFine = 3;
                    }
                    //    lookupFine = 3;
                    // 🔴 BLOCK CHECKIN IF FINE > 1
                    if (lookupFine > 1)
                    {
                        DC.ItemSts = false;
                        DC.errMsg = "Rs: " + lookupFine;
                        DC.ItemDueDate = DC.errMsg;
                        DC.ItemErr = "Book has Fine";

                        DC.ErrorLogFile(
                            DC.ERRFILELOC,
                            $"checkin Blocked | Fine:{lookupFine} | Accession:{accessionNo}");

                        return "false";
                    }
                }
                // =====================================================
                // JSON → Base64 (RETURN FORMAT)
                // =====================================================

                string json =
  "{\"userERPId\": \"" + patronNo + "\"," +
  "\"AccessionDetails\": \"" + accessionNo + "\", \"policyId\": \"" + policyId + "\",\"transaction_id\": \"\",\"type\": \"return\",\"lateFine\": \"0.00\",\n" +
  "\"CollectedFine\": \"0.00\",\"damagedLostFine\": \"0.00\", \n" +
  "\"resource_condition\": \"Good\",\"issueType\": \"resource\"}";


                string base64Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                DC.ErrorLogFile(DC.SERVFILELOC,
"checkin JSON:\n" + json +
"\nBASE64:\n" + base64Data);

                // =====================================================
                // Multipart boundary
                // =====================================================
                string boundary = "------------------------" + DateTime.Now.Ticks.ToString("x");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(baseUrl);
                request.Method = "POST";
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                request.Timeout = 60000;
                request.KeepAlive = true;

                StringBuilder body = new StringBuilder();

                void AppendField(string name, string value)
                {
                    body.Append("--").Append(boundary).Append("\r\n");
                    body.Append($"Content-Disposition: form-data; name=\"{name}\"").Append("\r\n");
                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
                    body.Append(value).Append("\r\n");
                }

                // =====================================================
                // FORM FIELDS
                // =====================================================
                AppendField("library_public_ReturnRenewLibraryResource", "true");
                AppendField("data", base64Data);
                AppendField("secretKey", secretKey);

                body.Append("--").Append(boundary).Append("--\r\n");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(body.ToString());
                request.ContentLength = bodyBytes.Length;
                // Log multipart body (human readable)
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "checkin Request Body:\n" + body.ToString());
                using (Stream rs = request.GetRequestStream())
                {
                    rs.Write(bodyBytes, 0, bodyBytes.Length);
                }

                // =====================================================
                // RESPONSE
                // =====================================================
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    DC.ErrorLogFile(DC.SERVFILELOC, "Oriental Return Raw:\n" + responseText);

                    JObject root = JObject.Parse(responseText);

                    string status = root["status"]?.ToString()?.ToLower() ?? "";
                    DC.ErrorLogFile(DC.SERVFILELOC,
 $"checkin Parsed Status: {status}");

                    // ============================
                    // SUCCESS
                    // ============================
                    if (status == "success")
                    {
                        string fineAmountStr = root["fineAmount"]?.ToString() ?? "0";
                        decimal fineAmount = 0;
                        decimal.TryParse(fineAmountStr, out fineAmount);

                        // ============================
                        // 🔴 BLOCK RETURN IF FINE > 1
                        // ============================
                        if (fineAmount > 1)
                        {
                            DC.ItemSts = false;
                            DC.errMsg = "Rs: " + fineAmount;
                            DC.ItemErr = DC.errMsg;

                            DC.ErrorLogFile(
                                DC.ERRFILELOC,
                                $"checkin Blocked | Fine:{fineAmount} | Accession:{accessionNo}");

                            return "false";
                        }

                        // ============================
                        // NORMAL SUCCESS FLOW
                        // ============================
                        DC.ItemDueDate = "Rs:" + fineAmount;
                        DC.ItemSts = true;
                        DC.errMsg = "";
                        DC.ItemErr = "";

                        // Optional: remove from map after success
                        if (DC.ItemPolicyMap.ContainsKey(accessionNo))
                            DC.ItemPolicyMap.Remove(accessionNo);

                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"checkin Success | Patron:{patronNo} | Accession:{accessionNo} | Fine:{fineAmount}");

                        return "Success";
                    }
                
                    // ============================
                    // FAIL
                    // ============================
                    else if (status == "fail")
                    {
                        string message = root["message"]?.ToString() ?? "Unknown error";

                        DC.ItemSts = false;
                        DC.errMsg = message;
                        DC.ItemErr = message;

                        DC.ErrorLogFile(DC.ERRFILELOC, "checkin Failed: " + message);

                        return "false";
                    }

                    // ============================
                    // UNKNOWN
                    // ============================
                    DC.errMsg = "Unexpected server response";
                    DC.ErrorLogFile(DC.ERRFILELOC, "Unknown Return Response");

                    return "false";
                }
            }
            catch (WebException wex)
            {
                DC.errMsg = "Server communication error";
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental Return WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.errMsg = ex.Message;
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental Return Exception: " + ex);
                return "false";
            }
        }

        public string RenewItem(string patronNo, string accessionNo, string policyId)
        {
            DC.ErrorLogFile(DC.SERVFILELOC,
$"===== {nameof(RenewItem)} START | Patron:{patronNo} | Accession:{accessionNo} | Policy:{policyId} =====");

            if (string.IsNullOrWhiteSpace(patronNo) || string.IsNullOrWhiteSpace(accessionNo))
            {
                DC.errMsg = "Invalid Patron / Accession";
                DC.ErrorLogFile(DC.SERVFILELOC,
$"renew not valid: {DC.errMsg}");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                policyId = DC.ItemPolicyMap[accessionNo];
                if (DC.dAHolder[(int)DC.dAName.FineRenewBlock] == "Y")
                {
                    decimal lookupFine = 0;
                    if (DC.ItemFineMap != null && DC.ItemFineMap.ContainsKey(accessionNo))
                    {
                        lookupFine = DC.ItemFineMap[accessionNo];
                        //lookupFine = 3;
                    }
                    //    lookupFine = 3;
                    // 🔴 BLOCK CHECKIN IF FINE > 1
                    if (lookupFine > 1)
                    {
                        DC.ItemSts = false;
                        DC.errMsg = "Rs: " + lookupFine;
                        DC.ItemDueDate = DC.errMsg;
                        DC.ItemErr = "Book has Fine";

                        DC.ErrorLogFile(
                            DC.ERRFILELOC,
                            $"renew Blocked | Fine:{lookupFine} | Accession:{accessionNo}");

                        return "false";
                    }
                }
                 // =====================================================
                // JSON → Base64 (RETURN FORMAT)
                // =====================================================              
                string json =
  "{\"userERPId\": \"" + patronNo + "\"," +
  "\"AccessionDetails\": \"" + accessionNo + "\", \"policyId\": \"" + policyId + "\",\"transaction_id\": \"\",\"type\": \"renew\",\"lateFine\": \"0.00\",\n" +
  "\"CollectedFine\": \"0.00\",\"damagedLostFine\": \"0.00\", \n" +
  "\"resource_condition\": \"Good\",\"issueType\": \"resource\"}";

                string base64Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                DC.ErrorLogFile(DC.SERVFILELOC,
                "renew JSON:\n" + json +
                "\nBASE64:\n" + base64Data);

                // =====================================================
                // Multipart boundary
                // =====================================================
                string boundary = "------------------------" + DateTime.Now.Ticks.ToString("x");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(baseUrl);
                request.Method = "POST";
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                request.Timeout = 60000;
                request.KeepAlive = true;

                StringBuilder body = new StringBuilder();

                void AppendField(string name, string value)
                {
                    body.Append("--").Append(boundary).Append("\r\n");
                    body.Append($"Content-Disposition: form-data; name=\"{name}\"").Append("\r\n");
                    body.Append("Content-Type: text/plain; charset=UTF-8\r\n\r\n");
                    body.Append(value).Append("\r\n");
                }

                // =====================================================
                // FORM FIELDS
                // =====================================================
                AppendField("library_public_ReturnRenewLibraryResource", "true");
                AppendField("data", base64Data);
                AppendField("secretKey", secretKey);

                body.Append("--").Append(boundary).Append("--\r\n");

                byte[] bodyBytes = Encoding.UTF8.GetBytes(body.ToString());
                request.ContentLength = bodyBytes.Length;
                // Log multipart body (human readable)
                DC.ErrorLogFile(DC.SERVFILELOC,
                    "Renew Request Body:\n" + body.ToString());
                using (Stream rs = request.GetRequestStream())
                {
                    rs.Write(bodyBytes, 0, bodyBytes.Length);
                }

                // =====================================================
                // RESPONSE
                // =====================================================
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    DC.ErrorLogFile(DC.SERVFILELOC, "Oriental Renew Raw:\n" + responseText);

                    JObject root = JObject.Parse(responseText);

                    string status = root["status"]?.ToString()?.ToLower() ?? "";

                    // ============================
                    // SUCCESS
                    // ============================
                    if (status == "success")
                    {
                        string dueDate = root["dueDate"]?.ToString() ?? "";

                        DC.ItemDueDate = dueDate;
                        DC.ItemSts = true;
                        DC.errMsg = "";
                        DC.ItemErr = "";

                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"Renew Success | Patron:{patronNo} | Accession:{accessionNo} | Fine:{dueDate}");

                        return "Success";
                    }

                    // ============================
                    // FAIL
                    // ============================
                    else if (status == "fail")
                    {
                        string message = root["message"]?.ToString() ?? "Unknown error";

                        DC.ItemSts = false;
                        DC.errMsg = message;
                        DC.ItemErr = message;

                        DC.ErrorLogFile(DC.ERRFILELOC, "Renew Failed: " + message);

                        return "false";
                    }

                    // ============================
                    // UNKNOWN
                    // ============================
                    DC.errMsg = "Unexpected server response";
                    DC.ErrorLogFile(DC.ERRFILELOC, "Unknown Renew Response");

                    return "false";
                }
            }
            catch (WebException wex)
            {
                DC.errMsg = "Server communication error";
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental Renew WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.errMsg = ex.Message;
                DC.ErrorLogFile(DC.ERRFILELOC, "Oriental Renew Exception: " + ex);
                return "false";
            }
        }
    }
}
