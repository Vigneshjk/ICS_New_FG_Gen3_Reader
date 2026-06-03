using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Excel : InterConnectivity
    {
        public bool ServerConnection()
        {
            return true;
        }

        public bool OnlineStsCheck()
        {
            return true;
        }

        public bool PatronBaseRetrieve()
        {
         /*   LocalSql sql = new LocalSql();
            try
            {
                // Open the oledb connection with Excel and select all the data from it
                System.Data.OleDb.OleDbConnection MyConnection;
                System.Data.DataSet DtSet;
                System.Data.OleDb.OleDbDataAdapter MyCommand;
                MyConnection = new System.Data.OleDb.OleDbConnection(@"provider=Microsoft.Jet.OLEDB.4.0;Data Source='C:\2CQR\SelfService\ExcelPatron.xls';Extended Properties=Excel 8.0;");
                MyCommand = new System.Data.OleDb.OleDbDataAdapter("select name from [Sheet1$] where id = " + DC.dpID, MyConnection);
                MyCommand.TableMappings.Add("Table", "Net-informations.com");
                // Transfer the data to dataset
                DtSet = new System.Data.DataSet();
                MyCommand.Fill(DtSet);

                // Transfer from dataset to datagridview
                // Close the conneciton
                MyConnection.Close();
                // Ignore Header Row
                if (DtSet.Tables[0].Rows.Count > 0)
                {
                    DC.userName = DtSet.Tables[0].Rows[0][0].ToString();
                    return true;
                }
                else
                {
                    DC.errMsg = "User Not Found";
                    return false;
                }
            }
            // Catch if any exception occurs
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC,"The particular xl is opened in another application" + ex.ToString());
                DC.errMsg = "Problem with excel";
                return false;
            }*/
            return true;
        }

        public bool AuthenticateTrans()
        {
          /*  LocalSql sql = new LocalSql();
            try
            {
                // Open the oledb connection with Excel and select all the data from it
                System.Data.OleDb.OleDbConnection MyConnection;
                System.Data.DataSet DtSet;
                System.Data.OleDb.OleDbDataAdapter MyCommand;
                MyConnection = new System.Data.OleDb.OleDbConnection(@"provider=Microsoft.Jet.OLEDB.4.0;Data Source='C:\2CQR\SelfService\ExcelBook.xls';Extended Properties=Excel 8.0;");
                MyCommand = new System.Data.OleDb.OleDbDataAdapter("select name from [Sheet1$] where id = " + DC.ItemId, MyConnection);
                MyCommand.TableMappings.Add("Table", "Net-informations.com");
                // Transfer the data to dataset
                DtSet = new System.Data.DataSet();
                MyCommand.Fill(DtSet);

                // Transfer from dataset to datagridview
                // Close the conneciton
                MyConnection.Close();
                // Ignore Header Row
                if (DtSet.Tables[0].Rows.Count > 0)
                {
                    DC.TitleId = DtSet.Tables[0].Rows[0][0].ToString();
                    return true;
                }
                else
                {
                    DC.TitleId = "-";
                    return false;
                }
            }
            // Catch if any exception occurs
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC,"The particular xl is opened in another application" + ex.ToString());
                DC.errMsg = "Problem with excel";
                DC.TitleId = "-";
                return false;
            }*/
            return true;
        }

        public bool CheckAFI()
        {
            return true;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {

        }

        public bool getLibAccIssue(string itemId)
        {
            return false;
        }
        public bool getLibAccOverdue(string itemId)
        {
            return false;
        }

        public bool ItemInformation()
        {
            return true;
        }

        public bool PatronDetailRetreive()
        {
            return true;
        }
        public bool DetailedItemInformation()
        {
            return true;
        }
        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }
    }
}
