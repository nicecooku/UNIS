/*
 * TDM_DATA_QEERY -> TDM_SEARCH_TERMINAL_DATA 추가 (인도 커스터마이징)
 * */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using unis.common;
using System.Threading;

namespace unis.presentation.view
{
    public partial class ucSlideMenu : UserControl
    {
        public delegate void onSubMenuClickDelegate(string text);
        public event onSubMenuClickDelegate onSubMenuClick;

        /// <summary>
        /// 메뉴
        /// </summary>
        ucSlideSubBtn[] m_menuArr;
        /// <summary>
        /// 메뉴1
        /// </summary>
        List<ucSlideSubMenuBtn> m_subMenuList;
        /// <summary>
        /// 메뉴2
        /// </summary>
        List<ucSlideSubMenu2Btn> m_subMenu2List;

        int m_curActiveBtn = -1;
        Thread m_movingThread;

        public ucSlideMenu()
        {
            InitializeComponent();

            m_subMenuList = new List<ucSlideSubMenuBtn>();
            pnlMenuCtrl.Size = this.Size;
            pnlMenuCtrl.Location = new Point(0, 0);

            pnlMenuCtrl.MouseWheel += MenuCtrl_MouseWheel;
        }

        public void InitControlText()
        {
            if (m_menuArr == null) return;
            for (int imnu = 0; imnu < m_menuArr.Length; imnu++)
            {
                m_menuArr[imnu].ButtonText = MultiLanguage.GetText(m_menuArr[imnu].Name);
            }
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            if (m_menuArr == null) return;
            for (int imnu = 0; imnu < m_menuArr.Length; imnu++)
            {
                m_menuArr[imnu].ButtonTextFont = font;
            }
        }

        private void ucSlideMenu_Load(object sender, EventArgs e)
        {
#if _UNIS_BASIC
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, ctmMainBasic.Items.Count * 34);

            m_menuArr = new ucSlideSubBtn[ctmMainBasic.Items.Count];
            for (int i = 0; i < ctmMainBasic.Items.Count; i++)
            {
                ToolStripItem item = ctmMainBasic.Items[i];
                ucSlideSubBtn btn = new ucSlideSubBtn();
                btn.Name = item.Text;
                btn.ButtonTextAlign = ContentAlignment.MiddleLeft;
                btn.ButtonTextSize = 11;
                btn.ButtonTextColor = Color.White; // Color.FromArgb(143, 68, 173);
                btn.ButtonTextDownColor = Color.FromArgb(163, 232, 17);
                btn.ButtonText = MultiLanguage.GetText(item.Text);
                btn.ButtonTextFont = Font;
                btn.BackColor = Color.FromArgb(33, 33, 33);
                btn.MouseWheel += MenuCtrl_MouseWheel;
                btn.Index = i;
                btn.Size = new Size(this.Width - 10, 34); //(200, 34);
                btn.Location = new Point(10, i * 34);
                btn.Click += new EventHandler(btn_Click);
                btn.MouseEnter += new EventHandler(btn_MouseEnter);
                btn.MouseLeave += new EventHandler(btn_MouseLeave);
                pnlMenuCtrl.Controls.Add(btn);
                m_menuArr[i] = btn;
            }
#else
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, ctmMain.Items.Count * 34);

