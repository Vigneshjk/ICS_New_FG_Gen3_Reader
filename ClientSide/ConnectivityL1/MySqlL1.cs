using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

namespace _2CQR
{
    public class MySqlL1
    {
        private string connectionString ="";

        public bool initConnection()
        {
            connectionString = DC.dAHolder[(int)DC.dAName.SUNBio];
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "[initConnection] Connection string is empty.");
                return false;
            }

            int maxRetries = 2;
            int retryDelayMs = 500;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    // Dispose any existing connection safely
                    if (DC.mySqlConnect != null)
                    {
                        try
                        {
                            if (DC.mySqlConnect.State != ConnectionState.Closed)
                                DC.mySqlConnect.Close();
                        }
                        catch { /* ignore close errors */ }

                        DC.mySqlConnect.Dispose();
                        DC.mySqlConnect = null;
                    }

                    // Always create a new connection
                    DC.mySqlConnect = new MySqlConnection(connectionString);
                    DC.mySqlConnect.Open();

                    DC.ErrorLogFile(DC.ERRFILELOC, $"[initConnection] Connection successful on attempt {attempt}.");
                    return true;
                }
                catch (MySqlException ex)
                {
                    // Clear pool in case it's a stale pooled connection
                    MySqlConnection.ClearAllPools();

                    DC.ErrorLogFile(DC.ERRFILELOC,
                        $"[initConnection - MySQL] Attempt {attempt}: {ex.Message}\nStack: {ex.StackTrace}");

                    if (attempt < maxRetries)
                    {
                        System.Threading.Thread.Sleep(retryDelayMs);
                        retryDelayMs *= 2; // exponential backoff
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC,
                        $"[initConnection - GENERAL] Attempt {attempt}: {ex.Message}\nStack: {ex.StackTrace}");
                    return false;
                }
            }

            return false;
        }

        public bool closeConnection()
        {
            try
            {
                if (DC.mySqlConnect != null)
                {
                    if (DC.mySqlConnect.State != ConnectionState.Closed)
                        DC.mySqlConnect.Close();

                    DC.mySqlConnect.Dispose();
                    DC.mySqlConnect = null;
                }

                return true;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "[closeConnection] " + ex.Message + "\nStack: " + ex.StackTrace);
                return false;
            }
        }


        //public bool initConnection()
        //{
        //    connectionString = DC.dAHolder[(int)DC.dAName.SUNBio];

        //    if (string.IsNullOrWhiteSpace(connectionString))
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[initConnection] Connection string is empty.");
        //        return false;
        //    }

        //    int maxRetries = 2;
        //    int retryDelayMs = 500;

        //    for (int attempt = 1; attempt <= maxRetries; attempt++)
        //    {
        //        try
        //        {
        //            // Dispose previous connection safely
        //            if (DC.mySqlConnect != null)
        //            {
        //                try
        //                {
        //                    if (DC.mySqlConnect.State != System.Data.ConnectionState.Closed)
        //                        DC.mySqlConnect.Close();
        //                }
        //                catch { /* ignore close errors */ }

        //                DC.mySqlConnect.Dispose();
        //                DC.mySqlConnect = null;
        //            }

        //            DC.mySqlConnect = new MySqlConnection(connectionString);
        //            DC.mySqlConnect.Open();

        //            DC.ErrorLogFile(DC.ERRFILELOC, $"[initConnection] Connection successful on attempt {attempt}.");
        //            return true;
        //        }
        //        catch (MySqlException ex)
        //        {
        //            DC.ErrorLogFile(DC.ERRFILELOC, $"[initConnection - MySQL] Attempt {attempt}: {ex.Message}\nStack: {ex.StackTrace}");

        //            if (attempt < maxRetries)
        //                System.Threading.Thread.Sleep(retryDelayMs);
        //            else
        //                return false;
        //        }
        //        catch (Exception ex)
        //        {
        //            DC.ErrorLogFile(DC.ERRFILELOC, $"[initConnection - GENERAL] Attempt {attempt}: {ex.Message}\nStack: {ex.StackTrace}");
        //            return false;
        //        }
        //    }

        //    return false;
        //}


        //public bool closeConnection()
        //{
        //    try
        //    {
        //        if (DC.mySqlConnect != null)
        //        {
        //            if (DC.mySqlConnect.State != ConnectionState.Closed)
        //                DC.mySqlConnect.Close();

        //            DC.mySqlConnect.Dispose();
        //            DC.mySqlConnect = null;
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[closeConnection] " + ex.Message + "\nStack: " + ex.StackTrace);
        //        return false;
        //    }
        //}




        public bool MySqlFunctionCommit(string func)
        {
            
            bool sts = true;
            DC.enterCriticalArea = true;
            if (initConnection())
            {
                DC.ErrorLogFile(DC.ERRFILELOC, $"Step1: Initiconnection");
                MySqlTransaction trans = null;//DC.mySqlConnect.BeginTransaction();
                DC.ErrorLogFile(DC.ERRFILELOC, $"Step1.1: Initiconnection");
                try
                {
                    if (func == "Trans")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        // Initialize the status and title 
                        DC.BookStatus2 = 0;
                        DC.TitleId = null;
                        MySqlCommand cmd = new MySqlCommand("SELECT status,title from lib_bookmaster where access_no= '" + DC.ItemId + "'", DC.mySqlConnect, trans);
                        var reader = cmd.ExecuteReader();

                        // Check if the reader has rows
                        if (reader.HasRows)
                        {
                            // Then Re
                            while (reader.Read())
                            {
                                // Check if Database is not null
                                if ((!reader.IsDBNull(0)) && (!reader.IsDBNull(1)))
                                {
                                    // Get the password, category and card number
                                    DC.BookStatus2 = reader.GetInt16(0);
                                    DC.TitleId = reader.GetString(1);

                                }
                            }
                        }
                        reader.Close();
                        if (DC.BookStatus2 == 1)
                        {
                            DateTime time = DateTime.Now;
                            DC.dbIssueTime = time.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime time1 = time.AddDays(Convert.ToInt16(DC.dAHolder[(int)DC.dAName.DueDate2]));
                            DC.ItemDueDate = time1.ToString("dd-MM-yy");
                            cmd = new MySqlCommand("INSERT INTO lib_resource_transaction (library_id,resource_cat_id,user_type,member_id,resource_id,issue_date,due_date,inserted_by,date_created) VALUES (1,1,'" + DC.userType + "','" + DC.dpID1 + "','" + DC.ItemId + "','" + DC.dbIssueTime + "','" + time1.ToString("yyyy-MM-dd HH:mm:ss") + "','" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "')", DC.mySqlConnect, trans);
                            reader = cmd.ExecuteReader();
                            if (reader.RecordsAffected != 1)
                            {
                                DC.ItemSts = false;
                                DC.ItemErr = "Server Internal Error";
                                reader.Close();
                                closeConnection();
                                return false;
                            }
                            reader.Close();
                            cmd = new MySqlCommand("UPDATE lib_bookmaster SET status='2' WHERE access_no = '" + DC.ItemId + "'", DC.mySqlConnect, trans);
                            reader = cmd.ExecuteReader();
                            if (reader.RecordsAffected == -1 && reader.RecordsAffected == 0)
                            {
                                DC.ItemSts = false;
                                DC.ItemErr = "Server Internal Error 1";
                                reader.Close();

                                closeConnection();
                                return false;
                            }
                            reader.Close();
                            DC.ItemSts = true;
                            DC.ItemErr = "-";
                        }
                        else if (DC.BookStatus2 == 2)
                        {
                            DC.ItemErr = "Item Already Checked Out";
                            DC.ItemSts = false;
                            sts = false;
                        }
                        else
                        {
                            DC.ItemErr = "Item Not Found";
                            DC.ItemSts = false;
                            sts = false;
                        }
                        trans.Commit();
                    }
                    else if (func == "sms")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        if (DC.PrintId != "")
                        {
                            int bookCnt = DC.PrintId.Split(',').Length - 1;
                            string temp = null;
                            DC.mobileNo = null;
                            MySqlCommand cmd = new MySqlCommand("SELECT mobile_no FROM lib_combined_users WHERE id ='" + DC.dpID + "'", DC.mySqlConnect, trans);
                            var reader = cmd.ExecuteReader();
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if (!reader.IsDBNull(0))
                                    {
                                        // Get the password, category and card number
                                        DC.mobileNo = reader.GetString(0);
                                    }
                                }
                            }
                            reader.Close();
                            if ((DC.mobileNo != null) && (DC.mobileNo != ""))
                            {
                                if (DC.userType != 1)
                                    temp = "Dear Faculty,You have borrowed " + bookCnt + " Nos of books bearing Acc.No " + DC.PrintId.Substring(0, DC.PrintId.Length - 1) + " on " + DateTime.Now.ToString("dd-MM-yy");
                                else
                                    temp = "Dear Student,You have borrowed " + bookCnt + " Nos of books bearing Acc.Nos " + DC.PrintId.Substring(0, DC.PrintId.Length - 1) + " on " + DateTime.Now.ToString("dd-MM-yy");
                                DateTime time = DateTime.Now;
                                cmd = new MySqlCommand("INSERT INTO sms_send (mobile_no,message,valid_till,TYPE,STATUS,inserted_by,inserted_date,updateed_date) VALUES ('" + DC.mobileNo + "','" + temp + "','" + time.AddDays(1).ToString("yyyy-MM-dd") + "',1,0,'" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "','" + time.ToString("yyyy-MM-dd HH:mm:ss") + "')", DC.mySqlConnect, trans);
                                reader = cmd.ExecuteReader();
                                if (reader.RecordsAffected != 1)
                                {
                                    DC.ErrorLogFile(DC.ERRFILELOC, "SMS Not Ins in DB" + DC.mobileNo + ":" + temp);
                                }
                                reader.Close();
                            }
                            else
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, "Mobile number not updated- " + DC.dpID);
                            }
                            trans.Commit();
                        }
                    }
                    else if (func == "CheckAFI")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("UPDATE lib_bookmaster SET status='1' WHERE access_no = '" + DC.ItemId + "'", DC.mySqlConnect, trans);
                        var reader = cmd.ExecuteReader();
                        if (reader.RecordsAffected == -1 && reader.RecordsAffected == 0)
                        {
                            DC.ErrorLogFile(DC.WRNDBFILELOC, "Student ID: " + DC.dpID1 + "; " + DC.dpID + "; ItemID :" + DC.ItemId + "; IssueTime :" + DC.dbIssueTime + "; TableName :book ;");
                            DC.ErrorLogFile(DC.WRNDBFILELOC, "Wrong Entry deactivation :" + DC.ItemId + ":" + DC.dpID + ": Time Issued :" + DC.dbIssueTime);
                            reader.Close();
                            closeConnection();
                            return false;
                        }
                        reader.Close();
                        DateTime time = DateTime.Now;
                        cmd = new MySqlCommand("UPDATE lib_resource_transaction SET return_date='" + time.ToString("yyyy-MM-dd") + "',modified_by='" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "', date_last_modified='" + time.ToString("yyyy-MM-dd HH:mm:ss") + "',fine_amt= 0 , fine_paid='0' WHERE return_date IS NULL and  resource_id='" + DC.ItemId + "'", DC.mySqlConnect, trans);
                        reader = cmd.ExecuteReader();
                        if (reader.RecordsAffected == -1 && reader.RecordsAffected == 0)
                        {

                            DC.ErrorLogFile(DC.WRNDBFILELOC, "Student ID: " + DC.dpID1 + "; ItemID :" + DC.ItemId + "; IssueTime :" + DC.dbIssueTime + "; TableName :resource ;");
                            reader.Close();
                            closeConnection();
                            return false;
                        }
                        reader.Close();
                        trans.Commit();
                    }
                    //else if (func == "GetFine")
                    //{
                    //    trans = DC.mySqlConnect.BeginTransaction();

                    //    MySqlCommand cmd = new MySqlCommand("RFID_FineBooks", DC.mySqlConnect, trans);
                    //    cmd.CommandType = CommandType.StoredProcedure;
                    //    cmd.CommandTimeout = 86400;
                    //    MySqlParameter custId = cmd.Parameters.Add("@p_itemid", MySqlDbType.VarChar);
                    //    custId.Direction = ParameterDirection.Input;
                    //    custId.Value = DC.ItemId;
                    //    float fine = 0;
                    //    using (MySqlDataReader reader = cmd.ExecuteReader())
                    //    {
                    //        if (reader.HasRows)
                    //        {
                    //            while (reader.Read())
                    //            {
                    //                if (!reader.IsDBNull(2))
                    //                {
                    //                    if (!reader.IsDBNull(1))
                    //                    {
                    //                        fine += reader.GetFloat(1);
                    //                    }
                    //                }
                    //                else
                    //                {
                    //                }
                    //            }
                    //        }
                    //        DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + fine.ToString();
                    //        reader.Close();
                    //    }
                    //    trans.Commit();
                    //}
                    else if (func == "GetFine")
                    {
                        try
                        {
                            
                            DC.ItemDueDate = " ";
                            DC.userName = " ";
                            DC.dpID = " ";
                            trans = DC.mySqlConnect.BeginTransaction();
                            using (MySqlCommand cmd = new MySqlCommand("RFID_FineBooks_New", DC.mySqlConnect, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 86400;
                                MySqlParameter custId = cmd.Parameters.Add("@p_itemid", MySqlDbType.VarChar);
                                custId.Direction = ParameterDirection.Input;
                                custId.Value = DC.ItemId;
                                string cardnumber = "";
                                string patronname = "";
                                float fine = 0;
                                using (MySqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (reader.HasRows)
                                    {
                                        while (reader.Read())
                                        {
                                            cardnumber = !reader.IsDBNull(0) ? reader.GetString(0) : "";
                                            patronname = !reader.IsDBNull(1) ? reader.GetString(1) : "";
                                            fine += !reader.IsDBNull(3) ? reader.GetFloat(3) : 0;

                                        }
                                    }
                                    DC.dpID = cardnumber;
                                    DC.userName = patronname;
                                    DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + fine.ToString("0.00");

                                    reader.Close();

                                }


                                trans.Commit();

                                DC.ErrorLogFile(DC.ERRFILELOC, $"[GetFine] Success: Card={DC.dpID}, Patron={DC.userName}, Fine={fine}");
                            }
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            DC.ErrorLogFile(DC.ERRFILELOC, "[GetFine] Exception: " + ex);
                        }
                    }
                    else if (func == "FineAmount")
                    {
                        DC.BookFine = " ";
                        trans = DC.mySqlConnect.BeginTransaction();
                        DC.userName = " ";
                        DC.dpID = " ";
                        MySqlCommand cmd = new MySqlCommand("RFID_FineBooks_New", DC.mySqlConnect, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 86400;
                        MySqlParameter custId = cmd.Parameters.Add("@p_itemid", MySqlDbType.VarChar);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.ItemId;
                        string cardnumber = "";
                        string patronname = "";
                        float fine = 0;
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(2))
                                    {
                                        if (!reader.IsDBNull(1))
                                        {
                                            cardnumber = !reader.IsDBNull(0) ? reader.GetString(0) : "";
                                            patronname = !reader.IsDBNull(1) ? reader.GetString(1) : "";
                                            fine += !reader.IsDBNull(3) ? reader.GetFloat(3) : 0;
                                            DC.ErrorLogFile(DC.ERRFILELOC, "RFID_FineBooks_New: " + fine+ "--" + DC.ItemId);

                                        }
                                    }
                                    else
                                    {
                                      DC.ErrorLogFile(DC.ERRFILELOC, "[GetFine] No fine records found for ItemID: " + DC.ItemId);

                                    }
                                }
                            }
                            DC.dpID = cardnumber;
                            DC.userName = patronname;
                           
                            // DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + fine.ToString();
                            DC.BookFine = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + fine.ToString();

                            reader.Close();
                        }
                        trans.Commit();
                    }
                    else if (func == "GetOtherBookFine")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("GetTotalOutstanding", DC.mySqlConnect, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 86400;

                        // Input parameter for card number
                        MySqlParameter custId = cmd.Parameters.Add("@p_cardnumber", MySqlDbType.VarChar);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.dpID;

                        // Output parameter for total amount
                        MySqlParameter totalAmountParam = cmd.Parameters.Add("@total_amount", MySqlDbType.Float);
                        totalAmountParam.Direction = ParameterDirection.Output;

                        // Execute the stored procedure
                        cmd.ExecuteNonQuery();

                        // Retrieve the total outstanding amount from the output parameter
                        float totalAmount = (totalAmountParam.Value != DBNull.Value) ? (float)totalAmountParam.Value : 0;

                        // Set the fine value
                        DC.OtherBooksFine = totalAmount.ToString();

                        // Commit the transaction
                        trans.Commit();
                    }
                    else if (func == "GetPaymentDetails")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("SP_Payment", DC.mySqlConnect, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 86400; // Set command timeout
                        DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetails:" + " Success");

                        // Adding parameters
                        MySqlParameter cardNumberParam = cmd.Parameters.Add("@p_cardnumber", MySqlDbType.VarChar);
                        cardNumberParam.Direction = ParameterDirection.Input;
                        cardNumberParam.Value = DC.dpID; // Assuming DC.dpID holds the card number
                        DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsCardNumber:" + DC.dpID);


                        MySqlParameter itemNumberParam = cmd.Parameters.Add("@p_barcode", MySqlDbType.VarChar);
                        itemNumberParam.Direction = ParameterDirection.Input;
                        itemNumberParam.Value = DC.ItemId; // Assuming DC.ItemId holds the item number
                        DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsBookNumber:" + DC.ItemId);

                        MySqlParameter paymentTypeParam = cmd.Parameters.Add("@p_payment_type", MySqlDbType.VarChar);
                        paymentTypeParam.Direction = ParameterDirection.Input;
                        paymentTypeParam.Value = DC.payment_mode; // Assuming DC.payment_mode holds the payment type
                        DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsPaymentMode:" + DC.payment_mode);

                        MySqlParameter branchCodeParam = cmd.Parameters.Add("@p_branchcode", MySqlDbType.VarChar);
                        branchCodeParam.Direction = ParameterDirection.Input;
                        branchCodeParam.Value = DC.dAHolder[(int)DC.dAName.SInsID]; // Branch code
                        DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsInstId:" + DC.dAHolder[(int)DC.dAName.SInsID]);

                        // Adding parameters
                        MySqlParameter amountParam = cmd.Parameters.Add("@p_amount", MySqlDbType.Decimal);
                        amountParam.Direction = ParameterDirection.Input;

                        //decimal fineValue;
                        //if (!decimal.TryParse(DC.BookFine, NumberStyles.Any, CultureInfo.InvariantCulture, out fineValue))
                        //{
                        //    throw new FormatException($"Unable to parse '{DC.FineValue}' to a decimal.");
                        //}
                        // Convert DC.BookFine to a decimal (or int) before performing the multiplication
                        decimal bookFineValue = 0;
                        if (decimal.TryParse(DC.BookFine.Trim(), out bookFineValue))
                        {
                            amountParam.Value = bookFineValue * -1; // Multiply by -1 to get the negative value
                            DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsFine:" + bookFineValue);

                        }
                        else
                        {
                            // Handle the case where DC.BookFine is not a valid number (e.g., log an error or throw an exception)
                            DC.ErrorLogFile(DC.ERRFILELOC, "Invalid BookFine value: " + DC.BookFine);
                        }



                        // amountParam.Value = fineValue; // Set the validated fineValue
                        // Set the validated fineValue as negative
                        // amountParam.Value = DC.BookFine * -1; // Make the fineValue negative

                        //  DC.PatronFineAmt = DC.FineValue;

                        // Execute the stored procedure
                        try
                        {
                            cmd.ExecuteNonQuery(); // Since SP_Payment doesn't return rows, use ExecuteNonQuery
                            DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsSPSuceess");

                            trans.Commit(); // Commit transaction
                        }
                        catch (MySqlException ex)
                        {
                            // Log error and roll back transaction
                            DC.ErrorLogFile(DC.ERRFILELOC, "GetPaymentDetailsSPFailure" + ex.ToString());
                            trans.Rollback();
                            // Optionally log the error to a file
                            // DC.ErrorLogFile(DC.ERRFILELOC, "MySqlException: " + ex.Message);
                        }
                    }

                    else if (func == "Nirmals_PatronNameRetreive")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("lookupuser", DC.mySqlConnect,trans);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
                        cmd.Parameters.Add("@in_loaneditems", MySqlDbType.VarChar).Value = "Y";
                        cmd.Parameters.Add("@in_overdueitems", MySqlDbType.VarChar).Value = "Y";

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            // First Result Set: Patron Info or Error
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    // Check if the 'error' column exists
                                    bool hasErrorColumn = false;
                                    for (int i = 0; i < dr.FieldCount; i++)
                                    {
                                        if (dr.GetName(i).Equals("error", StringComparison.OrdinalIgnoreCase))
                                        {
                                            hasErrorColumn = true;
                                            break;
                                        }
                                    }

                                    if (hasErrorColumn)
                                    {
                                        string error = dr["error"]?.ToString().Trim();
                                        if (!string.IsNullOrEmpty(error))
                                        {
                                            DC.ItemErr = error;
                                            DC.ItemSts = false;
                                            sts = false;
                                            return false;
                                        }
                                        DC.ErrorLogFile(DC.ERRFILELOC, "Student ID: " + DC.dpID + ";" + DC.ItemErr);

                                    }
                                    else
                                    {
                                        try
                                        {
                                            DC.dpID = dr["patronid"].ToString();
                                            DC.userName = dr["name"].ToString();
                                            DC.Department = dr["department"].ToString();
                                            DC.mobileNo = dr["mobile"].ToString();
                                            //DC.PhotoShow = (DC.tempPath = dr["photo"].ToString()) != "" ? true : false;
                                            // PHOTO HANDLING: Check if BLOB exists and convert to Base64
                                            // BLOB to Base64 handling
                                            if (!dr.IsDBNull(dr.GetOrdinal("photo")))
                                            {
                                                byte[] photoBytes = (byte[])dr["photo"];
                                                if (photoBytes != null && photoBytes.Length > 0)
                                                {
                                                    DC.tempPath = Convert.ToBase64String(photoBytes);
                                                  //  DC.dAHolder[(int)DC.dAName.QPhoto] = "B64";
                                                }
                                                else
                                                {
                                                    DC.tempPath = "";
                                                  //  DC.dAHolder[(int)DC.dAName.QPhoto] = "N";
                                                }
                                            }
                                            else
                                            {
                                                DC.tempPath = "";
                                              //  DC.dAHolder[(int)DC.dAName.QPhoto] = "N";
                                            }


                                            decimal fineDecimal = Convert.ToDecimal(dr["fine"]);
                                            int fineInt = (int)fineDecimal;
                                            DC.PatronFineAmt = fineInt.ToString();

                                            DC.BooksCheckedOut = Convert.ToInt32(dr["loaneditemscount"]);
                                            DC.TotalBooksAllowed = dr["limit"].ToString();
                                            DC.ItemSts = true;

                                            // ✅ Success log with full details
                                            string logMessage = $"[SUCCESS - {DateTime.Now}] Patron Data Fetched:\n" +
                                                                $"ID: {DC.dpID}\n" +
                                                                $"Name: {DC.userName}\n" +
                                                                $"Department: {DC.Department}\n" +
                                                                $"Mobile No: {DC.mobileNo}\n" +
                                                                $"Photo Present: {DC.PhotoShow}\n" +
                                                                $"Fine Amount: {DC.PatronFineAmt}\n" +
                                                                $"Books Checked Out: {DC.BooksCheckedOut}\n" +
                                                                $"Books Allowed: {DC.TotalBooksAllowed}\n";

                                            DC.ErrorLogFile(DC.ERRFILELOC, "EJNir1011" + logMessage);
                                        }
                                        catch (Exception ex)
                                        {
                                            DC.ItemSts = false;
                                            DC.ItemErr = "Error while loading patron data: " + ex.Message;
                                            DC.ErrorLogFile(DC.ERRFILELOC, "Student ID fetch failed. Error: " + ex.ToString());
                                        }
                                    }

                                    //else
                                    //{
                                    //    DC.dpID = dr["patronid"].ToString();
                                    //    DC.userName = dr["name"].ToString();
                                    //    DC.Department = dr["department"].ToString();
                                    //    DC.mobileNo = dr["mobile"].ToString();
                                    //    DC.PhotoShow = (DC.tempPath = dr["photo"].ToString()) != "" ? true : false;

                                    //    decimal fineDecimal = Convert.ToDecimal(dr["fine"]);
                                    //    int fineInt = (int)fineDecimal;
                                    //    DC.PatronFineAmt = fineInt.ToString();

                                    //    DC.BooksCheckedOut = Convert.ToInt32(dr["loaneditemscount"]);
                                    //    DC.TotalBooksAllowed = dr["limit"].ToString();
                                    //    DC.ItemSts = true;
                                    //    DC.ErrorLogFile(DC.ERRFILELOC, "Student ID: " + DC.dpID + ";" + DC.ItemErr);

                                    //}
                                }
                                // To get the details of book issue
                                List<string> issueList = new List<string>();
                                if (dr.NextResult())
                                {
                                    while (dr.Read())
                                    {
                                        string itemId = dr["itemid"].ToString();
                                        string title = dr["title"].ToString();
                                        string dueDate = dr["duedate"].ToString();
                                        issueList.Add($"{itemId};/{title};/{dueDate}");
                                    }
                                    DC.IssueBookDetails = issueList.ToArray();

                                    // ✅ Log IssueBookDetails
                                    if (DC.IssueBookDetails.Length > 0)
                                    {
                                        string issueLog = $"[IssueBookDetails - {DateTime.Now}]\n";
                                        foreach (var issue in DC.IssueBookDetails)
                                        {
                                            issueLog += $"Issued Item: {issue}\n";
                                        }
                                        DC.ErrorLogFile(DC.ERRFILELOC, issueLog);
                                    }
                                    else
                                    {
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[IssueBookDetails - {DateTime.Now}] No issued books found.\n");
                                    }
                                }

                                // To get the details of overdue books
                                List<string> overdueList = new List<string>();
                                if (dr.NextResult())
                                {
                                    while (dr.Read())
                                    {
                                        string itemId = dr["itemid"].ToString();
                                        string title = dr["title"].ToString();
                                        string dueDate = dr["duedate"].ToString();
                                        decimal fineDecimal = Convert.ToDecimal(dr["bfine"]);
                                        int fineInt = (int)fineDecimal;
                                        overdueList.Add($"{itemId};/{title};/{dueDate};/{fineInt}");
                                    }
                                    DC.OverdueBookDetails = overdueList.ToArray();

                                    // ✅ Log OverdueBookDetails
                                    if (DC.OverdueBookDetails.Length > 0)
                                    {
                                        string overdueLog = $"[OverdueBookDetails - {DateTime.Now}]\n";
                                        foreach (var overdue in DC.OverdueBookDetails)
                                        {
                                            overdueLog += $"Overdue Item: {overdue}\n";
                                        }
                                        DC.ErrorLogFile(DC.ERRFILELOC, overdueLog);
                                    }
                                    else
                                    {
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[OverdueBookDetails - {DateTime.Now}] No overdue books found.\n");
                                    }
                                }

                                // ✅ Filter IssueBookDetails to exclude items that are already in OverdueBookDetails (by itemid only)
                                if (DC.IssueBookDetails != null && DC.OverdueBookDetails != null)
                                {
                                    // Get itemids from OverdueBookDetails
                                    var overdueItemIds = new HashSet<string>(
                                        DC.OverdueBookDetails.Select(x => x.Split(';')[0])
                                    );

                                    // Keep only items whose itemid is NOT in overdueItemIds
                                    DC.IssueBookDetails = DC.IssueBookDetails
                                        .Where(x => !overdueItemIds.Contains(x.Split(';')[0]))
                                        .ToArray();
                                }
                            }
                        }
                    }
                   
                    else if (func == "Nirmals_BookInformation")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("lookupitem", DC.mySqlConnect,trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@in_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Book Info Lookup - {DateTime.Now}] Looking up Item ID: {DC.ItemId}");

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            // First Result Set: Book Info or Error
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    bool hasErrorColumn = false;
                                    for (int i = 0; i < dr.FieldCount; i++)
                                    {
                                        if (dr.GetName(i).Equals("error", StringComparison.OrdinalIgnoreCase))
                                        {
                                            hasErrorColumn = true;
                                            break;
                                        }
                                    }

                                    if (hasErrorColumn)
                                    {
                                        string error = dr["error"]?.ToString().Trim();
                                        if (!string.IsNullOrEmpty(error))
                                        {
                                            DC.ItemErr = error;
                                            DC.ItemSts = false;
                                            sts = false;

                                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Book Info Error - {DateTime.Now}] Item ID: {DC.ItemId}, Error: {DC.ItemErr}");
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        // No error – fill book info
                                        DC.ItemId = dr["itemid"].ToString();
                                        DC.TitleId = dr["title"].ToString();
                                        DC.Location = dr["location"].ToString();
                                        DC.circulationStatus = dr["circulationstatus"].ToString();
                                        DC.ItemSts = true;

                                        string logMsg = $"[Book Info Success - {DateTime.Now}]\n" +
                                                        $"Item ID: {DC.ItemId}\n" +
                                                        $"Title: {DC.TitleId}\n" +
                                                        $"Location: {DC.Location}\n" +
                                                        $"Circulation Status: {DC.circulationStatus}";

                                        DC.ErrorLogFile(DC.ERRFILELOC, logMsg);
                                    }
                                }
                            }
                            else
                            {
                                DC.ItemErr = "No data returned from lookup.";
                                DC.ItemSts = false;
                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Book Info Error - {DateTime.Now}] No rows returned for Item ID: {DC.ItemId}");
                            }
                        }
                    }

                   
                    else if (func == "Nirmals_IssueFunc")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("checkoutitem", DC.mySqlConnect,trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
                        cmd.Parameters.Add("@in_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            // Read the first result set: Message
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.errMsg = dr["Message"]?.ToString().Trim();
                                }
                            }

                            // Log message from first result
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Attempt - {DateTime.Now}] Patron ID: {DC.dpID}, Item ID: {DC.ItemId}, Message: {DC.errMsg}");

                            // If the message indicates a successful checkout, read next result set
                            if (DC.errMsg == "Item Checked Out Successfully")
                            {
                                if (dr.NextResult() && dr.HasRows)
                                {
                                    while (dr.Read())
                                    {
                                        DC.dpID = dr["patronid"].ToString();
                                        DC.userName = dr["name"].ToString();
                                        DC.ItemId = dr["itemid"].ToString();
                                        DC.TitleId = dr["title"].ToString();
                                        DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
                                        DC.ItemSts = true;
                                    }

                                    // ✅ Log success details
                                    string successLog = $"[Issue Success - {DateTime.Now}]\n" +
                                                        $"Patron ID: {DC.dpID}\n" +
                                                        $"Name: {DC.userName}\n" +
                                                        $"Item ID: {DC.ItemId}\n" +
                                                        $"Title: {DC.TitleId}\n" +
                                                        $"Due Date: {DC.ItemDueDate}\n";

                                    DC.ErrorLogFile(DC.ERRFILELOC, successLog);
                                }
                            }
                            else
                            {
                                DC.ItemSts = false;
                                DC.ItemErr = DC.errMsg;

                                // ❌ Log error separately
                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Error - {DateTime.Now}] Failed to issue Item ID: {DC.ItemId} to Patron ID: {DC.dpID}. Error: {DC.errMsg}");
                            }
                        }
                    }

                 
                    else if (func == "Nirmals_ReturnFunc")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        MySqlCommand cmd = new MySqlCommand("checkinitem", DC.mySqlConnect,trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
                        cmd.Parameters.Add("@in_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            // Logging input
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Attempt - {DateTime.Now}] Patron ID: {DC.dpID}, Item ID: {DC.ItemId}");

                            // Read the first result set: Message or Error
                            if (dr.HasRows)
                            {
                                if (dr.Read())
                                {
                                    string columnName = dr.GetSchemaTable().Rows[0]["ColumnName"].ToString();

                                    if (columnName.Equals("Message", StringComparison.OrdinalIgnoreCase))
                                    {
                                        DC.errMsg = dr["Message"]?.ToString().Trim();
                                    }
                                    else if (columnName.Equals("Error", StringComparison.OrdinalIgnoreCase))
                                    {
                                        DC.errMsg = dr["Error"]?.ToString().Trim();
                                    }
                                    else
                                    {
                                        DC.errMsg = "Unexpected column returned.";
                                    }
                                }
                            }
                            else
                            {
                                DC.errMsg = "No response from stored procedure.";
                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Error - {DateTime.Now}] ENirmalFM10006: No response for Patron ID: {DC.dpID}, Item ID: {DC.ItemId}");
                            }

                            // Log message or error
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Message - {DateTime.Now}] {DC.errMsg}");

                            // If success
                            if (DC.errMsg == "Item Returned Successfully")
                            {
                                if (dr.NextResult() && dr.HasRows)
                                {
                                    while (dr.Read())
                                    {
                                        DC.dpID = dr["patronid"].ToString();
                                        DC.userName = dr["name"].ToString();
                                        DC.ItemId = dr["itemid"].ToString();
                                        DC.TitleId = dr["title"].ToString();

                                        decimal fineDecimal = Convert.ToDecimal(dr["fine"]);
                                        int fineInt = (int)fineDecimal;
                                        DC.ItemDueDate = "Rs:" + fineInt.ToString();

                                        string holdValue = dr["hold"]?.ToString() ?? "N";
                                        DC.holdSts = !holdValue.Equals("N", StringComparison.OrdinalIgnoreCase);
                                        DC.ItemSts = true;

                                        // ✅ Log success
                                        string successLog = $"[Return Success - {DateTime.Now}]\n" +
                                                            $"Patron ID: {DC.dpID}\n" +
                                                            $"Name: {DC.userName}\n" +
                                                            $"Item ID: {DC.ItemId}\n" +
                                                            $"Title: {DC.TitleId}\n" +
                                                            $"Fine: Rs.{fineInt}\n" +
                                                            $"Hold: {(DC.holdSts ? "Yes" : "No")}\n";

                                        DC.ErrorLogFile(DC.ERRFILELOC, successLog);
                                    }
                                }
                            }
                            else
                            {
                                // ❌ Log failure
                                DC.ItemSts = false;
                                DC.ItemErr = DC.errMsg;
                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Failure - {DateTime.Now}] Patron ID: {DC.dpID}, Item ID: {DC.ItemId}, Error: {DC.ItemErr}");
                            }
                        }
                    }
                 
                    if (func == "Nirmals_RenewFunc")
                    {
                        trans = DC.mySqlConnect.BeginTransaction();

                        using (MySqlCommand cmd = new MySqlCommand("renewitem", DC.mySqlConnect,trans))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            // Set input parameters
                            cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
                            cmd.Parameters.Add("@in_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Attempt - {DateTime.Now}] Patron ID: {DC.dpID}, Item ID: {DC.ItemId}");

                            using (MySqlDataReader dr = cmd.ExecuteReader())
                            {
                                // 1st Result Set: check for either Message or Error
                                if (dr.HasRows)
                                {
                                    if (dr.Read())
                                    {
                                        string columnName = dr.GetSchemaTable().Rows[0]["ColumnName"].ToString();
                                        if (columnName.Equals("Message", StringComparison.OrdinalIgnoreCase))
                                        {
                                            DC.errMsg = dr["Message"]?.ToString().Trim();
                                        }
                                        else if (columnName.Equals("Error", StringComparison.OrdinalIgnoreCase))
                                        {
                                            DC.errMsg = dr["Error"]?.ToString().Trim();
                                        }
                                        else
                                        {
                                            DC.errMsg = "Unexpected column name in result.";
                                        }
                                    }
                                }
                                else
                                {
                                    DC.errMsg = "No response from stored procedure.";
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Error - {DateTime.Now}] ENirmalFM10006: No response for Patron ID: {DC.dpID}, Item ID: {DC.ItemId}");
                                }

                                // Log message or error
                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Message - {DateTime.Now}] {DC.errMsg}");

                                if (DC.errMsg == "Item Renewed Successfully")
                                {
                                    if (dr.NextResult() && dr.HasRows)
                                    {
                                        if (dr.Read())
                                        {
                                            DC.dpID = dr["patronid"].ToString();
                                            DC.userName = dr["name"].ToString();
                                            DC.ItemId = dr["itemid"].ToString();
                                            DC.TitleId = dr["title"].ToString();
                                            DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
                                            DC.ItemSts = true;

                                            // ✅ Log successful renewal
                                            string logSuccess = $"[Renew Success - {DateTime.Now}]\n" +
                                                                $"Patron ID: {DC.dpID}\n" +
                                                                $"Name: {DC.userName}\n" +
                                                                $"Item ID: {DC.ItemId}\n" +
                                                                $"Title: {DC.TitleId}\n" +
                                                                $"New Due Date: {DC.ItemDueDate}\n";

                                            DC.ErrorLogFile(DC.ERRFILELOC, logSuccess);
                                        }
                                        else
                                        {
                                            DC.ItemSts = false;
                                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Warning - {DateTime.Now}] ENirmalFM10007: No renewal details found.");
                                        }
                                    }
                                    else
                                    {
                                        DC.ItemSts = false;
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Warning - {DateTime.Now}] ENirmalFM10008: No renewal details returned.");
                                    }
                                }
                                else
                                {
                                    // ❌ Error case
                                    DC.ItemSts = false;
                                    DC.ItemErr = DC.errMsg;
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Failure - {DateTime.Now}] Patron ID: {DC.dpID}, Item ID: {DC.ItemId}, Error: {DC.ItemErr}");
                                }
     }
                        }
                    }
                    else if (func == "KohaAPI_PatronNameRetreive")
                    {
                        
                        DC.ItemErr = "";
                        DC.ItemSts = false;
                        // Ensure connection is initialized
                        if (DC.mySqlConnect == null)
                        {
                            DC.ItemErr = "MySQL connection is not initialized.";
                            DC.ItemSts = false;
                            return false;
                        }

                        // Open connection if not already open
                        try
                        {
                            if (DC.mySqlConnect.State != ConnectionState.Open)
                                DC.mySqlConnect.Open();
                        }
                        catch (Exception ex)
                        {
                            DC.ItemErr = "Could not open MySQL connection: " + ex.Message;
                            DC.ItemSts = false;
                            return false;
                        }
                        trans = DC.mySqlConnect.BeginTransaction();

                        // Use using for command to ensure proper disposal
                        using (MySqlCommand cmd = new MySqlCommand("lookupuser1", DC.mySqlConnect,trans))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 400;

                            // Parameters
                            cmd.Parameters.Add("@p_patronid", MySqlDbType.VarChar, 32).Value = DC.dpID ?? "";
                            cmd.Parameters.Add("@p_loaneditems", MySqlDbType.VarChar, 1).Value = "Y";
                            cmd.Parameters.Add("@p_overdueitems", MySqlDbType.VarChar, 1).Value = "Y";

                            try
                            {
                                using (MySqlDataReader dr = cmd.ExecuteReader())
                                {
                                    // -------- First Result Set: Patron info or error --------
                                    if (dr.HasRows)
                                    {
                                        while (dr.Read())
                                        {
                                            int errorIndex = -1;
                                            try { errorIndex = dr.GetOrdinal("error"); } catch { }

                                            if (errorIndex >= 0)
                                            {
                                                string error = dr["error"]?.ToString();
                                                if (!string.IsNullOrEmpty(error))
                                                {
                                                    DC.ItemErr = error;
                                                    DC.errMsg = DC.ItemErr;
                                                    DC.ItemSts = false;
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                DC.dpID = dr["patronid"]?.ToString() ?? "";
                                                DC.userName = dr["name"]?.ToString() ?? "";
                                                DC.mobileNo = dr["mobile"]?.ToString() ?? "";

                                                // Photo handling
                                                if (!dr.IsDBNull(dr.GetOrdinal("photo")))
                                                {
                                                    byte[] photoBytes = dr["photo"] as byte[];
                                                    DC.tempPath = (photoBytes != null && photoBytes.Length > 0) ? Convert.ToBase64String(photoBytes) : "";
                                                }
                                                else
                                                    DC.tempPath = "";

                                                // Fine handling
                                                if (!dr.IsDBNull(dr.GetOrdinal("fine")))
                                                {
                                                    decimal fineDecimal = dr.GetDecimal(dr.GetOrdinal("fine"));
                                                    DC.PatronFineAmt = Convert.ToInt32(Math.Round(fineDecimal, 0)).ToString();
                                                }
                                                else
                                                    DC.PatronFineAmt = "0";

                                                // Loan + limit
                                                DC.BooksCheckedOut = dr["loaneditemscount"] != DBNull.Value ? Convert.ToInt32(dr["loaneditemscount"]) : 0;
                                                DC.TotalBooksAllowed = dr["limit"]?.ToString() ?? "";

                                                DC.ItemSts = true;
                                            }
                                        }
                                    }

                                    // -------- Second Result Set: Loaned items --------
                                    List<string> issueList = new List<string>();
                                    if (dr.NextResult())
                                    {
                                        while (dr.Read())
                                        {
                                            string itemId = dr["itemid"]?.ToString() ?? "";
                                            string title = dr["title"]?.ToString() ?? "";
                                            string dueDate = dr["date_due"]?.ToString() ?? "";
                                            issueList.Add($"{itemId};/{title};/{dueDate}");
                                        }
                                    }
                                    DC.IssueBookDetails = issueList.ToArray();

                                    // -------- Third Result Set: Overdue items --------
                                    List<string> overdueList = new List<string>();
                                    if (dr.NextResult())
                                    {
                                        while (dr.Read())
                                        {
                                            string itemId = dr["itemid"]?.ToString() ?? "";
                                            string title = dr["title"]?.ToString() ?? "";
                                            string dueDate = dr["date_due"]?.ToString() ?? "";

                                            decimal fineDecimal = 0;
                                            if (!dr.IsDBNull(dr.GetOrdinal("Fine")))
                                                fineDecimal = Convert.ToDecimal(dr["Fine"]);

                                            string fineInt = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + Convert.ToInt32(Math.Round(fineDecimal, 0));
                                            overdueList.Add($"{itemId};/{title};/{dueDate};/{fineInt}");
                                        }
                                    }
                                    DC.OverdueBookDetails = overdueList.ToArray();

                                    // -------- Filter issued vs overdue --------
                                    if (DC.IssueBookDetails != null && DC.OverdueBookDetails != null)
                                    {
                                        var overdueIds = new HashSet<string>(
                                            DC.OverdueBookDetails.Select(x => x.Split(';')[0])
                                        );

                                        DC.IssueBookDetails = DC.IssueBookDetails
                                            .Where(x => !overdueIds.Contains(x.Split(';')[0]))
                                            .ToArray();
                                    }
                                }
                            }
                            catch (InvalidOperationException ioex)
                            {
                                DC.ItemErr = "Reader already open on this connection. " + ioex.Message;
                                DC.ItemSts = false;
                                return false;
                            }
                            catch (Exception ex)
                            {
                                DC.ItemErr = "Failed to execute reader: " + ex.Message;
                                DC.ItemSts = false;
                                return false;
                            }
                        }
                    }

                    else if (func == "KohaAPI_BookInformation")
                    {
                        try
                        {
                            trans = DC.mySqlConnect.BeginTransaction();

                            DC.ItemErr = "";
                            DC.ItemSts = false;
                            DC.ErrorLogFile(DC.ERRFILELOC, $"Step2: KohaAPI_BookInformation");

                            using (var cmd = new MySqlCommand("lookupitem1", DC.mySqlConnect,trans))
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, $"Step3: KohaAPI_BookInformation");
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 400;

                                // Stored procedure input parameter
                                cmd.Parameters.Add("@p_itemid", MySqlDbType.VarChar).Value = DC.ItemId;
                                DC.ErrorLogFile(DC.ERRFILELOC, $"Step4: Parameters added");

                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Book Info Lookup - {DateTime.Now}] Looking up Item ID: {DC.ItemId}");

                                using (var dr = cmd.ExecuteReader())
                                {
                                    do
                                    {
                                        if (dr.HasRows)
                                        {
                                            while (dr.Read())
                                            {
                                                bool hasErrorColumn = false;
                                                for (int i = 0; i < dr.FieldCount; i++)
                                                {
                                                    if (dr.GetName(i).Equals("error", StringComparison.OrdinalIgnoreCase))
                                                    {
                                                        hasErrorColumn = true;
                                                        break;
                                                    }
                                                }

                                                if (hasErrorColumn)
                                                {
                                                    string error = dr["error"]?.ToString().Trim();
                                                    if (!string.IsNullOrEmpty(error))
                                                    {
                                                        DC.ItemErr = error;
                                                        DC.ItemSts = false;
                                                        sts = false;

                                                        DC.ErrorLogFile(
                                                            DC.ERRFILELOC,
                                                            $"[Book Info Error - {DateTime.Now}] Item ID: {DC.ItemId}, Error: {DC.ItemErr}"
                                                        );
                                                        return false;
                                                    }
                                                }
                                                else
                                                {
                                                    // Populate book info
                                                    DC.ItemId = dr["itemid"].ToString();
                                                    DC.TitleId = dr["title"].ToString();
                                                    DC.Location = dr["location"].ToString();
                                                    DC.circulationStatus = dr["circulationstatus"].ToString();
                                                    DC.ItemSts = true;

                                                    string logMsg =
                                                        $"[Book Info Success - {DateTime.Now}]\n" +
                                                        $"Item ID: {DC.ItemId}\n" +
                                                        $"Title: {DC.TitleId}\n" +
                                                        $"Location: {DC.Location}\n" +
                                                        $"Circulation Status: {DC.circulationStatus}";

                                                    DC.ErrorLogFile(DC.ERRFILELOC, logMsg);
                                                }
                                            }
                                        }
                                    }
                                    while (dr.NextResult()); // ✅ consume all result sets
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "MySQL Error: " + ex.Message;
                            DC.ErrorLogFile(
                                DC.ERRFILELOC,
                                $"[Book Info EXCEPTION - MYSQL] {ex.Message}\nSt6tfcack: {ex.StackTrace}"
                            );
                        }
                        catch (Exception ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "Error: " + ex.Message;
                            DC.ErrorLogFile(
                                DC.ERRFILELOC,
                                $"[Book Info EXCEPTION - GENERAL] {ex.Message}\nStack: {ex.StackTrace}"
                            );
                        }
                    }


              


                    else if (func == "KohaAPI_IssueFunc")
                    {
                        DC.ItemErr = "";
                        DC.ItemSts = false;
                        try
                        {
                            trans = DC.mySqlConnect.BeginTransaction();

                            using (MySqlCommand cmd = new MySqlCommand("checkoutitem1", DC.mySqlConnect, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 400;

                                // Parameters
                                cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar).Value = DC.dpID;
                                cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar).Value = DC.ItemId;
                                cmd.Parameters.Add("p_issuer_id", MySqlDbType.VarChar).Value = DC.Systemname;

                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Start - {DateTime.Now}] Patron: {DC.dpID}, Item: {DC.ItemId}");

                                using (var dr = cmd.ExecuteReader())
                                {
                                    string message = null;

                                    // ✅ First result set - status message
                                    if (dr.HasRows)
                                    {
                                        if (dr.Read())
                                        {
                                            message = dr[0]?.ToString()?.Trim();
                                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Status Read] Message: {message}");
                                        }
                                    }
                                    else
                                    {
                                        message = "No response from issue procedure.";
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Error] No rows returned in first result set.");
                                    }

                                    // Check if issuing was successful
                                    if (!string.IsNullOrEmpty(message) &&
                                        message.Equals("Item Issued Successfully", StringComparison.OrdinalIgnoreCase))
                                    {
                                        // ✅ Move to second result set (issued item data)
                                        if (dr.NextResult() && dr.HasRows)
                                        {
                                            while (dr.Read())
                                            {
                                                DC.dpID = dr["patronid"]?.ToString();
                                                DC.userName = dr["name"]?.ToString();
                                                DC.ItemId = dr["itemid"]?.ToString();
                                                DC.TitleId = dr["title"]?.ToString();

                                                DC.ItemDueDate = dr["duedate"] != DBNull.Value
                                                    ? Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd")
                                                    : "";

                                                DC.ItemSts = true;
                                                DC.errMsg = message;

                                                DC.ErrorLogFile(DC.ERRFILELOC,
                                                    $"[Issue Data Retrieved] Patron ID: {DC.dpID}, Name: {DC.userName}, Item ID: {DC.ItemId}, Title: {DC.TitleId}, Due Date: {DC.ItemDueDate}");
                                            }

                                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Success - {DateTime.Now}]");
                                            dr.Close();
                                            trans.Commit();
                                            return true;
                                        }
                                        else
                                        {
                                            DC.ItemSts = false;
                                            DC.ItemErr = "Item issued, but no data returned.";
                                            DC.errMsg = DC.ItemErr;
                                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Error] {DC.ItemErr}");
                                            dr.Close();
                                            trans.Rollback();
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        DC.ItemSts = false;
                                        DC.ItemErr = string.IsNullOrEmpty(message) ? "Issue failed: no message returned." : message;
                                        DC.errMsg = DC.ItemErr;
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Error - {DateTime.Now}] {DC.ItemErr}");
                                        dr.Close();
                                        trans.Rollback();
                                        return false;
                                    }
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "MySQL Error: " + ex.Message;
                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"[KohaAPI_IssueFunc MYSQL EXCEPTION] {ex.Message}\nStack: {ex.StackTrace}");

                            try { trans?.Rollback(); } catch { }
                            return false;
                        }
                        catch (Exception ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "Error: " + ex.Message;
                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"[KohaAPI_IssueFunc GENERAL EXCEPTION] {ex.Message}\nStack: {ex.StackTrace}");

                            try { trans?.Rollback(); } catch { }
                            return false;
                        }
                    }

                    else if (func == "KohaAPI_ReturnFunc")
                    {
                        DC.ItemErr = "";
                        DC.ItemSts = false;
                       
                        try
                        {
                            trans = DC.mySqlConnect.BeginTransaction();

                            using (var cmd = new MySqlCommand("checkinitem1", DC.mySqlConnect, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 400;
                                cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Start - {DateTime.Now}] Item: {DC.ItemId}");

                                bool success = false;
                                string message = null;

                                // ---- EXECUTE & CONSUME READER FULLY ----
                                using (var dr = cmd.ExecuteReader())
                                {
                                    if (dr.HasRows && dr.Read())
                                    {
                                        string firstCol = dr.GetName(0);

                                        if (firstCol.Equals("Status", StringComparison.OrdinalIgnoreCase))
                                            message = dr["Status"]?.ToString()?.Trim();
                                        else if (firstCol.Equals("Error", StringComparison.OrdinalIgnoreCase))
                                            message = dr["Error"]?.ToString()?.Trim();
                                        else
                                            message = "Unexpected column in return result.";

                                        DC.ItemErr = message;
                                        DC.errMsg = message;

                                        if (!string.IsNullOrEmpty(message) &&
                                            message.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
                                        {
                                            success = true;
                                        }

                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Status Read] Message: {message}");
                                    }
                                    else
                                    {
                                        message = "No rows returned in first result set.";
                                        DC.ItemSts = false;
                                        DC.ItemErr = message;
                                        DC.errMsg = message;
                                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Error] {message}");
                                    }

                                    // Second result set
                                    if (success && dr.NextResult())
                                    {
                                        while (dr.Read())
                                        {
                                            DC.ItemId = dr["itemid"]?.ToString();
                                            DC.TitleId = dr["title"]?.ToString();
                                            if (decimal.TryParse(dr["fine"]?.ToString(), out decimal fine))
                                                DC.ItemDueDate = "Rs:" + ((int)fine).ToString();

                                            DC.dpID = dr["patronid"]?.ToString();
                                            DC.userName = dr["name"]?.ToString();
                                            DC.ItemSts = true;
                                            DC.errMsg = message;
                                        }
                                    }
                                } // ✅ Reader closed before touching trans

                                // ---- NOW handle the transaction ----
                                if (success)
                                {
                                    trans?.Commit();
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Success - {DateTime.Now}]");
                                    return true;
                                }
                                else
                                {
                                    trans?.Rollback();
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Failure - {DateTime.Now}]");
                                    return false;
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            try { trans?.Rollback(); } catch { }

                            DC.ItemSts = false;
                            DC.ItemErr = "MySQL Error: " + ex.Message;
                            DC.errMsg = DC.ItemErr;
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[KohaAPI_ReturnFunc MYSQL EXCEPTION] {ex.Message}\nStack: {ex.StackTrace}");
                            return false;
                        }
                        catch (Exception ex)
                        {
                            try { trans?.Rollback(); } catch { }

                            DC.ItemSts = false;
                            DC.ItemErr = "Error: " + ex.Message;
                            DC.errMsg = DC.ItemErr;
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[KohaAPI_ReturnFunc GENERAL EXCEPTION] {ex.Message}\nStack: {ex.StackTrace}");
                            return false;
                        }
                    }


                    else if (func == "KohaAPI_RenewFunc")
                    {
                        DC.ItemErr = "";
                        DC.ItemSts = false;
                        MySqlDataReader dr = null;
                        try
                        {
                            trans = DC.mySqlConnect.BeginTransaction();

                            using (var cmd = new MySqlCommand("renewitem1", DC.mySqlConnect, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 400;

                                // Parameters
                                cmd.Parameters.Clear();
                                cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar).Value = DC.dpID ?? "";
                                cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar).Value = DC.ItemId ?? "";
                                cmd.Parameters.Add("p_issuer_id", MySqlDbType.VarChar).Value = DC.Systemname;

                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Start - {DateTime.Now}] PatronID: {DC.dpID}, ItemID: {DC.ItemId}");

                                string statusMsg = null;
                                bool isSuccess = false;

                                dr = cmd.ExecuteReader(); // DO NOT use `using` here; we'll close it manually

                                // ✅ First result set - Status/Error
                                if (dr.HasRows && dr.Read())
                                {
                                    string colName = dr.GetName(0);

                                    if (colName.Equals("Status", StringComparison.OrdinalIgnoreCase))
                                    {
                                        statusMsg = dr["Status"]?.ToString()?.Trim();
                                        isSuccess = statusMsg?.Equals("Item Renewed Successfully", StringComparison.OrdinalIgnoreCase) == true;
                                    }
                                    else if (colName.Equals("Error", StringComparison.OrdinalIgnoreCase))
                                    {
                                        statusMsg = dr["Error"]?.ToString()?.Trim();
                                    }
                                    else
                                    {
                                        statusMsg = "Unexpected column in first result.";
                                    }
                                }
                                else
                                {
                                    statusMsg = "No message returned by procedure.";
                                }

                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Status - {DateTime.Now}] {statusMsg}");

                                // ✅ Second result set - Item Details
                                if (isSuccess && dr.NextResult() && dr.HasRows && dr.Read())
                                {
                                    DC.dpID = dr["patronid"]?.ToString() ?? "";
                                    DC.userName = dr["name"]?.ToString() ?? "";
                                    DC.ItemId = dr["itemid"]?.ToString() ?? "";
                                    DC.TitleId = dr["title"]?.ToString() ?? "";

                                    if (DateTime.TryParse(dr["duedate"]?.ToString(), out DateTime due))
                                        DC.ItemDueDate = due.ToString("yyyy-MM-dd");
                                    else
                                        DC.ItemDueDate = "";

                                    DC.ItemSts = true;
                                    DC.errMsg = statusMsg;

                                    DC.ErrorLogFile(DC.ERRFILELOC,
                                        $"[Renew Success - {DateTime.Now}] PatronID: {DC.dpID}, Item: {DC.ItemId}, DueDate: {DC.ItemDueDate}");
                                }
                                else if (!isSuccess)
                                {
                                    DC.ItemSts = false;
                                    DC.ItemErr = statusMsg;
                                    DC.errMsg = DC.ItemErr;

                                    DC.ErrorLogFile(DC.ERRFILELOC,
                                        $"[Renew Failed - {DateTime.Now}] Error: {DC.ItemErr}");
                                }
                                else
                                {
                                    DC.ItemSts = false;
                                    DC.ItemErr = "Renewed but no detail returned.";
                                    DC.errMsg = DC.ItemErr;

                                    DC.ErrorLogFile(DC.ERRFILELOC,
                                        $"[Renew Warning - {DateTime.Now}] No detail in second result.");
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "MySQL Error: " + ex.Message;
                            DC.errMsg = DC.ItemErr;

                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"[Renew MySQL EXCEPTION] {ex.Message}\nStack: {ex.StackTrace}");
                        }
                        catch (Exception ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "System error during renewal.";
                            DC.errMsg = DC.ItemErr;

                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"[Renew GENERAL EXCEPTION] {ex.Message}\nStack: {ex.StackTrace}");
                        }
                        finally
                        {
                            try
                            {
                                dr?.Close(); // Make sure reader is closed
                            }
                            catch { }

                            try
                            {
                                if (DC.ItemSts)
                                    trans?.Commit();
                                else
                                    trans?.Rollback();
                            }
                            catch (Exception ex)
                            {
                                // Log commit/rollback failure too
                                DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew TRANSACTION ERROR] {ex.Message}");
                            }
                        }

                        return DC.ItemSts;
                    }
                    else if (func == "KohaAPI_FineUpdation")
                    {
                        DC.ItemErr = "";
                        DC.ItemSts = false;
                        try
                        {
                            trans = DC.mySqlConnect.BeginTransaction();

                            using (MySqlCommand cmd = new MySqlCommand("update_kohafine1", DC.mySqlConnect, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 400; // 5 minutes

                                // Parameters
                                cmd.Parameters.Add("p_cardnumber", MySqlDbType.VarChar, 32).Value = DC.dpID;
                                cmd.Parameters.Add("p_amount", MySqlDbType.Decimal).Value = DC.PatronFineAmt;

                                DC.ErrorLogFile(DC.ERRFILELOC,
                                    $"[Fine Update - {DateTime.Now}] Card: {DC.dpID}, Amount: {DC.PatronFineAmt}");

                                // ✅ ExecuteReader to handle messages from stored procedure
                                using (var dr = cmd.ExecuteReader())
                                {
                                    string message = null;

                                    if (dr.Read())
                                    {
                                        message = dr[0]?.ToString().Trim();
                                    }

                                    dr.Close(); // ✅ Ensure reader is closed before commit/rollback

                                    if (!string.IsNullOrEmpty(message) &&
                                        message.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        DC.ItemSts = true;
                                        DC.ErrorLogFile(DC.ERRFILELOC,
                                            $"[Fine Update Success - {DateTime.Now}] {message}");
                                        trans.Commit();
                                        return true;
                                    }
                                    else
                                    {
                                        DC.ItemErr = string.IsNullOrEmpty(message)
                                            ? "No response from fine update procedure."
                                            : message;

                                        DC.ItemSts = false;
                                        DC.ErrorLogFile(DC.ERRFILELOC,
                                            $"[Fine Update Error - {DateTime.Now}] {DC.ItemErr}");
                                        trans.Rollback();
                                        return false;
                                    }
                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "MySQL Error: " + ex.Message;

                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"[Fine Update EXCEPTION - MYSQL] {ex.Message}\nStack: {ex.StackTrace}");

                            // ✅ Attempt rollback only if connection is open
                            if (DC.mySqlConnect.State == ConnectionState.Open)
                            {
                                try { trans.Rollback(); } catch { }
                            }

                            return false;
                        }
                    }


                }
                catch (Exception e)
                {
                    trans.Rollback();
                    DC.ErrorLogFile(DC.ERRFILELOC, "ServerProb" + e.ToString());
                    DC.serverConnect = false;
                    DC.ItemErr = "Server Problem";
                    DC.ItemSts = false;
                    sts = false;
                }

                closeConnection();
            }
            else
            {
                DC.serverConnect = false;
                DC.ItemErr = "Server Not Connected";
                DC.ItemSts = false;
                sts = false;
            }
            DC.enterCriticalArea = false;
            return sts;
        }


        #region MySQL Functions
        public bool MySqlFunctionCommit1(string func)
        {
            bool sts = true;
            DC.enterCriticalArea = true;

            if (!initConnection())
            {
                DC.serverConnect = false;
                DC.ItemErr = "Server Not Connected";
                DC.ItemSts = false;
                DC.enterCriticalArea = false;
                return false;
            }

            try
            {
                // Ensure shared connection is open
                if (DC.mySqlConnect == null || DC.mySqlConnect.State != ConnectionState.Open)
                    DC.mySqlConnect?.Open();

                switch (func)
                {
                    case "KohaAPI_PatronNameRetreive":
                        sts = ExecutePatronNameRetrieve();
                        break;

                    case "KohaAPI_BookInformation":
                        sts = ExecuteBookInformation();
                        break;

                    case "KohaAPI_IssueFunc":
                        sts = ExecuteIssueFunc();
                        break;

                    case "KohaAPI_ReturnFunc":
                        sts = ExecuteReturnFunc();
                        break;

                    case "KohaAPI_RenewFunc":
                        sts = ExecuteRenewFunc();
                        break;

                    case "KohaAPI_FineUpdation":
                        sts = ExecuteFineUpdation();
                        break;

                    default:
                        DC.ItemErr = $"Unknown function: {func}";
                        DC.ItemSts = false;
                        sts = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "[MySqlFunctionCommit EXCEPTION] " + ex);
                DC.serverConnect = false;
                DC.ItemErr = "Server Problem";
                DC.ItemSts = false;
                sts = false;
            }
            finally
            {
                closeConnection();
                DC.enterCriticalArea = false;
            }

            return sts;
        }

        // ============================
        // 1. Patron Lookup
        // ============================

        private bool ExecutePatronNameRetrieve()
        {
            DC.ItemErr = "";
            DC.ItemSts = false;

            try
            {
                using (MySqlCommand cmd = new MySqlCommand("lookupuser", DC.mySqlConnect))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 400;
                    cmd.Parameters.Add("@p_patronid", MySqlDbType.VarChar, 32).Value = DC.dpID ?? "";
                    cmd.Parameters.Add("@p_loaneditems", MySqlDbType.VarChar, 1).Value = "Y";
                    cmd.Parameters.Add("@p_overdueitems", MySqlDbType.VarChar, 1).Value = "Y";
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        // Patron Info
                        if (dr.HasRows)
                        {
                            dr.Read();
                            DC.dpID = dr["patronid"]?.ToString() ?? "";
                            DC.userName = dr["name"]?.ToString() ?? "";
                            DC.mobileNo = dr["mobile"]?.ToString() ?? "";

                            if (!dr.IsDBNull(dr.GetOrdinal("photo")))
                                DC.tempPath = Convert.ToBase64String((byte[])dr["photo"]);
                            else
                                DC.tempPath = "";

                            DC.PatronFineAmt = dr["fine"] != DBNull.Value
   ? Convert.ToDecimal(dr["fine"]).ToString("0.##")
   : "0";
                            //   DC.PatronFineAmt = dr["fine"] != DBNull.Value ? Convert.ToInt32(dr["fine"]).ToString() : "0";
                            DC.BooksCheckedOut = dr["loaneditemscount"] != DBNull.Value ? Convert.ToInt32(dr["loaneditemscount"]) : 0;
                            DC.TotalBooksAllowed = dr["limit"]?.ToString() ?? "";
                            DC.ItemSts = true;
                        }

                        // Loaned Items
                        List<string> loanedList = new List<string>();
                        if (dr.NextResult())
                        {
                            while (dr.Read())
                            {
                                loanedList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]}");
                            }
                        }

                        // Overdue Items
                        List<string> overdueList = new List<string>();
                        if (dr.NextResult())
                        {
                            while (dr.Read())
                            {
                                //    decimal fine = dr["fine"] != DBNull.Value ? Convert.ToDecimal(dr["fine"]) : 0;
                                //    overdueList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]};/{fine}");
                                //                        decimal fine = dr["fine"] != DBNull.Value
                                //? Math.Round(Convert.ToDecimal(dr["fine"]), 2)
                                //: 0;
                                string fine = dr["fine"] != DBNull.Value
      ? Convert.ToDecimal(dr["fine"]).ToString("0.##")
      : "0";

                                overdueList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]};/{fine}");

                            }
                        }

                        // 🔹 Remove overdue items from loaned list
                        var overdueItemIds = overdueList
                            .Select(o => o.Split(";/"[0])[0])  // extract itemid from "itemid;/title;/date"
                            .ToHashSet();

                        loanedList = loanedList
                            .Where(l => !overdueItemIds.Contains(l.Split(";/"[0])[0]))
                            .ToList();

                        // Assign to DC after filtering
                        DC.IssueBookDetails = loanedList.ToArray();
                        DC.OverdueBookDetails = overdueList.ToArray();
                    }
                }

                return DC.ItemSts;
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Error: " + ex.Message;
                DC.ItemSts = false;
                DC.ErrorLogFile(DC.ERRFILELOC, "[ExecutePatronNameRetrieve] " + ex);
                return false;
            }
        }

        //private bool ExecutePatronNameRetrieve()
        //{
        //    DC.ItemErr = "";
        //    DC.ItemSts = false;

        //    try
        //    {
        //        using (MySqlCommand cmd = new MySqlCommand("lookupuser", DC.mySqlConnect))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 400;
        //            cmd.Parameters.Add("@p_patronid", MySqlDbType.VarChar, 32).Value = DC.dpID ?? "";
        //            cmd.Parameters.Add("@p_loaneditems", MySqlDbType.VarChar, 1).Value = "Y";
        //            cmd.Parameters.Add("@p_overdueitems", MySqlDbType.VarChar, 1).Value = "Y";

        //            using (MySqlDataReader dr = cmd.ExecuteReader())
        //            {
        //                // Patron Info
        //                if (dr.HasRows)
        //                {
        //                    dr.Read();
        //                    DC.dpID = dr["patronid"]?.ToString() ?? "";
        //                    DC.userName = dr["name"]?.ToString() ?? "";
        //                    DC.mobileNo = dr["mobile"]?.ToString() ?? "";

        //                    if (!dr.IsDBNull(dr.GetOrdinal("photo")))
        //                        DC.tempPath = Convert.ToBase64String((byte[])dr["photo"]);
        //                    else
        //                        DC.tempPath = "";

        //                    DC.PatronFineAmt = dr["fine"] != DBNull.Value ? Convert.ToInt32(dr["fine"]).ToString() : "0";
        //                    DC.BooksCheckedOut = dr["loaneditemscount"] != DBNull.Value ? Convert.ToInt32(dr["loaneditemscount"]) : 0;
        //                    DC.TotalBooksAllowed = dr["limit"]?.ToString() ?? "";
        //                    DC.ItemSts = true;
        //                }

        //                // Loaned Items
        //                List<string> loanedList = new List<string>();
        //                if (dr.NextResult())
        //                {
        //                    while (dr.Read())
        //                    {
        //                        loanedList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]}");
        //                    }
        //                    DC.IssueBookDetails = loanedList.ToArray();
        //                }

        //                // Overdue Items
        //                List<string> overdueList = new List<string>();
        //                if (dr.NextResult())
        //                {
        //                    while (dr.Read())
        //                    {
        //                        decimal fine = dr["fine"] != DBNull.Value ? Convert.ToDecimal(dr["fine"]) : 0;
        //                        overdueList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]};/{fine}");
        //                    }
        //                    DC.OverdueBookDetails = overdueList.ToArray();
        //                }
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[ExecutePatronNameRetrieve] " + ex);
        //        return false;
        //    }
        //}

        // ============================
        // 2. Book Info
        // ============================
        private bool ExecuteBookInformation()
        {
            DC.ItemErr = "";
            DC.ItemSts = false;

            try
            {
                using (MySqlCommand cmd = new MySqlCommand("lookupitem", DC.mySqlConnect))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 400;
                    cmd.Parameters.Add("@p_itemid", MySqlDbType.VarChar).Value = DC.ItemId ?? "";

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Check if column 'error' exists
                            bool hasErrorColumn = ColumnExists(dr, "error");

                            if (hasErrorColumn)
                            {
                                string error = dr["error"]?.ToString();
                                if (!string.IsNullOrEmpty(error))
                                {
                                    DC.ItemErr = error;
                                    DC.ItemSts = false;
                                    return false;
                                }
                            }
                            else
                            {
                                // Populate book info
                                DC.ItemId = dr["itemid"]?.ToString() ?? "";
                                DC.TitleId = dr["title"]?.ToString() ?? "";
                                DC.Location = dr["location"]?.ToString() ?? "";
                                DC.circulationStatus = dr["circulationstatus"]?.ToString() ?? "";
                                DC.ItemSts = true;
                            }
                        }
                    }
                }

                return DC.ItemSts;
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Error: " + ex.Message;
                DC.ItemSts = false;
                DC.ErrorLogFile(DC.ERRFILELOC, "[ExecuteBookInformation] " + ex);
                return false;
            }
        }

        // ============================
        // 3. Issue Book
        // ============================
        private bool ExecuteIssueFunc()
        {
            try
            {
                using (var cmd = new MySqlCommand("checkoutitem", DC.mySqlConnect))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 400;

                    // Parameters
                    cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar, 50).Value = DC.dpID;
                    cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;
                    cmd.Parameters.Add("p_issuer_id", MySqlDbType.VarChar, 50).Value = DC.Systemname;

                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Start - {DateTime.Now}] Patron: {DC.dpID}, Item: {DC.ItemId}");

                    using (var dr = cmd.ExecuteReader())
                    {
                        int resultSetIndex = 0;
                        bool gotStatus = false;

                        do
                        {
                            while (dr.Read())
                            {
                                for (int i = 0; i < dr.FieldCount; i++)
                                {
                                    string colName = dr.GetName(i);
                                    object colValue = dr.IsDBNull(i) ? "NULL" : dr.GetValue(i);
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[ResultSet {resultSetIndex}] {colName} = {colValue}");
                                }

                                if (resultSetIndex == 0)
                                {
                                    if (ColumnExists(dr, "status"))
                                    {
                                        DC.ItemErr = dr["status"]?.ToString();
                                        DC.errMsg = DC.ItemErr;
                                        gotStatus = true;
                                    }
                                    else if (ColumnExists(dr, "error"))
                                    {
                                        DC.ItemErr = dr["error"]?.ToString();
                                        DC.errMsg = DC.ItemErr;
                                        gotStatus = true;
                                    }
                                }
                                else if (resultSetIndex == 1)
                                {
                                    DC.dpID = ColumnExists(dr, "patronid") ? dr["patronid"]?.ToString() : DC.dpID;
                                    DC.userName = ColumnExists(dr, "name") ? dr["name"]?.ToString() : DC.userName;
                                    DC.ItemId = ColumnExists(dr, "itemid") ? dr["itemid"]?.ToString() : DC.ItemId;
                                    DC.TitleId = ColumnExists(dr, "title") ? dr["title"]?.ToString() : DC.TitleId;

                                    if (ColumnExists(dr, "duedate") && dr["duedate"] != DBNull.Value)
                                        DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
                                    else
                                        DC.ItemDueDate = "";
                                }
                            }

                            resultSetIndex++;
                        } while (dr.NextResult());

                        DC.ItemSts = gotStatus && !string.IsNullOrEmpty(DC.ItemErr) &&
                                     DC.ItemErr.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;

                        if (DC.ItemSts)
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Success - {DateTime.Now}] {DC.ItemErr}, DueDate: {DC.ItemDueDate}");
                        else
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Failed - {DateTime.Now}] {DC.ItemErr}");

                        return DC.ItemSts;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ItemSts = false;
                DC.ItemErr = "Error: " + ex.Message;
                DC.errMsg = DC.ItemErr;
                DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue EXCEPTION - {DateTime.Now}] {ex}");
                return false;
            }
        }

        // ============================
        // 4. Return Book
        // ============================

        private bool ExecuteReturnFunc()
        {
            try
            {
                using (var cmd = new MySqlCommand("checkinitem", DC.mySqlConnect))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 400;

                    // Parameter
                    cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;

                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Start - {DateTime.Now}] Item: {DC.ItemId}");

                    using (var dr = cmd.ExecuteReader())
                    {
                        int resultSetIndex = 0;
                        bool gotStatus = false;

                        do
                        {
                            while (dr.Read())
                            {
                                // Log entire record fields for debugging
                                for (int i = 0; i < dr.FieldCount; i++)
                                {
                                    string colName = dr.GetName(i);
                                    object colValue = dr.IsDBNull(i) ? "NULL" : dr.GetValue(i);
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[ResultSet {resultSetIndex}] {colName} = {colValue}");
                                }

                                // FIRST RESULT SET — status / error
                                if (resultSetIndex == 0)
                                {
                                    if (ColumnExists(dr, "status"))
                                    {
                                        DC.ItemErr = dr["status"]?.ToString();
                                        DC.errMsg = DC.ItemErr;
                                        gotStatus = true;
                                    }
                                    else if (ColumnExists(dr, "error"))
                                    {
                                        DC.ItemErr = dr["error"]?.ToString();
                                        DC.errMsg = DC.ItemErr;
                                        gotStatus = true;
                                    }
                                }
                                // SECOND RESULT SET — data fields
                                else if (resultSetIndex == 1)
                                {
                                    if (ColumnExists(dr, "patronid"))
                                        DC.dpID = dr["patronid"]?.ToString();

                                    if (ColumnExists(dr, "name"))
                                        DC.userName = dr["name"]?.ToString();

                                    if (ColumnExists(dr, "itemid"))
                                        DC.ItemId = dr["itemid"]?.ToString();

                                    if (ColumnExists(dr, "title"))
                                        DC.TitleId = dr["title"]?.ToString();
                                   
                                    if (ColumnExists(dr, "fine") && dr["fine"] != DBNull.Value)
                                        DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + dr["fine"].ToString();
                                    else
                                        DC.ItemDueDate = DC.dAHolder[(int)DC.dAName.AmtSpec] + ":" + "0.00";

                                    
                                }
                            }

                            resultSetIndex++;

                        } while (dr.NextResult());

                        // return result at end
                        DC.ItemSts = gotStatus && !string.IsNullOrEmpty(DC.ItemErr) &&
                                     DC.ItemErr.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;

                        if (DC.ItemSts)
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Success - {DateTime.Now}] {DC.ItemErr}, DueDate: {DC.ItemDueDate}, Patron: {DC.dpID}, Name: {DC.userName}");
                        else
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Failed - {DateTime.Now}] {DC.ItemErr}");

                        return DC.ItemSts;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Error: " + ex.Message;
                DC.ItemSts = false;
                DC.errMsg = DC.ItemErr;
                DC.ErrorLogFile(DC.ERRFILELOC, $"[Return EXCEPTION - {DateTime.Now}] {ex}");
                return false;
            }
        }

        //private bool ExecuteReturnFunc()
        //{
        //    try
        //    {
        //        using (var cmd = new MySqlCommand("checkinitem1", DC.mySqlConnect))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 400;
        //            DC.userName = "";
        //            DC.dpID = "";
        //            cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;

        //            using (var dr = cmd.ExecuteReader())
        //            {
        //                do
        //                {
        //                    while (dr.Read())
        //                    {
        //                        string message = ColumnExists(dr, "error") ? dr["error"]?.ToString()
        //                                       : ColumnExists(dr, "status") ? dr["status"]?.ToString()
        //                                       : dr[0]?.ToString();

        //                        DC.dpID = ColumnExists(dr, "patronid") ? dr["patronid"]?.ToString() : DC.dpID;
        //                        DC.userName = ColumnExists(dr, "name") ? dr["name"]?.ToString() : DC.userName;
        //                        DC.ItemId = ColumnExists(dr, "itemid") ? dr["itemid"]?.ToString() : DC.ItemId;
        //                        DC.TitleId = ColumnExists(dr, "title") ? dr["title"]?.ToString() : DC.TitleId;
        //                        DC.ItemDueDate = ColumnExists(dr, "duedate") && dr["duedate"] != DBNull.Value
        //                            ? Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd")
        //                            : DC.ItemDueDate;

        //                        DC.ItemErr = message;
        //                        DC.errMsg = message;

        //                        DC.ItemSts = !string.IsNullOrEmpty(message) &&
        //                                     message.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;

        //                        if (DC.ItemSts)
        //                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Success - {DateTime.Now}] {message}, DueDate: {DC.ItemDueDate}");
        //                        else
        //                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Failed - {DateTime.Now}] {message}");

        //                        return DC.ItemSts;
        //                    }
        //                } while (dr.NextResult());
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.errMsg = DC.ItemErr;
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"[Return EXCEPTION - {DateTime.Now}] {ex}");
        //        return false;
        //    }
        //}

        // ============================
        // 5. Renew Book
        // ============================
        private bool ExecuteRenewFunc()
        {
            try
            {
                using (var cmd = new MySqlCommand("renewitem", DC.mySqlConnect))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 400;

                    cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar, 50).Value = DC.dpID;
                    cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;
                    cmd.Parameters.Add("p_issuer_id", MySqlDbType.VarChar, 50).Value = DC.Systemname;

                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Start - {DateTime.Now}] Patron: {DC.dpID}, Item: {DC.ItemId}");

                    using (var dr = cmd.ExecuteReader())
                    {
                        int resultSetIndex = 0;
                        bool gotStatus = false;

                        do
                        {
                            while (dr.Read())
                            {
                                for (int i = 0; i < dr.FieldCount; i++)
                                {
                                    string colName = dr.GetName(i);
                                    object colValue = dr.IsDBNull(i) ? "NULL" : dr.GetValue(i);
                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[ResultSet {resultSetIndex}] {colName} = {colValue}");
                                }

                                if (resultSetIndex == 0)
                                {
                                    if (ColumnExists(dr, "status"))
                                    {
                                        DC.ItemErr = dr["status"]?.ToString();
                                        DC.errMsg = DC.ItemErr;
                                        gotStatus = true;
                                    }
                                    else if (ColumnExists(dr, "error"))
                                    {
                                        DC.ItemErr = dr["error"]?.ToString();
                                        DC.errMsg = DC.ItemErr;
                                        gotStatus = true;
                                    }
                                }
                                else if (resultSetIndex == 1)
                                {
                                    DC.dpID = ColumnExists(dr, "patronid") ? dr["patronid"]?.ToString() : DC.dpID;
                                    DC.userName = ColumnExists(dr, "name") ? dr["name"]?.ToString() : DC.userName;
                                    DC.ItemId = ColumnExists(dr, "itemid") ? dr["itemid"]?.ToString() : DC.ItemId;
                                    DC.TitleId = ColumnExists(dr, "title") ? dr["title"]?.ToString() : DC.TitleId;

                                    if (ColumnExists(dr, "duedate") && dr["duedate"] != DBNull.Value)
                                        DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
                                    else
                                        DC.ItemDueDate = "";
                                }
                            }

                            resultSetIndex++;
                        } while (dr.NextResult());

                        DC.ItemSts = gotStatus && !string.IsNullOrEmpty(DC.ItemErr) &&
                                     DC.ItemErr.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;

                        if (DC.ItemSts)
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Success - {DateTime.Now}] {DC.ItemErr}, DueDate: {DC.ItemDueDate}");
                        else
                            DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Failed - {DateTime.Now}] {DC.ItemErr}");

                        return DC.ItemSts;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ItemSts = false;
                DC.ItemErr = "Error: " + ex.Message;
                DC.errMsg = DC.ItemErr;
                DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew EXCEPTION - {DateTime.Now}] {ex}");
                return false;
            }
        }

        // ============================
        // 6. Fine Updation
        // ============================
        private bool ExecuteFineUpdation()
        {
            DC.ItemErr = "";
            DC.ItemSts = false;

            try
            {
                if (DC.dAHolder[(int)DC.dAName.FineInRemarks] == "N")
                {
                    using (var cmd = new MySqlCommand("update_kohafine_all", DC.mySqlConnect))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 400;

                        cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar, 32).Value = DC.dpID;
                        cmd.Parameters.Add("p_amount", MySqlDbType.Decimal).Value = DC.PatronFineAmt;
                        cmd.Parameters.Add("p_manager_id", MySqlDbType.VarChar, 32).Value =
       DC.Systemname;   // manager card number
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.HasRows && dr.Read())
                            {
                                string msg = dr[0]?.ToString();

                                DC.ItemSts = msg.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;
                                DC.ItemErr = DC.ItemSts ? "" : msg;
                            }
                        }
                    }
                }
                else
                {
                    using (var cmd = new MySqlCommand("update_kohafine_selected", DC.mySqlConnect))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 400;

                        cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar, 32).Value = DC.dpID;

                        cmd.Parameters.Add("p_amount", MySqlDbType.Decimal).Value = DC.PatronFineAmt;

                        cmd.Parameters.Add("p_manager_id", MySqlDbType.VarChar, 32).Value =
                            DC.Systemname;

                        cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value =
                            DC.ItemId;   // barcode

                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.HasRows && dr.Read())
                            {
                                string msg = dr[0]?.ToString();

                                DC.ItemSts = msg.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;
                                DC.ItemErr = DC.ItemSts ? "" : msg;
                            }
                        }
                    }
                }

                return DC.ItemSts;
            }
            catch (Exception ex)
            {
                DC.ItemErr = "Error: " + ex.Message;
                DC.ItemSts = false;
                DC.ErrorLogFile(DC.ERRFILELOC, "[ExecuteFineUpdation] " + ex);
                return false;
            }
        }
        //private bool ExecuteFineUpdation()
        //{
        //    DC.ItemErr = "";
        //    DC.ItemSts = false;

        //    try
        //    {
        //        using (var cmd = new MySqlCommand("update_kohafine", DC.mySqlConnect))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 400;

        //            cmd.Parameters.Add("p_cardnumber", MySqlDbType.VarChar, 32).Value = DC.dpID;
        //            cmd.Parameters.Add("p_amount", MySqlDbType.Decimal).Value = DC.PatronFineAmt;

        //            using (var dr = cmd.ExecuteReader())
        //            {
        //                if (dr.HasRows && dr.Read())
        //                {
        //                    string msg = dr[0]?.ToString();
        //                    DC.ItemSts = msg?.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;
        //                    DC.ItemErr = DC.ItemSts ? "" : msg;
        //                }
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[ExecuteFineUpdation] " + ex);
        //        return false;
        //    }
        //}

        // ============================
        // Helper method to check column
        // ============================
        private bool ColumnExists(MySqlDataReader dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
        #endregion




        //#region
        //public bool MySqlFunctionCommit1(string func)
        //{
        //    bool sts = true;
        //    DC.enterCriticalArea = true;

        //    if (!initConnection())
        //    {
        //        DC.serverConnect = false;
        //        DC.ItemErr = "Server Not Connected";
        //        DC.ItemSts = false;
        //        DC.enterCriticalArea = false;
        //        return false;
        //    }

        //    try
        //    {
        //        // Open connection if needed
        //        if (DC.mySqlConnect == null || DC.mySqlConnect.State != ConnectionState.Open)
        //            DC.mySqlConnect?.Open();

        //        switch (func)
        //        {
        //            case "KohaAPI_PatronNameRetreive":
        //                sts = ExecutePatronNameRetrieve();
        //                break;

        //            case "KohaAPI_BookInformation":
        //                sts = ExecuteBookInformation();
        //                break;

        //            case "KohaAPI_IssueFunc":
        //                sts = ExecuteIssueFunc();
        //                break;

        //            case "KohaAPI_ReturnFunc":
        //                sts = ExecuteReturnFunc();
        //                break;

        //            case "KohaAPI_RenewFunc":
        //                sts = ExecuteRenewFunc();
        //                break;

        //            case "KohaAPI_FineUpdation":
        //                sts = ExecuteFineUpdation();
        //                break;

        //            default:
        //                DC.ItemErr = $"Unknown function: {func}";
        //                DC.ItemSts = false;
        //                sts = false;
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[MySqlFunctionCommit EXCEPTION] " + ex);
        //        DC.serverConnect = false;
        //        DC.ItemErr = "Server Problem";
        //        DC.ItemSts = false;
        //        sts = false;
        //    }
        //    finally
        //    {
        //        closeConnection();
        //        DC.enterCriticalArea = false;
        //    }

        //    return sts;
        //}

        //// ============================
        //// 1. Patron Lookup
        //// ============================
        //private bool ExecutePatronNameRetrieve()
        //{
        //    DC.ItemErr = "";
        //    DC.ItemSts = false;

        //    try
        //    {
        //        using (MySqlCommand cmd = new MySqlCommand("lookupuser", DC.mySqlConnect))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 400;
        //            cmd.Parameters.Add("@p_patronid", MySqlDbType.VarChar, 32).Value = DC.dpID ?? "";
        //            cmd.Parameters.Add("@p_loaneditems", MySqlDbType.VarChar, 1).Value = "Y";
        //            cmd.Parameters.Add("@p_overdueitems", MySqlDbType.VarChar, 1).Value = "Y";

        //            using (MySqlDataReader dr = cmd.ExecuteReader())
        //            {
        //                // Patron Info
        //                if (dr.HasRows)
        //                {
        //                    dr.Read();
        //                    DC.dpID = dr["patronid"]?.ToString() ?? "";
        //                    DC.userName = dr["name"]?.ToString() ?? "";
        //                    DC.mobileNo = dr["mobile"]?.ToString() ?? "";

        //                    if (!dr.IsDBNull(dr.GetOrdinal("photo")))
        //                        DC.tempPath = Convert.ToBase64String((byte[])dr["photo"]);
        //                    else
        //                        DC.tempPath = "";

        //                    DC.PatronFineAmt = dr["fine"] != DBNull.Value ? Convert.ToInt32(dr["fine"]).ToString() : "0";
        //                    DC.BooksCheckedOut = dr["loaneditemscount"] != DBNull.Value ? Convert.ToInt32(dr["loaneditemscount"]) : 0;
        //                    DC.TotalBooksAllowed = dr["limit"]?.ToString() ?? "";
        //                    DC.ItemSts = true;
        //                }

        //                // Loaned Items
        //                List<string> loanedList = new List<string>();
        //                if (dr.NextResult())
        //                {
        //                    while (dr.Read())
        //                    {
        //                        loanedList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]}");
        //                    }
        //                    DC.IssueBookDetails = loanedList.ToArray();
        //                }

        //                // Overdue Items
        //                List<string> overdueList = new List<string>();
        //                if (dr.NextResult())
        //                {
        //                    while (dr.Read())
        //                    {
        //                        decimal fine = dr["fine"] != DBNull.Value ? Convert.ToDecimal(dr["fine"]) : 0;
        //                        overdueList.Add($"{dr["itemid"]};/{dr["title"]};/{dr["date_due"]};/{fine}");
        //                    }
        //                    DC.OverdueBookDetails = overdueList.ToArray();
        //                }
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[ExecutePatronNameRetrieve] " + ex);
        //        return false;
        //    }
        //}

        //// ============================
        //// 2. Book Info
        //// ============================
        //private bool ExecuteBookInformation()
        //{
        //    DC.ItemErr = "";
        //    DC.ItemSts = false;

        //    try
        //    {
        //        using (MySqlCommand cmd = new MySqlCommand("lookupitem", DC.mySqlConnect))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 400;
        //            cmd.Parameters.Add("@p_itemid", MySqlDbType.VarChar).Value = DC.ItemId ?? "";

        //            using (var dr = cmd.ExecuteReader())
        //            {
        //                while (dr.Read())
        //                {
        //                    // Check if column 'error' exists
        //                    bool hasErrorColumn = false;
        //                    for (int i = 0; i < dr.FieldCount; i++)
        //                    {
        //                        if (dr.GetName(i).Equals("error", StringComparison.OrdinalIgnoreCase))
        //                        {
        //                            hasErrorColumn = true;
        //                            break;
        //                        }
        //                    }

        //                    if (hasErrorColumn)
        //                    {
        //                        string error = dr["error"]?.ToString();
        //                        if (!string.IsNullOrEmpty(error))
        //                        {
        //                            DC.ItemErr = error;
        //                            DC.ItemSts = false;
        //                            return false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        // Populate book info
        //                        DC.ItemId = dr["itemid"]?.ToString() ?? "";
        //                        DC.TitleId = dr["title"]?.ToString() ?? "";
        //                        DC.Location = dr["location"]?.ToString() ?? "";
        //                        DC.circulationStatus = dr["circulationstatus"]?.ToString() ?? "";
        //                        DC.ItemSts = true;
        //                    }
        //                }
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[ExecuteBookInformation] " + ex);
        //        return false;
        //    }
        //}
        //// Helper method to check if a column exists
        //private bool ColumnExists(MySqlDataReader dr, string columnName)
        //{
        //    for (int i = 0; i < dr.FieldCount; i++)
        //    {
        //        if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
        //            return true;
        //    }
        //    return false;
        //}

        //// ============================
        //// 3. Issue Book
        //// ============================
        //// ------------------- Execute Issue -------------------
        //private bool ExecuteIssueFunc()
        //{
        //    try
        //    {
        //        using (var conn = new MySqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            using (var cmd = new MySqlCommand("checkoutitem", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandTimeout = 400;

        //                // Parameters
        //                cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar, 50).Value = DC.dpID;
        //                cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;
        //                cmd.Parameters.Add("p_issuer_id", MySqlDbType.VarChar, 50).Value = DC.Systemname;

        //                DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Start - {DateTime.Now}] Patron: {DC.dpID}, Item: {DC.ItemId}");

        //                using (var dr = cmd.ExecuteReader())
        //                {
        //                    int resultSetIndex = 0;
        //                    bool gotStatus = false;

        //                    do
        //                    {
        //                        while (dr.Read())
        //                        {
        //                            // 🔎 Log full row
        //                            for (int i = 0; i < dr.FieldCount; i++)
        //                            {
        //                                string colName = dr.GetName(i);
        //                                object colValue = dr.IsDBNull(i) ? "NULL" : dr.GetValue(i);
        //                                DC.ErrorLogFile(DC.ERRFILELOC, $"[ResultSet {resultSetIndex}] {colName} = {colValue}");
        //                            }

        //                            if (resultSetIndex == 0)
        //                            {
        //                                // First result set (status or error)
        //                                if (ColumnExists(dr, "status"))
        //                                {
        //                                    DC.ItemErr = dr["status"]?.ToString();
        //                                    DC.errMsg = DC.ItemErr;
        //                                    gotStatus = true;
        //                                }
        //                                else if (ColumnExists(dr, "error"))
        //                                {
        //                                    DC.ItemErr = dr["error"]?.ToString();
        //                                    DC.errMsg = DC.ItemErr;
        //                                    gotStatus = true;
        //                                }
        //                            }
        //                            else if (resultSetIndex == 1)
        //                            {
        //                                // Second result set (details if success)
        //                                DC.dpID = ColumnExists(dr, "patronid") ? dr["patronid"]?.ToString() : DC.dpID;
        //                                DC.userName = ColumnExists(dr, "name") ? dr["name"]?.ToString() : DC.userName;
        //                                DC.ItemId = ColumnExists(dr, "itemid") ? dr["itemid"]?.ToString() : DC.ItemId;
        //                                DC.TitleId = ColumnExists(dr, "title") ? dr["title"]?.ToString() : DC.TitleId;

        //                                if (ColumnExists(dr, "duedate") && dr["duedate"] != DBNull.Value)
        //                                {
        //                                    DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
        //                                }
        //                                else
        //                                {
        //                                    DC.ItemDueDate = "";
        //                                }
        //                            }
        //                        }

        //                        resultSetIndex++;
        //                    } while (dr.NextResult());

        //                    // ✅ Final decision based on status/error
        //                    if (gotStatus && !string.IsNullOrEmpty(DC.ItemErr) &&
        //                        DC.ItemErr.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
        //                    {
        //                        DC.ItemSts = true;
        //                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Success - {DateTime.Now}] {DC.ItemErr}, DueDate: {DC.ItemDueDate}");
        //                        return true;
        //                    }
        //                    else
        //                    {
        //                        DC.ItemSts = false;
        //                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Failed - {DateTime.Now}] {DC.ItemErr}");
        //                        return false;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemSts = false;
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.errMsg = DC.ItemErr;
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue EXCEPTION - {DateTime.Now}] {ex}");
        //        return false;
        //    }
        //}

        //private bool ExecuteReturnFunc()
        //{


        //    try
        //    {
        //        // ✅ Use a fresh connection each time
        //        using (var conn = new MySqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            using (var cmd = new MySqlCommand("checkinitem", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandTimeout = 400;

        //                // Input parameter
        //                cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;

        //                try
        //                {
        //                    using (var dr = cmd.ExecuteReader())
        //                    {
        //                        do
        //                        {
        //                            while (dr.Read())
        //                            {
        //                                // Capture status message
        //                                string message = ColumnExists(dr, "error") ? dr["error"]?.ToString()
        //                                               : ColumnExists(dr, "status") ? dr["status"]?.ToString()
        //                                               : dr[0]?.ToString();

        //                                // Capture item details if available
        //                                DC.dpID = ColumnExists(dr, "patronid") ? dr["patronid"]?.ToString() : DC.dpID;
        //                                DC.userName = ColumnExists(dr, "name") ? dr["name"]?.ToString() : DC.userName;
        //                                DC.ItemId = ColumnExists(dr, "itemid") ? dr["itemid"]?.ToString() : DC.ItemId;
        //                                DC.TitleId = ColumnExists(dr, "title") ? dr["title"]?.ToString() : DC.TitleId;
        //                                DC.ItemDueDate = ColumnExists(dr, "duedate") && dr["duedate"] != DBNull.Value
        //                                    ? Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd")
        //                                    : DC.ItemDueDate;

        //                                DC.ItemErr = message;
        //                                DC.errMsg = message;

        //                                // Check success
        //                                if (!string.IsNullOrEmpty(message) && message.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
        //                                {
        //                                    DC.ItemSts = true;
        //                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Success - {DateTime.Now}] {message}, DueDate: {DC.ItemDueDate}");
        //                                    return true;
        //                                }
        //                                else
        //                                {
        //                                    DC.ItemSts = false;
        //                                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Return Failed - {DateTime.Now}] {message}");
        //                                    return false;
        //                                }
        //                            }
        //                        } while (dr.NextResult());
        //                    }
        //                }
        //                catch (MySqlException exReader)
        //                {
        //                    // Fallback if ExecuteReader fails
        //                    DC.ErrorLogFile(DC.ERRFILELOC, $"[Return ExecuteReader failed, fallback to ExecuteNonQuery] Error Number: {exReader.Number}, Message: {exReader.Message}");

        //                    int affected = cmd.ExecuteNonQuery();
        //                    DC.ItemSts = affected > 0;
        //                    DC.ItemErr = DC.ItemSts ? "Successfully returned (no message returned)." : "Procedure executed but no rows affected.";
        //                    DC.errMsg = DC.ItemErr;
        //                    return DC.ItemSts;
        //                }
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (MySqlException ex)
        //    {
        //        DC.ItemErr = "MySQL Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.errMsg = DC.ItemErr;
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"[Return MySQL Exception - {DateTime.Now}] {ex}");
        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.errMsg = DC.ItemErr;
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"[Return EXCEPTION - {DateTime.Now}] {ex}");
        //        return false;
        //    }
        //}

        //private bool ExecuteRenewFunc()
        //{
        //    try
        //    {
        //        using (var conn = new MySqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            using (var cmd = new MySqlCommand("renewitem", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandTimeout = 400;

        //                // Parameters
        //                cmd.Parameters.Add("p_patronid", MySqlDbType.VarChar, 50).Value = DC.dpID;
        //                cmd.Parameters.Add("p_itemid", MySqlDbType.VarChar, 50).Value = DC.ItemId;
        //                cmd.Parameters.Add("p_issuer_id", MySqlDbType.VarChar, 50).Value = DC.Systemname;

        //                DC.ErrorLogFile(DC.ERRFILELOC, $"[Issue Start - {DateTime.Now}] Patron: {DC.dpID}, Item: {DC.ItemId}");

        //                using (var dr = cmd.ExecuteReader())
        //                {
        //                    int resultSetIndex = 0;
        //                    bool gotStatus = false;

        //                    do
        //                    {
        //                        while (dr.Read())
        //                        {
        //                            // 🔎 Log full row
        //                            for (int i = 0; i < dr.FieldCount; i++)
        //                            {
        //                                string colName = dr.GetName(i);
        //                                object colValue = dr.IsDBNull(i) ? "NULL" : dr.GetValue(i);
        //                                DC.ErrorLogFile(DC.ERRFILELOC, $"[ResultSet {resultSetIndex}] {colName} = {colValue}");
        //                            }

        //                            if (resultSetIndex == 0)
        //                            {
        //                                // First result set (status or error)
        //                                if (ColumnExists(dr, "status"))
        //                                {
        //                                    DC.ItemErr = dr["status"]?.ToString();
        //                                    DC.errMsg = DC.ItemErr;
        //                                    gotStatus = true;
        //                                }
        //                                else if (ColumnExists(dr, "error"))
        //                                {
        //                                    DC.ItemErr = dr["error"]?.ToString();
        //                                    DC.errMsg = DC.ItemErr;
        //                                    gotStatus = true;
        //                                }
        //                            }
        //                            else if (resultSetIndex == 1)
        //                            {
        //                                // Second result set (details if success)
        //                                DC.dpID = ColumnExists(dr, "patronid") ? dr["patronid"]?.ToString() : DC.dpID;
        //                                DC.userName = ColumnExists(dr, "name") ? dr["name"]?.ToString() : DC.userName;
        //                                DC.ItemId = ColumnExists(dr, "itemid") ? dr["itemid"]?.ToString() : DC.ItemId;
        //                                DC.TitleId = ColumnExists(dr, "title") ? dr["title"]?.ToString() : DC.TitleId;

        //                                if (ColumnExists(dr, "duedate") && dr["duedate"] != DBNull.Value)
        //                                {
        //                                    DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
        //                                }
        //                                else
        //                                {
        //                                    DC.ItemDueDate = "";
        //                                }
        //                            }
        //                        }

        //                        resultSetIndex++;
        //                    } while (dr.NextResult());

        //                    // ✅ Final decision based on status/error
        //                    if (gotStatus && !string.IsNullOrEmpty(DC.ItemErr) &&
        //                        DC.ItemErr.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0)
        //                    {
        //                        DC.ItemSts = true;
        //                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Success - {DateTime.Now}] {DC.ItemErr}, DueDate: {DC.ItemDueDate}");
        //                        return true;
        //                    }
        //                    else
        //                    {
        //                        DC.ItemSts = false;
        //                        DC.ErrorLogFile(DC.ERRFILELOC, $"[Renew Failed - {DateTime.Now}] {DC.ItemErr}");
        //                        return false;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemSts = false;
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.errMsg = DC.ItemErr;
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"[RENEW EXCEPTION - {DateTime.Now}] {ex}");
        //        return false;
        //    }
        //}

        //private bool ExecuteFineUpdation()
        //{
        //    DC.ItemErr = "";
        //    DC.ItemSts = false;

        //    try
        //    {
        //        using (var cmd = new MySqlCommand("update_kohafine", DC.mySqlConnect))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandTimeout = 400;

        //            cmd.Parameters.Add("p_cardnumber", MySqlDbType.VarChar, 32).Value = DC.dpID;
        //            cmd.Parameters.Add("p_amount", MySqlDbType.Decimal).Value = DC.PatronFineAmt;

        //            using (var dr = cmd.ExecuteReader())
        //            {
        //                if (dr.HasRows && dr.Read())
        //                {
        //                    string msg = dr[0]?.ToString();
        //                    DC.ItemSts = msg?.IndexOf("Successfully", StringComparison.OrdinalIgnoreCase) >= 0;
        //                    DC.ItemErr = DC.ItemSts ? "" : msg;
        //                }
        //            }
        //        }

        //        return DC.ItemSts;
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ItemErr = "Error: " + ex.Message;
        //        DC.ItemSts = false;
        //        DC.ErrorLogFile(DC.ERRFILELOC, "[ExecuteFineUpdation] " + ex);
        //        return false;
        //    }
        //}

        //#endregion
        // Function which does MySqlL1tion
        public bool MySqlFunction(string query, string func)
        {
            bool sts = true;
            try
            {
                if (func == "SelectFunc")
                {
                    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(query, DC.mySqlConnect);
                    mySqlDataAdapter.Fill(DC.ds);
                    return true;
                }
                else if (func == "SelectPhotoDetails")
                {
                    using (var command = new MySqlCommand(query, DC.mySqlConnect))
                    {
                        // DC.ErrorLogFile(DC.ERRFILELOC,"photo" +  query);
                        byte[] reader = (byte[])command.ExecuteScalar();
                        if (reader != null)
                        {
                            using (FileStream fs = new FileStream(DC.tempPath + "test.jpg", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                            {
                                fs.Write(reader, 0, reader.Length);
                                fs.Close();
                            }
                            DC.Sqlsts = true;
                        }
                        else
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "EcoMy1006:");
                            DC.Sqlsts = false;
                        }
                    }
                }
                else
                {
                    //Execute command
                    using (var command = new MySqlCommand(query, DC.mySqlConnect))
                    {
                        // Execute Reader
                        var reader = command.ExecuteReader();
                        // If insert, check if records are affected
                        if (func == "Insert")
                        {
                            if (reader.RecordsAffected == 1)
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                        }
                        else if (func == "SelectDataBaseBioSpec")
                        {
                            bool isNumeric = false;
                            string s, p = null;
                            int icntr = 0;
                            int n = 0;
                            if (reader.HasRows)
                            {
                                while (reader.Read() && icntr < DC.noOfUsers)
                                {
                                    s = null;
                                    if (!reader.IsDBNull(0))
                                    {
                                        s = reader.GetString(0);
                                        if (s == String.Empty || s.Length > 2048 || s.Length < 2048)
                                        {
                                            DC.DBTemplateSizeK[icntr] = 0;
                                            if (!reader.IsDBNull(2))
                                            {
                                                DC.DBCardNo[icntr] = reader.GetString(2);
                                            }
                                        }
                                        else
                                        {
                                            try
                                            {

                                                DC.DBTemplateK[icntr] = Util.StringToByteArray(s);
                                                if (!reader.IsDBNull(1))
                                                {
                                                    p = reader.GetString(1);
                                                    isNumeric = int.TryParse(p, out n);
                                                    if (isNumeric == true)
                                                    {
                                                        DC.DBTemplateSizeK[icntr] = n;
                                                    }
                                                }
                                                if (!reader.IsDBNull(2))
                                                {
                                                    DC.DBCardNo[icntr] = reader.GetString(2);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                DC.DBTemplateK[icntr] = new byte[1024];
                                                DC.DBTemplateSizeK[icntr] = 0;
                                                DC.DBCardNo[icntr] = "";
                                                string temp = "";
                                                if (!reader.IsDBNull(2))
                                                {
                                                    temp = reader.GetString(2);
                                                }
                                                DC.ErrorLogFile(DC.ERRFILELOC, "EBio:" + s + "-" + "\n CardNumber" + temp + ex.ToString());
                                            }
                                        }
                                    }
                                    icntr++;
                                }
                            }
                        }
                        else if (func == "SelectDataBaseCount")
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(0))
                                    {
                                        try
                                        {
                                            DC.noOfUsers = reader.GetInt32(0);
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }
                            }
                        }

                        // If select password
                        else if (func == "SelectIssBookDet")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                string s = "";
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if (!reader.IsDBNull(0))
                                    {
                                        s += reader.GetString(0) + ";";// Get the password, category and card number
                                    }
                                }
                                DC.IssueBookDetails = s.Substring(0, s.Length - 1).Split(';');
                            }
                        }
                        // If select password
                        else if (func == "SelectODueBookDet")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                string s = "";
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if (!reader.IsDBNull(0))
                                    {
                                        s += reader.GetString(0) + ";";// Get the password, category and card number
                                    }
                                }
                                DC.OverdueBookDetails = s.Substring(0, s.Length - 1).Split(';');
                            }
                        }
                        // If select password
                        else if (func == "SelectComb")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if ((!reader.IsDBNull(0)) && (!reader.IsDBNull(1)) && (!reader.IsDBNull(2)) && (!reader.IsDBNull(3)))
                                    {
                                        // Get the password, category and card number
                                        DC.dpID = reader.GetString(0);
                                        DC.userName = reader.GetString(1);
                                        DC.userType = reader.GetInt32(2);
                                        DC.dpID1 = reader.GetString(3);
                                    }
                                }
                            }
                        }
                        else if (func == "SelectTitle")
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(0))
                                    {
                                        DC.TitleId = reader.GetString(0);
                                    }
                                }
                            }
                        }
                        else if (func == "SelectMob")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if (!reader.IsDBNull(0))
                                    {
                                        // Get the password, category and card number
                                        DC.mobileNo = reader.GetString(0);
                                    }
                                }
                            }
                        }
                        else if (func == "SelectRoutine")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if (!reader.IsDBNull(0))
                                    {
                                        // Get the password, category and card number
                                        DC.patronEligible = reader.GetString(0);
                                    }
                                }
                            }
                        }
                        else if (func == "SelectStsTitBook")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Re
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if ((!reader.IsDBNull(0)) && (!reader.IsDBNull(1)))
                                    {
                                        // Get the password, category and card number
                                        DC.BookStatus2 = reader.GetInt16(0);
                                        DC.TitleId = reader.GetString(1);
                                    }
                                }
                            }
                        }
                        else if (func == "OnlineStsChk")
                        {

                        }
                        else if (func == "PatronNameRetreive")
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(0))
                                    {
                                        DC.userName = reader.GetString(0);
                                    }
                                }
                            }
                        }
                        else if (func == "SelectDeptDegn")
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(0) && !reader.IsDBNull(1))
                                    {
                                        DC.otherDetails[0] = reader.GetString(0);
                                        DC.otherDetails[1] = reader.GetString(1);
                                    }
                                }
                            }
                        }
                        else if (func == "SelectCard")
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(0))
                                    {
                                        DC.dpID = reader.GetString(0);
                                    }
                                }
                            }
                            else
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, "card" + "No Rows");
                            }
                        }
                        else if (func == "SelectCountFunc")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if (!reader.IsDBNull(0))
                                    {
                                        DC.cntDb = reader.GetString(0);
                                    }
                                }
                            }
                        }
                        // else if func is delete, check if the records are affected
                        else if (func == "Delete")
                        {
                            if (reader.RecordsAffected == 1)
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                        }
                        else if (func == "Update")
                        {
                            if ((reader.RecordsAffected != -1) && (reader.RecordsAffected != 0))
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                        }
                        else if (func == "SelectPresent")
                        {
                            if (reader.HasRows)
                                DC.Sqlsts = false;
                            else
                                DC.Sqlsts = true;
                        }
                        // ics database
                        else if (func == "SelectPassword")
                        {
                            // Check if the reader has rows
                            if (reader.HasRows)
                            {
                                // Then Read
                                while (reader.Read())
                                {
                                    // Check if Database is not null
                                    if ((!reader.IsDBNull(0)) && (!reader.IsDBNull(1)) && (!reader.IsDBNull(2)))
                                    {
                                        // Get the password, category and card number
                                        DC.passwordDB = reader.GetString(0);
                                        DC.categoryDB = reader.GetUInt64(1);
                                        DC.cardnumberDB = reader.GetString(2);
                                    }
                                }
                            }
                        }
                       

                        reader.Close();
                    }
                }
            }
            // Catch if any exception
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EcoMy1004:" + ex.ToString() + query + " - " + func);
                closeConnection();
                initConnection();
                sts = false;
            }
            return sts;
        }
        public bool UpdateManualDueDate(string patronID, string accNo, string dueDate)
        {
            bool sts = true;
            DC.enterCriticalArea = true;
            if (initConnection())
            {
                MySqlTransaction trans = DC.mySqlConnect.BeginTransaction();
                try
                {
                    MySqlCommand cmd = new MySqlCommand("SP_UpdateDueDate", DC.mySqlConnect, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_cardnumber", patronID);
                    cmd.Parameters.AddWithValue("p_barcode", accNo);
                    cmd.Parameters.AddWithValue("p_due_date", dueDate);

                    MySqlParameter p_status = new MySqlParameter("p_status", MySqlDbType.VarChar);
                    p_status.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(p_status);

                    MySqlParameter p_message = new MySqlParameter("p_message", MySqlDbType.VarChar);
                    p_message.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(p_message);

                    cmd.ExecuteNonQuery();

                    if (p_status.Value.ToString() == "SUCCESS")
                    {
                        trans.Commit();
                        sts = true;
                    }
                    else
                    {
                        trans.Rollback();
                        sts = false;
                    }
                }
                catch (Exception e)
                {
                    trans.Rollback();
                    DC.ErrorLogFile(DC.ERRFILELOC, "ServerProb" + e.ToString());
                    DC.serverConnect = false;
                    DC.ItemErr = "Server Problem";
                    DC.ItemSts = false;
                    sts = false;
                }
                finally
                {
                    closeConnection();
                    DC.enterCriticalArea = false;
                }
            }
            else
            {
                DC.serverConnect = false;
                DC.ItemErr = "Server Not Connected";
                DC.ItemSts = false;
                sts = false;
                DC.enterCriticalArea = false;
            }
            return sts;
        }


        // Put this class somewhere accessible in your project, e.g., Models folder or the same namespace
        public class LoanItem
        {
            public string ItemId { get; set; }
            public string Title { get; set; }
            public DateTime DueDate { get; set; }
        }

    }
}



