using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public class ODBCL1
    {
        // Initialize ODBC
        public bool initConnection()
        {
            //Driver={SQL Server};Server=192.168.1.20;Database=iLibrary;Uid=ilib;Pwd=system;
            // Get temporary IP
            string[] tempIp = DC.dAHolder[(int)DC.dAName.SIP].Split('*');
            // Assign Connection string
            string connectionString = DC.dAHolder[(int)DC.dAName.SUNBio];
            // string connectionString = "Driver={SQL Server};Server=" + tempIp[0] + ";Database=" + DC.dAHolder[(int)DC.dAName.DataBaseBio] + ";Uid=" + DC.dAHolder[(int)DC.dAName.SUNBio] + "; Pwd=" + DC.dAHolder[(int)DC.dAName.PassBio] + ";";
            // Initialize sql connection with string
            DC.odbcConnect = new OdbcConnection(connectionString);
            try
            {
                // Connect via SQL
                DC.odbcConnect.Open();
                return true;
            }
            // Catch if any exception
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                DC.errMsg = "Opening connection failed";
                return false;
            }
        }

        // Close odbc
        public bool closeConnection()
        {
            // Close connection
            try
            {
                DC.odbcConnect.Close();
                return true;
            }
            // Catch if any exception
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                // MessageBox.Show("Closing connection failed");
                return false;
            }
        }

        public bool OdbcFunctionCommit(string func)
        {
            bool sts = true;
            DC.enterCriticalArea = true;
            if (initConnection())
            {
                OdbcTransaction trans = DC.odbcConnect.BeginTransaction();
                try
                {
                    if (func == "VMH_PatronNameRetreive")
                    {
                        OdbcCommand cmd = new OdbcCommand("select name from personal where id_no = '" + DC.dpID + "'", DC.odbcConnect, trans);
                        cmd.CommandType = CommandType.Text;
                        var reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                DC.userName = reader.GetString(0);
                            }
                        }
                        reader.Close();
                        trans.Commit();
                    }
                    else if (func == "VMH_BookRetrieve")
                    {
                        OdbcCommand cmd = new OdbcCommand("select title from book where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                        cmd.CommandType = CommandType.Text;
                        var reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                DC.TitleId = reader.GetString(0);
                                DC.ErrorLogFile(DC.ERRFILELOC, "Title: " + "-" + DC.TitleId);
                            }
                        }
                        reader.Close();
                        trans.Commit();
                    }

                    else if (func == "VMH_PatronDetailRetrieve")
                    {
                        List<string> issuebook = new List<string>();
                        List<string> overduebook = new List<string>();
                        OdbcCommand cmd = new OdbcCommand("select acc_no,due_date from book_circle where id_no = '" + DC.dpID + "'", DC.odbcConnect, trans);
                        cmd.CommandType = CommandType.Text;
                        var reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                DateTime temp = reader.GetDateTime(1);
                                if (temp >= DateTime.Now)
                                    issuebook.Add(reader.GetInt32(0).ToString() + ";" + temp.ToString("dd/MM/yyyy"));
                                else
                                    overduebook.Add(reader.GetInt32(0).ToString() + ";" + temp.ToString("dd/MM/yyyy"));
                            }
                        }
                        DC.IssueBookDetails = new string[issuebook.Count];
                        DC.OverdueBookDetails = new string[overduebook.Count];
                        int i = 0;
                        foreach (string a in issuebook)
                        {
                            DC.IssueBookDetails[i++] = a;
                        }
                        i = 0;
                        foreach (string a in overduebook)
                        {
                            DC.OverdueBookDetails[i++] = a;
                        }
                        reader.Close();
                        trans.Commit();
                    }
                    else if (func == "VMH_IssueFunc")
                    {
                        int cat_no = 9, due_no = 0, due_day = 0, patronissuecount = 0;
                        bool bookpresent = false;
                        string book_type = "";
                        OdbcCommand cmd = new OdbcCommand("select cat_no from personal where id_no = '" + DC.dpID + "'", DC.odbcConnect, trans);
                        cmd.CommandType = CommandType.Text;
                        var reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cat_no = reader.GetInt16(0);
                            }
                        }
                        reader.Close();

                        if (cat_no != 9)
                        {
                            cmd = new OdbcCommand("select due_no, due_day from catagory where cat_no = " + cat_no + "", DC.odbcConnect, trans);
                            cmd.CommandType = CommandType.Text;
                            reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    due_no = reader.GetInt16(0);
                                    due_day = reader.GetInt16(1);
                                }
                            }
                            reader.Close();
                            if (due_no != 0)
                            {
                                cmd = new OdbcCommand("select count(*) from book_circle where id_no = '" + DC.dpID + "'", DC.odbcConnect, trans);
                                cmd.CommandType = CommandType.Text;
                                reader = cmd.ExecuteReader();
                                if (reader.HasRows)
                                {
                                    while (reader.Read())
                                    {
                                        patronissuecount = reader.GetInt16(0);
                                    }
                                }
                                reader.Close();
                                if (patronissuecount < due_no)
                                {
                                    // Check for same title or author
                                    cmd = new OdbcCommand("select title, book_type from book where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                                    cmd.CommandType = CommandType.Text;
                                    reader = cmd.ExecuteReader();
                                    if (reader.HasRows)
                                    {
                                        while (reader.Read())
                                        {
                                            bookpresent = true;
                                            DC.TitleId = reader.GetString(0);
                                            book_type = reader.GetString(1);
                                        }
                                    }
                                    reader.Close();
                                    if (bookpresent)
                                    {
                                        if (book_type == "I")
                                        {
                                            cmd = new OdbcCommand("select id_no from book_circle where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                                            cmd.CommandType = CommandType.Text;
                                            reader = cmd.ExecuteReader();
                                            if (reader.HasRows)
                                            {
                                                while (reader.Read())
                                                {
                                                    DC.db2msg = "Book already issued to ID: " + reader.GetString(0);
                                                }
                                                reader.Close();
                                            }
                                            else
                                            {
                                                reader.Close();
                                                bool present = false;
                                                cmd = new OdbcCommand("SELECT book_circle.acc_no, book.title FROM book_circle INNER JOIN book ON book_circle.acc_no = book.acc_no WHERE(book_circle.id_no = '" + DC.dpID + "')", DC.odbcConnect, trans);
                                                cmd.CommandType = CommandType.Text;
                                                List<string> titleList = new List<string>();
                                                reader = cmd.ExecuteReader();
                                                if (reader.HasRows)
                                                {
                                                    while (reader.Read())
                                                    {
                                                        titleList.Add(reader.GetString(1));
                                                    }
                                                }
                                                reader.Close();
                                                foreach (string a in titleList)
                                                {
                                                    if (a == DC.TitleId)
                                                    {
                                                        present = true;
                                                        break;
                                                    }
                                                }

                                                if (present == true)
                                                {
                                                    DC.db2msg = "Failed. Book with same title has been issued before";
                                                }
                                                else
                                                {

                                                    string due_date_calc = DateTime.Now.AddDays(due_day).ToString("dd/MM/yyyy");
                                                    string query = "INSERT INTO book_circle(id_no,acc_no,due_date,due_times,login_no,t_date,card_no,lib_no,trans_time) values ('" + DC.dpID + "'," + DC.ItemId + ",CONVERT(datetime, '" + due_date_calc + "', 103),1,1,CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103),'-',1,CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103) + ' ' + CONVERT(datetime, '" + DateTime.Now.ToString("HH:mm:ss") + "', 14))";
                                                    cmd = new OdbcCommand(query, DC.odbcConnect, trans);
                                                    cmd.CommandType = CommandType.Text;
                                                    reader = cmd.ExecuteReader();
                                                    if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                                                    {
                                                        reader.Close();
                                                        cmd = new OdbcCommand("INSERT INTO book_trans(id_no,acc_no,trans,t_date,lib_no,other_date,login_no,trans_time) values ('" + DC.dpID + "'," + DC.ItemId + ",'I',CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103),1,CONVERT(datetime, '" + due_date_calc + "', 103),1,CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103) + ' ' + CONVERT(datetime, '" + DateTime.Now.ToString("HH:mm:ss") + "', 14))", DC.odbcConnect, trans);
                                                        cmd.CommandType = CommandType.Text;
                                                        reader = cmd.ExecuteReader();
                                                        if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                                                        {
                                                            reader.Close();
                                                            cmd = new OdbcCommand("Update book set avail = 0 where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                                                            cmd.CommandType = CommandType.Text;
                                                            reader = cmd.ExecuteReader();
                                                            reader.Close();
                                                            DC.ItemDueDate = due_date_calc;
                                                            DC.db2msg = "Issued";
                                                        }
                                                        else
                                                        {
                                                            reader.Close();
                                                            DC.db2msg = "Book not issued properly. Internal Error 2.Contact Library staff";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        DC.db2msg = "Book not issued. Internal Error 1.";
                                                    }
                                                    reader.Close();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            DC.db2msg = "Reference Book";
                                        }
                                    }
                                    else
                                    {
                                        DC.db2msg = "Book not present in DB";
                                    }
                                }
                                else
                                {
                                    DC.db2msg = "Limit Exceeded";
                                }
                            }
                            else
                            {
                                DC.db2msg = "Restricted";
                            }
                        }
                        else
                        {
                            DC.db2msg = "Patron Not Found.";
                        }
                        trans.Commit();
                    }
                    else if (func == "VMH_ReturnFunc")
                    {
                        string t_date = "";
                        string idno = "";
                        int dept_no = 0;
                        DateTime due_date = new DateTime(2000, 1, 1);
                        OdbcCommand cmd = new OdbcCommand("select id_no, t_date,due_date from book_circle where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                        cmd.CommandType = CommandType.Text;
                        var reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                idno = reader.GetString(0);
                                t_date = reader.GetDateTime(1).ToString();
                                due_date = reader.GetDateTime(2);
                            }
                            reader.Close();

                            string query = "INSERT INTO book_trans(id_no,acc_no,trans,t_date,lib_no,other_date,login_no,trans_time) values ('" + idno + "'," + DC.ItemId + ",'R',CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103),1,CONVERT(datetime, '" + t_date + "', 103),1,CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103) + ' ' + CONVERT(datetime, '" + DateTime.Now.ToString("HH:mm:ss") + "', 14))";
                            cmd = new OdbcCommand(query, DC.odbcConnect, trans);
                            cmd.CommandType = CommandType.Text;
                            reader = cmd.ExecuteReader();
                            if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                            {
                                reader.Close();
                                string remarks = (DateTime.Now <= due_date) ? "Normal Transaction" : "Late Return";
                                DC.ItemDueDate = remarks == "Normal Transaction" ? "-" : "Late Ret";
                                cmd = new OdbcCommand("select dept_no from personal where id_no = '" + idno + "'", DC.odbcConnect, trans);
                                cmd.CommandType = CommandType.Text;
                                reader = cmd.ExecuteReader();
                                if (reader.HasRows)
                                {
                                    while (reader.Read())
                                    {
                                        dept_no = reader.GetInt16(0);
                                    }
                                }
                                reader.Close();
                                cmd = new OdbcCommand("INSERT INTO trans_history(id_no,mat_no,issue_date,ret_date,remarks,mat_type,lib_no,dept_no) values ('" + idno + "'," + DC.ItemId + ",CONVERT(datetime, '" + t_date + "', 103),CONVERT(datetime, '" + DateTime.Now.ToString("dd/MM/yyyy") + "', 103),'" + remarks + "','B',1," + dept_no + ")", DC.odbcConnect, trans);
                                cmd.CommandType = CommandType.Text;
                                reader = cmd.ExecuteReader();
                                if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                                {
                                    reader.Close();
                                    cmd = new OdbcCommand("DELETE FROM book_circle where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                                    cmd.CommandType = CommandType.Text;
                                    reader = cmd.ExecuteReader();
                                    if (reader.RecordsAffected == 1)
                                    {
                                        cmd = new OdbcCommand("Update book set avail = 1 where acc_no = " + DC.ItemId, DC.odbcConnect, trans);
                                        cmd.CommandType = CommandType.Text;
                                        reader = cmd.ExecuteReader();
                                        reader.Close();
                                        DC.db2msg = "Returned";
                                    }
                                    else
                                    {
                                        DC.db2msg = "Book not returned properly. Internal Error 5.Contact Library staff";
                                    }
                                    reader.Close();
                                }
                                else
                                {
                                    reader.Close();
                                    DC.db2msg = "Book not returned properly. Internal Error 4.Contact Library staff";
                                }
                            }
                            else
                            {
                                reader.Close();
                                DC.db2msg = "Book not returned properly. Internal Error 3.Contact Library staff";
                            }
                        }
                        else
                        {
                            reader.Close();
                            DC.db2msg = "Failed. Book is not Issued.";
                        }
                        trans.Commit();
                    }

                    /*  if (func == "Trans")
                      {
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
                      }*/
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

        public bool OdbcFunctionCommit_SRMC(string func)
        {
            bool sts = true;
            DC.enterCriticalArea = true;
            if (initConnection())
            {
                try
                {
                    if (func == "SRMC_PatronNameRetreive")
                    {
                        OdbcCommand cmd = new OdbcCommand("SELECT Member_Name, Member_Code FROM [AutoLibSA].[dbo].[Member_Mas] WHERE Member_Code ='" + DC.dpID + "' AND Expiry_Date >= GETDATE()", DC.odbcConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            OdbcDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.userName = dr.GetString(0);
                                    DC.dpID = dr.GetString(1);
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM001:" + e.ToString());
                        }
                    }
                    else if (func == "SRMC_PatronDetailRetrieve")
                    {
                        OdbcCommand cmd = new OdbcCommand("SELECT Jnl_Access_No,Due_Date FROM [AutoLibSA].[dbo].[Issue_Mas] WHERE Member_Code = '" + DC.dpID + "'", DC.odbcConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            OdbcDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                string temp = "";
                                string tempO = "";
                                while (dr.Read())
                                {
                                    try
                                    {
                                        string tempDate = dr[1].ToString();
                                        if (DateTime.Parse(tempDate) >= DateTime.Now)
                                        {
                                            temp += dr[0].ToString();
                                            temp += ";";
                                            temp += tempDate;
                                            temp += "**";
                                        }
                                        else
                                        {
                                            tempO += dr[0].ToString();
                                            tempO += ";";
                                            tempO += tempDate;
                                            tempO += "**";
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM002:" + e.ToString());
                                    }
                                }
                                if (temp != "") temp = temp.Substring(0, temp.Length - 2);
                                if (tempO != "") tempO = tempO.Substring(0, tempO.Length - 2);
                                DC.ErrorLogFile(DC.ERRFILELOC, "issuedetails" + temp + "-" + tempO);
                                DC.IssueBookDetails = temp.Split(new string[] { "**" }, StringSplitOptions.None);
                                DC.OverdueBookDetails = tempO.Split(new string[] { "**" }, StringSplitOptions.None);
                            }
                            dr.Close();
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM1003:" + e.ToString());
                        }
                    }
                    else if (func == "SRMC_BookRetrieve")
                    {
                        try
                        {
                            OdbcCommand cmd;
                            if (DC.ItemId.Length > 0)
                            {
                                if (DC.ItemId.Substring(0, 1).Contains("J") || DC.ItemId.Substring(0, 1).Contains("j"))
                                    cmd = new OdbcCommand("SELECT Title FROM [AutoLibSA].[dbo].[Journal_Issues] WHERE Issue_Access_No = '" + DC.ItemId + "'", DC.odbcConnect);
                                else if (DC.ItemId.Length > 1 && (DC.ItemId.Substring(0, 2).Contains("BB") || DC.ItemId.Substring(0, 2).Contains("bb")))
                                    cmd = new OdbcCommand("SELECT Title FROM [AutoLibSA].[dbo].[BookBank_Mas] WHERE Access_No = '" + DC.ItemId + "'", DC.odbcConnect);
                                else
                                    cmd = new OdbcCommand("SELECT Title FROM [AutoLibSA].[dbo].[Book_Mas] WHERE Access_No = '" + DC.ItemId + "'", DC.odbcConnect);
                            }
                            else
                                cmd = new OdbcCommand("SELECT Title FROM [AutoLibSA].[dbo].[Book_Mas] WHERE Access_No = '" + DC.ItemId + "'", DC.odbcConnect);
                            cmd.CommandType = CommandType.Text;
                            OdbcDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.TitleId = dr.GetString(0);
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM1004:" + e.ToString());
                        }
                    }
                    else if (func == "SRMC_IssueFunc")
                    {
                        OdbcCommand cmd = new OdbcCommand();
                        cmd.Connection = DC.odbcConnect;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "DECLARE @r varchar(500), @d datetime "
+ "EXEC [dbo].[Live_Issuefunc] @MemberCode = N'" + DC.dpID + "', @ItemNo = N'" + DC.ItemId + "', @result = @r OUTPUT, @dueDate = @d OUTPUT "
 + "SELECT  @r as N'r', @d as N'd'";
                        OdbcDataAdapter da = new OdbcDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        int tableCnt = 0;
                        foreach (DataTable dt in ds.Tables)
                        {
                            if (dt.Columns[0].ColumnName == "r")
                            {
                                break;
                            }
                            tableCnt++;
                        }
                        DC.db2msg = ds.Tables[tableCnt].Rows[0][0].ToString();
                        if (DC.db2msg == "Issued")
                        {
                            DC.ItemDueDate = ds.Tables[tableCnt].Rows[0][1].ToString();
                        }
                    }
                    else if (func == "SRMC_ReturnFunc")
                    {
                        OdbcCommand cmd = new OdbcCommand();
                        cmd.Connection = DC.odbcConnect;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "DECLARE @result varchar(500)"
+ "EXEC [dbo].[Live_Returnfunc] @itemNo = N'" + DC.ItemId + "', @memberCode = N'" + DC.dpID + "', @result = @result OUTPUT "
 + "SELECT  @result as N'@result'";
                        OdbcDataAdapter da = new OdbcDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        DC.db2msg = ds.Tables[0].Rows[0][0].ToString();
                    }
                    else if (func == "SRMC_RenewFunc")
                    {
                        OdbcCommand cmd = new OdbcCommand();
                        cmd.Connection = DC.odbcConnect;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "DECLARE @r varchar(500) , @d datetime "
+ "EXEC [dbo].[Live_Renewfunc] @itemId = N'" + DC.ItemId + "', @result = @r OUTPUT , @dueDate = @d OUTPUT "
 + "SELECT  @r as N'r', @d as N'd'";
                        OdbcDataAdapter da = new OdbcDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        int tableCnt = 0;
                        foreach (DataTable dt in ds.Tables)
                        {
                            if (dt.Columns[0].ColumnName == "r")
                            {
                                break;
                            }
                            tableCnt++;
                        }
                        DC.db2msg = ds.Tables[tableCnt].Rows[0][0].ToString();
                        if (DC.db2msg == "Renewed")
                        {
                            DC.ItemDueDate = ds.Tables[tableCnt].Rows[0][1].ToString();
                        }
                    }
                }
                catch (Exception e)
                {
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


    }
}
