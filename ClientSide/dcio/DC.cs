using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Suprema;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Threading;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Drawing;
using System.Drawing.Drawing2D;
using ZigZagee;
using System.Data.Odbc;

namespace _2CQR
{
    // Class to hold the global variables
    public static class DC
    {
        public static bool ReverseSecurity = false;
        public static string curSerialNumber = "";
        public static string textboxvalue = "";
        public static string Bio_eID = "-";
        public static InterLogMethod logtypesel;
        public static bool BookBut = true;
        public static bool RenewCheck = false;
        public static string[] enrollno_e;
        public static string[] enrollname_e;
        public static bool PhotoShow = false;
        public static string[] otherDetails;
        public static string[] numericString = { "0000", "0001", "0010", "0011", "0100", "0101", "0110", "0111", "1000", "1001", "1010", "1111" };
        public static string SelectedPolicy = string.Empty;

        public static string cntDb = "";
        // To hold the fee type
        public static string[] feeType = { "None", "-", "Administrative", "Damage", "Overdue", "Processing", "Rental", "Replacement", "Computer Access Charge", "Hold Fee" };
        // To hold the media type
        public static string[] mediaType = { "-", "Book", "Magazine", "Bound Journal", "Audio Tape", "Video Tape", "CD/CDROM", "Diskette", "Book with Diskette", "Book with CD", "Book with Audio Tape" };
        // To hold the circulation status
        public static string[] circulationSts = { "None", "-", "On Order", "Available", "Charged", "Charged,Not to be recalled untill earliest recall date", "In Process", "Recalled", "Waiting on Hold Shelf", "Waiting to be re-shelved", "In Transit between Library Locations", "Claimed Returned", "Lost", "Missing" };
        public static string[] DetItemInfo = new string[10];
        public static string tagWriteDataString = "";
        public static bool accNoDpsts = false;
        public static Int64 tagCnt = 0;
        // Array to hold the write data in the ASCII format
        public static char[] tagWriteData;
        // Array to hold the write data
        public static byte[] tagWriteDataByte;
        // To hold the tag number to be written in the 2 nd pos in 2apl,c-d-danish
        public static int indexNo = 0;
        // To hold the value set in the combox box no of pieces to write
        public static int noOfPieces;
        // For holding the verification status
        public static string tempVerification = "PASS";
        // Variable to hold the data in the order specified by Data model
        public static byte[] mainTagWriteData;
        public static string notify = null;
        public static bool open = false;
        public static string usernameDB = null;
        // To store the Password stored in the database
        public static string passwordDB = null;
        // To store the category strored in the database
        public static UInt64 categoryDB = 0;
        // To hold the card number stored in the database
        public static string cardnumberDB = null;
        // To hold the Login Time
        public static string GlobalLogInTime = null;
        // To hold the Item CirculationStatus
        public static string CirculationStatus;
        // Buttons in panel buttons in string array
        public static string[] ButtonTobeEnabled = { "none", "buttonIssue", "buttonReturn", "buttonLibraryAccounts","buttonRenewal", "buttonBookInfo", "buttonTagging", "buttonKohaReport", "buttonpaymentReport", "buttonSession" , "buttonCatalog", "buttonSettings" };
       // public static string[] ButtonTobeEnabled = { "none", "buttonIssue", "buttonReturn", "buttonLibraryAccounts","buttonRenewal", "buttonBookInfo", "buttonKohaReport", "buttonSession" , "buttonSettings","none"};
        public static UInt64 noOfPeople = 0;
        public static UInt64 noOfPeopleForm = 0;
        public static bool resizeFlag = false;
        public static string MaxLimit = "";
        public static string RecEm = "";
        public static bool temp = false;
        public static string oopString = "";
        public static string readerOpString = "";
        public static System.Windows.Forms.Timer tmrTable = new System.Windows.Forms.Timer();
        public static ZigZagee.Readers.HFReader reader;
        public static string lang = "Lang1";
        public static string PrintId = "";
        public static string[] PrintTitleId = new string[0];
        public static string PrintFine = "";
        public static string PrintFineAmount = "";
        public static string[] PrintItemErr = new string[0];
        public static string[] dpLang;
        public static string[] dpLangConf;
        public static string tempPath;
        public static string popUpMsg = "";
        public static string opString = "";
        public static int seqNo = -1;
        public static bool settingsChange = true;
        public static bool serverConnect = false;
        public static string PRINTFOLLOC;
        public static string REPORTFILELOC;
        public static string REPORTGENFILELOC;
        public static string TAGLOGLOC;
        public static string ERRFILELOC;
        public static string ERRFILECHKLOC;
        public static string SMSFOLLOC;
        public static string SMSFILELOC;
        public static string SERVFILELOC;
        public static string WRNDBFILELOC;
        public static string DBLOGFILE;
        public static string IMAGEFOLLOC;
        public static string VIDEOFOLLOC;
        public static string PEOPLECOUNTERLOC;
        public static string PHOTOLOC;
        public static string REPORTDBLOC;
        public static string FINELOC;
        public static bool rfidfirsttime = false;
        public static bool EMFirstTime = false;
        public static bool rfidSts = false;
        public static byte dsfid = 0;
        public static int eas = 0;
        public static bool enroll = false;
        public static int reas = 0;
        public static string FLOWLOGLOC;
        public static InterBookChecker bookchecker;
        public static InterConnectivity connTypeSel;
        public static InterBioConnectivity bioConnTypeSel;
        public static InterDataModel datamodelTypeSel;
        public static InterReader readerTypeSel;
        public static InterInputMethod inputTypeSel;
        public static InterSMS smsTypeSel;
        public static InterPrint printTypeSel;
        public static InterSecurity secTypeSel;
        public static InterSIPVariants sipVariantTypeSel;
        public static InterEM EmTypeSel;
        public static InterSound SoundTypeSel;
        public static InterCardWrite cardWriteSel;
        public static InterCardType cardTypeSel;
        public static InterLogMethod InterLog;
        public static InterFineQRCode PayFineTypeSel;
        public static bool connInitialized = false;
        public static bool inputMethodFirstTime = false;
        public static bool firstTimeEnter = false;
        public static System.Windows.Forms.Timer formTriggerTmr = new System.Windows.Forms.Timer();
        public static Int64 bookInternalId = 0;
        public static Int32[] oDetails = new Int32[11];
        public static bool enterCriticalArea = false;
        public static string[] tempIDStoreDB = new string[11];
        public static DataSet ds;
        public static SqlConnection sqlConn;
        public static OdbcConnection odbcConnect;
        public static SqlConnection mainSqlConnect;
        public static String db2msg = "";
        public static int DataNumber = 0;
        public static int TemplateSize = 0;
        public static byte[] tempTemplate = new byte[1024];
        public static byte[][] DBTemplate = null;
        public static int[] DBTemplateSize = null;
        public static byte[] VerifyTemplate = null;
        public static int VerifyTemplateSize = 0;
        public static int[] DBSerial = null;
        public static UFDatabase demobioDatabase;
        public static string[] tempIdStore = new string[11];
        public static int tempIdStoreCnt = 0;
        public static string com_no = "";
        public static string PatronFineAmt = null;
        public static string PatronFineAmtTemp = null;
        public static string TotalFineAmount = null;
        public static string TotalBookFine = null;
        public static string FineValue = null;
        public static string OtherBooksFine = null;
        public static string ReductionFineValue = null;
        public static int noOfUsers = 0;
        public static byte[][] DBTemplateK = new byte[noOfUsers][];
        public static Int32[] DBTemplateSizeK = new Int32[noOfUsers];
        public static string[] DBCardNo = new string[noOfUsers];
        public static int[] ItemNoOfPieces = new int[11];
        public static int[] ItemPiecePos = new int[11];
        public static int indiviItemPiecePos = 0;
        public static int indivItemNoOfPieces = 0;
        // To minus the tags that are not required to be repeated n times
        // To check if the number of pieces is missing in tags
        public static bool[] SkipItemID = new bool[11];
        public static string[] issuedDemoBook = { "f;0;", "f;0;", "f;0;", "f;0;", "f;0;", "f;0;", "f;0;", "f;0;", "f;0;", "f;0;" };
        public static string[] demoPatronID = { "1;0;", "2;0", "3;0", "4;0", "5;0", "6;0", "7;0", "8;0", "9;0", "10;0" };
        public static string[] demoPatronName;
        public static string[] demoID;
        public static string[] demoTitle;
        public static int noOfBookAllowed = 0;
        public static string stringAccNo = null;
        public static string mobileNo = null;
        public static string patronEligible = null;
        public static string ReaderID = null;
        public static string cardReaderFunc = "";
        public static bool Sqlsts = false;
        public static int BookStatus2 = 0;        
        public static MySqlConnection mySqlConnect = null;
        public static SqlConnection sqlConnect = null;
        public static OleDbConnection OSqlConnect = null;
        public static byte[] IdentifyTemplate = new byte[1024];
        public static Int32 IdentifyTemplateSize = 0;
        public static UFScannerManager m_ScannerManager;
        public static UFMatcher m_Matcher;
        public static UFScanner Scanner = null;
        public static UFDatabase m_Database;
        public static string m_strError;
        public static string[] lloginid = new string[11];
        public static Int64 lloginidint = 0;
        public static Int16 luserid = 0;
        public static bool patronReachMaxLimit = false;
        public static bool bookCheckerFlag = false;
        // To hold the pin number of the student
        public static string pinNo = null;
        // To Indicate which button is pressed for opening which config form
        public static int FormConfig = 0;
        // For socket Handling(connect,send,release)
        public static Socket sender;
       