//else if (func == "Nirmals_PatronNameRetreive")
//{
//    MySqlCommand cmd = new MySqlCommand("lookupuser", DC.mySqlConnect);
//    cmd.CommandType = CommandType.StoredProcedure;

//    cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
//    cmd.Parameters.Add("@in_loaneditems", MySqlDbType.VarChar).Value = "Y";
//    cmd.Parameters.Add("@in_overdueitems", MySqlDbType.VarChar).Value = "Y";

//    using (MySqlDataReader dr = cmd.ExecuteReader())
//    {
//        // First Result Set: Patron Info or Error
//        if (dr.HasRows)
//        {
//            while (dr.Read())
//            {
//                // Check if the 'error' column exists in this result set
//                bool hasErrorColumn = false;
//                for (int i = 0; i < dr.FieldCount; i++)
//                {
//                    if (dr.GetName(i).Equals("error", StringComparison.OrdinalIgnoreCase))
//                    {
//                        hasErrorColumn = true;
//                        break;
//                    }
//                }

//                if (hasErrorColumn)
//                {
//                    string error = dr["error"]?.ToString().Trim();
//                    if (!string.IsNullOrEmpty(error))
//                    {
//                        DC.ItemErr = error;
//                        DC.ItemSts = false;
//                        sts = false;
//                        return false; // Exit processing if error is found
//                    }
//                }
//                else
//                {
//                    // No error, read patron details
//                    DC.dpID = dr["patronid"].ToString();
//                    DC.userName = dr["name"].ToString();
//                    DC.Department = dr["department"].ToString();
//                    DC.mobileNo = dr["mobile"].ToString();
//                    DC.PhotoShow = (DC.tempPath = dr["photo"].ToString()) != "" ? true : false;

