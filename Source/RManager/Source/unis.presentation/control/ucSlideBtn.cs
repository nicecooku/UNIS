using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace unis.presentation
{
    public partial class ucSlideBtn : UserControl
    {
        [Category("SlideButton")]
        [Description("Button Down Image")]
        public Image ButtonDownImg { get; set; }

        [Category("SlideButton")]
        [Description("Button Up Image")]
        public Image ButtonUpImg { get; set; }

        [Category("SlideButton")]
        [Description("Button Image")]
        public Image ButtonImg
        {
            get { return picIcon.BackgroundImage; }
            set { picIcon.BackgroundImage = value; }
        }

        [Category("SlideButton")]
        [Description("ButtonText Text")]
        public string ButtonText
        {
            get { return lblText.Text; }
            set { lblText.Text = value; }
        }

        [Category("SlideButton")]
        [Description("ButtonText Text Size")]
        public int ButtonTextSize { get; set; }

        [Category("SlideButton")]
        [Description("ButtonText Text Color")]
        public Color ButtonTextColor { get; set; }

        [Category("SlideButton")]
        [Description("ButtonText Text Enter Color")]
        public Color ButtonTextEnterColor { get; set; }

        [Category("SlideButton")]
        [Description("ButtonText Text Down Color")]
        public Color ButtonTextDownColor { get; set; }

        public ucSlideBtn()
        {
            InitializeComponent();
            picIcon.BackgroundImage = ButtonImg;
        }

        private void ucSlideBtn_MouseDown(object sender, MouseEventArgs e)
        {
            this.picIcon.BackgroundImage = ButtonDownImg;
            this.BackColor = Color.FromArgb(135, 135, 135);
            lblText.ForeColor = ButtonTextDownColor;
        }

        private void ucSlideBtn_MouseUp(object sender, MouseEventArgs e)
        {
            this.picIcon.BackgroundImage = ButtonUpImg;
            this.BackColor = Color.FromArgb(61, 61, 61);
        }

        private void lblText_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
            lblText.ForeColor = ButtonTextEnterColor;
        }

        private void lblText_MouseLeave(object sender, EventArgs e)
        {
            OnMouseLeave(e);
        }

        private void lblText_MouseClick(object sender, MouseEventArgs e)
        {
            OnMouseClick(e);

        }

        private void picIcon_MouseClick(object sender, MouseEventArgs e)
        {
            OnMouseClick(e);
        }

        private void picIcon_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
        }



        private void picIcon_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void lblText_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void ucSlideBtn_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Pen myPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(86, 86, 86));
            //e.Graphics.DrawLine(myPen, 0, 0, this.Width, 0);
            e.Graphics.DrawLine(myPen, 0, this.Height - 1, this.Width, this.Height - 1);
            myPen.Dispose();
        }
    }
}
