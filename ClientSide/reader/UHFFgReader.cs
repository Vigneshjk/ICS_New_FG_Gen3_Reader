using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OBID;

namespace _2CQR
{
    public class UHFFgReader : InterReader
    {
        // Variable declared for doing reader operations
        public FedmIscReader reader;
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
                reader = new FedmIscReader();
                // Setting table size is mandatory. The table size depends on number of tags that can be read at a time(17496 Bytes)
                // Set as 128
                reader.SetTableSize(FedmIscReaderConst.ISO_TABLE, 128);
                DC.ErrorLogFile(DC.ERRFILELOC, "readerlog" + FedmIscReaderConst.ISO_TABLE.ToString());
                return true;
               

            }
            catch (Exception ex)
            {
                DC.errMsg = "EreFg2001";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                return false;
            }
        }

        // Open USB Connection
        public bool OpenUSBConnection()
        {
            bool sts = true;
            // If open reader is clicked or reader not connected
            if (reader.Connected == false)
            {
                try
                {
                    // Open connection to the USB Reader
                    reader.ConnectUSB(0);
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

        public int getNoOfTags()
        {
            int readerStatus;

            try
            {
                // Set Data in the DOITcontainer, to start the inventory host command
                reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x01);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x01.Req.MODE, (byte)0x00);
                // Reset the table so that it detects the tag and enters the details in it everytime
                reader.ResetTable(FedmIscReaderConst.ISO_TABLE);
                // RF Reset, to find the tags present
                reader.SendProtocol(0x69);
                // Send the Inventory command
                readerStatus = reader.SendProtocol(0xB0);
                // If no tags are present
                if (readerStatus != 0 && readerStatus != 0x94)
                {
                    // Continue till the tags are detected
                    return 0;
                }
                else
                {
                    return (reader.GetTableLength(FedmIscReaderConst.ISO_TABLE));
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2011:" + e.ToString());
                return 0;
            }
        }

        public virtual bool tagDetection()
        {
            int readerStatus;

            try
            {
                // Set Data in the DOITcontainer, to start the inventory host command
                reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x01);
               
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x01.Req.MODE, (byte)0x00);
               
                // reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x01.Req.Mode.ANT, true);
                // mode: use antenna 1 and 2
                //  reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x01.Req.ANTENNA_SELECTION, (byte)0x01);
                // Reset the table so that it detects the tag and enters the details in it everytime
                reader.ResetTable(FedmIscReaderConst.ISO_TABLE);
                
                // RF Reset, to find the tags present
                reader.SendProtocol(0x69);
               // Send the Inventory command
                readerStatus = reader.SendProtocol(0xB0);
                // If no tags are present
                if (readerStatus != 0 && readerStatus != 0x94)
                {
                    // Continue till the tags are detected
                    return softwareSpecFunc();
                }
                else
                {
                    // Check if more tags are in the field
                    while (reader.GetLastStatus() == 0x94)
                    {
                        // Send the inventory again
                        reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x01.Req.Mode.MORE, 0x01);
                        reader.SendProtocol(0xB0);
                    }
                    // Variable to hold UID. The array size depends on number of tags read
                    DC.serialNumber = new string[reader.GetTableLength(FedmIscReaderConst.ISO_TABLE)];
                    DC.noOfTags = reader.GetTableLength(FedmIscReaderConst.ISO_TABLE);

                    if (DC.noOfTags > int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]))
                    {
                        DC.noOfTags = int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]);
                    }
                }
                // Get the detected tags serial number 
                int j = 0;
                while (j < DC.noOfTags)
                {
                    reader.GetTableData(j, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, out DC.serialNumber[j]);
                    j++;
                }
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EreFg2006:" + e.ToString());
                DC.rfidfirsttime = false;
                DC.formTriggerTmr.Start();
                return false;
            }
        }


        public virtual bool tagRead(int cntNoOfTags)
        {
            // Array to hold a data block.(Size: 4 Bytes)
            byte[] dataBlock = new byte[2];
            // To hold the table index
            int tabidx = 0;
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
                // Get the detected tags serial number from Table and store in array
                //reader.GetTableData(cntNoOfTags, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, out DC.serialNumber[cntNoOfTags]);

                // Set the data required to send Read Multiple Blocks, UID, Cmd, Mode Reset, Addressed Mode, 10 DataBlocks
                // starting address 0x00
                // Get the detected tags serial number from Table and store in array

                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x23.Req.UID, DC.serialNumber[cntNoOfTags]);
                reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x23);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x23.Req.MODE, (byte)0x00);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x23.Req.Mode.ADR, (byte)0x01);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x23.Req.NormAddrMode.DBN, (byte)0x08);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x23.Req.NormAddrMode.DB_ADR, (int)0x00);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 3);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, 0);
                int cnter = 0;
                int sts1 = 1;
                for (cnter = 0; cnter < 7; cnter++)
                {
                    sts1 = reader.SendProtocol(0xB0);
                    if (sts1 == 0)
                    {
                        break;
                    }
                }
                // Send ReadMultipleBlocks-Protocol
                if (cnter == 7)
                {
                    DC.errMsg = "EreFg2007:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                    sts = false;
                }
                else
                {
                   //         System.Windows.Forms.MessageBox.Show("Entererd else");

                    // Find the table index for the particular UID to retrieve its data
                    tabidx = reader.FindTableIndex(cntNoOfTags, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
                    // If the table index found 
                    if (tabidx >= 0)
                    {
                        // Iterate for the number of Datablocks (9)
                        for (cntDataBlock = 1; cntDataBlock < 8; cntDataBlock++)
                        {
                            reader.GetTableData(tabidx, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_RxDB, cntDataBlock, out dataBlock);
                           /* string st = "";
                            for (int joll = 0; joll < dataBlock.Length; joll++)
                                st += dataBlock[joll] + " ";
                            System.Windows.Forms.MessageBox.Show(cntDataBlock +"St"+ st);
*/
                            // Get the data in the datablock and store in an array
                            for (cnt1 = 0; cnt1 < dataBlock.Length; cnt1++)
                            {
                                DC.tagReadData[cnt2++] = dataBlock[cnt1];
                                // Convert into ASCII character
                                DC.tagReadDataASCII[cnt2 - 1] = (char)DC.tagReadData[cnt2 - 1];
                            }
                            for (cnt1 = dataBlock.Length; cnt1 < 2; cnt1++)
                            {
                                DC.tagReadData[cnt2++] = 0;
                                // Convert into ASCII character
                                DC.tagReadDataASCII[cnt2 - 1] = (char)DC.tagReadData[cnt2 - 1];
                            }
                        }
                      /*  string s = "";
                        for(int jol = 0; jol < DC.tagReadData.Length; jol++)
                        {
                            s += DC.tagReadData[jol].ToString() + ",";
                        }
                        System.Windows.Forms.MessageBox.Show(s);*/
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

                    else
                    {
                        DC.errMsg = "EreFg2009:";
                        DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                        sts = false;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.errMsg = "EreFg2010:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }

            return sts;
        }
        // To check if the Tag can be written
        /*   public bool TagWriteCheck()
           {
               int i = 0;
               // Create a char and a byte array of size 21
               DC.tagWriteData = new char[21];
               DC.tagWriteDataByte = new byte[21];
               try
               {
                   DC.tagWriteData = null;
                   DC.tagWriteDataString = this.richTextBoxAccNo.Text;
                   DC.tagWriteData = this.richTextBoxAccNo.Text.ToCharArray();
                   if (DC.tagWriteData.Length > 21)
                   {
                       DC.errMsg = "E055: Please Enter only 20 digits";
                       DC.ICSErrorLogFile(DC.errMsg);
                       return false;
                   }
                   else
                   {
                       // Iterate the llop, to get the data to be written
                       for (i = 0; i < (DC.tagWriteData.Length); i++)
                       {
                           DC.tagWriteDataByte[i] = (byte)DC.tagWriteData[i];
                       }
                       // Only 20 digits 
                       for (i = (DC.tagWriteData.Length); i < 20; i++)
                       {
                           DC.tagWriteDataByte[i] = 0;
                       }
                       // return success
                       return true;
                   }
               }
               catch (Exception ex)
               {
                   DC.errMsg = "E056: Getting Tag Value Failed";
                   DC.ICSErrorLogFile(DC.errMsg + "-" + ex.ToString());
                   return false;
               }
           }
           */

        public virtual bool tagWrite()
        {
            // Initialize number of tags to 0
            int cntNoOfTags = 0;
            // For holding the data blocks
            byte[] dataBlock = new byte[2];
            // For getting the write status
            int writeSts = 0;
            // To hold the table index
            int tabidx = 0;
            // For counting purpose
            int cnt1, cntBlks, cnt2 = 0;
            DC.indexNo = 0;
            // Get the tag write status
            DC.tempVerification = "PASS";
            // Iterate the loop for the number of tags present
            for (cntNoOfTags = 0; ((cntNoOfTags < DC.noOfTags) && (DC.tempVerification == "PASS")); cntNoOfTags++)
            {
                DC.indexNo++;
                // Change it into required DataModel
                DC.datamodelTypeSel.DMWrite();
                // Make it to 0 to iterate the next loop with same data
                cnt2 = 0;
                // determine table index of the serial-number
                tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
                if (tabidx >= 0)
                {
                    // Write AFI as 7
                    int afiSts = writeAfi(cntNoOfTags);
                    if (afiSts == 0)
                    {
                        #region block
                        // Iterate for 9 blocks
                        for (cntBlks = 1; cntBlks < 8; cntBlks++)
                        {
                            try
                            {
                                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.UID, DC.serialNumber[cntNoOfTags]);
                                reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x24);
                                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.MODE, (byte)0x00);
                                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.Mode.ADR, (byte)0x01);
                                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DBN, (byte)0x01);
                                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DB_ADR, cntBlks);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 3);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                                reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, cntBlks);
                                // To get the table item
                                FedmTableItem item;
                                item = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
                                // Set the block size as 4
                                item.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);
                                // Put block size data in the dataBlock buffer
                                for (cnt1 = 0; cnt1 < 2; cnt1++)
                                {
                                    try
                                    { dataBlock[cnt1] = (byte)DC.mainTagWriteData[cnt2++]; }
                                    catch
                                    { dataBlock[cnt1] = 0; }
                                }

                                // Set the data in the transfer buffer  
                                item.SetData(FedmIscReaderConst.DATA_TxDB, cntBlks, dataBlock);
                                // Set the table item
                                writeSts = reader.SetTableItem(tabidx, item);
                            }
                            catch (Exception ex)
                            {
                                DC.tempVerification = "FAIL";
                                DC.ErrorLogFile(DC.ERRFILELOC, "Fail1" + ex.ToString());
                                //  MessageBox.Show("item");
                                break;
                            }

                            //Send WriteMultipleBlocks-Protocol
                            try
                            {

                                for (int i = 0; i < 10; i++)
                                {
                                    writeSts = reader.SendProtocol(0xB0);
                                    if (writeSts == 0)
                                        break;
                                    //         System.Windows.Forms.MessageBox.Show("Entered 2");

                                }
                                // If failure
                                if ((writeSts == 0x03) || (writeSts == 0x95))
                                {
                                    // Set the status as fail and break from the loop
                                    DC.tempVerification = "FAIL";
                                    DC.ErrorLogFile(DC.ERRFILELOC, "Fail2" + writeSts.ToString());

                                    //  MessageBox.Show("iso");
                                    break;
                                }
                            }
                            // If exception occurs
                            catch (Exception ex)
                            {
                                //MessageBox.Show(this, ex.ToString(), "Error");
                                // Set the status as fail and break from the loop
                                DC.tempVerification = "FAIL";
                                DC.ErrorLogFile(DC.ERRFILELOC, "Fail3" + ex.ToString());
                                //   MessageBox.Show("send");
                                break;
                            }
                        }// Close the datablocks loop
                        #endregion
                    }
                    else
                    {
                        DC.tempVerification = "FAIL";
                    }
                }// afi break
                 /*else
                 {
                     DC.tempVerification = "FAIL";
                     DC.ICSErrorLogFile("AFIFail");
                     //  MessageBox.Show("afi"+afiSts);
                     break;
                 }*/
            }

            return (DC.tempVerification == "PASS" ? true : false);

        }

        public virtual int writeAfi(int cntNoOfTags)
        {
            int writeSts = 1;
            // determine table index of the serial-number
            int tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
            if (tabidx >= 0)
            {
                try
                {
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.UID, DC.serialNumber[cntNoOfTags]);
                    reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x24);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.MODE, (byte)0x00);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.Mode.ADR, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DBN, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DB_ADR, 0x00);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 3);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, 0x00);
                    // To get the table item
                    FedmTableItem item;
                    item = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
                    // Set the block size as 4
                    item.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);
                    byte[] datablock = new byte[] { (byte)DC.afi, 0 };
                    // Set the data in the transfer buffer  
                    item.SetData(FedmIscReaderConst.DATA_TxDB, 0x00, datablock);
                    // Set the table item
                    reader.SetTableItem(tabidx, item);
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "SecFail" + ex.ToString());
                    return 1;
                }
                try
                {

                    for (int i = 0; i < 10; i++)
                    {
                        if ((writeSts = reader.SendProtocol(0xB0)) == 0)
                            break;
                    }
                    // If failure
                 /*   if ((writeSts == 0x03) || (writeSts == 0x95))
                    {
                        // Set the status as fail and break from the loop
                        DC.ErrorLogFile(DC.ERRFILELOC, "SecFail2" + writeSts.ToString());
                        return writeSts;
                    }*/
                }
                // If exception occurs
                catch (Exception ex)
                {
                    // Set the status as fail and break from the loop
                    DC.ErrorLogFile(DC.ERRFILELOC, "Fail3" + ex.ToString());
                    return 1;
                }
            }
            return writeSts;
        }

        public virtual int writeAfi(string sno)
        {
            int writeSts = 1;
            // determine table index of the serial-number
            int tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, sno);
            if (tabidx >= 0)
            {
                try
                {
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.UID, sno);
                    reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x24);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.MODE, (byte)0x00);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.Mode.ADR, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DBN, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DB_ADR, 0x00);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 3);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, 0);
                    // To get the table item
                    FedmTableItem item;
                    item = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
                    // Set the block size as 4
                    item.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);

                    // Set the data in the transfer buffer  
                    item.SetData(FedmIscReaderConst.DATA_TxDB, 0, new byte[] { (byte)DC.afi, 0 });
                    // Set the table item
                    reader.SetTableItem(tabidx, item);
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "SecFail" + ex.ToString());
                    return 1;
                }
                try
                {

                    for (int i = 0; i < 10; i++)
                    {
                        if ((writeSts = reader.SendProtocol(0xB0)) == 0)
                            break;
                    }
                    // If failure
                    if ((writeSts == 0x03) || (writeSts == 0x95))
                    {
                        // Set the status as fail and break from the loop
                        DC.ErrorLogFile(DC.ERRFILELOC, "SecFail2string" + writeSts.ToString());
                        return writeSts;
                    }
                }
                // If exception occurs
                catch (Exception ex)
                {
                    // Set the status as fail and break from the loop
                    DC.ErrorLogFile(DC.ERRFILELOC, "Fail3" + ex.ToString());
                    return 1;
                }
            }
            return writeSts;
        }

        public int writeDsfid(int cntNoOfTags)
        {
            // To hold the table id
            int tabidx = 0;
            // To hold the return sts
            int sts = 1;
            reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x27.Req.UID, DC.serialNumber[cntNoOfTags]);
            // determine table index of the serial-number

            tabidx = reader.FindTableIndex(cntNoOfTags, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
            if (tabidx >= 0)
            {
                reader.SetTableData(tabidx, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_DSFID, DC.dsfid);
                reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x29);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x29.Req.MODE, (byte)0x00);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x29.Req.Mode.ADR, (byte)0x01);
                try
                {
                    sts = reader.SendProtocol(0xB0); // Communication with reader/transponder
                }
                catch
                {
                    sts = 0x95;
                }
            }
            return sts;
        }

        public int writeDsfid(string sno)
        {
            // To hold the table id
            int tabidx = 0;
            // To hold the return sts
            int sts = 1;
            reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x27.Req.UID, sno);
            // determine table index of the serial-number

            tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR,sno);
            if (tabidx >= 0)
            {
                reader.SetTableData(tabidx, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_DSFID, DC.dsfid);
                reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x29);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x29.Req.MODE, (byte)0x00);
                reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x29.Req.Mode.ADR, (byte)0x01);
                try
                {
                    sts = reader.SendProtocol(0xB0); // Communication with reader/transponder
                }
                catch
                {
                    sts = 0x95;
                }
            }
            return sts;
        }

        public int writeEas(int cntNoOfTags)
        {

            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_CMD, (byte)DC.eas); // Set EAS
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MFR, (byte)0x04);//Manufacturer (MFR) is Philips
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MODE, (byte)0X01);// addressed mode
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_REQ_UID, DC.serialNumber[cntNoOfTags]);
            try
            {
                return (reader.SendProtocol(0xB1));
            }
            catch
            {
                return 0x95;
            }
        }

        public int writeEas(string sno)
        {

            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_CMD, (byte)DC.eas); // Set EAS
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MFR, (byte)0x04);//Manufacturer (MFR) is Philips
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MODE, (byte)0X01);// addressed mode
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_REQ_UID,sno);
            try
            {
                return (reader.SendProtocol(0xB1));
            }
            catch
            {
                return 0x95;
            }
        }

        public int writeReas(int cntNoOfTags)
        {
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_CMD, (byte)DC.reas); // Set EAS
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MFR, (byte)0x04);//Manufacturer (MFR) is Philips
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MODE, (byte)0X01);// addressed mode
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_REQ_UID, DC.serialNumber[cntNoOfTags]);
            try
            {
                return (reader.SendProtocol(0xB1));
            }
            catch
            {
                return 0x95;
            }
        }
        public int writeReas(string sno)
        {
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_CMD, (byte)DC.reas); // Set EAS
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MFR, (byte)0x04);//Manufacturer (MFR) is Philips
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_MODE, (byte)0X01);// addressed mode
            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B1_REQ_UID, sno);
            try
            {
                return (reader.SendProtocol(0xB1));
            }
            catch
            {
                return 0x95;
            }
        }

        public int writeAfiNalsar(int cntNoOfTags)
        {
            return 0;
        }

        public int writeAfiNalsar(string sno)
        {
            return 0;
        }

        public virtual bool softwareSpecFunc()
        {
          //  if (firstCount < 0)
          //  {
                DC.noOfTags = 0;
          //  }
           // else
          //  {
             //   firstCount--;
           // }
            return false;

        }

        public int SetOutput(int relayNo, int onOff, int time)
        {
            return 0;
        }

        //public string GetReaderDetails()
        //{                     
        //    int cnt = 0;
        //    string SInfo = null;
        //    NewInstanceReader();
        //    // Setting table size is mandatory. The table size depends on number of tags that can be read at a time(17496 Bytes)
        //    // Set as 128
        //    reader.SetTableSize(FedmIscReaderConst.ISO_TABLE, 128);
        //    for (cnt = 0; cnt < 5; cnt++)
        //    {
        //        try
        //        {
        //            string temp = System.IO.File.ReadAllText("C:\\2CQR\\ICS\\IP.txt");
        //            // Open connection to the USB Reader
        //            if (temp.Substring(0, 3) == "USB")
        //                reader.ConnectUSB(0);
        //            else
        //                reader.ConnectTCP(temp.Substring(3).Split(';')[0], 10001);
        //            reader.SetData(OBID.ReaderCommand._0x66.Req.MODE, (uint)1); // identical with [0x65]
        //            //reader.SetData(ReaderCommand._0x66.Req.MODE, (uint)1); // LRU1000: AC-Controller
        //            reader.SendProtocol(0x66);
        //            reader.GetData(OBID.ReaderCommand._0x66.Rsp.READER_INFO, out SInfo);
        //            reader.DisConnect();
        //            SInfo = SInfo.Substring(0, 8);
        //            break;
        //        }
        //        catch
        //        {

        //        }
        //    }
        //    return SInfo;
        //}


        public string GetReaderDetails()
        {
            int cnt = 0;
            string SInfo = null;

            try
            {
                NewInstanceReader();

                // Setting table size is mandatory. The table size depends on the number of tags that can be read at a time (17496 Bytes)
                reader.SetTableSize(FedmIscReaderConst.ISO_TABLE, 128);
                DC.ErrorLogFile(DC.ERRFILELOC, "Reader:" );

                for (cnt = 0; cnt < 5; cnt++)
                {
                    try
                    {
                        string temp = System.IO.File.ReadAllText("C:\\2CQR\\ICS\\IP.txt");

                        // Open connection to the USB Reader
                        if (temp.Substring(0, 3) == "USB")
                            reader.ConnectUSB(0);

                        else
                            reader.ConnectTCP(temp.Substring(3).Split(';')[0], 10001);

                        try
                        {
                            reader.SetData(OBID.ReaderCommand._0x66.Req.MODE, (uint)1); // identical with [0x65]
                            reader.SendProtocol(0x66);
                            reader.GetData(OBID.ReaderCommand._0x66.Rsp.READER_INFO, out SInfo);

                            if (SInfo != null)
                            {
                                SInfo = SInfo.Substring(0, 8);
                                DC.ErrorLogFile(DC.ERRFILELOC, "SInfo:" + SInfo);
                            }
                            DC.ErrorLogFile(DC.ERRFILELOC, "SInfoO:" + SInfo);
                        }
                        catch (Exception ex)
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "GetReaderDetails: " + ex.ToString());
                        }
                        finally
                        {
                            reader.DisConnect();
                        }

                        if (!string.IsNullOrEmpty(SInfo))
                        {
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "GetReaderDetails1: " + ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Unexpected error: " + ex.ToString());
            }

            return SInfo;
        }


        public void closeRFIDReader()
        {
            // If reader connected
            if (reader.Connected)
                // Disconnect USB Connection
                reader.DisConnect();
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
