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
using unis.socket.client;
using unis.socket;

namespace unis.presentation.view.menu
{
    public partial class ucRegBranch : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(JOB clss, JOB type, string code);
        public event UpdateDelegate onUpdate;

        public ucRegBranch()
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
            lsvData.Items.Clear();
            foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
            {
                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lvi.Name = cn.Code;
                lsvData.Items.Add(lvi);
            }

            lsvData.Items.RemoveByKey(Global.NONE_DEFINED);

            txtCode.Focus();
        }

        public void Destroy()
        {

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


            byte retVal = SocketManager.UDBClient.dbRecordWrite("cOffice", 2,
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
                SystemConfig.BranchInfo.Add(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_COMPANY_BRANCH, LOG.PROC_INSERT, txtCode.Text);
                // 관련 정보 삭 다시 고치자 ==> 서버로 변경내용 전파요청
                onUpdate(JOB.CLASS_OFFICE, JOB.PROC_INSERT, txtCode.Text);
                SocketFunction sockFunc = new SocketFunction();
                sockFunc.BroadcastClientModify(JOB.CLASS_OFFICE, JOB.PROC_INSERT, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2(), Common.GetBytes(txtCode.Text));

                txtCode.Focus();
                txtCode.Text = "";
                txtName.Text = "";
            }
            else
            {
                MessageBoxEx.Show("[W:cOffice] Fail to Regist Office");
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

            bool bResult = true;
            string strQurery;
            strQurery = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("cOffice", 1, strQurery,
                             "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text));
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[U:cOffice] Fail to Modify Office");
                bResult = false;
            }


            if (bResult)
            {
                int idx = lsvData.Items.IndexOfKey(txtCode.Text);
                lsvData.Items[idx].SubItems[1].Text = txtName.Text;

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                SystemConfig.BranchInfo.Update(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_COMPANY_BRANCH, LOG.PROC_MODIFY, txtCode.Text);

                // 관려정보 삭 고치고 서버로 통보
                onUpdate(JOB.CLASS_OFFICE, JOB.PROC_MODIFY, txtCode.Text);

                SocketFunction sockFunc = new SocketFunction();
                sockFunc.BroadcastClientModify(JOB.CLASS_OFFICE, JOB.PROC_MODIFY, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2(), Common.GetBytes(txtCode.Text));

                txtCode.Focus();
                txtCode.Text = "";
                txtName.Text = "";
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

            bool bResult = true;
            byte retVal;
            string str;

            string strRetMsg = "";
            retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            str = string.Format("where C_Office = '{0}'", txtCode.Text);
            // 단말기 정보의 사업장 코드 미지정으로 변경
            retVal = SocketManager.UDBClient.dbRecordUpdate("tTerminal", 1, str,
                            "C_Office", UDBClient.DefColType.COL_VCHAR, Global.NONE_DEFINED, Common.GetLength(Global.NONE_DEFINED));
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                strRetMsg="[U:tTerminal] Fail to Update Terminal";
                bResult = false;
                goto LABEL_NEXT;
            }
            // 사원정보의 사업장코드 미지정으로 변경
            retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, str,
                            "C_Office", UDBClient.DefColType.COL_VCHAR, Global.NONE_DEFINED, Common.GetLength(Global.NONE_DEFINED));
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                strRetMsg="[U:tEmploye] Fail to Update Employe";
                bResult = false;
                goto LABEL_NEXT;
            }
            // 방문객 정보의 사업장 코드 미지정으로 변경
            retVal = SocketManager.UDBClient.dbRecordUpdate("tVisitor", 1, str,
                            "C_Office", UDBClient.DefColType.COL_VCHAR, Global.NONE_DEFINED, Common.GetLength(Global.NONE_DEFINED));
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                strRetMsg="[U:tVisitor] Fail to Update Visitor";
                bResult = false;
                goto LABEL_NEXT;
            }

            // 실제 사업장 삭제
            str = string.Format("where c_code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("cOffice", str);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                strRetMsg="[D:cOffice] Fail to Delete Office";
                bResult = false;
                goto LABEL_NEXT;
            }

        LABEL_NEXT:
            if (bResult)
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                System.Threading.Thread.Sleep(100);

                lsvData.Items.RemoveByKey(txtCode.Text);
                SystemConfig.BranchInfo.Remove(txtCode.Text);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_COMPANY_BRANCH, LOG.PROC_DELETE, txtCode.Text);

                // 관련정보 삭 고치고 서버로 통보
                onUpdate(JOB.CLASS_OFFICE, JOB.PROC_DELETE, txtCode.Text);

                SocketFunction sockFunc = new SocketFunction();
                sockFunc.BroadcastClientModify(JOB.CLASS_OFFICE, JOB.PROC_DELETE, "", new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2(), Common.GetBytes(txtCode.Text));
                //((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->DeleteViewItemWithID(m_code, m_name);

                txtCode.Focus();
                txtCode.Text = "";
                txtName.Text = "";
            }
            else
            {
                retVal = SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(strRetMsg);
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

            //if (txtCode.Text.Length != SIZE.CODE2 && txtCode.Text.Length != SIZE.CODE4)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
            //    txtCode.Focus();
            //    return false;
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
