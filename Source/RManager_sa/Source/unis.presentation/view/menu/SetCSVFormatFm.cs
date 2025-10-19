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
using unis.common.file_IO;

namespace unis.presentation.view.menu
{
    public partial class SetCSVFormatFm : BasicStyleFm
    {
        public string[] m_fieldName;
        public List<int> m_selectedField;

        public SetCSVFormatFm()
        {
            InitializeComponent();
        }

        private void SetCSVFormatFm_Load(object sender, EventArgs e)
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_SET_CSV_FORMAT); // Title

            lblPossible.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_FIELD);
            lblSelected.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_FIELD);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            //GetDlgItem(IDC_FR_SETTING)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO));

            //출입문 목록 리스트 정의            
            col_ableNo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_ableName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            // Row의 간격을 넓이기 위해 사용

            col_selectNo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_selectName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);


            RefreshData();
        }



        void RefreshData()
        {
            //ListViewItem lvi = new ListViewItem("1");
            //lvi.Name = "1";
            //lvi.SubItems.Add(m_fieldName[1]);
            //lsvSelected.Items.Add(lvi);

            ListViewItem lvi;
            for (int i = 1; i < m_fieldName.Length; i++)
            {
                lvi = new ListViewItem((i).ToString());
                lvi.Name = (i).ToString();
                lvi.SubItems.Add(m_fieldName[i]);

                if (m_selectedField.Contains((i)))
                    lsvSelected.Items.Add(lvi);
                else
                    lsvAble.Items.Add(lvi);

            }
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            if (lsvAble.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvAble.SelectedItems.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvAble.SelectedItems[i].SubItems[0].Text);
                    lvi.SubItems.Add(lsvAble.SelectedItems[i].SubItems[1].Text);
                    lsvSelected.Items.Add(lvi);
                }

                for (int i = lsvAble.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvAble.Items.RemoveAt(lsvAble.SelectedItems[i].Index);
                }
            }
            lsvSelected.SortColumn(0, true);
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            if (lsvSelected.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvSelected.SelectedItems.Count; i++)
                {
                    if (lsvSelected.SelectedItems[i].Index == 0) continue;

                    ListViewItem lvi = new ListViewItem(lsvSelected.SelectedItems[i].SubItems[0].Text);
                    lvi.SubItems.Add(lsvSelected.SelectedItems[i].SubItems[1].Text);
                    lsvAble.Items.Add(lvi);
                }

                for (int i = lsvSelected.SelectedItems.Count - 1; i >= 0; i--)
                {
                    if (lsvSelected.SelectedItems[i].Index == 0) continue;
                    lsvSelected.Items.RemoveAt(lsvSelected.SelectedItems[i].Index);
                }
            }

            lsvAble.SortColumn(0, true);
        }

        private void btnAllRight_Click(object sender, EventArgs e)
        {
            if (lsvAble.Items.Count > 0)
            {
                for (int i = 0; i < lsvAble.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvAble.Items[i].SubItems[0].Text);
                    lvi.SubItems.Add(lsvAble.Items[i].SubItems[1].Text);
                    lsvSelected.Items.Add(lvi);
                }

                lsvAble.Items.Clear();
            }
            lsvSelected.SortColumn(0, true);
        }

        private void btnAllLeft_Click(object sender, EventArgs e)
        {
            if (lsvSelected.Items.Count > 0)
            {
                for (int i = 1; i < lsvSelected.Items.Count; i++)
                {
                    if (lsvSelected.Items[i].Index == 0) continue;

                    ListViewItem lvi = new ListViewItem(lsvSelected.Items[i].SubItems[0].Text);
                    lvi.SubItems.Add(lsvSelected.Items[i].SubItems[1].Text);
                    lsvAble.Items.Add(lvi);
                }

                //lsvSelected.Items.Clear();
                for (int i = lsvSelected.Items.Count - 1; i >= 0; i--)
                {
                    if (lsvSelected.Items[i].Index == 0) continue;
                    lsvSelected.Items.RemoveAt(lsvSelected.Items[i].Index);
                }
            }
            lsvAble.SortColumn(0, true);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            m_selectedField.Clear();
            string strSelect = "";
            for (int i = 0; i < lsvSelected.Items.Count; i++)
            {
                strSelect += lsvSelected.Items[i].SubItems[0].Text;
                strSelect += ",";

                m_selectedField.Add(Convert.ToInt32(lsvSelected.Items[i].SubItems[0].Text));
            }
            FileManager fileMgr = new FileManager();
            fileMgr.Write(string.Format(@"{0}\config\UserCSVFormat.dat", Global.StartupPath), strSelect, System.IO.FileMode.Create);

            this.DialogResult = DialogResult.OK;
            this.Close();            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
