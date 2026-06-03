using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using OBID;

namespace _2CQR
{
    public class UHFFgEC : UHFFgReader,InterReader
    {

        public override bool tagDetection()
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
              //  Thread.Sleep(1000);
                // Send the Inventory command
                readerStatus = reader.SendProtocol(0xB0);
                DC.ErrorLogFile(DC.ERRFILELOC, "readerstatusTD:" + readerStatus);

                // If no tags are present
                if (readerStatus != 0 && readerStatus != 0x94)
                {
                    // Continue till the tags are detected
                    return softwareSpecFunc();
                }
                else
                {                    
                   // firstCount = 30000;
                    DC.ErrorLogFile(DC.ERRFILELOC, "Tag detected: " + DC.noOfTags);
                    // Check if more tags are in the field
                    while (reader.GetLastStatus() == 0x94)
                    {
                        // Send the inventory again
                        reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x01.Req.Mode.MORE, 0x01);
                        reader.SendProtocol(0xB0);
                   }
                    // Variable to hold UID. The array size depends on number of tags read
                    DC.serialNumber = new string[reader.GetTableLength(FedmIscReaderConst.ISO_TABLE)];
                    //DC.ErrorLogFile(DC.ERRFILELOC, "DC.serialNumber:" + DC.serialNumber.ToString());
                    DC.noOfTags = reader.GetTableLength(FedmIscReaderConst.ISO_TABLE);
                    //  DC.ErrorLogFile(DC.ERRFILELOC, "DC.noOfTags:" + DC.noOfTags);
                    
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
                  //  DC.ErrorLogFile(DC.ERRFILELOC, "DC.noOfTagsInWhile:" + DC.noOfTags + ": " + j);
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

        public override bool softwareSpecFunc()
        {
            //if (firstCount < 0)
            //{
                DC.noOfTags = 0;
             //   DC.ErrorLogFile(DC.ERRFILELOC, "DC.noOfTags made 0:" + DC.noOfTags);
            //}
            //else
            //{
            //    firstCount--;
            //}
            return false;

        }


