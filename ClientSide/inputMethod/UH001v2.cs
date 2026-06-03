using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public class UH001v2 : InterInputMethod
    {
        // Variable declared for doing reader operations
        private DLLProjectx86.CallReceive aReceive;
        private byte conntype = 0x02; // USB = 0x02
        private static bool usage = false;
        private static string mainString = "";
        private static string prevString = "-";
        int RetDword = 1;
        private static bool flag = false;
        string TIDtagdata = "";

        public bool initInputMethod(Control control)
        {
            SoftwareLicense.LicCheck lic = new SoftwareLicense.LicCheck();
            lic.SoftwareNo = 3;
            lic.SoftwareTypeDisplay = "2CQR_CardReader";
            lic.PathWorkingDirectory = @"C:\2CQR\CardReader\";
            lic.SInfo = DC.ReaderID;
            lic.OverLap = true;
            if (lic.LicChecker() == true)
            {
                return initCardReader();
            }
            else
            {
                DC.errMsg = "License Required for CardReader \r" + lic.ResultData + " \r Err Msg - \r " + lic.ErrMsg;
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
        }

        // Initialize RFID Interface
        public bool initCardReader()
        {
            aReceive = DataReceive;
            return true;
        }

        public bool internalinitcardreader()
        {

            bool sts = false;
            if (DLLProjectx86.Connect(conntype, null, aReceive) == 0)
            {
                sts = true;
            }
            else
            {
                unInitInputMethod();
            }
            return sts;
        }

        // Read Id
        public bool readId()
        {
            bool sts = false;
            try
            {
                int RDetWord = 1;
                if (internalinitcardreader())
                {
                    flag = true;
                    for (int i = 0; i < 5; i++)
                    {
                        RDetWord = DLLProjectx86.ReadSingle();
                        if (RDetWord == 0)
                            break;
                    }
                    flag = false;
                    // DC.ErrorLogFile(DC.ERRFILELOC, "***D eNTERED 9IMP ");
                    if (RDetWord == 0)
                    {
                        //DC.ErrorLogFile(DC.ERRFILELOC, "***D eNTERED 9 ");
                        
                            // DC.ErrorLogFile(DC.ERRFILELOC, "***D eNTERED 10");
                            if (mainString != "")
                            {
                                string temp = mainString.Split(';')[0];
                                // DC.ErrorLogFile(DC.ERRFILELOC, "***D eNTERED 11" + prevString + ":" + temp);
                                if (prevString != temp)
                                {
                                    prevString = temp;
                                    // DC.ErrorLogFile(DC.ERRFILELOC, "***d Entered 12" + prevString);
                                    return itemRead();
                                }
                            }
                        
                        else
                            return true;
                    }
                    else
                    {
                        mainString = "";
                        prevString = "-";
                    }
                    unInitInputMethod();
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreUH2006:" + e.ToString());
            }

            return sts;
        }

        public bool itemRead()
        {
            bool sts = false;

            byte[] AccessPassword = new byte[] { 0, 0, 0, 0 };
            byte MemBank = (byte)3;
            int StartIndex = 2;
            int Length = 16;
            byte[] PC = new byte[2], EPC = new byte[12], Data = new byte[1024];
            int Size = 0;
            SetSelect();

            int RetDword = 1;
            for (int i = 0; i < 5; i++)
            {
                RetDword = DLLProjectx86.ReadData(AccessPassword, MemBank, StartIndex, Length, PC, EPC, Data, ref Size);
                if (RetDword == 0)
                    break;
            }
            if (RetDword != 0)
            {
                Length = 6;
                for (int j = 0; j < 5; j++)
                {
                    RetDword = DLLProjectx86.ReadData(AccessPassword, MemBank, StartIndex, Length, PC, EPC, Data, ref Size);
                    if (RetDword == 0)
                    {
                        break;
                    }
                }
            }
            if (RetDword == 0)
            {
                string itemid = "";
                for (int cnt = 0; cnt < Data.Length; cnt++)
                {
                    if (Data[cnt] != 0)
                        itemid += Convert.ToChar(Data[cnt]);
                }
                //DC.ErrorLogFile(DC.ERRFILELOC, "*** D entered 14" + itemid);
                if (!validateChar(itemid))
                {
                    DC.dpID = null;
                }
                else
                {
                    DC.dpID = itemid.Replace("--", "");
                    if (DC.dpID.Contains(DC.dAHolder[(int)DC.dAName.TagReaderPattern]))
                    {
                        if (DC.dAHolder[(int)DC.dAName._2CQRTagging] == "Y")
                            DC.dpID = DC.dpID.Replace(DC.dAHolder[(int)DC.dAName.TagReaderPattern], "");
                    }
                    DC.ErrorLogFile(DC.ERRFILELOC, "eNTERED 13" + DC.dpID);
                    sts = true;
                }
            }

            return sts;
        }

        int SetSelect()
        {
            try
            {
                byte Target = (byte)0;
                byte Action = (byte)0;
                byte MemBank = 1;
                int Pointer = 32;
                byte Truncated = 0;
                byte[] MaskByt = HexStringToBytes(mainString.Split(';')[0]);
                if (MaskByt != null)
                {
                    DLLProjectx86.SetSelectParam(Target, Action, MemBank, Pointer, Truncated, MaskByt, (byte)MaskByt.Length);
                }
                return 0;
            }
            catch
            {
                return 1;//ShowRetDword("SetSelectParam");
            }
        }
        public void inputVarDeclaration()
        {
            //throw new NotImplementedException();
        }

        byte[] HexStringToBytes(string HexString)
        {
            HexString = HexString.Replace(" ", "");

            if (string.IsNullOrEmpty(HexString))
            {
                return null;
            }
            if (HexString.Length % 2 > 0)
            {
                HexString = "0" + HexString;
            }
            int ByteInt = HexString.Length / 2;
            byte[] ByteAr = new byte[ByteInt];
            for (int i = 0; i < ByteInt; i++)
            {
                ByteAr[i] = Convert.ToByte(HexString.Substring(i * 2, 2), 16);
            }
            return ByteAr;
        }

        public int DataReceive(byte Type, byte Command, int LpRecSize, IntPtr LpRecByt)
        {
            if (flag == true)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "***D Entered 1");
                if (usage == false)
                {
                    usage = true;
                    try
                    {
                        byte[] RecByt = null;

                        if (LpRecSize > 1)
                        {
                            RecByt = new byte[LpRecSize];
                            System.Runtime.InteropServices.Marshal.Copy(LpRecByt, RecByt, 0, LpRecSize);
                            if (RecByt != null && RecByt.Length > 1)
                            {
                                string raw = (BitConverter.ToString(RecByt).Replace("-", ""));
                                raw = raw.Substring(6, 24);
                                if (!mainString.Contains(raw + ";"))
                                {
                                    mainString += raw + ";";
                                }
                                try
                                {
                                    byte[] AccessPassword = new byte[] { 0, 0, 0, 0 };
                                    byte MemBank = 2;
                                    int StartIndex = 0;
                                    int Length = 6;
                                    byte[] PC = new byte[2], EPC = new byte[12], Data = new byte[1024];
                                    int Size = 0;
                                    SetSelect();
                                    RetDword = DLLProjectx86.ReadData(AccessPassword, MemBank, StartIndex, Length, PC, EPC, Data, ref Size);
                                    if (RetDword == 0)
                                    {
                                        string _Custom2 = BytesToHexString(Data, " ", 0, Size).ToString();
                                        if (!TIDtagdata.Contains(_Custom2 + ";"))
                                        {
                                            TIDtagdata += string.Join("", _Custom2.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries)) + ";";
                                        }
                                    }
                                }
                                catch (Exception e)
                                {
                                    DC.ErrorLogFile(DC.ERRFILELOC, "EreUH001v20002:" + e.ToString());
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
                        mainString = "";
                        TIDtagdata = "";
                    }
                    usage = false;
                }
            }
            return 1;
        }
       
        string BytesToHexString(byte[] Bytes, string Separator, int startIndex = 0, int length = 0)
        {
            if (length <= 0)
            {
                length = Bytes.Length - startIndex;
            }
            return BitConverter.ToString(Bytes, startIndex, length).Replace("-", "");
        }
        public void unInitInputMethod()
        {
            try
            {
                DLLProjectx86.Disconnect();
            }
            catch
            {

            }
        }

        public bool verifyEnroll()
        {
            return true;
        }

        public bool writeData(string data)
        {
            return true;
        }

        public void variableDeclaration()
        {
            mainString = "";
            prevString = "-";
        }

        public void getItemNo()
        {
        }
        private bool validateChar(string itemId)
        {
            Regex r = new Regex("^[a-zA-Z0-9-]+$");
            return r.IsMatch(itemId);
        }
    }
}