//                    decimal fineDecimal = Convert.ToDecimal(dr["fine"]);
//                    int fineInt = (int)fineDecimal;
//                    DC.PatronFineAmt = fineInt.ToString();

//                    DC.BooksCheckedOut = Convert.ToInt32(dr["loaneditemscount"]);
//                    DC.TotalBooksAllowed = dr["limit"].ToString();
//                    DC.ItemSts = true;
//                }
//            }

//            // Second Result Set: Loaned Items
//            if (dr.NextResult())
//            {
//                var tempList = new List<string>();
//                while (dr.Read())
//                {
//                    string itemId = dr["itemid"].ToString();
//                    string title = dr["title"].ToString();
//                    string dueDate = dr["duedate"].ToString();
//                    tempList.Add($"{itemId};{title};{dueDate}");
//                }
//                DC.IssueBookDetails = tempList.ToArray();
//            }

//            // Third Result Set: Overdue Items
//            if (dr.NextResult())
//            {
//                var tempList = new List<string>();
//                while (dr.Read())
//                {
//                    string itemId = dr["itemid"].ToString();
//                    string title = dr["title"].ToString();
//                    string dueDate = dr["duedate"].ToString();
//                    decimal fineDecimal = Convert.ToDecimal(dr["bfine"]);
//                    int fineInt = (int)fineDecimal;
//                    tempList.Add($"{itemId};{title};{dueDate};{fineInt}");
//                }
//                DC.OverdueBookDetails = tempList.ToArray();
//            }
//        }
//    }
//}

