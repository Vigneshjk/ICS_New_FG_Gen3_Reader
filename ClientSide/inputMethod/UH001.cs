using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2CQR
{
    public class UH001 : InterInputMethod
    {
        // Variable declared for doing reader operations
        private DLLProject.CallReceive aReceive;
        private byte conntype = 0x02; // USB = 0x02
        private static bool usage = false;
        private static string mainString = "";
        private static string prevString = "-";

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
            bool sts = false;
            aReceive = DataReceive;
            if (DLLProject.Connect(conntype, null, aReceive) == 0)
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
                for (int i = 0; i < 5; i++)
                {
                    RDetWord = DLLProject.ReadSingle();
                    if (RDetWord == 0)
                        break;
                }
                DC.ErrorLogFile(DC.ERRFILELOC, "RDetWord: " + RDetWord);
                if (RDetWord == 0)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "mainStringB: " + mainString);
                    if (mainString != "")
                    {
                        string temp = mainString.Split(';')[0];
                        DC.ErrorLogFile(DC.ERRFILELOC, "mainStringTemp: " + temp + "prevstring:" + prevString);
                        if (prevString != temp)
                        {
                            prevString = temp;
                            return itemRead();
                        }
                        else
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "No mainStringTemp: " + temp + " prevstring:" + prevString);

                        }
                    }
                }
                else
                {
                    mainString = "";
                    prevString = "-";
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
            byte MemBank = (byte)1;
            int StartIndex = 2;
            int Length = 6;
            byte[] PC = new byte[2], EPC = new byte[12], Data = new byte[1024];
            int Size = 0;
            SetSelect();

            int RetDword = 1;
            for (int i = 0; i < 5; i++)
            {
                RetDword = DLLProject.ReadData(AccessPassword, MemBank, StartIndex, Length, PC, EPC, Data, ref Size);
                if (RetDword == 0)
                    break;
            }
            if (RetDword != 0)
            {
                Length = 8;
                for (int j = 0; j < 5; j++)
                {
                    RetDword = DLLProject.ReadData(AccessPassword, MemBank, StartIndex, Length, PC, EPC, Data, ref Size);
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
                DC.ErrorLogFile(DC.ERRFILELOC, "mainStringItemId: " + itemid);
                if (itemid.Substring(0, 2) != "--")
                {
                    DC.dpID = itemid;
                    sts = true;
                }
                else
                {
                    DC.dpID = itemid.Replace("--", "");
                    sts = true;
                }
                DC.ErrorLogFile(DC.ERRFILELOC, "dpid: " + DC.dpID);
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
                int Pointer = 32;// BytesToInt(HexStringToBytes(txtSelPrt3.Text + txtSelPrt2.Text + txtSelPrt1.Text + txtSelPrt0.Text));
                byte Truncated = 0;// ckxTruncated.Checked ? (byte)0x80 : (byte)0x00;
                byte[] MaskByt = HexStringToBytes(mainString.Split(';')[0]);
                return DLLProject.SetSelectParam(Target, Action, MemBank, Pointer, Truncated, MaskByt, (byte)MaskByt.Length);
            }
            catch
            {
                return 1;//ShowRetDword("SetSelectParam");
            }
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
            if (usage == false)
            {
                usage = true;
                try
                {
                    byte[] RecByt = null;
                    if (LpRecSize > 0)
                    {
                        RecByt = new byte[LpRecSize];
                        System.Runtime.InteropServices.Marshal.Copy(LpRecByt, RecByt, 0, LpRecSize);
                        if (RecByt != null && RecByt.Length >= 17)
                        {
                            string raw = (BitConverter.ToString(RecByt).Replace("-", ""));
                            raw = raw.Substring(6, 24);
                            if (!mainString.Contains(raw + ";"))
                            {
                                mainString += raw + ";";
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
                    mainString = "";
                }
                usage = false;
            }
            return 1;
        }

        public void unInitInputMethod()
        {
            try
            {
                DLLProject.Disconnect();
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

        public void inputVarDeclaration()
        {
            //throw new NotImplementedException();
        }

        public void getItemNo()
        {
        }
    }
}
