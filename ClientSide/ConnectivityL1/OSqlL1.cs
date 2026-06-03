using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;

namespace _2CQR
{
   /* public class OSqlL1
    {
        public bool initConnection(string fileName)
        {
            try
            {
                DC.OSqlConnect = new OleDbConnection(@"provider=Microsoft.Jet.OLEDB.4.0;Data Source='" + fileName + "';Extended Properties=Excel 8.0;");
                DC.OSqlConnect.Open();
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EcoOs1001:" + e.ToString());
                return false;
            }
        }

        public bool sqlFunction(string fileName, string query, string type)
        {
            DC.ds = new DataSet();
            try
            {
                OleDbCommand command = new OleDbCommand(query + ";", DC.OSqlConnect);

                if ((type == "Create") || (type == "Insert"))
                {
                    command.ExecuteNonQuery();
                }
                else
                {
                    DataTable dt = new DataTable();
                    OleDbDataAdapter da = new OleDbDataAdapter(command);
                    da.Fill(dt);
                    DC.ds.Tables.Add(dt);
                }
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EcoOs1002:" + e.ToString());
                closeConnection();
                initConnection(fileName);
                return false;
            }
        }

        public bool closeConnection()
        {
            try
            {
                DC.OSqlConnect.Close();
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EcoOs1003:" + e.ToString());
                return false;
            }
        }
    }*/
}