//else if (func == "Nirmals_PatronNameRetreive")
////else if (func == "GetPaymentDetails")
//{
//    MySqlCommand cmd = new MySqlCommand("lookupuser", DC.mySqlConnect);
//    cmd.CommandType = CommandType.StoredProcedure;

//    cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
//    cmd.Parameters.Add("@in_loaneditems", MySqlDbType.VarChar).Value = "Y"; // Set to "Y" to get loaned items
//    cmd.Parameters.Add("@in_overdueitems", MySqlDbType.VarChar).Value = "Y"; // Set to "Y" to get overdue items

//    using (MySqlDataReader dr = cmd.ExecuteReader())
//    {
//        // First Result Set: Patron Info
//        if (dr.HasRows)
//        {
//            while (dr.Read())
//            {//+		e	{"Could not find specified column in results: error"}	System.Exception {System.IndexOutOfRangeException}

//                string error = dr["error"]?.ToString().Trim();

//                if (!string.IsNullOrEmpty(error))
//                {
//                    // Handle the error, for example:
//                    DC.ItemErr = error; // "User expired"
//                    DC.ItemSts = false;
//                    sts = false;
//                    //    continue; // Skip further processing for this record
//                }

//                else
//                {
//                    DC.dpID = dr["patronid"].ToString();
//                    DC.userName = dr["name"].ToString();
//                    DC.Department = dr["department"].ToString();
//                    DC.mobileNo = dr["mobile"].ToString();
//                    DC.PhotoShow = (DC.tempPath = dr["photo"].ToString()) != "" ? true : false;
//                    //DC.PatronFineAmt = dr["fine"].ToString();
//                    decimal fineDecimal = Convert.ToDecimal(dr["fine"]);
//                    int fineInt = (int)fineDecimal;  // This will remove the decimal part
//                    DC.PatronFineAmt = fineInt.ToString();

