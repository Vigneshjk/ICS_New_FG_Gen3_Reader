using System;
using System.Net;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Collections.Generic;

namespace _2CQR
{
    public class JSSLibSoftL1
    {
        // To send http request
        private readonly string baseUrl = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];
        private readonly string username = DC.dAHolder[(int)DC.dAName.SUN];
        private readonly string password = DC.dAHolder[(int)DC.dAName.SPass];
        public static Dictionary<string, decimal> ItemFineMap = new Dictionary<string, decimal>();
        public static Dictionary<string, string> ItemStatusMap = new Dictionary<string, string>();

        // For Post Api
        public bool PostApi(string method)
        {
            //  DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "###Req_Method:" + method);
            DC.ErrorLogFile(DC.ERRFILELOC, "###Req_Method:" + method);

            bool sts = false;
            string json = "";
            try
            {
                HttpWebRequest httpWebRequestQR = null;
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // Updated security protocol

                // Construct the HTTP request
                httpWebRequestQR = getMethod(method);
                json = FrameMsg(method);
                if (httpWebRequestQR == null) return false; // Return if httpWebRequestQR is null

                httpWebRequestQR.Timeout = 30000;
                httpWebRequestQR.ReadWriteTimeout = 30000;


                // Determine if the method requires a POST request               
                httpWebRequestQR.ContentType = "application/json"; // Set content type to JSON
                using (var streamWriter = new StreamWriter(httpWebRequestQR.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }
                var response = (HttpWebResponse)httpWebRequestQR.GetResponse();

                using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
                {
                    string jsonResponse = streamReader.ReadToEnd(); // Response JSON
                    DC.ErrorLogFile(DC.SERVFILELOC, $"Response → {jsonResponse}");

                    sts = getResponse(jsonResponse, method, json); // ✅ Pass response and request separately
                }

                return sts;
            }
            catch (WebException e)
            {
                string responseText = "";
                if (e.Response != null)
                {
                    using (var responseStream = e.Response.GetResponseStream())
                    using (var reader = new StreamReader(responseStream ?? Stream.Null))
                    {
                        responseText = reader.ReadToEnd();
                    }
                }
                DC.ErrorLogFile(DC.SERVFILELOC, $"!!!Exception!!! Timeout or WebException: {e.Message}. Method: {method}. Request: {json}. Response: {responseText}");
                DC.errMsg = e.Status.ToString(); // More specific error
                return false;
            }

            //catch (WebException e)
            //{
            //    using (var responseStream = e.Response?.GetResponseStream())
            //    using (var reader = new StreamReader(responseStream ?? Stream.Null))
            //    {
            //        string responseText = reader.ReadToEnd();
            //        DC.ErrorLogFile(DC.SERVFILELOC, $"!!!Exception!!! {e.Message}. Response: {responseText}");
            //    }
            //    DC.errMsg = "Web Exception";
            //    return false;
            //}
        }

        private string FrameMsg(string method)
        {
            string sts = "";
            try
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "FrameMsgStart");
                sts = ReplaceI(System.IO.File.ReadAllText(@"St6/" + method + ".txt"));
                DC.ErrorLogFile(DC.ERRFILELOC, "FrameMsgRequest" + sts);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EJSSLibFM10006:" + e.ToString());
            }
            return sts;
        }

        private string ReplaceI(string text)
        {
            string text1 = text;
            try
            {
                text1 = text.Replace("<<BranchCode>>", DC.dAHolder[(int)DC.dAName.SInsID]);
                // DC.ErrorLogFile(DC.ERRFILELOC, "Replace1" + text1);
                text1 = text1.Replace("<<PatronId>>", DC.dpID);
                //  DC.ErrorLogFile(DC.ERRFILELOC, "Replace2" + text1);
                text1 = text1.Replace("<<ItemId>>", DC.ItemId);
                //   DC.ErrorLogFile(DC.ERRFILELOC, "Replace3" + text1);
                text1 = text1.Replace("<<Username>>", DC.dAHolder[(int)DC.dAName.SUN]);
                //  DC.ErrorLogFile(DC.ERRFILELOC, "Replace4" + text1);
                text1 = text1.Replace("<<Password>>", DC.dAHolder[(int)DC.dAName.SPass]);
                //   DC.ErrorLogFile(DC.ERRFILELOC, "Replace" + text1);

            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EJS10002:" + e.ToString());
            }
            return text1;
        }

        public HttpWebRequest getMethod(string method)
        {
            HttpWebRequest http = null;
            try
            {
                string url = baseUrl + method; // Use baseUrl for constructing the URL
                http = (HttpWebRequest)WebRequest.Create(url);
                http.Method = "POST"; // Assuming all other methods are POST         
                                      //  http.Headers["Authorization"] = SetAuthorizationHeader(http); // Set the authorization header on the HTTP request

                DC.ErrorLogFile(DC.SERVFILELOC, "Request URL: " + url + " Method: " + http.Method);
                // DC.ErrorLogFile(DC.SERVFILELOC, "Method: " + http.Method);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EJSSibSoftGM10001:" + e.ToString());
            }
            return http;
        }

        private bool getResponse(string resultQR, string method, string requestJson = "")
        {
            bool sts = false;

            DC.ErrorLogCheckFile(DC.ERRFILELOC, "GetResponseMethod: " + method + " Req_JSON: " + requestJson);

            switch (method.ToLower())
            {
                case "lookupuser":
                    sts = getResponseLookupUser(resultQR); // ✅ correct value
                    break;
                case "lookupitem":
                    sts = getResponseLookupItem(resultQR);
                    break;
                case "checkoutitem":
                    sts = getResponseCheckoutItem(resultQR);
                    break;
                case "checkinitem":
                    sts = getResponseCheckinItem(resultQR);
                    break;
                case "renewitem":
                    sts = getResponseRenewItem(resultQR);
                    break;
            }

            return sts;
        }



        private bool getResponseLookupUser(string json)
        {
            string temperr = "";
            bool sts = true;
            //  DC.IssueBookDetails = new string[3];
            DC.tempPath = "";
            DC.PhotoShow = false;

            try
            {
                if (string.IsNullOrWhiteSpace(json))
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Empty response from server";
                    DC.ErrorLogFile(DC.SERVFILELOC, $"64FailEmptyResp:AA{DC.dpID}");
                    return false;
                }
                DC.ErrorLogFile(DC.SERVFILELOC, $"64RawResp:AA{DC.dpID} → {json}");
                JObject parsedResult = JObject.Parse(json); // Ensure json is a valid response, not request

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"64Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
                );
                // ✅ Validate input JSON

                if (parsedResult.ContainsKey("Error"))
                {
                    DC.ItemSts = false;
                    DC.ItemErr = parsedResult["Error"]?.ToString();
                    DC.errMsg = DC.ItemErr;
                    DC.ErrorLogFile(DC.SERVFILELOC, $"64FailError:AA{DC.dpID}:AF → {DC.errMsg}");
                    return false;
                }

                JToken token = parsedResult;

                DC.ItemSts = true;
                DC.ItemErr = "";

                DC.userName = token.SelectToken("name")?.ToString() ?? "";
                DC.Department = token.SelectToken("department")?.ToString() ?? "";
                DC.mobileNo = token.SelectToken("mobile")?.ToString() ?? "";
                DC.emailId = token.SelectToken("email")?.ToString() ?? "";
                DC.PatronFineAmt = token.SelectToken("fine")?.ToString() ?? "0";

                var photoBase64 = token.SelectToken("photo")?.ToString();

                DC.tempPath = photoBase64;
                DC.PhotoShow = !string.IsNullOrWhiteSpace(photoBase64);

                if (DC.PhotoShow)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "INFO: Photo Base64 value received and stored successfully.");
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "WARN: No photo data found in API response.");
                }
                if (DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.RenewalMode] == "A")
                {
                    if (decimal.TryParse(DC.PatronFineAmt, out decimal fine) && fine > 0)
                    {
                        DC.ItemSts = false;
                        DC.errMsg = $"Renew Blocked - Pending fine: {fine}. Please clear dues.";
                        return false;
                    }
                }
                string limitStr = token.SelectToken("limit")?.ToString() ?? "0";
                int totalBooksAllowed = int.TryParse(limitStr, out int lim) ? lim : 0;
                DC.TotalBooksAllowed = totalBooksAllowed.ToString();

                DC.BooksCheckedOut = int.TryParse(token.SelectToken("loaneditemscount")?.ToString(), out int loaned) ? loaned : 0;

                //int remaining = totalBooksAllowed - DC.BooksCheckedOut;

                //if (remaining <= 0)
                //{
                //    DC.ItemSts = false;
                //    DC.errMsg = "Issue limit reached. Cannot issue more books.";

                //DC.ErrorLogFile(DC.SERVFILELOC, $"Limit Block: Remaining = { DC.TotalBooksAllowed}");

                //    return false;
                //}


                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoUN:AA{DC.dpID} → {DC.userName}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoDept:AA{DC.dpID} → {DC.Department}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoMobNo:AA{DC.dpID} → {DC.mobileNo}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoEmail:AA{DC.dpID} → {DC.emailId}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoFine:AA{DC.dpID} → {DC.PatronFineAmt}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoTotalBooks:AA{DC.dpID} → {DC.TotalBooksAllowed}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoBooksCheckedOut:AA{DC.dpID} → {DC.BooksCheckedOut}");

                DC.IssueBookDetails = null;
                DC.OverdueBookDetails = null;

                if (DC.BooksCheckedOut > 0)
                {
                    JArray loanedItemsArray = token["loaneditems"] as JArray ?? new JArray();
                    string issue = "", overdue = "";

                    foreach (JObject obj in loanedItemsArray)
                    {
                        DateTime dueDate = DateTime.TryParse(obj.SelectToken("duedate")?.ToString(), out DateTime dt) ? dt : DateTime.MinValue;
                        string entry = (obj.SelectToken("itemid")?.ToString() ?? "") + ";" +
                                       dueDate.ToString("dd-MM-yyyy") + ";" +
                                       (obj.SelectToken("title")?.ToString() ?? "") + "^^";

                        DC.ErrorLogFile(DC.SERVFILELOC, $"64LoanedItem:AA{DC.dpID} → {entry}");

                        if (dueDate != DateTime.MinValue)
                        {
                            if (dueDate.Date >= DateTime.Now.Date)
                                issue += entry;
                            else
                                overdue += entry;
                        }
                    }

                    DC.IssueBookDetails = string.IsNullOrEmpty(issue)
     ? new string[0]
     : issue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
                    DC.OverdueBookDetails = string.IsNullOrEmpty(overdue)
    ? new string[0]
    : overdue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
                    // DC.OverdueBookDetails = overdue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
                    temperr = issue + overdue;
                }
                else
                {
                    DC.IssueBookDetails = new string[0];
                    DC.OverdueBookDetails = new string[0];
                }


                DC.ErrorLogFile(DC.SERVFILELOC, $"64Success:AA{DC.dpID} → {DC.userName} | Books: {temperr} | Fine: {DC.PatronFineAmt}");
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, $"64Exception :AA{DC.dpID} → {DC.errMsg}");
                DC.ErrorLogFile(DC.ERRFILELOC, $"EJSSLib1008: {DC.errMsg} {e}");
                return false;
            }

            return sts;
        }


        //LookUp Item
        private bool getResponseLookupItem(string json)
        {
            bool sts = true;

            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseLookupItem");

                // ✅ Validate input JSON
                if (string.IsNullOrWhiteSpace(json))
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Empty response from server";
                    DC.ErrorLogFile(DC.SERVFILELOC, $"17FailEmptyResp:AA{DC.dpID}");
                    return false;
                }

                DC.ErrorLogFile(DC.SERVFILELOC, $"17RawJsonResp:AA{DC.dpID} → {json}");

                JObject parsedResult = JObject.Parse(json);

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"17ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
                );

                // ✅ Handle API Error Response
                if (parsedResult.ContainsKey("Error"))
                {
                    DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"18FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
                    );

                    return false;
                }

                // ✅ Extract basic fields
                DC.circulationStatus = parsedResult.SelectToken("circulationstatus")?.ToString() ?? "";
                // DC.circulationStatus = parsedResult.SelectToken("circulationstatus")?.ToString() ?? "";

                // ✅ Store per item
                DC.ItemStatusMap[DC.ItemId] = DC.circulationStatus;
                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";

                // 🔥 FIX: Extract fine correctly (nested + fallback)
                string fineAmount = parsedResult.SelectToken("currentborrower.fine")?.ToString() ?? "0";

                if (fineAmount == "0")
                {
                    fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
                }

                decimal fine = 0;
                decimal.TryParse(fineAmount, out fine);
                // ✅ Store per item
                DC.ItemFineMap[DC.ItemId] = fine;
                // 🔥 FIX: Extract due date correctly
                DC.ItemDueDate = parsedResult.SelectToken("currentborrower.duedate")?.ToString() ?? "";

                // ✅ Store fine
                DC.PatronFineAmt = "Rs." + fineAmount;
                DC.BookFine = "Rs." + fineAmount;

                // ✅ Logging
                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoCirStatus:AA{DC.dpID} → {DC.circulationStatus}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoFine:AA{DC.dpID} → BookFine: {DC.BookFine}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoTitle:AA{DC.dpID} → {DC.TitleId}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoDueDate:AA{DC.dpID} → {DC.ItemDueDate}");
                decimal fine1 = 0;

                if (DC.ItemFineMap.ContainsKey(DC.ItemId))
                {
                    fine1 = DC.ItemFineMap[DC.ItemId];
                }

                DC.ErrorLogFile(DC.ERRFILELOC, $"AuthTransReturn:Item:{DC.ItemId} Fine:{fine1}");

                // 🔴 BLOCK if book has fine
                if (fine > 0)
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Book has fine: " + DC.BookFine;

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"18FailFine:AA{DC.dpID}:AB → {DC.ItemId}:BV → {DC.BookFine}:AF → {DC.ItemErr}"
                    );

                    return false;
                }

                string status = DC.ItemStatusMap.ContainsKey(DC.ItemId)
    ? DC.ItemStatusMap[DC.ItemId]
    : "";
                // 🔴 BLOCK if item is already issued
                if (status.Equals("issued", StringComparison.OrdinalIgnoreCase))
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Book is already issued to another user.";

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"18FailIssued:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
                    );

                    return false;
                }

                // ✅ Allow only if available
                if (status.Equals("available", StringComparison.OrdinalIgnoreCase))
                {
                    DC.ItemSts = true;
                    DC.ItemErr = "";
                    return true;
                }

                //// 🔴 BLOCK if item is not available
                //if (DC.circulationStatus.Equals("available", StringComparison.OrdinalIgnoreCase))
                //{
                //    DC.ItemSts = true;
                //    DC.ItemErr = "";
                //    return true;
                //}
                //else
                //{
                //    DC.ItemSts = false;
                //    DC.ItemErr = $"Item not available for issue (Status: {DC.circulationStatus})";
                //    return false;
                //}
            }
            catch (Exception e)
            {
                DC.errMsg = "Exception in item lookup.";
                DC.ItemSts = false;

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"18Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}"
                );

                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    $"ELibSoft1011: {DC.errMsg} {e}"
                );

                sts = false;
            }

            return sts;
        }
        //private bool getResponseLookupItem(string json)
        //{
        //    bool sts = true;

        //    try
        //    {
        //        DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseLookupItem");

        //        // ✅ Validate input JSON
        //        if (string.IsNullOrWhiteSpace(json))
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = "Empty response from server";
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"17FailEmptyResp:AA{DC.dpID}");
        //            return false;
        //        }

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"17RawJsonResp:AA{DC.dpID} → {json}");

        //        JObject parsedResult = JObject.Parse(json);

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"17ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
        //        );

        //        // ✅ Handle API Error Response
        //        if (parsedResult.ContainsKey("Error"))
        //        {
        //            DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error";
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"18FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
        //            );

        //            return false;
        //        }

        //        // ✅ Extract fields safely
        //        DC.circulationStatus = parsedResult.SelectToken("circulationstatus")?.ToString() ?? "";
        //        string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
        //        DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";
        //        DC.ItemDueDate = parsedResult.SelectToken("duedate")?.ToString() ?? "";

        //        decimal fine = 0;
        //        decimal.TryParse(fineAmount, out fine);

        //        // ✅ Format fine values
        //        DC.PatronFineAmt = "Rs." + fineAmount;
        //        DC.BookFine = "Rs." + fineAmount;

        //        // ✅ Logging
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoCirStatus:AA{DC.dpID} → {DC.circulationStatus}");
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoFine:AA{DC.dpID} → BookFine: {DC.BookFine}");
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoTitle:AA{DC.dpID} → {DC.TitleId}");
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoDueDate:AA{DC.dpID} → {DC.ItemDueDate}");

        //        // ✅ BLOCK if book has fine
        //        if (fine > 0)
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = "Book has fine: " + DC.BookFine;
        //            DC.BookFine = "Rs." + fineAmount;
        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"18FailFine:AA{DC.dpID}:AB → {DC.ItemId}:BV → {DC.BookFine}:AF → {DC.ItemErr}"
        //            );

        //            return false;
        //        }

        //        // ✅ BLOCK if item is not available
        //        if (DC.circulationStatus.Equals("available", StringComparison.OrdinalIgnoreCase))
        //        {
        //            DC.ItemSts = true;
        //            DC.ItemErr = "";   // no error
        //            return true;
        //        }
        //        else
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = $"Item not available for issue (Status: {DC.circulationStatus})";
        //            return false;
        //        }
        //        // ✅ SUCCESS
        //        DC.ItemSts = true;
        //        DC.ItemErr = "";

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"18Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:BV → {DC.BookFine}:AF → Success"
        //        );
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Exception in item lookup.";
        //        DC.ItemSts = false;

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"18Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}"
        //        );

        //        DC.ErrorLogFile(
        //            DC.ERRFILELOC,
        //            $"ELibSoft1011: {DC.errMsg} {e}"
        //        );

        //        sts = false;
        //    }

        //    return sts;
        //}


        private bool getResponseCheckoutItem(string resultQR)
        {
            bool sts = true;

            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckoutItem");

                if (string.IsNullOrWhiteSpace(resultQR))
                {
                    DC.ItemErr = "Empty response from server";
                    DC.ItemSts = false;
                    return false;
                }

                DC.ErrorLogFile(DC.SERVFILELOC, $"12RawJsonResp:AA{DC.dpID} → {resultQR}");

                JObject parsedResult = JObject.Parse(resultQR);

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"12ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

                // ✅ Handle Error Response
                if (parsedResult.ContainsKey("Error"))
                {
                    DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"12FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");

                    return false;
                }

                // ✅ Extract directly (no "data" wrapper in your API)
                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";

                string dueDateRaw = parsedResult.SelectToken("duedate")?.ToString();

                if (!string.IsNullOrEmpty(dueDateRaw) &&
                    DateTime.TryParse(dueDateRaw, out DateTime dueDate))
                {
                    DC.ItemDueDate = dueDate.ToString("dd-MM-yyyy");
                }
                else
                {
                    DC.ItemDueDate = "";
                }

                DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoTitle:AA{DC.dpID} → {DC.TitleId}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoDueDate:AA{DC.dpID} → {DC.ItemDueDate}");

                // ✅ LIMIT CHECK (Correct way)
                int totalAllowed = int.TryParse(DC.TotalBooksAllowed, out int lim) ? lim : 0;
                // int remaining = totalAllowed - DC.BooksCheckedOut;

                if (totalAllowed <= 0)
                {
                    DC.ItemErr = "Issue limit reached. Cannot issue more books.";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"12FailLimit:AA{DC.dpID} → Remaining = {totalAllowed}");

                    return false;
                }

                // ✅ SUCCESS
                DC.ItemSts = true;
                DC.ItemErr = "";

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"12Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → Success");
            }
            catch (Exception e)
            {
                DC.errMsg = "Exception occurred during checkout item processing.";
                DC.ItemSts = false;

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"12Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");

                DC.ErrorLogFile(DC.ERRFILELOC,
                    $"ELibSoft1011: {DC.errMsg} {e}");

                sts = false;
            }

            return sts;
        }

        //private bool getResponseCheckoutItem(string resultQR)
        //{
        //    bool sts = true;

        //    try
        //    {
        //        DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckoutItem");

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"12RawJsonResp:AA{DC.dpID} → {resultQR}");

        //        JObject parsedResult = JObject.Parse(resultQR);
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"12ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

        //        string statusMessage = parsedResult.SelectToken("status_message")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoStatusMessage:AA{DC.dpID} → {statusMessage}");

        //        // Check for failure conditions
        //        if (statusMessage == "Item already Issued to another patron." || DC.circulationStatus == "issued")//|| DC.circulationStatus == "issued"
        //        {
        //            DC.ItemErr = statusMessage == "Item already Issued to another patron."
        //                ? statusMessage
        //                : "Item is already issued (from circulation status).";

        //            DC.ItemSts = false;
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"12FailIssued:AA{DC.dpID}:AFItemErr → {DC.ItemErr}");
        //            return false;
        //        }
        //        // if (DC.Functionality == 0)
        //        //{
        //        // if (int.Parse(DC.TotalBooksAllowed) - DC.BooksCheckedOut < 0 && DC.Functionality != 2)
        //        int totalAllowed = 0;
        //        if (int.TryParse(DC.TotalBooksAllowed, out totalAllowed) && totalAllowed == 0)
        //        {

        //            DC.errMsg = "Patron exceeded the Limit. Please contact Library Staff";
        //            DC.patronReachMaxLimit = true;
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"64IFailLimitExceed:AA{DC.dpID} → {DC.errMsg}");
        //            return false;
        //        }
        //        //  }
        //        if (!string.IsNullOrEmpty(statusMessage) &&
        //            statusMessage != "Success" &&
        //            statusMessage != "Book Renewed Successfully")
        //        {
        //            DC.ItemErr = statusMessage;
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(DC.SERVFILELOC, $"12FailStatus:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
        //            return false;
        //        }

        //        // Get "data" token or fallback to root
        //        JToken token = parsedResult.SelectToken("data") ?? parsedResult;
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"12ResolvedData:AA{DC.dpID} → {token.ToString(Newtonsoft.Json.Formatting.None)}");

        //        if (token != null)
        //        {
        //            DC.TitleId = token.SelectToken("title")?.ToString() ?? "";
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoTitle:AA{DC.dpID} → {DC.TitleId}");

        //            string dueDateRaw = token.SelectToken("duedate")?.ToString();
        //            DateTime dueDate = !string.IsNullOrEmpty(dueDateRaw)
        //                ? DateTime.Parse(dueDateRaw)
        //                : DateTime.Now;

        //            DC.ItemDueDate = dueDate.ToString("dd-MM-yyyy");
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoDueDate:AA{DC.dpID} → {DC.ItemDueDate}");

        //            // Optionally handle fine (if needed later)
        //            // string fine = token.SelectToken("fine")?.ToString() ?? "0";
        //            // DC.PatronFineAmt = "Rs." + fine;

        //            DC.ItemSts = true;
        //            DC.ItemErr = "";

        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"12Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → {DC.ItemErr}"
        //            );
        //        }
        //        else
        //        {
        //            DC.ItemErr = "Data is missing in the response.";
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"12FailNoData:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
        //            );
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Exception occurred during checkout item processing.";
        //        DC.ItemSts = false;

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"12Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");

        //        sts = false;
        //    }
        //    return sts;
        //}

        private bool getResponseCheckinItem(string resultQR)
        {
            bool sts = true;

            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckinItem");

                if (string.IsNullOrWhiteSpace(resultQR))
                {
                    DC.ItemErr = "Empty response from server";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.SERVFILELOC, $"09FailEmptyResp:AA{DC.dpID}");
                    return false;
                }

                DC.ErrorLogFile(DC.SERVFILELOC, $"09RawJsonResp:AA{DC.dpID} → {resultQR}");

                JObject parsedResult = JObject.Parse(resultQR);

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"09ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
                );

                // ✅ Handle API Error
                if (parsedResult.ContainsKey("Error"))
                {
                    DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"09FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
                    );

                    return false;
                }

                // ✅ Extract fields
                DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";

                // 🔥 FIXED: Read fine from correct path
                string fineAmount = parsedResult.SelectToken("currentborrower.fine")?.ToString() ?? "0";

                // Optional safe fallback (if API changes)
                if (fineAmount == "0")
                {
                    fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
                }

                string holdStatus = parsedResult.SelectToken("hold")?.ToString() ?? "N";

                DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoHold:AA{DC.dpID} → {holdStatus}");

                decimal fine = 0;
                decimal.TryParse(fineAmount, out fine);

                // ✅ Assign fine
                DC.BookFine = "Rs." + fineAmount;

                // 🔥 BLOCK if fine exists
                if (fine > 0)
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Book has fine Rs." + fine;

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"09FailFine:AA{DC.dpID}:AB → {DC.ItemId}:BV → {fine}:AF → {DC.ItemErr}"
                    );

                    return false;
                }

                // ✅ HOLD CHECK
                //if (holdStatus.Equals("Y", StringComparison.OrdinalIgnoreCase))
                //{
                //    DC.ItemSts = false;
                //    DC.ItemErr = "Item is reserved (on hold)";

                //    DC.ErrorLogFile(
                //        DC.SERVFILELOC,
                //        $"09FailHold:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
                //    );

                //    return false;
                //}

                // ✅ HOLD CHECK (only log, do NOT block)
                if (holdStatus.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"09InfoHoldPresent:AA{DC.dpID}:AB → {DC.ItemId}:AH → Hold exists but not blocking"
                    );

                    // Optional: if you want to show info in UI
                    // DC.ItemErr = "Item is on hold";  // ⚠️ only if needed (won’t block)
                }
                // ✅ SUCCESS
                DC.ItemSts = true;
                DC.ItemErr = "";

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"09Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:BV → {DC.BookFine}:AF → Success"
                );
            }
            catch (Exception e)
            {
                DC.ItemSts = false;
                DC.errMsg = "Exception occurred during check-in processing.";

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"09Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}"
                );

                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    $"EJS1011: {DC.errMsg} {e}"
                );

                sts = false;
            }

            return sts;
        }

        private bool getResponseRenewItem(string resultQR)
        {
            bool sts = true;

            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseRenewItem");

                //// ✅ BLOCK renew if patron has fine (from LookupUser)
                //decimal patronFine = 0;
                //string fineStr = DC.PatronFineAmt?.Replace("Rs.", "").Trim();

                //decimal.TryParse(fineStr, out patronFine);

                //if (patronFine > 0)
                //{
                //    DC.ItemSts = false;
                //    DC.ItemErr = $"Renew not allowed. Pending fine: Rs.{patronFine}";

                //    DC.ErrorLogFile(DC.SERVFILELOC,
                //        $"29FailFine:AA{DC.dpID} → PatronFine = {patronFine}");

                //    return false;
                //}

                // ✅ Validate input
                if (string.IsNullOrWhiteSpace(resultQR))
                {
                    DC.ItemErr = "Empty response from server";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(DC.SERVFILELOC, $"29FailEmptyResp:AA{DC.dpID}");
                    return false;
                }

                DC.ErrorLogFile(DC.SERVFILELOC, $"29RawJsonResp:AA{DC.dpID} → {resultQR}");

                JObject parsedResult = JObject.Parse(resultQR);

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"29ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
                );

                // ✅ Handle API Error
                if (parsedResult.ContainsKey("Error"))
                {
                    DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
                    DC.ItemSts = false;

                    DC.ErrorLogFile(
                        DC.SERVFILELOC,
                        $"29FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
                    );

                    return false;
                }

                // ✅ Extract fields (DO NOT overwrite dpID)
                string patronId = parsedResult.SelectToken("patronid")?.ToString() ?? "";
                DC.userName = parsedResult.SelectToken("name")?.ToString() ?? "";
                DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";

                // ✅ Format Due Date
                string dueDateRaw = parsedResult.SelectToken("duedate")?.ToString();

                if (!string.IsNullOrEmpty(dueDateRaw) &&
                    DateTime.TryParse(dueDateRaw, out DateTime dueDate))
                {
                    DC.ItemDueDate = dueDate.ToString("dd-MM-yyyy");
                }
                else
                {
                    DC.ItemDueDate = "";
                }

                // ✅ Logging
                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoPatronId:AA{DC.dpID} → {patronId}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoUserName:AA{DC.dpID}:AE → {DC.userName}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoItemId:AA{DC.dpID}:AB → {DC.ItemId}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoTitle:AA{DC.dpID}:AJ → {DC.TitleId}");
                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoDueDate:AA{DC.dpID}:AH → {DC.ItemDueDate}");

                // ✅ SUCCESS
                DC.ItemSts = true;
                DC.ItemErr = "";

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"29Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → Success"
                );
            }
            catch (Exception e)
            {
                DC.errMsg = "Exception occurred during renew item processing.";
                DC.ItemSts = false;

                DC.ErrorLogFile(
                    DC.SERVFILELOC,
                    $"29Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}"
                );

                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    $"ELibSoft1011: {DC.errMsg} {e}"
                );

                sts = false;
            }

            return sts;
        }


        //private bool getResponseCheckinItem(string resultQR)
        //{
        //    bool sts = true;

        //    try
        //    {
        //        DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckinItem");

        //        // ✅ Validate input
        //        if (string.IsNullOrWhiteSpace(resultQR))
        //        {
        //            DC.ItemErr = "Empty response from server";
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(DC.SERVFILELOC, $"09FailEmptyResp:AA{DC.dpID}");
        //            return false;
        //        }

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09RawJsonResp:AA{DC.dpID} → {resultQR}");

        //        JObject parsedResult = JObject.Parse(resultQR);

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"09ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
        //        );

        //        // ✅ Handle API Error
        //        if (parsedResult.ContainsKey("Error"))
        //        {
        //            DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"09FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
        //            );

        //            return false;
        //        }
        //        // ✅ Logging
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoItemId:AA{DC.dpID} → {DC.ItemId}");
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoTitle:AA{DC.dpID} → {DC.TitleId}");
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoFine:AA{DC.dpID}:BV → {DC.BookFine}");

        //        // ✅ Extract fields safely
        //        DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
        //        DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";

        //        string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
        //        string holdStatus = parsedResult.SelectToken("hold")?.ToString() ?? "N";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoHold:AA{DC.dpID} → {holdStatus}");

        //        decimal fine = 0;
        //        decimal.TryParse(fineAmount, out fine);

        //        // ✅ Assign values
        //        DC.BookFine = "Rs." + fineAmount;
        //        // ✅ BLOCK if fine exists
        //        if (fine > 0)
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = "Book has fine" + fine ;

        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"09FailFine:AA{DC.dpID}:AB → {DC.ItemId}:BV → {fine}:AF → {DC.ItemErr}"
        //            );

        //            return false;
        //        }

        //        // ✅ HOLD CHECK (important)
        //        if (holdStatus.Equals("Y", StringComparison.OrdinalIgnoreCase))
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = "Item is reserved (on hold)";

        //            DC.ErrorLogFile(
        //                DC.SERVFILELOC,
        //                $"09FailHold:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
        //            );

        //            return false;
        //        }

        //        // ✅ SUCCESS
        //        DC.ItemSts = true;
        //        DC.ItemErr = "";

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"09Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:BV → {DC.BookFine}:AF → Success"
        //        );
        //    }
        //    catch (Exception e)
        //    {
        //        DC.ItemSts = false;
        //        DC.errMsg = "Exception occurred during check-in processing.";

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"09Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}"
        //        );

        //        DC.ErrorLogFile(
        //            DC.ERRFILELOC,
        //            $"EJS1011: {DC.errMsg} {e}"
        //        );

        //        sts = false;
        //    }

        //    return sts;
        //}
        //private bool getResponseCheckinItem(string resultQR)
        //{
        //    bool sts = true;

        //    try
        //    {
        //        DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckinItem");

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09RawJsonResp:AA{DC.dpID} → {resultQR}");

        //        JObject parsedResult = JObject.Parse(resultQR);
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

        //        // Check if error exists
        //        if (parsedResult.ContainsKey("Error"))
        //        {
        //            DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(DC.SERVFILELOC, $"09Fail:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
        //            return false;
        //        }

        //        // Extract values from successful response
        //        DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoItemId:AA{DC.dpID} → {DC.ItemId}");

        //        DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoTitle:AA{DC.dpID} → {DC.TitleId}");

        //        string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
        //        DC.ItemDueDate = "Rs." + fineAmount;
        //        DC.BookFine = "Rs." + fineAmount;

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoFine:AA{DC.dpID}:BV → {DC.ItemDueDate}");

        //        DC.ItemSts = true;
        //        DC.ItemErr = "";

        //        DC.ErrorLogFile(
        //            DC.SERVFILELOC,
        //            $"09Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AF → {DC.ItemErr}:BV → {DC.ItemDueDate}"
        //        );
        //    }
        //    catch (Exception e)
        //    {
        //        DC.ItemSts = false;
        //        DC.errMsg = "Exception occurred during check-in processing.";

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"09Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"EJS1011: {e}");

        //        sts = false;
        //    }

        //    return sts;
        //}


        //private bool getResponseRenewItem(string resultQR)
        //{
        //    bool sts = true;

        //    try
        //    {
        //        DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseRenewItem");

        //        JObject parsedResult = JObject.Parse(resultQR);
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

        //        // Check for "Error" field
        //        if (parsedResult.ContainsKey("Error"))
        //        {
        //            DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
        //            DC.ItemSts = false;

        //            DC.ErrorLogFile(DC.SERVFILELOC, $"29Fail:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
        //            return false;
        //        }

        //        // Extract and log fields
        //        DC.dpID = parsedResult.SelectToken("patronid")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoPatronId:AA{DC.dpID}");

        //        DC.userName = parsedResult.SelectToken("name")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoUserName:AA{DC.dpID}:AE → {DC.userName}");

        //        DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoItemId:AA{DC.dpID}:AB → {DC.ItemId}");

        //        DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoTitle:AA{DC.dpID}:AJ → {DC.TitleId}");

        //        string dueDate = parsedResult.SelectToken("duedate")?.ToString() ?? "-";
        //        DC.ItemDueDate = dueDate;
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoDueDate:AA{DC.dpID}:AH → {DC.ItemDueDate}");

        //        // Optional: Handle fine if needed
        //        string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
        //        DC.BookFine = "Rs." + fineAmount;
        //        DC.PatronFineAmt = DC.BookFine;
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoFine:AA{DC.dpID}:BV → {DC.BookFine}");

        //        // Final status
        //        DC.ItemSts = true;
        //        DC.ItemErr = "";

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → {DC.ItemErr}:BV → {DC.BookFine}");
        //    }
        //    catch (Exception e)
        //    {
        //        DC.errMsg = "Exception occurred during renew item processing.";
        //        DC.ItemSts = false;

        //        DC.ErrorLogFile(DC.SERVFILELOC, $"29Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");

        //        sts = false;
        //    }

        //    return sts;
        //}

    }
}



