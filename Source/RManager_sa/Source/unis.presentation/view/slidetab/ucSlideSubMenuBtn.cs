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
    public partial class ucSlideSubMenuBtn : UserControl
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
                    this.picIcon.BackgroundImage = ButtonImg;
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

        public ucSlideSubMenuBtn()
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
            this.picIcon.BackgroundImage = ButtonDownImg;
            this.BackColor = Color.FromArgb(114, 81, 162);

            if (!ButtonTextDownColor.IsEmpty)
                this.lblText.ForeColor = ButtonTextDownColor;
        }

        private void ucSlideBtn_MouseUp(object sender, MouseEventArgs e)
        {
            this.picIcon.BackgroundImage = ButtonUpImg;
            this.BackColor = m_BackColor;

            if (!ButtonTextColor.IsEmpty)
                this.lblText.ForeColor = ButtonTextColor;
        }

        private void lblText_MouseEnter(object sender, EventArgs e)
        {
            if (!ButtonTextEnterColor.IsEmpty)
                this.lblText.ForeColor = ButtonTextEnterColor;
            OnMouseEnter(e);
        }

        private void lblText_MouseLeave(object sender, EventArgs e)
        {
            if (!ButtonTextColor.IsEmpty)
                this.lblText.ForeColor = ButtonTextColor;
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
            System.Drawing.Pen myPen1 = new System.Drawing.Pen(System.Drawing.Color.FromArgb(130, 130, 130), 1);
            System.Drawing.Pen myPen2 = new System.Drawing.Pen(System.Drawing.Color.FromArgb(113, 113, 113), 1);
            Rectangle[] rect1 = new Rectangle[1];
            rect1[0] = new Rectangle(0, 0, this.Width - 2, this.Height - 2);
            Rectangle[] rect2 = new Rectangle[1];
            rect2[0] = new Rectangle(1, 1, this.Width - 3, this.Height - 3);
            e.Graphics.DrawRectangles(myPen1, rect1);
            e.Graphics.DrawRectangles(myPen2, rect2);

            System.Drawing.Pen bottomPen1 = new System.Drawing.Pen(System.Drawing.Color.FromArgb(87, 87, 87));
            System.Drawing.Pen bottomPen2 = new System.Drawing.Pen(System.Drawing.Color.FromArgb(57, 57, 57)); //86, 86, 86));            
            System.Drawing.Pen bottomPen3 = new System.Drawing.Pen(System.Drawing.Color.FromArgb(71, 71, 71));
            e.Graphics.DrawLine(bottomPen1, 0, this.Height - 3, this.Width, this.Height - 3);
            e.Graphics.DrawLine(bottomPen2, 0, this.Height - 2, this.Width, this.Height - 2);
            e.Graphics.DrawLine(bottomPen3, 0, this.Height - 1, this.Width, this.Height - 1);

            myPen1.Dispose();
            myPen2.Dispose();
            bottomPen1.Dispose();
            bottomPen2.Dispose();
            bottomPen3.Dispose();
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
