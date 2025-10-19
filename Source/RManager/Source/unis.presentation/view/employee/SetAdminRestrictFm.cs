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

namespace unis.presentation.view.employee
{
    public partial class SetAdminRestrictFm : BasicStyle3Fm
    {
        public List<CodeName> UseAG;

        public SetAdminRestrictFm()
        {
            InitializeComponent();
        }

        private void SetAdminRestrictFm_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SET_ADMIN_RESTRICT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_ADMIN_ACCESS);

            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // Check Column
            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE); // Code
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME); // Name
            col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void RefreshData()
        {
            List<CodeName> lstCN = SystemConfig.AccessInfo.GetCodeNames();
            for (int i = 1; i < lstCN.Count; i++)
            {
                 ListViewItem lvi = new ListViewItem();
                 lvi.SubItems.Add(lstCN[i].Code);
                 lvi.SubItems.Add(lstCN[i].Name);
                 if (ContainCodeName(lstCN[i].Code))
                    lvi.Checked = true;
                lsvData.Items.Add(lvi);
            }
           
        }

        private bool ContainCodeName(string code)
        {
            foreach (CodeName cn in UseAG)
            {
                if (cn.Code == code)
                    return true;
            }
            return false;
        }

        private void ribbonButton1_Click(object sender, EventArgs e)
        {
            if (UseAG == null) return;

            //bool bResult = true;

            // 기존 Use Access Group 삭제
            UseAG = new List<CodeName>();

            // 체크된 Access Group List 생성
            int nCount = lsvData.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (lsvData.Items[i].Checked)
                {
                    CodeName cn = new CodeName();
                    cn.Code = lsvData.Items[i].SubItems[1].Text;
                    cn.Name = lsvData.Items[i].SubItems[2].Text;
                    //cn.ExInfo = lsvData.Items[i].SubItems[3].Text;
                    UseAG.Add(cn);
                }
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void ribbonButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
