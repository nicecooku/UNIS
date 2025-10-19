using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class CustomTabButton : UserControl
    {
        public Color m_topColor = Color.FromArgb(103, 103, 103);
        public Color m_topColorClick = Color.FromArgb(0, 178, 242);

        public Color m_backColor = Color.FromArgb(65, 65, 65);
        public Color m_backColorClick = Color.FromArgb(31, 31, 29);

        public Color m_textColor = Color.FromArgb(179, 179, 179);
        public Color m_textColorClick = Color.FromArgb(0, 177, 244);

        private Color TopColor;


        public Color TabSeparationColor { get; set; }


        public CustomTabButton()
        {
            InitializeComponent();
        }

        private void CustomTabButton_Load(object sender, EventArgs e)
        {
            //TopColor = m_topColor;
            //this.BackColor = m_backColor;

            IsClick = IsClick;
        }

        public string TabButtonText
        {
            get { return lblText.Text; }
            set { lblText.Text = value; }
        }

        bool isClick;
        public bool IsClick
        {
            get { return isClick; }
            set
            {
                isClick = value;
                if (value)
                {
                    TopColor = m_topColorClick;
                    this.BackColor = m_backColorClick;
                    lblText.ForeColor = m_textColorClick;
                    //lblText.Font = new System.Drawing.Font(this.Font.Name, 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
                }
                else
                {
                    TopColor = m_topColor;
                    this.BackColor = m_backColor;
                    lblText.ForeColor = m_textColor;
                    //lblText.Font = new System.Drawing.Font(this.Font.Name, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
                }
            }
        }

        private void ucTabButton_Paint(object sender, PaintEventArgs e)
        {
            Brush topBrush = new SolidBrush(TopColor);
            e.Graphics.FillRectangle(topBrush, new Rectangle(0, 0, this.Width, 2));

            if (TabSeparationColor != null)
            {
                Pen pen = new Pen(TabSeparationColor);
                e.Graphics.DrawLine(pen, this.Width - 1, (this.Height / 2) - (this.Height / 2 / 2), this.Width, this.Height + (this.Height / 2 / 2));
            }
        }

        private void lblText_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }   
        
    }
}
