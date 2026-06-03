using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace _2CQR
{
    public class WebLog : InterLogMethod
    {
        string[] functionality = new string[] { "Issue", "Return", "Accounts", "Renew" };

        public void logdata(string data)
        {

            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                var httpWebRequestQR = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.CentralAdminLink] + "ics");
                httpWebRequestQR.ContentType = "application/json";
                httpWebRequestQR.Method = "POST";
                httpWebRequestQR.Timeout = 2000;
                // string json = "{\"data\":[{ \"itemid\":\"" + DC.ItemId + "\", \"functionality\":\"" + functionality[DC.Functionality] + "\", \"patronid\":\"" + DC.dpID + "\", \"title\":\"" + DC.TitleId + "\", \"duedate\":\"" + DC.ItemDueDate + "\", \"status\":\"" + DC.ItemSts + "\", \"remarks\":\"" + DC.ItemErr + "\", \"system\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminSystem] + "\", \"datetime\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\" ,\"branch\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminBranch] + "\",\"university\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminUniversity] + "\",\"softwarename\":\"" + "ICS" + "\" }]}";
                string json = "{\"data\":[{ \"itemid\":\"" + DC.ItemId + "\", \"functionality\":\"" + functionality[DC.Functionality] + "\", \"patronid\":\"" + DC.dpID + "\", \"title\":\"" + DC.TitleId + "\", \"duedate\":\"" + DC.ItemDueDate + "\", \"status\":\"" + DC.ItemSts + "\", \"remarks\":\"" + DC.ItemErr + "\", \"system\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminSystem] + "\", \"datetime\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\" ,\"branch\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminBranch] + "\",\"university\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminUniversity] + "\",\"softwarename\":\"ICS\", \"username\":\"" + DC.Systemname + "\" }]}";
                DC.ErrorLogFile(DC.ERRFILELOC, "weblog" + json);

                using (var streamWriter = new StreamWriter(httpWebRequestQR.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Close();
                }
                var httpResponseQR = (HttpWebResponse)httpWebRequestQR.GetResponse();
                if (httpResponseQR.StatusCode.ToString() != "OK")
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "GetTokenFail" + httpResponseQR.StatusCode.ToString());
                    DC.ErrorLogFile(DC.WRNDBFILELOC, DC.ItemId + ";" + DC.Functionality + ";" + DC.dpID + ";" + DC.TitleId + ";" + DC.ItemDueDate + ";" + DC.ItemSts + ";" + DC.ItemErr + ";" + DC.dAHolder[(int)DC.dAName.CentralAdminSystem] + ";" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                }
                httpResponseQR.Close();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ServerProbWebApp" + ex.ToString());
                DC.ErrorLogFile(DC.WRNDBFILELOC, DC.ItemId + ";" + DC.Functionality + ";" + DC.dpID + ";" + DC.TitleId + ";" + DC.ItemDueDate + ";" + DC.ItemSts + ";" + DC.ItemErr + ";" + DC.dAHolder[(int)DC.dAName.CentralAdminSystem] + ";" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            }
        }

        public void onlinests(bool value)
        {
            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                var httpWebRequestQR = (HttpWebRequest)WebRequest.Create(DC.dAHolder[(int)DC.dAName.CentralAdminLink] + "monitoring");
                httpWebRequestQR.ContentType = "application/json";
                httpWebRequestQR.Method = "POST";
                httpWebRequestQR.Timeout = 2000;
               
                string json = "{\"data\":[{ \"system\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminSystem] + "\", \"status\":\"" + value + "\", \"datetime\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\" ,\"branch\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminBranch] + "\",\"university\":\"" + DC.dAHolder[(int)DC.dAName.CentralAdminUniversity] + "\",\"softwarename\":\"" + "ICS" + "\" }]}";
                using (var streamWriter = new StreamWriter(httpWebRequestQR.GetRequestStream()))
                {
                     streamWriter.Write(json);
                    streamWriter.Close();
                }
                var httpResponseQR = (HttpWebResponse)httpWebRequestQR.GetResponse();
                if (httpResponseQR.StatusCode.ToString() != "OK")
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "GetTokenFailMonitor" + httpResponseQR.StatusCode.ToString());
                }
                httpResponseQR.Close();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrorWebAppMonitor" + ex.ToString());
            }
        }
    }
}