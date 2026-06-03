using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class En3CSLIMU : InterDataModel
    {
        DataModelL1 dml1 = new DataModelL1();
        //public void DMRead()
        //{
        //    DC.mainTagReadDataASCII = new char[20];
        //    DC.DataModelCnt = 20;
        //    int count = 0;

        //    // #### FORMAT
        //    // #### FORMAT (NEW / STANDARD WRITE FORMAT)
        //    if ((byte)DC.tagReadDataASCII[0] == 35 &&
        //        (byte)DC.tagReadDataASCII[1] == 35 &&
        //        (byte)DC.tagReadDataASCII[2] == 35 &&
        //        (byte)DC.tagReadDataASCII[3] == 35)
        //    {
        //        // 🔹 IMUV inside #### → skip junk like XxXx
        //        if (DC.tagReadDataASCII[8] == 'I' &&
        //            DC.tagReadDataASCII[9] == 'M' &&
        //            DC.tagReadDataASCII[10] == 'U' &&
        //            DC.tagReadDataASCII[11] == 'V')
        //        {
        //            // Copy only IMUV + number
        //            for (int i = 8; i < DC.tagReadDataASCII.Length; i++)
        //            {
        //                if (DC.tagReadDataASCII[i] == 0) break;
        //                DC.mainTagReadDataASCII[count++] =
        //                    DC.tagReadDataASCII[i];
        //            }
        //        }
        //        else
        //        {
        //            // 🔒 EXISTING BEHAVIOUR (DO NOT BREAK)
        //            for (int i = 0; i < 11; i++)
        //                DC.mainTagReadDataASCII[i] =
        //                    DC.tagReadDataASCII[i + 4];

        //            count = 11;
        //        }
        //    }

        //    //if ((byte)DC.tagReadDataASCII[0] == 35 &&
        //    //    (byte)DC.tagReadDataASCII[1] == 35 &&
        //    //    (byte)DC.tagReadDataASCII[2] == 35 &&
        //    //    (byte)DC.tagReadDataASCII[3] == 35)
        //    //{
        //    //    DC.mainTagReadDataASCII = new char[11];
        //    //    for (int i = 0; i < 11; i++)
        //    //        DC.mainTagReadDataASCII[i] = DC.tagReadDataASCII[i + 4];

        //    //    count = 11;
        //    //}

        //    // SL OLD
        //    else if ((byte)DC.tagReadDataASCII[0] == 17)
        //    {
        //        for (int i = 0; i < 10; i++)
        //            DC.mainTagReadDataASCII[i] = DC.tagReadDataASCII[i + 3];

        //        count = 10;
        //    }

        //    // HT
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 &&
        //             (byte)DC.tagReadDataASCII[10] == 133)
        //    {
        //        DC.mainTagReadDataASCII[count++] = 'H';
        //        DC.mainTagReadDataASCII[count++] = 'T';

        //        byte[] temp = {
        //    (byte)(DC.tagReadDataASCII[9] - 64),
        //    (byte)DC.tagReadDataASCII[8]
        //};

        //        foreach (char c in Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber).ToString())
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }

        //    // TH
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 &&
        //             (byte)DC.tagReadDataASCII[1] == 85 &&
        //             DC.tagReadDataASCII[10] == 68 &&
        //             DC.tagReadDataASCII[11] == 5)
        //    {
        //        DC.mainTagReadDataASCII[count++] = 'T';
        //        DC.mainTagReadDataASCII[count++] = 'H';

        //        byte[] temp = {
        //    (byte)(DC.tagReadDataASCII[9] - 128),
        //    (byte)DC.tagReadDataASCII[8]
        //};

        //        foreach (char c in Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber).ToString())
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }

        //    // IMUV (NON-SL)
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 &&
        //             (byte)DC.tagReadDataASCII[1] == 85 &&
        //             Char.IsUpper(DC.tagReadDataASCII[10]) &&
        //             Char.IsUpper(DC.tagReadDataASCII[11]))
        //    {
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];

        //        byte[] temp = {
        //    (byte)DC.tagReadDataASCII[9],
        //    (byte)DC.tagReadDataASCII[8]
        //};

        //        foreach (char c in Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber).ToString())
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }

        //    // ALT IMUV
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 &&
        //             ((byte)DC.tagReadDataASCII[1] == 85 ||
        //              (byte)DC.tagReadDataASCII[1] == 4) &&
        //             Char.IsUpper(DC.tagReadDataASCII[9]) &&
        //             Char.IsUpper(DC.tagReadDataASCII[10]))
        //    {
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];

        //        byte[] temp = { (byte)DC.tagReadDataASCII[8] };

        //        foreach (char c in Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber).ToString())
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }

        //    // BB / GB
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 &&
        //             Char.IsUpper(DC.tagReadDataASCII[9]) &&
        //             Char.IsUpper(DC.tagReadDataASCII[10]) &&
        //             DC.tagReadDataASCII[11] == 0)
        //    {
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];

        //        byte[] temp = { (byte)DC.tagReadDataASCII[8] };

        //        foreach (char c in Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber).ToString())
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }

        //    // =========================
        //    // SL FORMAT (tag[0] == 2)
        //    // =========================
        //    else if ((byte)DC.tagReadDataASCII[0] == 2)
        //    {
        //        bool hasLetter = false;

        //        for (int i = 20; i < DC.tagReadDataASCII.Length; i++)
        //        {
        //            if (Char.IsLetter((char)DC.tagReadDataASCII[i]))
        //            {
        //                hasLetter = true;
        //                break;
        //            }
        //        }

        //        // PURE NUMERIC SL
        //        if (!hasLetter)
        //        {
        //            for (int i = 24; i <= 27; i++)
        //                if (DC.tagReadDataASCII[i] >= '0' && DC.tagReadDataASCII[i] <= '9')
        //                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];

        //            for (int i = 20; i <= 23; i++)
        //                if (DC.tagReadDataASCII[i] >= '0' && DC.tagReadDataASCII[i] <= '9')
        //                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];

        //            for (int i = 16; i <= 17; i++)
        //                if (DC.tagReadDataASCII[i] >= '0' && DC.tagReadDataASCII[i] <= '9')
        //                    DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];
        //        }
        //        // ALPHA-NUMERIC SL
        //        else
        //        {
        //            // 🔹 IMUV FIX (ONLY ADDITION)
        //            if (DC.tagReadDataASCII[24] == 'I' &&
        //                DC.tagReadDataASCII[25] == 'M' &&
        //                DC.tagReadDataASCII[26] == 'U' &&
        //                DC.tagReadDataASCII[27] == 'V')
        //            {
        //                DC.mainTagReadDataASCII[count++] = 'I';
        //                DC.mainTagReadDataASCII[count++] = 'M';
        //                DC.mainTagReadDataASCII[count++] = 'U';
        //                DC.mainTagReadDataASCII[count++] = 'V';

        //                for (int i = 20; i <= 22; i++)
        //                    if (DC.tagReadDataASCII[i] >= '0' && DC.tagReadDataASCII[i] <= '9')
        //                        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];
        //            }
        //            else
        //            {
        //                List<char> tailDigits = new List<char>();
        //                List<char> headDigits = new List<char>();
        //                char prefix = '\0';

        //                for (int i = 20; i < DC.tagReadDataASCII.Length; i++)
        //                {
        //                    char ch = (char)DC.tagReadDataASCII[i];

        //                    if (Char.IsLetter(ch))
        //                        prefix = Char.ToUpper(ch);
        //                    else if (ch >= '0' && ch <= '9')
        //                    {
        //                        if (prefix == '\0') tailDigits.Add(ch);
        //                        else headDigits.Add(ch);
        //                    }
        //                }

        //                if (prefix != '\0')
        //                    DC.mainTagReadDataASCII[count++] = prefix;

        //                foreach (char c in headDigits)
        //                    DC.mainTagReadDataASCII[count++] = c;

        //                foreach (char c in tailDigits)
        //                    DC.mainTagReadDataASCII[count++] = c;
        //            }
        //        }
        //    }

        //    // FALLBACK
        //    else if ((byte)DC.tagReadDataASCII[0] != 0)
        //    {
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];

        //        byte[] temp = {
        //    (byte)DC.tagReadDataASCII[9],
        //    (byte)DC.tagReadDataASCII[8]
        //};

        //        foreach (char c in Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber).ToString())
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }
        //    else
        //    {
        //        count = 0;
        //    }

        //    DC.DataModelCnt = count;
        //    DC.checkSumVerify = true;
        //    dml1.BlankIndicator(DC.mainTagReadDataASCII);
        //    DC.indiviItemPiecePos = 1;
        //    DC.indivItemNoOfPieces = 1;
        //}
        public void DMRead()
        {
            DC.mainTagReadDataASCII = new char[20];
            DC.DataModelCnt = 20;
            int count = 0;

            // =========================
            // #### FORMAT (NEW / STANDARD)
            // =========================
            if ((byte)DC.tagReadDataASCII[0] == 35 &&
                (byte)DC.tagReadDataASCII[1] == 35 &&
                (byte)DC.tagReadDataASCII[2] == 35 &&
                (byte)DC.tagReadDataASCII[3] == 35)
            {
                // IMUV inside #### → skip junk like XxXx
                if (DC.tagReadDataASCII[8] == 'I' &&
                    DC.tagReadDataASCII[9] == 'M' &&
                    DC.tagReadDataASCII[10] == 'U' &&
                    DC.tagReadDataASCII[11] == 'V')
                {
                    for (int i = 8; i < DC.tagReadDataASCII.Length; i++)
                    {
                        if (DC.tagReadDataASCII[i] == 0) break;
                        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];
                    }
                }
                else
                {
                    for (int i = 0; i < 11; i++)
                        DC.mainTagReadDataASCII[i] = DC.tagReadDataASCII[i + 4];

                    count = 11;
                }
            }

            // =========================
            // SL OLD
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 17)
            {
                for (int i = 0; i < 10; i++)
                    DC.mainTagReadDataASCII[i] = DC.tagReadDataASCII[i + 3];

                count = 10;
            }

            // =========================
            // HT
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 1 &&
                     (byte)DC.tagReadDataASCII[10] == 133)
            {
                DC.mainTagReadDataASCII[count++] = 'H';
                DC.mainTagReadDataASCII[count++] = 'T';

                byte[] temp =
                {
            (byte)(DC.tagReadDataASCII[9] - 64),
            (byte)DC.tagReadDataASCII[8]
        };

                foreach (char c in Int64.Parse(
                    Util.ByteArrayToString(temp),
                    System.Globalization.NumberStyles.HexNumber).ToString())
                    DC.mainTagReadDataASCII[count++] = c;
            }

            // =========================
            // TH
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 1 &&
                     (byte)DC.tagReadDataASCII[1] == 85 &&
                     DC.tagReadDataASCII[10] == 68 &&
                     DC.tagReadDataASCII[11] == 5)
            {
                DC.mainTagReadDataASCII[count++] = 'T';
                DC.mainTagReadDataASCII[count++] = 'H';

                byte[] temp =
                {
            (byte)(DC.tagReadDataASCII[9] - 128),
            (byte)DC.tagReadDataASCII[8]
        };

                foreach (char c in Int64.Parse(
                    Util.ByteArrayToString(temp),
                    System.Globalization.NumberStyles.HexNumber).ToString())
                    DC.mainTagReadDataASCII[count++] = c;
            }

            // =========================
            // IMUV (NON-SL)
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 1 &&
                     (byte)DC.tagReadDataASCII[1] == 85 &&
                     Char.IsUpper(DC.tagReadDataASCII[10]) &&
                     Char.IsUpper(DC.tagReadDataASCII[11]))
            {
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];

                byte[] temp =
                {
            (byte)DC.tagReadDataASCII[9],
            (byte)DC.tagReadDataASCII[8]
        };

                foreach (char c in Int64.Parse(
                    Util.ByteArrayToString(temp),
                    System.Globalization.NumberStyles.HexNumber).ToString())
                    DC.mainTagReadDataASCII[count++] = c;
            }

            // =========================
            // ALT IMUV
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 1 &&
                    ((byte)DC.tagReadDataASCII[1] == 85 ||
                     (byte)DC.tagReadDataASCII[1] == 4) &&
                     Char.IsUpper(DC.tagReadDataASCII[9]) &&
                     Char.IsUpper(DC.tagReadDataASCII[10]))
            {
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];

                byte[] temp = { (byte)DC.tagReadDataASCII[8] };

                foreach (char c in Int64.Parse(
                    Util.ByteArrayToString(temp),
                    System.Globalization.NumberStyles.HexNumber).ToString())
                    DC.mainTagReadDataASCII[count++] = c;
            }

            // =========================
            // BB / GB
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 1 &&
                     Char.IsUpper(DC.tagReadDataASCII[9]) &&
                     Char.IsUpper(DC.tagReadDataASCII[10]) &&
                     DC.tagReadDataASCII[11] == 0)
            {
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];

                byte[] temp = { (byte)DC.tagReadDataASCII[8] };

                foreach (char c in Int64.Parse(
                    Util.ByteArrayToString(temp),
                    System.Globalization.NumberStyles.HexNumber).ToString())
                    DC.mainTagReadDataASCII[count++] = c;
            }

            // =========================
            // SL FORMAT (tag[0] == 2)
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] == 2)
            {
                bool hasLetter = false;

                for (int i = 20; i < DC.tagReadDataASCII.Length; i++)
                {
                    if (Char.IsLetter(DC.tagReadDataASCII[i]))
                    {
                        hasLetter = true;
                        break;
                    }
                }

                if (!hasLetter)
                {
                    for (int i = 24; i <= 27; i++)
                        if (Char.IsDigit(DC.tagReadDataASCII[i]))
                            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];

                    for (int i = 20; i <= 23; i++)
                        if (Char.IsDigit(DC.tagReadDataASCII[i]))
                            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];

                    for (int i = 16; i <= 17; i++)
                        if (Char.IsDigit(DC.tagReadDataASCII[i]))
                            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];
                }
                else
                {
                    if (DC.tagReadDataASCII[24] == 'I' &&
                        DC.tagReadDataASCII[25] == 'M' &&
                        DC.tagReadDataASCII[26] == 'U' &&
                        DC.tagReadDataASCII[27] == 'V')
                    {
                        DC.mainTagReadDataASCII[count++] = 'I';
                        DC.mainTagReadDataASCII[count++] = 'M';
                        DC.mainTagReadDataASCII[count++] = 'U';
                        DC.mainTagReadDataASCII[count++] = 'V';

                        for (int i = 20; i <= 22; i++)
                            if (Char.IsDigit(DC.tagReadDataASCII[i]))
                                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[i];
                    }
                    else
                    {
                        List<char> head = new List<char>();
                        List<char> tail = new List<char>();
                        char prefix = '\0';

                        for (int i = 20; i < DC.tagReadDataASCII.Length; i++)
                        {
                            char ch = DC.tagReadDataASCII[i];

                            if (Char.IsLetter(ch))
                                prefix = Char.ToUpper(ch);
                            else if (Char.IsDigit(ch))
                            {
                                if (prefix == '\0') tail.Add(ch);
                                else head.Add(ch);
                            }
                        }

                        if (prefix != '\0')
                            DC.mainTagReadDataASCII[count++] = prefix;

                        foreach (char c in head) DC.mainTagReadDataASCII[count++] = c;
                        foreach (char c in tail) DC.mainTagReadDataASCII[count++] = c;
                    }
                }
            }

            // =========================
            // FALLBACK
            // =========================
            else if ((byte)DC.tagReadDataASCII[0] != 0)
            {
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
                DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];

                byte[] temp =
                {
            (byte)DC.tagReadDataASCII[9],
            (byte)DC.tagReadDataASCII[8]
        };

                foreach (char c in Int64.Parse(
                    Util.ByteArrayToString(temp),
                    System.Globalization.NumberStyles.HexNumber).ToString())
                    DC.mainTagReadDataASCII[count++] = c;
            }
            else
            {
                count = 0;
            }

            // =========================
            // FINAL NORMALIZATION
            // =========================
            DC.DataModelCnt = count;

            string finalId = new string(DC.mainTagReadDataASCII, 0, DC.DataModelCnt);
            string cardPat = DC.dAHolder[(int)DC.dAName.TagReaderPattern];

            if (finalId.StartsWith("IMUV", StringComparison.OrdinalIgnoreCase))
            {
                if (!finalId.StartsWith(cardPat, StringComparison.OrdinalIgnoreCase))
                    finalId = cardPat + finalId;
            }
            else if (finalId.StartsWith("X", StringComparison.OrdinalIgnoreCase))
            {
                if (finalId.Length > 4)
                    finalId = cardPat + finalId.Substring(4);
            }
            else if (
                !finalId.StartsWith("BK", StringComparison.OrdinalIgnoreCase) &&
                !finalId.StartsWith("BB", StringComparison.OrdinalIgnoreCase) &&
                !finalId.StartsWith("GB", StringComparison.OrdinalIgnoreCase))
            {
                if (!finalId.StartsWith(cardPat, StringComparison.OrdinalIgnoreCase))
                    finalId = cardPat + finalId;
            }

            Array.Clear(DC.mainTagReadDataASCII, 0, DC.mainTagReadDataASCII.Length);
            DC.DataModelCnt = 0;

            foreach (char c in finalId)
                DC.mainTagReadDataASCII[DC.DataModelCnt++] = c;

            // =========================
            // FINAL FLAGS
            // =========================
            DC.checkSumVerify = true;
            dml1.BlankIndicator(DC.mainTagReadDataASCII);
            DC.indiviItemPiecePos = 1;
            DC.indivItemNoOfPieces = 1;

            DC.ErrorLogFile(
                DC.ERRFILELOC,
                "FINAL ID: " + finalId );
        }

        //public void DMRead()
        //{
        //    int count = 0;
        //    DC.mainTagReadDataASCII = new char[20];
        //    DC.DataModelCnt = 20;
        //    if (DC.tagReadDataASCII[0] == 35 && DC.tagReadDataASCII[1] == 35 && DC.tagReadDataASCII[2] == 35 && DC.tagReadDataASCII[3] == 35)
        //    {
        //        DC.mainTagReadDataASCII = new char[11];
        //        DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[4];
        //        DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[5];
        //        DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[6];
        //        DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[7];
        //        DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[8];
        //        DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[9];
        //        DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[10];
        //        DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[11];
        //        DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[12];
        //        DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[13];
        //        DC.mainTagReadDataASCII[10] = DC.tagReadDataASCII[14];
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] == 17)
        //    {
        //        DC.mainTagReadDataASCII[0] = DC.tagReadDataASCII[3];
        //        DC.mainTagReadDataASCII[1] = DC.tagReadDataASCII[4];
        //        DC.mainTagReadDataASCII[2] = DC.tagReadDataASCII[5];
        //        DC.mainTagReadDataASCII[3] = DC.tagReadDataASCII[6];
        //        DC.mainTagReadDataASCII[4] = DC.tagReadDataASCII[7];
        //        DC.mainTagReadDataASCII[5] = DC.tagReadDataASCII[8];
        //        DC.mainTagReadDataASCII[6] = DC.tagReadDataASCII[9];
        //        DC.mainTagReadDataASCII[7] = DC.tagReadDataASCII[10];
        //        DC.mainTagReadDataASCII[8] = DC.tagReadDataASCII[11];
        //        DC.mainTagReadDataASCII[9] = DC.tagReadDataASCII[12];
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 && (byte)DC.tagReadDataASCII[10] == 133)
        //    {
        //        try
        //        {
        //            DC.mainTagReadDataASCII[count++] = 'H';
        //            DC.mainTagReadDataASCII[count++] = 'T';
        //        }
        //        catch
        //        {

        //        }
        //        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 64), (byte)DC.tagReadDataASCII[8] };
        //        char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
        //        for (int i = 0; i < data.Length; i++)
        //        {
        //            DC.mainTagReadDataASCII[count++] = data[i];
        //        }
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 && (byte)DC.tagReadDataASCII[1] == 85 && DC.tagReadDataASCII[10] == 68 && DC.tagReadDataASCII[11] == 5)
        //    {
        //        try
        //        {
        //            DC.mainTagReadDataASCII[count++] = 'T';
        //            DC.mainTagReadDataASCII[count++] = 'H';
        //        }
        //        catch
        //        {

        //        }
        //        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 128), (byte)DC.tagReadDataASCII[8] };
        //        char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
        //        for (int i = 0; i < data.Length; i++)
        //        {
        //            DC.mainTagReadDataASCII[count++] = data[i];
        //        }
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 && (byte)DC.tagReadDataASCII[1] == 85 && Char.IsUpper(DC.tagReadDataASCII[10]) && char.IsUpper(DC.tagReadDataASCII[11]))
        //    {
        //        try
        //        {
        //            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
        //            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
        //        }
        //        catch
        //        {

        //        }
        //        byte[] temp = { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
        //        char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
        //        for (int i = 0; i < data.Length; i++)
        //        {
        //            DC.mainTagReadDataASCII[count++] = data[i];
        //        }
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 && ((byte)DC.tagReadDataASCII[1] == 85 || (byte)DC.tagReadDataASCII[1] == 4) && Char.IsUpper(DC.tagReadDataASCII[9]) && char.IsUpper(DC.tagReadDataASCII[10]))
        //    {
        //        try
        //        {
        //            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
        //            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];
        //        }
        //        catch
        //        {

        //        }
        //        byte[] temp = { (byte)DC.tagReadDataASCII[8] };
        //        char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
        //        for (int i = 0; i < data.Length; i++)
        //        {
        //            DC.mainTagReadDataASCII[count++] = data[i];
        //        }
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 && ((byte)DC.tagReadDataASCII[1] == 85 || (byte)DC.tagReadDataASCII[1] == 61) && DC.tagReadDataASCII[10] == 36 && DC.tagReadDataASCII[11] == 5)
        //    {
        //        try
        //        {
        //            DC.mainTagReadDataASCII[count++] = 'R';
        //            DC.mainTagReadDataASCII[count++] = 'H';
        //        }
        //        catch
        //        {

        //        }
        //        byte[] temp = { (byte)(DC.tagReadDataASCII[9] - 128), (byte)DC.tagReadDataASCII[8] };
        //        char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
        //        for (int i = 0; i < data.Length; i++)
        //        {
        //            DC.mainTagReadDataASCII[count++] = data[i];
        //        }
        //    }
        //     ✅ ✅ NEW SAFE FALLBACK
        //    else if ((byte)DC.tagReadDataASCII[0] == 1 &&
        //             Char.IsUpper(DC.tagReadDataASCII[9]) &&
        //             Char.IsUpper(DC.tagReadDataASCII[10]) &&
        //             DC.tagReadDataASCII[11] == 0)
        //    {
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[9];
        //        DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];

        //        byte[] temp = { (byte)DC.tagReadDataASCII[8] };

        //        char[] data = Int64.Parse(
        //            Util.ByteArrayToString(temp),
        //            System.Globalization.NumberStyles.HexNumber
        //        ).ToString().ToCharArray();

        //        foreach (char c in data)
        //            DC.mainTagReadDataASCII[count++] = c;
        //    }
        //    else if ((byte)DC.tagReadDataASCII[0] != 0)
        //    {
        //        try
        //        {
        //            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[11];
        //            DC.mainTagReadDataASCII[count++] = DC.tagReadDataASCII[10];
        //        }
        //        catch
        //        {

        //        }
        //        byte[] temp = { (byte)(DC.tagReadDataASCII[9]), (byte)DC.tagReadDataASCII[8] };
        //        char[] data = Int64.Parse(Util.ByteArrayToString(temp), System.Globalization.NumberStyles.HexNumber).ToString().ToCharArray();
        //        for (int i = 0; i < data.Length; i++)
        //        {
        //            DC.mainTagReadDataASCII[count++] = data[i];
        //        }
        //    }
        //    else
        //        DC.mainTagReadDataASCII = "".ToCharArray();
        //    DC.DataModelCnt = DC.mainTagReadDataASCII.Length;
        //    dml1.BlankIndicator(DC.mainTagReadDataASCII);
        //    DC.checkSumVerify = true;
        //    DC.indiviItemPiecePos = 1;
        //    DC.indivItemNoOfPieces = 1;
        //}


        public void DMWrite()
        {
           
                // Create a new array of size 36
                DC.mainTagWriteData = new byte[64];

                // Write the tag data
                DC.mainTagWriteData[0] = 35;
                DC.mainTagWriteData[1] = 35;
                DC.mainTagWriteData[2] = 35;
                DC.mainTagWriteData[3] = 35;
                DC.mainTagWriteData[4] = DC.tagWriteDataByte[0];
                DC.mainTagWriteData[5] = DC.tagWriteDataByte[1];
                DC.mainTagWriteData[6] = DC.tagWriteDataByte[2];
                DC.mainTagWriteData[7] = DC.tagWriteDataByte[3];
                DC.mainTagWriteData[8] = DC.tagWriteDataByte[4];
                DC.mainTagWriteData[9] = DC.tagWriteDataByte[5];
                DC.mainTagWriteData[10] = DC.tagWriteDataByte[6];
                DC.mainTagWriteData[11] = DC.tagWriteDataByte[7];
                DC.mainTagWriteData[12] = DC.tagWriteDataByte[8];
                DC.mainTagWriteData[13] = DC.tagWriteDataByte[9];
                DC.mainTagWriteData[14] = DC.tagWriteDataByte[10];
                DC.mainTagWriteData[15] = 0;
                DC.mainTagWriteData[16] = 0;
                DC.mainTagWriteData[17] = 0;
                DC.mainTagWriteData[18] = 0;
                DC.mainTagWriteData[19] = 0;
                DC.mainTagWriteData[20] = 0;
                DC.mainTagWriteData[21] = 0;
                DC.mainTagWriteData[22] = 0;
                DC.mainTagWriteData[23] = 0;
                DC.mainTagWriteData[24] = 0;
                DC.mainTagWriteData[25] = 0;
                DC.mainTagWriteData[26] = 0;
                DC.mainTagWriteData[27] = 0;
                DC.mainTagWriteData[28] = 0;
                DC.mainTagWriteData[29] = 0;
                DC.mainTagWriteData[30] = 0;
                DC.mainTagWriteData[31] = 0;
                DC.mainTagWriteData[32] = 0;
                DC.mainTagWriteData[33] = 0;
                DC.mainTagWriteData[34] = 0;
                DC.mainTagWriteData[35] = 0;
          
           
        }

        public int getDataModelCnt()
        {
            return 36;
        }

    }
}
