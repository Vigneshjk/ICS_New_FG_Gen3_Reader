using RFIDLIB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2CQR
{
    public class H003 : InterReader
    {
        public UIntPtr hreader;
        public UIntPtr htaghandle;
        public Byte readerType;
        byte[] AntennaSel = new byte[16];
        byte AntennaSelCount = byte.Parse("0");
        public ReaderL1 readerL1 = new ReaderL1();
        public static string readerSecFlag = "";
        static string lastuid = "-";
        UIntPtr InvenParamSpecList = UIntPtr.Zero;

        List<string> serialNumbers = new List<string>();
        public string[] antId;
        // Create an array of bytes of size 50
        byte[] tagReadData = new byte[50];
        // Initialize RFID Interface
        public bool initRfidReader()
        {
            bool sts = false;
            // Create a new instance of the reader
            sts = NewInstanceReader();
            // Open USB Connection if init succeeded
            sts = (sts == true) ? OpenUSBConnection() : sts;
            if (sts == true)
            {
                return sts;
            }
            else
            {
                closeRFIDReader();
                return sts;
            }
        }

        // For declaring Reader
        public bool NewInstanceReader()
        {
            try
            {
                // Initialize reader and Load drivers
                hreader = UIntPtr.Zero;
                rfidlib_reader.RDR_LoadReaderDrivers(DC.tempPath + "\\Drivers");
                return true;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH003001:" + ex.ToString());
                return false;
            }
        }

        // Open USB Connection
        public bool OpenUSBConnection()
        {
            try
            {
                string ipAddr = System.IO.File.ReadAllText("C:\\2CQR\\ICS\\IP.txt");

                UInt16 port = 9909;
                string connstr = RFIDLIB.rfidlib_def.CONNSTR_NAME_RDTYPE + "=" + "RD242" + ";" +
                          RFIDLIB.rfidlib_def.CONNSTR_NAME_COMMTYPE + "=" + RFIDLIB.rfidlib_def.CONNSTR_NAME_COMMTYPE_NET + ";" +
                          RFIDLIB.rfidlib_def.CONNSTR_NAME_REMOTEIP + "=" + ipAddr + ";" +
                          RFIDLIB.rfidlib_def.CONNSTR_NAME_REMOTEPORT + "=" + port.ToString() + ";" +
                          RFIDLIB.rfidlib_def.CONNSTR_NAME_LOCALIP + "=" + "";
                //string connstr = RFIDLIB.rfidlib_def.CONNSTR_NAME_RDTYPE + "=" + "RD242" + ";" +
                //         RFIDLIB.rfidlib_def.CONNSTR_NAME_COMMTYPE + "=" + RFIDLIB.rfidlib_def.CONNSTR_NAME_COMMTYPE_USB + ";" +
                //         RFIDLIB.rfidlib_def.CONNSTR_NAME_HIDADDRMODE + "=" + "USB" + ";" +
                //         RFIDLIB.rfidlib_def.CONNSTR_NAME_HIDSERNUM + "=" + "11C2170377";
                int iret = RFIDLIB.rfidlib_reader.RDR_Open(connstr, ref hreader);
                // Call required to open reader driver
                if (iret != 0)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "EH003002" + iret.ToString());
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH003003" + e.ToString());
                return false;
            }
        }

        public int getNoOfTags()
        {
            try
            {
                if (serialNumbers.Count > 0)
                {
                    lastuid = serialNumbers.Count > 0 ? serialNumbers[0] : lastuid;
                    return serialNumbers.Count;
                }
                else
                {
                    serialNumbers = new List<string>();
                    return 0;
                }
            }
            catch (Exception e)
            {
                // Handle the exception
                DC.ErrorLogFile(DC.ERRFILELOC, "EH003004:" + e.ToString());
                return 0;
            }
        }

        public bool tagDetection()
        {
            bool sts = false;
            if (readerSecFlag != "")
            {
                new ReaderL1().reWriteAFI(readerSecFlag);
                readerSecFlag = "";
            }
            //closeRFIDReader();
            //if (initRfidReader())
            //{
            Byte[] uid;
            byte[] AntennaSel = new byte[16];
            byte AntennaSelCount = 0;
            try
            {
                Byte AIType = RFIDLIB.rfidlib_def.AI_TYPE_NEW;
                AntennaSelCount = 1;
                int icount = 0;
                for (int i = 0; i < AntennaSelCount; i++)
                {
                    AntennaSel[icount++] = (byte)(i + 1);
                }

                int iret;
                UIntPtr InvenParamSpecList = UIntPtr.Zero;
                InvenParamSpecList = RFIDLIB.rfidlib_reader.RDR_CreateInvenParamSpecList();
                string strUid = "";
                string straipid = "";
                if (InvenParamSpecList.ToUInt64() != 0)
                {
                    rfidlib_aip_iso15693.ISO15693_CreateInvenParam(InvenParamSpecList, 0, 0, 0, 0);

                    if (UIntPtr.Zero != InvenParamSpecList)
                    {
                        iret = RFIDLIB.rfidlib_reader.RDR_TagInventory(hreader, AIType, AntennaSelCount, AntennaSel, InvenParamSpecList);

                        if (iret == 0)
                        {
                            UIntPtr dnhReport = RFIDLIB.rfidlib_reader.RDR_GetTagDataReport(hreader, RFIDLIB.rfidlib_def.RFID_SEEK_FIRST);

                            while (dnhReport != UIntPtr.Zero)
                            {
                                uid = new byte[64];
                                uint aipid = 0;
                                uint tagid = 0;
                                uint antid = 0;
                                byte DsfidAfi = 0;
                                iret = RFIDLIB.rfidlib_aip_iso15693.ISO15693_ParseTagDataReport(dnhReport, ref aipid, ref tagid, ref antid, ref DsfidAfi, uid);

                                if (0 == iret)
                                {
                                    strUid += BitConverter.ToString(uid, 0, 8).Replace("-", string.Empty) + ";";
                                    straipid += antid + ";";
                                    antId = straipid.Split(';');
                                }
                                dnhReport = RFIDLIB.rfidlib_reader.RDR_GetTagDataReport(hreader, RFIDLIB.rfidlib_def.RFID_SEEK_NEXT);
                            }
                        }
                        if (strUid == "")
                            sts = softwareSpecFunc();
                        else
                        {
                            DC.serialNumber = strUid.Split(';');
                            DC.noOfTags = DC.serialNumber.Length - 1;
                            if (DC.noOfTags > int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]))
                            {
                                DC.noOfTags = int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]);
                            }
                            sts = true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "H0032006:" + e.ToString());
                DC.rfidfirsttime = false;
                DC.formTriggerTmr.Start();
                return false;
            }
            return sts;
        }


        public bool tagRead(int cntNoOfTags)
        {
            bool sts = false;
            // Create an array of bytes of size 50
            DC.tagReadData = new byte[50];
            // Create an array of char of size 50
            DC.tagReadDataASCII = new char[50];
            try
            {
                // Create an array of char of size 50
                byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
                int iret = RFIDLIB.rfidlib_reader.RDR_SetAcessAntenna(hreader, byte.Parse(antId[cntNoOfTags]));
                // To hold the tag handle
                if (htaghandle != UIntPtr.Zero && iret != 0)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "EH003006:");
                }
                else if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    uint noOfBlocksRead = 0;
                    uint noOfData = 0;
                    byte[] data = new byte[100];
                    int cnt = 0;
                    while (cnt < 5)
                    {
                        int ret = rfidlib_aip_iso15693.ISO15693_ReadMultiBlocks(hreader, htaghandle, 1, 0, 8, ref noOfBlocksRead, data, 100, ref noOfData);
                        if (ret == 0)
                        {

                            int cnt2 = 0;
                            for (int i = 0; i < noOfData; i++)
                            {
                                if (i % 5 != 0)
                                {
                                    DC.tagReadData[cnt2++] = data[i];
                                    // Convert into ASCII character
                                    DC.tagReadDataASCII[cnt2 - 1] = (char)DC.tagReadData[cnt2 - 1];
                                }
                                cnt++;
                            }
                            // Change in Required Format
                            DC.datamodelTypeSel.DMRead();
                            if ((DC.blankIndicator == 0) || (DC.checkSumVerify == false))
                            {
                                DC.errMsg = "H0032008:";
                                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                                sts = false;
                            }
                            else
                            {
                                // Store the Item Id for sending to another app
                                string[] temp = (new string(DC.mainTagReadDataASCII)).Split('\0');
                                DC.ItemId = temp[0];
                                DC.ItemPiecePos[cntNoOfTags] = DC.indiviItemPiecePos;
                                DC.ItemNoOfPieces[cntNoOfTags] = DC.indivItemNoOfPieces;
                                sts = true;
                            }
                        }

                        else
                        {
                            DC.errMsg = "H0032009:";
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                            sts = false;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DC.errMsg = "H0032010:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }

            return sts;

        }
        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }
        public bool tagWrite()
        {
            DC.tempVerification = "PASS";

            // Initialize number of tags to 0
            // Iterate the loop for the number of tags present
            for (int cntNoOfTags = 0; cntNoOfTags < DC.noOfTags && DC.tempVerification == "PASS"; cntNoOfTags++)
            {
                // Change it into required DataModel
                // Change it into required DataModel
                //string prev = inVar.itemNo;
                //inVar.itemNo = inVar.itemNo.PadRight(50, (char)0);
                DC.datamodelTypeSel.DMWrite();
                //inVar.itemNo = prev;

                try
                {
                    // Create an array of char of size 50
                    byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
                    int iret = RFIDLIB.rfidlib_reader.RDR_SetAcessAntenna(hreader, byte.Parse(antId[cntNoOfTags]));
                    // To hold the tag handle
                    if (htaghandle != UIntPtr.Zero && iret != 0)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "EH003015:");
                        //sts = false;
                    }
                    else if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                    //// Connect to the tag using the RFIDLIB library
                    //htaghandle = UIntPtr.Zero;
                    //int iret = rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, Encoding.ASCII.GetBytes(inVar.serialNumber), ref htaghandle);

                    // if (iret == 0)
                    {
                        // Perform the write operation using the ISO15693_WriteMultipleBlocks method
                        int blkAddr = 0; // Starting block address
                        int numOfBlks = DC.mainTagWriteData.Length / 8; // Number of blocks to write
                        byte[] newBlksData = DC.mainTagWriteData; // Data to write to the blocks
                        //byte[] newBlksData = StringToByteArray("52");
                        iret = rfidlib_aip_iso15693.ISO15693_WriteMultipleBlocks(hreader, htaghandle, (uint)blkAddr, (uint)numOfBlks, newBlksData, (uint)newBlksData.Length);

                        if (iret == 0)
                        {
                            // Write operation successful
                            DC.tempVerification = "PASS";
                        }
                        else
                        {
                            if (iret != 0)
                            {
                                if (iret == -17)
                                {
                                    int Errret = RFIDLIB.rfidlib_reader.RDR_GetReaderLastReturnError(hreader);
                                }
                            }
                            // Write operation failed
                            DC.tempVerification = "FAIL";
                            DC.ErrorLogFile(DC.ERRFILELOC, "E124" + "Write operation failed");
                        }

                        // Disconnect from the tag
                        iret = rfidlib_reader.RDR_TagDisconnect(hreader, htaghandle);
                        if (iret != 0)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "EH003016" + iret.ToString());
                        }
                    }
                    else
                    {
                        // Tag connection failed
                        DC.tempVerification = "FAIL";
                        DC.ErrorLogFile(DC.ERRFILELOC, "EH003017: Failed to connect to the tag");
                    }
                }
                catch (Exception ex)
                {
                    // Exception occurred during the write operation
                    DC.tempVerification = "FAIL";
                    DC.ErrorLogFile(DC.ERRFILELOC, "EH003018" + ex.ToString());
                }
            }
            return (DC.tempVerification == "PASS" ? true : false);
        }


        public int writeAfi(int cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = (rfidlib_aip_iso15693.ISO15693_WriteAFI(hreader, htaghandle, DC.afi));
                    DC.ErrorLogFile(DC.ERRFILELOC, "writeaf" + ret.ToString() + " " + DC.serialNumber[cntNoOfTags]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }

        //public int writeAfiNalsar(int cntNoOfTags)
        //{
        //    try
        //    {
        //        byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
        //        UIntPtr htaghandle = UIntPtr.Zero;
        //        if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
        //        {
        //            int ret = (rfidlib_aip_iso15693.ISO15693_WriteAFI(hreader, htaghandle, DC.afiNalsar));
        //            DC.ErrorLogFile(DC.ERRFILELOC, "writeaf" + ret.ToString() + " " + DC.serialNumber[cntNoOfTags]);
        //            return ret;
        //        }
        //        else
        //            return 0x95;
        //    }
        //    catch (Exception e)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
        //        return 0x95;
        //    }
        //}
        public int writeAfiNalsar(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiNalsar(string sno)
        {
            return 0;
        }

        public int writeAfiUOK(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiUOK(string sno)
        {
            return 0;
        }
        public int writeDsfid(int cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = (rfidlib_aip_iso15693.ISO15693_WriteDSFID(hreader, htaghandle, DC.dsfid));
                    DC.ErrorLogFile(DC.ERRFILELOC, "writeds" + ret.ToString() + " " + DC.serialNumber[cntNoOfTags]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }

        public int writeEas(int cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = 0x95;
                    if (DC.eas == 0xA2)
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_EableEAS(hreader, htaghandle));
                    }
                    else
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_DisableEAS(hreader, htaghandle));
                    }
                    DC.ErrorLogFile(DC.ERRFILELOC, "writeeass" + ret.ToString() + " " + DC.serialNumber[cntNoOfTags]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }


        }

        public int writeReas(int cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[cntNoOfTags]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = 0x95;
                    if (DC.reas == 0xA2)
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_DisableEAS(hreader, htaghandle));
                    }
                    else
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_EableEAS(hreader, htaghandle));
                    }
                    DC.ErrorLogFile(DC.ERRFILELOC, "writereass" + ret.ToString() + " " + DC.serialNumber[cntNoOfTags]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }
        public bool softwareSpecFunc()
        {
            DC.noOfTags = 0;
            return false;
        }

        public int SetOutput(int relayNo, int onOff, int time)
        {
            return 0;
        }

        public string GetReaderDetails()
        {
            return "23856431";
        }
        public void closeRFIDReader()
        {
            RFIDLIB.rfidlib_reader.RDR_Close(hreader);
            hreader = UIntPtr.Zero;
        }

        int InterReader.writeAfi(string cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[int.Parse(cntNoOfTags)]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = (rfidlib_aip_iso15693.ISO15693_WriteAFI(hreader, htaghandle, DC.afi));
                    DC.ErrorLogFile(DC.ERRFILELOC, "writeaf" + ret.ToString() + " " + DC.serialNumber[int.Parse(cntNoOfTags)]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }

        int InterReader.writeDsfid(string cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[int.Parse(cntNoOfTags)]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = (rfidlib_aip_iso15693.ISO15693_WriteDSFID(hreader, htaghandle, DC.dsfid));
                    DC.ErrorLogFile(DC.ERRFILELOC, "writeds" + ret.ToString() + " " + DC.serialNumber[int.Parse(cntNoOfTags)]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }

        public int writeEas(string cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[int.Parse(cntNoOfTags)]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = 0x95;
                    if (DC.eas == 0xA2)
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_EableEAS(hreader, htaghandle));
                    }
                    else
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_DisableEAS(hreader, htaghandle));
                    }
                    DC.ErrorLogFile(DC.ERRFILELOC, "writeeass" + ret.ToString() + " " + DC.serialNumber[int.Parse(cntNoOfTags)]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }

        public int writeReas(string cntNoOfTags)
        {
            try
            {
                byte[] bytes = StringToByteArray(DC.serialNumber[int.Parse(cntNoOfTags)]);
                UIntPtr htaghandle = UIntPtr.Zero;
                if (rfidlib_aip_iso15693.ISO15693_Connect(hreader, 1, 1, bytes, ref htaghandle) == 0)
                {
                    int ret = 0x95;
                    if (DC.reas == 0xA2)
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_DisableEAS(hreader, htaghandle));
                    }
                    else
                    {
                        ret = (rfidlib_aip_iso15693.NXPICODESLI_EableEAS(hreader, htaghandle));
                    }
                    DC.ErrorLogFile(DC.ERRFILELOC, "writereass" + ret.ToString() + " " + DC.serialNumber[int.Parse(cntNoOfTags)]);
                    return ret;
                }
                else
                    return 0x95;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EH001:" + e.ToString());
                return 0x95;
            }
        }
    }
}
