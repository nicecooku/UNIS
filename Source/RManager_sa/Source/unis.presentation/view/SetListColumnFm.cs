using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common.file_IO;
using unis.common;
using unis.datamodel;
using System.Collections.Specialized;

namespace unis.presentation.view
{
    public partial class SetListColumnFm : BasicStyleFm
    {
        ColumnType m_type;

        //string[] m_monitorListColumn = { "TDS_TERMINAL", "TDS_USERID", "TDS_NAME", "TDC_UNIQUE_NUMBER", "TDS_BRANCH","TDS_DEPARTMENT", "TDS_TITLE", "TDS_LOCATION", "TDS_ACCESSGROUP", "TDS_CLASS", "TDS_MODE", "TDS_TYPE", "TDS_CARDSERIAL", "TDS_RESULT", "TDC_EXTERNAL_DEVICE", "TDC_PASS_COUNT" }; //{ "TDS_TERMINAL", "TDS_USERID", "TDS_NAME", "TDC_UNIQUE_NUMBER", "TDS_BRANCH", "TDS_LOCATION", "TDS_ACCESSGROUP", "TDS_CLASS", "TDS_MODE", "TDS_TYPE", "TDS_CARDSERIAL", "TDS_RESULT", "TDC_EXTERNAL_DEVICE", "TDC_PASS_COUNT" };
        const string m_monitorListColumn = "TDS_TERMINAL/120/true,TDS_USERID/120/true,TDS_NAME/120/true,TDC_UNIQUE_NUMBER/120/true,TDS_BRANCH/120/true,TDS_DEPARTMENT/120/true,TDS_TITLE/120/true,TDS_LOCATION/120/true,TDS_ACCESSGROUP/120/true,TDS_CLASS/120/true,TDS_MODE/120/true,TDS_TYPE/120/true,TDS_CARDSERIAL/120/true,TDS_RESULT/120/true,TDC_EXTERNAL_DEVICE/120/true,TDC_PASS_COUNT/120/true";

        //string[] m_terminalListColumn = { "TDS_NAME", "TDS_BRANCH", "TDC_INSTALL_TYPE", "TDS_FUNCTION", "TDS_ZONE_ENTER", "TDS_ZONE_EXIT", "TDC_REMOTE_CONTROL", "TDS_LOCATION", "TDS_IPADDRESS", "TDS_MACADDR", "TDS_VERSION", "TDS_TIMEZONE", "TDC_TYPE" };
        const string m_terminalListColumn = "TDS_NAME/120/true,TDS_BRANCH/120/true,TDC_INSTALL_TYPE/120/true,TDS_FUNCTION/120/true,TDS_ZONE_ENTER/120/true,TDS_ZONE_EXIT/120/true,TDC_REMOTE_CONTROL/120/true,TDS_LOCATION/120/true,TDS_IPADDRESS/120/true,TDS_MACADDR/120/true,TDS_VERSION/120/true,TDS_TIMEZONE/120/true,TDC_TYPE/120/true";

        //string[] m_employeeListColumn = { "TDS_NAME", "TDS_UNIQUEID", "TDS_LOCATION", "TDS_BRANCH", "TDS_DEPARTMENT", "TDS_TITLE", "TDS_AUTHORITY", "TDS_ACCESSGROUP", "TDS_CODE_TA", "TDS_CODE_PAYROLL", "TDS_CODE_MEAL", "TDS_FINGERPRINT_COUNT", "TDS_CARD_COUNT", "TDS_FACE_COUNT", "TDS_REG_SERVER" };
        const string m_employeeListColumn = "TDS_NAME/120/true,TDS_UNIQUEID/120/true,TDS_LOCATION/120/true,TDS_BRANCH/120/true,TDS_DEPARTMENT/120/true,TDS_TITLE/120/true,TDS_AUTHORITY/120/true,TDS_ACCESSGROUP/120/true,TDS_CODE_TA/120/true,TDS_CODE_PAYROLL/120/true,TDS_CODE_MEAL/120/true,TDS_FINGERPRINT_COUNT/120/true,TDS_CARD_COUNT/120/true,TDS_FACE_COUNT/120/true,TDS_IRIS_COUNT/120/true,TDS_REG_SERVER/120/true";

