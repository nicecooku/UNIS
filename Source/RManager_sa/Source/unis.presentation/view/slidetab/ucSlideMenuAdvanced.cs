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
    public partial class ucSlideMenuAdvanced : UserControl
    {
        public delegate void onSubMenuClickDelegate(string text);
        public event onSubMenuClickDelegate onSubMenuClick;

        ucSlideSubBtn[] m_menuArr;
        ucSlideSubMenuBtn[] m_submenuArr;
        List<ucSlideSubMenuBtn> m_subMenuList;
        List<ucSlideSub2MenuBtn> m_sub2MenuList;
        int m_curActiveIdx = -1;
        int m_curSubIdx = -1;
        Thread m_movingThread;
        Thread m_moving2Thread;

        public ucSlideMenuAdvanced()
        {
            InitializeComponent();

            m_subMenuList = new List<ucSlideSubMenuBtn>();
            m_sub2MenuList = new List<ucSlideSub2MenuBtn>();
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

            foreach (ucSlideSub2MenuBtn item in m_sub2MenuList)
            {
                this.pnlMenuCtrl.Controls.Remove(item);
            }

            for (int imnu = 0; imnu < m_menuArr.Length; imnu++)
            {
                m_menuArr[imnu].Location = new Point(10, imnu * 34);
            }

            ToolStripMenuItem subItem = null;
            subItem = (ToolStripMenuItem)ctmMain.Items[btn.Index];
            if (subItem.DropDownItems.Count == 0)  // 하위 메뉴 없음 
            {
                if (onSubMenuClick != null)
                    onSubMenuClick(btn.Name);
                return;
            }

            if (m_curActiveIdx == btn.Index)
            {
                m_curActiveIdx = -1;
                m_curSubIdx = -1;
                return;
            }
            btn.KeepPress = true;
            m_curActiveIdx = btn.Index;

            //List<ucSlideSubBtn> addList = new List<ucSlideSubBtn>();
            
#if _UNIS_BASIC
            subItem = (ToolStripMenuItem)ctmMainBasic.Items[btn.Index];
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, (ctmMainBasic.Items.Count + subItem.DropDownItems.Count) * 34);
#else
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, (ctmMain.Items.Count + subItem.DropDownItems.Count) * 34);
#endif
            MovingCtrl(btn.Index + 1, subItem.DropDownItems.Count * 34);

            for (int i = 0; i < m_subMenuList.Count; i++) //기존꺼 삭제
            {
                m_subMenuList.RemoveAt(i);
            }
            m_submenuArr = new ucSlideSubMenuBtn[subItem.DropDownItems.Count];
            for (int i = 0; i < subItem.DropDownItems.Count; i++)
            {
                string strMenuText = subItem.DropDownItems[i].Text;
                ucSlideSubMenuBtn subBtn = CreateSubMenuButton(btn.Index + 1, i, strMenuText);
                subBtn.ButtonTextFont = Font;
                pnlMenuCtrl.Controls.Add(subBtn);
                m_subMenuList.Add(subBtn);
                
                m_submenuArr[i] = subBtn;
            }
           
        }

        void btnSub_Click(object sender, EventArgs e)
        {
            // 여기서 하위메뉴 추가
            ucSlideSubMenuBtn btn = sender as ucSlideSubMenuBtn;
            if (btn == null) return;

            //for (int i = 0; i < m_menuArr.Length; i++)
            //{
            //    m_menuArr[i].KeepPress = false;
            //}
            foreach (ucSlideSub2MenuBtn item in m_sub2MenuList)
            {
                this.pnlMenuCtrl.Controls.Remove(item);
            }

            if(m_curSubIdx > -1) // 하위 열려있으면
            {
                int nUpIdx = m_curActiveIdx + 1;

                
                for (int imnu = 0; imnu < m_submenuArr.Length; imnu++)
                {
                    m_submenuArr[imnu].Location = new Point(10, (nUpIdx + imnu) * 34);
                }

                for (int imnu = nUpIdx; imnu < m_menuArr.Length; imnu++)
                {
                    m_menuArr[imnu].Location = new Point(10, (m_submenuArr.Length + imnu) * 34);
                }
            }

            ToolStripMenuItem subItem = null;
            ToolStripMenuItem sub2Item = null;
            subItem = (ToolStripMenuItem)ctmMain.Items[m_curActiveIdx];
            sub2Item = (ToolStripMenuItem)subItem.DropDownItems[btn.Index];

            if (sub2Item.DropDownItems.Count == 0)   //하위메뉴 없음
            {
                if (onSubMenuClick != null)
                    onSubMenuClick(btn.Name);
                return;
            }

            if (m_curSubIdx == btn.Index)
            {
                m_curSubIdx = -1;
                return;
            }
            btn.KeepPress = true;
            m_curSubIdx = btn.Index;

            //List<ucSlideSubBtn> addList = new List<ucSlideSubBtn>();
            
#if _UNIS_BASIC
            subItem = (ToolStripMenuItem)ctmMainBasic.Items[btn.Index];
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, (ctmMainBasic.Items.Count + subItem.DropDownItems.Count) * 34);
#else
            pnlMenuCtrl.Size = new Size(pnlMenuCtrl.Size.Width, (ctmMain.Items.Count + subItem.DropDownItems.Count + sub2Item.DropDownItems.Count) * 34);
