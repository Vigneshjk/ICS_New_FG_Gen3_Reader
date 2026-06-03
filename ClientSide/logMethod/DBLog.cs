using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class DBLog : InterLogMethod
    {
        string[] functionality = new string[] { "Issue", "Return", "Accounts", "Renew" };
        public virtual void logdata(string data)
        {
            try
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "logdata() START");

                DemoSql sql = new DemoSql();
                DC.Sqlsts = false;

                // Safe replace
                DC.TitleId = (DC.TitleId ?? "").Replace("'", "");

                string transtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string insertSql =
                    "Insert into ICSlog " +
                    "(functionality,itemid,patronid,title,duedate,status,remarks,transtime,system,username) values (" +
                    "'" + functionality[DC.Functionality] + "'," +
                    "'" + DC.ItemId + "'," +
                    "'" + DC.dpID + "'," +
                    "N'" + DC.TitleId + "'," +
                    "'" + DC.ItemDueDate + "'," +
                    "'" + DC.ItemSts + "'," +
                    "'" + DC.ItemErr_FullText + "'," +
                    "'" + transtime + "'," +
                    "'" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "'," +
                    "'" + DC.usernameDB + "')";

                // 🔹 LOG QUERY
                DC.ErrorLogFile(DC.ERRFILELOC, "SQLServer Insert Query: " + insertSql);

                // 🔹 SQL SERVER INSERT
                sql.sqlFunction(insertSql, "Insert");

                DC.ErrorLogFile(DC.ERRFILELOC, "SQLServer Insert Completed");

                // 🔹 MYSQL INSERT
                if (DC.dAHolder[(int)DC.dAName.KohaUpdate] == "Y")
                {
                    MySqlL1 mySqlL1 = new MySqlL1();

                    if (mySqlL1.initConnection())
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "MySQL Connection SUCCESS");

                        string mysqlInsert =
                            "Insert into ICSlog " +
                            "(functionality,itemid,patronid,title,duedate,status,remarks,transtime,`system`,username) values (" +
                            "'" + functionality[DC.Functionality] + "'," +
                            "'" + DC.ItemId + "'," +
                            "'" + DC.dpID + "'," +
                            "N'" + DC.TitleId + "'," +
                            "'" + DC.ItemDueDate + "'," +
                            "'" + DC.ItemSts + "'," +
                            "'" + DC.ItemErr_FullText + "'," +
                            "'" + transtime + "'," +
                            "'" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "'," +
                            "'" + DC.usernameDB + "')";

                        // 🔹 LOG MYSQL QUERY
                        DC.ErrorLogFile(DC.ERRFILELOC, "MySQL Insert Query: " + mysqlInsert);

                        mySqlL1.MySqlFunction(mysqlInsert, "Insert");
                        mySqlL1.closeConnection();

                        DC.ErrorLogFile(DC.ERRFILELOC, "MySQL Insert Completed");
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "MySQL Connection FAILED");
                    }
                }

                DC.ErrorLogFile(DC.ERRFILELOC, "logdata() END");
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Errlogdata1001 EXCEPTION: " + ex);
            }
        }

        //public virtual void logdata(string data)
        //{
        //    try
        //    {
        //        DemoSql sql = new DemoSql();
        //        DC.Sqlsts = false;
        //        DC.TitleId = DC.TitleId.Replace("'", "");
        //        sql.sqlFunction("Insert into ICSlog (functionality,itemid,patronid,title,duedate,status,remarks,transtime,system,username) values ('" + functionality[DC.Functionality] + "','" + DC.ItemId + "','" + DC.dpID + "',N'" + DC.TitleId + "','" + DC.ItemDueDate + "','" + DC.ItemSts + "','" + DC.ItemErr_FullText + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + DC.usernameDB + "')", "Insert");
        //        if (DC.dAHolder[(int)DC.dAName.KohaUpdate] == "Y")
        //        {
        //            MySqlL1 mySqlL1 = new MySqlL1();
        //            if (mySqlL1.initConnection())
        //            {
        //                string insertQuery = "Insert into ICSlog (functionality,itemid,patronid,title,duedate,status,remarks,transtime,`system`,username) " +
        //                     "values ('" + functionality[DC.Functionality] + "','" + DC.ItemId + "','" + DC.dpID + "',N'" + DC.TitleId + "','" + DC.ItemDueDate + "','" + DC.ItemSts + "','" + DC.ItemErr_FullText + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + DC.dAHolder[(int)DC.dAName.TerminalID2] + "','" + DC.usernameDB + "')";
        //                mySqlL1.MySqlFunction(insertQuery, "Insert");
        //                mySqlL1.closeConnection();
        //            }
        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "Errlogdata1001:" + ex.ToString());
        //    }
        //}

        public virtual void onlinests(bool value)
        {

        }
    }
}