//using System;
//using System.Net;
//using System.IO;
//using Newtonsoft.Json.Linq;
//using System.Text;

//namespace _2CQR
//{
//    public class JSSLibSoftL1
//    {
//        To send http request
//        private readonly string baseUrl = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];
//        private readonly string username = DC.dAHolder[(int)DC.dAName.SUN];
//        private readonly string password = DC.dAHolder[(int)DC.dAName.SPass];

//        For Post Api
//        public bool PostApi(string method)
//        {
//            DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "###Req_Method:" + method);
//            bool sts = false;
//            string json = "";
//            try
//            {
//                HttpWebRequest httpWebRequestQR = null;
//                ServicePointManager.Expect100Continue = true;
//                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // Updated security protocol

//                Construct the HTTP request
//                httpWebRequestQR = getMethod(method);
//                json = FrameMsg(method);
//                if (httpWebRequestQR == null) return false; // Return if httpWebRequestQR is null

//                httpWebRequestQR.Timeout = 30000;
//                httpWebRequestQR.ReadWriteTimeout = 30000;


//                Determine if the method requires a POST request
//                httpWebRequestQR.ContentType = "application/json"; // Set content type to JSON
//                using (var streamWriter = new StreamWriter(httpWebRequestQR.GetRequestStream()))
//                {
//                    streamWriter.Write(json);
//                    streamWriter.Flush();
//                }
//                var response = (HttpWebResponse)httpWebRequestQR.GetResponse();
//                using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
//                {
//                    string json_text = streamReader.ReadToEnd();
//                    sts = getResponse(json_text, method);
//                    string json_text = streamReader.ReadToEnd();
//                     Passing request JSON into getResponse
//                    sts = getResponse(json_text, method, json);
//                }