        public override bool tagRead(int cntNoOfTags)
        {

            // Array to hold a data block.(Size: 4 Bytes)
            byte[] dataBlock = new byte[2];
            bool sts = true;
            // Create an array of bytes of size 50
            DC.tagReadData = new byte[50];
            // Create an array of char of size 50
            DC.tagReadDataASCII = new char[50];

            try
            {
                //DC.ErrorLogFile(DC.ERRFILELOC, "sno:" + DC.serialNumber[cntNoOfTags]);
                DC.tagReadData = Util.StringToByteArray(DC.serialNumber[cntNoOfTags]);
                for (int i = 0; i < DC.tagReadData.Length; i++)
                {
                    DC.tagReadDataASCII[i] = (char)DC.tagReadData[i];
                }
                DC.datamodelTypeSel.DMRead();
                DC.checkSumVerify = true;
                if ((DC.blankIndicator == 0) || (DC.checkSumVerify == false))
                {
                    DC.errMsg = "EreFg2008:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                    sts = false;
                }
                else
                {
                    // Store the Item Id for sending to another app
                    //string[] temp = (new string(DC.mainTagReadDataASCII)).Split('\0');
                    string plainData = new string(DC.mainTagReadDataASCII).Replace("\0", string.Empty);

                    DC.ItemId = plainData;
                    DC.ItemPiecePos[cntNoOfTags] = DC.indiviItemPiecePos;
                    DC.ItemNoOfPieces[cntNoOfTags] = DC.indivItemNoOfPieces;

                    //string[] temp = (new string(DC.mainTagReadDataASCII)).Split('\0');
                    //DC.ItemId = temp[0];
                    //DC.ItemPiecePos[cntNoOfTags] = DC.indiviItemPiecePos;
                    //DC.ItemNoOfPieces[cntNoOfTags] = DC.indivItemNoOfPieces;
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

        public override int writeAfi(int cntNoOfTags)
        {
            int writeSts = 1;
            // determine table index of the serial-number
            int tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
            DC.ErrorLogFile(DC.ERRFILELOC, "Entered tabidx" + tabidx + DC.serialNumber[cntNoOfTags]);

            if (tabidx >= 0)
            {
                try
                {
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.UID, DC.serialNumber[cntNoOfTags]);
                    reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x24);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.MODE, (byte)0x00);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.Mode.ADR, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DBN, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DB_ADR, 0x02);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 1);
                    /*cippet reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 3);
                    */
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, 0x00);
                    // To get the table item
                    FedmTableItem item;
                    item = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
                    // Set the block size as 4
                    item.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);
                    byte[] datablock = new byte[] { (byte)DC.afi, 0 };
                    // Set the data in the transfer buffer  
                    item.SetData(FedmIscReaderConst.DATA_TxDB_EPC_BANK, 0x02, datablock);
                    // Set the table item
                    reader.SetTableItem(tabidx, item);
                    DC.ErrorLogFile(DC.ERRFILELOC, "Entered settableitem" + tabidx + ":" + DC.afi + ";");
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
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "Entered written" + writeSts);
                            break;
                        }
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
            DC.ErrorLogFile(DC.ERRFILELOC, "returnsts" + writeSts);
            return writeSts;
        }

        private FedmTableItem itemwrite;
       // private int firstCount =0;

        public override bool tagWrite()
        {
            int cntNoOfTags = 0;
            byte[] dataBlock = new byte[2];
            DC.mainTagWriteData = new byte[12];
            int dbn = 8;
            byte bTagType;
            long datalocation = FedmIscReaderConst.DATA_TxDB_EPC_BANK;
            int writeSts = 0;
            int tabidx = 0;
            int cnt1, cnt2 = 0;
            int cntBlks = 2;
            int i = 0;
            DC.indexNo = 0;
            DC.tempVerification = "PASS";
            for (cntNoOfTags = 0; cntNoOfTags < DC.noOfTags && DC.tempVerification == "PASS"; cntNoOfTags++)
            {
                DC.indexNo++;
                DC.datamodelTypeSel.DMWrite();
                cnt2 = 0;

                tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
                if (tabidx < 0)
                {
                    DC.tempVerification = "FAIL";
                    DC.ErrorLogFile(DC.ERRFILELOC, "Table Index not found for tag");
                    break;
                }

                //int afiSts = writeAfi(cntNoOfTags);
                //if (afiSts != 0)
                //{
                //    DC.tempVerification = "FAIL";
                //    break;
                //}

                try
                {
                    // get Tag Type
                    reader.GetTableData(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_TRTYPE, out bTagType);
                    try
                    {
                        reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID, DC.serialNumber[cntNoOfTags]); // prepare for 0xB0 command
                        if (bTagType == FedmIscReaderConst.TR_TYPE_ISO14443A ||
                        bTagType == FedmIscReaderConst.TR_TYPE_ISO14443B)
                        {
                            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B2_REQ_UID, DC.serialNumber[cntNoOfTags]); // prepare for 0xB2 command
                        }
                    }
                    catch (System.Exception ex)
                    {
                    }
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_CMD, 0x24); // write multiple blocks
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DBN, dbn);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR, cntBlks);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE, 0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID, DC.serialNumber[cntNoOfTags]);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);

                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 1);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, cntBlks);

                    //if uhfTransponder is found 

                    itemwrite = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
                    itemwrite.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);


                    for (i = cntBlks; i <= cntBlks + (dbn - 1); i++)
                    {
                        for (cnt1 = 0; cnt1 < 2; cnt1++)
                        {
                            dataBlock[cnt1] = (byte)(cnt2 < DC.mainTagWriteData.Length ? DC.mainTagWriteData[cnt2++] : 0);
                        }
                        itemwrite.SetData(datalocation, i, dataBlock);
                        //if (writeSts != 0) throw new Exception("SetTableItem failed with status " + writeSts)
                    }
                    writeSts = reader.SetTableItem(tabidx, itemwrite);
                    for (int ij = 0; ij < 10; ij++)
                    {

                        try
                        {
                            writeSts = reader.SendProtocol(0xB0);
                            if (writeSts == 0) break;
                        }
                        catch (Exception ex)
                        { string ex1 = ex.ToString(); }
                    }

                    //if (writeSts == 0x03 || writeSts == 0x95)
                    //{
                    //    DC.tempVerification = "FAIL";
                    //    DC.ErrorLogFile(DC.ERRFILELOC, "Write failed with status " + writeSts);
                    //    break;
                    //}
                }
                catch (Exception ex)
                {
                    DC.tempVerification = "FAIL";
                    DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex.ToString());
                    break;
                }
            }

            return DC.tempVerification == "PASS";
        }


        //public override bool tagWrite()
        //{
        //    int cntNoOfTags = 0;
        //    byte[] dataBlock = new byte[2];
        //    DC.mainTagWriteData = new byte[12];
        //    int dbn = 8;
        //    byte bTagType;
        //    long datalocation = FedmIscReaderConst.DATA_TxDB_EPC_BANK;
        //    int writeSts = 0;
        //    int tabidx = 0;
        //    int cnt1, cnt2 = 0;
        //    int cntBlks = 2;
        //    int i = 0;
        //    DC.indexNo = 0;
        //    DC.tempVerification = "PASS";
        //    for (cntNoOfTags = 0; cntNoOfTags < DC.noOfTags && DC.tempVerification == "PASS"; cntNoOfTags++)
        //    {
        //        DC.indexNo++;
        //        DC.datamodelTypeSel.DMWrite();
        //        cnt2 = 0;

        //        tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, DC.serialNumber[cntNoOfTags]);
        //        if (tabidx < 0)
        //        {
        //            DC.tempVerification = "FAIL";
        //            DC.ErrorLogFile(DC.ERRFILELOC, "Table Index not found for tag");
        //            break;
        //        }

        //        //int afiSts = writeAfi(cntNoOfTags);
        //        //if (afiSts != 0)
        //        //{
        //        //    DC.tempVerification = "FAIL";
        //        //    break;
        //        //}

        //        try
        //        {
        //            // get Tag Type

        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID, DC.serialNumber[cntNoOfTags]); // prepare for 0xB0 command                                          
        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_CMD, 0x24); // write multiple blocks
        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DBN, (byte)0x01);
        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR, 0x02);
        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE, 0);
        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID, DC.serialNumber[cntNoOfTags]);
        //            reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);

        //            writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
        //            writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
        //            writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
        //            // writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
        //            writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 1);
        //            writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
        //            writeSts = reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, 0x02);


        //            //if uhfTransponder is found 

        //            itemwrite = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
        //            itemwrite.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);


        //            for (i = cntBlks; i <= cntBlks + (dbn - 1); i++)
        //            {
        //                for (cnt1 = 0; cnt1 < 2; cnt1++)
        //                {
        //                    dataBlock[cnt1] = (byte)(cnt2 < DC.mainTagWriteData.Length ? DC.mainTagWriteData[cnt2++] : 0);
        //                }
        //                itemwrite.SetData(datalocation, i, dataBlock);
        //                //if (writeSts != 0) throw new Exception("SetTableItem failed with status " + writeSts)
        //            }
        //            writeSts = reader.SetTableItem(tabidx, itemwrite);
        //            for (int ij = 0; ij < 10; ij++)
        //            {

        //                try
        //                {
        //                    writeSts = reader.SendProtocol(0xB0);
        //                    if (writeSts == 0) break;
        //                }
        //                catch (Exception ex)
        //                { string ex1 = ex.ToString(); }
        //            }
        //           //if failure
        //           /* if (writeSts == 0x03 || writeSts == 0x95)
        //            {
        //                DC.tempVerification = "FAIL";
        //                DC.ErrorLogFile(DC.ERRFILELOC, "Write failed with status " + writeSts);
        //                break;
        //            }*/
        //        }
        //        catch (Exception ex)
        //        {
        //            DC.tempVerification = "FAIL";
        //            DC.ErrorLogFile(DC.ERRFILELOC, "Exception: " + ex.ToString());
        //            break;
        //        }
        //    }
        //    return DC.tempVerification == "PASS";
        //}


        public override int writeAfi(string sno)
        {
            int writeSts = 1;
            // determine table index of the serial-number
            int tabidx = reader.FindTableIndex(0, FedmIscReaderConst.ISO_TABLE, FedmIscReaderConst.DATA_SNR, sno);
            DC.ErrorLogFile(DC.ERRFILELOC, "Entered tabidx" + tabidx + sno);

            if (tabidx >= 0)
            {
                try
                {
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.UID, sno);
                    reader.SetData(OBID.ReaderCommand._0xB0.SUB_COMMAND, (byte)0x24);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.MODE, (byte)0x00);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.Mode.ADR, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DBN, (byte)0x01);
                    reader.SetData(OBID.ReaderCommand._0xB0.SubCmd._0x24.Req.NormAddrMode.DB_ADR, 0x02);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_SIZE, 2);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_UID_LF, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_MODE_EXT_ADR, true);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_UID_LEN, 12);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 1);
                    /*cippet reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_BANK_BANK_NR, 3);
                    */
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_ACCESS_PW_LENGTH, (byte)0);
                    reader.SetData(FedmIscReaderID.FEDM_ISC_TMP_B0_REQ_DB_ADR_EXT, 0x00);
                    // To get the table item
                    FedmTableItem item;
                    item = reader.GetTableItem(tabidx, FedmIscReaderConst.ISO_TABLE);
                    // Set the block size as 4
                    item.SetData(FedmIscReaderConst.DATA_BLOCK_SIZE, 2);
                    byte[] datablock = new byte[] { (byte)DC.afi, 0 };
                    // Set the data in the transfer buffer  
                    item.SetData(FedmIscReaderConst.DATA_TxDB_EPC_BANK, 0x02, datablock);
                    // Set the table item
                    reader.SetTableItem(tabidx, item);
                    DC.ErrorLogFile(DC.ERRFILELOC, "Entered settableitem" + tabidx + ":" + DC.afi + ";");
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
                        {
                            DC.ErrorLogFile(DC.ERRFILELOC, "Entered written" + writeSts);
                            break;
                        }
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
            DC.ErrorLogFile(DC.ERRFILELOC, "returnsts" + writeSts);
            return writeSts;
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
