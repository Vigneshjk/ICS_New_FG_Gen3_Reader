using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;

namespace _2CQR
{
    public class TransDataGridView : DataGridView
    {
        protected override void PaintBackground(Graphics graphics, Rectangle clipBounds, Rectangle gridBounds)
        {
            base.PaintBackground(graphics, clipBounds, gridBounds);

            Rectangle rectSource = new Rectangle(this.Location.X, this.Location.Y, this.Width, this.Height);
            Rectangle rectDest = new Rectangle(0, 0, rectSource.Width, rectSource.Height);

            Bitmap b = new Bitmap(Parent.ClientRectangle.Width, Parent.ClientRectangle.Height);
            Graphics.FromImage(b).DrawImage(this.Parent.BackgroundImage, Parent.ClientRectangle);

            graphics.DrawImage(b, rectDest, rectSource, GraphicsUnit.Pixel);
            SetCellsTransparent();
        }

        public void SetCellsTransparent()
        {
            this.EnableHeadersVisualStyles = false;
            this.ColumnHeadersDefaultCellStyle.BackColor = Color.Transparent;
            this.RowHeadersDefaultCellStyle.BackColor = Color.Transparent;
            foreach (DataGridViewColumn col in this.Columns)
            {
                col.DefaultCellStyle.BackColor = Color.Transparent;
                col.DefaultCellStyle.SelectionBackColor = Color.Transparent;
            }
            foreach (DataGridViewRow row in this.Rows)
            {
                if (DC.colSts[row.Index] == 9)
                {
                    row.DefaultCellStyle.BackColor = Color.Transparent;
                    row.DefaultCellStyle.SelectionBackColor = Color.Transparent;
                }
                else if (DC.colSts[row.Index] == 1)
                {
                    row.DefaultCellStyle.BackColor = Color.FromName(DC.dAHolder[(int)DC.dAName.ColorFail]);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromName(DC.dAHolder[(int)DC.dAName.ColorFail]);
                }
                else if (DC.colSts[row.Index] == 2)
                {
                    row.DefaultCellStyle.BackColor = Color.Yellow;
                    row.DefaultCellStyle.SelectionBackColor = Color.Yellow;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromName(DC.dAHolder[(int)DC.dAName.ColorSuc]);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromName(DC.dAHolder[(int)DC.dAName.ColorSuc]);

                }

            }
        }
        }
}
