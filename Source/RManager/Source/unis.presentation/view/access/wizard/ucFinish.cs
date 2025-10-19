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

namespace unis.presentation.view.access.wizard
{
    public partial class ucFinish : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate();
        public event UpdateDelegate onAddNew;

        AccGroupList m_acclist;

        public ucFinish()
        {
            InitializeComponent();
        }

        public void InitControlText()
        {
            lblNewAccGroupList.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NEWACCGROUPLIST);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADD_NEW);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ACCGROUPNAME);
            col_accGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            col_accArea.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSAREA);
            col_accTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME);
            //col_timezone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);

            chkSetTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ACCGROUPTOTERMINAL);
            chkSetUser.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ACCGROUPTOUSER);
        }

        public void InitFont(Font font)
        {
            btnRegist.Font = font;
            btnDelete.Font = font;
        }

        public void InitData()
        {

        }

        public void Destroy()
        {

        }

        public void SetAccGroupList(AccGroupList acclist)
        {
            m_acclist = acclist;

            lsvAccGroup.Items.Clear();
            foreach (AccGroup item in m_acclist.Gets())
            {
                ListViewItem lvi = new ListViewItem(item.Name);
                lvi.Name = item.Name;
                lvi.SubItems.Add(item.AccTimeCode);
                lvi.SubItems.Add(item.AccAreaCode);                
                lvi.SubItems.Add(item.AccGroupCode);
                lsvAccGroup.Items.Add(lvi);
            }
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (onAddNew != null) onAddNew();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lsvAccGroup.SelectedItems.Count < 1) return;
            string name = lsvAccGroup.SelectedItems[0].SubItems[0].Text;
            lsvAccGroup.Items.RemoveByKey(name);
            m_acclist.Remove(name);

        }
    }
}
