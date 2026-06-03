using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Suprema;

namespace _2CQR
{
    public class BioMetric : InterInputMethod
    {
        public bool initInputMethod(Control control)
        {
            // Check for license with 
            SoftwareLicense.LicCheck lic = new SoftwareLicense.LicCheck();
            lic.SoftwareNo = 6;
            lic.SoftwareTypeDisplay = "2CQR_BioMetric";
            lic.PathWorkingDirectory = @"C:\2CQR\BioMetric\";
            lic.SInfo = DC.ReaderID;
            lic.OverLap = true;
            if (lic.LicChecker() == true)
            {
                bool sts = false;
                DC.m_ScannerManager = new UFScannerManager(control);
                // InitBioMetric
                if (initBiometric())
                {
                    // Get Datacount
                    if (DC.bioConnTypeSel.GetDataCount())
                    {
                        //Get database data
                        sts = DC.bioConnTypeSel.GetDataBaseData();
                    }

                }
                return sts;
            }
            else
            {
                DC.errMsg = "License Required for BioMetric \r" + lic.ResultData + " \r Err Msg - \r " + lic.ErrMsg;
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg);
                return false;
            }
        }

        // InitBiometric
        public bool initBiometric()
        {
            // To hold the Scanner Status
            UFS_STATUS ufs_res;
            // Try
            try
            {

                // Initialize ScannerManager
                ufs_res = DC.m_ScannerManager.Init();
                // If not Initialized
                if (ufs_res != UFS_STATUS.OK)
                {
                    // Get the ErrorString , Log Error And Display 
                    UFScanner.GetErrorString(ufs_res, out DC.m_strError);
                    DC.errMsg = "EInBi1001: ";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + DC.m_strError);
                    return false;
                }
                // Get Scanner Handle
                if (!GetScannerHandle())
                    return false;
                if (!DC.bioConnTypeSel.initConnection())
                return false;
                // Initialize Matcher
                if (!InitMatcher())
                    return false;
                return true;
            }
            // Catch
            catch(Exception e)
            {
                // Log Error and Display
                DC.errMsg = "EInBi1002:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                return false;
            }
        }

        // Initialize Matcher
        public bool InitMatcher()
        {
            try
            {
                // Init Matcher
                DC.m_Matcher = new UFMatcher();
                // If failed
                if (DC.m_Matcher.InitResult != UFM_STATUS.OK)
                {
                    // Get Error string, Log Error and Display
                    UFMatcher.GetErrorString(DC.m_Matcher.InitResult, out DC.m_strError);
                    DC.errMsg = "EInBi1007:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + DC.m_strError);
                    return false;
                }

                // Set Security Level and template type
                DC.m_Matcher.SecurityLevel = 4;
                DC.m_Matcher.nTemplateType = DC.Scanner.nTemplateType;
            }
            // Catch
            catch (Exception ex)
            {
                DC.errMsg = "EInBi1008:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                return false;
            }
            return true;
        }

        // GetScanner Handle
        public bool GetScannerHandle()
        {
            try
            {
                int nScannerNumber = 0;
                // Check number of scanners
                nScannerNumber = DC.m_ScannerManager.Scanners.Count;
                // Using first scanner (0 means first scanner)
                DC.Scanner = DC.m_ScannerManager.Scanners[0];
                // Set TiME out
                return SetScannerProperty();
            }
            catch (Exception ex)
            {
                DC.errMsg = "EInBi1009:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                return false;
            }
        }

        // Set Scanner Property
        public bool SetScannerProperty()
        {
            try
            {
                // Set timeout for capturing images to 5 seconds
                DC.Scanner.Timeout = 3000;
                // Set template size to 1024 bytes
                DC.Scanner.TemplateSize = 1024;
                // Set not to detect core when extracting template
                DC.Scanner.DetectCore = true;
                // Set template type as Suprema
                DC.Scanner.nTemplateType = 2001;
                DC.Scanner.Sensitivity = 7;
                return true;
            }
            catch (Exception ex)
            {
                DC.errMsg = "EInBi1010:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                return false;
            }
        }
              
        // On clicking Identify Function
        public bool readId()
        {
            try
            {
                if (DC.Scanner.IsFingerOn == true)
                {
                    UFM_STATUS ufm_res;
                    int MatchIndex;
                    DC.dpID = "";

                    if (ExtractTemplate() == false)
                        return false;

                    #region Match
                    Cursor.Current = Cursors.WaitCursor;
                        ufm_res = DC.m_Matcher.Identify(DC.IdentifyTemplate, DC.IdentifyTemplateSize, DC.DBTemplateK, DC.DBTemplateSizeK, DC.noOfUsers, 30000, out MatchIndex);
                    Cursor.Current = Cursors.Default;
                    if (ufm_res != UFM_STATUS.OK)
                    {
                        string ErrMsg = null;
                        UFMatcher.GetErrorString(ufm_res, out ErrMsg);
                        DC.ErrorLogFile(DC.ERRFILELOC, ErrMsg);
                        return false;
                    }
                    if (MatchIndex != -1)
                    {
                        DC.bioConnTypeSel.GetSpecData(MatchIndex);
                        string[] tempUserID = DC.dpID.Split('\0');
                        if (DC.dpID != "")
                        {
                            DC.dpID = tempUserID[0];
                        }
                    }
                    else
                    {
                        DC.dpID = "User Does Not Exist";
                    }
                    #endregion
                    return true;
                }
                else
                    return false;
            }
            catch (Exception e)
            {
                DC.errMsg = "EInBi1013:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                return false;
            }
        }

        // Clear Buffer
        public bool ClearBuffer()
        {
            UFS_STATUS ufs_res;
            try
            {
                // Clear capture buffer
                ufs_res = DC.Scanner.ClearCaptureImageBuffer();
                if (ufs_res != UFS_STATUS.OK)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Clear Buffer failed");
                    // this.labelErr.Text = "Clear Buffer failed";
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                DC.errMsg = "EInBi1014:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                return false;
            }

        }

        // Extract Template
        public bool ExtractTemplate()
        {
            UFS_STATUS ufs_res;
            int EnrollQuality;
            Cursor.Current = Cursors.WaitCursor;
            System.Media.SystemSounds.Beep.Play();
            DC.IdentifyTemplate = new byte[1024];
            DC.IdentifyTemplateSize = 0;
           // while (true)
            {
                if (ClearBuffer() == true)
                {
                    System.Media.SystemSounds.Beep.Play();
                    ufs_res = DC.Scanner.CaptureSingleImage();
                    Cursor.Current = Cursors.Default;
                    //Thread.Sleep(1000);
                    if (ufs_res != UFS_STATUS.OK)
                    {
                        string ErrMsg = null;
                        UFScanner.GetErrorString(ufs_res, out ErrMsg);
                        DC.ErrorLogFile(DC.ERRFILELOC, ErrMsg);
                        return false;
                    }
                    else
                    {
                        try
                        {
                            ufs_res = DC.Scanner.ExtractEx(1024, DC.IdentifyTemplate, out DC.IdentifyTemplateSize, out EnrollQuality);
                            
                            if ((DC.enroll) && (EnrollQuality < int.Parse(DC.dAHolder[(int)DC.dAName.BioMetricEnrollQuality])))
                            {
                                DC.dpID = "Too low quality";
                                DC.ErrorLogFile(DC.ERRFILELOC, "Too low quality:" + EnrollQuality.ToString());
                                return false;
                            }
                            else if ((!DC.enroll) && (EnrollQuality < int.Parse(DC.dAHolder[(int)DC.dAName.BioMetricQuality])))
                            {
                                DC.dpID = "Too low quality";
                                DC.ErrorLogFile(DC.ERRFILELOC, "Too low quality:" + EnrollQuality.ToString());
                                return false;
                            }
                            else
                            {
                                return true;
                            }

                        }
                        catch (Exception ex)
                        {
                            DC.errMsg = "EInBi1015:";
                            DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
                            return false;
                        }
                    }

                }
                else
                {
                    return false;
                }
            }
        }

        // Verify Enroll
        public bool verifyEnroll()
        {
            try
            {
                UFM_STATUS ufm_res;
                bool VerifySucceed = false;
                ufm_res = DC.m_Matcher.Verify(DC.VerifyTemplate, DC.VerifyTemplateSize, DC.IdentifyTemplate, DC.IdentifyTemplateSize, out VerifySucceed);
                if (ufm_res != UFM_STATUS.OK)
                {
                    string ErrMsg = null;
                    UFMatcher.GetErrorString(ufm_res, out ErrMsg);
                    DC.ErrorLogFile(DC.ERRFILELOC, ErrMsg);
                    return false;
                }
                return VerifySucceed;
            }
            catch (Exception e)
            {
                DC.errMsg = "EInBi1016:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + e.ToString());
                return false;
            }
        }

        // Uninit Input Method
        public void unInitInputMethod()
        {
            UFS_STATUS ufs_res;
            try
            {
                // Uninitialize scannner module
                ufs_res = DC.m_ScannerManager.Uninit();
            }
            catch (Exception ex)
            {
                DC.errMsg = "EInBi1017:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + ex.ToString());
            }
        }

        // Write Data
        public bool writeData(string data)
        {
            return true;
        }

        public void inputVarDeclaration()
        {

        }

        public void getItemNo()
        {
        }
    }
}
