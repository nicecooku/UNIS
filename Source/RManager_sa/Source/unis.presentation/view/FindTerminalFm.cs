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
using unis.common.file_IO;
using System.Threading;

namespace unis.presentation.view
{
    public partial class FindTerminalFm : BasicStyle3Fm
    {
        public delegate void FindUserDelegate(int id);
        public event FindUserDelegate onFind;
        public event FindUserDelegate onDoubleClick;

        public FindTerminalFm()
        {
            InitializeComponent();
            //InitControlText();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SEARCH_TERMINAL);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_FIND_TERMINAL);

            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            lblFindContents.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINDCONTENTS);
            grbOption.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINDOPTION);
            chkUpperLopper.Text = MultiLanguage.GetText(MultiLanUnique.TDC_UPLOPPER);
            chkFullChar.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FULLCHAR);
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_branch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            
            cbbClass.Items.Clear();
            cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ID));
            cbbClass.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME));
        }

        public override void InitFont()
        {
            base.InitFont();

            btnFind.Font = Font;
            btnClose.Font = Font;
        }

        private void FindUserFm_Load(object sender, EventArgs e)
        {
            cbbClass.SelectedIndex = 1;

            FileManager fileMgr = new FileManager();
            string strLatest = fileMgr.ReadToEnd(string.Format(@"{0}\config\FindTerminalLatestFindStr.dat", Global.StartupPath));
            if (!string.IsNullOrEmpty(strLatest))
            {              
                string[] strLatestArr = strLatest.Split(',');
                for (int i = 0; i < strLatestArr.Length; i++)
                {
                    if (!string.IsNullOrEmpty(strLatestArr[i]))
                        cbbFind.Items.Add(strLatestArr[i]);
                }
            }

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            Find();
        }

        private void Find()
        {
            lsvFind.Items.Clear();

            if (string.IsNullOrEmpty(cbbFind.Text) && cbbClass.SelectedIndex != 3 && cbbClass.SelectedIndex != 4)
                return;

            if (cbbClass.SelectedIndex == 0) // 아이디
            {
                bool isFind = false;

                foreach (Terminal tmn in SystemConfig.TerminalInfo.GetTerminals())
                {
                    isFind = false;
                    if (chkFullChar.Checked)
                    {
                        if (tmn.ID.ToString().Contains(cbbFind.Text))
                        {
                            isFind = true;
                        }
                    }
                    else
                    {
                        if (tmn.ID.ToString().Contains(cbbFind.Text))
                        {
                            isFind = true;
                        }
                    }
                    if (isFind)
                    {
                        if (onFind != null)
                            onFind(tmn.ID);

                        ListViewItem lvi = new ListViewItem(tmn.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                        lvi.SubItems.Add(tmn.Name);
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, tmn.Office));
                        lsvFind.Items.Add(lvi);
                    }
                }
            }
            else if (cbbClass.SelectedIndex == 1) // 이름
            {
                bool isFind = false;
                foreach (Terminal tmn in SystemConfig.TerminalInfo.GetTerminals())
                {
                    string strUsrName = tmn.Name;
                    string strFind = cbbFind.Text;
                    if (!chkUpperLopper.Checked)
                    {
                        strUsrName = strUsrName.ToUpper();
                        strFind = strFind.ToUpper();
                    }

                    isFind = false;
                    if (chkFullChar.Checked)
                    {
                        if (strUsrName == strFind)
                            isFind = true;
                    }
                    else
                    {
                        if (strUsrName.Contains(strFind))
                            isFind = true;
                    }
                    if (isFind)
                    {
                        if (onFind != null)
                            onFind(tmn.ID);

                        ListViewItem lvi = new ListViewItem(tmn.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                        lvi.SubItems.Add(tmn.Name);
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, tmn.Office));
                        lsvFind.Items.Add(lvi);
                    }
                }
            }

            if (!cbbFind.Items.Contains(cbbFind.Text) && !string.IsNullOrEmpty(cbbFind.Text))
                cbbFind.Items.Insert(0, cbbFind.Text);

            FileManager fileMgr = new FileManager();
            string strLatestFind = "";
            for (int i = 0; i < cbbFind.Items.Count; i++)
            {
                if (i > 10) break;
                strLatestFind += cbbFind.Items[i];
                strLatestFind += ",";
            }
            fileMgr.Write(string.Format(@"{0}\config\FindTerminalLatestFindStr.dat", Global.StartupPath), strLatestFind, System.IO.FileMode.Create);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lsvFind_MouseClick(object sender, MouseEventArgs e)
        {
            if (lsvFind.SelectedItems.Count < 1) return;
            onFind(Convert.ToInt32(lsvFind.SelectedItems[0].SubItems[0].Text));
        }

        private void lsvFind_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvFind.SelectedItems.Count < 1) return;
            onDoubleClick(Convert.ToInt32(lsvFind.SelectedItems[0].SubItems[0].Text));
            //this.Close();
        }

    }
}