        //public static StreamWriter fErrorLog;
        // Global timer for wait on each page
        public static System.Windows.Forms.Timer tmrCardReader = new System.Windows.Forms.Timer();
        public static System.Windows.Forms.Timer tmrFormMain0 = new System.Windows.Forms.Timer();
        public static System.Windows.Forms.Timer tmrFormConfig2 = new System.Windows.Forms.Timer();
        public static System.Windows.Forms.Timer tmrFormConfig3 = new System.Windows.Forms.Timer();
      
        // To hold the Forms
        public static FormErr myFormErr = null;
        // To indicate if the particular patron is Logged On or not
        public static bool patronLogin = false;
        // To indicate the Library Accounts
        // To operate the Invisible buttons
        public static string ConfigOpen = null;
        // To indicate the Patron Status
        public static string[] patronStatus = {"Charge Privileges Denied",
                                               "Renewal Privileges Denied",
                                               "Recall Privileges Denied",
                                               "Hold Privileges Denied",
                                               "Card Repoeted Lost",
                                               "Too many items charged",
                                               "Too many items overdue",
                                               "Too many Renewals",
                                               "Too many claims of items returned",
                                               "Too many items lost",
                                               "Excessive outstanding fines",
                                               "Excessive outstanding fees",
                                               "Recall Overdue",
                                               "Too many Items Billed"};
        // To indicate the functionality
        public static int Functionality = 0;
        // Count number of bytes to be written in particular DataModel
        public static int DataModelCnt;
        // To hold the afi to be written
        public static byte afi = 0;
        // To hold the afi to be written in Nalsar
        public static byte afiNalsar = 0;
        // To hold the afi to be written in UOK
        public static byte afiUOK = 0;
        // To hold the ItemId
        public static string ItemId = null;
        // To hold the Item sts
        public static bool ItemSts;
        // To hold the hold sts
        public static bool holdSts;
        // To hold the Item Err, if any
        public static string ItemErr;
        public static string ItemErr_FullText;
        // To hold the db issue time
        public static string dbIssueTime;
        public static int[] colSts = new int[11];
        // To hold the Title Id
        public static string TitleId;
        // To hold the Location
        public static string Location;
        // To hold the circulationStatus
        public static string circulationStatus;
        // To hold the Item due date
        public static string ItemDueDate;
        // To indicate if the tag is unprogrammed
        public static byte blankIndicator = 0;
        // For holding checksum
        public static bool checkSumVerify = true;
        // Array to hold the read data stored in the Tag
        public static byte[] tagReadData;
        // To hold the tags Item ID 
        public static char[] mainTagReadDataASCII;
        // Array to hold the read data in the Ascii format
        public static char[] tagReadDataASCII;
        // To hold the number of tags
        public static int noOfTags = 0;
        // To hold the serial number
        public static string[] serialNumber;
        public static string[] prevSerialNumber;
        public static string[] storSerialNumber;
        public static int snoCnt = 0;
        public static int CntNoTags = 0;
        // To get the details of book issue
        public static string[] IssueBookDetails;
        // Variable to get the Overdue Book Details
        public static string[] OverdueBookDetails;
        // Variable to get the Hold Book Details
        public static string[] HoldBookDetails;
        public static string Systemname;
        public static bool overwriteFlag = false;
        public static Dictionary<string, string> ItemPolicyMap = new Dictionary<string, string>();
        // itemId -> fine amount
        public static Dictionary<string, decimal> ItemFineMap = new Dictionary<string, decimal>();
        //title
        public static Dictionary<string, int> PolicyLimitMap = new Dictionary<string, int>();
        // Itemstatusmap
        public static Dictionary<string, string> ItemStatusMap = new Dictionary<string, string>();

