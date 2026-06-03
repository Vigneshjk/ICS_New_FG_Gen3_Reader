using System;
using System.Collections.Generic;
using System.Text;
using FEDM;
using FEDM.TagHandler;


namespace _2CQR
{
    public class FGGen3 : InterReader
    {
       
        private ReaderModule reader;
        private Connector connector;

        static int timerForNextRound = 2;
        // Initialize RFID Interface
        public bool initRfidReader()
        {
            bool sts = true;

            sts = NewInstanceReader();
            sts = (sts == true) ? OpenUSBConnection() : false;

            return sts;
        }

        // For declaring Reader
        public bool NewInstanceReader()
        {
            try
            {
                reader = new ReaderModule(RequestMode.UniDirectional);
                return true;
            }
            catch (Exception ex)
            {
                DC.errMsg += "ErrCodeFGG3 001: Reader not instantiated";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return false;
            }
        }

        // Open USB Connection
        public bool OpenUSBConnection()
        {
            try
            {
                UsbManager.startDiscover(null);

                DC.ErrorLogFile(DC.ERRFILELOC, "Waiting for USB Reader...");

                int wait = 0;

                while (UsbManager.readerCount() == 0 && wait < 50)
                {
                    System.Threading.Thread.Sleep(100);
                    wait++;
                }

                if (UsbManager.readerCount() == 0)
                    return false;

                UsbScanInfo usbScanInfo = UsbManager.popDiscover();

                UsbManager.stopDiscover();

                if (!usbScanInfo.isValid())
                    return false;

                connector = usbScanInfo.connector();

                int state = reader.connect(connector);

                if (state != ErrorCode.Ok)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                DC.errMsg += "ErrCodeFGG3 002: Reader Not Connected";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return false;
            }
        }

        public int getNoOfTags()
        {
            return DC.noOfTags;

        }

        public bool tagDetection()
        {
            try
            {
                // Use table mode (same concept as old ISO_TABLE)
                reader.hm().setUsageMode(Hm.UsageMode.UseTable);

                // Perform inventory
                int readerStatus = reader.hm().inventory();

                // Retry once (similar to old fallback behavior)
                if (readerStatus != ErrorCode.Ok)
                {
                    System.Threading.Thread.Sleep(200);

                    readerStatus = reader.hm().inventory();

                    if (readerStatus != ErrorCode.Ok)
                    {
                        // Same as old: fallback call
                        return softwareSpecFunc();
                    }
                }

                // Get number of detected tags
                ulong tagCount = reader.hm().itemCount();
                DC.noOfTags = (int)tagCount;
                DC.curSerialNumber = "";

                // Apply MaxItems limit (same as old)
                int maxItems = int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]);

                if (DC.noOfTags > maxItems)
                {
                    DC.noOfTags = maxItems;
                }

                // Initialize array
                DC.serialNumber = new string[DC.noOfTags];

                // Read tag UIDs
                for (int i = 0; i < DC.noOfTags; i++)
                {
                    TagItem tagItem = reader.hm().tagItem((uint)i);

                    if (tagItem != null)
                    {
                        DC.serialNumber[i] = tagItem.iddToHexString();
                    }
                    else
                    {
                        DC.serialNumber[i] = "";
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2006 (New Reader): " + e.ToString());

                DC.rfidfirsttime = false;
                DC.formTriggerTmr.Start();

                return false;
            }
        }


        public virtual bool tagRead(int cntNoOfTags)
        {
            bool sts = true;

            try
            {
                TagItem tagItem = reader.hm().tagItem((uint)cntNoOfTags);

                if (tagItem == null)
                    return false;

                ThBase th = reader.hm().createTagHandler(tagItem);

                if (!(th is ThIso15693 th15693))
                {
                    th.Dispose();
                    return false;
                }

                DataBuffer data = new DataBuffer();

                int state = -1;
                int retry = 0;

                for (retry = 0; retry < 7; retry++)
                {
                    state = th15693.readMultipleBlocks(
                                0,
                                10,
                                out ulong blockSize,
                                data
                            );

                    if (state == ErrorCode.Ok)
                        break;

                    DC.ErrorLogFile(DC.ERRFILELOC, $"TagRead Attempt {retry + 1} Failed : {state}");

                    System.Threading.Thread.Sleep(500);
                }

                if (state != ErrorCode.Ok)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "TagRead Failed after retries");

                    closeRFIDReader();
                    DC.rfidfirsttime = false;
                    DC.formTriggerTmr.Start();

                    data.Dispose();
                    th.Dispose();

                    return false;
                }

