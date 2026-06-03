using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class SIPKoha : InterSIPVariants
    {
        SIPMain sip = new SIPMain();
        public void getFine(string result)
        {
            if (DC.dAHolder[(int)DC.dAName.KOHAFinePatch] == "N")
                sip.getFine(result);


        }

        public void getLibAccIssue(string itemId)
        {
            sip.getLibAccIssue(itemId);
        }

        public bool getLibOverdue(string itemId)
        {
            return (sip.getLibOverdue(itemId));
        }

        public int getSeq()
        {
            return sip.getSeq();
        }

        public string parseDate(string temp)
        {
            return sip.parseDate(temp);
        }

        public bool PatronDetailsRetrieve(string result)
        {
            if (DC.dAHolder[(int)DC.dAName.Q1805] == "Y")
            {
                DC.IssueBookDetails = null;
                DC.OverdueBookDetails = null;
                bool sts = false;
                MySqlL1 mySql = new MySqlL1();
                if (mySql.initConnection())
                {
                    if (mySql.MySqlFunction("SELECT items.barcode FROM issues LEFT JOIN borrowers ON borrowers.borrowernumber = issues.borrowernumber LEFT JOIN items ON issues.itemnumber = items.itemnumber WHERE  borrowers.cardnumber = '"+ DC.dpID +"' ORDER BY issues.issuedate", "SelectIssBookDet"))
                    {
                        if (mySql.MySqlFunction("SELECT items.barcode FROM issues LEFT JOIN borrowers ON borrowers.borrowernumber=issues.borrowernumber LEFT JOIN items ON issues.itemnumber=items.itemnumber WHERE borrowers.cardnumber= '" + DC.dpID + "' AND issues.date_due < '" + DateTime.Now.ToString("yyyy-MM-dd") + "' ORDER BY issues.issuedate", "SelectODueBookDet"))
                        {
                            sts = true;
                        }
                    }
                   
                    mySql.closeConnection();
                }
                return sts;
            }
            else
                return sip.PatronDetailsRetrieve(result);
        }

        public bool PatronBaseRetrieve()
        {
            return sip.PatronBaseRetrieve();
        }

        public bool PatronEligible()
        {
            return sip.PatronEligible();
        }

        public bool recChkSum(string data)
        {
            return sip.recChkSum(data);
        }
        public void getCrtNo()
        {
            if (DC.dAHolder[(int)DC.dAName.QIDVar] != " ")
            {
                string tempId = DC.dpID;
                MySqlL1 mySql = new MySqlL1();
                DC.dpID = DC.dpLang[(int)dpH.dpE.dpErrSrvNtRes];
                if (mySql.initConnection())
                {
                    DC.dpID = DC.dpLang[(int)dpH.dpE.dpErrNtValPatn];
                    string query = DC.dAHolder[(int)DC.dAName.QIDVar];
                    string temp = query.Replace("<<tempId>>", tempId);
                    if (mySql.MySqlFunction(temp, "SelectCard"))
                    //  if (mySql.MySqlFunction(DC.dAHolder[(int)DC.dAName.QIDVar] + "'" + tempId + "'", "SelectCard"))
                    {
                    }
                    mySql.closeConnection();
                }
            }
        }

        public void getDetails()
        {
            if (DC.dAHolder[(int)DC.dAName.QDeptDesn] != " ")
            {
                MySqlL1 mySql = new MySqlL1();
                if (mySql.initConnection())
                {
                    if (mySql.MySqlFunction(DC.dAHolder[(int)DC.dAName.QDeptDesn] + "'" + DC.dpID + "'", "SelectDeptDegn"))
                    {
                    }
                    mySql.closeConnection();
                }
            }
        }

        public void getPhoto()
        {
            DC.PhotoShow = false;
            if (DC.dAHolder[(int)DC.dAName.QPhoto] != "Y" && DC.dAHolder[(int)DC.dAName.QPhoto] != "N")
            {
                MySqlL1 mySql = new MySqlL1();
                if (mySql.initConnection())
                {
                    if (mySql.MySqlFunction(DC.dAHolder[(int)DC.dAName.QPhoto].Substring(2, DC.dAHolder[(int)DC.dAName.QPhoto].Length - 2).Replace("<<tempcardnumber>>", DC.dpID), "SelectPhotoDetails"))
                    {
                        DC.PhotoShow = DC.Sqlsts;
                    }
                    mySql.closeConnection();
                }
            }
        }

        public bool checkFine(string result)
        {
            MySqlL1 mySql = new MySqlL1();
            return mySql.MySqlFunctionCommit("SelectFine");
        }

        public void getBeforeFine()
        {
            if (DC.dAHolder[(int)DC.dAName.KOHAFinePatch] == "Y")
            {
                MySqlL1 mySql = new MySqlL1();
                mySql.MySqlFunctionCommit("GetFine");
            }
            
        }

        public void getAmountFine()
        {
            MySqlL1 mySql = new MySqlL1();
            mySql.MySqlFunctionCommit("FineAmount");
        }

        public virtual void getOtherBookFine()
        {
            MySqlL1 mySql = new MySqlL1();
            mySql.MySqlFunctionCommit("GetOtherBookFine");
        }

        public virtual bool getSpPayment()
        {
            bool sts = false;
            MySqlL1 mySql = new MySqlL1();
            try
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "getSpPaymentKohaFunction:" + DC.ItemId + "   "+DC.BookFine);

                sts = mySql.MySqlFunctionCommit("GetPaymentDetails");
                
            }
            catch(Exception ex)
            {

            }
            return sts;
        }
        public bool DetailedItemInformation(string result)
        {
            bool sts = false;
            try
            {
                DC.ds = new System.Data.DataSet();
                MySqlL1 mySql = new MySqlL1();

                bool isBookDetailsNRL =
                    (DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery] != "-");

                if (isBookDetailsNRL)
                {
                    if (mySql.initConnection())
                    {
                        string query = DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery];
                        string temp = query.Replace("#field1#", DC.ItemId);

                        if (mySql.MySqlFunction(temp, "SelectFunc"))
                        {
                            string[] bookDetails =
                                DC.dAHolder[(int)DC.dAName.RichTBBookDetails].Split(',');

                            for (int i = 0; i < bookDetails.Length; i++)
                            {
                                bookDetails[i] = bookDetails[i]
                                    .Replace(Environment.NewLine, "")
                                    .Replace("\n", "")
                                    .Trim();
                            }

                            if (DC.ds != null &&
                                DC.ds.Tables.Count > 0 &&
                                DC.ds.Tables[0] != null)
                            {
                                System.Data.DataTable dt = DC.ds.Tables[0];
                                string[] detItemInfo = new string[bookDetails.Length];

                                // ================= ROWS FOUND =================
                                if (dt.Rows.Count > 0)
                                {
                                    decimal totalFeeAmount = 0;

                                    // 🔹 Sum fee from all rows
                                    foreach (System.Data.DataRow row in dt.Rows)
                                    {
                                        if (dt.Columns.Contains("Fee Amount"))
                                        {
                                            decimal fee;
                                            if (decimal.TryParse(row["Fee Amount"].ToString(), out fee))
                                                totalFeeAmount += fee;
                                        }
                                        else if (dt.Columns.Contains("FeeAmount"))
                                        {
                                            decimal fee;
                                            if (decimal.TryParse(row["FeeAmount"].ToString(), out fee))
                                                totalFeeAmount += fee;
                                        }
                                    }

                                    System.Data.DataRow firstRow = dt.Rows[0];

                                    for (int i = 0; i < bookDetails.Length; i++)
                                    {
                                        string columnName = bookDetails[i];

                                        // Fee Amount column
                                        if (columnName.Equals("Fee Amount", StringComparison.OrdinalIgnoreCase) ||
                                            columnName.Equals("FeeAmount", StringComparison.OrdinalIgnoreCase))
                                        {
                                            detItemInfo[i] = "Rs: " + ((int)totalFeeAmount).ToString();
                                        }
                                        else
                                        {
                                            // Handle NULL / EMPTY values
                                            if (!dt.Columns.Contains(columnName) ||
                                                firstRow.IsNull(columnName) ||
                                                string.IsNullOrWhiteSpace(firstRow[columnName].ToString()))
                                            {
                                                detItemInfo[i] = "-";
                                            }
                                            else
                                            {
                                                detItemInfo[i] = firstRow[columnName].ToString();
                                            }
                                        }
                                    }

                                    sts = true;
                                }
                                // ================= NO ROWS =================
                                else
                                {
                                    for (int i = 0; i < bookDetails.Length; i++)
                                    {
                                        string columnName = bookDetails[i];

                                        if (columnName.Equals("Title", StringComparison.OrdinalIgnoreCase))
                                        {
                                            detItemInfo[i] = "Item Not Found";
                                        }
                                        else
                                        {
                                            detItemInfo[i] = "-";
                                        }
                                    }

                                    sts = true;
                                }

                                DC.DetItemInfo = detItemInfo;
                            }
                        }
                        mySql.closeConnection();
                    }
                }
                else
                {
                    return sip.DetailedItemInformation(result);
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "ESIKO00001 " + e.ToString());
                sts = false;
            }
            return sts;
        }

        //    public bool DetailedItemInformation(string result)
        //    {
        //        bool sts = false;
        //        try
        //        {
        //            DC.ds = new System.Data.DataSet();
        //            MySqlL1 mySql = new MySqlL1();

        //            bool isBookDetailsNRL =
        //                (DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery] != "-");

        //            if (isBookDetailsNRL)
        //            {
        //                if (mySql.initConnection())
        //                {
        //                    string query = DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery];
        //                    string temp = query.Replace("#field1#", DC.ItemId);

        //                    if (mySql.MySqlFunction(temp, "SelectFunc"))
        //                    {
        //                        string[] bookDetails =
        //                            DC.dAHolder[(int)DC.dAName.RichTBBookDetails].Split(',');

        //                        for (int i = 0; i < bookDetails.Length; i++)
        //                        {
        //                            bookDetails[i] = bookDetails[i]
        //                                .Replace(Environment.NewLine, "")
        //                                .Replace("\n", "")
        //                                .Trim();
        //                        }

        //                        if (DC.ds != null &&
        //                            DC.ds.Tables.Count > 0 &&
        //                            DC.ds.Tables[0] != null)
        //                        {
        //                            System.Data.DataTable dt = DC.ds.Tables[0];

        //                            if (dt.Rows.Count > 0)
        //                            {
        //                                string[] detItemInfo =
        //                                    new string[bookDetails.Length];

        //                                decimal totalFeeAmount = 0;

        //                                // 🔹 SUM fee from ALL rows
        //                                foreach (System.Data.DataRow row in dt.Rows)
        //                                {
        //                                    if (dt.Columns.Contains("Fee Amount"))
        //                                    {
        //                                        decimal fee;
        //                                        if (decimal.TryParse(
        //                                                row["Fee Amount"].ToString(),
        //                                                out fee))
        //                                        {
        //                                            totalFeeAmount += fee;
        //                                        }
        //                                    }
        //                                    else if (dt.Columns.Contains("FeeAmount"))
        //                                    {
        //                                        decimal fee;
        //                                        if (decimal.TryParse(
        //                                                row["FeeAmount"].ToString(),
        //                                                out fee))
        //                                        {
        //                                            totalFeeAmount += fee;
        //                                        }
        //                                    }
        //                                }

        //                                // 🔹 Read remaining values from FIRST row
        //                                System.Data.DataRow firstRow = dt.Rows[0];

        //                                for (int i = 0; i < bookDetails.Length; i++)
        //                                {
        //                                    string columnName = bookDetails[i];

        //                                    //if (columnName.Equals("Fee Amount",
        //                                    //        StringComparison.OrdinalIgnoreCase) ||
        //                                    //    columnName.Equals("FeeAmount",
        //                                    //        StringComparison.OrdinalIgnoreCase))
        //                                    //{
        //                                    //    // ✅ Correct total fee
        //                                    //    detItemInfo[i] =
        //                                    //        totalFeeAmount.ToString("0.000000");
        //                                    //}
        //                                    if (columnName.Equals("Fee Amount", StringComparison.OrdinalIgnoreCase) ||
        //columnName.Equals("FeeAmount", StringComparison.OrdinalIgnoreCase))
        //                                    {
        //                                        detItemInfo[i] = "Rs: " + ((int)totalFeeAmount).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        detItemInfo[i] =
        //                                            firstRow[columnName].ToString();
        //                                    }
        //                                }

        //                                DC.DetItemInfo = detItemInfo;
        //                                sts = true;
        //                            }
        //                            else
        //                            {
        //                                // ✅ NO ROWS CASE
        //                                string[] detItemInfo = new string[bookDetails.Length];

        //                                for (int i = 0; i < bookDetails.Length; i++)
        //                                {
        //                                    string columnName = bookDetails[i];

        //                                    if (columnName.Equals("Title", StringComparison.OrdinalIgnoreCase))
        //                                    {
        //                                        detItemInfo[i] = "Item Not Found";
        //                                    }
        //                                    //else
        //                                    //{
        //                                    //    detItemInfo[i] = "-";
        //                                    //}
        //                                }

        //                                DC.DetItemInfo = detItemInfo;
        //                                sts = true;
        //                            }
        //                        }
        //                    }
        //                    mySql.closeConnection();
        //                }
        //            }
        //            else
        //            {
        //                return sip.DetailedItemInformation(result);
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            DC.ErrorLogFile(
        //                DC.ERRFILELOC,
        //                "ESIKO00001 " + e.ToString());
        //            sts = false;
        //        }
        //        return sts;
        //    }

        //public bool DetailedItemInformation(string result)
        //{
        //    bool sts = false;
        //    try
        //    {
        //        DC.ds = new System.Data.DataSet();
        //        MySqlL1 mySql = new MySqlL1();
        //        bool isBookDetailsNRL = (DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery] != "-");
        //        if (isBookDetailsNRL == true)
        //        {
        //            if (mySql.initConnection())
        //            {
        //                string query = DC.dAHolder[(int)DC.dAName.BookDetailsNRLQuery];
        //                string temp = query.Replace("#field1#", DC.ItemId);
        //                if (mySql.MySqlFunction(temp, "SelectFunc"))
        //                {
        //                    string[] bookDetails = DC.dAHolder[(int)DC.dAName.RichTBBookDetails].Split(',');
        //                    for (int i = 0; i < bookDetails.Length; i++)
        //                    {
        //                        bookDetails[i] = bookDetails[i].Replace(Environment.NewLine, "").Replace("\n", "");
        //                    }

        //                    //int labelMargin = 80;
        //                    if (DC.ds != null && DC.ds.Tables[0] != null)
        //                    {
        //                        System.Data.DataTable dt = DC.ds.Tables[0];

        //                        if (dt.Rows.Count > 0)
        //                        {
        //                            DataRow row = dt.Rows[0];
        //                            string[] detItemInfo = new string[bookDetails.Length];

        //                            for (int i = 0; i < bookDetails.Length; i++)
        //                            {
        //                                string columnName = bookDetails[i];
        //                                string columnValue = row[columnName].ToString();
        //                                detItemInfo[i] = columnValue;
        //                            }

        //                            DC.DetItemInfo = detItemInfo;
        //                        }
        //                        sts = true;
        //                    }
        //                    mySql.closeConnection();
        //                }
        //            }
        //        }
        //        else
        //        {
        //            return sip.DetailedItemInformation(result);
        //        }
        //    }
        //    catch(Exception e)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ESIKO00001" + e.ToString());
        //        sts = false;
        //    }
        //    return sts;
        //}
        public bool UpdateManualDueDate(string patronID, string AccNo, string DueDate)
        {
            MySqlL1 mySql = new MySqlL1();
             return mySql.UpdateManualDueDate(patronID, AccNo, DueDate);
        }
    }
}