            m_menuArr = new ucSlideSubBtn[ctmMain.Items.Count];
            for (int i = 0; i < ctmMain.Items.Count; i++)
            {
                ToolStripItem item = ctmMain.Items[i];
                ucSlideSubBtn btn = new ucSlideSubBtn();
                btn.Name = item.Text;
                btn.ButtonTextAlign = ContentAlignment.MiddleLeft;
                btn.ButtonTextSize = 11;
                btn.ButtonTextColor = Color.White; // Color.FromArgb(143, 68, 173);
                btn.ButtonTextDownColor = Color.FromArgb(163, 232, 17);
                btn.ButtonText = MultiLanguage.GetText(item.Text);
                btn.ButtonTextFont = Font;
                btn.BackColor = Color.FromArgb(33, 33, 33);
                btn.MouseWheel += MenuCtrl_MouseWheel;
                btn.Index = i;
                btn.Size = new Size(this.Width - 10, 34); //(200, 34);
                btn.Location = new Point(10, i * 34);
                btn.Click += new EventHandler(btn_Click);
                btn.MouseEnter += new EventHandler(btn_MouseEnter);
                btn.MouseLeave += new EventHandler(btn_MouseLeave);
                pnlMenuCtrl.Controls.Add(btn);
                m_menuArr[i] = btn;
            }
#endif
        }


        void btn_Click(object sender, EventArgs e)
        {
            ucSlideSubBtn btn = sender as ucSlideSubBtn;
            if (btn == null) return;

            for (int i = 0; i < m_menuArr.Length; i++)
            {
                m_menuArr[i].KeepPress = false;
            }

            foreach (ucSlideSubMenuBtn item in m_subMenuList)
            {
                this.pnlMenuCtrl.Controls.Remove(item);
            }

            for (int imnu = 0; imnu < m_menuArr.Length; imnu++)
            {
                m_menuArr[imnu].Location = new Point(10, imnu * 34);
            }

            if (m_curActiveBtn == btn.Index)
            {
                m_curActiveBtn = -1;
                return;
            }
            btn.KeepPress = true;
            m_curActiveBtn = btn.Index;

            //List<ucSlideSubBtn> addList = new List<ucSlideSubBtn>();
            ToolStripMenuItem subItem = null;

#if _UNIS_BASIC
            subItem = (ToolStripMenuItem)ctmMainBasic.Items[btn.Index];
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, (ctmMainBasic.Items.Count + subItem.DropDownItems.Count) * 34);
#else

            subItem = (ToolStripMenuItem)ctmMain.Items[btn.Index];

            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, (ctmMain.Items.Count + subItem.DropDownItems.Count) * 34);