                byte[] bytes = data.data();

                // Convert to HEX string
                string hex = BitConverter.ToString(bytes).Replace("-", " ");

                // Convert HEX → ASCII (same as old logic)
                string ascii = HexToAscii(hex);

                // Remove spaces for byte conversion
                string hexClean = hex.Replace(" ", "");

                // Convert HEX → byte[]
                byte[] convertedBytes = new byte[hexClean.Length / 2];
                for (int i = 0; i < convertedBytes.Length; i++)
                {
                    convertedBytes[i] = Convert.ToByte(hexClean.Substring(i * 2, 2), 16);
                }

                // Assign to DC
                DC.tagReadData = convertedBytes;
                DC.tagReadDataASCII = ascii.ToCharArray();

                DC.datamodelTypeSel.DMRead();

                if ((DC.blankIndicator == 0) || (DC.checkSumVerify == false))
                {
                  
                    DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2008: (DC.blankIndicator = 0) || DC.checkSumVerify = false");
                    sts = false;
                }
                else
                {
                    string[] temp = (new string(DC.mainTagReadDataASCII)).Split('\0');

                    DC.ItemId = temp[0];

                    DC.ItemPiecePos[cntNoOfTags] = DC.indiviItemPiecePos;
                    DC.ItemNoOfPieces[cntNoOfTags] = DC.indivItemNoOfPieces;
                }

                data.Dispose();
                th.Dispose();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "TagRead Error : " + ex);

