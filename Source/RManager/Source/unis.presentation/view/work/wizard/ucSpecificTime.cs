using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.socket.client;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.work.wizard
{
    public partial class ucSpecificTime : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(string code, string name, int authMode);
        public event UpdateDelegate onRegistry;

        public int m_workCodeIndex;

        WorkSetInfo m_workinfo;

        public ucSpecificTime()
        {
            InitializeComponent();

            cbbInoutMode.Items.Clear();
            cbbInoutMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE0));
            cbbInoutMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE1));
            cbbInoutMode.SelectedIndex = 0;
        }

        public void InitControlText()
        {
            lblWorkTimeName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTNAME);
            lblInoutMode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INOUT_MODE);
            lblWorkTimeCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTCODE);

            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADD_NEW);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

        }

        public void InitFont(Font font)
        {
            btnRegist.Font = font;
            btnDelete.Font = font;
        }

        public void InitData()
        {
            txtName.Text = "";
            cbbInoutMode.SelectedIndex = 0;
            m_workCodeIndex = -1;
        }

        public void Destroy()
        {
        }

        public bool SetWorkInfo(WorkSetInfo info, int count)
        {
            m_workinfo = info;

            for (int nIdx = count; nIdx < 100; nIdx++)
            {
                byte[] d_code = new byte[SIZE.CODE4 + 1];
                byte[] l_code = new byte[4];

                string strQ = string.Format("where c_code ='{0}'", nIdx.ToString().PadLeft(2, '0'));
                byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkShift", 1, strQ,
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    m_workCodeIndex = nIdx;
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    m_workCodeIndex = nIdx;
                    if (!info.Contains(string.Format("{0:d2}", nIdx)))
                        break;
                }
            }

            //byte[] d_code = new byte[SIZE.CODE4 + 1];
            //byte[] l_code = new byte[4];

            //string strQ = "where c_code like 'W%' order by c_code desc";
            //byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkShift", 1, strQ,
            //    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
            //    int nCode = Convert.ToInt32(strCode.Replace("W", ""));
            //    nCode = nCode + count;
            //    if (nCode > 9)
            //    {
            //        MessageBoxEx.Show("You have exceeded the maximum number of wizard generated.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        return false;
            //    }
            //    m_workCodeIndex = nCode;
            //}
            //else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            //{
            //    m_workCodeIndex = count;
            //}

            if (m_workCodeIndex > 99)
            {
                MessageBoxEx.Show("You have exceeded the maximum number of wizard generated.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            lsvWork.Items.Clear();
                       
            foreach (WorkSet item in info.Gets())
            {
                if (string.IsNullOrEmpty(item.Code)) continue;
                ListViewItem lvi = new ListViewItem(item.Code);
                lvi.Name = item.Code.ToString();
                lvi.SubItems.Add(item.Name);
                lsvWork.Items.Add(lvi);
            }

            string strAutoCode = string.Format("{0:00}", m_workCodeIndex);
            if (strAutoCode.Length > 2) strAutoCode = strAutoCode.Remove(2);
            ListViewItem lvi_n = new ListViewItem(strAutoCode);
            lvi_n.SubItems.Add("");
            lsvWork.Items.Add(lvi_n);
            txtCode.Text = strAutoCode;

            return true;
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (m_workinfo.Contains(txtCode.Text) || SystemConfig.WorkShiftInfo.Contains(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ENTER_WORKNAME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (onRegistry != null)
                onRegistry(txtCode.Text, txtName.Text, cbbInoutMode.SelectedIndex);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lsvWork.SelectedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_DELETELIST));
                return;
            }
            if (m_workinfo.Contains(lsvWork.SelectedItems[0].SubItems[0].Text))
            {
                m_workinfo.Remove(lsvWork.SelectedItems[0].SubItems[0].Text);
                lsvWork.Items.Remove(lsvWork.SelectedItems[0]);
            }


        }

        private void txtWorkName_TextChanged(object sender, EventArgs e)
        {
            lsvWork.Items[lsvWork.Items.Count - 1].SubItems[1].Text = txtName.Text;
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            lsvWork.Items[lsvWork.Items.Count - 1].SubItems[0].Text = txtCode.Text;
        }




    }
}
