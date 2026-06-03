using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZigZagee.Readers;

namespace _2CQR
{
    public class ZgReader : InterReader
    {
        HFReader reader;
        // Initialize RFID Interface
        public bool initRfidReader()
        {
            bool sts = true;
            // Create a new instance of the reader
            sts = NewInstanceReader();
            // Open USB Connection if init succeeded
            sts = (sts == true) ? OpenUSBConnection() : false;
            // return status
            return sts;
        }

        // For declaring Reader
        public bool NewInstanceReader()
        {
            try
            {
                // Create new instance of FedmIscReader
                reader = new HFReader();
                return true;
            }
            catch (Exception ex)
            {
                DC.errMsg = "EreZg2001";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return false;
            }
        }

        public bool OpenUSBConnection()
        {
            bool sts = true;
            // If open reader is clicked or reader not connected
            if (reader.IsConnected() == false)
            {
                try
                {
                    int temp = 1;
                    try { temp = int.Parse(DC.dAHolder[(int)DC.dAName.ComPortNo]); }
                    catch(Exception e) { temp = 1; DC.ErrorLogFile(DC.ERRFILELOC, "cOMpORT not proper" + DC.dAHolder[(int)DC.dAName.ComPortNo] + e.ToString()); }
                    // Open connection to the USB Reader with readerid, comport no and BaudRate
                    reader.Connect(0, temp, 115200);
                }
                // Catch if any exception
                catch (Exception ex)
                {
                    // Do the error handling
                    DC.errMsg = "EreFg2002:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
            }
            return sts;
        }

        public bool tagDetection()
        {
            try
            {
                byte[] serial = new byte[80];
                byte[] dsfid = new byte[10];
                for(int i = 0; i < 10; i++)
                {
                    dsfid[i] = 0;
                }
                for(int i = 0; i < 80; i++)
                {
                    serial[i] = 0;
                }
                byte[] mask = new byte[10];
                // Get Inventory
                reader.GetInventory(false, 0, 3, 0, mask, ref DC.noOfTags, serial, dsfid);
                if (DC.noOfTags <= 0)
                {
                    // Continue till the tags are detected
                    return softwareSpecFunc();
                }
                else
                {
                    // If tags present, get the serial number
                    if (DC.noOfTags > int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]))
                    {
                        DC.noOfTags = int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]);
                    }
                   DC.serialNumber = new string[DC.noOfTags];
                    int i = 0;
                    for (int index = 0; index < DC.noOfTags; ++index)
                    {
                        byte[] data = new byte[8];
                        for (int j = 0; j < 8; j++)
                        {
                            data[j] = serial[i++];
                        }
                        DC.serialNumber[index] = Util.ByteArrayToStringUID(data);
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2006:" + e.ToString());
                return false;
            }
        }

        public bool softwareSpecFunc()
        {
            DC.noOfTags = 0;
            return false;
        }

