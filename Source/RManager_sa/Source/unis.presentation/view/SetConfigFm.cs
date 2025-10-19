using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.socket.client;
using unis.datamodel;
using unis.common;
using unis.common.file_IO;

namespace unis.presentation.view
{
    public partial class SetConfigFm : BasicStyle3Fm
    {
        //List<string> m_colLst;

        public int m_nCntContent = 0;

        public stDefContent[] m_stDefContent;// = new stDefContent[100];
        public stDefContent[] m_stUseContent;// = new stDefContent[100];
        public byte m_nPageContent;
        public byte m_fSameMerge;


        public SetConfigFm()
        {
            InitializeComponent();
            //InitControlText();

            //FileManager fileMgr = new FileManager();
            //string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\MealListColumn.dat", Global.StartupPath));
            //string[] strTemp = strReadDat.Split(new char[] { ',' });
            //m_colLst = strTemp.ToList();

        }

        private void SetConfigFm_Load(object sender, EventArgs e)
        {
            lsvSelectColumn.AddEditableCell(-1, 2);

            RefreshConfigOption();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_CONFIG);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_SETSEARCHCONTENTS);

            lbSelectColumnView.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_COLUMN);
            //Button Text
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET);
            btnMovePrev.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_PREV);
            btnMoveNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_NEXT);
            btnMoveTop.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_TOP);
            btnMoveBottom.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_BOTTOM);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_content.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONTENT);
            col_size.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SIZE);
            col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnCancel.Font = Font;
            btnMoveBottom.Font = Font;
            btnMoveNext.Font = Font;
            btnMovePrev.Font = Font;
            btnMoveTop.Font = Font;
            btnReset.Font = Font;
            
        }
              
        private void RefreshConfigOption()
        {

            lsvSelectColumn.Items.Clear();
            // 사용자 Content 표시
            for (int idx = 0; idx < m_nCntContent; idx++)
            {
                ListViewItem lsv = new ListViewItem();
                lsv.SubItems.Add(m_stDefContent[m_stUseContent[idx].nDefIndex].strTitle);
                lsv.SubItems.Add(m_stUseContent[idx].nColSize.ToString());
                lsv.SubItems.Add("");
                lsvSelectColumn.Items.Add(lsv);

                if (m_stUseContent[idx].fOutput == 1)
                {
                    lsvSelectColumn.Items[idx].Checked = true;
                }
                else if (m_stUseContent[idx].fOutput == 2)  //필수항목
                {
                    lsvSelectColumn.Items[idx].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY);
                    lsvSelectColumn.Items[idx].Checked = true;
                }
                else
                {
                    lsvSelectColumn.Items[idx].Checked = false;
                }

                lsvSelectColumn.Items[idx].Name = m_stUseContent[idx].nDefIndex.ToString();
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            for (int idx = 0; idx < m_nCntContent; idx++)
            {
                //필수항목 체크                
                if (lsvSelectColumn.Items[idx].SubItems[3].Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDC_OBLIGATORY)))
                {
                    if (lsvSelectColumn.Items[idx].Checked == false)
                    {
                        lsvSelectColumn.Items[idx].Selected = true;
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHECK_OBLIGATORY));
                        return;
                    }
                    m_stUseContent[idx].fOutput = 2;
                }
                else    //일반항목
                {
                    m_stUseContent[idx].fOutput = (byte)(lsvSelectColumn.Items[idx].Checked ? 1 : 0);
                }
                m_stUseContent[idx].nDefIndex = Convert.ToByte(lsvSelectColumn.Items[idx].Name);
                               
                int nSize = Convert.ToInt32(lsvSelectColumn.Items[idx].SubItems[2].Text);
                if (nSize > 255)
                {
                    MessageBoxEx.Show("Max Size 255", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //lsvSelectColumn.Items[idx].Focused = true;
                    lsvSelectColumn.Items[idx].Selected = true;
                    lsvSelectColumn.Items[idx].EnsureVisible();
                    return;
                }
                m_stUseContent[idx].nColSize = (byte)nSize;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            for (int idx = 0; idx < m_nCntContent; idx++)
            {
                m_stUseContent[idx].nDefIndex = m_stDefContent[idx].nDefIndex;
                m_stUseContent[idx].fOutput = m_stDefContent[idx].fOutput;
            }
            m_nPageContent = 100;   //페이지 구분 index(100:구분없음)
            m_fSameMerge = 0;   //Merge 사용안함.

            RefreshConfigOption();
        }

        private void btnMovePrev_Click(object sender, EventArgs e)
        {
            int nItem = lsvSelectColumn.SelectedIndices[0];
            if (nItem < 0) return;  //선택된것 없음
            if (nItem == 0) return; //맨앞

            //한칸앞에 복사 ==> 해당 Item 삭제

            ListViewItem lsv = new ListViewItem();
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[1].Text);
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[2].Text);
            lsv.SubItems.Add("");
            lsvSelectColumn.Items.Insert(nItem - 1, lsv);
            lsvSelectColumn.Items[nItem - 1].Name = lsvSelectColumn.Items[nItem + 1].Name;
            lsvSelectColumn.Items[nItem - 1].Checked = lsvSelectColumn.Items[nItem + 1].Checked;
            lsvSelectColumn.Items[nItem + 1].Remove();

            //선택표시
            lsvSelectColumn.Items[nItem - 1].Selected = true;
        }

        private void btnMoveNext_Click(object sender, EventArgs e)
        {
            int nItem = lsvSelectColumn.SelectedIndices[0];
            if (nItem < 0) return;  //선택된것 없음
            int nCount = lsvSelectColumn.Items.Count;
            if (nItem == nCount - 1) return; //맨뒤

            //한칸앞에 복사 ==> 해당 Item 삭제

            ListViewItem lsv = new ListViewItem();
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[1].Text);
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[2].Text);
            lsv.SubItems.Add("");
            lsvSelectColumn.Items.Insert(nItem + 2, lsv);
            lsvSelectColumn.Items[nItem + 2].Name = lsvSelectColumn.Items[nItem].Name;
            lsvSelectColumn.Items[nItem + 2].Checked = lsvSelectColumn.Items[nItem].Checked;
            lsvSelectColumn.Items[nItem].Remove();

            //선택표시
            lsvSelectColumn.Items[nItem + 1].Selected = true;
        }

        private void btnMoveTop_Click(object sender, EventArgs e)
        {
            int nItem = lsvSelectColumn.SelectedIndices[0];
            if (nItem < 0) return;  //선택된 것 없음
            if (nItem == 0) return; //맨앞

            //맨앞에 복사
            ListViewItem lsv = new ListViewItem();
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[1].Text);
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[2].Text);
            lsv.SubItems.Add("");
            lsvSelectColumn.Items.Insert(0, lsv);
            lsvSelectColumn.Items[0].Name = lsvSelectColumn.Items[nItem + 1].Name;
            lsvSelectColumn.Items[0].Checked = lsvSelectColumn.Items[nItem + 1].Checked;
            lsvSelectColumn.Items[nItem + 1].Remove();

            //선택표시
            lsvSelectColumn.Items[0].Selected = true;
        }

        private void btnMoveBottom_Click(object sender, EventArgs e)
        {
            int nItem = lsvSelectColumn.SelectedIndices[0];
            if (nItem < 0) return;  //선택된 것 없음
            int nCount = lsvSelectColumn.Items.Count;
            if (nItem == nCount - 1) return; //맨뒤

            //맨뒤에 복사
            ListViewItem lsv = new ListViewItem();
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[1].Text);
            lsv.SubItems.Add(lsvSelectColumn.Items[nItem].SubItems[2].Text);
            lsv.SubItems.Add("");
            lsvSelectColumn.Items.Insert(nCount, lsv);
            lsvSelectColumn.Items[nCount].Name = lsvSelectColumn.Items[nItem].Name;
            lsvSelectColumn.Items[nCount].Checked = lsvSelectColumn.Items[nItem].Checked;
            lsvSelectColumn.Items[nItem].Remove();

            //선택표시
            lsvSelectColumn.Items[nCount - 1].Selected = true;
        }

      
    }
}
