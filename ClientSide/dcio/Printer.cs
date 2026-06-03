using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing.Printing;
using System.Drawing;

namespace _2CQR.dcio
{
   /* public class Printer
    {
        StreamReader reader;
        Font drawFont = 
        ("TimesNewRoman", 14, FontStyle.Regular);
        Font drawFontBold = new Font("TimesNewRoman", 14, FontStyle.Bold);
        Font drawFontBold16 = new Font("TimesNewRoman", 16, FontStyle.Bold);

        public void PrintFunc()
        {
            string fileName = null;
            if(DC.Functionality == 0)
            fileName= "C:\\2CQR\\SelfService\\IssueReceipt.txt";
            else
                fileName = "C:\\2CQR\\SelfService\\ReturnReceipt.txt";

            //Create a StreamReader object
            reader = new StreamReader(fileName);
            //Create a Verdana font with size 10
            //Create a PrintDocument object
            PrintDocument pd = new PrintDocument();
            //Add PrintPage event handler
            pd.PrintPage += new PrintPageEventHandler(this.PrintTextFileHandler);
            //Call Print Method
            pd.Print();
            //Close the reader
            if (reader != null)
                reader.Close();
        }

        private void PrintTextFileHandler(object sender, PrintPageEventArgs ppeArgs)
        {
            //Get the Graphics object
            Graphics g = ppeArgs.Graphics;
            float linesPerPage = 0;
            float yPos = 0;
            int count = 0;
            //Read margins from PrintPageEventArgs
            float leftMargin = 0;
            float topMargin = 1;
            string line = null;
            //Calculate the lines per page on the basis of the height of the page and the height of the font
           // linesPerPage = 200;
            //Now read lines one by one, using StreamReader
            while ((line = reader.ReadLine()) != null)
            {
                //Calculate the starting position
                yPos = topMargin + (count *
                verdana10Font.GetHeight(g));
                //Draw text
                g.DrawString(line, verdana10Font, Brushes.Black,
                leftMargin, yPos, new StringFormat());
                //Move to next line
                count++;
            }
            //If PrintPageEventArgs has more pages to print
            if (line != null)
            {
                ppeArgs.HasMorePages = true;
            }
            else
            {
                ppeArgs.HasMorePages = false;
            }
        }
    }*/
}
