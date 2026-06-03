using System;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace _2CQR
{
    public class SqlL1
    {
        // Declaration for eGrantalaya
        private string eItemid = "";
        private string eType = "book";
        private DateTime duedate;
        private Decimal fine = 0;
        private float fineAmt = 0;
        private Int32 cirid = 0;
        // Initialize SQL
        public bool initConnection()
        {
            // Get temporary IP
            //  string temp = "";
            // string[] tempIp = DC.dAHolder[(int)DC.dAName.SIP].Split('*');
            //  if ((tempIp.Length > 1) && (tempIp[1] != ""))
            //     temp = "Server=" + tempIp[1] + ";";
            // Assign Connection string
            string connectionString = DC.dAHolder[(int)DC.dAName.SIP];
            //"Data Source = " + tempIp[0] + ", 1433;" + temp + "Network Library=DBMSSOCN;Initial Catalog= " + DC.dAHolder[(int)DC.dAName.DataBaseBio] + "; User ID= " + DC.dAHolder[(int)DC.dAName.SUNBio] + "; Password= " + DC.dAHolder[(int)DC.dAName.PassBio] + ";";
            // Initialize sql connection with string
            DC.mainSqlConnect = new SqlConnection(connectionString);
            try
            {
                // Connect via SQL
                DC.mainSqlConnect.Open();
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

        // Close SQL
        public bool closeConnection()
        {

            // Close connection
            try
            {
                DC.mainSqlConnect.Close();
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

        // For eGrantalaya - Issue/Return/Renew

        #region egrantalaya
        private bool checkBookPresent(string sta_Code)
        {
            bool sts = false;
            eItemid = "";
            eType = "book";
            try
            {
                // Check if book is present in Main and in Journal Section
                using (SqlCommand cmd = new SqlCommand("select a.HOLD_ID as bookid, b.title as booktitle, 'book' from Holdings a left join BOOKS_ACC_REGISTER_VIEW b on a.ACCESSION_NO = b.ACCESSION_NO where a.ACCESSION_NO = '" + DC.ItemId + "' and a.STA_CODE = '" + sta_Code + "' UNION ALL Select COPY_ID as bookid, 'Journal', 'journal' from LOOSE_ISSUES_COPIES where COPY_ID = '" + DC.ItemId + "' AND STA_CODE = '" + sta_Code + "'", DC.mainSqlConnect))
                {
                    var reader = cmd.ExecuteReader();
                    //check if reader has rows
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            //check if database
                            if ((!reader.IsDBNull(0)))
                                eItemid = reader.GetDecimal(0).ToString();
                            if (!reader.IsDBNull(1))
                                DC.TitleId = reader.GetString(1);
                            eType = reader.GetString(2);
                            sts = true;
                            DC.ErrorLogFile(DC.ERRFILELOC, "E:" + DC.ItemId + "," + DC.TitleId + "," + eType);
                            break;
                        }
                    }
                    reader.Close();
                    cmd.Dispose();
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "eSQ00001:" + e.ToString());
            }
            return sts;
        }

        private void Desig()
        {
            duedate = DateTime.Now;
            fine = 0;
            decimal dueday = 15;
            try
            {
                using (SqlCommand cmd2 = new SqlCommand("SELECT a.Desig_Due_days, a.DESIG_FINE FROM DESIGNATIONS a LEFT JOIN memberships b ON a.desig_id = b.desig_id WHERE b.MEM_NO = '" + DC.dpID + "'", DC.mainSqlConnect))
                {
                    var reader1 = cmd2.ExecuteReader();
                    //check if reader has rows
                    if (reader1.HasRows)
                    {
                        while (reader1.Read())
                        {
                            //check if database
                            if (!reader1.IsDBNull(0))
                            {
                                dueday = reader1.GetDecimal(0);
                                DC.ErrorLogFile(DC.ERRFILELOC, "D:" + dueday.ToString());
                            }
                            if (!reader1.IsDBNull(1))
                            {
                                fine = reader1.GetDecimal(1);
                            }
                        }
                    }
                    reader1.Close();
                    duedate = DateTime.Now.AddDays(int.Parse(dueday.ToString()));
                    cmd2.Dispose();
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "eSQ00002:" + e.ToString());
            }
        }

        private void circ_id()
        {
            cirid = 0;
            duedate = DateTime.Now;
            try
            {
                using (SqlCommand cmd3 = new SqlCommand("SELECT CIR_ID,DUE_DATE from CIRCULATION WHERE (HOLD_ID = '" + eItemid + "' OR COPY_ID = '" + eItemid + "') AND STATUS ='Issued'", DC.mainSqlConnect))
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "CIRC:yES fIRST");

                    var reader2 = cmd3.ExecuteReader();
                    //check if reader has rows
                    if (reader2.HasRows)
                    {
                        while (reader2.Read())
                        {
                            //check if database
                            if (!reader2.IsDBNull(0))
                                cirid = reader2.GetInt32(0);
                            if (!reader2.IsDBNull(1))
                                duedate = reader2.GetDateTime(1);
                            DC.ErrorLogFile(DC.ERRFILELOC, "D:" + cirid.ToString());
                            break;
                        }
                    }
                    reader2.Close();
                    cmd3.Dispose();
                }
                int noOfDays = DateTime.Compare(DateTime.Now.Date, duedate.Date);
                DC.ErrorLogFile(DC.ERRFILELOC, noOfDays.ToString());
                if (noOfDays > 0)
                {
                    fineAmt = noOfDays * (float)fine;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "eSQ00003:" + e.ToString());
            }
        }

        private string updateSta(string sta_code)
        {
            string query = (eType == "book" ? "UPDATE HOLDINGS SET STA_CODE = '" + sta_code + "' WHERE ACCESSION_NO = '" + DC.ItemId + "'" : "UPDATE LOOSE_ISSUE_COPIES SET STA_CODE = '" + sta_code + "' WHERE COPY_ID = '" + DC.ItemId + "'");
            return query;
        }

        private void errHandling(string err)
        {
            DC.ItemSts = false;
            DC.ItemErr = "Not able to Transact" + err;
            closeConnection();
            DC.serverConnect = false;
        }

        public bool SqlFunctionCommit()
        {
            bool sts = false;
            DC.enterCriticalArea = true;
            if (initConnection())
            {
                if (DC.Functionality == 0)
                {
                    DC.TitleId = "";
                    if (checkPatronLimit() == true)
                    {
                        if (checkBookPresent("1") == true)
                        {
                            Desig();
                            DC.ItemDueDate = duedate.ToString("dd/MM/yy");
                            SqlTransaction trans = DC.mainSqlConnect.BeginTransaction();
                            try
                            {
                                // Insert in Circulation Table
                                string query = "INSERT INTO CIRCULATION(MEM_ID, HOLD_ID, COPY_ID, ISSUE_DATE, ISSUE_TIME, DUE_DATE, STATUS, DATE_ADDED, USER_CODE, REMARKS, DELETED, LIB_CODE) VALUES('" + DC.dpID1 + "'," + (eType == "book" ? "'" + eItemid + "'" : "null") + "," + (eType == "book" ? "null" : "'" + eItemid + "'") + ",'" + DateTime.Now.Date + "', '" + DateTime.Now + "', '" + duedate + "', 'Issued', '" + DateTime.Now + "', '" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','','N','" + DC.dAHolder[(int)DC.dAName.SInsID] + "')";
                                DC.ErrorLogFile(DC.ERRFILELOC, "I:" + query);
                                SqlCommand cmd = new SqlCommand(query, DC.mainSqlConnect, trans);
                                int count = cmd.ExecuteNonQuery();
                                if (count < 1)
                                {
                                    errHandling("I");
                                    trans.Rollback();
                                    return sts;
                                }

                                // Update STA
                                query = updateSta("2");
                                cmd = new SqlCommand(query, DC.mainSqlConnect, trans);
                                count = cmd.ExecuteNonQuery();
                                if (count < 1)
                                {
                                    errHandling("I1");
                                    trans.Rollback();
                                    return sts;
                                }
                                trans.Commit();
                                DC.ItemSts = true;
                                DC.ItemErr = "";
                                sts = true;
                            }
                            catch (Exception ex)
                            {
                                trans.Rollback();
                                DC.serverConnect = false;
                                DC.ErrorLogFile(DC.ERRFILELOC, "EcoMy1004I:" + ex.ToString());
                            }
                        }
                        else
                        {
                            DC.ItemSts = false;
                            DC.ItemErr = "Book not Available";
                        }
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Patron exceeded the Issue limit";
                    }
                }
                // Else if return
                else if (DC.Functionality == 1)
                {
                    DC.TitleId = "";
                    // Check if book is present in Main and in Journal Section
                    if (checkBookPresent("2"))
                    {
                        Desig();
                        circ_id();
                        if (cirid != 0)
                        {
                            SqlTransaction trans = DC.mainSqlConnect.BeginTransaction();
                            try
                            {
                                string query = "UPDATE CIRCULATION SET STATUS = 'Returned',RETURN_DATE = '" + DateTime.Now.Date + "',RETURN_TIME ='" + DateTime.Now + "',FINE_DUE = " + fineAmt + " WHERE CIR_ID = '" + cirid + "'";
                                DC.ErrorLogFile(DC.ERRFILELOC, "I:" + query);
                                SqlCommand cmd = new SqlCommand(query, DC.mainSqlConnect, trans);
                                int count = cmd.ExecuteNonQuery();
                                if (count < 1)
                                {
                                    errHandling("R");
                                    trans.Rollback();
                                    return sts;
                                }

                                // Update STA
                                query = updateSta("1");
                                cmd = new SqlCommand(query, DC.mainSqlConnect, trans);
                                count = cmd.ExecuteNonQuery();
                                if (count < 1)
                                {
                                    errHandling("R1");
                                    trans.Rollback();
                                    return sts;
                                }
                                trans.Commit();
                                DC.ItemSts = true;
                                DC.ItemErr = "";
                                sts = true;
                            }
                            catch (Exception ex)
                            {
                                trans.Rollback();
                                DC.serverConnect = false;
                                DC.ErrorLogFile(DC.ERRFILELOC, "EcoMy1004R:" + ex.ToString());
                            }
                        }
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book not checked out";
                    }
                }
                //else renew
                else if (DC.Functionality == 3)
                {
                    DC.TitleId = "";
                    // Check if book is present in Main and in Journal Section
                    if (checkBookPresent("2") == true)
                    {
                        circ_id();
                        if (cirid != 0)
                        {
                            if (fineAmt > 0)
                            {
                                DC.ItemSts = false;
                                DC.ItemErr = "Item has fine";
                                closeConnection();
                                return sts;
                            }
                            Desig();
                            DC.ItemDueDate = duedate.ToString("dd/MM/yy");
                            SqlTransaction trans = DC.mainSqlConnect.BeginTransaction();
                            try
                            {

                                string query = "UPDATE CIRCULATION SET RENEW_DATE = '" + DateTime.Now + "',DUE_DATE = '" + duedate + "' WHERE CIR_ID = '" + cirid + "'";
                                DC.ErrorLogFile(DC.ERRFILELOC, "I:" + query);
                                SqlCommand cmd = new SqlCommand(query, DC.mainSqlConnect, trans);
                                int count = cmd.ExecuteNonQuery();
                                if (count < 1)
                                {
                                    errHandling("Re1");
                                    trans.Rollback();
                                    return sts;
                                }
                                trans.Commit();
                                DC.ItemSts = true;
                                DC.ItemErr = "";
                                sts = true;
                            }
                            catch (Exception ex)
                            {
                                trans.Rollback();
                                DC.serverConnect = false;
                                DC.ErrorLogFile(DC.ERRFILELOC, "EcoMy1004RN:" + ex.ToString());
                            }
                        }
                    }
                    else
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book not checked out";
                    }
                }
                closeConnection();
            }
            DC.enterCriticalArea = false;
            return sts;
        }

        private bool checkPatronLimit()
        {
            bool sts = false;
            try
            {
                // Check if patron issue count from circulation list
                using (SqlCommand cmd = new SqlCommand("select count(*) from Circulation where status = 'Issued' and mem_id ='" + DC.dpID1 + "'", DC.mainSqlConnect))
                {
                    sts = (Int32)cmd.ExecuteScalar() < 5 ? true : false;
                    cmd.Dispose();
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "eSQ00011:" + e.ToString());
            }
            return sts;
        }

        #endregion
        // Function which does MySqlL1tion
        public bool sqlFunction(string query, string func)
        {
            DC.enterCriticalArea = true;
            bool sts = true;
            if (initConnection())
            {
                try
                {
                    if (func == "PatronNameRetreive")
                    {
                        SqlCommand cmd = new SqlCommand("FetchMemberDetails_ForRFDevice", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@memberId", SqlDbType.Int);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.dpID;

                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                if (!dr.IsDBNull(0))
                                {
                                    DC.userName = dr.GetString(1);
                                }
                            }
                        }
                    }
                    else if (func == "PatronNameRetreive2")
                    {
                        SqlCommand cmd = new SqlCommand("Library.SearchStudentOrStaffId", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@search", SqlDbType.NVarChar);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.dpID;
                        SqlParameter custId1 = cmd.Parameters.Add("@libraryId", SqlDbType.SmallInt);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = 1;
                        DC.oDetails = new Int32[11];
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {

                            while (dr.Read())
                            {
                                if (!dr.IsDBNull(0))
                                {

                                    DC.oDetails[0] = dr.GetInt32(dr.GetOrdinal("t"));
                                }
                                if (!dr.IsDBNull(1))
                                {
                                    DC.oDetails[1] = dr.GetInt32(dr.GetOrdinal("id"));

                                }
                                if (!dr.IsDBNull(2))
                                {
                                    DC.userName = dr.GetString(2);
                                }
                            }
                        }
                    }
                    else if (func == "ServerAuthenticate")
                    {
                        DC.Sqlsts = false;
                        SqlCommand cmd = new SqlCommand("HR.AuthenticateUser", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@LoginCode", SqlDbType.NVarChar);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = "rfid";

                        SqlParameter custId1 = cmd.Parameters.Add("@UserPassword", SqlDbType.NVarChar);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("rfid"));

                        SqlParameter custId2 = cmd.Parameters.Add("@moduleName", SqlDbType.NVarChar);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = "Library";

                        SqlParameter custId3 = cmd.Parameters.Add("@IPAddr", SqlDbType.NVarChar);
                        custId3.Direction = ParameterDirection.Input;
                        custId3.Value = "-";

                        SqlParameter custId4 = cmd.Parameters.Add("@SessId", SqlDbType.NVarChar);
                        custId4.Direction = ParameterDirection.Input;
                        custId4.Value = "-";

                        SqlParameter custId5 = cmd.Parameters.Add("@Browser", SqlDbType.VarChar);
                        custId5.Direction = ParameterDirection.Input;
                        custId5.Value = "-";

                        SqlParameter custId6 = cmd.Parameters.Add("@BVersion", SqlDbType.VarChar);
                        custId6.Direction = ParameterDirection.Input;
                        custId6.Value = "-";

                        SqlParameter custId7 = cmd.Parameters.Add("@PCUSName", SqlDbType.NVarChar);
                        custId7.Direction = ParameterDirection.Input;
                        custId7.Value = "-";

                        cmd.Parameters.Add("@result", SqlDbType.TinyInt).Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        int temp = int.Parse(cmd.Parameters["@result"].Value.ToString());
                        if (temp == 1)
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            DC.Sqlsts = true;
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    if (!dr.IsDBNull(0))
                                    {
                                        DC.luserid = dr.GetInt16(0);

                                    }
                                    if (!dr.IsDBNull(4))
                                    {
                                        DC.lloginidint = dr.GetInt64(4);


                                    }
                                }
                            }
                        }

                    }
                    else if (func == "IssueFunc")
                    {
                        SqlCommand cmd = new SqlCommand("IssueBookToPatron_ForRFDevice", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@accNo ", SqlDbType.Int);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = query;
                        SqlParameter custId1 = cmd.Parameters.Add("@libId", SqlDbType.Int);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = 1;
                        SqlParameter custId2 = cmd.Parameters.Add("@memberId", SqlDbType.NVarChar);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = DC.dpID;
                        SqlParameter custId3 = cmd.Parameters.Add("@currentDate", SqlDbType.NVarChar);
                        custId3.Direction = ParameterDirection.Input;
                        DateTime tempTime = DateTime.Now;
                        custId3.Value = tempTime.ToString("dd/MM/yyyy");
                        SqlParameter custId4 = cmd.Parameters.Add("@dueDate", SqlDbType.NVarChar);
                        custId4.Direction = ParameterDirection.Input;
                        custId4.Value = tempTime.AddDays(15).ToString("dd/MM/yyyy");
                        SqlParameter custId5 = cmd.Parameters.Add("@issueTime", SqlDbType.NVarChar);
                        custId5.Direction = ParameterDirection.Input;
                        custId5.Value = tempTime.ToString("dd/MM/yyyy HH:mm:ss tt");
                        SqlParameter custId6 = cmd.Parameters.Add("@loginNo ", SqlDbType.SmallInt);
                        custId6.Direction = ParameterDirection.Input;
                        custId6.Value = 8;
                        cmd.Parameters.Add("@transResult", SqlDbType.NVarChar, 300).Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        DC.db2msg = cmd.Parameters["@transResult"].Value.ToString();

                    }

                    else if (func == "IssueFunc2")
                    {
                        SqlCommand cmd = new SqlCommand("Library.IssueResourcestoMember", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@list", SqlDbType.NVarChar, 1000);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.bookInternalId;
                        SqlParameter custId1 = cmd.Parameters.Add("@memberType", SqlDbType.TinyInt);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = DC.oDetails[0];
                        SqlParameter custId2 = cmd.Parameters.Add("@memberId", SqlDbType.Int);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = DC.oDetails[1];
                        SqlParameter custId3 = cmd.Parameters.Add("@typeId", SqlDbType.SmallInt);
                        custId3.Direction = ParameterDirection.Input;
                        custId3.Value = 1;
                        SqlParameter custId4 = cmd.Parameters.Add("@txDate", SqlDbType.NVarChar, 10);
                        custId4.Direction = ParameterDirection.Input;
                        custId4.Value = DateTime.Now.ToString("dd/MM/yyyy");
                        SqlParameter custId5 = cmd.Parameters.Add("@acadYearId ", SqlDbType.SmallInt);
                        custId5.Direction = ParameterDirection.Input;
                        custId5.Value = 4;
                        SqlParameter custId6 = cmd.Parameters.Add("@libraryId", SqlDbType.SmallInt);
                        custId6.Direction = ParameterDirection.Input;
                        custId6.Value = 1;
                        SqlParameter custId7 = cmd.Parameters.Add("@locationId", SqlDbType.SmallInt);
                        custId7.Direction = ParameterDirection.Input;
                        custId7.Value = 1;
                        SqlParameter custId8 = cmd.Parameters.Add("@remarks", SqlDbType.NVarChar, 2000);
                        custId8.Direction = ParameterDirection.Input;
                        custId8.Value = "";
                        SqlParameter custId9 = cmd.Parameters.Add("@userId", SqlDbType.SmallInt);
                        custId9.Direction = ParameterDirection.Input;
                        custId9.Value = DC.luserid;
                        SqlParameter custId10 = cmd.Parameters.Add("@loginId", SqlDbType.BigInt);
                        custId10.Direction = ParameterDirection.Input;
                        custId10.Value = DC.lloginidint;

                        SqlParameter custId11 = cmd.Parameters.Add("@result ", SqlDbType.NVarChar, 350);
                        custId11.Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        DC.db2msg = custId11.Value.ToString();
                    }
                    else if (func == "ReturnFunc")
                    {
                        SqlCommand cmd = new SqlCommand("ReturnBookToPatron_ForRFDevice", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@accNo ", SqlDbType.Int);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = query;
                        SqlParameter custId1 = cmd.Parameters.Add("@libId", SqlDbType.Int);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = 1;
                        SqlParameter custId2 = cmd.Parameters.Add("@memberId", SqlDbType.NVarChar);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = "55555";
                        SqlParameter custId3 = cmd.Parameters.Add("@currentDate", SqlDbType.NVarChar);
                        custId3.Direction = ParameterDirection.Input;
                        DateTime tempTime = DateTime.Now;
                        custId3.Value = tempTime.ToString("dd/MM/yyyy");
                        SqlParameter custId4 = cmd.Parameters.Add("@dueDate", SqlDbType.NVarChar);
                        custId4.Direction = ParameterDirection.Input;
                        custId4.Value = tempTime.AddDays(15).ToString("dd/MM/yyyy");
                        SqlParameter custId5 = cmd.Parameters.Add("@issueTime", SqlDbType.NVarChar);
                        custId5.Direction = ParameterDirection.Input;
                        custId5.Value = tempTime.ToString("dd/MM/yyyy HH:mm:ss tt");
                        SqlParameter custId6 = cmd.Parameters.Add("@loginNo ", SqlDbType.SmallInt);
                        custId6.Direction = ParameterDirection.Input;
                        custId6.Value = 8;
                        cmd.Parameters.Add("@transResult", SqlDbType.NVarChar, 300).Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        DC.db2msg = cmd.Parameters["@transResult"].Value.ToString();

                    }
                    else if (func == "ReturnFunc2")
                    {
                        SqlCommand cmd = new SqlCommand("Library.ReturnResourceForTransaction", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;


                        SqlParameter custId1 = cmd.Parameters.Add("@acadYearId ", SqlDbType.SmallInt);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = 4;
                        SqlParameter custId2 = cmd.Parameters.Add("@libraryId", SqlDbType.SmallInt);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = 1;
                        SqlParameter custId3 = cmd.Parameters.Add("@locationId", SqlDbType.SmallInt);
                        custId3.Direction = ParameterDirection.Input;
                        custId3.Value = 1;
                        SqlParameter custId4 = cmd.Parameters.Add("@txId", SqlDbType.BigInt);
                        custId4.Direction = ParameterDirection.Input;
                        custId4.Value = DC.bookInternalId;
                        SqlParameter custId5 = cmd.Parameters.Add("@userId", SqlDbType.SmallInt);
                        custId5.Direction = ParameterDirection.Input;
                        custId5.Value = DC.luserid;
                        SqlParameter custId6 = cmd.Parameters.Add("@fine", SqlDbType.Decimal);
                        custId6.Direction = ParameterDirection.Input;
                        custId6.Value = 0;
                        SqlParameter custId7 = cmd.Parameters.Add("@isFineCollected", SqlDbType.TinyInt);
                        custId7.Direction = ParameterDirection.Input;
                        custId7.Value = 0;
                        SqlParameter custId8 = cmd.Parameters.Add("@loginId", SqlDbType.BigInt);
                        custId8.Direction = ParameterDirection.Input;
                        custId8.Value = DC.lloginidint;
                        SqlParameter custId9 = cmd.Parameters.Add("@resxTypeId", SqlDbType.SmallInt);
                        custId9.Direction = ParameterDirection.Input;
                        custId9.Value = 1;
                        SqlParameter custId10 = cmd.Parameters.Add("@result ", SqlDbType.NVarChar, 350);
                        custId10.Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        DC.db2msg = custId10.Value.ToString();
                    }
                    else if (func == "BookRetreive")
                    {
                        SqlCommand cmd = new SqlCommand("FetchBookDetails_ForRFDevice", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@accNo", SqlDbType.Int);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = query;

                        SqlParameter custId1 = cmd.Parameters.Add("@libId", SqlDbType.TinyInt);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = 1;

                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                if (!dr.IsDBNull(0))
                                {
                                    DC.TitleId = dr.GetString(1);
                                }
                            }
                        }
                    }
                    else if (func == "BookRetreive2")
                    {
                        SqlCommand cmd = new SqlCommand("Library.SearchAccessionNo", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@search", SqlDbType.NVarChar, 350);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = query;

                        SqlParameter custId1 = cmd.Parameters.Add("@libraryId", SqlDbType.SmallInt);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = 1;
                        DC.BookStatus2 = 1;
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                DC.TitleId = dr["tl"].ToString();
                                DC.BookStatus2 = int.Parse(dr["st"].ToString());
                                if (DC.Functionality == 0)
                                    DC.bookInternalId = Int64.Parse(dr["id"].ToString());
                                else
                                    DC.bookInternalId = Int64.Parse(dr["txId"].ToString());
                            }
                        }
                    }

                    // LibsoftSQL

                    else if (func == "LibSoftPatronNameRetreive")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT Name FROM Patron_details WHERE MemberID = '" + DC.dpID + "'", DC.sqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.userName = dr.GetString(0);
                                }

                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1001:" + e.ToString());
                        }
                    }
                    else if (func == "LibSoftBookRetreive")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT Title, Reference FROM MasterMaterial WHERE Access_No = '" + DC.ItemId + "'", DC.sqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.TitleId = dr.GetString(0);
                                    DC.bookInternalId = dr.GetString(1) == "Yes" ? 0 : 1;
                                }

                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1002:" + e.ToString());
                        }

                    }
                    else if (func == "LibSoftPatronDetailRetreiveIssue")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT COUNT(*) OVER (),c.Access_No, c.Due_Date, b.Title FROM circulation c LEFT JOIN MasterMaterial b on c.Access_No = b.Access_No WHERE c.MemberID = '" + DC.dpID + "'", DC.sqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            bool firstTime = true;
                            int count = 0;
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    if (firstTime == true)
                                    {
                                        int temp = dr.GetInt32(0);
                                        DC.IssueBookDetails = new string[temp];
                                        DC.OverdueBookDetails = new string[temp];
                                        firstTime = false;
                                    }
                                    try
                                    {
                                        DateTime temp = dr.GetDateTime(2);
                                        if (temp.ToLocalTime() < DateTime.Now.ToLocalTime())
                                            DC.OverdueBookDetails[count++] = dr.GetString(1) + ";" + temp.ToString("dd/MM/yy") + ";" + dr.GetString(3);
                                        else
                                            DC.IssueBookDetails[count++] = dr.GetString(1) + ";" + temp.ToString("dd/MM/yy") + ";" + dr.GetString(3);
                                    }
                                    catch (Exception e)
                                    {
                                        DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1007:" + e.ToString());

                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1006:" + e.ToString());
                        }

                    }

                    else if (func == "LibSoftValidIssue")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT dbo.getValidIssue(@accNo,@MemberID, @validDate)", DC.sqlConnect);
                        SqlParameter custId1 = cmd.Parameters.Add("@accNo ", SqlDbType.VarChar, 100);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = DC.ItemId;
                        SqlParameter custId2 = cmd.Parameters.Add("@MemberID ", SqlDbType.VarChar, 100);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = DC.dpID;
                        SqlParameter custId3 = cmd.Parameters.Add("@validDate ", SqlDbType.DateTime);
                        custId3.Direction = ParameterDirection.Input;
                        custId3.Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        try
                        {
                            var temp = cmd.ExecuteScalar();
                            if (temp != null)
                                DC.db2msg = temp.ToString();
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1003:" + e.ToString());
                        }

                    }
                    else if (func == "LibSoftIssueFunc")
                    {
                        SqlCommand cmd = new SqlCommand("lib_transIssue", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter custId1 = cmd.Parameters.Add("@varMemberid ", SqlDbType.VarChar, 50);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = DC.dpID;
                        SqlParameter custId2 = cmd.Parameters.Add("@varAccno ", SqlDbType.VarChar, 50);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = DC.ItemId;
                        SqlParameter custId3 = cmd.Parameters.Add("@varUsername ", SqlDbType.VarChar, 50);
                        custId3.Direction = ParameterDirection.Input;
                        custId3.Value = DC.dAHolder[(int)DC.dAName.TerminalID2];
                        try
                        {
                            var temp = cmd.ExecuteScalar();
                            //     if (temp != null)
                            //         DC.db2msg = temp.ToString();
                            //      DC.ErrorLogFile(DC.ERRFILELOC, "Procedure:" + DC.db2msg);
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1004:" + e.ToString());
                            DC.db2msg = "Item checked out to another patron";
                        }

                    }
                    else if (func == "LibsoftFine")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT Fine FROM KioskFine WHERE Access_No = '" + DC.ItemId + "' AND Date_Of_Return ='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'", DC.sqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.ItemDueDate = dr.GetInt32(0).ToString();
                                }

                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1012:" + e.ToString());
                        }
                    }
                    else if (func == "LibSoftBookIssued")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT Access_No FROM Circulation WHERE Access_No = '" + DC.ItemId + "'", DC.sqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                DC.db2msg = "Yes";
                            }
                            else
                                DC.db2msg = "Item in stock";
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1013:" + e.ToString());
                        }
                    }
                    else if (func == "LibSoftItemDueDate")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT Due_Date FROM Circulation WHERE Access_No = '" + DC.ItemId + "'", DC.sqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.ItemDueDate = dr.GetDateTime(0).ToString("dd/MM/yy");
                                }

                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1002:" + e.ToString());
                        }
                        /* SqlCommand cmd = new SqlCommand("SELECT dbo.getDuedate(@varAccno,@varMemberid, @varIssueDate)", DC.sqlConnect);
                         SqlParameter custId1 = cmd.Parameters.Add("@varAccno ", SqlDbType.VarChar, 100);
                         custId1.Direction = ParameterDirection.Input;
                         custId1.Value = DC.ItemId;
                         SqlParameter custId2 = cmd.Parameters.Add("@varMemberid ", SqlDbType.VarChar, 50);
                         custId2.Direction = ParameterDirection.Input;
                         custId2.Value = DC.dpID;
                         SqlParameter custId3 = cmd.Parameters.Add("@varIssueDate ", SqlDbType.DateTime);
                         custId3.Direction = ParameterDirection.Input;
                         custId3.Value = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                         try
                         {
                             var temp = cmd.ExecuteScalar();
                             if (temp != null)
                                 DC.db2msg = temp.ToString();
                         }
                         catch (Exception e)
                         {
                             DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1005:" + e.ToString());
                         }*/
                    }
                    else if (func == "LibSoftgetFine")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT dbo.getDuefine(@memberid,@accno, @varToday)", DC.sqlConnect);
                        SqlParameter custId1 = cmd.Parameters.Add("@memberid ", SqlDbType.VarChar, 50);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = DC.dpID;
                        SqlParameter custId2 = cmd.Parameters.Add("@accno ", SqlDbType.VarChar, 50);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = DC.ItemId;
                        SqlParameter custId3 = cmd.Parameters.Add("@varToday ", SqlDbType.DateTime);
                        custId3.Direction = ParameterDirection.Input;
                        custId3.Value = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                        try
                        {
                            var temp = cmd.ExecuteScalar();
                            if (temp != null)
                                DC.ItemDueDate = temp.ToString();
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1006:" + e.ToString());
                        }
                        DC.db2msg = "Fine Calculation Failed";
                    }
                    else if (func == "LibSoftReturnRenewalFunc")
                    {
                        SqlCommand cmd = new SqlCommand("lib_transaction_cqr", DC.sqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter custId1 = cmd.Parameters.Add("@varMode ", SqlDbType.VarChar, 10);
                        custId1.Direction = ParameterDirection.Input;
                        custId1.Value = query;
                        /* SqlParameter custId2 = cmd.Parameters.Add("@varMemberid ", SqlDbType.VarChar, 20);
                         custId2.Direction = ParameterDirection.Input;
                         custId2.Value = DC.dpID;*/
                        SqlParameter custId2 = cmd.Parameters.Add("@varAccno ", SqlDbType.VarChar, 20);
                        custId2.Direction = ParameterDirection.Input;
                        custId2.Value = DC.ItemId;
                        /*   SqlParameter custId4 = cmd.Parameters.Add("@varFine", SqlDbType.Float);
                           custId4.Direction = ParameterDirection.Input;
                           custId4.Value = DC.ItemDueDate;
                           SqlParameter custId5 = cmd.Parameters.Add("@varUsername", SqlDbType.VarChar, 50);
                           custId5.Direction = ParameterDirection.Input;
                           custId5.Value = DC.dAHolder[(int)DC.dAName.TerminalID2];*/
                        try
                        {
                            var temp = cmd.ExecuteScalar();
                            if (temp != null)
                                DC.db2msg = temp.ToString();
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLI1007:" + e.ToString());
                        }
                    }
                    else if (func == "eGrantalaya_PatronName")
                    {

                        SqlCommand cmd = new SqlCommand("SELECT MEM_ID, MEM_Name FROM MEMBERSHIPS WHERE MEM_NO = '" + DC.dpID + "'", DC.mainSqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    DC.dpID1 = dr.GetDecimal(0).ToString();
                                    DC.userName = dr.GetString(1);
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM001:" + e.ToString());
                        }
                    }
                    else if (func == "eGrantalaya_PatronDetailRetrieve")
                    {
                        SqlCommand cmd = new SqlCommand("SELECT c.ACCESSION_NO,NULL,a.Due_Date FROM ((circulation a left join MEMBERSHIPS b on a.mem_id = b.mem_id) JOIN holdings c on a.HOLD_ID = c.HOLD_ID) WHERE a.status ='Issued' and b.MEM_NO = '" + DC.dpID + "' union all SELECT NULL, c.COPY_ID, a.Due_Date FROM((circulation a left join MEMBERSHIPS b on a.mem_id = b.mem_id) JOIN LOOSE_ISSUES_COPIES c on a.COPY_ID = c.COPY_ID) WHERE a.status = 'Issued' and b.MEM_NO = '" + DC.dpID + "'", DC.mainSqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                string temp = "";
                                string tempO = "";
                                while (dr.Read())
                                {
                                    try
                                    {
                                        DateTime tempDate = dr.GetDateTime(2);
                                        if (DateTime.Compare(tempDate.Date, DateTime.Now.Date) > 0)
                                        {
                                            if ((!dr.IsDBNull(0)))
                                                temp += dr[0].ToString();
                                            else
                                                temp += dr[1].ToString();
                                            temp += ";";
                                            temp += tempDate.ToString("dd/MM/yy");
                                            temp += "**";
                                        }
                                        else
                                        {
                                            if ((!dr.IsDBNull(0)))
                                                tempO += dr[0].ToString();
                                            else
                                                temp += dr[1].ToString();
                                            tempO += ";";
                                            tempO += tempDate.ToString("dd/MM/yy");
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
                    else if (func == "eGrantalaya_ItemName")
                    {

                        SqlCommand cmd = new SqlCommand("SELECT TITLE FROM BOOKS_ACC_REGISTER_VIEW WHERE ACCESSION_NO = '" + DC.ItemId + "'", DC.mainSqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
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
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM001:" + e.ToString());
                        }

                    }
                    else if (func == "eGrantalaya_ItemDetailName")
                    {

                        SqlCommand cmd = new SqlCommand("SELECT a.TITLE,CASE WHEN b.STA_CODE = 1 THEN 'Available' ELSE 'Issued' END ,a.AUTHOR1,a.PUB_NAME  FROM BOOKS_ACC_REGISTER_VIEW a left join Holdings b on a.ACCESSION_NO = b.ACCESSION_NO WHERE a.ACCESSION_NO = '" + DC.ItemId + "'", DC.mainSqlConnect);
                        cmd.CommandType = CommandType.Text;
                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    for (int i = 0; i < 4; i++)
                                    {
                                        if (!dr.IsDBNull(i))
                                            DC.DetItemInfo[i] = dr.GetString(i);
                                        else
                                            DC.DetItemInfo[i] = "-";
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM001:" + e.ToString());
                        }

                    }
                    //SONA - JAMAL

                    else if (func == "PalPap_PatronNameRetreive")
                    {
                        //[spuLibraryStudentDetails]
                        SqlCommand cmd = new SqlCommand("spuLibraryStudentDetails", DC.mainSqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@patronid", SqlDbType.VarChar, 50);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.dpID;

                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "true");
                            while (dr.Read())
                            {
                                if (!dr.IsDBNull(0))
                                {
                                    DC.userName = dr.GetString(1);
                                }
                            }
                        }
                        dr.Close();
                    }
                    else if (func == "PalPap_BookRetrieve")
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("spuLibraryBookDetails", DC.mainSqlConnect);
                            cmd.CommandType = CommandType.StoredProcedure;

                            SqlParameter custId = cmd.Parameters.Add("@itemid", SqlDbType.VarChar, 50);

                            custId.Direction = ParameterDirection.Input;
                            custId.Value = DC.ItemId;
                            SqlDataReader dr = cmd.ExecuteReader();

                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    if (!dr.IsDBNull(0))
                                    {
                                        DC.TitleId = dr.GetString(0);
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM1004:" + e.ToString());
                        }
                    }
                    if (func == "PalPap_IssueFunc")
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("dbo.spuLibraryIssueBook", DC.mainSqlConnect);
                            cmd.CommandType = CommandType.StoredProcedure;

                            SqlParameter custId = cmd.Parameters.Add("@patronid", SqlDbType.VarChar, 15);
                            custId.Direction = ParameterDirection.Input;
                            custId.Value = DC.dpID.ToString();

                            SqlParameter custId1 = cmd.Parameters.Add("@ItemId", SqlDbType.VarChar, 50);
                            custId1.Direction = ParameterDirection.Input;
                            custId1.Value = DC.ItemId;

                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, "issuecheck:" + "true");

                                if (!dr.HasRows)
                                {
                                    DC.ErrorLogFile(DC.ERRFILELOC, "issuechecknorow:" + "true");
                                }
                                else if (dr.HasRows)
                                {
                                    DC.ErrorLogFile(DC.ERRFILELOC, "issuecheckRow:" + "true");
                                    while (dr.Read())
                                    {
                                        DC.ErrorLogFile(DC.ERRFILELOC, "issuecheckRead:" + "true");
                                        if (!dr.IsDBNull(5))
                                        {
                                            DC.ErrorLogFile(DC.ERRFILELOC, "issuecheckStatus:" + "true");
                                            DC.db2msg = dr.GetString(5);
                                        }
                                        if (DC.db2msg == "Success")
                                        {
                                            DC.ErrorLogFile(DC.ERRFILELOC, "issuecheckStatuscheck:" + "true");
                                            if (!dr.IsDBNull(4))
                                            {
                                                DC.ErrorLogFile(DC.ERRFILELOC, "issuecheckDate:" + "true");
                                                DC.ItemDueDate = dr.GetString(4);
                                            }
                                            DC.ItemSts = true;
                                        }
                                        else
                                        {
                                            DC.ErrorLogFile(DC.ERRFILELOC, "issuecheckDate:" + "true");
                                            DC.db2msg = dr.GetString(6);
                                        }

                                        DC.ErrorLogFile(DC.ERRFILELOC, $"ItemSts: {DC.ItemSts}, ItemDueDate: {DC.ItemDueDate}, TitleId: {DC.TitleId}");
                                    }
                                }
                            }

                        }

                        catch (SqlException ex)
                        {

                            DC.db2msg = ex.Message;
                            DC.ItemSts = false; DC.ErrorLogFile(DC.ERRFILELOC, $"Error occurred while processing data: {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            // Handle other exceptions
                            DC.ErrorLogFile(DC.ERRFILELOC, "Error: " + ex.Message);
                            // You might want to handle the error further or log it
                        }
                    }
                    else if (func == "PalPap_ReturnFunc")
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("dbo.spuLibraryReturnBook", DC.mainSqlConnect);
                            cmd.CommandType = CommandType.StoredProcedure;
                            SqlParameter itemIdParam = cmd.Parameters.Add("@itemid", SqlDbType.VarChar, 100);
                            itemIdParam.Direction = ParameterDirection.Input;
                            itemIdParam.Value = DC.ItemId;

                            SqlParameter responseStatusParam = cmd.Parameters.Add("@responseStatus", SqlDbType.VarChar, 30);
                            responseStatusParam.Direction = ParameterDirection.Output;

                            SqlParameter errorMessageParam = cmd.Parameters.Add("@errorMessage", SqlDbType.VarChar, 500);
                            errorMessageParam.Direction = ParameterDirection.Output;

                            cmd.ExecuteNonQuery();

                            string responseStatus = responseStatusParam.Value.ToString();
                            string errorMessage = errorMessageParam.Value.ToString();

                            if (responseStatus == "Success")
                            {
                                DC.db2msg = responseStatus;
                                DC.ErrorLogFile(DC.ERRFILELOC, "Return-True");
                            }
                            else
                            {
                                DC.db2msg = errorMessage; // Populate the error message
                                DC.ErrorLogFile(DC.ERRFILELOC, "Return-False: " + errorMessage);
                            }
                        }
                        catch (SqlException ex)
                        {
                            // Handle SQL errors
                            DC.ErrorLogFile(DC.ERRFILELOC, "SQL Error: " + ex.Message);
                            // You might want to handle the error further or log it
                        }
                        catch (Exception ex)
                        {
                            // Handle other exceptions
                            DC.ErrorLogFile(DC.ERRFILELOC, "Error: " + ex.Message);
                            // You might want to handle the error further or log it
                        }
                    }
                    else if (func == "PalPap_RenewFunc")
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("dbo.spuLibraryRenewBook", DC.mainSqlConnect);
                            cmd.CommandType = CommandType.StoredProcedure;
                            SqlParameter itemIdParam = cmd.Parameters.Add("@patronid", SqlDbType.VarChar, 50);
                            itemIdParam.Direction = ParameterDirection.Input;
                            itemIdParam.Value = DC.dpID;
                            SqlParameter custId2 = cmd.Parameters.Add("@itemid", SqlDbType.VarChar, 50);
                            custId2.Direction = ParameterDirection.Input;
                            custId2.Value = DC.ItemId;

                            SqlParameter dueDateParam = cmd.Parameters.Add("@dueDt", SqlDbType.DateTime);
                            // SqlParameter dueDateParam = cmd.Parameters.Add("@dueDt", SqlDbType.VarChar, 30);
                            dueDateParam.Direction = ParameterDirection.Output;

                            SqlParameter responseStatusParam = cmd.Parameters.Add("@responseStatus", SqlDbType.VarChar, 30);
                            responseStatusParam.Direction = ParameterDirection.Output;

                            SqlParameter errorMessageParam = cmd.Parameters.Add("@errorMessage", SqlDbType.VarChar, 500);
                            errorMessageParam.Direction = ParameterDirection.Output;

                            cmd.ExecuteNonQuery();

                            string responseStatus = responseStatusParam.Value.ToString();
                            string errorMessage = errorMessageParam.Value.ToString();
                            DC.ItemDueDate = dueDateParam.Value.ToString();
                            if (responseStatus == "Success")
                            {
                                DC.db2msg = responseStatus;
                                DC.ErrorLogFile(DC.ERRFILELOC, "Renewal-True");
                            }
                            else
                            {
                                DC.db2msg = errorMessage; // Populate the error message
                                DC.ErrorLogFile(DC.ERRFILELOC, "Renewal-False: " + errorMessage);
                            }
                        }
                        catch (SqlException ex)
                        {
                            // Handle SQL errors
                            DC.db2msg = ex.Message;
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.db2msg);
                            // You might want to handle the error further or log it
                        }
                        catch (Exception ex)
                        {
                            // Handle other exceptions
                            DC.db2msg = "Error: " + ex.Message;
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.db2msg);
                            // You might want to handle the error further or log it
                        }
                    }
                    else if (func == "PalPap_PatronDetailRetrieve")
                    {
                        SqlCommand cmd = new SqlCommand("spuLibraryPatronDetailsRetrieve", DC.mainSqlConnect);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter custId = cmd.Parameters.Add("@patronid", SqlDbType.VarChar, 50);
                        custId.Direction = ParameterDirection.Input;
                        custId.Value = DC.dpID;

                        try
                        {
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.HasRows)
                            {
                                string temp = "";
                                string tempO = "";
                                while (dr.Read())
                                {
                                    try
                                    {
                                        string tempDate = dr[2].ToString();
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

                                DC.IssueBookDetails = temp.Split(new string[] { "**" }, StringSplitOptions.None);
                                DC.ErrorLogFile(DC.ERRFILELOC, string.Join(", ", DC.IssueBookDetails));
                                DC.OverdueBookDetails = tempO.Split(new string[] { "**" }, StringSplitOptions.None);
                                DC.ErrorLogFile(DC.ERRFILELOC, string.Join(", ", DC.OverdueBookDetails));

                            }
                            dr.Close();
                        }
                        catch (Exception e)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "ECoSqLISRM1003:" + e.ToString());
                        }
                    }

                }
                // Catch if any exception
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, ex.ToString());
                    DC.errMsg = "Executing command failed";
                    sts = false;
                }
                closeConnection();
            }
            else
            {
                DC.serverConnect = false;
                sts = false;
            }
            DC.enterCriticalArea = false;
            return sts;
        }

    }
}