        // To hold the ItemId
        public static string KCLFine = "0";

        public static string TagOptionFunctionality = "";
        public static string payment_sts = "PENDING";
        public static string payment_mode = "Cash";
        public static InterLang LangTypeSel;
        public static string BookFine = "0";
        public static string[] qAHolder = {
            "select Title,CirculationStatus,DueDate,TypeOfDocument,CurrentLocation,PermanentLocation,Consultant,Contractor from BookDetails where BarcodeID=",
          "select* from BookDetails where BarcodeID=",
        };
        public static IntPtr mainwindowhandle = IntPtr.Zero;

        // Enum to hold the tab contents value of the form settings
        public enum dAName
        {
            ReaderTypeN, DataModelN, CountryCodeN, LibraryCodeN,
            MaxItems,
            InputType1,
            SIP, SUN, SPass, SInsID,
            SUNBio, PassBio, DataBaseBio,DataBaseICS,
            Print,
            ServerInitialTime, WaitOnEachPage, ServerOnlineTime,
            KeyBack,
            CurLoc,
            WaitForServerResponse,
            PinRequire,
            MeansOfComm,
            DueDate2,
            TerminalID2,
            ButtonVisible,
            CardReaderDetails,
            TextBoxStudentIDVisible,
            InternalI1, InternalC1, InternalCn,
            ImageFormat,
            CardNoPre,
            TableSelection,
            SendSMS,
            UpdateSMS,
            DefaultFontSize,
            DefaultSMSLink, BioMetricQuality, BioMetricEnrollQuality,
            ReturnPrintReceipt,
            ChargedItemCnt, TagType,
            ButtonShape,
            ScanRequire,
            VideoFormat,
            ComPortNo,
            EMComPortNo,
            EMMode,Sensor,
            LocSize,
            BioDBType,
            TableAlign,
            EMInterval,
            ReturnFineDp,
            StudentNamePos,
            ColorSuc,
            ColorFail,
            Sound,
            CardReadType,
            RenewalMode,
            IDDpRet,
            AIssueInterval,
            NoOfPeople,
            ShutDownSeq,
            BioTable1, BioTable2,
            RegionLang,
            QDeptDesn,
            QIDVar,
            QPhoto,
            Q1805,
            QReport,
            Bio_eIP,
            ReturnIDScreen,
            PayFine,
            TagOption,
            TagReaderPattern,
            _2CQRTagging,
            DBlog,
            AddDBDetails,
            DBPort,
            CentralAdminLink,
            CentralAdminSystem,
            CentralAdminBranch,
            CentralAdminUniversity,
            KOHAFinePatch,
            RoleCategory,
            ReportHeaderPDF,
            ReturnSIPNoBlock,
            AmtSpec,
            LoginAuth,
            FineBlockIssue,
            LoginCheck,
            Browsertype,
            CatalogLink,
            BookDetailsLink,
            ReportsLink,
            BookDetailsNRLQuery,
            RichTBBookDetails,
            RichDefaultBookDetails,
            LabelDefaultModRen,
            KohaUpdate,
            SIPChkSum,
            SIPHandShake,
            UIDReaderLocalLink,
            RenewalSipNoBlock,
            PrintACL,
            SmsACL,        
            StatusLink,
            showFineInIssue,
            BarcodeScanRequired,
            BioQueryNoKoha, KOHARenewalPatch, CategorycodeLibrary,
            QRPayfine,
            QRCodeUrl,
            QRCodeTerminalId,
            ScanReqScManualDueDate,     // Y | N
            PrintCustomisation,
            IssuePrint,
            ReturnPrint,
            RenewalPrint,
                AccountPrint,
            FineFeeReceipt,
            FinePayCustomisation,
            OtherBookFine,
            BookBlockDuplicateUidQuery,
            BookBlockDuplicateUid,
            LoginBio_eIP,
            InputType2,
 TagTypeSecurity, EgrantalayaCluster,FineInRemarks, PolicyRequired, FineBlockReturn, FineRenewBlock,

        };
        // Array to hold keys
        public static string[] dAKeys = {"KeyReaderType","KeyDataModel", "KeyCountryCode", "KeyLibraryCode",
                                                  "KeyMaxItems",
                                                  "KeyInputType1",
                                                  "KeySIP", "KeySUN", "KeySPass", "KeySInsID",
                                                  "KeySUNBio","KeyPassBio","KeyDataBaseBio","KeyDataBaseICS",
                                                  "KeyPrint",
                                                  "KeyServerInitialTime", "KeyWaitOnEachPage", "KeyServerOnline",
                                                  "KeyBack",
                                                  "KeyCurLoc",
                                                  "KeyWaitForServerResponse",
                                                  "KeyPinRequire",
                                                  "KeyMeansOfComm",
                                                  "KeyDueDate2",
                                                  "KeyTerminalID2",
                                                  "KeyButtonVisible",
                                                  "KeyCardReaderDetails",
                                                  "KeyTextBoxStudentIDVisible",
                                                  "KeyInternalI1", "KeyInternalC1", "KeyInternalC10",
                                                  "KeyImageFormat",
                                                  "KeyCardNumberPre",
                                                  "KeyTableSelection",
                                                  "KeySendSMS",
                                                  "KeyUpdateSMS",
                                                  "KeyDefaultFontSize",
                                                  "KeyDefaultSMSLink","KeyBioMetricQuality","BioMetricEnrollQuality",
                                                  "KeyReturnPrintReceipt",
                                                  "KeyChargedItemCnt","KeyTagType",
                                                  "KeyButtonShape",
                                                  "KeyScanRequire",
                                                  "KeyVideoFormat",
                                                  "KeyComPortNo",
                                                  "KeyEMComPortNo",
                                                  "KeyEMMode","KeySensor",
                                                  "KeyLocSize",
                                                  "KeyBioDBType",
                                                  "KeyTableAlign",
                                                  "KeyEMInterval",
                                                  "KeyReturnFineDP",
                                                  "KeyStudentNamePos",
                                                  "KeyColorSuc",
                                                  "KeyColorFail",
                                                  "KeySound" ,  "KeyCardReadType",
        "KeyRenewalMode",
        "KeyIDDpRet",
        "KeyAIssueInterval",
        "KeyNooFPeople",
        "KeyShutDownSeq",
        "KeyBioTable1", "KeyBioTable2","KeyRegionLang",
        "QDeptDesn",
        "QIDVar",
        "QPhoto",
        "KeyQ1805",
        "KeyQReport",
        "KeyBio_eIP",
        "KeyReturnIDScreen",
        "KeyPayFine",
        "KeyTagOption",
           "KeyTagReaderPattern",
            "Key_2CQRTagging",
            "KeyDBLog",
            "KeyAddDBDetails",
            "KeyDBport",
            "KeyCentralAdminLink",
            "KeyCentralAdminSystem",
            "KeyCentralAdminBranch",
            "KeyCentralAdminUniversity",
            "KeyKOHAFinepatch",
            "KeyRoleCategory",
            "KeyReportHeaderPDF",
              "KeyReturnSIPBlock",
              "KeyAmtSpec",
              "KeyLoginAuth",
                "KeyFineBlockIssue",
                "KeyLoginCheck",
              "KeyBrowsertype",
              "KeyCatalogLink",
              "KeyBookDetailsLink",
              "KeyBookReportsLink",
              "KeyBookDetailsNRLQuery",
              "KeyRichTextBoxBookDetails",
               "KeyDefaultRichBookDetails",
                "KeyLabelDefaultRichModRen",
                "KeyKohaUpdate",
                "KeySIPChkSum",
                "KeySIPHandshake",
                "KeyUIDReaderLocalLink",
                "KeyRenewalSipNoBlock",
                "KeyPrintACL",
                "KeySmsACL",              
                "KeyStatusLink",
                 "KeyFineIssue",
                 "KeyBarcodeScanRequied",
                 "KeyBioQueryKoha", "KeyKOHARenewalPatch", "KeyCategoryLibrary","KeyQRPayfine",
            "KeyQRCodeUrl",
            "KeyQRCodeTerminalId",
             "KeyScanReqScManualDueDate",     // Y | N
             "KeyPrintCustomisation",
            "KeyIssuePrint",
             "KeyReturnPrint",
             "KeyRenewalPrint",
             "KeyAccountPrint",
             "KeyFineFeeReceipyPrint",
             "KeyFinePayCustomisation",
             "KeyOtherBookFine",
              "KeyBookBlockDuplicateUidQuery",
         "KeyBookBlockDuplicateUid",
         "KeyLoginBio_eIP","KeyInputType2","KeyTagTypeSecurity","KeyEgrantalayaCluster","KeyFineInRemarks","KeyPolicyRequired", "KeyFineBlockReturn","KeyFineRenewBlock",
        };

