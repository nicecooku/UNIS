using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace unis.presentation.view.menu.wiegand
{
    public partial class ucWgSetField : UserControl
    {
        public delegate void UpdateDelegate(WgFieldType type, int idx);
        public event UpdateDelegate onClick;

        private bool m_isEnter = false;

        //[Category("Wiegand Set Field")]
        //[Description("Text")]
        //public new string Text { get; set; }

        public enum WgClassType
        {
            Field,
            Parity,
        }

        public enum WgFieldType
        {
            None,
            SiteCode,
            Data,
            Fixed0,
            Fixed1,
            OddParity,
            EventParity,

            Unused,
            CardData1,
            CardData2,
            CardData3,
            CardData4,
            CardData5,
        }      

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (this.Enabled)
            {
                FieldType = FieldType;
            }
            else
                this.BackColor = Color.FromArgb(233, 233, 233);
        }

        public ucWgSetField()
        {
            InitializeComponent();
        }

        public WgClassType ClassType { get; set; }

        private WgFieldType m_fieldType;
        /// <summary>
        /// 위겐드 필드 타입
        /// </summary>
        public WgFieldType FieldType
        {
            get { return m_fieldType; }
            set
            {
                m_fieldType = value;
                switch (value)
                {
                    case WgFieldType.SiteCode:
                        this.BackColor = Color.FromArgb(128, 255, 255);
                        Text = "S";
                        break;
                    case WgFieldType.Data:
                        this.BackColor = Color.FromArgb(255, 255, 128);
                        Text = "D";
                        break;
                    case WgFieldType.Fixed0:
                        this.BackColor = Color.FromArgb(255, 255, 255);
                        Text = "0";
                        break;
                    case WgFieldType.Fixed1:
                        this.BackColor = Color.FromArgb(255, 255, 255);
                        Text = "1";
                        break;
                    case WgFieldType.OddParity:
                        this.BackColor = Color.FromArgb(185, 255, 185);
                        Text = "O";
                        break;
                    case WgFieldType.EventParity:
                        this.BackColor = Color.FromArgb(185, 185, 255);
                        Text = "E";
                        break;
                    case WgFieldType.Unused:
                        this.BackColor = Color.FromArgb(255, 255, 255);
                        Text = "";
                        break;
                    case WgFieldType.CardData1:
                        this.BackColor = Color.FromArgb(255, 255, 128);
                        Text = "1";
                        break;
                    case WgFieldType.CardData2:
                        this.BackColor = Color.FromArgb(255, 255, 128);
                        Text = "2";
                        break;
                    case WgFieldType.CardData3:
                        this.BackColor = Color.FromArgb(255, 255, 128);
                        Text = "3";
                        break;
                    case WgFieldType.CardData4:
                        this.BackColor = Color.FromArgb(255, 255, 128);
                        Text = "4";
                        break;
                    case WgFieldType.CardData5:
                        this.BackColor = Color.FromArgb(255, 255, 128);
                        Text = "5";
                        break;
                    case WgFieldType.None:
                    //this.BackColor = Color.FromArgb(230, 230, 230);
                    //Text = "";
                    //break;
                    default:
                        Text = "";
                        this.BackColor = Color.FromArgb(255, 255, 255);
                        break;
                }

                if (!this.Enabled)
                    this.BackColor = Color.FromArgb(233, 233, 233);

                this.Refresh();
            }
        }

        public int FieldIndex { get; set; }

        /// <summary>
        /// 현재 선택되어 있는지 확인
        /// </summary>
        public bool IsSelected { get; set; }
        public bool IsChecked { get; set; }

        public byte[] ParityBuff { get; set; }

        public void SetValue()
        {

        }

        public void InitControl()
        {
            IsSelected = false;
        }

        private void ucWgSetField_Click(object sender, EventArgs e)
        {
            IsSelected = true;
            this.Refresh();

            if (onClick != null)
                onClick(FieldType, FieldIndex);
        }

        private void ucWgSetField_MouseEnter(object sender, EventArgs e)
        {
            m_isEnter = true;
            this.Refresh();
        }

        private void ucWgSetField_MouseLeave(object sender, EventArgs e)
        {
            m_isEnter = false;
            this.Refresh();
        }

        private void ucWgFieldType_Paint(object sender, PaintEventArgs e)
        {
            //Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(10, 10, 10));
            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(0, this.Width, 0, 1));

            Pen p;

            if (IsSelected)
            {
                p = new Pen(Color.FromArgb(255, 0, 0), 2);
            }
            else
            {
                if (m_isEnter)
                    p = new Pen(Color.FromArgb(0, 255, 0), 1);
                else
                {
                    if (this.Enabled)
                        p = new Pen(Color.FromArgb(0, 0, 0), 1);
                    else
                        p = new Pen(Color.FromArgb(110, 110, 110), 1);
                }
            }

            e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);

            if (ClassType == WgClassType.Field)
                e.Graphics.DrawString(Text, this.Font, p.Brush, 1, 2);
            else if (ClassType == WgClassType.Parity)
            {
                if (IsChecked)
                    Text = "V";
                else
                    Text = "";
                e.Graphics.DrawString(Text, this.Font, p.Brush, 1, 2);
            }
        }




    }
}