                sts = false;
            }

            return sts;

        }

        public string HexToAscii(string hex)
        {
            StringBuilder result = new StringBuilder();

            string[] hexValues = hex.Split(' ');

            foreach (string hexVal in hexValues)
            {
                if (!string.IsNullOrWhiteSpace(hexVal))
                {
                    int value = Convert.ToInt32(hexVal, 16);
                    result.Append((char)value);
                }
            }

            return result.ToString();
        }

        public bool tagWrite()
        {
            DC.indexNo = 0;
            DC.tempVerification = "PASS";

            // ----------------------------------
            // Prevent multi-tag issue
            // ----------------------------------
            if (DC.noOfTags != 1)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Write aborted: Multiple or no tags detected");
                return false;
            }

            for (int cntNoOfTags = 0;
                 (cntNoOfTags < DC.noOfTags) && (DC.tempVerification == "PASS");
                 cntNoOfTags++)
            {
                DC.indexNo++;

                try
                {
                    // -------------------------------
                    // Get Tag
                    // -------------------------------
                    TagItem tagItem = reader.hm().tagItem((uint)cntNoOfTags);

                    if (tagItem == null)
                    {
                        DC.tempVerification = "FAIL";
                        DC.ErrorLogFile(DC.ERRFILELOC, "TagWrite: tagItem is null");
                        break;
                    }

                    ThBase th = reader.hm().createTagHandler(tagItem);

                    if (!(th is ThIso15693 th15693))
                    {
                        th.Dispose();
                        DC.tempVerification = "FAIL";
                        DC.ErrorLogFile(DC.ERRFILELOC, "TagWrite: Not ISO15693 tag");
                        break;
                    }


                    // -------------------------------
                    // Prepare Data
                    // -------------------------------
                    DC.datamodelTypeSel.DMWrite();

                    // -------------------------------
                    // Get System Info
                    // -------------------------------
                    ThIso15693.SystemInfo sysInfo = new ThIso15693.SystemInfo();
                    int sysState = th15693.getSystemInformation(sysInfo, false);

                    if (sysState != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Failed to get System Info");
                        th.Dispose();
                        DC.tempVerification = "FAIL";
                        break;
                    }

                    //ulong blockSize = sysInfo.blockSize();
                    ulong blockSize = sysInfo.blockSize();

                    if (blockSize != 4 && blockSize != 8)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, $"Invalid blockSize from tag: {blockSize}, forcing to 4");
                        blockSize = 4;
                    }

                    // -------------------------------
                    // Align Data (Padding Fix)
                    // -------------------------------
                    int totalBytes = DC.mainTagWriteData.Length;
                    int remainder = totalBytes % (int)blockSize;

                    if (remainder != 0)
                    {
                        int padding = (int)blockSize - remainder;

                        Array.Resize(ref DC.mainTagWriteData, totalBytes + padding);

                        for (int i = totalBytes; i < DC.mainTagWriteData.Length; i++)
                        {
                            DC.mainTagWriteData[i] = 0x00;
                        }

                        totalBytes = DC.mainTagWriteData.Length;
                    }

                    int totalBlocks = totalBytes / (int)blockSize;

                    // -------------------------------
                    // WRITE BLOCKS (SDK STYLE)
                    // -------------------------------
                    int dataIndex = 0;

                    for (int block = 0; block < totalBlocks; block++)
                    {
                        byte[] blockData = new byte[blockSize];

                        for (int i = 0; i < (int)blockSize; i++)
                        {
                            blockData[i] = (byte)DC.mainTagWriteData[dataIndex++];
                        }

                        DataBuffer data = new DataBuffer(blockData);

                        int state = -1;

                        for (int retry = 0; retry < 3; retry++)
                        {
                            System.Threading.Thread.Sleep(50);

                            state = th15693.writeMultipleBlocks(
                                        (ulong)block,
                                        1,              // SDK style (VERY IMPORTANT)
                                        blockSize,
                                        data
                                    );

                            if (state == ErrorCode.Ok)
                                break;

                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"Block {block} Retry {retry + 1} Failed: {state}");
                        }

                        data.Dispose();

                        if (state != ErrorCode.Ok)
                        {
                            DC.tempVerification = "FAIL";
                            DC.ErrorLogFile(DC.ERRFILELOC,
                                $"Block {block} Write Failed after retries");
                            break;
                        }
                    }

                    // -------------------------------
                    // Write DSFID (AFTER DATA)
                    // -------------------------------
                    if (DC.tempVerification == "PASS")
                    {
                        if (DC.dAHolder[(int)DC.dAName.DataModelN] == "ISO28560")
                            DC.dsfid = 0x06;
                        else if (DC.dAHolder[(int)DC.dAName.DataModelN] == "Danish")
                            DC.dsfid = 0x3E;
                        else
                            DC.dsfid = 0x00;

                        int dsfidSts = th15693.writeDsfId(DC.dsfid);

                        if (dsfidSts != ErrorCode.Ok)
                        {
                            DC.tempVerification = "FAIL";
                            DC.ErrorLogFile(DC.ERRFILELOC, "DsfidFail");
                        }
                    }

                    // -------------------------------
                    // Security Writing (LAST)
                    // -------------------------------
                    if (DC.tempVerification == "PASS")
                    {
                        int secSts = DC.secTypeSel.securityWriting(cntNoOfTags);

                        if (secSts != 0)
                        {
                            DC.tempVerification = "FAIL";
                            DC.ErrorLogFile(DC.ERRFILELOC, "EasFail");
                        }
                    }

                    // -------------------------------
                    // VERIFY (CRITICAL)
                    // -------------------------------
                    if (DC.tempVerification == "PASS")
                    {
                        bool readSts = tagRead(cntNoOfTags);

                        if (!readSts)
                        {
                            DC.tempVerification = "FAIL";
                            DC.ErrorLogFile(DC.ERRFILELOC, "Write Verification Failed");
                        }
                    }

                    th.Dispose();
                }
                catch (Exception ex)
                {
                    DC.tempVerification = "FAIL";
                    DC.ErrorLogFile(DC.ERRFILELOC, "TagWrite Error : " + ex.ToString());
                    break;
                }
            }

            // -------------------------------
            // Recovery
            // -------------------------------
            if (DC.tempVerification != "PASS")
            {
                closeRFIDReader();
                DC.rfidfirsttime = false;
                DC.formTriggerTmr.Start();
            }

            return DC.tempVerification == "PASS";
        }


        public int writeAfi(int cntNoOfTags)
        {
            try
            {
                FEDM.TagItem tagItem = reader.hm().tagItem((uint)cntNoOfTags);

                if (tagItem == null)
                    return -1;

                ThBase th = reader.hm().createTagHandler(tagItem);

                if (th == null)
                    return -2;

                if (th is ThIso15693 th15693)
                {
                    byte afi = DC.afi;

                    int state = th15693.writeAFI(afi);

                    if (state != ErrorCode.Ok)
                    {
                        DC.errMsg += "ErrCodeFGG3 003: Write AFI Failed";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + " - " + reader.lastErrorStatusText());
                        th.Dispose();
                        return state;
                    }
                }
                else
                {
                    DC.errMsg += "ErrCodeFGG3 004: Tag is not ISO15693";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                    th.Dispose();
                    return -3;
                }

                th.Dispose();

                return 0;
            }
            catch (Exception ex)
            {
                DC.errMsg += "ErrCodeFGG3 005: Write AFI Exception";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return -4;
            }

        }
        public TagItem GetTagByUid(string sno)
        {
            sno = sno.Replace(" ", "").ToUpper();

            ulong count = reader.hm().itemCount();

            for (ulong i = 0; i < count; i++)
            {
                TagItem tag = reader.hm().tagItem(i);

                if (tag == null)
                    continue;

                string uid = tag.iddToHexString();

                if (uid == sno)
                    return tag;
            }

            return null;
        }

        public int writeAfi(string sno)
        {
            try
            {
                sno = sno.Replace(" ", "").ToUpper();

                TagItem tagItem = GetTagByUid(sno);

                if (tagItem == null)
                {
                    DC.errMsg += "Tag not found";
                    return -1;
                }

                ThBase th = reader.hm().createTagHandler(tagItem);

                if (th == null)
                    return -2;

                if (th is ThIso15693 th15693)
                {
                    byte afi = Convert.ToByte(DC.afi);

                    int state = th15693.writeAFI(afi);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "Write AFI Failed - " + reader.lastErrorStatusText());

                        th.Dispose();
                        return state;
                    }
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Not ISO15693 Tag");
                    th.Dispose();
                    return -3;
                }

                th.Dispose();
                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex);
                return -4;
            }

        }

        public int writeDsfid(int cntNoOfTags)
        {
            try
            {
                TagItem tagItem = reader.hm().tagItem((uint)cntNoOfTags);

                if (tagItem == null)
                    return -1;

                using (ThBase th = reader.hm().createTagHandler(tagItem))
                {
                    if (!(th is ThIso15693 th15693))
                        return -2;

                    byte dsfid = (byte)DC.dsfid;

                    int state = th15693.writeDsfId(dsfid);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Write DSFID Failed : " + reader.lastErrorStatusText());
                        return state;
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "writeDsfid Error : " + ex);
                return -3;
            }
        }
        public int writeDsfid(string sno)
        {
            try
            {
                sno = sno.Replace(" ", "").ToUpper();

                TagItem tagItem = GetTagByUid(sno);

                if (tagItem == null)
                {
                    DC.errMsg += "Tag not found";
                    return -1;
                }

                ThBase th = reader.hm().createTagHandler(tagItem);

                if (th == null)
                    return -2;

                if (th is ThIso15693 th15693)
                {
                    byte dsfid = Convert.ToByte(DC.dsfid);

                    int state = th15693.writeAFI(dsfid);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "Write DSFID Failed - " + reader.lastErrorStatusText());

                        th.Dispose();
                        return state;
                    }
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Not ISO15693 Tag");
                    th.Dispose();
                    return -3;
                }

                th.Dispose();
                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex);
                return -4;
            }
        }


        public int writeEas(int cntNoOfTags)
        {
            try
            {
                TagItem tagItem = reader.hm().tagItem((uint)cntNoOfTags);

                if (tagItem == null)
                    return -1;

                using (ThBase th = reader.hm().createTagHandler(tagItem))
                {
                    if (!(th is ThIso15693 th15693))
                        return -2;

                    byte eas = (byte)DC.eas;

                    int state = th15693.writeAFI(eas);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "Write EAS Failed : " + reader.lastErrorStatusText());
                        return state;
                    }
                }

                //reader.hm().inventory();

                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "writeEas Error : " + ex);
                return -3;
            }
        }
        public int writeEas(string sno)
        {
            try
            {
                sno = sno.Replace(" ", "").ToUpper();

                TagItem tagItem = GetTagByUid(sno);

                if (tagItem == null)
                {
                    DC.errMsg += "Tag not found";
                    return -1;
                }

                ThBase th = reader.hm().createTagHandler(tagItem);

                if (th == null)
                    return -2;

                if (th is ThIso15693 th15693)
                {
                    byte eas = Convert.ToByte(DC.eas);

                    int state = th15693.writeAFI(eas);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "Write Eas Failed - " + reader.lastErrorStatusText());

                        th.Dispose();
                        return state;
                    }
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Not ISO15693 Tag");
                    th.Dispose();
                    return -3;
                }

                th.Dispose();
                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex);
                return -4;
            }
        }

        public int writeReas(int cntNoOfTags)
        {
            try
            {
                TagItem tagItem = reader.hm().tagItem((uint)cntNoOfTags);

                if (tagItem == null)
                    return -1;

                using (ThBase th = reader.hm().createTagHandler(tagItem))
                {
                    if (!(th is ThIso15693 th15693))
                        return -2;

                    byte reas = (byte)DC.reas;

                    int state = th15693.writeAFI(reas);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "Write REAS Failed : " + reader.lastErrorStatusText());
                        return state;
                    }
                }

                //reader.hm().inventory(); 

                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "writeReas Error : " + ex);
                return -3;
            }
        }
        public int writeReas(string sno)
        {
            try
            {
                sno = sno.Replace(" ", "").ToUpper();

                TagItem tagItem = GetTagByUid(sno);

                if (tagItem == null)
                {
                    DC.errMsg += "Tag not found";
                    return -1;
                }

                ThBase th = reader.hm().createTagHandler(tagItem);

                if (th == null)
                    return -2;

                if (th is ThIso15693 th15693)
                {
                    byte reas = Convert.ToByte(DC.reas);

                    int state = th15693.writeAFI(reas);

                    if (state != ErrorCode.Ok)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC,
                            "Write Reas Failed - " + reader.lastErrorStatusText());

                        th.Dispose();
                        return state;
                    }
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Not ISO15693 Tag");
                    th.Dispose();
                    return -3;
                }

                th.Dispose();
                return 0;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex);
                return -4;
            }
        }



        public bool softwareSpecFunc()
        {
            DC.noOfTags = 0;
            DC.curSerialNumber = "";
            return false;
        }

        public int SetOutput(int relayNo, int onOff, int time)
        {
            return 0;
        }

        // CLOSE READER
        public void closeRFIDReader()
        {
            try
            {
                if (reader != null && reader.isConnected())
                    reader.disconnect();

                reader.Dispose();
            }
            catch { }
        }


        // READER DETAILS
        public string GetReaderDetails()
        {
            string readerInfo = null;

            for (int cnt = 0; cnt < 5; cnt++)
            {
                ReaderModule tempReader = null;

                try
                {
                    UsbManager.startDiscover(null);

                    int wait = 0;

                    while (UsbManager.readerCount() == 0 && wait < 50)
                    {
                        System.Threading.Thread.Sleep(100);
                        wait++;
                    }

                    if (UsbManager.readerCount() == 0)
                        continue;

                    UsbScanInfo usbScanInfo = UsbManager.popDiscover();

                    if (!usbScanInfo.isValid())
                        continue;

                    Connector conn = usbScanInfo.connector();

                    tempReader = new ReaderModule(RequestMode.UniDirectional);

                    int state = tempReader.connect(conn);

                    if (state != ErrorCode.Ok)
                        continue;

                    tempReader.readReaderInfo();

                    ReaderInfo info = tempReader.info();

                    if (info != null)
                    {
                        readerInfo = info.readerTypeToString();

                        if (!string.IsNullOrEmpty(readerInfo) && readerInfo.Length > 8)
                            readerInfo = readerInfo.Substring(0, 8);
                    }

                    break;
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "GetReaderDetails Discover Error : " + ex);
                }
                finally
                {
                    UsbManager.stopDiscover();

                    if (tempReader != null)
                    {
                        try
                        {
                            tempReader.disconnect();
                            tempReader.Dispose();
                        }
                        catch { }
                    }
                }
            }

            return readerInfo;
        }
        public int writeAfiNalsar(int cntNoOfTags) { return writeAfi(cntNoOfTags); }
        public int writeAfiNalsar(string sno) { return writeAfi(sno); }

        public int writeAfiUOK(int cntNoOfTags) { return writeAfi(cntNoOfTags); }
        public int writeAfiUOK(string sno) { return writeAfi(sno); }



    }
}