        // To hold the default values of the form contents
        public static string[] dAValue = { "XSml3BSL7Mc=", "CSJodGqWowg=", "e22kMVHsFcE=", "CSJodGqWowg=", // "", 2APL, IN, 2APL
                                                   "takdGI7Fujo=", // 5
                                                   "3gxJzOBl2ypWG6ygjsp3sQ==", // KeyBoardInput
                                                   "iO0bi/6WzUS0xZYYC9jwymwd+gS/Nkm5", "hntZRyR8y+yafoVYDH/H3w==", "8qhwUG4K7ZO4r8fjCL8R9Q==", "ebm1YZIweTyXUayKEjABRA==", // "119.18.52.201*6001", "username", "password", "institutionid",
                                                   "84+t5vdu2WseLR2j5uqBRA==","hWN5May3WA+wUq6WVM4XHA==","j1ZsO+0ZJGoztefD0oJWog==","j1ZsO+0ZJGoztefD0oJWog==", // "UserName","Password","Database","Database"
                                                   "7uWq6Xtxz0w=", //N          //  "DefhGo7eb2k=", //  "O",
                                                   "LibKLjb30UE=", "aQadqv/hp6U=", "65M+QBNoQ44=", // "1", "25", "15",
                                                   "7uWq6Xtxz0w=", //  "N", // KeyBack
                                                   "2WWFR9893PM=", // "2CQR",
                                                   "aQadqv/hp6U=", // "25",// WAIT FOR SERVER RESPONSE
                                                   "7uWq6Xtxz0w=", // "N",pIN REQUIRED
                                                   "xdDSg4bMWH8=", //  "SIP",
                                                   "M9E7pG5MGcc=", // "14",DUEDATE2
                                                   "jBXLeaydetg=", // "4",tERMINALID2
                                                   "xcrpGlVBefs=", // "27",   //// Issue,Return,LA, Help Visible
                                                   "O6mSQPSRjBc=", // "0",CARD READER DETAILS
                                                   "cbzVLUYu+xo=", // "Y"  //// TextBox Visible
                                                   "O6mSQPSRjBc=", "O6mSQPSRjBc=","hiDmfv3Depg=",//// Internal card reader settings -  i count and cardno count - SRM - 6,(2,8)BIT - 0,(0,10)
                                                   "K5ygv1NsIqM=", //  png
                                                   "7ZorEwdpqx4=",// 08
                                                   "O6mSQPSRjBc=" , // 0 ,only refer card uid table
                                                   "O6mSQPSRjBc=" , // 0 , // sEND SMS // ** tO cHECK
                                                   "O6mSQPSRjBc=" , // 0 ,// UPDATE SMS
                                                   "O6mSQPSRjBc=", // 0// Default Font adding
                                                   "p+k180w4lSMglsvIBQWS8XJpecYJX1rQ", // http://www.yyy.zzz Default Link
                                                   "qcoVsxWr6lQ=", "pRr2D9/0sUs=",// 70 Default Biometric Quality, Biometric enroll quality 80
                                                   "7uWq6Xtxz0w=", // "N",
                                                   "7uWq6Xtxz0w=" , // N , // Charged Item Cnt
                                                   "ZjI4lQGODd0=", // default
                                                   "ZjI4lQGODd0=" ,  //Default
                                                    "7uWq6Xtxz0w=", // "N", // Scan Screen
                                                    "4uAs0BOoN8g=", //wmv
                                                    "LibKLjb30UE=",//1 ComPORTno Reader
                                                   "LibKLjb30UE=",//1 ComPortNo EM
                                                   "7uWq6Xtxz0w=", "7uWq6Xtxz0w=",// "N", // EMMode, N ,Sensor 
                                                   "sdS70TU0l3ct1JLAEszpyCuKTRyOp2Fxpfh2V7RMImf8X4sq1K2Av6UwqxeCXrT9TKO02wFBJwOp7SrzlH2k0hW07Mf6pqpvT8dbKiTAQaUMgID9uPArIG00yd5feBMzjz67dQNDp5M7lt512AVvlQ==", //32,72,128,117,184,72,128,84,335,72,128,84,32,206,128,84,413,332,50,18,351,39,50,18,413,39,50,18,184,171,279,119, //// Issue 0, Return 4, Accounts 8, Query 12, Help 16, Chinese 20, English 24, PicCenter28 // Location , sIZE
                                                    "OzzwHCsoecc=", // Demo
                                                     "ZjI4lQGODd0=" , //Default
                                                     "MSG7rf1UynJ4XS1Us+poMIKsaVYkRlZU", // 2000,100,500,100,500

                                                     "cbzVLUYu+xo=", // Y , Retrun fine d[p
                                                     "R3DWJ4K5iTU=", // student name pos
                                                     "GBu889zXkerLZl4oDjJfqQ==",// Color Suc, Transparent
                                                     "/ctMjKkm5b4=", // Color Fail - Red
                                                     "7uWq6Xtxz0w=",// N Sound No
                                                     "ZjI4lQGODd0=" , //Default card read type
        "DY8Mk0jhUL8=", //A Automatic - Renewal Method
        "7uWq6Xtxz0w=",// N Return display Student ID - nO
        "OgjX7uwXgo0=", // 2 seconds aissue interval
          "O6mSQPSRjBc=", // "0", nooofpeople
          "GlgNg7yibd2Lm0WRQOpqfw==", // shutdown!@#, 
          "nsTif3OJWYRuRF0KWZdsJ6ulwGhBp1SO", "nsTif3OJWYRuRF0KWZdsJ+DgnHxuRAdF", // BioTable: altcontactaddress1, altcontactaddress2
       "OHtEzWY1M+A=", // D, Language given in Regional Language
         "XSml3BSL7Mc=", // query for departmetn and designation " "
          "XSml3BSL7Mc=", // query for id VARIANT 
          "7uWq6Xtxz0w=", // "N",photo not requiored
             "7uWq6Xtxz0w=", // "N",koha not 18.05
             "XSml3BSL7Mc=", // For reports query
             "iO0bi/6WzUQi5l61lGVKCA==", // fOR BIO_e ip 
             "7uWq6Xtxz0w=", //  "N", // for Return ID sCREEN
             "cbzVLUYu+xo=", // "Y" // pAY FINE
             "uAIwfSq5yus=",// Tag Option "Book
               "Fmm27GlxqY0=", // '-' , Tag reader pattern
                 "7uWq6Xtxz0w=", // "N", // 2CQRTagging
                  "7uWq6Xtxz0w=", // "N", // dbloginternal
                  "Fmm27GlxqY0=",//'-' Add DB Details",
                  "AiyLY00qWLU=",//DBPort 3306
                  "Fmm27GlxqY0=",//'-' centraladminlink",
                  "Fmm27GlxqY0=",//'-' centraladminsystem",
                  "Fmm27GlxqY0=",//'-' centraladminbranch",
                  "Fmm27GlxqY0=",//'-' centraladminuniversity",
                   "7uWq6Xtxz0w=", // N Koha fine patch
                   "O6mSQPSRjBc=", // 0 - role category
                   "++y3Y3dvVN1fdAgwwdqEAjbFq53syZsbBEd1zEpV1jI=",// ReportHeder PDF
                    "cbzVLUYu+xo=", // Y Koha fine patch For return block
                    "VheId98ax4M=",  //   Amount spec
                    "cbzVLUYu+xo=", // Y Login Authetication
                     "7uWq6Xtxz0w=", // N FineBlockIssue
                      "cbzVLUYu+xo=", // Y Login Check (Regional Language)
                    "Fmm27GlxqY0=","Fmm27GlxqY0=",//Browser and Catalog link
                    "Fmm27GlxqY0=",//Bookdetails Link
                    "Fmm27GlxqY0=", //Reports Link
                      "Fmm27GlxqY0=",// - BookDetailsNRLQuery
                       "XSml3BSL7Mc=",//RichTextBoxBookDetails
                         "5zKcn/HMBXd6lSN1DJptqApLkBCqv7eS6ppz5u/Pu/jjA482+33akBjDBci54UUA8d10TXLTN8tvViEO61UcBj1zswlQq6AFeJNtcGtHqmOCvocAs1Ps/0xLUOLsEMe0t7x98XxU7a+dY84+IG3jCfXxt4U1NwJ5gIUnZGTp1qA=",// default book details
                            "5zKcn/HMBXd6lSN1DJptqDTUfD6R2tSO1IgLXwNByz82OtT3t5NgaK+lPOfWmk7Z1FyNIt2xF8uo5pz3BiCqFTHgLnCeB7dn+ASVruLp8TJaXgpOYzna6wd+yrBow+aV59WrOG/ABtJ44dc9oRiQdL6LIpbeESl2kuHrtPHJsPTdqrhbEfPL5q84nRXj1W4l",
                            "7uWq6Xtxz0w=", // "N",kohaupdate
                            "XpFb0hoDE5U=", // "YY", sipchecksumYes CHECK for sending and receiveing
                             "7uWq6Xtxz0w=", // "N",siphandshake
        "GIAxF9tA12uCz2eQtMAHyDwLhQva8cqMXeypJimnpDZdGvyfXNyZ6oxAu1Ren22t",// uidreaderlocallink //"select itemid from taggingcardlog where uid = 
  "cbzVLUYu+xo=", // "Y", // renewalcheck
  "7uWq6Xtxz0w=", // "N", // printacl
  "7uWq6Xtxz0w=", // "N", // smsacl         
        "p+k180w4lSMglsvIBQWS8XJpecYJX1rQ",//statusLink
        "7uWq6Xtxz0w=", // "N", ShowFineIssue 
        "7uWq6Xtxz0w=", // "N", BarcodeScanRequired 
         "eYGKUuuRJBFVT+HErDiK1qEQxsIg2HLzqzrEcdGkhyn0a9mfYpld0xwjOZbzqmKUMh3qr3jXq3bqUcZJnKTLA57RfeAO10c+",
         "7uWq6Xtxz0w=", // "N" KOHARenewalPatch
          "7uWq6Xtxz0w=",//categorycodeaLibrary N
          "7uWq6Xtxz0w=", // "N", // QRPayfine

           "zxzo/PaGCcaf1KZvKy55B2Xzl+97Ive7IVQZJSY9QKwwt06GqtMJSL+d1jfsXLaqQak0/xczUCh4v3wgeCpRDw==",//qrcode url
                "5K7Bg6ZMkSaD1xyUt2oQ6lUSfurGoYrTRlRueDYsMqU=",//qrcode terminalid
                    "7uWq6Xtxz0w=",     // Y | N
                  "7uWq6Xtxz0w=",  // N print customization
                  "7uWq6Xtxz0w=",  // N issue print
                  "7uWq6Xtxz0w=",  // N return print
                  "7uWq6Xtxz0w=",  // N renewal print
                  "7uWq6Xtxz0w=",  // N account print
                  "7uWq6Xtxz0w=",  // N fine fee receipt
                  "EpF8UwLIDyw=",  // M fine pay customisation
                   "7uWq6Xtxz0w=",  // N other book fine
                    "UzdL9oO8CG/cy7yrUAPdxeNVKgQsB/ApTNizK9Sci18Fk+Dd7K+pfmBhydYJmbpfDD7DryyeKabky82K1jIf/vBg5aqDBSJ+59M4icLrw4+0QPHUQJvTGwWO8oJR0vhazDbwv5p7PJA=",
            "7uWq6Xtxz0w=",//bookblockduplicateuid N
            "VQfbtAukwqJkWW1SqGUt+g==", //LoginBio_eIP
            "tLppy2BwNrY8GgrrOpOOMQ==", // BioMetric_eAll
 "ZjI4lQGODd0=" ,//TagType -Default
 "JsNCZJVg6Qg=",//cluster name-egrantalaya
 "7uWq6Xtxz0w=",  // N Fine in remarks show
  "7uWq6Xtxz0w=", // "N", Policy Required
   "7uWq6Xtxz0w=", // Return screen fine display N
   "7uWq6Xtxz0w=", // "N", Fine Renew Block
        };
        //         "zxzo/PaGCcZ9rRbimk2bmikLsgP+tr+dG+9Xehx+yC12f/KURdzBB1SKcrqrFShmromLjSsuswZMBr/2AK+tFA==",//qrcode url
        //               // "5K7Bg6ZMkSYwvD/WnF1z0LGNNLfqqVoq9bxLzUzwvS0=",//qrcode terminalid
        //"5K7Bg6ZMkSaD1xyUt2oQ6lUSfurGoYrTRlRueDYsMqU=",//qrcode terminalid
        //                  "7uWq6Xtxz0w=",     // Y | N
        // To hold the actual value in the form
        public static string[] dAHolder = new string[137];
        // To hold the actual value in the form
        public static bool[] EMdAHolder;
        // To hold the string to be sent
        public static string messSendData = null;
        // To hold the student ID
        public static string dpID = null;
        public static string dpID1 = null;
        // To hold the username
        public static string userName = null;
        // To hold the categorycode
        public static string categorycode = null;
        // To hold the Library
        public static string Library = null;
        // To hold the bookCheckOut
        public static int BooksCheckedOut = 0;
        // To hold the TotalBooksAllowed
        public static string TotalBooksAllowed = null;
        public static int chargedItemCnt = 0;
        public static int userType = 0;
        // To hold the err msg
        public static string errMsg = null;
        //To hold the Department
        public static string Department = null;