        public bool tagRead(int cntNoOfTags)
        {
            // To count the number of bytes
            int cntDataBlock, cnt1;
            bool sts = true;
            // Create an array of bytes of size 50
            DC.tagReadData = new byte[50];
            // Create an array of char of size 50
            DC.tagReadDataASCII = new char[50];

            int cnt2 = 0;
            try
            {
                int cnter = 0;
                byte[] dataBlock = new byte[36];
                byte[] secStatus = new byte[9];
                int errCode = 0;
                byte[] uid = Util.StringToByteArray(DC.serialNumber[cntNoOfTags]);

                // Iterate for the number of Datablocks (9)
                //   for (cntDataBlock = 0; cntDataBlock < 9; cntDataBlock++)
                // {
                for (cnter = 0; cnter < 7; cnter++)
                {
                    //       if(reader.IsConnected())
                    reader.ReadMultipleBlock(3, 0, 9, true, uid, dataBlock, secStatus, ref errCode);
                    //reader.ReadSingleBlock(2, (byte)cntDataBlock, true, uid, dataBlock, ref secStatus, ref errCode);
                    //System.Threading.Thread.Sleep(100);
                    if (errCode == 0)
                        break;
                }
                // Send ReadMultipleBlocks-Protocol
                if (cnter == 7)
                {
                    DC.errMsg = "EreZg2007:";
                    DC.ErrorLogFile(DC.ERRFILELOC, reader.GetErrorInfo(errCode));
                    sts = false;
                    //  break;
                }
                /* for (cnt1 = 3; cnt1 >= 0; cnt1--)
                 {
                     DC.tagReadData[cnt2++] = dataBlock[cnt1];
                     // Convert into ASCII character
                     DC.tagReadDataASCII[cnt2 - 1] = (char)DC.tagReadData[cnt2 - 1];
                 }*/

                // }
                if (cnter != 7)
                {
                    for (cntDataBlock = 0; cntDataBlock < 9; cntDataBlock++)
                    {
                        for (cnt1 = 4 * cntDataBlock + 3; cnt1 >= 4 * cntDataBlock; cnt1--)
                        {
                            DC.tagReadData[cnt2++] = dataBlock[cnt1];
                            // Convert into ASCII character
                            DC.tagReadDataASCII[cnt2 - 1] = (char)DC.tagReadData[cnt2 - 1];
                        }
                    }
                    // Change in Required Format
                    DC.datamodelTypeSel.DMRead();
                    if ((DC.blankIndicator == 0) || (DC.checkSumVerify == false))
                    {
                        DC.errMsg = "EreFg2008:";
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
                    }
                }
            }
            catch (Exception ex)
            {
                DC.errMsg = "EreZg2010:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }

            return sts;
            //  DC.ItemId = "0000001";
            //  return true;
        }

        public int writeAfi(int cntNoOfTags)
        {
            // To hold the return sts
             int sts = 1;
             try
             {
                 // determine table index of the serial-number
                 reader.WriteAFI(3, DC.afi, true, Util.StringToByteArray(DC.serialNumber[cntNoOfTags]), ref sts);
                 if (sts > 0)
                     sts = 0;
             }
             catch (Exception e)
             {
                 DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
             }
             return sts;
        }

        public int writeAfi(string sno)
        {
            // To hold the return sts
            int sts = 1;
            try
            {
                // determine table index of the serial-number
                reader.WriteAFI(3, DC.afi, true, Util.StringToByteArray(sno), ref sts);
                if (sts > 0)
                    sts = 0;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
            }
            return sts;
        }

        int InterReader.writeAfiUOK(int cntNoOfTags)
        {
            throw new NotImplementedException();
        }

        int InterReader.writeAfiUOK(string sno)
        {
            throw new NotImplementedException();
        }

        public int writeAfiNalsar(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiNalsar(string sno)
        {
            return 0;
        }

        public bool tagWrite()
        {
            return true;
        }

        public int writeDsfid(int cntNoOfTags)
        {
            return 0;
        }

        public int writeDsfid(string sno)
        {
            return 0;
        }

        public void closeRFIDReader()
        {
            try
            {
                if(reader.IsConnected())
                reader.Disconnect(0);
            }
            catch(Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, e.ToString());
            }
        }

        public int writeEas(int cntNoOfTags)
        {
            return 0;
        }
        public int writeEas(string sno)
        {
            return 0;
        }
        public int writeReas(int cntNoOfTags)
        {
            return 0;
        }
        public int writeReas(string cntNoOfTags)
        {
            return 0;
        }
        public int SetOutput(int relayNo, int onOff, int time)
        {
            return 0;
        }
        public int getNoOfTags()
        {
            return 1;
        }

        public string GetReaderDetails()
        {
            return "1432567";
        }
        public int writeAfiUOK(int cntNoOfTags)
        {
            throw new NotImplementedException();
        }

        public int writeAfiUOK(string sno)
        {
            throw new NotImplementedException();
        }
    }
}
