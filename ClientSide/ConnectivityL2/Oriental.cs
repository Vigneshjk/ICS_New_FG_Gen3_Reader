using System;

namespace _2CQR
{
    public class Oriental : InterConnectivity
    {
        OrientalL1 oriental = new OrientalL1();
        private static bool connInitialized = true;

        public bool ServerConnection()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1001:" + e.ToString());
                return false;
            }
        }

        public bool OnlineStsCheck()
        {
            try
            {
                return true;
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ECoNc1002:" + e.ToString());
                return false;
            }
        }

        public bool PatronBaseRetrieve()
        {
            string lookupuserResult = oriental.LookUpUser(DC.dpID);
            if (lookupuserResult == "Success")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AuthenticateTrans()
        {
            string lookupResult = null;

            if (DC.Functionality == 0)
            {
                 lookupResult = oriental.CheckoutItem(DC.dpID,DC.ItemId,DC.SelectedPolicy);
                if (lookupResult == "Success")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (DC.Functionality == 1)
            {
                lookupResult = oriental.CheckinItem(DC.dpID, DC.ItemId, DC.SelectedPolicy);
                if (lookupResult == "Success")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (DC.Functionality == 3)
            {
                lookupResult = oriental.RenewItem(DC.dpID, DC.ItemId, DC.SelectedPolicy);
                if (lookupResult == "Success")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
         }

        public bool CheckAFI()
        {
            DC.Functionality = 1;
            bool sts = AuthenticateTrans();
            DC.Functionality = 0;
            return sts;
        }

        public bool EndPatronSession()
        {
            return true;
        }

        public void ClosingComm()
        {

        }

        public bool ItemInformation()
        {
            string lookupResult = oriental.LookUpItem(DC.ItemId);
            if (lookupResult == "Success")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //public void GetBookDetails(string bookNo)
        //{
        //    string result = oriental.LookUpItem(bookNo);
        //    if (result == "Success")
        //    {
        //        DC.ErrorLogFile(
        //            DC.ERRFILELOC,
        //            $"Oriental LookupItem: {DC.lmsBookVar.itemidentifier} - {DC.lmsBookVar.titleidentifier}"
        //        );
        //    }
        //    else
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupItem Failed");
        //    }
        //}

        //public void GetPatronDetails(string patronNo, string password)
        //{
        //    string result = oriental.LookUpUser(patronNo);
        //    if (result == "Success")
        //    {
        //        DC.ErrorLogFile(
        //            DC.ERRFILELOC,
        //            $"Oriental LookupItem: {DC.lmsBookVar.itemidentifier} - {DC.lmsBookVar.titleidentifier}"
        //        );
        //    }
        //    else
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupItem Failed");
        //    }
        //}



        public bool getLibAccIssue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');

                DC.ItemId = temp[0];       // accessionnumber
                DC.ItemDueDate = temp[1]; // duedate
                DC.TitleId = temp[2];     // title

                DC.ItemSts = true;
                DC.ItemErr = "";

                DateTime result;
                if (DateTime.TryParse(temp[1], out result))
                {
                    if (result.Date < DateTime.Now.Date)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "getLibAccIssue Exception: " + ex.Message);

                return false;
            }
        }


    

        public bool getLibAccOverdue(string itemId)
        {
            try
            {
                string[] temp = itemId.Split(';');

                DC.ItemId = temp[0];       // accessionnumber
                DC.ItemDueDate = temp[1]; // duedate
                DC.TitleId = temp[2];     // title

                DC.ItemSts = true;
                DC.ItemErr = "";

                DateTime result;
                if (DateTime.TryParse(temp[1], out result))
                {
                    if (result.Date < DateTime.Now.Date)
                    {
                        DC.ItemSts = false;
                        DC.ItemErr = "Book overdue";
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "getLibAccIssue Exception: " + ex.Message);

                return false;
            }
        }


        public bool PatronDetailRetreive()
        {
            return true;
        }

        public virtual bool Start()
        {
            return true;
        }

        public virtual void Stop()
        {
        }

        public bool FinePayment(string feeTypeInt, string fineAmt, string cardumber, string bookid, string loginname)
        {
            return false;
        }

        public bool DetailedItemInformation()
        {
            return true;
        }

        //public void GetBookDetails(string bookNo)
        //{
        //    string result = oriental.LookUpItem(bookNo);
        //    if (result == "Success")
        //    {
        //        DC.ErrorLogFile(
        //            DC.ERRFILELOC,
        //            $"Oriental LookupItem: {DC.lmsBookVar.itemidentifier} - {DC.lmsBookVar.titleidentifier}"
        //        );
        //    }
        //    else
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupItem Failed");
        //    }
        //}

        //public void GetPatronDetails(string patronNo, string password)
        //{
        //    string result = oriental.LookUpUser(patronNo);
        //    if (result == "Success")
        //    {
        //        DC.ErrorLogFile(
        //            DC.ERRFILELOC,
        //            $"Oriental LookupItem: {DC.lmsBookVar.itemidentifier} - {DC.lmsBookVar.titleidentifier}"
        //        );
        //    }
        //    else
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "Oriental LookupItem Failed");
        //    }
        //}

       
    }
}