#endif
            MovingCtrl(btn.Index + 1, subItem.DropDownItems.Count * 34);
            for (int i = 0; i < subItem.DropDownItems.Count; i++)
            {
                string strMenuText = subItem.DropDownItems[i].Text;
                ucSlideSubMenuBtn subBtn = CreateSubMenuButton(btn.Index + 1, i, strMenuText, (ToolStripMenuItem)subItem.DropDownItems[i]);
                subBtn.ButtonTextFont = Font;
                pnlMenuCtrl.Controls.Add(subBtn);
                m_subMenuList.Add(subBtn);
            }
        }

        void btnSub_Click(object sender, EventArgs e)
        {
            ucSlideSubMenuBtn btn = sender as ucSlideSubMenuBtn;
            if (btn == null) return;

            if (btn.SubItem.DropDownItems.Count > 0) // 하위 메뉴 있음
            {
                //TODO 하위 메뉴 구현
            }
            else
            {
                if (onSubMenuClick != null)
                    onSubMenuClick(btn.Name);
            }
        }

        private void btnTop_Click(object sender, EventArgs e)
        {
            if (pnlMenuCtrl.Location.Y + 20 > 0)
                pnlMenuCtrl.Location = new Point(0, 0);
            else
                pnlMenuCtrl.Location = new Point(0, pnlMenuCtrl.Location.Y + 20);

            if (pnlMenuCtrl.Location.Y == 0)
                btnTop.Visible = false;

            if (this.Size.Height < pnlMenuCtrl.Size.Height)
                btnDown.Visible = true;
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            btnTop.Visible = true;

            if (this.Size.Height > pnlMenuCtrl.Size.Height + pnlMenuCtrl.Location.Y)
                btnDown.Visible = false;
            else
            {
                pnlMenuCtrl.Location = new Point(0, pnlMenuCtrl.Location.Y - 20);
            }
        }


        private ucSlideSubMenuBtn CreateSubMenuButton(int idx, int subIdx, string strMenuText, ToolStripMenuItem subItem)
        {
            ucSlideSubMenuBtn subBtn = new ucSlideSubMenuBtn();
            subBtn.Index = subIdx;
            subBtn.Name = strMenuText;
            subBtn.SubItem = subItem;
            subBtn.ButtonTextAlign = ContentAlignment.MiddleLeft;
            subBtn.ButtonTextSize = 9;
            subBtn.ButtonTextColor = Color.White;// Color.FromArgb(143, 68, 173);
            subBtn.ButtonText = MultiLanguage.GetText(strMenuText);

            //subBtn.BackColor = Color.FromArgb(51, 51, 51);
            subBtn.Size = new Size(this.Width - 10, 34); //(200, 34);
            subBtn.Location = new Point(10, (subIdx * 34) + (34 * idx));
            subBtn.Click += new EventHandler(btnSub_Click);
            subBtn.MouseEnter += new EventHandler(btn_MouseEnter);
            subBtn.MouseLeave += new EventHandler(btn_MouseLeave);
            return subBtn;
        }

        class MovingInfo
        {
            public int Index { get; set; }
            public int Height { get; set; }
        }

        void MovingCtrl(int index, int height)
        {
            MovingInfo info = new MovingInfo();
            info.Index = index;
            info.Height = height;
            try { if (m_movingThread.IsAlive) m_movingThread.Abort(); }
            catch { }
            m_movingThread = new Thread(new ParameterizedThreadStart(Moving));
            m_movingThread.Start(info);
        }

        void Moving(object obj)
        {
            MovingInfo info = obj as MovingInfo;
            int iMoving = 0;
            while (iMoving < info.Height)
            {
                int nSpeed = iMoving / 3;
                if (nSpeed < 1) nSpeed = 1;
                else if (iMoving + nSpeed > info.Height)
                    nSpeed = info.Height - iMoving;

                for (int i = info.Index; i < m_menuArr.Length; i++)
                {
                    this.SafeInvoke(l => m_menuArr[i].Location = new Point(10, m_menuArr[i].Location.Y + nSpeed));
                }

                iMoving += nSpeed;
                Thread.Sleep(1);
            }
        }

        void MenuCtrl_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
            {
                if (pnlMenuCtrl.Location.Y + 10 > 0)
                {
                    btnTop.Visible = false;
                    pnlMenuCtrl.Location = new Point(0, 0);
                }
                else
                    pnlMenuCtrl.Location = new Point(0, pnlMenuCtrl.Location.Y + 10);

                if (this.Size.Height < pnlMenuCtrl.Size.Height)
                    btnDown.Visible = true;
            }
            else
            {
                if (this.Size.Height > pnlMenuCtrl.Size.Height + pnlMenuCtrl.Location.Y)
                    btnDown.Visible = false;
                else
                {
                    btnTop.Visible = true;
                    pnlMenuCtrl.Location = new Point(0, pnlMenuCtrl.Location.Y - 10);
                }
            }
        }

        void btn_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
        }

        void btn_MouseLeave(object sender, EventArgs e)
        {
            OnMouseLeave(e);
        }

        private void btnTop_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
        }

        private void btnTop_MouseLeave(object sender, EventArgs e)
        {
            OnMouseLeave(e);
        }

        private void btnDown_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
        }

        private void btnDown_MouseLeave(object sender, EventArgs e)
        {
            OnMouseLeave(e);
        }

        private void ucSlideMenu_Resize(object sender, EventArgs e)
        {
            if (this.Size.Height < pnlMenuCtrl.Size.Height)
            {
                btnDown.Visible = true;
                btnDown.BringToFront();
            }
            else
            {
                btnDown.Visible = false;
                pnlMenuCtrl.Location = new Point(0, 0);
            }
        }

        private void pnlMenuCtrl_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
        }

        private void pnlMenuCtrl_MouseLeave(object sender, EventArgs e)
        {
            OnMouseLeave(e);
        }











    }
}
