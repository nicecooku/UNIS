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

namespace unis.presentation.view.work
{
    public partial class SetEmployeeWorkFm : BasicStyle3Fm
    {
        //private LogManager log = new common.LogManager(LogType.Manager);
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB info, int id);
        public event UpdateDelegate onUpdate;

        public SetEmployeeWorkFm()
        {
            InitializeComponent();

            RefreshData("");
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SET_EMPLOYE_WORK);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_SETEMPWORK);

            // Text 변경
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblSetWork.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_WORK);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_wCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnSet.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData(string code)
        {
            foreach (CodeName cn in SystemConfig.WorkTypeInfo.GetCodeNames())
            {
                if (cn.Code == Global.NONE_DEFINED) continue;
                cbbSetWork.Items.Add(Common.GetCodeNameString(cn));
            }

            lsvData.Items.Clear();

            foreach (User usr in SystemConfig.UserInfo.GetUsers(0, 1))
            {
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
                ListViewItem lvi = new ListViewItem();
                lvi.Checked = true;
                lvi.SubItems.Add(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.SubItems.Add(usr.Name);
                lvi.SubItems.Add(usr.Unique);
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.WorkTypeInfo.GetCodeName(emp.Work)));
                lsvData.Items.Add(lvi);
            }

        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            if (cbbSetWork.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_USER));
                return;
            }

            string strQ;
            int codeLen = 4;
            int uid;

            int nCount = lsvData.Items.Count;
            for (int nItem = 0; nItem < nCount; nItem++)
            {
                if (lsvData.Items[nItem].Checked == true)
                {
                    // 근태코드 변경
                    uid = Convert.ToInt32(lsvData.Items[nItem].SubItems[1].Text);
                    strQ = string.Format("where L_UID = {0}", uid);
                    byte retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQ,
                            "C_Work", UDBClient.DefColType.COL_CHAR, cbbSetWork.Text.Remove(codeLen), codeLen);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[U:tEmploye] Fail to Update Work Code.!!!");
                        return;
                    }

                    SystemConfig.EmployeeInfo.Update(uid, 5, cbbSetWork.Text.Remove(codeLen));

                    // 근태 변경 통보 ==> 사용자 정보 변경
                    DBFunction dbFunction = new DBFunction();
                    dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_APPLY_SCHEDULE, LOG.PROC_APPLY, uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), cbbSetWork.Text);

                    if (onUpdate != null)
                        onUpdate(JOB.PROC_MODIFY, uid);

                    SocketFunction sockFunction = new SocketFunction();
                    sockFunction.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());



                    // 설정된 근태코드 변경하고 체크 해제
                    lsvData.Items[nItem].SubItems[4].Text = cbbSetWork.Text;
                    lsvData.Items[nItem].Checked = false;
                }

                lsvData.Items[nItem].EnsureVisible();
                lsvData.Items[nItem].Focused = true;
            }

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
