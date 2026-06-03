using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace _2CQR
{
    public class ReaderL1
    {
        public bool searchPrevSerialNumber(string sno)
        {
            if(DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "UHFFeig1")
            {
                sno = sno.Remove(0, 4);
            }
            bool sts = false;
            if (sno != null)
            {
                for (int i = 0; i < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]); i++)
                {
                    if (DC.prevSerialNumber[i] == sno)
                    {
                        sts = false;
                        break;
                    }
                    else if(DC.snoCnt < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]))
                    sts = true;
                }
                return sts;
            }
            else
            {
                return false;
            }
        }

        public bool getSelfServicePatronNo()
        {
            if (DC.readerTypeSel.tagDetection() == true)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "detect:True ");

                int j = 0;
                while (j < DC.noOfTags)
                {
                    if (DC.readerTypeSel.tagRead(j))
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Read:True ");

                        if (DC.ItemId.Contains(DC.dAHolder[(int)DC.dAName.TagReaderPattern]))
                        {
                            if (DC.dAHolder[(int)DC.dAName._2CQRTagging] == "Y")
                                DC.dpID = DC.ItemId.Replace(DC.dAHolder[(int)DC.dAName.TagReaderPattern], "");
                            else
                                DC.dpID = DC.ItemId;
                            return true;
                        }
                        ////FOR IMU
                        //else
                        //{
                        //    DC.dpID = DC.ItemId;
                        //    DC.ErrorLogFile(DC.ERRFILELOC, "Card id: " + DC.dpID);
                        //    return true;
                        //}
                    }
                    j++;
                }
            }
            return false;
        }
        public bool getTaggingReadPermission()
        {
            // If tag detection and tag read check true
            return (DC.readerTypeSel.tagDetection());

        }
        public bool getTaggingItemNo()
        {
            // To check if more than one tag have same value
            bool sameTag = true;
            // If tag detection and tag read check true
            string[] tempItemid = new string[DC.noOfTags];
            for (int i = 0; i < DC.noOfTags; i++)
            {
                DC.blankIndicator = 1;
                // If Tag Read is true
                if (DC.readerTypeSel.tagRead(i) == true)
                {
                    tempItemid[i] = DC.ItemId;
                }
                else if (DC.blankIndicator == 0)
                {
                    tempItemid[i] = DC.ItemId = "UnProgrammed";
                }
            }
            for (int i = 0; i < DC.noOfTags - 1;)
            {
                // Check if the tags have same value
                if (tempItemid[i] != null & tempItemid[i] != tempItemid[++i])
                {
                    sameTag = false;
                    break;
                }
            }
           // DC.ErrorLogFile(DC.ERRFILELOC, "1:" + DC.ItemId);
            //System.Windows.Forms.MessageBox.Show(DC.ItemId);

          //  System.Windows.Forms.MessageBox.Show(sameTag == true? "true" : "fa");

            return sameTag;
        }
        public bool reWriteAFI(string data)
        {
            try
            {
                string temp = data.Split(';')[0].Split(',')[1];
                DC.eas = 0xA2;
                DC.afi = 194;
                DC.reas = 0xA3;
                DC.afiNalsar = 0;
                DC.afiUOK = 157;
                if (DC.secTypeSel.securityWriting(temp) == 0)
                    return true;
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "EReRE1010:");
                    return false;
                }
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EReRE1011:" + e.ToString());
                return false;
            }
        }

        public int writeAFI(string sno)
        {
            int sts = 1, cnt = 0;
            while ((sts = DC.readerTypeSel.writeAfi(sno)) != 0 && cnt < 5)
            {
                cnt++;
            }
            return sts;
        }

        public bool getSelfServiceScanNoSec()
        {
            DC.CntNoTags = 0;
            DC.readerOpString = DC.readerOpString.Replace("Present", "Absent");
            if (DC.readerTypeSel.tagDetection() == true)
            {
                int j = 0;
                while (j < DC.noOfTags)
                {
                  //  DC.ErrorLogFile(DC.ERRFILELOC, "readerl1 dc.opstring:" + DC.readerOpString);
                    if (Regex.Matches(DC.readerOpString, "Present").Count > int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]) || Regex.Matches(DC.readerOpString, "Present").Count >= DC.noOfBookAllowed)
                    {
                    }
                    else
                    {
                      //  DC.ErrorLogFile(DC.ERRFILELOC, "entered else " + DC.serialNumber[j]);

                        if (searchStorSerialNumber(DC.serialNumber[j]))
                        {
                          //  DC.ErrorLogFile(DC.ERRFILELOC, "entered else First time  " + DC.serialNumber[j]);

                            if (DC.readerTypeSel.tagRead(j))
                            {
                                if (DC.dAHolder[(int)DC.dAName.InputType1] == "TagReader" && DC.ItemId.Contains(DC.dAHolder[(int)DC.dAName.TagReaderPattern]))
                                {
                                }
                                else
                                {
                                    //  DC.eas = 0xA3;
                                    //  DC.afi = 7;
                                    //  DC.reas = 0xA2;
                                    //  DC.afiNalsar = 1;
                                    //  DC.afiUOK = 158;
                                    DC.TitleId = "-";
                                    DC.connTypeSel.ItemInformation();
                                    //added for bookchecker
                                    DC.curSerialNumber = DC.serialNumber[j];

                                    if (DC.bookchecker != null && !DC.bookchecker.IsBookEligible())
                                    {
                                        DC.bookCheckerFlag = false;
                                    }
                                    else
                                    {
                                        DC.bookCheckerFlag = true;

                                    }
                                    // copyToStorList(DC.serialNumber[j]);
                                    copyToStorList(DC.serialNumber[j], DC.bookCheckerFlag);

                                    DC.CntNoTags = j;
                                }
                            }
                        }
                        else
                        {
                            DC.readerOpString = DC.readerOpString.Replace("Absent@%" + DC.serialNumber[j], "Present@%" + DC.serialNumber[j]);
                        }
                    }
                    j++;
                }
              //  DC.ErrorLogFile(DC.ERRFILELOC, "Function End " + DC.readerOpString );

                return true;
            }
            return false;
        }

        public void copyToStorList(string sno, bool bookCheckerFlag)
        {
            try
            {
                if (DC.TitleId.Contains("&#124;"))
                {
                    DC.TitleId = DC.TitleId.Replace("&#124;", "|");
                }

                DC.readerOpString += "Present@%" + sno + "@%" + DC.ItemId + "@%" + DC.TitleId + "@%" + bookCheckerFlag + ";@";
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error in copyToStorList:" + ex.ToString());
            }

        }


        public bool getBookDetailsScan()
        
        {
            if (DC.readerTypeSel.tagDetection() == true)
            {
                if (DC.readerTypeSel.tagRead(0))
                {
                    return true;
                }
            }
            
            return false;
        }


        public bool searchStorSerialNumber(string sno)
        {
            if (DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "UHFFeig1")
            {
                sno = sno.Remove(0, 4);
            }
            if (Regex.Matches(DC.readerOpString, "Present").Count > int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]))
                return false;
            if (DC.readerOpString != "")
            {
                return (!DC.readerOpString.Contains(sno + "@%"));
            }
            else
                return true;
        }

        public void copyToStorList(string sno)
        {
        	 //if (DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "UHFFeig1")
          //  {
          //      sno = sno.Remove(0, 4);
          //  }
            if (DC.TitleId.Contains("&#124;"))
            {
                DC.TitleId = DC.TitleId.Replace("&#124;", "|");
            }
            DC.readerOpString += "Present@%" + sno + "@%" + DC.ItemId + "@%" + DC.TitleId  + ";@";
        }
        public bool getSelfServiceItemNo()
        {
            DC.CntNoTags = 0;
            if (DC.readerTypeSel.tagDetection() == true)
            {
                int j = 0;
                while (j < DC.noOfTags)
                {
                    if (searchPrevSerialNumber(DC.serialNumber[j]))
                    {
                        if (DC.readerTypeSel.tagRead(j))
                        {
                            if (DC.dAHolder[(int)DC.dAName.InputType1] == "TagReader" && DC.ItemId.Contains(DC.dAHolder[(int)DC.dAName.TagReaderPattern]))
                            {
                                copyToPrevList(DC.serialNumber[j]);
                            }
                            else
                            {
                                DC.eas = 0xA3;
                                DC.afi = 7;
                                DC.reas = 0xA2;
                                DC.afiNalsar = 1;
                                DC.afiUOK = 158;
                                DC.ErrorLogFile(DC.ERRFILELOC, "DC.reas" + "-" + DC.reas);

                                if ((DC.Functionality == 1 && writeAFI(j) == 0)|| (DC.Functionality != 1))
                                {
                                    copyToPrevList(DC.serialNumber[j]);
                                    DC.CntNoTags = j;
                                    DC.curSerialNumber = DC.serialNumber[j];
                                    if (DC.bookchecker != null && !DC.bookchecker.IsBookEligible())
                                    {
                                        DC.bookCheckerFlag = false;
                                    }
                                    else
                                    {
                                        DC.bookCheckerFlag = true;
                                    }
                                   
                                    return true;
                                }
                            }
                        }
                    }
                    j++;
                }
            }
            return false;
        }

        public bool getSelfServiceAissueItemNo()
        {
            DC.CntNoTags = 0;
            if (DC.readerTypeSel.tagDetection() == true)
            {
                int j = 0;
                while (j < DC.noOfTags)
                {
                    if (searchPrevSerialNumber(DC.serialNumber[j]))
                    {
                        if (DC.readerTypeSel.tagRead(j))
                        {
                            DC.eas = 0xA3;
                            DC.afi = 7;
                            DC.reas = 0xA2;
                            DC.afiNalsar = 1;
                            DC.afiUOK = 158;
                            if ((DC.Functionality == 1 && writeAFI(j) == 0) || DC.Functionality != 1)
                            {
                                copyToPrevList(DC.serialNumber[j]);
                                DC.CntNoTags = j;
                                return true;
                            }
                        }
                    }
                    j++;
                }
            }
            return false;
        }

        public void copyToPrevList(string sno)
        {
            if (DC.dAHolder[(int)DC.dAName.ReaderTypeN] == "UHFFeig1")
            {
                sno = sno.Remove(0, 4);
            }
            if (DC.snoCnt < int.Parse(DC.dAHolder[(int)DC.dAName.MaxItems]) && DC.snoCnt < DC.noOfBookAllowed)
            {
                DC.prevSerialNumber[DC.snoCnt] = sno;
                DC.snoCnt++;
            }
        }

         public int writeAFI(int cntNoOfTags)
         {
             int sts = 1, cnt = 0;

             while ((sts = DC.secTypeSel.securityWriting(cntNoOfTags)) != 0 && cnt < 5)
             {
                 cnt++;
             }
             return sts;
         }
    }
}