//                using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
//                {
//                    string jsonResponse = streamReader.ReadToEnd(); // Response JSON
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"63Resp:AA{DC.dpID} → {jsonResponse}");

//                    sts = getResponse(jsonResponse, method, json); // ✅ Pass response and request separately
//                }

//                return sts;
//            }
//            catch (WebException e)
//            {
//                string responseText = "";
//                if (e.Response != null)
//                {
//                    using (var responseStream = e.Response.GetResponseStream())
//                    using (var reader = new StreamReader(responseStream ?? Stream.Null))
//                    {
//                        responseText = reader.ReadToEnd();
//                    }
//                }
//                DC.ErrorLogFile(DC.SERVFILELOC, $"!!!Exception!!! Timeout or WebException: {e.Message}. Method: {method}. Request: {json}. Response: {responseText}");
//                DC.errMsg = e.Status.ToString(); // More specific error
//                return false;
//            }

//            catch (WebException e)
//            {
//                using (var responseStream = e.Response?.GetResponseStream())
//                using (var reader = new StreamReader(responseStream ?? Stream.Null))
//                {
//                    string responseText = reader.ReadToEnd();
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"!!!Exception!!! {e.Message}. Response: {responseText}");
//                }
//                DC.errMsg = "Web Exception";
//                return false;
//            }
//        }

