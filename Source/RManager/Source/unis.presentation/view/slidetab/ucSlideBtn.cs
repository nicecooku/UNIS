using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace unis.presentation.view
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
        [Description("ButtonText Text")]
        public ContentAlignment ButtonTextAlign
        {
            get { return lblText.TextAlign; }
            set { lblText.TextAlign = value; }
        }

        [Category("SlideButton")]
        [Description("ButtonText Text Size")]
        public float ButtonTextSize
        {
            get { return lblText.Font.Size; }
            set { lblText.Font = new System.Drawing.Font(this.Font.Name, value == 0 ? 5 : value, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129))); }
        }

        [Category("SlideButton")]
        [Description("ButtonText Text Color")]
        public Color ButtonTextColor { get; set; }

        [Category("SlideButton")]
        [Description("ButtonText Text Enter Color")]
        public Color ButtonTextEnterColor { get; set; }

        [Category("SlideButton")]
        [Description("ButtonText Text Down Color")]
        public Color ButtonTextDownColor { get; set; }

        bool isKeepPress;
        [Category("SlideButton")]
        [Description("ButtonText IsFixedColor")]
        public bool KeepPress
        {
            get { return isKeepPress; }
            set
            {
                isKeepPress = value;
                if (value)
                {
                    this.lblText.ForeColor = ButtonTextDownColor;
                    this.picIcon.BackgroundImage = ButtonDownImg;
                }
                else
                {
                    this.lblText.ForeColor = ButtonTextColor;
                    this.picIcon.BackgroundImage = ButtonUpImg;
                }
            }
        }

        [Category("SlideButton")]
        [Description("ButtonText Text Font")]
        public Font ButtonTextFont
        {
            get { return lblText.Font; }
            set { lblText.Font = new System.Drawing.Font(value.Name, lblText.Font.Size, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129))); }
        }

        /// <summary>
        /// 버튼 인덱스
        /// </summary>
        public int Index;

        private Color m_BackColor;

        public ucSlideBtn()
        {
            InitializeComponent();
            picIcon.BackgroundImage = ButtonImg;
        }

        private void ucSlideBtn_Load(object sender, EventArgs e)
        {
            m_BackColor = this.BackColor;
            if (!ButtonTextColor.IsEmpty)
                lblText.ForeColor = ButtonTextColor;

        }

        private void ucSlideBtn_MouseDown(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.FromArgb(135, 135, 135);
            if (!KeepPress)
            {
                this.picIcon.BackgroundImage = ButtonDownImg;                

                if (!ButtonTextDownColor.IsEmpty)
                    this.lblText.ForeColor = ButtonTextDownColor;
            }
        }

        private void ucSlideBtn_MouseUp(object sender, MouseEventArgs e)
        {
            this.BackColor = m_BackColor;
            if (!KeepPress)
            {
                this.picIcon.BackgroundImage = ButtonUpImg;                

                if (!ButtonTextColor.IsEmpty)
                    this.lblText.ForeColor = ButtonTextColor;
            }
        }

        private void lblText_MouseEnter(object sender, EventArgs e)
        {
            if (!KeepPress)
            {
                if (!ButtonTextEnterColor.IsEmpty )
                    this.lblText.ForeColor = ButtonTextEnterColor;
            }
            OnMouseEnter(e);
        }

        private void lblText_MouseLeave(object sender, EventArgs e)
        {
            if (!KeepPress)
            {
                if (!ButtonTextColor.IsEmpty)
                    this.lblText.ForeColor = ButtonTextColor;
            }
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

        private void ucSlideBtn_Resize(object sender, EventArgs e)
        {
            if (ButtonImg == null)
            {
                picIcon.Visible = false;
                if (this.Height < 40)
                {
                    lblText.Location = new Point(10, 5);
                    lblText.Size = new Size(this.Size.Width - 10, this.Height - 10);
                }
                else
                {
                    lblText.Location = new Point(16, 16);
                    lblText.Size = new Size(this.Size.Width - 16, 16);
                }
            }
            else
            {
                picIcon.Visible = true;
                lblText.Location = new Point(picIcon.Size.Width + 16, 16);
                lblText.Size = new Size(this.Size.Width - picIcon.Size.Width - 16, 16);
            }
        }




    }
}
