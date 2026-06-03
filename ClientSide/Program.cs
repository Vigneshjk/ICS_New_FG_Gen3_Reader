using System;
using System.Windows.Forms;
using SoftwareLicense;
using System.Text;
using System.Diagnostics;
using System.IO;

namespace _2CQR
{
    public class Program
    {
        // Main Entry to the Program
        [STAThread]
        public static void Main()
        {
            if (IsAnotherInstanceRunning())
            {
                MessageBox.Show("Another instance of the application is already running.", "Application Already Running", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string temp = null;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppDomain currentDomain = AppDomain.CurrentDomain;
            currentDomain.UnhandledException += new UnhandledExceptionEventHandler(MyHandler);
            if (new DESLoadStore().LoadConfiguration())
            {
                if (DC.dAHolder[(int)DC.dAName.ReaderTypeN] == " ")
                {
                    Application.Run(new FormMainL());
                }
                LicCheck lic = new LicCheck();
                lic.SoftwareNo = 5;
                lic.SoftwareTypeDisplay = "2CQR_ICS";
                // DC.tempPath = @"C:\\2CQR\\ICS\\";
                // DC.tempPath = Path.Combine("C:", "2CQR", "ICS") + Path.DirectorySeparatorChar;
                DC.tempPath = @"C:\2CQR\ICS\";

                lic.PathWorkingDirectory = DC.tempPath;
                DC.dpLang = System.IO.File.ReadAllText(DC.tempPath + "Languages\\Lang1.txt", Encoding.Default).Split(new string[] { "::" }, StringSplitOptions.None);
                DC.dpLangConf = System.IO.File.ReadAllText(DC.tempPath + "Languages\\Lang1.txt", Encoding.Default).Split(new string[] { "::" }, StringSplitOptions.None);
                DC.PRINTFOLLOC = DC.tempPath + "Print\\Languages\\";
                DC.REPORTFILELOC = DC.tempPath + "ReportLogs\\RepLog" + DateTime.Now.ToString("yyyy_MM") + ".csv";
                DC.REPORTGENFILELOC = DC.tempPath + "Report.xls";
                //DC.TAGLOGLOC = DC.tempPath + "TagLogs\\TagLog" + DateTime.Now.ToString("yyyy_MM") + ".xlsx";
                // DC.TAGLOGLOC = Path.Combine(DC.tempPath, "TagLogs", "TagLog" + DateTime.Now.ToString("yyyy_MM") + ".xlsx");
                string month = DateTime.Now.ToString("yyyy_MM");
                DC.TAGLOGLOC = Path.Combine(DC.tempPath, "TagLogs", $"TagLog{month}.xlsx");
                DC.FLOWLOGLOC = DC.tempPath + "ErrLogs\\FLOWLOG.txt";

                DC.ERRFILELOC = DC.tempPath + "ErrLogs\\ErrLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
                DC.SERVFILELOC = DC.tempPath + "ServerLogs\\ServLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
                DC.WRNDBFILELOC = DC.tempPath + "WrongDBLogs\\WrongDBLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
                DC.SMSFOLLOC = DC.tempPath + "Sms\\";
                DC.SMSFILELOC = DC.tempPath + "DBLogs\\SMSLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
                DC.DBLOGFILE = DC.tempPath + "DBLogs\\DBLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
                DC.IMAGEFOLLOC = DC.tempPath + "Images\\Lang1\\";
                DC.VIDEOFOLLOC = DC.tempPath + "Videos\\";
                DC.PHOTOLOC = DC.tempPath + "Photo\\";
                DC.REPORTDBLOC = DC.tempPath + "DBReport.csv";
                DC.PEOPLECOUNTERLOC = DC.tempPath + "CounterLogs\\CountLog" + DateTime.Now.ToString("yyyy_MM") + ".csv";
                DC.demoPatronName = System.IO.File.ReadAllText(DC.tempPath + "Demo\\PatronId.txt", Encoding.Default).Split(new string[] { ";" }, StringSplitOptions.None);
                DC.demoID = System.IO.File.ReadAllText(DC.tempPath + "Demo\\BookId.txt", Encoding.Default).Split(new string[] { ";" }, StringSplitOptions.None);
                DC.demoTitle = System.IO.File.ReadAllText(DC.tempPath + "Demo\\BookTitle.txt", Encoding.Default).Split(new string[] { ";" }, StringSplitOptions.None);
                DC.FINELOC = DC.tempPath + "FineLogs\\FineLogsLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
                new SelectFunc().SelectFunMethod();
                temp = lic.SInfo = DC.readerTypeSel.GetReaderDetails();
#if !DEBUG
                if (lic.LicChecker() == true)
                {
                    new Connectivity().initTimers();
                    do
                    {
                        if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "Y")
                        {  
                            // Open Login Form
                            Application.Run(new FormLogin());
                        }
                        else if(DC.dAHolder[(int)DC.dAName.LoginAuth] == "B")
                        {
                            Application.Run(new FormBiometricLogin(temp));
                        }
                        else if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "C")
                        {
                            Application.Run(new FormCardLogin(temp));
                        }
                        else
                        {
                            DC.open = true;
                            DC.categoryDB = ulong.Parse(DC.dAHolder[(int)DC.dAName.RoleCategory]);
                        }
                        // Check if there are required permission to open the App
                        if (DC.open == true)
                        {
                            // Open Main Form
                            Application.Run(new FormMain0(temp));
                        }
                    } while (DC.open == true);
                    lic.LastStsCheck();
                }
#endif
#if DEBUG 
                {
                    new Connectivity().initTimers();
                    do
                    {
                        if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "Y")
                        {
                            // Open Login Form
                            Application.Run(new FormLogin());
                        }
                        else if(DC.dAHolder[(int)DC.dAName.LoginAuth] == "B")
                        {
                            Application.Run(new FormBiometricLogin(temp));
                        }
                        else if (DC.dAHolder[(int)DC.dAName.LoginAuth] == "C")
                        {
                            Application.Run(new FormCardLogin(temp));
                        }
                        else
                        {
                            DC.open = true;
                            DC.categoryDB = ulong.Parse(DC.dAHolder[(int)DC.dAName.RoleCategory]);
                        }
                        // Check if there are required permission to open the App
                        if (DC.open == true)
                        {
                            // Open Main Form
                            Application.Run(new FormMain0(temp));
                        }
                    } while (DC.open == true);
                    
                }
#endif
            }
            else
                MessageBox.Show("Error in Configuration File");
            //  SendKeys.SendWait("(^{ESC}D)");

        }

        static bool IsAnotherInstanceRunning()
        {
            Process currentProcess = Process.GetCurrentProcess();
            Process[] processes = Process.GetProcessesByName(currentProcess.ProcessName);

            // Check for processes with the same name and different ID
            foreach (Process process in processes)
            {
                if (process.Id != currentProcess.Id)
                {
                    // Another instance is already running
                    return true;
                }
            }

            // No other instances found
            return false;
        }

        //  temp = lic.SInfo = "1432567";//new GetReaderDetail().GetReaderDetails();
        

        static void MyHandler(object sender, UnhandledExceptionEventArgs args)
        {
            Exception e = (Exception)args.ExceptionObject;
            MessageBox.Show(e.Message);
            MessageBox.Show(args.IsTerminating == true ? "Yes" : "No");
        }
    }
}