//        private string FrameMsg(string method)
//        {
//            string sts = "";
//            try
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "FrameMsgStart");
//                sts = ReplaceI(System.IO.File.ReadAllText(@"St6/" + method + ".txt"));
//                DC.ErrorLogFile(DC.ERRFILELOC, "FrameMsgResponse" + sts);
//            }
//            catch (Exception e)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "EJSSLibFM10006:" + e.ToString());
//            }
//            return sts;
//        }

//        private string ReplaceI(string text)
//        {
//            string text1 = text;
//            try
//            {
//                text1 = text.Replace("<<BranchCode>>", DC.dAHolder[(int)DC.dAName.SInsID]);
//                text1 = text1.Replace("<<PatronId>>", DC.dpID);
//                text1 = text1.Replace("<<ItemId>>", DC.ItemId);
//                text1 = text1.Replace("<<Username>>", DC.dAHolder[(int)DC.dAName.SUN]);
//                text1 = text1.Replace("<<Password>>", DC.dAHolder[(int)DC.dAName.SPass]);
//            }
//            catch (Exception e)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "EJS10002:" + e.ToString());
//            }
//            return text1;
//        }

//        public HttpWebRequest getMethod(string method)
//        {
//            HttpWebRequest http = null;
//            try
//            {
//                string url = baseUrl + method; // Use baseUrl for constructing the URL
//                http = (HttpWebRequest)WebRequest.Create(url);
//                http.Method = "POST"; // Assuming all other methods are POST         
//                http.Headers["Authorization"] = SetAuthorizationHeader(http); // Set the authorization header on the HTTP request

