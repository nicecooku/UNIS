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

namespace unis.presentation.view.setting
{
    public partial class SetFingerOrderFm : BasicStyle2Fm
    {
        public string FingerOrder { get; set; }

        public SetFingerOrderFm(string fo)
        {
            InitializeComponent();

            //InitControlText();

            FingerOrder = fo;
            RefreshFingerOrder();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_FINGER_ORDER);

            // Text 변경
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FPORDER);
                                                                                        
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET);
            btnPrev.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_PREV);
            btnNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_NEXT);
            btnTop.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_TOP);
            btnBottom.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOVE_BOTTOM);

            col_finger.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGER_NAME);

        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnBottom.Font = Font;
            btnCancel.Font = Font;
            btnNext.Font = Font;
            btnPrev.Font = Font;
            btnReset.Font = Font;
            btnTop.Font = Font;
            
        }

        private void RefreshFingerOrder()
        {
            lsvFinger.Items.Clear();

            // 손가락 명칭 입력
            string str;
            //long fpIdx;
            for (int i = 0; i < 10; i++)
            {
                string strFPIndex = FingerOrder.Substring(i, 1);
                str = Common.GetFingerName(Convert.ToInt32(strFPIndex) + 1);
                ListViewItem lvi = new ListViewItem(strFPIndex);
                lvi.SubItems.Add(str);
                lsvFinger.Items.Add(lvi);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            FingerOrder = Global.DEF_FINGER_ORDER;
            RefreshFingerOrder();

        }


        private void btnTop_Click(object sender, EventArgs e)
        {
            if (lsvFinger.SelectedItems.Count > 0)
            {
                ListViewItem lvi = lsvFinger.SelectedItems[0];
                lsvFinger.Items.Remove(lvi);
                lsvFinger.Items.Insert(0, lvi);
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (lsvFinger.SelectedItems.Count > 0)
            {
                ListViewItem lvi = lsvFinger.SelectedItems[0];
                int idx = lvi.Index;
                if (0 < idx)
                {
                    lsvFinger.Items.Remove(lvi);
                    lsvFinger.Items.Insert(idx - 1, lvi);
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (lsvFinger.SelectedItems.Count > 0)
            {
                ListViewItem lvi = lsvFinger.SelectedItems[0];
                int idx = lvi.Index;
                if (lsvFinger.Items.Count > idx + 1)
                {
                    lsvFinger.Items.Remove(lvi);
                    lsvFinger.Items.Insert(idx + 1, lvi);
                }
            }
        }

        private void btnBottom_Click(object sender, EventArgs e)
        {
            if (lsvFinger.SelectedItems.Count > 0)
            {
                ListViewItem lvi = lsvFinger.SelectedItems[0];
                lsvFinger.Items.Remove(lvi);
                lsvFinger.Items.Insert(lsvFinger.Items.Count, lvi);
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            FingerOrder = "";
            for (int i = 0; i < lsvFinger.Items.Count; i++)
            {
                FingerOrder += lsvFinger.Items[i].SubItems[0].Text;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // 빈값이라면 기본값으로 바꿈
            if (string.IsNullOrEmpty(FingerOrder.Trim()) || FingerOrder.Length != 10)
                FingerOrder = Global.DEF_FINGER_ORDER;

            this.Close();
        }






    }
}
