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

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_Holiday : UserControl, IBasicStyle
    {
        public byte[] m_holidaytmp = new byte[300];

        public ucTerminalOption_Holiday()
        {
            InitializeComponent();

            cbbType.Items.Add("1");
            cbbType.Items.Add("2");
            cbbType.Items.Add("3");
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbInput.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_INPUT);

            lblType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);

            col_num.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NUMBER);
            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
        }

        public void InitFont(Font font)
        {
            cbbType.Font = font;
            btnAdd.Font = font;
            btnDelete.Font = font;
        }

        public void InitData()
        {
            SetHoliday();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void SetHoliday()
        {
            int i;
            lsvHoliday.Items.Clear();

            ListViewItem[] items = new ListViewItem[100];
            for (i = 0; i < 100; i++)
            {
                ListViewItem lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add("");
                lvi.SubItems.Add("");
                items[i] = lvi;
            }
            lsvHoliday.Items.AddRange(items);

            cbbType.SelectedIndex = 0;

            for (i = 0; i < 100; i++)
            {
                int m, d, n;
                m = m_holidaytmp[i * 3];
                d = m_holidaytmp[i * 3 + 1];
                n = m_holidaytmp[i * 3 + 2];

                string strHoliday, strType;
                if ((m > 0 && m <= 12) && (d > 0 && d <= 31))
                {
                    strHoliday = string.Format("{0:d2}/{1:d2}", m, d);
                    strType = string.Format("{0}", n);
                    lsvHoliday.Items[i].SubItems[1].Text = strHoliday;
                    lsvHoliday.Items[i].SubItems[2].Text = strType;
                }
                else
                {
                    m_holidaytmp[i * 3] = 0x00;
                    m_holidaytmp[i * 3 + 1] = 0x00;
                    m_holidaytmp[i * 3 + 2] = 0x00;
                }
            }
        }

        private void lsvHoliday_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nitem = -1;
            if (lsvHoliday.SelectedIndices.Count == 0 || (nitem = lsvHoliday.SelectedIndices[0]) < 0)
            {
                MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT);
                return;
            }

            string strDate, strType;
            strDate = lsvHoliday.Items[nitem].SubItems[1].Text;
            strType = lsvHoliday.Items[nitem].SubItems[2].Text;

            if (!string.IsNullOrEmpty(strDate) && !string.IsNullOrEmpty(strType))
            {
                string[] strArr = strDate.Split(new char[] { '/' });
                int nMonth = Convert.ToInt32(strArr[0]);
                int nDay = Convert.ToInt32(strArr[1]);
                DateTime dt = new DateTime(mcHoliday.TodayDate.Year, nMonth, nDay);

                mcHoliday.SelectionRange = new SelectionRange(dt, dt);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int nitem = -1;
            if (lsvHoliday.SelectedIndices.Count == 0 || (nitem = lsvHoliday.SelectedIndices[0]) < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            for (int i = 0; i < lsvHoliday.Items.Count; i++)
            {
                if (lsvHoliday.Items[i].SubItems[1].Text == string.Format("{0:d2}/{1:d2}", mcHoliday.SelectionStart.Month, mcHoliday.SelectionStart.Day) &&
                    lsvHoliday.Items[i].SubItems[2].Text == (cbbType.SelectedIndex + 1).ToString())
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_DATE));
                    return;
                }
            }

            lsvHoliday.Items[nitem].SubItems[1].Text = string.Format("{0:d2}/{1:d2}", mcHoliday.SelectionStart.Month, mcHoliday.SelectionStart.Day);
            lsvHoliday.Items[nitem].SubItems[2].Text = (cbbType.SelectedIndex + 1).ToString();

            m_holidaytmp[nitem * 3] = (byte)mcHoliday.SelectionStart.Month;
            m_holidaytmp[nitem * 3 + 1] = (byte)mcHoliday.SelectionStart.Day;
            m_holidaytmp[nitem * 3 + 2] = (byte)(cbbType.SelectedIndex + 1);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int nitem = lsvHoliday.SelectedIndices[0];
            if (nitem < 0)
            {
                MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT);
                return;
            }

            lsvHoliday.Items[nitem].SubItems[1].Text = "";
            lsvHoliday.Items[nitem].SubItems[2].Text = "";

            m_holidaytmp[nitem * 3] = 0;
            m_holidaytmp[nitem * 3 + 1] = 0;
            m_holidaytmp[nitem * 3 + 2] = 0;
        }
    }
}