//                DC.ErrorLogFile(DC.SERVFILELOC, "Request URL: " + url + " Method: " + http.Method);
//                DC.ErrorLogFile(DC.SERVFILELOC, "Method: " + http.Method);
//            }
//            catch (Exception e)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "EPatnaGM10001:" + e.ToString());
//            }
//            return http;
//        }

//        private string SetAuthorizationHeader(HttpWebRequest request)
//        {
//            try
//            {
//                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
//                return $"Basic {authString}"; // Set authorization header on the request
//            }
//            catch (Exception e)
//            {
//                Log or handle the exception as needed
//                DC.ErrorLogFile(DC.ERRFILELOC, "ELibSoftSA10001:" + e.ToString());
//                return string.Empty; // Return an empty string or handle it appropriately
//            }
//        }

//        private bool getResponse(string resultQR, string method, string requestJson = "")
//        {
//            bool sts = false;

//            DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "Method: " + method + " Req_JSON: " + requestJson);
//            DC.ErrorLogFile(DC.SERVFILELOC, $"63RawJsonResp:AA{DC.dpID} → {resultQR}");

//            switch (method.ToLower())
//            {
//                case "lookupuser":
//                    sts = getResponseLookupUser(resultQR); // ✅ correct value
//                    break;
//                case "lookupitem":
//                    sts = getResponseLookupItem(resultQR);
//                    break;
//                case "checkoutitem":
//                    sts = getResponseCheckoutItem(resultQR);
//                    break;
//                case "checkinitem":
//                    sts = getResponseCheckinItem(resultQR);
//                    break;
//                case "renewitem":
//                    sts = getResponseRenewItem(resultQR);
//                    break;
//            }

//            return sts;
//        }



//        private bool getResponseLookupUser(string json)
//        {
//            string temperr = "";
//            bool sts = true;
//            DC.IssueBookDetails = new string[3];
//            DC.tempPath = "";
//            DC.PhotoShow = false;

//            try
//            {
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64RawResp:AA{DC.dpID} → {json}");

//                JObject parsedResult = JObject.Parse(json); // Ensure json is a valid response, not request

//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"64Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
//                );

//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemSts = false;
//                    DC.ItemErr = parsedResult["Error"]?.ToString();
//                    DC.errMsg = DC.ItemErr;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"64FailError:AA{DC.dpID}:AF → {DC.errMsg}");
//                    return false;
//                }

//                JToken token = parsedResult;

//                DC.ItemSts = true;
//                DC.ItemErr = "";

//                DC.userName = token.SelectToken("name")?.ToString() ?? "";
//                DC.Department = token.SelectToken("department")?.ToString() ?? "";
//                DC.mobileNo = token.SelectToken("mobile")?.ToString() ?? "";
//                DC.emailId = token.SelectToken("email")?.ToString() ?? "";
//                DC.PatronFineAmt = token.SelectToken("fine")?.ToString() ?? "0";
//                var photoBase64 = token.SelectToken("photo")?.ToString();

//                if (!string.IsNullOrEmpty(photoBase64))
//                {
//                    try
//                    {
//                        Just store the Base64 string(no decoding or saving to file)
//                        DC.tempPath = photoBase64;
//                        DC.PhotoShow = true;

//                        DC.ErrorLogFile(DC.ERRFILELOC, "INFO: Photo Base64 value received and stored successfully.");
//                    }
//                    catch (Exception ex)
//                    {
//                        DC.PhotoShow = false;
//                        DC.ErrorLogFile(DC.ERRFILELOC, "ERROR: Failed to store photo Base64 value: " + ex.Message);
//                    }
//                }
//                else
//                {
//                    DC.PhotoShow = false;
//                    DC.ErrorLogFile(DC.ERRFILELOC, "WARN: No photo data found in API response.");
//                }

//                string limitStr = token.SelectToken("limit")?.ToString() ?? "0";
//                int totalBooksAllowed = int.TryParse(limitStr, out int lim) ? lim : 0;
//                DC.TotalBooksAllowed = totalBooksAllowed.ToString();

//                DC.BooksCheckedOut = int.TryParse(token.SelectToken("loaneditemscount")?.ToString(), out int loaned) ? loaned : 0;

//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoUN:AA{DC.dpID} → {DC.userName}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoDept:AA{DC.dpID} → {DC.Department}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoMobNo:AA{DC.dpID} → {DC.mobileNo}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoEmail:AA{DC.dpID} → {DC.emailId}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoFine:AA{DC.dpID} → {DC.PatronFineAmt}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoTotalBooks:AA{DC.dpID} → {DC.TotalBooksAllowed}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoBooksCheckedOut:AA{DC.dpID} → {DC.BooksCheckedOut}");

