using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class JSSLibSoft : InterConnectivity
    {
        private string link = DC.dAHolder[(int)DC.dAName.SIP].Split('*')[1]; //http://172.16.22.165/libsoftapi/
        public void logdata()
        {

        }
        public bool ServerConnection()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1001:" + e.ToString());
                return false;
            }
        }

        public bool OnlineStsCheck()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1002:" + e.ToString());
                return false;
            }
        }

        public bool PatronBaseRetrieve()
        {
            return new JSSLibSoftL1().PostApi("lookupuser");
        }
        public bool AuthenticateTrans()
        {
            string renewalMode = DC.dAHolder[(int)DC.dAName.RenewalMode];

            DC.ErrorLogFile(DC.ERRFILELOC,
                $"renewalmode: {renewalMode} Fine: {DC.PatronFineAmt} Renewcheck: {DC.RenewCheck}");

            // 🔹 COMMON fine parsing
            string fineText = (DC.PatronFineAmt ?? "")
                .Replace("Rs.", "")
                .Replace("Rs:", "")
                .Replace("₹", "")
                .Trim();

            string status = DC.ItemStatusMap.ContainsKey(DC.ItemId)
    ? DC.ItemStatusMap[DC.ItemId]
    : "";

            decimal.TryParse(fineText, out decimal fine);

            // ================= FUNCTIONALITY 0 =================
            if (DC.Functionality == 0)
            {
                if (renewalMode == "M" && DC.RenewCheck)
                {
                    // ✅ Renewal → must be issued
                    if (!status.Equals("issued", StringComparison.OrdinalIgnoreCase))
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Renewal allowed only for issued books";
                        return false;
                    }

                    //if (fine > 0)
                    decimal fine1 = 0;

                    if (DC.ItemFineMap.ContainsKey(DC.ItemId))
                    {
                        fine1 = DC.ItemFineMap[DC.ItemId];
                    }

                    DC.ErrorLogFile(DC.ERRFILELOC, $"AuthTransReturn:Item:{DC.ItemId} Fine:{fine1}");

                    if (fine1 > 0)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = $"Renew Blocked - Pending fine: {fine}";
                        return false;
                    }

                    return new JSSLibSoftL1().PostApi("renewitem");
                }
                else
                {
                    // ✅ Checkout → must NOT be issued
                    if (status.Equals("issued", StringComparison.OrdinalIgnoreCase))
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book is already issued";
                        return false;
                    }

                    return new JSSLibSoftL1().PostApi("checkoutitem");
                }
            }

            // ================= FUNCTIONALITY 1 (Check-in) =================
            else if (DC.Functionality == 1) // Check-in
            {
                decimal fine1 = 0;

                if (DC.ItemFineMap.ContainsKey(DC.ItemId))
                {
                    fine1 = DC.ItemFineMap[DC.ItemId];
                }

                DC.ErrorLogFile(DC.ERRFILELOC, $"AuthTransReturn:Item:{DC.ItemId} Fine:{fine1}");

                if (fine1 > 0)
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Check-in blocked. Book has fine: " + fine1;
                    return false;
                }

                return new JSSLibSoftL1().PostApi("checkinitem");
            }

            // ================= FUNCTIONALITY 3 (Auto Renew) =================
            else if (DC.Functionality == 3)
            {
                if (fine > 0)
                {
                    DC.ItemSts = false;
                    DC.ItemErr = $"Renew Blocked - Pending fine: {fine}";
                    return false;
                }

                return new JSSLibSoftL1().PostApi("renewitem");
            }

            return true;
        }
        //public bool AuthenticateTrans()
        //{

        //    if (DC.Functionality == 0)
        //    {
        //        string renewalMode = DC.dAHolder[(int)DC.dAName.RenewalMode];

        //        // Debug log
        //        DC.ErrorLogFile(DC.ERRFILELOC,
        //            "renewalmode: " + renewalMode +
        //            " Fine: " + DC.PatronFineAmt +
        //            " Renewcheck: " + DC.RenewCheck);

        //        if (renewalMode == "M" && DC.RenewCheck)
        //        {
        //            // 🔴 BLOCK before API call
        //            if (DC.circulationStatus.Equals("issued", StringComparison.OrdinalIgnoreCase))
        //            {
        //                DC.ItemSts = false;
        //                DC.ItemErr = "Book is already issued";
        //                return false;
        //            }
        //            // Clean fine amount (remove Rs., Rs:, ₹ etc.)
        //            string fineText = DC.PatronFineAmt?
        //                .Replace("Rs.", "")
        //                .Replace("Rs:", "")
        //                .Replace("₹", "")
        //                .Trim();
        //            DC.ErrorLogFile(DC.ERRFILELOC,
        //            "finetext: " + fineText);
        //            //( 15/04/2026 11:14:07 AM ) - renewalmode: M Fine: Rs.175 Renewcheck: True
        //           // (15 / 04 / 2026 11:14:07 AM ) -finetext: 175
        //            // Parse and validate fine
        //            if (decimal.TryParse(fineText, out decimal fine) && fine > 0)
        //            {
        //                DC.ItemSts = false;
        //                DC.errMsg = $"Renew Blocked - Pending fine: {fine}. Please clear dues.";
        //                DC.ItemErr = DC.errMsg;
        //                return false;
        //            }

        //            // Proceed with renewal
        //            return new JSSLibSoftL1().PostApi("renewitem");
        //        }
        //        else
        //        {
        //            // 🔴 BLOCK before API call
        //            if (DC.circulationStatus.Equals("issued", StringComparison.OrdinalIgnoreCase))
        //            {
        //                DC.ItemSts = false;
        //                DC.ItemErr = "Book is already issued";
        //                return false;
        //            }

        //            // Proceed with checkout
        //            return new JSSLibSoftL1().PostApi("checkoutitem");
        //        }
        //        //      //    return new JSSLibSoftL1().PostApi("checkoutitem");
        //        //      //}
        //        //      string renewalMode = DC.dAHolder[(int)DC.dAName.RenewalMode];
        //        //      //if (DC.dAHolder[(int)DC.dAName.RenewalMode] == "M" && DC.RenewCheck == true)
        //        //      //{
        //        //      DC.ErrorLogFile(DC.ERRFILELOC, "renewalmode" + renewalMode + " Fine: " + DC.PatronFineAmt +" Renewcheck: " + DC.RenewCheck);
        //        ////  renewalmodeMFine: Rs.175
        //        //      if (renewalMode == "M" && DC.RenewCheck == true)
        //        //          {
        //        //              if (decimal.TryParse(DC.PatronFineAmt, out decimal fine) && fine > 0)
        //        //              {
        //        //                  DC.ItemSts = false;
        //        //                  DC.errMsg = $"Renew Blocked - Pending fine: {fine}. Please clear dues.";
        //        //                  return false;
        //        //              }
        //        //              return new JSSLibSoftL1().PostApi("renewitem");
        //        //      }
        //        //      else
        //        //      {
        //        //          return new JSSLibSoftL1().PostApi("checkoutitem");

        //        //      }
        //    }
        //    else if (DC.Functionality == 1) // Check-in
        //    {
        //        decimal fine = 0;
        //        decimal.TryParse(DC.BookFine?.Replace("Rs.", ""), out fine);
        //        DC.ErrorLogFile(DC.ERRFILELOC, $"AuthTransReturn:BookFine:{fine}");
        //        if (fine > 0)
        //        {
        //            DC.ItemSts = false;
        //            DC.ItemErr = "Check-in blocked. Book has fine: " + DC.BookFine;
        //            DC.ErrorLogFile(DC.ERRFILELOC, $"AuthTransReturn:BookFineErr:{DC.ItemErr}");
        //            return false; // ✅ BLOCK BEFORE API CALL
        //        }

        //        return new JSSLibSoftL1().PostApi("checkinitem");
        //    }
        //    //else if (DC.Functionality == 1)
        //    //{
        //    //    return new JSSLibSoftL1().PostApi("checkinitem");
        //    //}
        //    else if (DC.Functionality == 3)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "renew" + DC.Functionality + "Fine: " + DC.PatronFineAmt);
        //        if (decimal.TryParse(DC.PatronFineAmt, out decimal fine) && fine > 0)
        //        {
        //            DC.ItemSts = false;
        //            DC.errMsg = $"Renew Blocked - Pending fine: {fine}. Please clear dues.";
        //            DC.ItemErr = DC.errMsg;
        //            return false;
        //        }
        //        return new JSSLibSoftL1().PostApi("renewitem");
        //    }
        //    return true;

        //}

        public bool CheckAFI()
        {
            DC.Functionality = 1;
            bool sts = AuthenticateTrans();
            DC.Functionality = 0;
            return sts;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {

        }

        public bool ItemInformation()
        {
            return new JSSLibSoftL1().PostApi("lookupitem");
        }

        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');
                DC.ItemId = temp[0];
                DC.TitleId = temp[2];
                DC.ItemDueDate = temp[1];
                DC.ItemSts = true;
                return true;
            }
            catch (Exception e)
            {
                return false;

            }
        }

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                if (string.IsNullOrEmpty(itemId))
                    return false;

                string[] temp = itemId.Split(';');

                if (temp.Length < 3)
                    return false;

                DC.ItemId = temp[0];
                DC.ItemDueDate = temp[1];
                DC.TitleId = temp[2];

                DC.ItemErr = "";

                // Parse Due Date
                if (DateTime.TryParse(DC.ItemDueDate, out DateTime dueDate))
                {
                    if (dueDate.Date < DateTime.Today)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";
                    }
                    else
                    {
                        DC.ItemSts = true;
                    }
                }
                else
                {
                    DC.ItemSts = false;
                    DC.ItemErr = "Invalid due date";
                }

                return true;
            }
            catch (Exception)
            {
                DC.ItemSts = false;
                DC.ItemErr = "Error processing item";
                return false;
            }
        }

        //public bool getLibAccOverdue(string itemId)
        //{
        //    try
        //    {
        //        string[] temp = itemId.Split(';');
        //        DC.ItemId = temp[0];
        //        DC.TitleId = temp[2];
        //        DC.ItemDueDate = temp[1];
        //        DC.ItemSts = false;
        //        return true;


        //        //string[] temp = itemId.Split(';');
        //        //DC.ItemId = temp[0];
        //        //DC.TitleId = temp[1];
        //        //DC.ItemSts = true;
        //        //DC.ItemErr = "";
        //        //try
        //        //{
        //        //    DateTime result;
        //        //    DateTime.TryParse(temp[2].Split('T')[0], out result);
        //        //    if (result.Date < DateTime.Now.Date)
        //        //    {
        //        //        DC.ItemSts = false;
        //        //        DC.ItemErr = "Book overdue";

        //        //    }
        //        //    else { DC.ItemSts = true; }
        //        //}
        //        //catch
        //        //{

        //        //}
        //        //DC.ItemDueDate = temp[2];

        //        //return true;
        //    }
        //    catch (Exception e)
        //    {
        //        return false;

        //    }
        //}


        public bool PatronDetailRetreive()
        {
            // DC.IssueBookDetails = null;
            //DC.OverdueBookDetails = null;
            //// if (sql.OdbcFunctionCommit_SRMC("SRMC_PatronDetailRetrieve") == true)
            //if (mySql.MySqlFunctionCommit("Nirmals_PatronDetailRetrieve") == true)
            //{
            return true;
            //}
            //else
            //{
            //    return false;
            //}
        }

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }

        public bool DetailedItemInformation()
        {
            return true;
        }
    }
}
