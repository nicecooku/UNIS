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
    public partial class ChangeMasterPwdFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public ChangeMasterPwdFm()
        {
            InitializeComponent();
            InitFont();
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_CHANGE_MASTERPW);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_CHANGE_MASTERPWD);

            lblOldPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OLDPWD);
            lblNewPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NEWPWD);
            lblConfirmPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRMPWD);
            btnOk.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OK);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnOk.Font = Font;
            btnCancel.Font = Font;
        }

        public void InitData()
        { }

        public void Destroy()
        { }
        #endregion

        public void SetPwd(string pwd)
        {
            txtOldPwd.Text = pwd;

            lblOldPwd.Enabled = false;
            txtOldPwd.Enabled = false;
            txtNewPwd.Focus();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string currentPwd;

            //if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1) // SEED암호화 적용
            //{
            //    currentPwd = CryptoService.CreateSaltedSHA256(txtOldPwd.Text);
            //}
            //else
            currentPwd = txtOldPwd.Text;


            if (txtOldPwd.Text != SystemConfig.ServerConfig.MasterPwd)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PWDMATCH));
                txtOldPwd.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtNewPwd.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                return;
            }
            if (txtNewPwd.Text != txtConfirmPwd.Text)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                return;
            }
            if (Common.GetLength(txtNewPwd.Text) > 30)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH));
                return;
            }
            if (txtNewPwd.Text == "1")
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_PWD1_NOTUSE));
                return;
            }


            // 마스타 비밀번호 변경
            string strCipher = txtNewPwd.Text;
            //if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1) // SEED암호화 적용
            //{
            //    strCipher = CryptoService.CreateSaltedSHA256(txtNewPwd.Text);
            //}

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tConfig", 1, "",
                            "C_MasterPwd", UDBClient.DefColType.COL_VCHAR, strCipher, strCipher.Length);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                SystemConfig.ServerConfig.MasterPwd = strCipher;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
                txtOldPwd.Text = "";
                txtNewPwd.Text = "";
                txtConfirmPwd.Text = "";
                this.Close();

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SYSTEM, LOG.DETAIL_CHANGE_MASTER_PWD, LOG.PROC_MODIFY, "");

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else
            {
                log.Error("[U:tConfig] Fail to modify Master Password.!!!");
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void txtOldPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtOldPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
                txtOldPwd.Focus();
                return;
            }
        }

        private void txtNewPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtNewPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
                txtNewPwd.Focus();
                return;
            }
        }

        private void txtConfirmPwd_TextChanged(object sender, EventArgs e)
        {
            if (Common.GetLength(txtConfirmPwd.Text) > 30)
            {
                MessageBoxEx.Show(string.Format("{0} (30byte)", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD_LENGTH)));
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }








    }
}