//                DC.IssueBookDetails = null;
//                DC.OverdueBookDetails = null;

//                if (DC.BooksCheckedOut > 0)
//                {
//                    JArray loanedItemsArray = (JArray)(token.SelectToken("loaneditems") ?? new JArray());
//                    string issue = "", overdue = "";

//                    foreach (JObject obj in loanedItemsArray)
//                    {
//                        DateTime dueDate = DateTime.TryParse(obj.SelectToken("duedate")?.ToString(), out DateTime dt) ? dt : DateTime.MinValue;
//                        string entry = (obj.SelectToken("itemid")?.ToString() ?? "") + ";" +
//                                       dueDate.ToString("dd-MM-yyyy") + ";" +
//                                       (obj.SelectToken("title")?.ToString() ?? "") + "^^";

//                        DC.ErrorLogFile(DC.SERVFILELOC, $"64LoanedItem:AA{DC.dpID} → {entry}");

//                        if (dueDate != DateTime.MinValue)
//                        {
//                            if (dueDate.Date >= DateTime.Now.Date)
//                                issue += entry;
//                            else
//                                overdue += entry;
//                        }
//                    }

//                    DC.IssueBookDetails = issue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
//                    DC.OverdueBookDetails = overdue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
//                    temperr = issue + overdue;
//                }

//                if (DC.Functionality == 0)
//                {
//                     if (int.Parse(DC.TotalBooksAllowed) - DC.BooksCheckedOut < 0 && DC.Functionality != 2)
//                    int totalAllowed = 0;
//                    if (int.TryParse(DC.TotalBooksAllowed, out totalAllowed) && totalAllowed == 0)
//                    {

//                        DC.errMsg = "Patron exceeded the Limit. Please contact Library Staff";
//                        DC.patronReachMaxLimit = true;
//                        DC.ErrorLogFile(DC.SERVFILELOC, $"64IFailLimitExceed:AA{DC.dpID} → {DC.errMsg}");
//                        return false;
//                    }
//                }
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64Success:AA{DC.dpID} → {DC.userName} | Books: {temperr} | Fine: {DC.PatronFineAmt}");
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Not a Valid Patron";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64Exception :AA{DC.dpID} → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"EJSSLib1008: {DC.errMsg} {e}");
//                return false;
//            }

//            return sts;
//        }


//        LookUp Item
//        private bool getResponseLookupItem(string json)
//        {
//            bool sts = true;

//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseLookupItem");

//                DC.ErrorLogFile(DC.SERVFILELOC, $"17RawJsonResp:AA{DC.dpID} → {json}");

//                JObject parsedResult = JObject.Parse(json);
//                DC.ErrorLogFile(DC.SERVFILELOC, $"17ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

//                Handle error in response
//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error";
//                    DC.ItemSts = false;

//                    DC.ErrorLogFile(DC.SERVFILELOC, $"18FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                    return false;
//                }

//                Extract item info
//                DC.circulationStatus = parsedResult.SelectToken("circulationstatus")?.ToString() ?? "";
//                string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
//                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";
//                DC.ItemDueDate = parsedResult.SelectToken("duedate")?.ToString() ?? "";

//                Format fine values
//                DC.PatronFineAmt = "Rs." + fineAmount;
//                DC.BookFine = "Rs." + fineAmount;

//                Log extracted fields
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoCirStatus:AA{DC.dpID} → {DC.circulationStatus}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoFine:AA{DC.dpID} → PatronFine: {DC.PatronFineAmt} | BookFine: {DC.BookFine}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoTitle:AA{DC.dpID} → {DC.TitleId}");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoDueDate:AA{DC.dpID} → {DC.ItemDueDate}");

//                if (DC.circulationStatus.Equals("issued", StringComparison.OrdinalIgnoreCase))
//                {
//                    DC.ItemSts = false;
//                    DC.ItemErr = "Item is already issued.";
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"18FailIssued:AA{DC.dpID} → Item {DC.ItemId} already issued.");
//                    return false;
//                }
//                else
//                {
//                    DC.ItemSts = true;
//                    DC.ItemErr = "";
//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"18Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:BV → {DC.PatronFineAmt}:AF → {DC.ItemErr}"
//                    );
//                }
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Exception in item lookup.";
//                DC.ItemSts = false;

//                DC.ErrorLogFile(DC.SERVFILELOC, $"18Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");

//                sts = false;
//            }

//            return sts;
//        }


//        private bool getResponseCheckoutItem(string resultQR)
//        {
//            bool sts = true;

//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckoutItem");

//                DC.ErrorLogFile(DC.SERVFILELOC, $"12RawJsonResp:AA{DC.dpID} → {resultQR}");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(DC.SERVFILELOC, $"12ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

//                string statusMessage = parsedResult.SelectToken("status_message")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoStatusMessage:AA{DC.dpID} → {statusMessage}");

//                Check for failure conditions
//                if (statusMessage == "Item already Issued to another patron." || DC.circulationStatus == "issued")//|| DC.circulationStatus == "issued"
//                    {
//                        DC.ItemErr = statusMessage == "Item already Issued to another patron."
//                            ? statusMessage
//                            : "Item is already issued (from circulation status).";

//                        DC.ItemSts = false;
//                        DC.ErrorLogFile(DC.SERVFILELOC, $"12FailIssued:AA{DC.dpID}:AFItemErr → {DC.ItemErr}");
//                        return false;
//                    }
//                if (DC.Functionality == 0)
//                {
//                    if (int.Parse(DC.TotalBooksAllowed) - DC.BooksCheckedOut < 0 && DC.Functionality != 2)
//                        int totalAllowed = 0;
//                    if (int.TryParse(DC.TotalBooksAllowed, out totalAllowed) && totalAllowed == 0)
//                    {

//                        DC.errMsg = "Patron exceeded the Limit. Please contact Library Staff";
//                        DC.patronReachMaxLimit = true;
//                        DC.ErrorLogFile(DC.SERVFILELOC, $"64IFailLimitExceed:AA{DC.dpID} → {DC.errMsg}");
//                        return false;
//                    }
//                }
//                if (!string.IsNullOrEmpty(statusMessage) &&
//                    statusMessage != "Success" &&
//                    statusMessage != "Book Renewed Successfully")
//                {
//                    DC.ItemErr = statusMessage;
//                    DC.ItemSts = false;

//                    DC.ErrorLogFile(DC.SERVFILELOC, $"12FailStatus:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                    return false;
//                }

//                Get "data" token or fallback to root
//               JToken token = parsedResult.SelectToken("data") ?? parsedResult;
//                DC.ErrorLogFile(DC.SERVFILELOC, $"12ResolvedData:AA{DC.dpID} → {token.ToString(Newtonsoft.Json.Formatting.None)}");

//                if (token != null)
//                {
//                    DC.TitleId = token.SelectToken("title")?.ToString() ?? "";
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoTitle:AA{DC.dpID} → {DC.TitleId}");

//                    string dueDateRaw = token.SelectToken("duedate")?.ToString();
//                    DateTime dueDate = !string.IsNullOrEmpty(dueDateRaw)
//                        ? DateTime.Parse(dueDateRaw)
//                        : DateTime.Now;

//                    DC.ItemDueDate = dueDate.ToString("dd-MM-yyyy");
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"12InfoDueDate:AA{DC.dpID} → {DC.ItemDueDate}");

//                    Optionally handle fine(if needed later)
//                     string fine = token.SelectToken("fine")?.ToString() ?? "0";
//                    DC.PatronFineAmt = "Rs." + fine;

//                    DC.ItemSts = true;
//                    DC.ItemErr = "";

//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"12Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → {DC.ItemErr}"
//                    );
//                }
//                else
//                {
//                    DC.ItemErr = "Data is missing in the response.";
//                    DC.ItemSts = false;

//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"12FailNoData:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}"
//                    );
//                }
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Exception occurred during checkout item processing.";
//                DC.ItemSts = false;

//                DC.ErrorLogFile(DC.SERVFILELOC, $"12Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");

//                sts = false;
//            }
//            return sts;
//        }


//        private bool getResponseCheckinItem(string resultQR)
//        {
//            bool sts = true;

//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckinItem");

//                DC.ErrorLogFile(DC.SERVFILELOC, $"09RawJsonResp:AA{DC.dpID} → {resultQR}");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(DC.SERVFILELOC, $"09ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

//                Check if error exists
//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
//                    DC.ItemSts = false;

//                    DC.ErrorLogFile(DC.SERVFILELOC, $"09Fail:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                    return false;
//                }

//                Extract values from successful response

//               DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoItemId:AA{DC.dpID} → {DC.ItemId}");

//                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoTitle:AA{DC.dpID} → {DC.TitleId}");

//                string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
//                DC.ItemDueDate = "Rs." + fineAmount;
//                DC.BookFine = "Rs." + fineAmount;

//                DC.ErrorLogFile(DC.SERVFILELOC, $"09InfoFine:AA{DC.dpID}:BV → {DC.ItemDueDate}");

//                DC.ItemSts = true;
//                DC.ItemErr = "";

