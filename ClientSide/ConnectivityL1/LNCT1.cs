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
    public class LNCT1
    {
        // To send http request
        HttpWebRequest httpWebRequest;
        public static string LoanedItemCount;
        public static List<string> LoanedItemsDetails = new List<string>();


        //public string LookUpUser(string baseUrl)
        //{
        //    if (string.IsNullOrEmpty(DC.dpID))
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "MemberId Not found - " + DC.dpID);
        //        return "false";
        //    }

        //    string url = $"{baseUrl}LookupUser";
        //    DC.ErrorLogFile(DC.ERRFILELOC, "LookUp User URL (POST): " + url);

        //    try
        //    {
        //        ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

        //        var jsonPayload = JsonConvert.SerializeObject(new
        //        {
        //            lookupUser = new
        //            {
        //                initiationHeader = new
        //                {
        //                    fromSystemId = "1",
        //                    fromAgencyId = new { agencyId = "2" },
        //                    toSystemId = "1",
        //                    toAgencyId = new { agencyId = "2" }
        //                },
        //                loanedItemsDesired = "",
        //                requestedItemsDesired = "",
        //                userFiscalAccountDesired = "",
        //                userId = new
        //                {
        //                    agencyId = "2",
        //                    userIdentifierType = "",
        //                    userIdentifierValue = DC.dpID
        //                },
        //                userElementType = new string[] { "" }
        //            }
        //        });

        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //        request.Method = "POST";
        //        request.ContentType = "application/json; charset=utf-8";

        //        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
        //        {
        //            streamWriter.Write(jsonPayload);
        //        }

        //        using (var response = (HttpWebResponse)request.GetResponse())
        //        using (var reader = new StreamReader(response.GetResponseStream()))
        //        {
        //            string responseData = reader.ReadToEnd();
        //            DC.ErrorLogFile(DC.SERVFILELOC, "LookUpUser Response: " + responseData);

        //            var jsonResponse = JObject.Parse(responseData);
        //            var problem = jsonResponse["lookupUserResponse"]?["problem"];

        //            if (problem != null && problem.Type != JTokenType.Null)
        //            {
        //                string problemType;
        //                if (problem is JObject problemObj)
        //                    problemType = problemObj["problemType"]?.ToString() ?? "Unknown Error";
        //                else
        //                    problemType = problem.ToString();

        //                DC.errMsg = $"API Problem: {problemType}";
        //                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
        //                return "false";
        //            }

        //            var userInfo = jsonResponse["lookupUserResponse"];
        //            DC.dpID = userInfo["userId"]?["userIdentifierValue"]?.ToString() ?? DC.dpID;
        //            //  DC.userName = userInfo["userOptionalFields"]?["nameInformation"]?["personalNameInformation"]?["structuredPersonalUserName"]?["givenName"]?.ToString() ?? "";
        //            var givenName = userInfo["userOptionalFields"]?["nameInformation"]?["personalNameInformation"]?["structuredPersonalUserName"]?["givenName"]?.ToString() ?? "";
        //            var surname = userInfo["userOptionalFields"]?["nameInformation"]?["personalNameInformation"]?["structuredPersonalUserName"]?["surname"]?.ToString() ?? "";

        //            DC.userName = string.IsNullOrEmpty(surname) ? givenName : $"{givenName} {surname}";

        //            // Extracting photo
        //            DC.PhotoShow = !string.IsNullOrEmpty(DC.tempPath = userInfo["userOptionalFields"]?["ext"]?["userPhoto"]?.ToString());
        //            // Extracting monetary value
        //            DC.PatronFineAmt = userInfo["userFiscalAccount"]?["accountBalance"]?["monetaryValue"]?.ToString() ?? "0.00";
        //            if (decimal.TryParse(DC.PatronFineAmt, out decimal fineAmount))
        //            {
        //                DC.PatronFineAmt = (fineAmount == 0m) ? "0" : fineAmount.ToString("0.00");
        //            }
        //            else
        //            {
        //                // If parsing fails, keep original or handle error
        //            }

        //            DC.ErrorLogFile(DC.SERVFILELOC, $"64:AA{DC.dpID}:AE{DC.userName}:AF{DC.errMsg}");
        //            DC.ItemErr = "";

        //            return "Success";
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        using (var errorResponse = ex.Response)
        //        using (var stream = errorResponse?.GetResponseStream())
        //        using (var reader = new StreamReader(stream ?? Stream.Null))
        //        {
        //            string errorData = reader.ReadToEnd();
        //            DC.ErrorLogFile(DC.ERRFILELOC, "WebException: " + errorData);
        //            DC.ErrorLogFile(DC.SERVFILELOC, $"64Fail:AA{DC.dpID}:AE{DC.userName}:AF{DC.errMsg}");
        //            return "false";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex.Message);
        //        DC.ErrorLogFile(DC.SERVFILELOC, $"64FailException:AA{DC.dpID}:AE{DC.userName}:AF{DC.errMsg}");
        //        return "false";
        //    }
        //}

        public string LookUpUser(string baseUrl)
        {
            if (string.IsNullOrEmpty(DC.dpID))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "MemberId Not found - " + DC.dpID);
                return "false";
            }

            string url = $"{baseUrl}LookupUser";
            DC.ErrorLogFile(DC.ERRFILELOC, "LookUp User URL (POST): " + url);

            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                var jsonPayload = JsonConvert.SerializeObject(new
                {
                    lookupUser = new
                    {
                        initiationHeader = new
                        {
                            fromSystemId = "1",
                            fromAgencyId = new { agencyId = "2" },
                            toSystemId = "1",
                            toAgencyId = new { agencyId = "2" }
                        },
                        loanedItemsDesired = "",
                        requestedItemsDesired = "",
                        userFiscalAccountDesired = "",
                        userId = new
                        {
                            agencyId = "2",
                            userIdentifierType = "",
                            userIdentifierValue = DC.dpID
                        },
                        userElementType = new string[] { "" }
                    }
                });

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(jsonPayload);
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.SERVFILELOC, "LookUpUser Response: " + responseData);

                    var jsonResponse = JObject.Parse(responseData);
                    var problem = jsonResponse["lookupUserResponse"]?["problem"];

                    if (problem != null && problem.Type != JTokenType.Null)
                    {
                        string problemType;
                        if (problem is JObject problemObj)
                            problemType = problemObj["problemType"]?.ToString() ?? "Unknown Error";
                        else
                            problemType = problem.ToString();

                        DC.errMsg = $"API Problem: {problemType}";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        return "false";
                    }

                    var userInfo = jsonResponse["lookupUserResponse"];

                    // User ID
                    DC.dpID = userInfo["userId"]?["userIdentifierValue"]?.ToString() ?? DC.dpID;

                    // Name
                    var givenName = userInfo["userOptionalFields"]?["nameInformation"]?["personalNameInformation"]?["structuredPersonalUserName"]?["givenName"]?.ToString() ?? "";
                    var surname = userInfo["userOptionalFields"]?["nameInformation"]?["personalNameInformation"]?["structuredPersonalUserName"]?["surname"]?.ToString() ?? "";
                    DC.userName = string.IsNullOrEmpty(surname) ? givenName : $"{givenName} {surname}";

                    // Photo
                    DC.PhotoShow = !string.IsNullOrEmpty(DC.tempPath = userInfo["userOptionalFields"]?["ext"]?["userPhoto"]?.ToString());

                    // Fine
                    DC.PatronFineAmt = userInfo["userFiscalAccount"]?["accountBalance"]?["monetaryValue"]?.ToString() ?? "0.00";
                    if (decimal.TryParse(DC.PatronFineAmt, out decimal fineAmount))
                    {
                        DC.PatronFineAmt = (fineAmount == 0m) ? "0" : fineAmount.ToString("0.00");
                    }

                    // Loaned Items Count and Limit
                    int temp = 0;
                    int.TryParse(userInfo["loanedItemsCount"]?["loanedItemCountValue"]?.ToString(), out temp);
                    DC.BooksCheckedOut = temp;
                    temp = 0;
                    int.TryParse(userInfo["loanedItemsCount"]?["ext"]?["limit"]?.ToString(), out temp);
                    DC.TotalBooksAllowed = temp.ToString();
                    DC.ItemErr = "";

                    // Loaned Item Details
                    if (DC.BooksCheckedOut > 0)
                    {
                        var loanedItems = userInfo["loanedItem"] as JArray;
                        DC.IssueBookDetails = new string[DC.BooksCheckedOut];

                        for (int i = 0; i < DC.BooksCheckedOut; i++)
                        {
                            var item = loanedItems[i];
                            string itemid = item["itemId"]?["itemIdentifierValue"]?.ToString() ?? "";
                            string duedate = item["dateDue"]?.ToString() ?? "";
                            string title = item["title"]?.ToString() ?? "";

                            DC.IssueBookDetails[i] = $"{itemid};{duedate};{title}";
                        }
                    }
                    else
                    {
                        DC.IssueBookDetails = null;
                    }

                    DC.ErrorLogFile(DC.SERVFILELOC, $"64:AA{DC.dpID}:AE{DC.userName}:AF{DC.errMsg}");
                    return "Success";
                }
            }
            catch (WebException ex)
            {
                using (var errorResponse = ex.Response)
                using (var stream = errorResponse?.GetResponseStream())
                using (var reader = new StreamReader(stream ?? Stream.Null))
                {
                    string errorData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, "WebException: " + errorData);
                    DC.ErrorLogFile(DC.SERVFILELOC, $"64Fail:AA{DC.dpID}:AE{DC.userName}:AF{DC.errMsg}");
                    return "false";
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex.Message);
                DC.ErrorLogFile(DC.SERVFILELOC, $"64FailException:AA{DC.dpID}:AE{DC.userName}:AF{DC.errMsg}");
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

            string url = $"{baseUrl}RenewItem";
            DC.ErrorLogFile(DC.ERRFILELOC, $"Final Renew URL: {url}");

            try
            {
                var requestBody = new
                {
                    renewItem = new
                    {
                        initiationHeader = new
                        {
                            fromSystemId = "1",
                            fromAgencyId = new { agencyId = "2" },
                            toSystemId = "1",
                            toAgencyId = new { agencyId = "2" }
                        },
                        itemId = new
                        {
                            agencyId = "2",
                            itemIdentifierType = "1",
                            itemIdentifierValue = itemId
                        },
                        userId = new
                        {
                            agencyId = "2",
                            userIdentifierType = "",
                            userIdentifierValue = DC.dpID
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(requestBody);
                byte[] data = Encoding.UTF8.GetBytes(json);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.ContentLength = data.Length;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Renew Response: {responseData}");

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        JObject jsonResponse = JObject.Parse(responseData);

                        if (jsonResponse["renewItemResponse"] != null)
                        {
                            var renewItemResponse = jsonResponse["renewItemResponse"];
                            DC.ItemSts = true;
                            DC.ItemErr = "";
                            DC.ItemDueDate = renewItemResponse["dateDue"]?.ToString() ?? "";

                            DC.ErrorLogFile(DC.SERVFILELOC, $"Renew Success: {itemId} due on {DC.ItemDueDate}");
                            DC.ErrorLogFile(
                                DC.SERVFILELOC,
                                $"301:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                            );

                            return "Success";
                        }
                        else if (jsonResponse["problem"] != null)
                        {
                            DC.ItemErr = jsonResponse["problem"]?["problemType"]?.ToString() ?? "Unknown error";
                            DC.ItemSts = false;

                            DC.ErrorLogFile(DC.SERVFILELOC, $"Renew Error: {DC.ItemErr}");
                            DC.ErrorLogFile(
                                DC.SERVFILELOC,
                                $"300:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                            );

                            return "false";
                        }
                        else
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "Unexpected response format.";
                            return "false";
                        }
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Server returned an error during renew.";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                        return "false";
                    }
                }
            }
            catch (WebException webEx)
            {
                using (var errorResponse = webEx.Response)
                using (var stream = errorResponse?.GetResponseStream())
                using (var reader = stream != null ? new StreamReader(stream) : null)
                {
                    string errorData = reader?.ReadToEnd() ?? webEx.Message;
                    DC.ItemErr = errorData;
                    DC.ErrorLogFile(DC.ERRFILELOC, "Renew WebException Error: " + errorData);
                }

                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Renew General Error: " + ex.Message);
                DC.ItemErr = ex.Message;
                return "false";
            }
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
                            DC.ErrorLogFile(DC.ERRFILELOC, "No books currently checked out for this member.");
                            return "false";
                        }


                        if (DC.dAHolder[(int)DC.dAName.ScanRequire] == "N")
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
                            return "Item not found";
                        }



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

        

        public string CheckOut(string baseUrl, string itemId)
        {
            string url = $"{baseUrl}CheckOutItem";
            DC.ErrorLogFile(DC.ERRFILELOC, "CheckOut URL: " + url);

            try
            {
                var requestBody = new
                {
                    checkOutItem = new
                    {
                        initiationHeader = new
                        {
                            fromSystemId = "1",
                            fromAgencyId = new { agencyId = "2" },
                            toSystemId = "1",
                            toAgencyId = new { agencyId = "2" }
                        },
                        itemId = new
                        {
                            agencyId = "2",
                            itemIdentifierType = "",
                            itemIdentifierValue = DC.ItemId
                        },
                        userId = new
                        {
                            agencyId = "2",
                            userIdentifierType = "",
                            userIdentifierValue = DC.dpID
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(requestBody);
                byte[] data = Encoding.UTF8.GetBytes(json);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.ContentLength = data.Length;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"CheckOut Response: {responseData}");

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        JObject jsonResponse = JObject.Parse(responseData);

                        if (jsonResponse["checkOutItemResponse"] != null)
                        {
                            var responseObj = jsonResponse["checkOutItemResponse"];
                            DC.ItemDueDate = responseObj["dateDue"]?.ToString() ?? string.Empty;
                            DC.ItemErr = "";
                            DC.ItemSts = true;

                            DC.ErrorLogFile(
                                DC.SERVFILELOC,
                                $"121:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                            );

                            return "Success";
                        }
                        else if (jsonResponse["problem"] != null)
                        {
                            DC.ItemErr = jsonResponse["problem"]?["problemType"]?.ToString() ?? "Unknown issue";
                            DC.ItemSts = false;

                            DC.ErrorLogFile(
                                DC.SERVFILELOC,
                                $"120:AA{DC.dpID}:AB{DC.ItemId}:AF{DC.ItemErr}"
                            );

                            return "false";
                        }
                        else
                        {
                            DC.ItemErr = "Unexpected response structure.";
                            DC.ItemSts = false;
                            return "false";
                        }
                    }
                    else
                    {
                        DC.ItemErr = "Server returned an error during checkout.";
                        DC.ItemSts = false;
                        return "false";
                    }
                }
            }
            catch (WebException webEx)
            {
                using (var errorResponse = webEx.Response)
                using (var stream = errorResponse?.GetResponseStream())
                using (var reader = stream != null ? new StreamReader(stream) : null)
                {
                    string errorData = reader?.ReadToEnd() ?? webEx.Message;
                    DC.ItemErr = errorData;
                    DC.ErrorLogFile(DC.ERRFILELOC, "WebException during checkout: " + errorData);
                }

                return "false";
            }
            catch (Exception ex)
            {
                DC.ItemErr = ex.Message;
                DC.ErrorLogFile(DC.ERRFILELOC, "General Exception during checkout: " + ex.Message);
                return "false";
            }
        }

        public string CheckIn(string baseUrl, string itemId)
        {
            string url = $"{baseUrl}CheckInItem";
            DC.ErrorLogFile(DC.ERRFILELOC, "Checkin URL: " + url);

            try
            {
                var requestBody = new
                {
                    checkInItem = new
                    {
                        initiationHeader = new
                        {
                            fromSystemId = "1",
                            fromAgencyId = new { agencyId = "2" },
                            toSystemId = "1",
                            toAgencyId = new { agencyId = "2" }
                        },
                        itemId = new
                        {
                            agencyId = "2",
                            itemIdentifierType = "",
                            itemIdentifierValue = DC.ItemId
                        },
                        // returnedDate = DateTime.UtcNow.ToString("dd-MM-yyyy")
                         returnedDate = DateTime.UtcNow.ToString("o")

            }
                };

                string json = JsonConvert.SerializeObject(requestBody);
                byte[] data = Encoding.UTF8.GetBytes(json);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.ContentLength = data.Length;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"CheckIn Response: {responseData}");

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        JObject jsonResponse = JObject.Parse(responseData);

                        if (jsonResponse["checkInItemResponse"] != null)
                        {
                            var responseObj = jsonResponse["checkInItemResponse"];
                            DC.TitleId = DC.ItemId; // If book title is unavailable, log item ID instead
                            DC.ItemSts = true;
                            DC.ItemErr = "";

                            DC.ErrorLogFile(
                                DC.SERVFILELOC,
                                $"09:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AF{DC.ItemErr}:BV{DC.ItemDueDate}"
                            );

                            return "Success";
                        }
                        else if (jsonResponse["problem"] != null)
                        {
                            DC.ItemErr = jsonResponse["problem"]?["problemType"]?.ToString() ?? "Unknown issue";
                            DC.ItemSts = false;

                            DC.ErrorLogFile(
                                DC.ERRFILELOC,
                                $"CheckIn Problem: {DC.ItemErr}"
                            );

                            return "false";
                        }
                        else
                        {
                            DC.ItemErr = "Unexpected response format from the server.";
                            DC.ItemSts = false;
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                            return "false";
                        }
                    }
                    else
                    {
                        DC.ItemErr = "Server returned an error during check-in.";
                        DC.ItemSts = false;
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                        return "false";
                    }
                }
            }
            catch (WebException webEx)
            {
                using (var errorResponse = webEx.Response)
                using (var stream = errorResponse?.GetResponseStream())
                using (var reader = stream != null ? new StreamReader(stream) : null)
                {
                    string errorData = reader?.ReadToEnd() ?? webEx.Message;
                    DC.ItemErr = errorData;
                    DC.ErrorLogFile(DC.ERRFILELOC, "WebException during check-in: " + errorData);
                }

                return "false";
            }
            catch (Exception ex)
            {
                DC.ItemErr = $"CheckIn General Error: {ex.Message}";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                return "false";
            }
        }


        public string LookUpItem(string baseUrl, string itemid)
        {
            if (string.IsNullOrEmpty(DC.ItemId))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookUpitem:No itemid");
                return "false"; // Return early if item ID is not provided.
            }

            string url = $"{baseUrl}LookupItem";
            DC.ErrorLogFile(DC.ERRFILELOC, "LookUp Item URL (POST): " + url);

            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                string jsonPayload = JsonConvert.SerializeObject(new
                {
                    lookupItem = new
                    {
                        initiationHeader = new
                        {
                            fromSystemId = "1",
                            fromAgencyId = new { agencyId = "2" },
                            toSystemId = "1",
                            toAgencyId = new { agencyId = "2" }
                        },
                        itemId = new
                        {
                            agencyId = "2",
                            itemIdentifierType = "",
                            itemIdentifierValue = DC.ItemId
                        },
                        currentBorrowerDesired = "",
                        currentRequestersDesired = "",
                        itemElementType = new string[] { "" }
                    }
                });

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";

                using (StreamWriter streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(jsonPayload);
                    streamWriter.Flush();
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseData = reader.ReadToEnd();
                    DC.ErrorLogFile(DC.ERRFILELOC, $"Raw Response: {responseData}");

                    JObject jsonResponse = JObject.Parse(responseData);

                    var problem = jsonResponse["problem"];
                    if (problem != null)
                    {
                        string problemType = problem["problemType"]?.ToString() ?? "Unknown Error";
                        DC.TitleId = $" {problemType}";
                        DC.ItemErr = problemType;
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.ItemErr);
                        return "false";
                    }

                    var itemResponse = jsonResponse["lookupItemResponse"];
                    if (itemResponse != null)
                    {
                        var itemIdObj = itemResponse["itemId"];
                        var itemFields = itemResponse["itemOptionalFields"];
                        var bib = itemFields?["bibliographicDescription"];

                        DC.ItemId = itemIdObj?["itemIdentifierValue"]?.ToString() ?? "";
                        DC.TitleId = bib?["title"]?.ToString() ?? "";
                        DC.ItemErr = "";

                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"18:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                        );

                        return "Success";
                    }
                    else
                    {
                        DC.ErrorLogFile(
                            DC.SERVFILELOC,
                            $"18Fail:AA{DC.dpID}:AB{DC.ItemId}:AJ{DC.TitleId}:AH{DC.ItemDueDate}:AF{DC.ItemErr}"
                        );
                        DC.ErrorLogFile(DC.ERRFILELOC, "LookUpItem: No details found for the provided Item ID");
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
                    DC.ErrorLogFile(DC.ERRFILELOC, $"WebException: {errorData}");
                    return "false";
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Exception: {ex.Message}");
                return "false";
            }
        }

    }
}