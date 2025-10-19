using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class ImageButton : UserControl
    {
        [Category("ImageButton"), Description("Text ")]
        public string ButtonText
        {
            get { return lblText.Text; }
            set
            {
                lblText.Text = value;
            }
        }

        [Category("ImageButton"), Description("Show Scrollbar "), DefaultValue(true)]
        public Image ButtonImage
        {
            get { return picImg.Image; }
            set { picImg.Image = value; }
        }

        public ImageButton()
        {
            InitializeComponent();
        }

        private void ImageButton_Paint(object sender, PaintEventArgs e)
        {
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(227, 227, 227));
            Pen pen = new Pen(oSeparation1Brush);

            e.Graphics.DrawLine(pen, this.Width - 1, 0, this.Width - 1, this.Height);
            e.Graphics.DrawLine(pen, 0, this.Height - 1, this.Width, this.Height);
        }

        private void picImg_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void lblText_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void ImageButton_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(253, 253, 253);
        }

        private void ImageButton_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(243, 243, 243);
        }
    }
}
