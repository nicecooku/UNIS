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

namespace unis.presentation.view.blacklist
{
    public partial class InfoBlacklistFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB type, int id);
        public event UpdateDelegate onUpdate;

        private int m_nUid;

        public InfoBlacklistFm(int uid)
        {
            InitializeComponent();

            m_nUid = uid;

            //InitControlText();

            if (SystemConfig.ServerConfig.Gerneral.blacklist == 0) btnRelease.Visible = false;
            if (SystemConfig.LogonInfo.auth.Blacklist_release)
                btnRelease.Enabled = true;
            else
                btnRelease.Enabled = false;

            txtID.Enabled = false;
            txtName.Enabled = false;
            txtUnique.Enabled = false;
            txtClass.Enabled = false;

            foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
            {
                cbbAccessGoup.Items.Add(Common.GetCodeNameString(cn));
            }

            SetDataToView();
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_BLACKLISTINFO);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_BLACKLIST_RELEASE);

            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            //lblUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            lblClass.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            lblAccessGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);

            lblRegDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGDATE);

            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnRelease.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_RELEASE);

            //GetDlgItem(IDC_FR_BASIC).Text = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO));
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

        }

        private void SetDataToView()
        {
            User usr = SystemConfig.UserInfo.GetUser(m_nUid);
            if (usr == null) return;
            txtID.Text = usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            txtName.Text = usr.Name;
            txtUnique.Text = usr.Unique;
            if (usr.Type == Global.USER_EMPLOYE)
            {
                txtClass.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                lblUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            }
            else if (usr.Type == Global.USER_VISITOR)
            {
                txtClass.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                lblUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID);
            }

            cbbAccessGoup.Text = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup));

            string strRegDate = string.Format("{0}-{1}-{2} {3}:{4}:{5}", usr.RegDate.Remove(4), usr.RegDate.Remove(6).Remove(0, 4), usr.RegDate.Remove(8).Remove(0, 6),
                                        usr.RegDate.Remove(10).Remove(0, 8), usr.RegDate.Remove(12).Remove(0, 10), usr.RegDate.Remove(0, 12));
            dtpRegDate.Text = strRegDate;

        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Blacklist_release)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_RELEASE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRM_RELEASE), "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            User usr = SystemConfig.UserInfo.GetUser(m_nUid);

            if (usr == null)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_NOTFOUND));
                return;
            }
            else
            {

                if (!SystemConfig.LogonInfo.auth.Blacklist_mod)
                {
                    if (!cbbAccessGoup.Text.Contains(usr.AccessGroup))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                        return;
                    }
                }

                bool bResult = true;

                // 블랙리스트 플래그 해제(출입 그룹은 변경될수 있음)
                int d_blacklist = 0;
                string d_accessgroup = cbbAccessGoup.Text.Remove(4);
                string d_regdate = DateTime.Now.ToString("yyyyMMddHHmmss");

                string strQ = string.Format("where L_ID = {0}", m_nUid);
                byte retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 3, strQ,
                              "L_Blacklist", UDBClient.DefColType.COL_LONG, usr.Blacklist = d_blacklist, 4,
                              "C_AccessGroup", UDBClient.DefColType.COL_CHAR, usr.AccessGroup = d_accessgroup, Common.GetLength(d_accessgroup),
                              "C_RegDate", UDBClient.DefColType.COL_CHAR, usr.RegDate = d_regdate, Common.GetLength(d_regdate));
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[U:tUser] Fail to Release Blacklist");
                    MessageBoxEx.Show("[U:tUser] Fail to Release Blacklist");
                }
                else
                {
                    usr.AccessGroup = d_accessgroup;

                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                        System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else System.Threading.Thread.Sleep(100);

                    SystemConfig.UserInfo.Update(usr);

                    DBFunction dbFunction = new DBFunction();
                    dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_BLACKLIST, LOG.DETAIL_INFOMATION, LOG.PROC_BLACKLIST_RELEASE, m_nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                    //((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->ReleaseBlacklistWithID(UID);
                    if (onUpdate != null)
                        onUpdate(JOB.PROC_RELEASE, m_nUid);

                    SocketFunction sockFunction = new SocketFunction();
                    sockFunction.BroadcastClientModify(JOB.CLASS_BLACKLIST, JOB.PROC_RELEASE, m_nUid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                    if (usr.Type == Global.USER_EMPLOYE) // 사원 ==> 단말기 동기화
                    {
                        dbFunction.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, m_nUid, d_accessgroup, Global.NONE_DEFINED);
                    }
                    else if (usr.Type == Global.USER_VISITOR) // 방문객은 단말기에서 삭제
                    {
                        dbFunction.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, m_nUid, d_accessgroup, Global.NONE_DEFINED);
                    }

                    this.Close();
                }

                return;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
