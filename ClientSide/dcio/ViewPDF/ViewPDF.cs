using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Report
{
    public partial class ViewPDF : Form
    {
        string fPath="";
        public ViewPDF(string _fPath)
        {
            InitializeComponent();
            fPath = _fPath;
        }

        private void ViewPDF_Load(object sender, EventArgs e)
        {
            axAcroPDF1.LoadFile(fPath);
        }
    }
}
