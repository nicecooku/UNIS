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

namespace unis.presentation.view.setting
{
    public partial class ucSetNecessityField : UserControl, IBasicStyle
    {
        public ucSetNecessityField()
        {
            InitializeComponent();

        }


        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_COMPANY_INFO);

            tab_user.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
            tab_visitor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
            tab_terminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);

            col_check1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_content1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTENT);
            col_remark1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
            col_check2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_content2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTENT);
            col_remark2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
            col_check3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_content3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTENT);
            col_remark3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);

            lblMsg1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_NECESSARY_INPUT_FIELD);
            lblMsg2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_NECESSARY_INPUT_FIELD);
            lblMsg3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_NECESSARY_INPUT_FIELD);

            btnApplyUser.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnApplyVisitor.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnApplyTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);

            // 사용자 항목 설정
            lsvUser.Items.Clear();
            ListViewItem lvi = new ListViewItem();
            lvi.Checked = true;
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ID)); // ID
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY));
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.Checked = true;
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME)); // Name
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY));
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID)); // 사원번호
            lvi.SubItems.Add("Unique");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PHONE));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS));
            lvi.SubItems.Add("");
            lsvUser.Items.Add(lvi);

            // 방문객 항목 설정
            lsvVisitor.Items.Clear();
            lvi = new ListViewItem();
            lvi.Checked = true;
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ID)); // ID
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY));
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.Checked = true;
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME)); // Name
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY));
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID)); // 고유번호
            lvi.SubItems.Add("Unique");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_COMPANY));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_INFO));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PHONE));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ADDRESS));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_DEPARTMENT));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PERSON));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PURPOSE));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            lvi.SubItems.Add("");
            lsvVisitor.Items.Add(lvi);

            // 단말기 항목 설정
            lsvTerminal.Items.Clear();
            lvi = new ListViewItem();
            lvi.Checked = true;
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ID)); // ID
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY));
            lsvTerminal.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.Checked = true;
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME)); // Name
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY));
            lsvTerminal.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH)); // 사업장
            lvi.SubItems.Add("");
            lsvTerminal.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION));
            lvi.SubItems.Add("");
            lsvTerminal.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_ENTER));
            lvi.SubItems.Add("");
            lsvTerminal.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_EXIT));
            lvi.SubItems.Add("");
            lsvTerminal.Items.Add(lvi);
            lvi = new ListViewItem();
            lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_ADMIN));
            lvi.SubItems.Add("");
            lsvTerminal.Items.Add(lvi);

            InitData();
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        {
            for (int idx = 0; idx < SystemConfig.ServerConfig.NecessityField.nfCntEmploye; idx++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Employee[idx].Necessify)
                    lsvUser.Items[idx].Checked = true;
            }

            for (int idx = 0; idx < SystemConfig.ServerConfig.NecessityField.nfCntVisitor; idx++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Visitor[idx].Necessify)
                    lsvVisitor.Items[idx].Checked = true;
            }

            for (int idx = 0; idx < SystemConfig.ServerConfig.NecessityField.nfCntTerminal; idx++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Terminal[idx].Necessify)
                    lsvTerminal.Items[idx].Checked = true;
            }
        }

        public void Destroy()
        {
        }

        #endregion


        private void btnApplyUser_Click(object sender, EventArgs e)
        {
            for (int idx = 0; idx < lsvUser.Items.Count; idx++) // Item Count = cntContent
            {
                // 필수항목 체크
                if (idx < 2)
                {
                    if (lsvUser.Items[idx].Checked == false)
                    {
                        lsvUser.EnsureVisible(idx);
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_OBLIGATORY));
                        return;
                    }
                    SystemConfig.ServerConfig.NecessityField.Employee[idx].Necessify = true;
                }
                else
                {
                    if (lsvUser.Items[idx].Checked == true)
                        SystemConfig.ServerConfig.NecessityField.Employee[idx].Necessify = true;
                    else
                        SystemConfig.ServerConfig.NecessityField.Employee[idx].Necessify = false;
                }
            }

            // 수정된 자료 DB에 저장 (전체 삭제 후 필수 입력 항목 새로 저장)
            string strQ;
            strQ = "delete from iNecessityField where L_Type = 0";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("Fail to delete Necessitry Field.!!!");
                return;
            }
            // 새로 저장
            for (int nIndex = 0; nIndex < SystemConfig.ServerConfig.NecessityField.nfCntEmploye; nIndex++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Employee[nIndex].Necessify)
                {
                    byte[] len = new byte[4];
                    int nfType = 0;
                    retVal = SocketManager.UDBClient.dbRecordWrite("iNecessityField", 2,
                        "L_Type", UDBClient.DefColType.COL_LONG, nfType, 4,
                        "L_Index", UDBClient.DefColType.COL_LONG, nIndex, 4);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBoxEx.Show("Fail to save Necessitry Field.!!!");

                    }
                }
            }
            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
        }

        private void btnApplyVisitor_Click(object sender, EventArgs e)
        {
            for (int idx = 0; idx < lsvVisitor.Items.Count; idx++) // Item Count = cntContent
            {
                // 필수항목 체크
                if (idx < 2)
                {
                    if (lsvVisitor.Items[idx].Checked == false)
                    {
                        lsvVisitor.EnsureVisible(idx);
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_OBLIGATORY));
                        return;
                    }
                    SystemConfig.ServerConfig.NecessityField.Visitor[idx].Necessify = true;
                }
                else
                {
                    if (lsvVisitor.Items[idx].Checked == true)
                        SystemConfig.ServerConfig.NecessityField.Visitor[idx].Necessify = true;
                    else
                        SystemConfig.ServerConfig.NecessityField.Visitor[idx].Necessify = false;
                }
            }

            // 수정된 자료 DB에 저장 (전체 삭제 후 필수 입력 항목 새로 저장)
            string strQ;
            strQ = "delete from iNecessityField where L_Type = 1";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("Fail to delete Necessitry Field.!!!");
                return;
            }
            // 새로 저장
            for (int nIndex = 0; nIndex < SystemConfig.ServerConfig.NecessityField.nfCntVisitor; nIndex++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Visitor[nIndex].Necessify)
                {
                    byte[] len = new byte[4];
                    int nfType = 1;
                    retVal = SocketManager.UDBClient.dbRecordWrite("iNecessityField", 2,
                        "L_Type", UDBClient.DefColType.COL_LONG, nfType, 4,
                        "L_Index", UDBClient.DefColType.COL_LONG, nIndex, 4);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBoxEx.Show("Fail to save Necessitry Field.!!!");
                    }
                }

            }
            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
        }

        private void btnApplyTerminal_Click(object sender, EventArgs e)
        {
            for (int idx = 0; idx < lsvTerminal.Items.Count; idx++) // Item Count = cntContent
            {
                // 필수항목 체크
                if (idx < 2)
                {
                    if (lsvTerminal.Items[idx].Checked == false)
                    {
                        lsvTerminal.EnsureVisible(idx);
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_OBLIGATORY));
                        return;
                    }
                    SystemConfig.ServerConfig.NecessityField.Terminal[idx].Necessify = true;
                }
                else
                {
                    if (lsvTerminal.Items[idx].Checked == true)
                        SystemConfig.ServerConfig.NecessityField.Terminal[idx].Necessify = true;
                    else
                        SystemConfig.ServerConfig.NecessityField.Terminal[idx].Necessify = false;
                }
            }

            // 수정된 자료 DB에 저장 (전체 삭제 후 필수 입력 항목 새로 저장)
            string strQ;
            strQ = "delete from iNecessityField where L_Type = 2";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("Fail to delete Necessitry Field.!!!");
                return;
            }
            // 새로 저장
            for (int nIndex = 0; nIndex < SystemConfig.ServerConfig.NecessityField.nfCntTerminal; nIndex++)
            {
                if (SystemConfig.ServerConfig.NecessityField.Terminal[nIndex].Necessify)
                {
                    byte[] len = new byte[4];
                    int nfType = 2;
                    retVal = SocketManager.UDBClient.dbRecordWrite("iNecessityField", 2,
                        "L_Type", UDBClient.DefColType.COL_LONG, nfType, 4,
                        "L_Index", UDBClient.DefColType.COL_LONG, nIndex, 4);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        MessageBoxEx.Show("Fail to save Necessitry Field.!!!");

                    }
                }

            }
            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
        }

        private void btnApplyUser_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NCFIELDUSER);
        }
     
        private void btnApplyVisitor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NCFIELDVISITOR);
        }

        private void btnApplyTerminal_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_NCFILEDTERMINAL);
        }


    }
}
