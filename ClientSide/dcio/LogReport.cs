using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace _2CQR
{
    public class LogReport
    {
       // OSqlL1 sql = new OSqlL1();
        public void LogReportMethod()
        {
            try
            {
            //    if (checkIfFilePresent())
                {
                    string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    if ((DC.Functionality == 0 || DC.Functionality == 3) && (DC.ItemSts == true))
                    {
                //        sql.sqlFunction(DC.REPORTFILELOC, "INSERT INTO [Sheet1] (PatronId, BookId, IssueDate, ReturnDate) VALUES ('" + DC.dpID + "','" + DC.ItemId + "','" + time + "','')", "Insert");
                    }
                    else if ((DC.Functionality == 1) && (DC.ItemSts == true))
                    {
               //         sql.sqlFunction(DC.REPORTFILELOC, "INSERT INTO [Sheet1] (PatronId, BookId, IssueDate, ReturnDate) VALUES ('" + DC.dpID + "','" + DC.ItemId + "','','" + time + "')", "Insert");

                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
            }
        }

        public bool checkIfFilePresent()
        {
            try
            {
                if (!File.Exists(DC.REPORTFILELOC))
                {
               //     sql.initConnection(DC.REPORTFILELOC);
                 //   sql.sqlFunction(DC.REPORTFILELOC, "CREATE TABLE [Sheet1] (PatronId VARCHAR, BookId VARCHAR, IssueDate VARCHAR, ReturnDate VARCHAR)", "Create");
                }
                else
                {
              //      sql.initConnection(DC.REPORTFILELOC);
                }
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
            }
            return false;
        }
    }
}
