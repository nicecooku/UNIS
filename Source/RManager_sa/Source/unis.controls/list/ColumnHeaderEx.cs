using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class ColumnHeaderEx : UserControl
    {
        public string ColumnText
        {
            get { return lblText.Text; }
            set { lblText.Text = value; }
        }

        public int ColumnIndex { get; set; }
     

        public ColumnHeaderEx()
        {
            InitializeComponent();
        }

        private void lblText_Paint(object sender, PaintEventArgs e)
        {
            Brush oTopBrush = new SolidBrush(Color.FromArgb(75, 72, 85));
            Brush oButtomBrush = new SolidBrush(Color.FromArgb(41, 38, 49));

            e.Graphics.FillRectangle(oTopBrush, new Rectangle(0, 0, this.lblText.Size.Width, 1));
            e.Graphics.FillRectangle(oButtomBrush, new Rectangle(0, lblText.Size.Height - 1, this.lblText.Size.Width, lblText.Size.Height));

        }

        private void ColumnHeaderEx_MouseEnter(object sender, EventArgs e)
        {
            lblText.BackColor = Color.FromArgb(65, 63, 77);
        }

        private void ColumnHeaderEx_MouseLeave(object sender, EventArgs e)
        {
            lblText.BackColor = Color.FromArgb(55, 52, 66);            
        }

    }
}