//                    DC.BooksCheckedOut = Convert.ToInt32(dr["loaneditemscount"]);
//                    DC.TotalBooksAllowed = dr["limit"].ToString();
//                }
//            }

//            // Move to the Second Result Set: Loaned Items
//            if (dr.NextResult())
//            {
//                var tempList = new List<string>();
//                while (dr.Read())
//                {
//                    string itemId = dr["itemid"].ToString();
//                    string title = dr["title"].ToString();
//                    string dueDate = dr["duedate"].ToString();

//                    tempList.Add($"{itemId};{title};{dueDate}");
//                }
//                DC.IssueBookDetails = tempList.ToArray();
//            }

//            // Move to the Second Result Set: Loaned Items
//            if (dr.NextResult())
//            {
//                var tempList = new List<string>();
//                while (dr.Read())
//                {
//                    string itemId = dr["itemid"].ToString();
//                    string title = dr["title"].ToString();
//                    string dueDate = dr["duedate"].ToString();
//                    //  string fine = dr["bfine"].ToString();
//                    decimal fineDecimal = Convert.ToDecimal(dr["bfine"]);
//                    int fineInt = (int)fineDecimal;  // This will remove the decimal part
//                                                     //  DC.PatronFineAmt = fineInt.ToString();
//                    tempList.Add($"{itemId};{title};{dueDate};{fineInt}");
//                }
//                DC.OverdueBookDetails = tempList.ToArray();
//            }
//        }

