using System;
using System.Text;
using System.Net;
using System.Xml;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace _2CQR
{
    public class BNMITL1
    {
        // To send http request
        HttpWebRequest httpWebRequest;

        // To frame messages
        public string LookUpUser(string baseUrl)
        {
            if (string.IsNullOrEmpty(DC.dpID))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "MemberId Not found" + "-" + DC.dpID);
                return "false"; // Return early if memberId is not provided.
            }
            //API Link
            string url = $"{baseUrl}MemberDetailsCt?memberId={DC.dpID}";
            DC.ErrorLogFile(DC.ERRFILELOC, "LookUp User URL: " + url);

            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        JObject jsonResponse = JObject.Parse(responseData);
                        var member = jsonResponse["member"]?[0]?[0];
                        if (member != null)
                        {
                            DC.dpID = member["Fld_Member_Id"]?.ToString() ?? string.Empty;
                            DC.userName = member["Fld_First_Name"]?.ToString() ?? string.Empty;
                            DC.ErrorLogFile(DC.SERVFILELOC, "64:AA" + DC.dpID + ":AE" + DC.userName + ":AF" + DC.errMsg);
                            DC.ItemErr = "";
                           string accountStatus = Accounts(baseUrl);
                            return "Success";
                        }
                        else
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "No details found for the provided Member ID" + "-" + DC.dpID);
                            return "false";
                        }
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Failed to fetch details. Server returned an error." + "-" + DC.dpID);
                    }
                    return "false";
                }
               
            }
            catch (WebException ex)

            {
                using (var errorResponse = ex.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    JObject jsonError = JObject.Parse(errorData);
                    DC.ErrorLogFile(DC.ERRFILELOC, "Error: Unable to process the request.");
                    return jsonError["error"]?.ToString() ?? "Error: Unable to process the request.";
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error" + ex.Message);
                return "false";
            }
        }
        


        public string Renew(string baseUrl, string itemId)
        {
             // Validate and sanitize baseUrl
            if (string.IsNullOrEmpty(baseUrl))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Renew Error: Base URL is null or empty.");
                return "false";
            }

            // Construct the URL for the renew request
            string url = $"{baseUrl}kioskBookRenewCt?memberId={DC.dpID}&accn_num={itemId}";
            DC.ErrorLogFile(DC.ERRFILELOC, $"Final Renew URL: {url}");

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();

                    // Clean the response data by trimming any unexpected characters after the JSON
                    responseData = CleanJsonResponse(responseData);
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        try
                        {
                            JObject jsonResponse = JObject.Parse(responseData);

                            // Check if "success" is present in the response
                            if (jsonResponse["success"] != null)
                            {
                                // name = DC.userName;
                                string successMessage = jsonResponse["success"]?.ToString();
                             //   string accountStatus = Accounts(baseUrl);
                                DC.ItemSts = true; // Mark renew as successful
                                DC.ItemErr = "";
                                DC.ErrorLogFile(DC.SERVFILELOC, $"Renew Success: {successMessage}");
                                DC.ErrorLogFile(
                     DC.SERVFILELOC,
                     $"301:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                 );
                                return "Success"; // Return success
                            }
                            // Check if "error" is present in the response
                            else if (jsonResponse["error"] != null)
                            {
                                string errorMessage = jsonResponse["error"]?.ToString();
                                DC.ItemSts = false; // Mark renew as failed
                                DC.ItemErr = errorMessage; // Set error message
                                DC.ErrorLogFile(DC.SERVFILELOC, $"Renew Error: {errorMessage}");
                                DC.ErrorLogFile(
                                DC.SERVFILELOC,
                          $"300:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                      );
                        
                                return "false"; // Return error message
                            }
                            else
                            {
                                DC.ItemSts = false; // Mark renew as failed
                                DC.ItemErr = "Unexpected response format.";
                                return "false"; // Return unexpected error
                            }
                        }
                        catch (JsonReaderException jsonEx)
                        {
                            DC.ItemErr = $"JSON Parsing Error: {jsonEx.Message}";
                            DC.ErrorLogFile(DC.ERRFILELOC, "Renew JSON Parsing Error: " + jsonEx.Message);
                            return "false"; // Return JSON error
                        }
                    }
                    else
                    {
                        DC.ItemErr = "Failed to renew item. Server returned an error.";
                        DC.ErrorLogFile(DC.ERRFILELOC, "Renew Server Error: " + DC.ItemErr);
                        return "false"; // Return server error
                    }
                }
            }
            catch (WebException webEx)
            {
                // Handle WebException, like network or server errors
                using (var errorResponse = webEx.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    JObject jsonError = JObject.Parse(errorData);
                    DC.ItemErr = jsonError["error"]?.ToString() ?? "Error: Unable to process the request.";
                    DC.ErrorLogFile(DC.ERRFILELOC, "Renew WebException Error: " + webEx.Message);                   
                    return "false"; // Return error message
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Renew General Error: " + ex.Message);
                return "false"; // Return general error
            }
             //name = DC.userName;
        }



        public string Accounts(string baseUrl)
        {
            DC.IssueBookDetails = new string[3];
          
           // bool sts = true;
            string url = $"{baseUrl}checkOutListjson?memberId={DC.dpID}";
            DC.ErrorLogFile(DC.ERRFILELOC, "Accounts URL: " + url);
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        JArray jsonResponse = JArray.Parse(responseData);
                        // If the response is empty, return an appropriate message
                        if (jsonResponse.Count == 0)
                        {
                            //DC.IssueBookDetails = new string[0];  
                              DC.IssueBookDetails = Array.Empty<string>();
                            DC.ErrorLogFile(DC.ERRFILELOC, "No books currently checked out for this member.");
                            return "false";
                        }
                       
                        if(DC.Functionality ==0)
                        {
                            if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "N" || DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
                            {
                                string targetItemId = DC.ItemId; // The specific ItemId to check for

                                // Iterate through the JSON response
                                foreach (var books in jsonResponse)
                                {
                                    string currentItemId = books["AccnNo"]?.ToString() ?? string.Empty;

                                    if (currentItemId == targetItemId) // Match found
                                    {
                                        DC.ItemDueDate = books["DueDate"]?.ToString() ?? string.Empty;

                                        // Log and return only the due date for the matched item
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"ItemDueDate for {DC.ItemId}: {DC.ItemDueDate}");
                                        return DC.ItemDueDate; // Return the due date for the specific item
                                    }
                                }


                                // If no matching item is found, log and return an appropriate message
                                DC.ErrorLogFile(DC.ERRFILELOC, $"No matching ItemId found for {targetItemId}");

                            }
                            return "Item not found";
                        }

                        if (DC.Functionality == 2)
                        {
                            // Create a list to store book details
                            var booksData = new List<string>();
                            foreach (var book in jsonResponse)
                            {
                                // Extract values safely
                                DC.ItemId = book["AccnNo"]?.ToString() ?? string.Empty;
                                DC.TitleId = book["Title"]?.ToString() ?? string.Empty;
                                DC.ItemDueDate = book["DueDate"]?.ToString() ?? string.Empty;
                                DC.PatronFineAmt = book["Fine"]?.ToString() ?? string.Empty;
                                DC.ItemErr = "";
                                // Create a single string with only the values
                                string bookDetails = $"{DC.ItemId}^^{ DC.TitleId}^^{DC.ItemDueDate}^^{DC.PatronFineAmt}";
                                booksData.Add(bookDetails);

                                // Log each book detail for debugging
                                DC.ErrorLogFile(DC.ERRFILELOC, $"Book: {bookDetails}");
                            }
                            // Join all book details into a single string, separating each book by a custom delimiter
                            string issue = string.Join("||", booksData);

                            // Split the string into an array and assign it to IssueBookDetails
                            DC.IssueBookDetails = issue.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                            DC.ErrorLogFile(DC.SERVFILELOC, "64Accounts:AA" + DC.dpID + ":AE" + DC.userName + ":AF" + DC.errMsg);

                        }
                        return "Success";
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.SERVFILELOC, "64AccountsFail:AA" + DC.dpID + ":AE" + DC.userName + ":AF" + DC.errMsg);
                        DC.ErrorLogFile(DC.ERRFILELOC, "Failed to fetch details. Server returned an error.");
                        return "false";
                    }
                }
            }
            catch (WebException ex)
            {
                using (var errorResponse = ex.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    try
                    {
                        JObject jsonError = JObject.Parse(errorData);
                        return jsonError["error"]?.ToString() ?? "Error: Unable to process the request.";
                    }
                    catch
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Error: Invalid error response format.");
                        return "false";
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error" + ex.Message);
                return "false";
            }
        }

        //   public string RenewAccounts(string baseUrl, string itemid)
        //   {
        //       string url = $"{baseUrl}checkOutListjson?memberId={DC.dpID}";
        //       DC.ErrorLogFile(DC.ERRFILELOC, "Accounts URL: " + url);
        //       try
        //       {
        //           HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //           request.Method = "GET";
        //           using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //           using (StreamReader reader = new StreamReader(response.GetResponseStream()))
        //           {
        //               string responseData = reader.ReadToEnd();
        //               if (response.StatusCode == HttpStatusCode.OK)
        //               {
        //                   JArray jsonResponse = JArray.Parse(responseData);

        //                   // If the response is empty, return an appropriate message
        //                   if (jsonResponse.Count == 0)
        //                   {
        //                       DC.ErrorLogFile(DC.ERRFILELOC, "No books currently checked out for this member.");
        //                       return "false";
        //                   }

        //                   // Check for functionality and scan requirement
        //                   //  if (DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y")
        //                   if ((DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y") ||
        //DC.dAHolder[(int)DC.dAName.RenewalMode] == "M")
        //                   {

        //                       string targetItemId = itemid; // Use the passed itemid parameter
        //                       foreach (var book in jsonResponse)
        //                       {
        //                           string currentItemId = book["AccnNo"]?.ToString() ?? string.Empty;
        //                           if (currentItemId == targetItemId) // Match found
        //                           {
        //                               //    //if { "error":"This book has already been renewed the maximum number of times."}
        //                               //    // DC.ItemErr =error messgae in clude this
        //                               //    DC.ItemDueDate = book["DueDate"]?.ToString() ?? string.Empty;
        //                               //    DC.ItemErr = "";
        //                               //    // Log the due date and return it
        //                               //    DC.ErrorLogFile(DC.ERRFILELOC, $"ItemDueDate for {targetItemId}: {DC.ItemDueDate}");
        //                               //    return DC.ItemDueDate; // Return only the due date for the specific item
        //                               // Check if the error message exists
        //                               if (book["error"]?.ToString() == "This book has already been renewed the maximum number of times.")
        //                               {
        //                                   DC.ItemErr = "This book has already been renewed the maximum number of times.";
        //                               }
        //                               else
        //                               {
        //                                   DC.ItemErr = ""; // Clear the error if no issue
        //                               }

        //                               DC.ItemDueDate = book["DueDate"]?.ToString() ?? string.Empty;

        //                           }
        //                       }
        //                     //  string lookupResul2 = GetUserName(baseUrl);
        //                       // If no matching item is found, log and return an appropriate message
        //                       DC.ErrorLogFile(DC.ERRFILELOC, $"No matching ItemId found for {targetItemId}");
        //                       return "Item not found";
        //                   }

        //                   // If functionality is not 3 or ScanRequire is not "Y"
        //                  // return "Conditions not met for functionality or scan requirement.";
        //               }
        //           }
        //       }
        //       catch (WebException ex)
        //       {
        //           using (var errorResponse = ex.Response)
        //           using (var stream = errorResponse.GetResponseStream())
        //           using (var reader = new StreamReader(stream))
        //           {
        //               string errorData = reader.ReadToEnd();
        //               try
        //               {
        //                   JObject jsonError = JObject.Parse(errorData);
        //                   return jsonError["error"]?.ToString() ?? "Error: Unable to process the request.";
        //               }
        //               catch
        //               {
        //                   DC.ErrorLogFile(DC.ERRFILELOC, "Error: Invalid error response format.");
        //                   return "false";
        //               }
        //           }
        //       }
        //       catch (Exception ex)
        //       {
        //           DC.ErrorLogFile(DC.ERRFILELOC, "Error" + ex.Message);
        //           return "false";
        //       }

        //       // Default return statement in case no conditions are met
        //       return "Unexpected error occurred.";
        //   }

        public string RenewAccounts(string baseUrl, string itemid)
        {
            string url = $"{baseUrl}checkOutListjson?memberId={DC.dpID}";
            DC.ErrorLogFile(DC.ERRFILELOC, "Accounts URL: " + url);
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        JArray jsonResponse = JArray.Parse(responseData);

                        // If the response is empty, return an appropriate message
                        if (jsonResponse.Count == 0)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "No books currently checked out for this member.");
                            return "false";
                        }

                        // Check for functionality and scan requirement
                        if ((DC.Functionality == 3 && DC.dAHolder[(int)DC.dAName.ScanRequire] == "Y") ||
                            DC.dAHolder[(int)DC.dAName.RenewalMode] == "M")
                        {
                            string targetItemId = itemid; // Use the passed itemid parameter
                            foreach (var book in jsonResponse)
                            {
                                string currentItemId = book["AccnNo"]?.ToString() ?? string.Empty;
                                if (currentItemId == targetItemId) // Match found
                                {
                                    // Check if the error message exists
                                    if (book["error"]?.ToString() == "This book has already been renewed the maximum number of times.")
                                    {
                                        DC.ItemErr = "This book has already been renewed the maximum number of times.";
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"Error for {targetItemId}: {DC.ItemErr}");
                                        return DC.ItemErr; // Return error message
                                    }
                                    else
                                    {
                                        DC.ItemErr = ""; // Clear the error if no issue
                                    }

                                    DC.ItemDueDate = book["DueDate"]?.ToString() ?? string.Empty;
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"ItemDueDate for {targetItemId}: {DC.ItemDueDate}");
                                    return DC.ItemDueDate; // Return the due date
                                }
                            }
                            // If no matching item is found, log and return an appropriate message
                            DC.ErrorLogFile(DC.ERRFILELOC, $"No matching ItemId found for {targetItemId}");
                            return "Item not found";
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                using (var errorResponse = ex.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    try
                    {
                        JObject jsonError = JObject.Parse(errorData);
                        return jsonError["error"]?.ToString() ?? "Error: Unable to process the request.";
                    }
                    catch
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Error: Invalid error response format.");
                        return "false";
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error" + ex.Message);
                return "false";
            }

            // Default return statement in case no conditions are met
            return "Unexpected error occurred.";
        }



        public string CheckOut(string baseUrl, string itemId)
        {
            // Construct the URL for the checkout request
            string url = $"{baseUrl}kioskBookIssueCt?memberId={DC.dpID}&accn_num={DC.ItemId}";
            DC.ErrorLogFile(DC.ERRFILELOC, "CheckOut URL: " + url);
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();

                    // Clean the response data by trimming any unexpected characters after the JSON
                    responseData = CleanJsonResponse(responseData);
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        try
                        {
                            JObject jsonResponse = JObject.Parse(responseData);

                            // Check if "success" is present in the response
                            if (jsonResponse["success"] != null)
                            {

                                DC.TitleId = jsonResponse["bookTitle"]?.ToString().Replace("Item ", string.Empty) ?? string.Empty;

                                DC.TitleId = jsonResponse["bookTitle"]?.ToString() ?? string.Empty;
                                string accountStatus = Accounts(baseUrl);
                                DC.ItemSts = true;
                                DC.ItemErr = "";
                                DC.ErrorLogFile(
                             DC.SERVFILELOC,
                             $"121:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                         );
                                return "Success";
                            }
                            // Check if "error" is present in the response
                            else if (jsonResponse["error"] != null)
                            {
                                string lookupResult = LookUpItem(baseUrl, DC.ItemId);

                                //DC.TitleId = jsonResponse["bookTitle"]?.ToString() ?? string.Empty;
                                DC.ItemSts = false; // Failed to issue
                                DC.ItemErr = jsonResponse["error"]?.ToString(); // Error message
                                DC.ErrorLogFile(DC.SERVFILELOC, $"120:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.errMsg}");
                                return "false"; // Return the error message
                            }
                            else
                            {
                                DC.ItemSts = false;
                                DC.ItemErr = jsonResponse["error"]?.ToString(); // Error message
                                return "false";
                            }
                        }
                        catch (JsonReaderException jsonEx)
                        {
                            DC.ItemErr = $"JSON Parsing Error: {jsonEx.Message}";
                            DC.ErrorLogFile(DC.ERRFILELOC, "jsonEx Error" + jsonEx.Message);
                            return "false";
                        }
                    }
                    else
                    {
                        DC.ItemErr = "Failed to issue book. Server returned an error."; // Server error message
                        DC.ErrorLogFile(DC.ERRFILELOC, "checkout Error" + DC.ItemErr);
                        return "false";
                    }
                }
            }
            catch (WebException webEx)
            {
                // Handle WebException, like network or server errors
                using (var errorResponse = webEx.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    JObject jsonError = JObject.Parse(errorData);
                    DC.ItemErr = jsonError["error"]?.ToString() ?? "Error: Unable to process the request."; // Set error in DC
                    DC.ErrorLogFile(DC.ERRFILELOC, "webEx Error" + webEx.Message);

                    return "false"; // Return error message
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "General Error" + ex.Message);
                return "false"; ; // Return general error message
            }
        }

        public string CheckIn(string baseUrl, string itemId)
        {
            // Construct the URL for the check-in request
            string url = $"{baseUrl}DropBoxCt?memberId={DC.dpID}&accn_num={DC.ItemId}";
            DC.ErrorLogFile(DC.ERRFILELOC, "Checkin URL: " + url);

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();

                    // Clean the response data by trimming any unexpected characters after the JSON
                    responseData = CleanJsonResponse(responseData);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        try
                        {
                            JObject jsonResponse = JObject.Parse(responseData);

                            // Check if "success" is present in the response
                            if (jsonResponse["success"] != null)
                            {
                                string successMessage = jsonResponse["success"].ToString();

                                // Extract the book title from the success message using string manipulation
                                string bookTitle = ExtractBookTitle(successMessage);
                                DC.TitleId = bookTitle; // Set the extracted title in DC 
                                DC.ItemSts = true; // Successfully checked in
                                DC.ItemErr = "";
                                DC.ErrorLogFile(DC.SERVFILELOC,
                              $"09:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:BV{DC.ItemDueDate}");
                                return "Success"; // Return success message
                            }
                            // Check if "error" is present in the response
                            else if (jsonResponse["error"] != null)
                            {
                                string errorMessage = jsonResponse["error"].ToString();
                                DC.TitleId = ExtractBookTitleFromError(errorMessage); // Extract title from error message
                                DC.ItemSts = false; // Failed to check in
                                DC.ItemErr = jsonResponse["error"]?.ToString(); // Error message
                                DC.ErrorLogFile(DC.ERRFILELOC, "Error in checkresponse");
                                return "false"; // Return the error message
                            }
                            else
                            {
                                DC.ItemErr = "Unknown response format from the server."; // Unknown response format
                                DC.ErrorLogFile(DC.ERRFILELOC, "Error_Checkin" + DC.ItemErr);
                                return "false";
                            }
                        }
                        catch (JsonReaderException jsonEx)
                        {
                            // Handle any JSON parsing errors gracefully
                            DC.ItemErr = $"JSON Parsing Error: {jsonEx.Message}";
                            DC.ErrorLogFile(DC.ERRFILELOC, "jsonEx Error" + jsonEx.Message);
                            return DC.ItemErr;
                        }
                    }
                    else
                    {
                        DC.ItemErr = "Failed to check in book. Server returned an error."; // Server error message
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                        return "false";
                    }
                }
            }
            catch (WebException webEx)
            {
                // Handle WebException, like network or server errors
                using (var errorResponse = webEx.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    JObject jsonError = JObject.Parse(errorData);
                    DC.ItemErr = jsonError["error"]?.ToString() ?? "Error: Unable to process the request."; // Set error in DC
                    DC.ErrorLogFile(DC.ERRFILELOC, "webEx Error" + webEx.Message);

                    return "false"; // Return error message
                }
            }
            catch (Exception ex)
            {
                // Catch any other generic errors
                DC.ItemErr = $"checkin General Error: {ex.Message}"; // Set error message in DC
                DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                return "false"; // Return general error message
            }
        }


        public string LookUpItem(string baseUrl, string itemid)
        {
            if (string.IsNullOrEmpty(DC.ItemId))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookUpitem:No itemid");
                return "false"; // Return early if item ID is not provided.
            }
            //  string url = $"{baseUrl}DropBoxCt?memberId={DC.dpID}&accn_num={DC.ItemId}";

            string url = $"{baseUrl}BookDetailsCt?accn_num={DC.ItemId}";
            DC.ErrorLogFile(DC.ERRFILELOC, "LookUp Item URL: " + url);

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Raw Response: {responseData}");

                    // Preprocess the response to remove unexpected prefix (e.g., "000010")
                    int jsonStartIndex = responseData.IndexOf('{'); // Find where the JSON starts
                    if (jsonStartIndex > 0)
                    {
                        responseData = responseData.Substring(jsonStartIndex).Trim(); // Remove prefix
                    }

                    // Now parse the cleaned JSON response
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        try
                        {
                            JObject jsonResponse = JObject.Parse(responseData);

                            // Check if "book" array exists and is not empty
                            JArray books = (JArray)jsonResponse["book"];
                            if (books != null && books.Count > 0)
                            {
                                JObject bookDetails = (JObject)books[0]; // Get the first book from the array

                                // Populate DC fields with book details
                                DC.ItemId = bookDetails["Fld_Accn_No"]?.ToString() ?? string.Empty;
                                //DC.TitleId = bookDetails["Fld_Title_No"]?.ToString() ?? string.Empty;
                                DC.TitleId = bookDetails["Fld_Title"]?.ToString() ?? string.Empty;
                                DC.ItemErr = "";
                                //DC.patron.Authors = bookDetails["Fld_Authors"]?.ToString() ?? string.Empty;
                                //DC.BookCategory = bookDetails["Fld_Book_Category"]?.ToString() ?? string.Empty;
                                //DC.CallNo = bookDetails["Fld_Call_No"]?.ToString() ?? string.Empty;
                                //DC.Location = bookDetails["Fld_Location"]?.ToString() ?? string.Empty;
                                //DC.NBType = bookDetails["Fld_NB_Type"]?.ToString() ?? string.Empty;
                                //DC.IsInTempTrans = bookDetails["isInTempTrans"]?.ToString() ?? string.Empty;
                                DC.ErrorLogFile(
                                DC.SERVFILELOC,
                            $"18:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                        );
                                return "Success"; // Successfully fetched and populated book details
                            }
                            else
                            {
                                DC.ErrorLogFile(
                                   DC.SERVFILELOC,
                            $"18Fail:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                        );
                                DC.ErrorLogFile(DC.ERRFILELOC, "lookUpItem:No details found for the provided Item ID ");
                                return "false";
                            }
                        }
                        catch (JsonReaderException jsonEx)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, $"JSON Parsing Error: {jsonEx.Message}");
                            return "false";
                        }
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, $"Failed to fetch details. Server returned an error");
                        return "false";
                    }
                }
            }
            catch (WebException ex)
            {
                using (var errorResponse = ex.Response)
                using (var stream = errorResponse.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string errorData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Error: {errorData}");
                    return "false";
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Error: {ex.Message}");
                return "false";
            }
        }

        private string ExtractBookTitleFromError(string errorMessage)
        {
            // Extract the part after "Book Title:" if available
            int titleStartIndex = errorMessage.IndexOf("Book Title:") + "Book Title:".Length;
            int titleEndIndex = errorMessage.IndexOf(",", titleStartIndex);

            if (titleStartIndex > 0 && titleEndIndex > titleStartIndex)
            {
                string extractedTitle = errorMessage.Substring(titleStartIndex, titleEndIndex - titleStartIndex).Trim();

                // Remove any content after "Author:" if it exists
                int authorIndex = extractedTitle.IndexOf("Author:");
                if (authorIndex > 0)
                {
                    extractedTitle = extractedTitle.Substring(0, authorIndex).Trim();
                }

                return extractedTitle;
            }

            return string.Empty; // Return empty if the title is not found
        }

        private string ExtractBookTitle(string successMessage)
        {
            // Extract the part after "Book Title: " if available
            int titleStartIndex = successMessage.IndexOf("Book Title: ") + "Book Title: ".Length;
            int titleEndIndex = successMessage.IndexOf(",", titleStartIndex); // Stop before the next comma

            if (titleStartIndex > 0 && titleEndIndex > titleStartIndex)
            {
                return successMessage.Substring(titleStartIndex, titleEndIndex - titleStartIndex).Trim();
            }

            return string.Empty; // Return empty if the title is not found
        }




        // Helper method to clean the response and remove any unexpected extra characters
        private string CleanJsonResponse(string responseData)
        {
            // Remove any non-JSON content (like additional text after the JSON data)
            int jsonEndIndex = responseData.LastIndexOf('}');
            if (jsonEndIndex >= 0)
            {
                return responseData.Substring(0, jsonEndIndex + 1);
            }
            return responseData; // Return original if no extra data found
        }

    }
}