//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"09Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AF → {DC.ItemErr}:BV → {DC.ItemDueDate}"
//                );
//            }
//            catch (Exception e)
//            {
//                DC.ItemSts = false;
//                DC.errMsg = "Exception occurred during check-in processing.";

//                DC.ErrorLogFile(DC.SERVFILELOC, $"09Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"EJS1011: {e}");

//                sts = false;
//            }

//            return sts;
//        }


//        private bool getResponseRenewItem(string resultQR)
//        {
//            bool sts = true;

//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseRenewItem");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29ParsedResult:AA{DC.dpID} → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}");

//                Check for "Error" field
//                if (parsedResult.ContainsKey("Error"))
//                    {
//                        DC.ItemErr = parsedResult["Error"]?.ToString() ?? "Unknown error.";
//                        DC.ItemSts = false;

//                        DC.ErrorLogFile(DC.SERVFILELOC, $"29Fail:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                        return false;
//                    }

//                Extract and log fields
//                DC.dpID = parsedResult.SelectToken("patronid")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoPatronId:AA{DC.dpID}");

//                DC.userName = parsedResult.SelectToken("name")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoUserName:AA{DC.dpID}:AE → {DC.userName}");

//                DC.ItemId = parsedResult.SelectToken("itemid")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoItemId:AA{DC.dpID}:AB → {DC.ItemId}");

//                DC.TitleId = parsedResult.SelectToken("title")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoTitle:AA{DC.dpID}:AJ → {DC.TitleId}");

//                string dueDate = parsedResult.SelectToken("duedate")?.ToString() ?? "-";
//                DC.ItemDueDate = dueDate;
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoDueDate:AA{DC.dpID}:AH → {DC.ItemDueDate}");

//            Optional: Handle fine if needed
//                string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";
//                DC.BookFine = "Rs." + fineAmount;
//                DC.PatronFineAmt = DC.BookFine;
//                DC.ErrorLogFile(DC.SERVFILELOC, $"29InfoFine:AA{DC.dpID}:BV → {DC.BookFine}");

//                Final status
//                DC.ItemSts = true;
//                DC.ItemErr = "";

//                DC.ErrorLogFile(DC.SERVFILELOC, $"29Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → {DC.ItemErr}:BV → {DC.BookFine}");
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Exception occurred during renew item processing.";
//                DC.ItemSts = false;

//                DC.ErrorLogFile(DC.SERVFILELOC, $"29Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");

//                sts = false;
//            }

//            return sts;
//        }
//        private bool getResponse(string resultQR, string method, string json = "")
//        {
//            bool sts = false;
//            DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "Method:" + method + " JSON: " + json);
//            switch (method)
//            {
//                case "lookupuser":
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"63RawJson:AA{DC.dpID} → {json}");
//                    sts = getResponseLookupUser(resultQR);
//                    break;
//                case "lookupitem":
//                    sts = getResponseLookupItem(resultQR);
//                    break;
//                case "checkoutitem":
//                    sts = getResponseCheckoutItem(resultQR);
//                    break;
//                case "checkinitem":
//                    sts = getResponseCheckinItem(resultQR);
//                    break;
//                case "renewitem":
//                    sts = getResponseRenewItem(resultQR);
//                    break;
//            }
//            return sts;
//        }

//        LookUp User
//                private bool getResponseLookupUser(string json)
//        {
//            string temperr = "";
//            bool sts = true;
//            DC.IssueBookDetails = new string[3];

//            try
//            {
//                 Log raw API response for debugging
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64RawResp:AA{DC.dpID} → {json}");
//                /* ( 6/17/2025 1:02:19 PM ) - 64RawResp:AA22-1305 → {
//"patronid":"22-1305",
//"inspass":adminjss321,  
//"loaneditems": "Y",
//"overdue items":"Y" 
//}
// */
//                 Parse the JSON response
//                JObject parsedResult = JObject.Parse(json); //while executing this line exception throwing

//                 Log parsed JSON
//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"64Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
//                );

//                 Handle error response
//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemSts = false;
//                    DC.ItemErr = parsedResult["Error"]?.ToString();
//                    DC.errMsg = DC.ItemErr;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"64FailError:AA{DC.dpID}:AF → {DC.errMsg}");
//                    return false;
//                }

//                 Safe assignment from JSON tokens
//                JToken token = parsedResult;

//                DC.ItemSts = true;
//                DC.ItemErr = "";

//                 Extract patron info safely
//                DC.userName = token.SelectToken("name")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoUN:AA{DC.dpID}:AEUserName → {DC.userName}");

//                DC.Department = token.SelectToken("department")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoDept:AA{DC.dpID}:Department → {DC.Department}");

//                DC.mobileNo = token.SelectToken("mobile")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoMobNo:AA{DC.dpID}:BFMobileNo → {DC.mobileNo}");

//                DC.emailId = token.SelectToken("email")?.ToString() ?? "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoemailId:AA{DC.dpID}:AEEmailID → {DC.emailId}");

//                DC.PatronFineAmt = token.SelectToken("fine")?.ToString() ?? "0";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoemailIdFine:AA{DC.dpID}:BVFineAmount → {DC.PatronFineAmt}");

//                string limitStr = token.SelectToken("limit")?.ToString() ?? "0";
//                int totalBooksAllowed = int.TryParse(limitStr, out int lim) ? lim : 0;
//                DC.TotalBooksAllowed = totalBooksAllowed.ToString();
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoTotalBooks:AA{DC.dpID}:TotalBooksAllowed → {DC.TotalBooksAllowed}");

//                DC.BooksCheckedOut = int.TryParse(token.SelectToken("loaneditemscount")?.ToString(), out int loaned) ? loaned : 0;
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoBooksCheckOut:AA{DC.dpID}:AUBooksCheckedOut → {DC.BooksCheckedOut}");

//                DC.IssueBookDetails = null;
//                DC.OverdueBookDetails = null;

//                 Process loaned items only if count > 0
//                if (DC.BooksCheckedOut > 0)
//                {
//                    JArray loanedItemsArray = (JArray)(token.SelectToken("loaneditems") ?? new JArray());
//                    string issue = "", overdue = "";

//                    foreach (JObject obj in loanedItemsArray)
//                    {
//                        DateTime dueDate = DateTime.TryParse(obj.SelectToken("duedate")?.ToString(), out DateTime dt) ? dt : DateTime.MinValue;
//                        string entry = (obj.SelectToken("itemid")?.ToString() ?? "") + ";" +
//                                       dueDate.ToString("dd-MM-yyyy") + ";" +
//                                       (obj.SelectToken("title")?.ToString() ?? "") + "^^";

//                        DC.ErrorLogFile(DC.SERVFILELOC, $"64InfoLoanedItems:AA{DC.dpID}:LoanedItem → {entry}");

//                        if (dueDate != DateTime.MinValue)
//                        {
//                            if (dueDate.Date >= DateTime.Now.Date)
//                                issue += entry;
//                            else
//                                overdue += entry;
//                        }
//                    }

//                    DC.IssueBookDetails = issue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
//                    DC.OverdueBookDetails = overdue.Split(new[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
//                    temperr = issue + overdue;
//                }

//                 Patron limit check
//                if (int.Parse(DC.TotalBooksAllowed) - DC.BooksCheckedOut < 0 && DC.Functionality != 2)
//                {
//                    DC.errMsg = "Patron exceeded the Limit. Please contact Library Staff";
//                    DC.patronReachMaxLimit = true;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"64IFailLimitExceed:AA{DC.dpID}:LimitExceed → {DC.patronReachMaxLimit}:AFErrMsg → {DC.errMsg}");
//                    return false;
//                }

//                 Final success log
//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"64Success:AA{DC.dpID}:AE → {DC.userName}:AUM → {DC.TotalBooksAllowed}:AUC → {DC.BooksCheckedOut}:AU → {temperr}:BV → {DC.PatronFineAmt}:AF → {DC.errMsg}"
//                );
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Not a Valid Patron";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"64Exception :AA{DC.dpID}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"EJSSLib1008: {DC.errMsg} {e}");
//                return false;
//            }

//            return sts;
//        }


//        private bool getResponseLookupItem(string resultQR)
//        {
//            bool sts = true;
//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckOutItem");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(
//   DC.SERVFILELOC,
//   $"17Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
//);
//                 If Error key exists, handle it
//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemErr = parsedResult["Error"]?.ToString();
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"18FailError:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                    return false;
//                }

//                 Directly access root fields (no "data" or "status_message")
//                DC.circulationStatus = (string)parsedResult.SelectToken("circulationstatus");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoCirStatus:AA{DC.dpID}:CirculationStatus → {DC.circulationSts}");

//                string fineAmount = parsedResult.SelectToken("fine")?.ToString() ?? "0";

