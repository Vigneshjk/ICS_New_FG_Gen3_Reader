using System;
using System.Text;
using System.Net;
using System.Xml;
using System.IO;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace _2CQR
{
    public class LawCollegeL1
    {
        private readonly string baseUrl = DC.dAHolder[(int)DC.dAName.SIP];
        private readonly string collegeUUID = DC.dAHolder[(int)DC.dAName.SUN];
        private readonly string inspass = DC.dAHolder[(int)DC.dAName.SInsID];

        public string LookUpItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Law CollegeLookupItem: Empty itemId");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = baseUrl + "/lookupitem";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                string json = JsonConvert.SerializeObject(new
                {
                    itemid = itemId,
                    college_uuid = collegeUUID,
                    inspass = inspass
                });
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupItem Request: " + json);

                using (var writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(json);
                }

                string responseText = "";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupItem Response: " + responseText);

                JObject obj = JObject.Parse(responseText);

                // ❌ Handle error FIRST
                if (obj["Error"] != null)
                {
                    string errorMsg = obj["Error"]?.ToString();

                    DC.ItemSts = false;
                    DC.errMsg = errorMsg;
                    DC.TitleId = errorMsg;
                    DC.ItemErr = errorMsg;
                    DC.ErrorLogFile(DC.ERRFILELOC,
                        $"LookupItem Failed | Item:{itemId} | Error:{errorMsg}");

                    return "false";
                }
                // ✅ Assign values
                DC.ItemId = obj["itemid"]?.ToString() ?? "";
                DC.TitleId = obj["title"]?.ToString() ?? "";


                //// circulation status
                DC.circulationStatus = obj["circulationstatus"]?.ToString() ?? "-";

                // ❌ Error case
                if (obj["Error"] != null)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "LookupItem Error: " + obj["Error"]);
                    return "false";
                }

                // ✅ Location
                DC.Location = obj["location"]?.ToString() ?? "-";

                // ✅ Due Date (from nested object)
                var borrower = obj["currentborrower"];
                if (borrower != null)
                {
                    DC.ItemDueDate = borrower["duedate"]?.ToString() ?? "-";
                }
                else
                {
                    DC.ItemDueDate = "-";
                }
                //// borrower details (optional)
                //var borrower = obj["currentborrower"];
                //if (borrower != null)
                //{
                //    DC.lmsBookVar.currentBorrower = borrower["name"]?.ToString() ?? "";
                //    DC.lmsBookVar.dueDate = borrower["duedate"]?.ToString() ?? "";
                //}

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"LookupItem Success | ID:{DC.ItemId} | Title:{DC.TitleId}");

                return "Success";
            }
            catch (WebException wex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupItem WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupItem Exception: " + ex);
                return "false";
            }
        }

        public string RenewItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "RenewItem: Invalid itemId");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = baseUrl + "/renewitem";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                string json = JsonConvert.SerializeObject(new
                {
                    patronid = DC.dpID,   // 👈 Important: use current user
                    itemid = itemId,
                    inspass = inspass,
                    college_uuid = collegeUUID
                });

                using (var writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(json);
                }

                string responseText = "";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                JObject obj = JObject.Parse(responseText);

                // ❌ Error handling
                if (obj["Error"] != null)
                {
                    string errorMsg = obj["Error"]?.ToString();

                    DC.errMsg = errorMsg;
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"Renew Failed | Patron:{DC.dpID} | Item:{itemId} | Error:{errorMsg}");

                    return "false";
                }

                // ✅ Success
                DC.ItemSts = true;
                DC.errMsg = "";

                // Store response values
                DC.ItemId = obj["itemid"]?.ToString();
                DC.TitleId = obj["title"]?.ToString();
              //  DC.lastRenewAccessNo = obj["access_number"]?.ToString();
             //   DC.lastRenewDate = obj["renewed_date"]?.ToString();
                DC.ItemDueDate = obj["renewed_due_date"]?.ToString();

                string message = obj["message"]?.ToString();
                DC.ItemErr = "";
                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"Renew Success | Patron:{DC.dpID} | Item:{DC.ItemId} | Title:{DC.TitleId} | NewDue:{DC.ItemDueDate}");

                //// 🔥 IMPORTANT: Update context (fix mismatch issue)
                //if (DC.itemContextMap.ContainsKey(itemId))
                //{
                //    DC.itemContextMap[itemId].DueDate = DC.lastRenewDueDate;
                //    DC.itemContextMap[itemId].Status = "Renewed";
                //}

                return "Success";
            }
            catch (WebException wex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "RenewItem WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "RenewItem Exception: " + ex);
                return "false";
            }
        }

        public string CheckInItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckInItem: Invalid itemId");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = baseUrl + "/checkinitem";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                string json = JsonConvert.SerializeObject(new
                {
                    itemid = itemId,
                    inspass = inspass,
                    college_uuid = collegeUUID
                });

                using (var writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(json);
                }

                string responseText = "";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                JObject obj = JObject.Parse(responseText);

                // ❌ Error handling
                if (obj["Error"] != null)
                {
                    string errorMsg = obj["Error"]?.ToString();

                    DC.errMsg = errorMsg;
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"Checkin Failed | Item:{itemId} | Error:{errorMsg}");

                    return "false";
                }

                // ✅ Success
                DC.ItemSts = true;
                DC.errMsg = "";

                // // Store response values
                // DC.ItemId = obj["itemid"]?.ToString();
                // DC.TitleId = obj["title"]?.ToString();
                //// DC.lastReturnedAccessNo = obj["access_number"]?.ToString();
                // DC.BookFine = obj["fine"]?.ToString();
                //// DC.lastReturnHold = obj["hold"]?.ToString();
                // DC.dpID = obj["patronid"]?.ToString();
                // DC.ItemErr = "";
                // string message = obj["message"]?.ToString();

                // DC.ErrorLogFile(DC.SERVFILELOC,
                //     $"Checkin Success | Item:{DC.ItemId} | Title:{DC.TitleId} | Fine:{DC.BookFine}");
                // Store response values
                DC.ItemId = obj["itemid"]?.ToString();
                DC.TitleId = obj["title"]?.ToString();
                DC.BookFine = obj["fine"]?.ToString();
                DC.dpID = obj["patronid"]?.ToString();

                // ✅ Convert fine to decimal
                decimal fineAmount = 0;
                decimal.TryParse(DC.BookFine, out fineAmount);
              //  fineAmount = 1;
                // ❌ BLOCK if fine exists
                if (fineAmount > 0)
                {
                    DC.ItemDueDate = "Rs:" + fineAmount;
                    DC.ItemSts = false;
                    DC.errMsg = $"Fine pending: {fineAmount}";
                    DC.ItemErr = DC.errMsg;

                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"Checkin Blocked (Fine) | Item:{itemId} | Fine:{fineAmount}");

                    return "false"; // 🔴 STOP FLOW
                }

                // ✅ Success (only if no fine)
                DC.ItemSts = true;
                DC.errMsg = "";
                DC.ItemErr = "";

                string message = obj["message"]?.ToString();

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"Checkin Success | Item:{DC.ItemId} | Title:{DC.TitleId} | Fine:{DC.BookFine}");

                return "Success";
                //// 🔥 VERY IMPORTANT for your RFID flow
                //// Remove from context map to avoid duplicate/stuck books
                //if (DC.itemContextMap.ContainsKey(itemId))
                //{
                //    DC.itemContextMap.Remove(itemId);
                //}

                return "Success";
            }
            catch (WebException wex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckInItem WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckInItem Exception: " + ex);
                return "false";
            }
        }

        public string CheckOutItem(string dpID, string itemid)
        {
            if (string.IsNullOrWhiteSpace(dpID) || string.IsNullOrWhiteSpace(itemid))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckOutItem: Invalid input");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = baseUrl + "/checkoutitem";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                string json = JsonConvert.SerializeObject(new
                {
                    patronid = dpID,
                    itemid = itemid,
                    college_uuid = collegeUUID,
                    inspass = inspass
                });

                using (var writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(json);
                }

                string responseText = "";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                JObject obj = JObject.Parse(responseText);

                // ❌ Error handling
                if (obj["Error"] != null)
                {
                    string errorMsg = obj["Error"]?.ToString();

                    DC.errMsg = errorMsg;
                    DC.ItemSts = false;
                    DC.ItemErr = DC.errMsg;
                    DC.ErrorLogFile(DC.SERVFILELOC,
                        $"Checkout Failed | Patron:{dpID} | Item:{itemid} | Error:{errorMsg}");

                    return "false";
                }

                // ✅ Success handling
                DC.ItemSts = true;
                DC.errMsg = "";

                // Store response values
                DC.dpID = obj["patronid"]?.ToString();
                DC.ItemId = obj["itemid"]?.ToString();
                DC.TitleId = obj["title"]?.ToString();
               // DC.lastIssuedAccessNo = obj["access_number"]?.ToString();
                //DC.lastIssueDate = obj["issuedate"]?.ToString();
                DC.ItemDueDate = obj["duedate"]?.ToString();
                DC.MaxLimit = obj["limit"]?.ToString();
                DC.ItemErr = "";
                string message = obj["message"]?.ToString();

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"Checkout Success | Patron:{DC.dpID} | Item:{DC.ItemId} | Title:{DC.TitleId} | Due:{DC.ItemDueDate}");

                return "Success";
            }
            catch (WebException wex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckOutItem WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "CheckOutItem Exception: " + ex);
                return "false";
            }
        }

        public string LookUpUser(string patronId)
        {
            DC.IssueBookDetails = new string[3];
            if (string.IsNullOrWhiteSpace(patronId))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser: Empty patronId");
                return "false";
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = baseUrl + "/lookupuser";

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                string json = JsonConvert.SerializeObject(new
                {
                    patronid = patronId,
                    inspass = inspass,
                    college_uuid = collegeUUID,
                    loaneditems = "Y",
                    overdueitems = "Y"
                });

                using (var writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(json);
                }

                string responseText = "";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                JObject obj = JObject.Parse(responseText);

                // ❌ Error handling
                if (obj["Error"] != null)
                {
                    
                    DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser Error: " + obj["Error"]);
                    return "false";
                }

                // ✅ Basic User Info
                DC.dpID = obj["patronid"]?.ToString() ?? "";
                DC.userName = obj["name"]?.ToString() ?? "";
                DC.emailId = obj["email"]?.ToString() ?? "";
                DC.mobileNo = obj["mobile"]?.ToString() ?? "";
                DC.Department = obj["department"]?.ToString() ?? "";
                string photoBase64 = obj["patronimage"]?.ToString() ?? "";



                if (!string.IsNullOrEmpty(photoBase64))
                {
                    try
                    {
                        // 🔥 Remove prefix here itself
                        if (photoBase64.Contains(","))
                        {
                            photoBase64 = photoBase64.Substring(photoBase64.IndexOf(",") + 1);
                        }

                        DC.tempPath = photoBase64;
                        DC.PhotoShow = true;

                        DC.ErrorLogFile(DC.ERRFILELOC, "INFO: Photo Base64 cleaned and stored successfully.");
                    }
                    catch (Exception ex)
                    {
                        DC.PhotoShow = false;
                        DC.tempPath = "";
                        DC.ErrorLogFile(DC.ERRFILELOC, "ERROR: Invalid Base64 photo");
                    }
                }
                else
                {
                    DC.PhotoShow = false;
                    DC.tempPath = "";
                    DC.ErrorLogFile(DC.ERRFILELOC, "WARN: No photo data found in API response.");
                }




                // ✅ Fine & Limits
                DC.PatronFineAmt = obj["fine"]?.ToString() ?? "0";
               // DC.PatronFineAmt = "25";
                DC.MaxLimit = obj["limit"]?.ToString() ?? "0";

                // ✅ Safe int conversion
                int.TryParse(obj["loaneditemscount"]?.ToString(), out DC.BooksCheckedOut);

                int overdueCount = 0;
                int.TryParse(obj["overdueitemscount"]?.ToString(), out overdueCount);
                // DC.OverdueBooksCount = overdueCount;   // ✅ use correct variable

                if (DC.BooksCheckedOut > 0)
                {
                    List<string> issueList = new List<string>();
                    List<string> overdueList = new List<string>();
                    if (obj["loaneditems"] is JArray loanedItems)
                    {
                        foreach (var item in loanedItems)
                        {
                            string itemid = item["item_id"]?.ToString();
                            string title = item["title"]?.ToString();
                            string duedate = item["duedate"]?.ToString();

                            string formattedDate = duedate;

                            if (DateTime.TryParse(duedate, out DateTime dueDateParsed))
                            {
                                // No need to reformat since API already gives yyyy-MM-dd
                                string bookEntry = itemid + ";" + formattedDate + ";" + title;

                                if (dueDateParsed.Date < DateTime.Now.Date)
                                {
                                    overdueList.Add(bookEntry);

                                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                                        $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Overdue Book: {bookEntry}");
                                }
                                else
                                {
                                    issueList.Add(bookEntry);

                                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                                        $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Current Issue Book: {bookEntry}");
                                }
                            }
                            else
                            {
                                // If parsing fails → assume current issue
                                string bookEntry = itemid + ";" + formattedDate + ";" + title;

                                issueList.Add(bookEntry);

                                DC.ErrorLogFile(DC.FLOWLOGLOC,
                                    $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Parsing failed, assumed current issue book: {bookEntry}");
                            }
                        }
                    }
                    //if (obj["loaneditems"] is JArray loanedItems)
                    //{
                    //    foreach (var item in loanedItems)
                    //    {
                    //        string itemid = item["item_id"]?.ToString();
                    //        string title = item["title"]?.ToString();
                    //        string duedate = item["duedate"]?.ToString();

                    //        //DateTime dueDateParsed;
                    //        string formattedDate = duedate;

                    //        if (DateTime.TryParse(duedate, out dueDateParsed))
                    //        {
                    //            formattedDate = duedate;//dueDateParsed.ToString("dd-MM-yyyy");

                    //            string bookEntry = itemid + ";" + formattedDate + ";" + title;

                    //            if (dueDateParsed.Date < DateTime.Now.Date)
                    //            {
                    //                overdueList.Add(bookEntry);

                    //                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    //                    $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Overdue Book: {bookEntry}");
                    //            }
                    //            else
                    //            {
                    //                issueList.Add(bookEntry);

                    //                DC.ErrorLogFile(DC.FLOWLOGLOC,
                    //                    $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Current Issue Book: {bookEntry}");
                    //            }
                    //        }
                    //        else
                    //        {
                    //            // If parsing fails → assume current issue
                    //            string bookEntry = itemid + ";" + formattedDate + ";" + title;

                    //            issueList.Add(bookEntry);

                    //            DC.ErrorLogFile(DC.FLOWLOGLOC,
                    //                $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | Parsing failed, assumed current issue book: {bookEntry}");
                    //        }
                    //    }
                    //}

                    // ✅ Assign arrays (same as your old logic)
                    DC.IssueBookDetails = issueList.ToArray();
                    DC.OverdueBookDetails = overdueList.ToArray();

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | IssueBookDetails assigned with {DC.IssueBookDetails.Length} books.");

                    DC.ErrorLogFile(DC.FLOWLOGLOC,
                        $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} | OverdueBookDetails assigned with {DC.OverdueBookDetails.Length} books.");
                }

                // ✅ Limit check (important for your flow)
                int maxLimit = 0;
                int.TryParse(DC.MaxLimit, out maxLimit);

                if ((maxLimit - DC.BooksCheckedOut < 0) && DC.Functionality != 2)
                {
                    DC.errMsg = "Patron exceeded the Limit. Please contact Library Staff";
                    DC.patronReachMaxLimit = true;
                    return "false";
                }

                DC.ErrorLogFile(DC.SERVFILELOC,
                    $"LookupUser Success | Name:{DC.userName} | Fine:{DC.PatronFineAmt} | Books:{DC.BooksCheckedOut}");

                return "Success";
            }
            catch (WebException wex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser WebException: " + wex);
                return "false";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser Exception: " + ex);
                return "false";
            }
        }

        //public string LookUpUser(string patronId)
        //{
        //    if (string.IsNullOrWhiteSpace(patronId))
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser: Empty patronId");
        //        return "false";
        //    }

        //    try
        //    {
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        //        string url = baseUrl + "/lookupuser";

        //        var request = (HttpWebRequest)WebRequest.Create(url);
        //        request.Method = "POST";
        //        request.ContentType = "application/json";

        //        string json = JsonConvert.SerializeObject(new
        //        {
        //            patronid = patronId,
        //            inspass = inspass,
        //            college_uuid = collegeUUID,
        //            loaneditems = "Y",
        //            overdueitems = "Y"
        //        });

        //        using (var writer = new StreamWriter(request.GetRequestStream()))
        //        {
        //            writer.Write(json);
        //        }

        //        string responseText = "";
        //        using (var response = (HttpWebResponse)request.GetResponse())
        //        using (var reader = new StreamReader(response.GetResponseStream()))
        //        {
        //            responseText = reader.ReadToEnd();
        //        }

        //        JObject obj = JObject.Parse(responseText);

        //        // ❌ Error handling
        //        if (obj["Error"] != null)
        //        {
        //            DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser Error: " + obj["Error"]);
        //            return "false";
        //        }

        //        // ✅ Basic User Info
        //        DC.dpID = obj["patronid"]?.ToString() ?? "";
        //        DC.userName = obj["name"]?.ToString() ?? "";
        //        DC.emailId = obj["email"]?.ToString() ?? "";
        //        DC.mobileNo = obj["mobile"]?.ToString() ?? "";
        //        DC.Department = obj["department"]?.ToString() ?? "";

        //        // ✅ Fine & Limits
        //        DC.PatronFineAmt = obj["fine"]?.ToString() ?? "0";
        //        DC.MaxLimit = obj["limit"]?.ToString() ?? "0";

        //        // ✅ Safe int conversion
        //        DC.BooksCheckedOut = obj["loaneditemscount"] != null
        //            ? Convert.ToInt32(obj["loaneditemscount"])
        //            : 0;

        //        DC.OverdueBookDetails = obj["overdueitemscount"] != null
        //            ? Convert.ToInt32(obj["overdueitemscount"])
        //            : 0;

        //        // ✅ Loaned Items
        //        DC.IssueBookDetails.Clear();

        //        if (obj["loaneditems"] is JArray loanedItems)
        //        {
        //            foreach (var item in loanedItems)
        //            {
        //                DC.IssueBookDetails.Add(new LoanedItem
        //                {
        //                    ItemId = item["item_id"]?.ToString(),
        //                    AccessNo = item["access_number"]?.ToString(),
        //                    Title = item["title"]?.ToString(),
        //                    Status = item["circulation_status"]?.ToString(),
        //                    DueDate = item["duedate"]?.ToString()
        //                });
        //            }
        //        }

        //        // ✅ Overdue Items
        //        DC.overdueItemsList.Clear();

        //        if (obj["overdueitems"] is JArray overdueItems)
        //        {
        //            foreach (var item in overdueItems)
        //            {
        //                DC.overdueItemsList.Add(new LoanedItem
        //                {
        //                    ItemId = item["item_id"]?.ToString(),
        //                    AccessNo = item["access_number"]?.ToString(),
        //                    Title = item["title"]?.ToString(),
        //                    Status = item["circulation_status"]?.ToString(),
        //                    DueDate = item["duedate"]?.ToString()
        //                });
        //            }
        //        }

        //        DC.ErrorLogFile(DC.SERVFILELOC,
        //            $"LookupUser Success | Name:{DC.userName} | Fine:{DC.PatronFineAmt} | Books:{DC.BooksCheckedOut}");

        //        return "Success";
        //    }
        //    catch (WebException wex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser WebException: " + wex);
        //        return "false";
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "LookupUser Exception: " + ex);
        //        return "false";
        //    }
        //}
    }
    
}
