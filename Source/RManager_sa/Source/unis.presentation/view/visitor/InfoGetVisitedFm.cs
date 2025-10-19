using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.presentation.view.visitor;
using unis.common;
using unis.common.file_IO;
using unis.datamodel;
using System.IO;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.visitor
{
#if _UNIS_BASIC
    public partial class InfoGetVisitedFm : BasicStyle3Fm_Basic
#else
    public partial class InfoGetVisitedFm : BasicStyle3Fm
#endif
    {
        private LogManager log = new common.LogManager(LogType.Manager);
        public delegate void UpdateDelegate(InfoGetVisitedFm InfoGetVisited);
        public event UpdateDelegate onUpdate;

        #region

        public string d_name;
        public string d_unique;
        public string d_regdate;
        public string d_company;
        public string d_info;
        public string d_phone;
        public string d_email;
        public string d_address;
        public string d_remark;

        #endregion


        public InfoGetVisitedFm()
        {
            InitializeComponent();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_GETVISITED);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_VISITOR_GETREGISTERED);

            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            btnSelect.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            string[] m_listColumn = { "TDS_NAME", "TDS_SOCIALID", "TDS_LAST_VISITING_DATE", "TDS_VISITOR_COMPANY", "TDS_VISITOR_INFO" };
            //List<string> m_colLst;
            lsvVisited.Columns.Clear();
            foreach (string item in m_listColumn)
            {
                ColumnHeader column = new ColumnHeader();
                column.Text = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                column.Width = 120;
                column.TextAlign = HorizontalAlignment.Center;
                lsvVisited.Columns.Add(column);
            }
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSelect.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;
#if _UNIS_BASIC
            // [선택]
            btnSelect.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnSelect.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnSelect.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnSelect.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [삭제]
            btnDelete.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDelete.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
#endif
        }

        private void InfoGetVisitedFm_Load(object sender, EventArgs e)
        {
            GetVisitedFinishData();
        }

        private void GetVisitedFinishData()
        {
            DBFunction dbFunc = new DBFunction();
            List<Visited> visiteds = dbFunc.GetVisitedList();
            foreach (Visited visited in visiteds)
            {
                ListViewItem lvi = new ListViewItem(visited.Name);
                lvi.SubItems.Add(visited.Unique);
                //string date;
                lvi.SubItems.Add(visited.LastDate);
                lvi.SubItems.Add(visited.Company);
                lvi.SubItems.Add(visited.Info);
                lsvVisited.Items.Add(lvi);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lsvVisited.SelectedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
            }
            else
            {
                //int nSel = lsvVisited.SelectedItems[0].Index;

                string name, unique, lastdate, company, info;

                name = lsvVisited.SelectedItems[0].SubItems[0].Text;
                unique = lsvVisited.SelectedItems[0].SubItems[1].Text;
                lastdate = lsvVisited.SelectedItems[0].SubItems[2].Text;
                company = lsvVisited.SelectedItems[0].SubItems[3].Text;
                info = lsvVisited.SelectedItems[0].SubItems[4].Text;


                Visited visited = new Visited();

                byte[] regdate = new byte[SIZE.DATETIME + 1]; byte[] l_regdate = new byte[4];
                byte[] phone = new byte[SIZE.PHONE + 1]; byte[] l_phone = new byte[4];
                byte[] email = new byte[SIZE.EMAIL + 1]; byte[] l_email = new byte[4];
                byte[] address = new byte[SIZE.ADDRESS + 1]; byte[] l_address = new byte[4];
                byte[] remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

                string strQ;
                strQ = string.Format("where C_Unique = '{0}'", unique);
                byte retVal = SocketManager.UDBClient.dbRecordRead("tVisited", 5, strQ,
                    "C_RegDate", UDBClient.DefColType.COL_CHAR, regdate, regdate.Length, l_regdate,
                    "C_Phone", UDBClient.DefColType.COL_VCHAR, phone, phone.Length, l_phone,
                    "C_Email", UDBClient.DefColType.COL_CHAR, email, email.Length, l_email,
                    "C_Address", UDBClient.DefColType.COL_VCHAR, address, address.Length, l_address,
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, remark, remark.Length, l_remark);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (onUpdate != null)
                    {
                        d_name = name;
                        d_unique = unique;
                        d_regdate = Common.GetString(regdate);
                        d_company = company;
                        d_info = info;
                        d_phone = Common.GetString(phone);
                        d_email = Common.GetString(email);
                        d_address = Common.GetString(address);
                        d_remark = Common.GetString(remark);
                        onUpdate(this);

                        this.Close();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lsvVisited.SelectedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            else
            {
                //int nIdx = lsvVisited.SelectedItems[0].Index;

                string strQ;
                strQ = string.Format("where C_Unique = '{0}'", lsvVisited.SelectedItems[0].SubItems[1].Text);
                byte retVal = SocketManager.UDBClient.dbRecordDelete("tVisited", strQ);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvVisited.SelectedItems[0].Remove();
                    //SystemConfig.VisitedInfo.Remove(lsvVisited.Items[nIdx].SubItems[1].Text);
                }
                else
                {
                    log.Error("[D:tVisited] Fail to Delete");
                }

            }
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                for (int idx = 0; idx < lsvVisited.Items.Count; idx++)
                {
                    if (lsvVisited.Items[idx].SubItems[0].Text == txtFind.Text ||
                        lsvVisited.Items[idx].SubItems[1].Text == txtFind.Text)
                    {
                        lsvVisited.SelectedItems.Clear();
                        lsvVisited.Items[idx].EnsureVisible();
                        lsvVisited.Items[idx].Selected = true;
                        lsvVisited.Items[idx].Focused = true;
                        lsvVisited.Focus();
                        return;
                    }
                }


            }
        }
    }
}