//                 Handle fine
//                DC.PatronFineAmt = "Rs." + fineAmount;
//                DC.BookFine = "Rs." + fineAmount;
//                DC.ErrorLogFile(
//                 DC.SERVFILELOC,
//                 $"18Info:AA{DC.dpID}:BVpatronFine → {DC.PatronFineAmt}:BookFine → {DC.BookFine}"
//             );
//                 Handle title
//                DC.TitleId = (string)parsedResult.SelectToken("title");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18InfoTitle:AA{DC.dpID}:AJTitle → {DC.TitleId}");

//                if (DC.circulationStatus == "issued")
//                {
//                    DC.ItemSts = false;
//                    DC.ItemErr = "Item is already issued.";
//                    DC.ItemSts = true;
//                    DC.ItemErr = "";
//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"18Fail:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:BV → {DC.PatronFineAmt}:AF → {DC.ItemErr}"
//                    );
//                }
//                else
//                {
//                    DC.ItemSts = true;
//                    DC.ItemErr = "";
//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"18Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:BV → {DC.PatronFineAmt}:AF → {DC.ItemErr}"
//                    );
//                }
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Exception in item lookup.";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"18Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");
//                sts = false;
//            }
//            return sts;
//        }


//        Checkout and Renew
//                private bool getResponseCheckoutItem(string resultQR)
//        {
//            bool sts = true;
//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckOutItem");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(
//  DC.SERVFILELOC,
//  $"12Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
//);
//                 Try reading "status_message" if present
//                string statusMessage = parsedResult.SelectToken("status_message")?.ToString();
//                DC.ErrorLogFile(DC.SERVFILELOC, $"11InfoStatusMessage:AA{DC.dpID}:AFstatusMessage → {statusMessage}");

//                 Check for known failure messages
//                if ((statusMessage == "Item already Issued to another patron.")|| (DC.circulationStatus == "issued"))
//                {
//                    DC.ItemErr = statusMessage;
//                    DC.ItemSts = false;
//                    return false;
//                }
//                if ((statusMessage == "Item already Issued to another patron.") || (DC.circulationStatus == "issued"))
//                {
//                    if (statusMessage == "Item already Issued to another patron.")
//                    {
//                        DC.ItemErr = statusMessage;
//                    }
//                    else if (DC.circulationStatus == "issued")
//                    {
//                        DC.ItemErr = "Item is already issued (from circulation status).";
//                    }

//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"120Fail:AA{DC.dpID}:AFItemStatus → {DC.ItemSts}:ItemErr → {DC.ItemErr}");

//                    return false;
//                }

//                else if (!string.IsNullOrEmpty(statusMessage) && statusMessage != "Success" && statusMessage != "Book Renewed Successfully")
//                {
//                    DC.ItemErr = statusMessage;
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"120Fail:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                    return false;
//                }

//                 Try accessing "data" if present; else treat root as data
//                JToken token = parsedResult.SelectToken("data") ?? parsedResult;
//                 Log what token was resolved
//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"121InfoData:AA{DC.dpID}:AFData → {token.ToString(Newtonsoft.Json.Formatting.None)}"
//                );

//                 Check for data presence
//                if (token != null)
//                {
//                    DC.TitleId = token.SelectToken("title")?.ToString();
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"121InfoTitle:AA{DC.dpID}:AJTitle → {DC.TitleId}");

//                    DateTime dueDate = token.SelectToken("duedate") != null
//                        ? DateTime.Parse(token.SelectToken("duedate").ToString())
//                        : DateTime.Now;

//                    DC.ItemDueDate = dueDate.ToString("dd-MM-yyyy");
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"121InfoDueDate:AA{DC.dpID}:AHDueDate → {DC.ItemDueDate}");

//                    if (DC.Functionality == 3)
//                    {
//                        string fine = token.SelectToken("fine")?.ToString() ?? "0";
//                        DC.PatronFineAmt = fine;
//                    }

//                    DC.ItemSts = true;
//                    DC.ItemErr = "";

//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"121Success:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → {DC.ItemErr}"
//                    );
//                }
//                else
//                {
//                    DC.ItemErr = "Data is missing in the response.";
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(
//                        DC.SERVFILELOC,
//                        $"120Fail:AA{DC.dpID}:AB → {DC.ItemId}:AJ → {DC.TitleId}:AH → {DC.ItemDueDate}:AF → {DC.ItemErr}"
//                    );
//                }
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Exception occurred during checkout item processing.";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"120Exception:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");
//                sts = false;
//            }

//            return sts;
//        }


//    //    CheckIn Item
//                private bool getResponseCheckinItem(string resultQR)
//        {
//            bool sts = true;
//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckinItem");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(
//  DC.SERVFILELOC,
//  $"09Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
//);

//               //  Check if it's an error response
//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemErr = parsedResult["Error"]?.ToString();
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"100Fail:AA{DC.dpID}:AB → {DC.ItemId}:AF → {DC.ItemErr}");
//                    return false;
//                }

//                // No error, so we assume it's a success

//                // Assign values from the successful response
//                DC.ItemId = (string)parsedResult.SelectToken("itemid");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"101InfoItem:AA{DC.dpID}:AB → {DC.ItemId}");

//                DC.TitleId = (string)parsedResult.SelectToken("title");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"101InfoTitle:AA{DC.dpID}:AJ → {DC.TitleId}");

//                DC.ItemDueDate = "Rs." + (parsedResult.SelectToken("fine")?.ToString() ?? "0");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"101InfoDueDate:AA{DC.dpID}:BV → {DC.ItemDueDate}");

//                DC.ItemSts = true;
//                DC.ItemErr = "";

//              //   Log the details
//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"101Success:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:BV{DC.ItemDueDate}"
//                );
//            }
//            catch (Exception e)
//            {
//               //  Log any exception
//                DC.ErrorLogFile(DC.SERVFILELOC, $"100Exception:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"EJS1011: {e}");
//                sts = false;
//            }
//            return sts;
//        }

//       // Renew Item
//         private bool getResponseRenewItem(string resultQR, string requestedPatronId)
//        //        private bool getResponseRenewItem(string resultQR)
//        {
//            bool sts = true;
//            try
//            {
//                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseRenewOutItem");

//                JObject parsedResult = JObject.Parse(resultQR);
//                DC.ErrorLogFile(
//  DC.SERVFILELOC,
//  $"29Info:AA{DC.dpID}:AFParsedResult → {parsedResult.ToString(Newtonsoft.Json.Formatting.None)}"
//);
//              //   Check if it's an error response
//                if (parsedResult.ContainsKey("Error"))
//                {
//                    DC.ItemErr = parsedResult["Error"]?.ToString();
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"300Fail:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}");
//                    return false;
//                }

//               //  Validate if patronid matches the requested patron id
//                string responsePatronId = (string)parsedResult.SelectToken("patronid");

//                if (string.IsNullOrEmpty(responsePatronId) || !responsePatronId.Equals(requestedPatronId, StringComparison.OrdinalIgnoreCase))
//                {
//                    DC.ItemErr = $"Patron ID mismatch. Expected: {requestedPatronId}, but got: {responsePatronId}";
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.SERVFILELOC, $"300Fail:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}");
//                    return false;
//                }

//               //  No error, patron id matches, so assume success

//                DC.dpID = (string)parsedResult.SelectToken("patronid");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"301InfoID:AA{DC.dpID}:AA → {DC.dpID}");

//                DC.userName = (string)parsedResult.SelectToken("name");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"301InfoUserName:AA{DC.dpID}:AE → {DC.userName}");

//                DC.ItemId = (string)parsedResult.SelectToken("itemid");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"301InfoItem:AA{DC.dpID}:AB → {DC.ItemId}");

//                DC.TitleId = (string)parsedResult.SelectToken("title");
//                DC.ErrorLogFile(DC.SERVFILELOC, $"301InfoTitle:AA{DC.dpID}:AJ → {DC.TitleId}");

//               //  For due date, check if it exists
//                string dueDate = (string)parsedResult.SelectToken("duedate") ?? "-";
//                DC.ItemDueDate = dueDate;
//                DC.ErrorLogFile(DC.SERVFILELOC, $"301InfoDueDate:AA{DC.dpID}:AH → {DC.ItemDueDate}");

//                DC.ItemSts = true;
//                DC.ItemErr = "";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"301Info → Itemsts:{DC.ItemSts}:ItemErr → {DC.ItemErr}");

//               //  If fine exists, you may want to parse or store it as well, example:
//                 string fine = (parsedResult.SelectToken("fine")?.ToString() ?? "0");
//               //  You can add this as needed

//             //    Log the successful renewal
//                DC.ErrorLogFile(
//                    DC.SERVFILELOC,
//                    $"301Success:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:BV{DC.ItemDueDate}"
//                );
//            }
//            catch (Exception e)
//            {
//                DC.errMsg = "Exception occurred during renew item processing.";
//                DC.ErrorLogFile(DC.SERVFILELOC, $"300Exception:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.errMsg}");
//                DC.ErrorLogFile(DC.ERRFILELOC, $"ELibSoft1011: {e}");
//                sts = false;
//            }
//            return sts;
//        }
//    }
//}
