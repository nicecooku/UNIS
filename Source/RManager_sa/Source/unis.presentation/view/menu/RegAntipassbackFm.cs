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

namespace unis.presentation.view.menu
{
    public partial class RegAntipassbackFm : BasicStyle3Fm
    {
        public RegAntipassbackFm()
        {
            InitializeComponent();

            //InitControlText();
            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ANTIPASSBACK);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGANTIPASSBACK);

            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            chkZoneOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_OUT);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            //GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO));


            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_out.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_OUT);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void RefreshData()
        {
            foreach (CodeName cn in SystemConfig.AntiPassbackInfo.GetCodeNames())
            {
                if (cn.Code == Global.NONE_DEFINED) continue;

                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lvi.SubItems.Add(cn.ExInfo.ToString() == "1" ? "Yes" : "");
                lvi.Name = cn.Code;
                lsvData.Items.Add(lvi);
            }
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (!CheckCodeAndName()) return;


            if (lsvData.Items.ContainsKey(txtCode.Text)) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            byte retVal = SocketManager.UDBClient.dbRecordWrite("cPassback", 3,
                    "c_code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                    "L_ZoneOut", UDBClient.DefColType.COL_LONG, chkZoneOut.Checked ? 1 : 0, 4);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.SubItems.Add(txtName.Text);
                lvi.SubItems.Add(chkZoneOut.Checked ? "Yes" : "");
                lvi.Name = txtCode.Text;
                lsvData.Items.Add(lvi);

                SystemConfig.AntiPassbackInfo.Add(txtCode.Text, txtName.Text, chkZoneOut.Checked ? 1 : 0);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_ANTIPASSBACK, LOG.PROC_INSERT, txtCode.Text);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ANTIPASSBACK, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                //		((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->ResetColumn_Terminal();
            }
            else
            {
                MessageBoxEx.Show("[W:cPassback] Fail to Regist Antipassback");
                return;
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (!CheckCodeAndName()) return;

            int idx = lsvData.Items.IndexOfKey(txtCode.Text);
            if (idx < 0) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_MODIFY), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string q = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("cPassback", 2, q,
                            "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                            "L_ZoneOut", UDBClient.DefColType.COL_LONG, chkZoneOut.Checked ? 1 : 0, 4);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                lsvData.Items[idx].SubItems[1].Text = cn.Name = txtName.Text;
                lsvData.Items[idx].SubItems[2].Text = chkZoneOut.Checked ? "Yes" : "";
                cn.ExInfo = chkZoneOut.Checked ? 1 : 0;
                SystemConfig.AntiPassbackInfo.Update(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_ANTIPASSBACK, LOG.PROC_MODIFY, txtCode.Text);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ANTIPASSBACK, JOB.PROC_MODIFY, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            }
            else
            {
                MessageBoxEx.Show("[U:cPassback] Fail to Modify Antipassback");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                return;
            }
            if (!Common.IsRightCode(txtCode.Text, SIZE.CODE4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }

            int idx = lsvData.Items.IndexOfKey(txtCode.Text);

            if (idx < 0) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            // 실제 직위 삭제
            string str = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("cPassback", str);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.RemoveAt(idx);
                SystemConfig.AntiPassbackInfo.Remove(txtCode.Text);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_ANTIPASSBACK, LOG.PROC_DELETE, txtCode.Text);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_ANTIPASSBACK, JOB.PROC_DELETE, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            }
            else
            {
                MessageBoxEx.Show("[D:cPassback] Fail to Delete Antipassback");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private bool CheckCodeAndName()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return false;
            }

            if (txtCode.Text.Length == SIZE.CODE4)
            {
                if (!Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    txtCode.Focus();
                    return false;
                }
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                txtCode.Focus();
                return false;

            }

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            return true;
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count <= 0) return;

            txtCode.Text = lsvData.SelectedItems[0].SubItems[0].Text;
            txtName.Text = lsvData.SelectedItems[0].SubItems[1].Text;
            chkZoneOut.Checked = lsvData.SelectedItems[0].SubItems[2].Text == "Yes" ? true : false;

        }


    }
}
