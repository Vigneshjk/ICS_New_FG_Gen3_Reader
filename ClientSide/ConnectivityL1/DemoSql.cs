using System;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace _2CQR
{
    public class DemoSql
    {
        public static string connectionString = "";
        public bool initConnection()
        {
            // Get temporary IP
            string connectionString;
            //Connection string local for UOK
            // connectionString = @"Data Source = (local)\SQLEXPRESS ;Integrated Security = True;Initial Catalog=" + DC.dAHolder[(int)DC.dAName.DataBaseBio] + ";";
            //Connection string remote for UOK
            connectionString = DC.dAHolder[(int)DC.dAName.AddDBDetails];
            // Initialize sql connection with string
            try
            {
                DC.sqlConnect = new SqlConnection(connectionString);
                // Connect via SQL
                DC.sqlConnect.Open();
                return true;
            }
            // Catch if any exception
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                DC.sqlConnect.Close();
                return false;
            }
        }

        // Close SQL
        public bool closeConnection()
        {
            // Close connection
            try
            {
                DC.sqlConnect.Close();
                return true;
            }
            // Catch if any exception
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                MessageBox.Show("Closing connection failed");
                return false;
            }
        }

        // Function which does MySqlL1tion
        public bool sqlFunction(string query, string func)
        {
            DC.enterCriticalArea = true;
            bool sts = true;
            if (initConnection())
            {
                try
                {
                    using (var command = new SqlCommand(query, DC.sqlConnect))
                    {
                        //  DC.ErrorLogFile(DC.ERRFILELOC, "Q" + query);
                        command.CommandType = CommandType.Text;
                        // If insert, check if records are affected
                        if (func == "Update")
                        {
                            // Execute Reader
                            var reader = command.ExecuteReader();
                            if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                            reader.Close();
                        }
                        else if (func == "SelectFunc")
                        {
                            SqlDataAdapter mySqlDataAdapter = new SqlDataAdapter(query, DC.sqlConnect);
                            DC.ds = new DataSet();
                            mySqlDataAdapter.Fill(DC.ds);
                        }
                        else if (func == "Insert")
                        {
                            // Execute Reader
                            var reader = command.ExecuteReader();
                            if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                            reader.Close();
                        }
                        else if (func == "Delete")
                        {
                            // Execute Reader
                            var reader = command.ExecuteNonQuery();
                            if (reader != -1 && reader != 0)
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                        }
                        else if (func == "Select")
                        {
                            // Execute Reader
                            SqlDataReader dr = command.ExecuteReader();
                            if (dr.HasRows)
                            {
                                string temp = "";
                                while (dr.Read())
                                {
                                    temp += dr.GetString(0);
                                }
                                DC.Sqlsts = true;
                            }
                            else
                            {
                                DC.Sqlsts = false;
                            }
                            dr.Close();
                        }
                        else if(func=="BookDetails")
                        {
                            SqlDataAdapter mySqlDataAdapter = new SqlDataAdapter(query, DC.sqlConnect);
                            DC.ds = new DataSet();
                            mySqlDataAdapter.Fill(DC.ds);
                            DataTable dt = DC.ds.Tables[0];

                        }
                        else if (func == "SelectPassword")
                        {
                            // Execute Reader
                            var reader = command.ExecuteReader();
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
                                        DC.categoryDB = Convert.ToUInt64(reader.GetString(1));
                                        DC.cardnumberDB = reader.GetString(2);
                                    }
                                }
                                DC.Sqlsts = true;
                            }
                            else
                            {
                                DC.Sqlsts = false;
                            }
                            reader.Close();

                        }
                        else if (func == "Backup")
                        {
                            var reader = command.ExecuteReader();
                            if (reader.RecordsAffected != -1 && reader.RecordsAffected != 0)
                                DC.Sqlsts = true;
                            else
                                DC.Sqlsts = false;
                            reader.Close();
                        }
                    }
                }
                // Catch if any exception
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ExecutinG cOMMAND FAiled " + query + " sf " + ex.ToString());
                    sts = false;
                }
                closeConnection();
            }
            else
            {
                sts = false;
            }
            DC.enterCriticalArea = false;
            return sts;
        }

        public DataTable getissuedetails(string query, SqlParameter param)
        {
            DataTable dt = new DataTable();
            if (initConnection())
            {             
                using (SqlCommand cmd = new SqlCommand(query, DC.sqlConnect))
                {
                    cmd.Parameters.Add(param);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            closeConnection();
            return dt;
        }


        // Method to get itemId based on the UID
        public string GetItemIdByUid(string uid)
        {
            // SQL query to fetch itemId using UID
            string query = "SELECT itemid FROM [Tagging].[dbo].[taggingbooklog] WHERE uid = @uid";

            // Set up SQL parameter
            SqlParameter param = new SqlParameter("@uid", uid);

            // Execute query and get DataTable
            DataTable dt = getissuedetails(query, param);

            // If there is at least one result, return the itemid
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["itemid"].ToString();
            }

            // Return null if no item found
            return null;
        }


        public string getonestring(string query, string func)
        {
            string sts = "Err";
            if (initConnection())
            {
                try
                {
                    using (var command = new SqlCommand(query, DC.sqlConnect))
                    {
                        //  DC.ErrorLogFile(DC.ERRFILELOC, "Q" + query);
                        command.CommandType = CommandType.Text;

                        // Execute Reader
                        SqlDataReader dr = command.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                sts = dr.GetString(0);
                            }
                        }
                        dr.Close();
                    }
                }
                // Catch if any exception
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ExecutinG cOMMAND FAiled " + query + " sf " + ex.ToString());
                }
                closeConnection();
            }
            return sts;
        }

        public string GetConnectionStringWithNewCatalog(string originalConnStr, string newCatalog)
        {
            var builder = new SqlConnectionStringBuilder(originalConnStr);
            builder.InitialCatalog = newCatalog;
            return builder.ToString();
        }


        public string insertTagdata(string datetime, string uid, string itemid, string usernameDB)
        {
            return insertTagdataDB(datetime,uid, itemid, usernameDB);
        }

        public string CheckItemAvailability(string serialNumber, string itemid)
        {
            string sts = "Err";
            string value = "";

            try
            {
                string taggingConnStr = GetConnectionStringWithNewCatalog(DC.dAHolder[(int)DC.dAName.AddDBDetails], "Tagging");

                using (SqlConnection taggingConn = new SqlConnection(taggingConnStr))
                {
                    SqlCommand cmd = new SqlCommand("dbo.checkitemavailability", taggingConn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@uid", serialNumber);
                    cmd.Parameters.AddWithValue("@itemid", itemid);
                    cmd.Parameters.AddWithValue("@type", DC.TagOptionFunctionality);

                    SqlParameter statusParam = cmd.Parameters.Add("@status", SqlDbType.NVarChar, -1);
                    statusParam.Direction = ParameterDirection.Output;

                    SqlParameter valueParam = cmd.Parameters.Add("@value", SqlDbType.NVarChar, -1);
                    valueParam.Direction = ParameterDirection.Output;

                    taggingConn.Open();
                    cmd.ExecuteNonQuery();

                    sts = statusParam.Value?.ToString();
                    value = valueParam.Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EXCEPTION_CHECKITEMAVAILABILITY:" + ex.ToString());
            }

            return sts;
        }

        public string deleteTagData(string query)
        {
            string status = "False";
            if (initConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, DC.sqlConnect))
                {

                    // Execute the DELETE query
                    cmd.ExecuteNonQuery();
                    status = "True";
                }
            }
        
            closeConnection();
            return status;
        }

        private string insertTagdataDB(string datetime, string uid, string itemid, string usernameDB)
        {
            string sts = "Yes";

            if (string.IsNullOrWhiteSpace(uid) || string.IsNullOrWhiteSpace(itemid))
            {
                DC.errMsg += "UID or ItemID cannot be empty.";
                return "Err";
            }

            string subs = DC.TagOptionFunctionality == "Book" ? "taggingbooklog" : "taggingcardlog";
            string query1, query2 = "";

            if (initConnection())
            {
                try
                {
                    // 1. Check for both UID and ItemID match
                    query1 = "SELECT uid, itemid FROM [Tagging].[dbo]." + subs + " WHERE uid = '" + uid + "' AND itemid = '" + itemid + "'";
                    var command = new SqlCommand(query1, DC.sqlConnect);
                    command.CommandType = CommandType.Text;
                    var reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Close();

                        if (DC.TagOptionFunctionality == "Book")
                        {
                            DC.ItemId = itemid;
                            DC.connTypeSel.ItemInformation();
                           
                            DC.TitleId = DC.TitleId.Replace("'", "");
                            string title = DC.TitleId;

                            string location = DC.dAHolder[(int)DC.dAName.CurLoc];
                            string taguser = DC.usernameDB;
                            string system = DC.Systemname;

                            query2 = $"UPDATE [Tagging].[dbo].[taggingbooklog] SET title = N'{title}', location = '{location}', taguser = '{taguser}', transdate = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', system = '{system}' WHERE uid = '{uid}' AND itemid = N'{itemid}'";
                        }
                        else
                        {
                            DC.dpID = itemid;
                            DC.connTypeSel.PatronBaseRetrieve();
                            string userName = DC.userName;
                            string taguser = DC.usernameDB;
                            string system = DC.Systemname;

                            query2 = $"UPDATE [Tagging].[dbo].[taggingcardlog] SET title = N'{userName}', taguser = '{taguser}', transdate = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', system = '{system}' WHERE uid = '{uid}' AND itemid = N'{itemid}'";
                        }
                    }
                    else
                    {
                        reader.Close();
                        query1 = $"SELECT * FROM [Tagging].[dbo].[{subs}] WHERE uid = '{uid}'";
                        command = new SqlCommand(query1, DC.sqlConnect);
                        reader = command.ExecuteReader();

                        if (reader.HasRows)
                        {
                            reader.Close();

                            if (DC.TagOptionFunctionality == "Book")
                            {
                                DC.ItemId = itemid;
                                DC.connTypeSel.ItemInformation();
                                DC.TitleId = DC.TitleId.Replace("'", "");

                                string title = DC.TitleId;
                                string location = DC.dAHolder[(int)DC.dAName.CurLoc];
                                string taguser = DC.usernameDB;
                                string system = DC.Systemname;

                                query2 = $"UPDATE [Tagging].[dbo].[taggingbooklog] SET itemid = N'{itemid}', title = N'{title}', location = '{location}', taguser = '{taguser}', transdate = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', system = '{system}' WHERE uid = '{uid}'";
                            }
                            else
                            {
                                DC.dpID = itemid;
                                DC.connTypeSel.PatronBaseRetrieve();
                                string userName = DC.userName;
                                string taguser = DC.usernameDB;
                                string system = DC.Systemname;

                                query2 = $"UPDATE [Tagging].[dbo].[taggingcardlog] SET itemid = N'{itemid}', title = N'{userName}', taguser = '{taguser}', transdate = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', system = '{system}' WHERE uid = '{uid}'";
                            }
                        }
                        else
                        {
                            reader.Close();
                            query1 = $"SELECT * FROM [Tagging].[dbo].[{subs}] WHERE itemid = '{itemid}'";
                            command = new SqlCommand(query1, DC.sqlConnect);
                            reader = command.ExecuteReader();

                            if (reader.HasRows)
                            {
                                reader.Close();

                                if (DC.TagOptionFunctionality == "Book")
                                {
                                    DC.ItemId = itemid;
                                   DC.connTypeSel.ItemInformation();
                                    DC.TitleId = DC.TitleId.Replace("'", "");

                                    string title = DC.TitleId;
                                    string location = DC.dAHolder[(int)DC.dAName.CurLoc];
                                    string taguser = DC.usernameDB;
                                    string system = DC.Systemname;

                                    query2 = $"UPDATE [Tagging].[dbo].[taggingbooklog] SET uid = '{uid}', title = N'{title}', location = '{location}', taguser = '{taguser}', transdate = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', system = '{system}' WHERE itemid = N'{itemid}'";
                                }
                                else
                                {
                                    DC.dpID = itemid;
                                    DC.connTypeSel.PatronBaseRetrieve();
                                    string userName = DC.userName;
                                    string taguser = DC.usernameDB;
                                    string system = DC.Systemname;

                                    query2 = $"UPDATE [Tagging].[dbo].[taggingcardlog] SET uid = '{uid}', title = N'{userName}', taguser = '{taguser}', transdate = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', system = '{system}' WHERE itemid = N'{itemid}'";
                                }
                            }
                            else
                            {
                                reader.Close();

                                if (DC.TagOptionFunctionality == "Book")
                                {
                                    DC.ItemId = itemid;
                                    DC.connTypeSel.ItemInformation();
                                    //DC.TitleId = DC.TitleId.Replace("'", "");

                                    string title = DC.TitleId;
                                    string location = DC.dAHolder[(int)DC.dAName.CurLoc];
                                    string taguser = DC.usernameDB;
                                    string system = DC.Systemname;

                                    query2 = $"INSERT INTO [Tagging].[dbo].[taggingbooklog] (uid, itemid, title, location, taguser, transdate, system) VALUES ('{uid.Replace("'", "''")}', '{itemid.Replace("'", "''")}', N'{title}', '{location}', '{taguser}', '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '{system}')";
                                }
                                else
                                {
                                    DC.dpID = itemid;
                                    DC.connTypeSel.PatronBaseRetrieve();
                                    string userName = DC.userName;
                                    string taguser = DC.usernameDB;
                                    string system = DC.Systemname;

                                    query2 = $"INSERT INTO [Tagging].[dbo].[taggingcardlog] (uid, itemid, title, taguser, transdate, system) VALUES ('{uid.Replace("'", "''")}', '{itemid.Replace("'", "''")}', N'{userName}', '{taguser}', '{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '{system}')";
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(query2))
                    {
                        command = new SqlCommand(query2, DC.sqlConnect);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {

                    DC.ErrorLogFile(DC.ERRFILELOC, "Executing command failed " + ex.ToString());
                    DC.errMsg += "Executing command failed";
                    sts = "Err";
                }

                closeConnection();
            }

            return sts;
        }

        public DataTable GetDetails(string query)
        {
            DC.sqlConnect = new SqlConnection();
            if (initConnection())
            {
                try
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(query, DC.sqlConnect))
                    {
                        DataTable dt = new DataTable();
                        dt.Columns.Add("SNo", typeof(int));

                        int SNo = 1;
                        sda.Fill(dt);
                        foreach (DataRow row in dt.Rows)
                        {
                            row["SNo"] = SNo++;
                        }
                        return dt;
                    }
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ESMSRE005:-" + " Get Details Failed." + ex.ToString());
                }
                closeConnection();
            }
            return null;
        }

        public DataTable sqlFunction1(string query, string func)
        {
            DataTable dt = new DataTable();

            try
            {                
                DC.enterCriticalArea = true;
                bool sts = true;
                if (initConnection())
                {
                    try
                    {
                        using (var command = new SqlCommand(query, DC.sqlConnect))
                        {
                            SqlDataReader dr = command.ExecuteReader();
                            if (dr.HasRows)
                            {

                                dt.Columns.Add("PaymentAutoId", typeof(long));

                                dt.Columns.Add("CardNumber", typeof(string));
                                dt.Columns.Add("Fine", typeof(string));

                                while (dr.Read())
                                {

                                    DataRow row = dt.NewRow();
                                    row["PaymentAutoId"] = dr.GetInt64(0); // Use GetInt64 for BIGINT
                                    row["CardNumber"] = dr.GetString(1);
                                    row["Fine"] = dr.GetString(2);
                                    dt.Rows.Add(row);
                                }
                                DC.Sqlsts = true;
                            }
                            else
                            {
                                DC.Sqlsts = false;
                            }
                            dr.Close();
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    closeConnection();
                }
            }            
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ERRDemoSQL00001" + ex.ToString());
            }
            return dt;
        }
    }
}