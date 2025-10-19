/*
 * 2015-06-10 created by kyc
 * 
 * */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class CustomTabControl : UserControl
    {
        public delegate void ClickTabDelegate(int index, string name);
        public event ClickTabDelegate onClickTab;

        public delegate void SelectedIndexChangedEvent(int index, string name);
        public event SelectedIndexChangedEvent SelectedIndexChanged;

        private List<Control> m_items = new List<Control>();

        private int m_selectedIndex;

        public CustomTabControl()
        {
            InitializeComponent();

            m_selectedIndex = -1;
        }

        [Category("CustomTabControl")]
        [Description("Tab Items")]
        public CustomTabButton[] Tabs
        {
            get;
            set;
        }

        [Category("CustomTabControl")]
        [Description("Tab Height")]
        public int TabHeight
        {
            get { return pnlTabMenu.Height; }
            set { pnlTabMenu.Height = value; }
        }

        int m_tabWidth = 125;
        [Category("CustomTabControl")]
        [Description("Tab Width")]
        public int TabWidth
        {
            get { return m_tabWidth; }
            set { m_tabWidth = value; }
        }

        [Category("CustomTabControl")]
        [Description("탭 배경 색상")]
        public Color TabColor
        {
            get { return this.pnlMain.BackColor; }
            set
            {
                this.pnlMain.BackColor = value;
                this.pnlBottom.BackColor = value;
            }
        }

        // Tab Page Button      
        Color m_topColor = Color.FromArgb(103, 103, 103);
        [Category("CustomTabControl")]
        [Description("탭버튼 상단 기본 색상")]
        public Color TabColor_TopColor
        {
            get { return m_topColor; }
            set { m_topColor = value; }
        }

        Color m_topColorClick = Color.FromArgb(0, 178, 242);
        [Category("CustomTabControl")]
        [Description("탭버튼 상단 클릭 색상 ")]
        public Color TabColor_TopColorClick
        {
            get { return m_topColorClick; }
            set { m_topColorClick = value; }
        }

        Color m_backColor = Color.FromArgb(65, 65, 65);
        [Category("CustomTabControl")]
        [Description("탭버튼 배경 색상")]
        public Color TabColor_BackColor
        {
            get { return m_backColor; }
            set { m_backColor = value; }
        }

        Color m_backColorClick = Color.FromArgb(31, 31, 29);
        [Category("CustomTabControl")]
        [Description("탭버튼 배경 클릭 색상")]
        public Color TabColor_BackColorClick
        {
            get { return m_backColorClick; }
            set { m_backColorClick = value; }
        }

        Color m_textColor = Color.FromArgb(179, 179, 179);
        [Category("CustomTabControl")]
        [Description("탭버튼 텍스트 색상")]
        public Color TabColor_textColor
        {
            get { return m_textColor; }
            set { m_textColor = value; }
        }

        Color m_textColorClick = Color.FromArgb(0, 177, 244);
        [Category("CustomTabControl")]
        [Description("탭버튼 배경 클릭 색상")]
        public Color TabColor_textColorClick
        {
            get { return m_textColorClick; }
            set { m_textColorClick = value; }
        }

        [Category("CustomTabControl")]
        [Description("탭버튼 분리 색상")]
        public Color TabSeparationColor
        {
            get;
            set;
        }
        //


        //public Control.ControlCollection Items
        //{
        //    get { return pnlMain.Controls; }
        //}
        public List<Control> Items
        {
            get { return m_items; }
        }

        public Size ControlSize
        {
            get { return pnlMain.Size; }
        }

        public void Text(int index, string text)
        {
            if (Tabs.Length > index)
                Tabs[index].TabButtonText = text;
        }

        public int SelectedIndex
        {
            get { return m_selectedIndex; }
            set
            {
                if (Tabs != null && Tabs.Length > value)
                    SelectedTabIndex(value);
            }
        }


        private void CustomTabControl_Load(object sender, EventArgs e)
        {
            if (Tabs != null && Tabs.Length > 0)
            {
                for (int i = 0; i < Tabs.Length; i++)
                {
                    Tabs[i].Tag = i;
                    Tabs[i].Size = new Size(m_tabWidth, pnlTabMenu.Height);
                    Tabs[i].m_topColor = m_topColor;
                    Tabs[i].m_topColorClick = m_topColorClick;

                    Tabs[i].m_backColor = m_backColor;
                    Tabs[i].m_backColorClick = m_backColorClick;

                    Tabs[i].m_textColor = m_textColor;
                    Tabs[i].m_textColorClick = m_textColorClick;

                    Tabs[i].TabSeparationColor = TabSeparationColor;

                    if (i == 0)
                    {
                        Tabs[i].Location = new Point(0, 0);
                        //Tabs[i].IsClick = true;
                    }
                    else
                        Tabs[i].Location = new Point(Tabs[i - 1].Location.X + Tabs[i - 1].Width, 0);

                    if (Tabs[i].IsClick)
                    { m_selectedIndex = i; }

                    Tabs[i].Click += new EventHandler(CustomTabControl_Click);

                    pnlTabMenu.Controls.Add(Tabs[i]);
                }
            }
        }

        void CustomTabControl_Click(object sender, EventArgs e)
        {
            CustomTabButton ctr = sender as CustomTabButton;
            int idx = (int)ctr.Tag;
            SelectedTabIndex(idx);

            if (ctr == null) return;
            if (onClickTab != null)
                onClickTab(idx, ctr.TabButtonText);

            if (SelectedIndexChanged != null && m_selectedIndex != idx)
            {
                m_selectedIndex = idx;
                SelectedIndexChanged(idx, ctr.TabButtonText);
            }


        }

        private void SelectedTabIndex(int idx)
        {
            //for (int i = 0; i < Tabs.Length; i++)
            //{
            //    if (idx == i)
            //    {
            //        Tabs[i].IsClick = true;
            //        if (pnlMain.Controls.Count > i) pnlMain.Controls[i].Visible = true;
            //    }
            //    else
            //    {
            //        Tabs[i].IsClick = false;
            //        if (pnlMain.Controls.Count > i) pnlMain.Controls[i].Visible = false;
            //    }
            //}

            if (m_items.Count > idx)
            {
                //pnlMain.Controls.Clear();                
                pnlMain.Controls.Add(m_items[idx]);
                if (pnlMain.Controls.Count > 1) pnlMain.Controls.RemoveAt(0);
            }


            for (int i = 0; i < Tabs.Length; i++)
            {
                if (idx == i)
                {
                    Tabs[i].IsClick = true;

                }
                else
                {
                    Tabs[i].IsClick = false;
                }
            }
        }


    }
}
