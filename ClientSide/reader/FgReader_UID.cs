using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using OBID;

namespace _2CQR
{
    public class FgReader_UID : FgReader, InterReader
    {
        // Variable declared for doing reader operations
       private static DemoSql sql = new DemoSql();

        public override bool tagRead(int cntNoOfTags)
        {
            bool sts = true;
            try
            {
                // Fetch UID from serialNumber array using the index
                string uid = DC.serialNumber[cntNoOfTags];

                // Get the itemId for the UID from the database
                string itemId = sql.GetItemIdByUid(uid); 
                DC.ItemPiecePos[cntNoOfTags] = 1;
                DC.ItemNoOfPieces[cntNoOfTags] = 1;
                DC.DataModelCnt = 20;
                // Check if an itemId was found
                if (itemId != null)
                {
                    DC.ItemId = itemId;
                    DC.checkSumVerify = true;
                    DC.blankIndicator = 1;
                    sts = true;
                    DC.ErrorLogFile(DC.ERRFILELOC, "ItemId: " + itemId + "uid: " + uid);
                }
                else
                {
                    DC.ItemId = "-";
                    DC.checkSumVerify = false;
                    DC.blankIndicator = 0;
                    sts = false;
                    DC.ErrorLogFile(DC.ERRFILELOC, "No item found for UID: " + uid + "ItemId: " + itemId);
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "Error: " + ex.Message);
                sts = false;
            }

            return sts;
        }
    }
}
