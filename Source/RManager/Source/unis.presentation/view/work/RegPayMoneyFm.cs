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
    public partial class RegPayMoneyFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        private MoneyInfo mi;

        public RegPayMoneyFm()
        {
            InitializeComponent();

            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REG_RATEOFPAY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_RAYOFPAY);

            // Text 변경
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegistry.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            rdbPayUnit0.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PAYUNIT0);
            rdbPayUnit1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PAYUNIT1);
            rdbPayUnit2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PAYUNIT2);
            rdbPayUnit3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PAYUNIT3);
            rdbPayUnit4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PAYUNIT4);

            lblWorkTime1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME);
            lblWorkTime2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME);
            lblWorkTime3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME);
            lblWorkTime4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME);
            lblWorkTime5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME);
            lblWorkTime6.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME);

            // Frame 변경
            grbInputInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);
            grbPayUnit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PAYUNIT);
            grbMoney.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MONEY);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbInputInfo.Font = base.Font;
            grbPayUnit.Font = base.Font;
            grbMoney.Font = base.Font;

            btnRegistry.Font = Font;
            btnModify.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData()
        {
            foreach (CodeName cn in SystemConfig.WorkMoneyInfo.GetCodeNames())
            {
                if (cn.Code == Global.NONE_DEFINED) continue;
                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lsvData.Items.Add(lvi);
            }
        }

        private void btnRegistry_Click(object sender, EventArgs e)
        {
            if (!CheckValidation()) return;

            // 기존 코드 체크
            int nItem = GetItemIndex(txtCode.Text);
            if (nItem >= 0) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                txtCode.Focus();
                return;
            }

            // 값 얻기
            if (!GetMoneyInfoValue()) return;

            byte retVal = SocketManager.UDBClient.dbRecordWrite("tMoney", 9,
                    "c_code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                    "L_PayUnit", UDBClient.DefColType.COL_LONG, mi.PayUnit, 8,
                    "D_WT1Money", UDBClient.DefColType.COL_DOUBLE, mi.WT1, 8,
                    "D_WT2Money", UDBClient.DefColType.COL_DOUBLE, mi.WT2, 8,
                    "D_WT3Money", UDBClient.DefColType.COL_DOUBLE, mi.WT3, 8,
                    "D_WT4Money", UDBClient.DefColType.COL_DOUBLE, mi.WT4, 8,
                    "D_WT5Money", UDBClient.DefColType.COL_DOUBLE, mi.WT5, 8,
                    "D_WT6Money", UDBClient.DefColType.COL_DOUBLE, mi.WT6, 8);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.SubItems.Add(txtName.Text);
                lsvData.Items.Add(lvi);

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = mi;
                SystemConfig.WorkMoneyInfo.Add(cn);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_RATEOFPAY, LOG.PROC_INSERT, txtCode.Text);
                // 관련 정보 삭 다시 고치자 ==> 서버로 변경내용 전파요청

                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB.CLASS_MONEY, JOB.PROC_INSERT, txtCode.Text);

                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_MONEY, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                log.Error("[W:tMoney] Fail to Regist Money");
                return;
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {

            if (!CheckValidation()) return;

            // 기존 코드 체크
            int nItem = GetItemIndex(txtCode.Text);
            if (nItem < 0) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                txtCode.Focus();
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_MODIFY), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            // 값 얻기
            if (!GetMoneyInfoValue()) return;

            string q;

            q = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tMoney", 8, q,
                            "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                            "L_PayUnit", UDBClient.DefColType.COL_LONG, mi.PayUnit, 4,
                            "D_WT1Money", UDBClient.DefColType.COL_DOUBLE, mi.WT1, 8,
                            "D_WT2Money", UDBClient.DefColType.COL_DOUBLE, mi.WT2, 8,
                            "D_WT3Money", UDBClient.DefColType.COL_DOUBLE, mi.WT3, 8,
                            "D_WT4Money", UDBClient.DefColType.COL_DOUBLE, mi.WT4, 8,
                            "D_WT5Money", UDBClient.DefColType.COL_DOUBLE, mi.WT5, 8,
                            "D_WT6Money", UDBClient.DefColType.COL_DOUBLE, mi.WT6, 8);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items[nItem].SubItems[1].Text = txtName.Text;

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = mi;
                SystemConfig.WorkMoneyInfo.Update(cn);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_RATEOFPAY, LOG.PROC_MODIFY, txtCode.Text);

                // 관려정보 삭 고치고 서버로 통보		
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB.CLASS_MONEY, JOB.PROC_MODIFY, txtCode.Text);
                SocketFunction socFunction = new SocketFunction();
                socFunction.BroadcastClientModify(JOB.CLASS_MONEY, JOB.PROC_MODIFY, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                log.Error("[U:tMoney] Fail to Modify Money");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                return;
            }
            //if (!Common.IsRightCode(txtCode.Text, 4))
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
            //    return;
            //}

            // 기존 코드 체크
            int nItem = GetItemIndex(txtCode.Text);
            if (nItem < 0) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            // 실제 삭제 작업(해당코드 관련정보 미지정으로 변경시킴)
            bool bResult = true;
            byte retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            string strQ;
            strQ = string.Format("where C_Money = '{0}'", txtCode.Text);

            // 사원정보의 시급액코드 미지정으로 변경
            retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQ,
                            "C_Money", UDBClient.DefColType.COL_CHAR, Global.NONE_DEFINED, Common.GetLength(Global.NONE_DEFINED));
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:tEmploye] Fail to Delete Money");
                bResult = false;
            }
            // 실제 시급액 코드 삭제
            strQ = string.Format("where c_code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("tMoney", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tMoney] Fail to Delete Money");
                bResult = false;
            }

            if (bResult)
            {
                 SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                 SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                lsvData.Items.RemoveAt(nItem);

                SystemConfig.WorkMoneyInfo.Remove(txtCode.Text);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_RATEOFPAY, LOG.PROC_DELETE, txtCode.Text);

                // 관련정보 삭 고치고 서버로 통보
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB.CLASS_MONEY, JOB.PROC_DELETE, txtCode.Text);
                SocketFunction socFunction = new SocketFunction();
                socFunction.BroadcastClientModify(JOB.CLASS_MONEY, JOB.PROC_DELETE, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                 SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                 SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }
            
        }

        private bool GetMoneyInfoValue()
        {
            mi = new MoneyInfo();

            int nPayUnit = 0;
            if (rdbPayUnit0.Checked)
                nPayUnit = 0;
            else if (rdbPayUnit1.Checked)
                nPayUnit = 1;
            else if (rdbPayUnit2.Checked)
                nPayUnit = 2;
            else if (rdbPayUnit3.Checked)
                nPayUnit = 3;
            else if (rdbPayUnit4.Checked)
                nPayUnit = 4;
            mi.PayUnit = nPayUnit;

            // 소숫점 자리수 체크
            if (!IsRightFloatDigit(txtMoney1, SystemConfig.ServerConfig.TNA.moneyDigit, MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME))) return false;
            if (!IsRightFloatDigit(txtMoney2, SystemConfig.ServerConfig.TNA.moneyDigit, MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME))) return false;
            if (!IsRightFloatDigit(txtMoney3, SystemConfig.ServerConfig.TNA.moneyDigit, MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME))) return false;
            if (!IsRightFloatDigit(txtMoney4, SystemConfig.ServerConfig.TNA.moneyDigit, MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME))) return false;
            if (!IsRightFloatDigit(txtMoney5, SystemConfig.ServerConfig.TNA.moneyDigit, MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME))) return false;
            if (!IsRightFloatDigit(txtMoney6, SystemConfig.ServerConfig.TNA.moneyDigit, MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME))) return false;

            mi.WT1 = Convert.ToDouble(txtMoney1.Text);
            mi.WT2 = Convert.ToDouble(txtMoney2.Text);
            mi.WT3 = Convert.ToDouble(txtMoney3.Text);
            mi.WT4 = Convert.ToDouble(txtMoney4.Text);
            mi.WT5 = Convert.ToDouble(txtMoney5.Text);
            mi.WT6 = Convert.ToDouble(txtMoney6.Text);
            return true;
        }

        private bool IsRightFloatDigit(TextBox wnd, long digitPoint, string strName)
        {
            string str = wnd.Text;
            int idxPoint = str.IndexOf('.');
            int lenNumber = str.Length;
            if (idxPoint > 0)
            {
                if ((lenNumber - idxPoint - 1) > digitPoint)
                {
                    str = string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), strName, MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_MONEY));
                    MessageBoxEx.Show(str);
                    wnd.Focus();
                    return false;
                }
            }
            return true;
        }

      
        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {            
            if (lsvData.SelectedItems.Count < 1) return;

            string strCode = lsvData.SelectedItems[0].SubItems[0].Text;
            string strName = lsvData.SelectedItems[0].SubItems[1].Text;

            //string str;

            // 기타 정보 DB에서 읽어서 표시함.
            string strQ;
            byte[] d_nPayUnit = new byte[4]; byte[] len = new byte[4];
            byte[] d_dMoney1 = new byte[8]; byte[] len1 = new byte[4];
            byte[] d_dMoney2 = new byte[8]; byte[] len2 = new byte[4];
            byte[] d_dMoney3 = new byte[8]; byte[] len3 = new byte[4];
            byte[] d_dMoney4 = new byte[8]; byte[] len4 = new byte[4];
            byte[] d_dMoney5 = new byte[8]; byte[] len5 = new byte[4];
            byte[] d_dMoney6 = new byte[8]; byte[] len6 = new byte[4];

            strQ = string.Format("where c_code = '{0}'", strCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("tMoney", 7, strQ,
                "L_PayUnit", UDBClient.DefColType.COL_LONG, d_nPayUnit, d_nPayUnit.Length, len,
                "D_WT1Money", UDBClient.DefColType.COL_DOUBLE, d_dMoney1, 8, len1,
                "D_WT2Money", UDBClient.DefColType.COL_DOUBLE, d_dMoney2, 8, len2,
                "D_WT3Money", UDBClient.DefColType.COL_DOUBLE, d_dMoney3, 8, len3,
                "D_WT4Money", UDBClient.DefColType.COL_DOUBLE, d_dMoney4, 8, len4,
                "D_WT5Money", UDBClient.DefColType.COL_DOUBLE, d_dMoney5, 8, len5,
                "D_WT6Money", UDBClient.DefColType.COL_DOUBLE, d_dMoney6, 8, len6);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                int nPayUnit = BitConverter.ToInt32(d_nPayUnit, 0);
                if (nPayUnit == 0)
                    rdbPayUnit0.Checked = true;
                else if (nPayUnit == 1)
                    rdbPayUnit1.Checked = true;
                else if (nPayUnit == 2)
                    rdbPayUnit2.Checked = true;
                else if (nPayUnit == 3)
                    rdbPayUnit3.Checked = true;
                else if (nPayUnit == 4)
                    rdbPayUnit4.Checked = true;

                txtCode.Text = strCode;
                txtName.Text = strName;
                txtMoney1.Text = BitConverter.ToDouble(d_dMoney1, 0).ToString();
                txtMoney2.Text = BitConverter.ToDouble(d_dMoney2, 0).ToString();
                txtMoney3.Text = BitConverter.ToDouble(d_dMoney3, 0).ToString();
                txtMoney4.Text = BitConverter.ToDouble(d_dMoney4, 0).ToString();
                txtMoney5.Text = BitConverter.ToDouble(d_dMoney5, 0).ToString();
                txtMoney6.Text = BitConverter.ToDouble(d_dMoney6, 0).ToString();
            }
            else
            {
                log.Error("[R:tMoney] Fail to Get Money Info.!!!");
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                SystemConfig.WorkMoneyInfo.Remove(strCode);
                int nIndex = GetItemIndex(strCode);
                lsvData.Items.RemoveAt(nIndex);
                return;
            }
        }

        private int GetItemIndex(string code)
        {
            for (int i = 0; i < lsvData.Items.Count; i++)
            {
                if (lsvData.Items[i].SubItems[0].Text == code)
                    return i;
            }
            return -1;
        }

        private bool CheckValidation()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return false;
            }

            if (txtCode.Text.Length > 30 || txtCode.Text.Length < 4 || !Common.IsRightCode(txtCode.Text, 0))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                txtCode.Focus();
                return false;
            }

            if (txtName.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            return true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


     

    }
}
