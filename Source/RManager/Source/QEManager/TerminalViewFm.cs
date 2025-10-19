using System;
using System.Windows.Forms;
using unis.datamodel;
using unis.presentation.view;
using unis.presentation.view.terminal;
using unis.socket;

namespace QEManager
{
    public partial class TerminalViewFm : BasicStyleFm
    {
        public TerminalViewFm()
        {
            InitializeComponent();
        }

        private void TerminalViewFm_Load(object sender, EventArgs e)
        {
            DBFunction m_dbFunc = new DBFunction();
           SystemConfig.TerminalInfo = m_dbFunc.GetTerminals();

            foreach (Terminal item in SystemConfig.TerminalInfo.GetTerminals())
            {
                ListViewItem lvi = new ListViewItem();
                lvi.SubItems.Add(item.ID.ToString());
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add(item.IPAddr);
                lvi.SubItems.Add(item.MacAddr);
                lvi.SubItems.Add(item.Version);

                lsvTerminal.Items.Add(lvi);
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_INSERT);
            dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(itf_onUpdate);
            dlg.ShowDialog();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            CodeNames cns = new CodeNames();
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].Checked)
                    cns.Add(lsvTerminal.Items[i].SubItems[1].Text, "");
            }

            DeleteConfirmFm dletefm = new DeleteConfirmFm(MainClassType.Terminal, cns);
            dletefm.onDelete += new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
            dletefm.ShowDialog(this);
        }

        private void btnFirmwareUpgrade_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDlg = new OpenFileDialog();
                openFileDlg.RestoreDirectory = true;
                //openFileDlg.InitialDirectory = @"C:\";
                openFileDlg.Filter = "bin file(*.bin)|*.bin|All File(*.*)|*.*";
                openFileDlg.FilterIndex = 1;
                openFileDlg.Multiselect = false;
                openFileDlg.RestoreDirectory = true;
                if (openFileDlg.ShowDialog(this) == DialogResult.OK)
                {
                    FirmwareUpgradeFm fu = new FirmwareUpgradeFm(openFileDlg.FileName);
                    fu.ShowDialog(this);

                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void itf_onUpdate(JOB type, int tid)
        {
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (t == null) return;

            if (type == JOB.PROC_INSERT)
            {
                AddTerminalToList(t);
            }
            else if (type == JOB.PROC_MODIFY)
            {
                ModifyTerminalToList(t);
            }
        }

        private void AddTerminalToList(Terminal t)
        {
            ListViewItem lvi = new ListViewItem();
            lvi.SubItems.Add(t.ID.ToString());
            lvi.SubItems.Add(t.Name);

            lsvTerminal.Items.Add(lvi);

        }

        private void ModifyTerminalToList(Terminal t)
        {

        }

        void dletefm_onDelete(int id, bool isSucces)
        {
            for (int i = 0; i < lsvTerminal.Items.Count; i++)
            {
                if (Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text) == id && isSucces)
                {
                    lsvTerminal.Items[i].Remove();
                }
            }
        }

    }
}
