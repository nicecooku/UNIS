using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.access.wizard
{
    public partial class WizardAccessFm : BasicStyleFm
    {
        // AccessTime
        public delegate void AccessTimeDelegate(string code, string name);
        public event AccessTimeDelegate onAccessTimeUpdate;
        // AccessArea
        public delegate void AccessAreaDelegate(string code, string name, string remark);
        public event AccessAreaDelegate onAccesAreaUpdate;
        // AcessGroup
        public delegate void AccessGroupDelegate(string code, string name, string remark);
        public event AccessGroupDelegate onAccessGroupUpdate;


        ucSetAccTerminal m_accTerminal;
        ucSetTimezone m_timezone;
        ucSetAccTime m_accTime;
        ucSetAccGroup m_accGroupName;
        ucFinish m_finish;
        Control[] m_pages;
        //int m_pageIndex;

        SelectedPageIndex m_pageIndex;
        enum SelectedPageIndex : int
        {
            SetAccTerminal = 0,
            SetTimezone,
            SetAccTime,
            SetAccGroup,
            Finish
        }

        AccGroupList m_accGroups;
        AccGroup m_accGroup;


        public WizardAccessFm()
        {
            InitializeComponent();

            m_accTerminal = new ucSetAccTerminal();
            m_timezone = new ucSetTimezone();
            m_accTime = new ucSetAccTime();
            m_accGroupName = new ucSetAccGroup();
            m_finish = new ucFinish();
            m_finish.onAddNew += m_finish_onAddNew;

            m_pages = new Control[5] { m_accTerminal, m_timezone, m_accTime, m_accGroupName, m_finish };
            for (int i = 0; i < m_pages.Length; i++)
            {
                m_pages[i].Hide();
                m_pages[i].Dock = DockStyle.Fill;
                pnlPage.Controls.Add(m_pages[i]);
            }
            m_pageIndex = 0;
            showPage(0);

            btnBefore.Enabled = false;


            m_accTerminal.InitData();
            m_timezone.InitData();
            m_accTime.InitData();
            m_accGroupName.InitData();
            m_finish.InitData();


            m_accGroup = new AccGroup();
            m_accGroups = new AccGroupList();

        }


        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_WIZARD_ACCESS);

            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);
            btnBefore.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PREV);
            btnNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NEXT);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblTree1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_TERMINAL);
            lblTree2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);
            lblTree3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME);
            lblTree4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            lblTree5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_ACCTERMINAL);
            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_STEP1);

            m_accTerminal.InitControlText();
            m_timezone.InitControlText();
            m_accTime.InitControlText();
            m_accGroupName.InitControlText();
            m_finish.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();

            btnBefore.Font = Font;
            btnNext.Font = Font;
            btnFinish.Font = Font;
            btnCancel.Font = Font;

            m_accTerminal.InitFont(Font);
            m_timezone.InitFont(Font);
            m_accTime.InitFont(Font);
            m_accGroupName.InitFont(Font);
            m_finish.InitFont(Font);
        }

        void showPage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pageIndex = (SelectedPageIndex)i;
            m_pages[i].Show();
        }

        void hidePage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pages[i].Hide();
        }

        private void btnBefore_Click(object sender, EventArgs e)
        {
            int nindex = (int)m_pageIndex;
            hidePage(nindex);
            nindex--;
            showPage(nindex);
            m_pageIndex = (SelectedPageIndex)nindex;
            UpdateMessage();
            switch (m_pageIndex)
            {
                case SelectedPageIndex.SetAccTerminal:
                    {
                        btnBefore.Enabled = false;

                    }
                    break;
                case SelectedPageIndex.SetAccGroup:
                    {
                        btnFinish.Visible = false;
                        btnNext.Enabled = true;
                    }
                    break;

            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            switch (m_pageIndex)
            {
                case SelectedPageIndex.SetAccTerminal:
                    {
                        if (m_accTerminal.lsvTerminal.CheckedItems.Count < 1)
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECTTERMINAL), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    break;
                case SelectedPageIndex.SetAccGroup:
                    {
                        if (string.IsNullOrEmpty(m_accGroupName.txtAccName.Text))
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ENTER_ACCGROUPNAME), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (string.IsNullOrEmpty(m_accGroupName.txtAccTime.Text) && m_accGroupName.txtAccTime.Text.Contains("-"))
                        {
                            return;
                        }
                        if (string.IsNullOrEmpty(m_accGroupName.txtAccArea.Text) && m_accGroupName.txtAccArea.Text.Contains("-"))
                        {
                            return;
                        }
                        if (string.IsNullOrEmpty(m_accGroupName.txtAccGroup.Text) && m_accGroupName.txtAccGroup.Text.Contains("-"))
                        {
                            return;
                        }

                    }
                    break;
            }

            int nindex = (int)m_pageIndex;
            hidePage(nindex);
            nindex++;
            showPage(nindex);
            m_pageIndex = (SelectedPageIndex)nindex;
            UpdateMessage();
            switch (m_pageIndex)
            {
                case SelectedPageIndex.SetAccTerminal:
                    {

                    }
                    break;
                case SelectedPageIndex.SetTimezone:
                    {
                        m_accGroup.AccTerminals = m_accTerminal.GetCheckTerminals();

                        btnBefore.Enabled = true;
                    }
                    break;
                case SelectedPageIndex.SetAccTime:
                    {

                    }
                    break;
                case SelectedPageIndex.SetAccGroup:
                    {
                        m_accGroup.AccTime = m_accTime.GetAccTime();
                        if (!m_accGroupName.SetAccInfo(m_accGroup, m_accGroups.Count + 1))
                        {
                            this.Close();
                        }
                    }
                    break;
                case SelectedPageIndex.Finish:
                    {
                        btnNext.Enabled = false;
                        btnFinish.Visible = true;


                        m_accGroup.Code = m_accGroupName.m_accGroupCode;
                        m_accGroup.Name = m_accGroupName.txtAccName.Text;
                        m_accGroup.AccTimeCode = m_accGroupName.txtAccTime.Text;
                        m_accGroup.AccAreaCode = m_accGroupName.txtAccArea.Text;
                        m_accGroup.AccGroupCode = m_accGroupName.txtAccGroup.Text;


                        m_accGroups.Add(m_accGroup);

                        m_finish.SetAccGroupList(m_accGroups);


                    }
                    break;
                default:
                    break;
            }
        }

        private void UpdateMessage()
        {
            Font fnt = new Font(this.Font, FontStyle.Bold);
            lblTree1.Font = base.Font;
            lblTree2.Font = base.Font;
            lblTree3.Font = base.Font;
            lblTree4.Font = base.Font;

            if (m_pageIndex == 0)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_1;
                lblTree1.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_ACCTERMINAL);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_STEP1);
            }
            else if (m_pageIndex == SelectedPageIndex.SetTimezone)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_2;
                lblTree2.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_STEP2);
            }
            else if (m_pageIndex == SelectedPageIndex.SetAccTime)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_3;
                lblTree3.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_STEP3);
            }
            else if (m_pageIndex == SelectedPageIndex.SetAccGroup)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_4;
                lblTree4.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_STEP4);
            }
            else if (m_pageIndex == SelectedPageIndex.Finish)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_5;
                lblTree5.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_STEP5);
            }
        }

        void m_finish_onAddNew()
        {
            int nindex = (int)m_pageIndex;
            hidePage(nindex);

            showPage(0);
            m_pageIndex = (SelectedPageIndex)0;
            UpdateMessage();

            btnBefore.Enabled = false;
            btnNext.Enabled = true;
            btnFinish.Visible = false;

            m_accTerminal.InitData();
            m_timezone.InitData();
            m_accTime.InitData();
            m_accGroupName.InitData();
            m_finish.InitData();

            m_accGroup = new AccGroup();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            foreach (AccGroup item in m_accGroups.Gets())
            {
                //string strCode = string.Format("W{0}", item.Code);

                string strCode, strName;
                string[] strArr = item.AccTimeCode.Split('-');
                strCode = strArr[0].Trim();
                strName = strArr[1].Trim();
                if (strCode != "0000")
                    RegAccessTime(strCode, strName, item.AccTime);

                strArr = item.AccAreaCode.Split('-');
                strCode = strArr[0].Trim();
                strName = strArr[1].Trim();
                RegAccessArea(strCode, strName, item.AccTimeCode, item.AccTerminals);

                strArr = item.AccGroupCode.Split('-');
                strCode = strArr[0].Trim();
                strName = strArr[1].Trim();
                RegAccessGroup(strCode, strName);

                //단말기 사용자 동기화 처리는 사용자 배치에서                
                //if (SystemConfig.ServerConfig.Gerneral.autodown == 1)
                //{
                //    DBFunction dbFunc = new DBFunction();
                //    foreach (Terminal terminal in item.AccTerminals.GetTerminals())
                //    {
                //        dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_MODIFY, terminal.ID, "", "");
                //    }
                //}
            }

            if (m_finish.chkSetTerminal.Checked)
            {
                SyncTerminalFm syncTerminal = new SyncTerminalFm();
                syncTerminal.m_SendType = SocketManager.CMD.SEND_ACCESSINFO;
                syncTerminal.ShowDialog(this);
            }
            if (m_finish.chkSetUser.Checked)
            {
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.UserBatch);

                //SetUserBatchFm dlg = new SetUserBatchFm();
                //dlg.ShowDialog(this);
            }

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST));
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private bool RegAccessTime(string code, string name, AccTime accTime)
        {
            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            int d_flag = 1;
            string strRemark = "";

            string strCode = code;
            string strName = name;

            string strtimezonecode1 = accTime.Sun;
            string strtimezonecode2 = accTime.Mon;
            string strtimezonecode3 = accTime.Tue;
            string strtimezonecode4 = accTime.Wed;
            string strtimezonecode5 = accTime.Thu;
            string strtimezonecode6 = accTime.Fri;
            string strtimezonecode7 = accTime.Sat;
            string strtimezonecode8 = accTime.Hol;
            string strholidaygroup = accTime.HolGroup;

            string strQ;
            strQ = string.Format("where C_Code = '{0}'", strCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessTime", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

            bool isInsert =false;
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessTime", 12, strQ,
                    "C_Name", UDBClient.DefColType.COL_CHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, 4,
                    "C_Holiday", UDBClient.DefColType.COL_CHAR, strholidaygroup, Common.GetLength(strholidaygroup),
                    "C_Sun", UDBClient.DefColType.COL_CHAR, strtimezonecode1, Common.GetLength(strtimezonecode1),
                    "C_Mon", UDBClient.DefColType.COL_CHAR, strtimezonecode2, Common.GetLength(strtimezonecode2),
                    "C_The", UDBClient.DefColType.COL_CHAR, strtimezonecode3, Common.GetLength(strtimezonecode3),
                    "C_Wed", UDBClient.DefColType.COL_CHAR, strtimezonecode4, Common.GetLength(strtimezonecode4),
                    "C_Thu", UDBClient.DefColType.COL_CHAR, strtimezonecode5, Common.GetLength(strtimezonecode5),
                    "C_Fri", UDBClient.DefColType.COL_CHAR, strtimezonecode6, Common.GetLength(strtimezonecode6),
                    "C_Sat", UDBClient.DefColType.COL_CHAR, strtimezonecode7, Common.GetLength(strtimezonecode7),
                    "C_Hol", UDBClient.DefColType.COL_CHAR, strtimezonecode8, Common.GetLength(strtimezonecode8),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }
            else
            {
                //Insert
                isInsert = true;
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessTime", 13,
                    "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_CHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, 4,
                    "C_Holiday", UDBClient.DefColType.COL_CHAR, strholidaygroup, Common.GetLength(strholidaygroup),
                    "C_Sun", UDBClient.DefColType.COL_CHAR, strtimezonecode1, Common.GetLength(strtimezonecode1),
                    "C_Mon", UDBClient.DefColType.COL_CHAR, strtimezonecode2, Common.GetLength(strtimezonecode2),
                    "C_The", UDBClient.DefColType.COL_CHAR, strtimezonecode3, Common.GetLength(strtimezonecode3),
                    "C_Wed", UDBClient.DefColType.COL_CHAR, strtimezonecode4, Common.GetLength(strtimezonecode4),
                    "C_Thu", UDBClient.DefColType.COL_CHAR, strtimezonecode5, Common.GetLength(strtimezonecode5),
                    "C_Fri", UDBClient.DefColType.COL_CHAR, strtimezonecode6, Common.GetLength(strtimezonecode6),
                    "C_Sat", UDBClient.DefColType.COL_CHAR, strtimezonecode7, Common.GetLength(strtimezonecode7),
                    "C_Hol", UDBClient.DefColType.COL_CHAR, strtimezonecode8, Common.GetLength(strtimezonecode8),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (onAccessTimeUpdate != null)
                    onAccessTimeUpdate(strCode, strName);

                DBFunction dbFunc = new DBFunction();
                if(isInsert)
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSTIME, LOG.PROC_INSERT, strCode);
                else
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSTIME, LOG.PROC_MODIFY, strCode);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                return true;
            }
            else
            {
                return false;
            }
        }

        private bool RegAccessArea(string code, string name, string accTime, Terminals ts)
        {
            string strQ = "";
            string strRemark = "";

            byte[] d_code = new byte[SIZE.CODE4 + 1];

            int d_Flag = 1;
            byte[] l_len = new byte[4];


            string strCode = code;
            string strName = name;
            string strAccessTimeCode1 = string.IsNullOrEmpty(accTime) ? code : accTime;
            strAccessTimeCode1 = Common.GetCode(strAccessTimeCode1);
            string strAccessTimeCode2 = Global.NONE_DEFINED;
            string strAccessTimeCode3 = Global.NONE_DEFINED;
            string strAccessTimeCode4 = Global.NONE_DEFINED;

            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                        
            bool bResult = true;
            bool isInsert = false;
            strQ = string.Format("where C_Code = '{0}'", strCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessArea", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_len);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //Update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessArea", 7, strQ,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_Flag, 4,
                    "C_AccessTime", UDBClient.DefColType.COL_CHAR, strAccessTimeCode1, Common.GetLength(strAccessTimeCode1),
                    "C_AccessTime2", UDBClient.DefColType.COL_CHAR, strAccessTimeCode2, Common.GetLength(strAccessTimeCode2),
                    "C_AccessTime3", UDBClient.DefColType.COL_CHAR, strAccessTimeCode3, Common.GetLength(strAccessTimeCode3),
                    "C_AccessTime4", UDBClient.DefColType.COL_CHAR, strAccessTimeCode4, Common.GetLength(strAccessTimeCode4),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }
            else
            {
                //Insert
                isInsert = true;
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessArea", 8,
                    "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_Flag, 4,
                    "C_AccessTime", UDBClient.DefColType.COL_CHAR, strAccessTimeCode1, Common.GetLength(strAccessTimeCode1),
                    "C_AccessTime2", UDBClient.DefColType.COL_CHAR, strAccessTimeCode2, Common.GetLength(strAccessTimeCode2),
                    "C_AccessTime3", UDBClient.DefColType.COL_CHAR, strAccessTimeCode3, Common.GetLength(strAccessTimeCode3),
                    "C_AccessTime4", UDBClient.DefColType.COL_CHAR, strAccessTimeCode4, Common.GetLength(strAccessTimeCode4),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                bResult = false;
            }
            else
            {                

                retVal = SocketManager.UDBClient.dbRecordDelete("iAccessArea", strQ);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bResult = false;
                }

                foreach (Terminal item in ts.GetTerminals())
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iAccessArea", 2,
                        "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                        "L_Tid", UDBClient.DefColType.COL_LONG, item.ID, 4);

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        bResult = false;
                        break;
                    }
                }

            }

            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                {
                    System.Threading.Thread.Sleep(500); //자료 Commit 시간 확보   
                }
                else
                {
                    System.Threading.Thread.Sleep(100); //자료 Commit 시간 확보   
                }

                DBFunction dbFunc = new DBFunction();
                if (isInsert)
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSAREA, LOG.PROC_INSERT, strCode);
                else
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSAREA, LOG.PROC_MODIFY, strCode);


                if (onAccesAreaUpdate != null)
                {
                    string[] strArr = accTime.Split('-');
                    onAccesAreaUpdate(strCode, strName, string.Format("{0} : {1}", strArr[0].Trim(), strArr[0].Trim() == "0000" ? "Default" : strArr[1].Trim()));
                }

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                return true;
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                return false;
            }
        }

        private bool RegAccessGroup(string code, string name)
        {
            string strQ = string.Format("where C_Code = '{0}'", code);

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string strCode = "";
            string sName = "";
            string sRemark = "";
            int d_flag = 0;
            int longSize = 4;

            strCode = code;
            sName = name;

            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                        
            bool bResult = true;
            bool isInsert;

            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessGroup", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                isInsert = false;
                //update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessGroup", 3, strQ,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, sName, Common.GetLength(sName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, longSize,
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, sRemark, Common.GetLength(sRemark));
            }
            else
            {
                isInsert = true;
                //insert
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessGroup", 4,
                    "C_Code", UDBClient.DefColType.COL_VCHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, sName, Common.GetLength(sName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, longSize,
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, sRemark, Common.GetLength(sRemark));
            }

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                bResult = false;
            }


            List<int> lstTerminal = new List<int>();

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbRecordDelete("iAccessGroup", strQ);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bResult = false;
                }

                int d_type = 1; //Access Area

                byte[] d_tid = new byte[4];
                byte[] l_tid = new byte[4];

                // 출입 구역 추가
                retVal = SocketManager.UDBClient.dbRecordWrite("iAccessGroup", 3,
                    "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                    "L_Type", UDBClient.DefColType.COL_LONG, d_type, longSize,
                    "C_AccessCode", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode));

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bResult = false;
                }
            }

            if (bResult)
            {                
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
               
                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                {
                    System.Threading.Thread.Sleep(500);   //자료 Commit 시간 확보
                }
                else
                {
                    System.Threading.Thread.Sleep(100);
                }

                if (onAccessGroupUpdate != null)
                    onAccessGroupUpdate(strCode, sName, string.Format("{0},", strCode));

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                CodeName cn = new CodeName();
                cn.Code = strCode;
                cn.Name = sName;
                DBFunction dbFunc = new DBFunction();
                if (isInsert)
                {
                    SystemConfig.AccessInfo.Add(cn);
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSGROUP, LOG.PROC_INSERT, strCode);
                }
                else
                {
                    SystemConfig.AccessInfo.Update(cn);
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSGROUP, LOG.PROC_MODIFY, strCode);
                }

                return true;
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                return false;
            }
        }
    }

    public class AccGroupList
    {
        private List<AccGroup> m_member = new List<AccGroup>();

        public void Add(AccGroup ag)
        {
            if (Contains(ag.Name)) return;
            m_member.Add(ag);
        }

        public void Remove(string name)
        {
            foreach (AccGroup item in m_member)
            {
                if (item.Name == name)
                {
                    m_member.Remove(item);
                    return;
                }
            }
        }

        public List<AccGroup> Gets()
        {
            return m_member;
        }

        public bool Contains(string name)
        {
            foreach (AccGroup item in m_member)
            {
                if (item.Name == name)
                    return true;
            }

            return false;
        }

        public int Count { get { return m_member.Count; } }

    }

    public class AccGroup
    {
        public string Code;
        public string Name;
        public string AccTimeCode;
        public string AccAreaCode;
        public string AccGroupCode;

        public Terminals AccTerminals;
        public AccTime AccTime;
    }

    public class AccTime
    {
        public string HolGroup;
        public string Sun;
        public string Mon;
        public string Tue;
        public string Wed;
        public string Thu;
        public string Fri;
        public string Sat;
        public string Hol;
    }

}