        //string[] m_visitorListColumn = { "TDS_NAME", "TDS_SOCIALID", "TDS_LOCATION", "TDS_VISITOR_COMPANY", "TDS_VISITOR_INFO", "TDS_ACCESSGROUP", "TDS_VISIT_BRANCH", "TDS_VISIT_DEPARTMENT", "TDS_VISIT_PERSON", "TDS_VISIT_PURPOSE", "TDS_FINGERPRINT_COUNT", "TDS_CARD_COUNT", /*"TDS_FACE_COUNT"*/ };
        const string m_visitorListColumn = "TDS_NAME/120/true,TDS_SOCIALID/120/true,TDS_LOCATION/120/true,TDS_VISITOR_COMPANY/120/true,TDS_VISITOR_INFO/120/true,TDS_ACCESSGROUP/120/true,TDS_VISIT_BRANCH/120/true,TDS_VISIT_DEPARTMENT/120/true,TDS_VISIT_PERSON/120/true,TDS_VISIT_PURPOSE/120/true,TDS_FINGERPRINT_COUNT/120/true,TDS_CARD_COUNT/120/true";

        //string[] m_blacklistListColumn = { "TDS_NAME", "TDC_UNIQUE_NUMBER", "TDS_CLASS", "TDS_ACCESSGROUP", "TDS_REGDATE" };
        const string m_blacklistListColumn = "TDS_NAME/120/true,TDC_UNIQUE_NUMBER/120/true,TDS_CLASS/120/true,TDS_ACCESSGROUP/120/true,TDS_REGDATE/120/true";

        public SetListColumnFm(ColumnType type)
        {
            InitializeComponent();

            m_type = type;
            init();

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SETCOLUMNS);
            //lblAuthenType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            //lblAuthenType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            btnApply.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnCancel.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_CANCEL);