//    }
//}



//if (func == "Nirmals_RenewFunc")
//{
//    using (MySqlCommand cmd = new MySqlCommand("renewitem", DC.mySqlConnect))
//    {
//        cmd.CommandType = CommandType.StoredProcedure;

//        // Set input parameters
//        cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
//        cmd.Parameters.Add("@in_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

//        using (MySqlDataReader dr = cmd.ExecuteReader())
//        {
//            // 1st Result Set: Message (success or error)
//            if (dr.HasRows)
//            {
//                if (dr.Read())
//                {
//                    DC.errMsg = dr["Message"]?.ToString().Trim();
//                }
//            }
//            else
//            {
//                // No message returned, unknown error
//                DC.ErrorLogFile(DC.ERRFILELOC, "ENirmalFM10006: No response from stored procedure.");                                   
//                //DC.errMsg = "No response from stored procedure.";
//            }

//            // Check message and proceed accordingly
//            if (DC.errMsg == "Item Renewed Successfully")
//            {
//                // Move to next result set: patron and item details
//                if (dr.NextResult() && dr.HasRows)
//                {
//                    if (dr.Read())
//                    {
//                        DC.dpID = dr["patronid"].ToString();
//                        DC.userName = dr["name"].ToString();
//                        DC.ItemId = dr["itemid"].ToString();
//                        DC.TitleId = dr["title"].ToString();
//                        DC.ItemDueDate = Convert.ToDateTime(dr["duedate"]).ToString("yyyy-MM-dd");
//                        DC.ItemSts = true;
//                    }
//                    else
//                    {
//                        // No details returned, treat as error
//                        DC.ItemSts = false;
//                        DC.ErrorLogFile(DC.ERRFILELOC, "ENirmalFM10007: No renewal details found.");

