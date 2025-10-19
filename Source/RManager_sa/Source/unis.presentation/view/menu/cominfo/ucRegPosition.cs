using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class ucRegPosition : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(JOB clss, JOB type, string code);
        public event UpdateDelegate onUpdate;

        public ucRegPosition()
        {
            InitializeComponent();
            
            InitData();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //GetDlgItem(IDC_BT_CLOSE)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE));
            // Frame 변경
            grbInput.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        {
            foreach (CodeName item in SystemConfig.StaffInfo.GetCodeNames())
            {
                ListViewItem lvi = new ListViewItem(item.Code);
                lvi.SubItems.Add(item.Name);
                lvi.Name = item.Code;
                lsvData.Items.Add(lvi);
            }
            lsvData.Items.RemoveByKey(Global.NONE_DEFINED);

            txtCode.Focus();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckCodeAndName()) return;

            if (lsvData.Items.ContainsKey(txtCode.Text)) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            byte retVal = SocketManager.UDBClient.dbRecordWrite("cStaff", 2,
                    "c_code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text));

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.SubItems.Add(txtName.Text);
                lvi.Name = txtCode.Text;
                lsvData.Items.Add(lvi);

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                SystemConfig.StaffInfo.Add(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_COMPANY_TITLE, LOG.PROC_INSERT, txtCode.Text);

                // 관련 정보 삭 다시 고치자 ==> 서버로 변경내용 전파요청
                onUpdate(JOB.CLASS_STAFF, JOB.PROC_INSERT, txtCode.Text);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_STAFF, JOB.PROC_INSERT, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2(), Common.GetBytes(txtCode.Text));

                txtCode.Focus();
                txtCode.Text = "";
                txtName.Text = "";
            }
            else
            {
                MessageBoxEx.Show("[W:cStaff] Fail to Regist Staff");
                return;
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (!CheckCodeAndName()) return;


            if (!lsvData.Items.ContainsKey(txtCode.Text)) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_MODIFY), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string q;
            q = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("cStaff", 1, q,
                            "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text));
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                int idx = lsvData.Items.IndexOfKey(txtCode.Text);
                lsvData.Items[idx].SubItems[1].Text = txtName.Text;
                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                SystemConfig.StaffInfo.Update(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_COMPANY_TITLE, LOG.PROC_MODIFY, txtCode.Text);

                // 관려정보 삭 고치고 서버로 통보
                onUpdate(JOB.CLASS_STAFF, JOB.PROC_MODIFY, txtCode.Text);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_STAFF, JOB.PROC_MODIFY, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2(), Common.GetBytes(txtCode.Text));

                txtCode.Focus();
                txtCode.Text = "";
                txtName.Text = "";
            }
            else
            {
                MessageBoxEx.Show("[U:cStaff] Fail to Modify Staff");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                return;
            }

            // 잘못된 코드 삭제위해 코드 체크 하지않음

            if (!lsvData.Items.ContainsKey(txtCode.Text)) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            byte retVal;
            string str = string.Format("where C_Staff = '{0}'", txtCode.Text);
            // 사원정보의 직위코드 미지정으로 변경
            retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, str,
                            "C_Staff", UDBClient.DefColType.COL_VCHAR, Global.NONE_DEFINED, Common.GetLength(Global.NONE_DEFINED));
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[U:tEmploye] Fail to Delete Post");
                return;
            }         

            // 실제 직위 삭제
            str = string.Format("where c_code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("cStaff", str);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //int idx = lsvData.Items.IndexOfKey(txtCode.Text);
                lsvData.Items.RemoveByKey(txtCode.Text);
                SystemConfig.StaffInfo.Remove(txtCode.Text);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_COMPANY_TITLE, LOG.PROC_DELETE, txtCode.Text);

                // 관려정보 삭 고치고 서버로 통보
                onUpdate(JOB.CLASS_STAFF, JOB.PROC_MODIFY, txtCode.Text);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_STAFF, JOB.PROC_DELETE, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2(), Common.GetBytes(txtCode.Text));

                txtCode.Focus();
                txtCode.Text = "";
                txtName.Text = "";
            }
            else
            {
                MessageBoxEx.Show("[D:cStaff] Fail to Delete Staff");
            }
        }

        private bool CheckCodeAndName()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return false;
            }

            //if (txtCode.Text.Length == SIZE.CODE2 || txtCode.Text.Length == SIZE.CODE4)
            //{
            //    if (!Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
            //    {
            //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
            //        txtCode.Focus();
            //        return false;
            //    }
            //}
            //else
            //{
            //    if (!Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
            //    {
            //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
            //        txtCode.Focus();
            //        return false;
            //    }
            //}
            
            //if (txtCode.Text.Length != SIZE.CODE4)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODE4));
            //    txtCode.Focus();
            //    return false;
            //}

            if (txtName.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            if (Common.GetLength(txtName.Text) > 30)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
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
        }

    }
}