            lblValid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VALIDCOLUMNS);
            lblInvalid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDCOLUMNS);

            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_size.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SIZE);
            col_visible.Text = "Visible";
        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnCancel.Font = Font;
        }

        private void init()
        {
            FileManager fileMgr = new FileManager();
            string str = null;
            string[] m_listColumn = null;
            if (m_type == ColumnType.Monitoring)
            {
                str = fileMgr.ReadToEnd(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(str))
                    m_listColumn = str.Split(',');
                else
                    m_listColumn = m_monitorListColumn.Split(',');
            }
            if (m_type == ColumnType.Terminal)
            {
                str = fileMgr.ReadToEnd(string.Format(@"{0}\config\TerminalListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(str))
                    m_listColumn = str.Split(',');
                else
                    m_listColumn = m_terminalListColumn.Split(',');
            }
            else if (m_type == ColumnType.Employee)
            {
                str = fileMgr.ReadToEnd(string.Format(@"{0}\config\EmployeeListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(str))
                    m_listColumn = str.Split(',');
                else
                    m_listColumn = m_employeeListColumn.Split(',');
            }
            else if (m_type == ColumnType.Visitor)
            {
                str = fileMgr.ReadToEnd(string.Format(@"{0}\config\VisitorListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(str))
                    m_listColumn = str.Split(',');
                else
                    m_listColumn = m_visitorListColumn.Split(',');

            }
            else if (m_type == ColumnType.Blacklist)
            {
                str = fileMgr.ReadToEnd(string.Format(@"{0}\config\BlacklistListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(str))
                    m_listColumn = str.Split(',');
                else
                    m_listColumn = m_blacklistListColumn.Split(',');

            }

            // Set the combobox
            StringCollection grades = new StringCollection();
            grades.AddRange(new string[] { "true", "false" });
            lsvData.AddEditableCell(-1, 1);
            lsvData.AddComboBoxCell(-1, 2, grades);


            for (int i = 0; i < m_listColumn.Length; i++)
            {
                if (string.IsNullOrEmpty(m_listColumn[i])) break;

                string[] strColArr = m_listColumn[i].Split('/');
                ListViewItem lvi = new ListViewItem(MultiLanguage.GetText(strColArr[0]));
                lvi.Name = strColArr[0];
                lvi.SubItems.Add(strColArr[1]);
                lvi.SubItems.Add(strColArr[2]);
                lsvData.Items.Add(lvi);
            }

        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string strColumns = "";
            for (int i = 0; i < lsvData.Items.Count; i++)
            {
                string str = lsvData.Items[i].Name.ToString(); str += "/"; //.SubItems[0].Text; str += "/";
                str += lsvData.Items[i].SubItems[1].Text; str += "/";
                str += lsvData.Items[i].SubItems[2].Text; str += ",";

                strColumns += str;
            }

            FileManager fileMgr = new FileManager();

            if (m_type == ColumnType.Monitoring)
            {
                fileMgr.Write(string.Format(@"{0}\config\MonitorListColumn.dat", Global.StartupPath), strColumns, System.IO.FileMode.Create);
            }
            else if (m_type == ColumnType.Terminal)
            {
                fileMgr.Write(string.Format(@"{0}\config\TerminalListColumn.dat", Global.StartupPath), strColumns, System.IO.FileMode.Create);
            }
            else if (m_type == ColumnType.Employee)
            {
                fileMgr.Write(string.Format(@"{0}\config\EmployeeListColumn.dat", Global.StartupPath), strColumns, System.IO.FileMode.Create);
            }
            else if (m_type == ColumnType.Visitor)
            {
                fileMgr.Write(string.Format(@"{0}\config\VisitorListColumn.dat", Global.StartupPath), strColumns, System.IO.FileMode.Create);

            }
            else if (m_type == ColumnType.Blacklist)
            {
                fileMgr.Write(string.Format(@"{0}\config\BlacklistListColumn.dat", Global.StartupPath), strColumns, System.IO.FileMode.Create);

            }
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            if (lsvInUse.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvInUse.SelectedItems.Count; i++)
                {
                    //lsvAvailable.Items.Add((ListViewItem)lsvInUse.SelectedItems[i].Clone());
                    lsvAvailable.Items.Add(new ListViewItem(lsvInUse.SelectedItems[i].Text) { Name = lsvInUse.SelectedItems[i].Name });
                }

                for (int i = lsvInUse.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvInUse.Items.RemoveAt(lsvInUse.SelectedItems[i].Index);
                }
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            if (lsvAvailable.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvAvailable.SelectedItems.Count; i++)
                {
                    lsvInUse.Items.Add(new ListViewItem(lsvAvailable.SelectedItems[i].Text) { Name = lsvAvailable.SelectedItems[i].Name });
                    //lsvInUse.Items.Add((ListViewItem)lsvAvailable.SelectedItems[i].Clone());
                }

                for (int i = lsvAvailable.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvAvailable.Items.RemoveAt(lsvAvailable.SelectedItems[i].Index);
                }
            }
        }

        private void btnAllRight_Click(object sender, EventArgs e)
        {
            if (lsvInUse.Items.Count > 0)
            {
                for (int i = 0; i < lsvInUse.Items.Count; i++)
                {
                    lsvAvailable.Items.Add(new ListViewItem(lsvInUse.Items[i].Text) { Name = lsvInUse.Items[i].Name });
                    //lsvAvailable.Items.Add((ListViewItem)lsvInUse.Items[i].Clone());
                }

                lsvInUse.Items.Clear();
            }
        }

        private void btnAllLeft_Click(object sender, EventArgs e)
        {
            if (lsvAvailable.Items.Count > 0)
            {
                for (int i = 0; i < lsvAvailable.Items.Count; i++)
                {
                    lsvInUse.Items.Add(new ListViewItem(lsvAvailable.Items[i].Text) { Name = lsvAvailable.Items[i].Name });
                    //lsvInUse.Items.Add((ListViewItem)lsvAvailable.Items[i].Clone());
                }

                lsvAvailable.Items.Clear();
            }
        }

        private void lsvUnused_ItemDrag(object sender, ItemDragEventArgs e)
        {
            lsvInUse.DoDragDrop(lsvInUse.SelectedItems, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void lsvUnused_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void lsvUnused_DragDrop(object sender, DragEventArgs e)
        {
            ListView.SelectedListViewItemCollection items = (ListView.SelectedListViewItemCollection)e.Data.GetData(typeof(ListView.SelectedListViewItemCollection));
            foreach (ListViewItem child in items)
            {
                //lsvInUse.Items.Add((ListViewItem)child.Clone());
                lsvInUse.Items.Add(new ListViewItem(child.Text) { Name = child.Name });
                child.Remove();
            }
        }

        private void lsvUse_ItemDrag(object sender, ItemDragEventArgs e)
        {
            lsvAvailable.DoDragDrop(lsvAvailable.SelectedItems, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void lsvUse_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void lsvUse_DragDrop(object sender, DragEventArgs e)
        {
            ListView.SelectedListViewItemCollection items = (ListView.SelectedListViewItemCollection)e.Data.GetData(typeof(ListView.SelectedListViewItemCollection));
            foreach (ListViewItem child in items)
            {
                lsvAvailable.Items.Add(new ListViewItem(child.Text) { Name = child.Name });
                child.Remove();
            }
        }











    }

    public enum ColumnType
    {
        Monitoring,
        Terminal,
        Employee,
        Visitor,
        Blacklist
    }
}