#endif
            MovingCtrl(m_curActiveIdx + 1, sub2Item.DropDownItems.Count * 34);
            Moving2Ctrl(m_curSubIdx + 1, sub2Item.DropDownItems.Count * 34);

            for (int i = 0; i < m_sub2MenuList.Count; i++) //기존꺼 삭제
            {
                m_sub2MenuList.RemoveAt(i);
            }
            for (int i = 0; i < sub2Item.DropDownItems.Count; i++)
            {
                string strMenuText = sub2Item.DropDownItems[i].Text;
                ucSlideSub2MenuBtn subBtn = CreateSub2MenuButton(m_curActiveIdx + m_curSubIdx + 2, i, strMenuText);
                subBtn.ButtonTextFont = Font;
                pnlMenuCtrl.Controls.Add(subBtn);
                m_sub2MenuList.Add(subBtn);
            }
           

        }

        void btnSub2_Click(object sender, EventArgs e)
        {
            // 

            ucSlideSub2MenuBtn btn = sender as ucSlideSub2MenuBtn;
            if (onSubMenuClick != null)
                onSubMenuClick(btn.Name);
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


        private ucSlideSubMenuBtn CreateSubMenuButton(int idx, int subIdx, string strMenuText)
        {
            ucSlideSubMenuBtn subBtn = new ucSlideSubMenuBtn();
            subBtn.Name = strMenuText;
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
            subBtn.Index = subIdx;  // 추가
            return subBtn;
        }

        private ucSlideSub2MenuBtn CreateSub2MenuButton(int idx, int subIdx, string strMenuText)
        {
            ucSlideSub2MenuBtn subBtn = new ucSlideSub2MenuBtn();
            subBtn.Name = strMenuText;
            subBtn.ButtonTextAlign = ContentAlignment.MiddleLeft;
            subBtn.ButtonTextSize = 9;
            subBtn.ButtonTextColor = Color.Blue;// Color.FromArgb(143, 68, 173);
            subBtn.ButtonText = MultiLanguage.GetText(strMenuText);

            //subBtn.BackColor = Color.FromArgb(51, 51, 51);
            subBtn.Size = new Size(this.Width - 10, 34); //(200, 34);
            subBtn.Location = new Point(10, (subIdx * 34) + (34 * idx));
            subBtn.Click += new EventHandler(btnSub2_Click);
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

        void Moving2Ctrl(int index, int height)
        {
            MovingInfo info = new MovingInfo();
            info.Index = index;
            info.Height = height;
            try { if (m_moving2Thread.IsAlive) m_moving2Thread.Abort(); }
            catch { }
            m_moving2Thread = new Thread(new ParameterizedThreadStart(Moving2));
            m_moving2Thread.Start(info);
        }

        void Moving2(object obj)
        {
            MovingInfo info = obj as MovingInfo;
            int iMoving = 0;
            while (iMoving < info.Height)
            {
                int nSpeed = iMoving / 3;
                if (nSpeed < 1) nSpeed = 1;
                else if (iMoving + nSpeed > info.Height)
                    nSpeed = info.Height - iMoving;

                for (int i = info.Index; i < m_submenuArr.Length; i++)  
                {
                    this.SafeInvoke(l => m_submenuArr[i].Location = new Point(10, m_submenuArr[i].Location.Y + nSpeed));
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
