using System;
using System.Net;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Text;

namespace _2CQR
{
    public class PatnaL1
    {
        // To send http request
        private readonly string baseUrl = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1];
        private readonly string username = DC.dAHolder[(int)DC.dAName.SUN];
        private readonly string password = DC.dAHolder[(int)DC.dAName.SPass];

        // For Post Api
        public bool PostApi(string method)
        {
            DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "###Req_Method:" + method);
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

                httpWebRequestQR.Timeout = 10000;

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
                    string json_text = streamReader.ReadToEnd();
                    sts = getResponse(json_text, method);
                }
                return sts;
            }
            catch (WebException e)
            {
                using (var responseStream = e.Response?.GetResponseStream())
                using (var reader = new StreamReader(responseStream ?? Stream.Null))
                {
                    string responseText = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.SERVFILELOC, $"!!!Exception!!! {e.Message}. Response: {responseText}");
                }
                DC.errMsg = "Web Exception";
                return false;
            }
        }

        private string FrameMsg(string method)
        {
            string sts = "";
            try
            {
                sts = ReplaceI(System.IO.File.ReadAllText(@"St4/" + method + ".txt"));
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EPatnaFM10006:" + e.ToString());
            }
            return sts;
        }

        private string ReplaceI(string text)
        {
            string text1 = text;
            try
            {
                text1 = text.Replace("<<BranchCode>>", DC.dAHolder[(int)DC.dAName.SInsID]);
                text1 = text1.Replace("<<PatronId>>", DC.dpID);
                text1 = text1.Replace("<<ItemId>>", DC.ItemId);
                text1 = text1.Replace("<<Username>>", DC.dAHolder[(int)DC.dAName.SUN]);
                text1 = text1.Replace("<<Password>>", DC.dAHolder[(int)DC.dAName.SPass]);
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
                http.Headers["Authorization"] = SetAuthorizationHeader(http); // Set the authorization header on the HTTP request

                DC.ErrorLogFile(DC.SERVFILELOC, "Request URL: " + url);
                DC.ErrorLogFile(DC.SERVFILELOC, "Method: " + http.Method);
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EPatnaGM10001:" + e.ToString());
            }
            return http;
        }

        private string SetAuthorizationHeader(HttpWebRequest request)
        {
            try
            {
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                return $"Basic {authString}"; // Set authorization header on the request
            }
            catch (Exception e)
            {
                // Log or handle the exception as needed
                DC.ErrorLogFile(DC.ERRFILELOC, "EPatnaSA10001:" + e.ToString());
                return string.Empty; // Return an empty string or handle it appropriately
            }
        }

        private bool getResponse(String json, string method)
        {
            bool sts = false;
            DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "Method:" + method);
            switch (method)
            {
                case "lookupuser":
                    sts = getResponseLookupUser(json);
                    break;
                case "lookupitem":
                    sts = getResponseLookupItem(json);
                    break;
                case "checkoutitem":
                    sts = getResponseCheckoutItem(json);
                    break;
                case "checkinitem":
                    sts = getResponseCheckinItem(json);
                    break;
                case "renewitem":
                    sts = getResponseCheckoutItem(json);
                    break;
            }
            return sts;
        }

        //LookUp User   
        private bool getResponseLookupUser(string resultQR)
        {
            string temperr = "";
            bool sts = true;
            DC.IssueBookDetails = new string[3];
            try
            {
                JObject parsedResult = JObject.Parse(resultQR);
                JToken token = parsedResult.SelectToken("data");
                JToken result = parsedResult.SelectToken("status_message");

                // Check if the status message indicates a successful response
                if (result?.ToString() != "Success")
                {
                    DC.ItemErr = result?.ToString();
                    DC.ItemSts = false;
                    DC.errMsg = result?.ToString();
                    DC.ErrorLogFile(DC.SERVFILELOC, $"64:AA{DC.dpID}:AF{DC.errMsg}");
                    return false;
                }
                else
                {
                    DC.ItemSts = true;
                    DC.ItemErr = "";

                    // Check if the token is null to avoid a NullReferenceException
                    if (token != null)
                    {
                        DC.userName = (string)token.SelectToken("name");
                        DC.Department = (string)token.SelectToken("department");
                        DC.mobileNo = (string)token.SelectToken("mobile");
                        DC.emailId = (string)token.SelectToken("email");
                        DC.PatronFineAmt = (string)token.SelectToken("fine");
                        //DC.BookFine = "Rs." + (string)token.SelectToken("fine");
                        //"Rs." + 
                        JArray limitsArray = (JArray)token.SelectToken("limit");
                        int totalBooksAllowed = 0;
                        if (limitsArray != null)
                        {
                            foreach (JObject limit in limitsArray.Children<JObject>())
                            {
                                int allowedLimit = (int)limit.SelectToken("allowed_limit");
                                totalBooksAllowed += allowedLimit;
                            }
                        }

                        DC.TotalBooksAllowed = totalBooksAllowed.ToString();
                        DC.BooksCheckedOut = (int)(token.SelectToken("loaneditemscount") ?? 0);
                        DC.IssueBookDetails = null;
                        DC.OverdueBookDetails = null;
                        // If there are loaned items
                        if (DC.BooksCheckedOut > 0)
                        {
                            JArray loanedItemsArray = (JArray)token.SelectToken("loaneditems");
                            string issue = "";
                            string overdue = "";
                            foreach (JObject obj in loanedItemsArray.Children<JObject>())
                            {
                                DateTime dueDate = DateTime.Parse((string)obj.SelectToken("duedate"));
                                if (dueDate.Date >= DateTime.Now.Date)
                                {
                                    issue += (string)obj.SelectToken("itemid") + ";" + dueDate.ToString("dd-MM-yyyy") + ";" + (string)obj.SelectToken("title") + "^^";
                                }
                                else
                                {
                                    overdue += (string)obj.SelectToken("itemid") + ";" + dueDate.ToString("dd-MM-yyyy") + ";" + (string)obj.SelectToken("title") + "^^";
                                }
                            }
                            DC.IssueBookDetails = issue.Split(new string[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
                            DC.OverdueBookDetails = overdue.Split(new string[] { "^^" }, StringSplitOptions.RemoveEmptyEntries);
                            temperr = issue + overdue;
                        }

                        if (int.Parse(DC.TotalBooksAllowed) - DC.BooksCheckedOut < 0 && DC.Functionality != 2)
                        {
                            DC.errMsg = "Patron exceeded the Limit. Please contact Library Staff";
                            DC.patronReachMaxLimit = true;
                            return false;
                        }

                        // Log the details in the error log file
                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"64:AA{DC.dpID}:AE{DC.userName}:AUM{DC.TotalBooksAllowed}:AUC{DC.BooksCheckedOut}:AU{temperr}:BV{DC.PatronFineAmt}:AF{DC.errMsg}"
                        );
                    }
                    else
                    {
                        DC.errMsg = "Data is missing in the response.";
                        DC.ItemSts = false;
                        DC.ErrorLogFile(DC.SERVFILELOC, $"64:AA{DC.dpID}:AF{DC.errMsg}");
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                DC.errMsg = "Not a Valid Patron";
                DC.ErrorLogFile(DC.SERVFILELOC, $"64:AA{DC.dpID}:AF{DC.errMsg}");
                DC.ErrorLogFile(DC.ERRFILELOC, $"EPatna1008: {DC.errMsg} {e}");
                return false;
            }
            return sts;
        }


        //LookUp Item
        private bool getResponseLookupItem(string resultQR)
        {
            bool sts = true;
            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckOutItem");
                JObject parsedResult = JObject.Parse(resultQR);
                JToken token = parsedResult.SelectToken("data");
                JToken result = parsedResult.SelectToken("status_message");

                // Check the status message
                if (result?.ToString() != "Success" && result?.ToString() != "Item Found")
                {
                    DC.ItemErr = result?.ToString();
                    DC.ItemSts = false;
                }
                else
                {
                    // Check the circulation status
                    string circulationStatus = (string)token.SelectToken("circulationstatus");
                    string fineAmount = (string)token.SelectToken("fine");

                    // Assign fine amount if present, otherwise set to a default value or log an error
                    if (!string.IsNullOrEmpty(fineAmount))
                    {
                        DC.PatronFineAmt = fineAmount;
                    }
                    else
                    {
                        DC.PatronFineAmt = "0"; // Set to a default value
                        DC.ErrorLogFile(DC.ERRFILELOC, "No fine amount available for the item.");
                    }

                    if (circulationStatus == "issued")
                    {
                        DC.ItemSts = false;
                        DC.TitleId = (string)token.SelectToken("title");
                    }
                    else
                    {
                        DC.TitleId = (string)token.SelectToken("title");
                        DC.ItemSts = true;
                        DC.ItemErr = "";
                        DC.BookFine = "Rs." + (string)token.SelectToken("fine");
                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"17:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:BV{ DC.PatronFineAmt}:AF{DC.ItemErr}"
                        );
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.SERVFILELOC, $"18:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.errMsg}");
                DC.ErrorLogFile(DC.ERRFILELOC, $"EPatna1011: {e}");
                sts = false;
            }
            return sts;
        }

        //Checkout and Renew
        private bool getResponseCheckoutItem(string resultQR)
        {
            bool sts = true;
            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckOutItem");

                // Parse the JSON result
                JObject parsedResult = JObject.Parse(resultQR);
                JToken token = parsedResult.SelectToken("data");
                JToken result = parsedResult.SelectToken("status_message");

                // Check for specific conditions
                if (result?.ToString() == "Item already Issued to another patron.")
                {
                    DC.ItemErr = result?.ToString();
                    DC.ItemSts = false;
                }
                else if (result?.ToString() != "Success" && result?.ToString() != "Book Renewed Successfully")
                {
                    DC.ItemErr = result?.ToString();
                    DC.ItemSts = false;
                }
                else
                {


                    // Check if the token is not null to avoid a NullReferenceException
                    if (token != null)
                    {
                        DC.ItemDueDate = ((DateTime)token.SelectToken("duedate")).ToString("dd-MM-yyyy");
                        DC.TitleId = (string)token.SelectToken("title");

                        // Safely handle the "fine" token based on functionality
                        if (DC.Functionality == 3)
                        {
                            string fine = (string)token.SelectToken("fine");
                            DC.PatronFineAmt = fine ?? "0"; // Default to "0" if fine is null
                        }
                        DC.ItemSts = true;
                        DC.ItemErr = "";
                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"12:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                        );
                    }
                    else
                    {
                        DC.ItemErr = "Data is missing in the response.";
                        DC.ItemSts = false;
                    }
                }
            }
            catch (Exception e)
            {
                // Log the error with detailed information
                DC.ErrorLogFile(DC.SERVFILELOC, $"12:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.errMsg}");
                DC.ErrorLogFile(DC.ERRFILELOC, $"EPatna1011: {e}");
                sts = false;
            }
            return sts;
        }

        //CheckIn Item
        private bool getResponseCheckinItem(string resultQR)
        {
            bool sts = true;
            try
            {
                DC.ErrorLogCheckFile(DC.ERRFILECHKLOC, "getResponseCheckOutItem");

                JObject parsedResult = JObject.Parse(resultQR);
                JToken token = parsedResult.SelectToken("data");
                JToken result = parsedResult.SelectToken("status_message");

                // Check if the status message indicates success for check-in
                if (result?.ToString() != "Book Return Successfully")
                {
                    DC.ItemErr = result?.ToString();
                    DC.ItemSts = false;
                }
                else
                {
                    DC.ItemSts = true;
                    DC.ItemErr = "";

                    // Check if the data token is not null to avoid a NullReferenceException
                    if (token != null)
                    {
                        // Set the title and fine details
                        DC.TitleId = (string)token.SelectToken("title");
                        DC.ItemDueDate = "Rs." + (string)token.SelectToken("fine");
                        //patronid
                        DC.dpID = (string)token.SelectToken("patronid");
                        DC.userName = (string)token.SelectToken("name");

                        // Log the details in the error log file
                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"09:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:BV{DC.ItemDueDate}"
                        );
                    }
                    else
                    {
                        DC.ItemErr = "Data is missing in the response.";
                        DC.ItemSts = false;
                    }
                }
            }
            catch (Exception e)
            {
                // Log the error with detailed information
                DC.ErrorLogFile(DC.SERVFILELOC, $"10:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.errMsg}");
                DC.ErrorLogFile(DC.ERRFILELOC, $"EJS1011: {e}");
                sts = false;
            }
            return sts;
        }
    }
}