//                      //  DC.ItemErr = "No renewal details found.";
//                    }
//                }
//                else
//                {
//                    DC.ItemSts = false;
//                    DC.ErrorLogFile(DC.ERRFILELOC, "ENirmalFM10008: No renewal details returned.");

//                    //DC.ItemErr = "No renewal details returned.";
//                }
//            }
//            else
//            {
//                // Failure cases - map error messages properly
//                DC.ItemSts = false;
//                switch (DC.errMsg)
//                {
//                    case "Invalid User":
//                    case "User Expired":
//                    case "Item Invalid":
//                    case "Item Not Checked Out":
//                    case "User has a fine. Please check with the library staff.":
//                    case "No Renewal Allowed":
//                    case "Renewal Limit Reached":
//                        DC.ItemErr = DC.errMsg;
//                        break;
//                    default:
//                        DC.ItemErr = "Unknown error occurred during renewal.";
//                        break;
//                }
//            }
//        }
//    }
//}

//else if (func == "Nirmals_IssueFunc")
//{
//    MySqlCommand cmd = new MySqlCommand("checkoutitem", DC.mySqlConnect);
//    cmd.CommandType = CommandType.StoredProcedure;
//    cmd.Parameters.Add("@in_patronid", MySqlDbType.VarChar).Value = DC.dpID;
//    cmd.Parameters.Add("@in_itemid", MySqlDbType.VarChar).Value = DC.ItemId;

//    using (MySqlDataReader dr = cmd.ExecuteReader())
//    {
//        // First Result Set: Book Info or Error
//        if (dr.HasRows)
//        {
//            while (dr.Read())
//            {
//                string error = dr["Error"]?.ToString().Trim();

//                if (!string.IsNullOrEmpty(error))
//                {
//                    DC.ItemErr = error;  // e.g., "Book not present"
//                    DC.ItemSts = false;
//                    sts = false;
//                    return false;
//                }

//                // No error – fill book info
//                DC.ItemId = dr["itemid"].ToString();
//                DC.TitleId = dr["title"].ToString();
//                DC.Location = dr["location"].ToString();
//                DC.circulationStatus = dr["circulationstatus"].ToString();
//                DC.ItemSts = true;
//            }
//        }
//    }
//}