        //To hold the Email-id
        public static string emailId = "";
        public static float WidthRatio = (float)(decimal.Divide(Screen.PrimaryScreen.Bounds.Width, 1024));
        public static float HeightRatio = (float)(decimal.Divide(Screen.PrimaryScreen.Bounds.Height, 768));

        public static string manualduedates { get; internal set; }
        public static List<string[]> DetItemInfoList = new List<string[]>();
        //  public static Dictionary<string, string> PatronItems = new Dictionary<string, string>();
        public static DataTable PatronItems = new DataTable();


        public class ManualDueDates
        {
            public int sno { get; set; }
            public string ItemId { get; set; }
            public string duedate { get; set; } // Using string to match the format "yyyy-MM-dd HH:mm:ss"
        }

        public static List<DC.ManualDueDates> manualDueDatesList = new List<DC.ManualDueDates>();

        public static void SelfServiceResize(Control control)
        {
            control.Location = new Point((int)(control.Location.X * WidthRatio), (int)(control.Location.Y * HeightRatio));
            if (DC.resizeFlag == false)
                control.Size = new Size((int)(control.Size.Width * WidthRatio), (int)(control.Size.Height * HeightRatio));
            else
                control.Size = new Size((int)(Screen.PrimaryScreen.Bounds.Width / 2), (int)(Screen.PrimaryScreen.Bounds.Height / 2));

            control.Font = new Font(control.Font.FontFamily, control.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
            if (control is Panel)
            {
                foreach (Control control1 in control.Controls)
                {
                    control1.Location = new Point((int)(control1.Location.X * WidthRatio), (int)(control1.Location.Y * HeightRatio));
                    if (DC.resizeFlag == false)
                        control1.Size = new Size((int)(control1.Size.Width * WidthRatio), (int)(control1.Size.Height * HeightRatio));
                    else
                        control.Size = new Size((int)(Screen.PrimaryScreen.Bounds.Width / 2), (int)(Screen.PrimaryScreen.Bounds.Height / 2));
                    control1.Font = new Font(control1.Font.FontFamily, control1.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));

                    if (control1 is GroupBox)
                    {
                        foreach (Control control2 in control1.Controls)
                        {
                            control2.Location = new Point((int)(control2.Location.X * WidthRatio), (int)(control2.Location.Y * HeightRatio));
                            control2.Size = new Size((int)(control2.Size.Width * WidthRatio), (int)(control2.Size.Height * HeightRatio));
                            control2.Font = new Font(control2.Font.FontFamily, control2.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                        }
                    }

                    if (control1 is TableLayoutPanel)
                    {
                        foreach (Control control2 in control1.Controls)
                        {
                            control2.Location = new Point((int)(control2.Location.X * WidthRatio), (int)(control2.Location.Y * HeightRatio));
                            control2.Size = new Size((int)(control2.Size.Width * WidthRatio), (int)(control2.Size.Height * HeightRatio));
                            control2.Font = new Font(control2.Font.FontFamily, control2.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                        }
                    }
                }
            }
            else if (control is TabControl)
            {
                foreach (Control control1 in control.Controls)
                {
                    control1.Location = new Point((int)(control1.Location.X * WidthRatio), (int)(control1.Location.Y * HeightRatio));
                    control1.Size = new Size((int)(control1.Size.Width * WidthRatio), (int)(control1.Size.Height * HeightRatio));
                    control1.Font = new Font(control1.Font.FontFamily, control1.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                    if (control1 is TabPage)
                    {
                        foreach (Control control2 in control1.Controls)
                        {
                            if (control2 is Panel)
                            {

                            }
                            else
                            {
                                control2.Location = new Point((int)(control2.Location.X * WidthRatio), (int)(control2.Location.Y * HeightRatio));
                                control2.Size = new Size((int)(control2.Size.Width * WidthRatio), (int)(control2.Size.Height * HeightRatio));
                                control2.Font = new Font(control2.Font.FontFamily, control2.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                                if (control2 is GroupBox)
                                {
                                    foreach (Control control3 in control2.Controls)
                                    {
                                        control3.Location = new Point((int)(control3.Location.X * WidthRatio), (int)(control3.Location.Y * HeightRatio));
                                        control3.Size = new Size((int)(control3.Size.Width * WidthRatio), (int)(control3.Size.Height * HeightRatio));
                                        control3.Font = new Font(control3.Font.FontFamily, control3.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                                        if (control3 is GroupBox)
                                        {
                                            foreach (Control control4 in control3.Controls)
                                            {
                                                control4.Location = new Point((int)(control4.Location.X * WidthRatio), (int)(control4.Location.Y * HeightRatio));
                                                control4.Size = new Size((int)(control4.Size.Width * WidthRatio), (int)(control4.Size.Height * HeightRatio));
                                                control4.Font = new Font(control4.Font.FontFamily, control4.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (control1 is GroupBox)
                    {

                    }

                }
            }
            else if (control is GroupBox)
            {
                foreach (Control control1 in control.Controls)
                {
                    control1.Location = new Point((int)(control1.Location.X * WidthRatio), (int)(control1.Location.Y * HeightRatio));
                    control1.Size = new Size((int)(control1.Size.Width * WidthRatio), (int)(control1.Size.Height * HeightRatio));
                    control1.Font = new Font(control1.Font.FontFamily, control1.Font.SizeInPoints + float.Parse(DC.dAHolder[(int)DC.dAName.DefaultFontSize]));
                }
            }
            
        }

        public static void GraphicRound(GraphicsPath grPath, Control control, bool value)
        {
            if (value)
            {
                Rectangle Rect = new Rectangle(0, 0, control.Width, control.Height);
                grPath.AddArc(Rect.X, Rect.Y, 50, 50, 180, 90);
                grPath.AddArc(Rect.X + Rect.Width - 50, Rect.Y, 50, 50, 270, 90);
                grPath.AddArc(Rect.X + Rect.Width - 50, Rect.Y + Rect.Height - 50, 50, 50, 0, 90);
                grPath.AddArc(Rect.X, Rect.Y + Rect.Height - 50, 50, 50, 90, 90);
                control.Region = new System.Drawing.Region(grPath);
            }
            else
            {
                Rectangle Rect = new Rectangle(0, 0, control.Width, control.Height);
                grPath.AddArc(Rect.X, Rect.Y, 5, 5, 180, 90);
                grPath.AddArc(Rect.X + Rect.Width - 5, Rect.Y, 5, 5, 270, 90);
                grPath.AddArc(Rect.X + Rect.Width - 5, Rect.Y + Rect.Height - 5, 5, 5, 0, 90);
                grPath.AddArc(Rect.X, Rect.Y + Rect.Height - 5, 5, 5, 90, 90);
               // control.Region = new System.Drawing.Region(grPath);
            }
        }

        public static void setFontTextColor(string[] dpLang, Control control, int loc)
        {
            try
            {
                control.Text = dpLang[loc];
                control.Font = new Font(dpLang[loc + 1], int.Parse(dpLang[loc + 2]));
                control.ForeColor = Color.FromName(dpLang[loc + 3]);
            }
            catch
            {

            }
        }


        public static void setFontColor(string[] dpLang, Control control, int loc)
        {
            try
            {
                control.Font = new Font(dpLang[loc + 1], int.Parse(dpLang[loc + 2]));
                control.ForeColor = Color.FromName(dpLang[loc + 3]);
            }
            catch
            {

            }
        }

        // Dummy Function
        public static void DummyFunc()
        {

        }

        // To get the response from the server
        public static string GetResponse(string result, string sep)
        {
            // Get the index
            int index = result.IndexOf(sep);
            // If sep present
            if (index >= 0)
            {
                // Leave sep and get the remaining string and return
                index += 3;
                string[] result1 = result.Substring(index).Split('|');
                return result1[0];
            }
            // else
            else
                // return null
                return null;
        }

        // To get the response from the server
        public static string GetResponseEx(string result, string sep)
        {
            // Get the index
            int index = result.IndexOf(sep);
            // If sep present
            if (index >= 0)
            {
                // Leave sep and get the remaining string and return
                index += sep.Length;
                string[] result1 = result.Substring(index).Split('|');
                return result1[0];
            }
            // else
            else
                // return null
                return null;
        }

        // To get the all the responses from the server
        public static string[] GetAllResponse(string result, string sep)
        {
            string[] result1;
            string[] result2 = new string[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
            int[] index = new int[int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems])];
            int cnt = 0, cnt1 = 0;
            for (cnt = 0; cnt < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]); cnt++)
            {
                // Get the index
                index[cnt] = result.IndexOf(sep);
                if (index[cnt] < 0)
                {
                    break;
                }
                else
                {
                    index[cnt] += 3;
                    // Leave sep and get the remaining string                 
                    result1 = result.Substring(index[cnt]).Split('|');
                    result2[cnt1++] = result1[0];
                    result = result.Substring(index[cnt]);
                }

            }
            return result2;
        }

        // Open Error Form
        public static void OpenErrorForm()
        {
            Form fc = Application.OpenForms["FormErr"];
            if (fc != null)
            {
                DC.myFormErr.Close();
            }
            DC.myFormErr = new FormErr();
            DC.myFormErr.Show();

        }

        // Close all open forms
       
        // To open a log file
        public static void ErrorLogFile(string errFileLoc, string errMsg)
        {
            try
            {
                StreamWriter ErrorLog;
                if (!File.Exists(errFileLoc))
                {
                    ErrorLog = new StreamWriter(errFileLoc);
                }
                else
                {
                    ErrorLog = File.AppendText(errFileLoc);
                }
                // Write the Err Msg in Log
                ErrorLog.WriteLine("( " + DateTime.Now.ToString() + " ) - " + errMsg);
                // Close the Log
                ErrorLog.Close();
            }
            catch
            {

            }
        }


        public static void ErrorLogCheckFile(string errFileLoc, string errMsg)
        {
            try
            {
                StreamWriter ErrorLog;
                if (!File.Exists(errFileLoc))
                {
                    ErrorLog = new StreamWriter(errFileLoc);
                }
                else
                {
                    ErrorLog = File.AppendText(errFileLoc);
                }
                // Write the Err Msg in Log
                ErrorLog.WriteLine("( " + DateTime.Now.ToString() + " ) - " + errMsg, Encoding.UTF8);
                // Close the Log
                ErrorLog.Close();
            }
            catch (Exception ex) { }
        }


        /*  // To open a log file
          public static void FSErrorLogFile(string errMsg)
          {
              if (!File.Exists("FSErrorLogfile.txt"))
              {
                  DC.fErrorLog = new StreamWriter("FSErrorLogfile.txt");
              }
              else
              {
                  DC.fErrorLog = File.AppendText("FSErrorLogfile.txt");
              }
              // Write the Err Msg in Log
              DC.fErrorLog.WriteLine(errMsg);
              // Close the Log
              DC.fErrorLog.Close();
          }*/

        // To load images
        public static void loadImages(Control control, string path)
        {
            try
            {
                // Load the image
                control.BackgroundImage = Image.FromFile(path + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EF001 :" + "Image Required for Loading Not Found" + "-" + ex.ToString());
            }
        }
    }
}
