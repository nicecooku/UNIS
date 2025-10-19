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
    public partial class ucTerminalMCPOption_Reader : UserControl, IBasicStyle
    {
        /// <summary>
        /// Selected reader index
        /// </summary>
        int m_readerIndex;
        string[] strReaders = new string[(int)_readerTypes.MAX_TYPE];

        public ReaderOptions[] m_reader = new ReaderOptions[Global.MAX_CP040_READER];

        string[] m_ReaderType = new string[25] 
        {
	        "CPMASTER",
	        "VSR20DSC",
	        "VSR20DRF",
	        "ACF100",
	        "AC1000",
	        "AC2100",
	        "AC4000",
	        "AC5000",
	        "AC6000",
	        "SR100",
	        "WIEGAND",
	        "UNKNOWN",
	        "OEM",
	        "AC7000",
	        "AC2200",
	        "HID",
	        "FMD",
	        "SW101 M2",
	        "eNBioAccess-T1",
	        "eNBioAccess-T2",
	        "eNBioAccess-T3",
	        "AC1100",
	        "UNKNOWN",
	        "UNKNOWN",
	        "UNKNOWN"
	    };

        public ucTerminalMCPOption_Reader()
        {
            InitializeComponent();
            m_readerIndex = 0;

            for (int i = 0; i < Global.MAX_CP040_READER; i++)
            {
                m_reader[i].partlock = new byte[1];
                m_reader[i].pb = new ReaderPassback();
                m_reader[i].pb.entry = new byte[4];
                m_reader[i].pb.exit = new byte[4];
            }
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            lblReader.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER);
            lblReaderType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FIELD);
            lblLock.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCK);
            lblPartition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARTITION);
            lblLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LEVEL);
            lblMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            lblOpenTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OPENTIME);

            lblAntipassback.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK);
            lblEnterZone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_ENTER);
            lblExitZone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ZONE_EXIT);
            lblAntiType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            lblLockoutTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCKOUT_DURATION);

            lblAccMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_MODE);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            cbbReader.Items.Clear();
            for (int i = 0; i < 8; i++)
            {
                cbbReader.Items.Add(i.ToString());
            }
            cbbReader.Items.Add("Wiegand 1");
            cbbReader.Items.Add("Wiegand 2");
            cbbReader.Items.Add("Wiegand 3");
            cbbReader.Items.Add("Wiegand 4");
            cbbReader.SelectedIndex = 0;

            cbbReaderType.Items.Clear();

            strReaders[0] = _readerTypes.CPMASTER.ToString();
            strReaders[1] = _readerTypes.VSR20DSC.ToString();
            strReaders[2] = _readerTypes.VSR20DRF.ToString();
            strReaders[3] = _readerTypes.ACF100.ToString();
            strReaders[4] = _readerTypes.AC1000.ToString();
            strReaders[5] = _readerTypes.AC2100.ToString();
            strReaders[6] = _readerTypes.AC4000.ToString();
            strReaders[7] = _readerTypes.AC5000.ToString();
            strReaders[8] = _readerTypes.AC6000.ToString();
            strReaders[9] = _readerTypes.SR100.ToString();
            strReaders[10] = _readerTypes.WIEGAND.ToString();
            strReaders[11] = _readerTypes.UNKNOWN.ToString();
            strReaders[12] = _readerTypes.OEM.ToString();
            strReaders[13] = _readerTypes.AC7000.ToString();
            strReaders[14] = _readerTypes.AC2200.ToString();
            strReaders[15] = _readerTypes.HID.ToString();
            strReaders[16] = _readerTypes.FMD.ToString();
            strReaders[17] = "SW101 M2";
            strReaders[18] = "eNBioAccess-T1";
            strReaders[19] = "eNBioAccess-T2";
            strReaders[20] = "eNBioAccess-T3";
            strReaders[21] = "AC1100";

            for (int i = 0; i < strReaders.Length; i++)
            {
                if (strReaders[i] == null)
                    cbbReaderType.Items.Add(_readerTypes.UNKNOWN.ToString());
                else
                    cbbReaderType.Items.Add(strReaders[i]);
            }

            cbbReaderType.SelectedIndex = 0;

            cbbReaderType.Enabled = false;

            cbbMode.Items.Clear();
            cbbMode.Items.Add("Access");
            //cbbMode.Items.Add("ARM/DISARM");
            //cbbMode.Items.Add("ALL");
            cbbMode.Items.Add("Access+Security");
            cbbMode.Items.Add("Access+Security+Card");
            cbbMode.SelectedIndex = 0;

            cbbEnterZone.Items.Clear();
            cbbExitZone.Items.Clear();
            //cbbEnterZone.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE)));
            //cbbExitZone.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE)));
            unis.socket.DBFunction dbFunction = new socket.DBFunction();
            CodeNames cns =           dbFunction.GetCodeNameList( DBTable.cPassback);
            foreach (CodeName cn in cns.GetCodeNames())
            {
                cbbEnterZone.Items.Add(Common.GetCodeNameString(cn));
                cbbExitZone.Items.Add(Common.GetCodeNameString(cn));
            }
            cbbEnterZone.SelectedIndex = 0;
            cbbExitZone.SelectedIndex = 0;

            cbbAntiType.Items.Clear();
            cbbAntiType.Items.Add("Disabled");
            cbbAntiType.Items.Add("Hard");
            cbbAntiType.Items.Add("Soft");
            cbbAntiType.Items.Add("Timed");
            cbbAntiType.SelectedIndex = 0;

            txtlevel.MaxLength = 3;
            txtOpenTime.MaxLength = 3;

            cbbAccMode.Items.Clear();
            cbbAccMode.Items.Add("Access"); //ACCESS, DISABLED
            cbbAccMode.Items.Add("Enter");
            cbbAccMode.Items.Add("Exit");
            cbbAccMode.Items.Add("Out");
            cbbAccMode.Items.Add("In");
        }

        public void Destroy()
        {

        }

        #endregion

        public void UpdateTab()
        {
            cbbReader_SelectedIndexChanged(this, new EventArgs());
            cbbReaderType.Enabled = false;
        }

        private void cbbReader_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_readerIndex = cbbReader.SelectedIndex;
            cbbReaderType.SelectedIndex = m_reader[m_readerIndex].type;

            Mcp040_partlock m_partLock = new Mcp040_partlock();
            m_partLock.SetByte(m_reader[m_readerIndex].partlock[0]);
            chkLock1.Checked = m_partLock.lock1;
            chkLock2.Checked = m_partLock.lock2;
            chkLock3.Checked = m_partLock.lock3;
            chkLock4.Checked = m_partLock.lock4;
            chkPartition1.Checked = m_partLock.part1;
            chkPartition2.Checked = m_partLock.part2;
            chkPartition3.Checked = m_partLock.part3;
            chkPartition4.Checked = m_partLock.part4;

            cbbMode.SelectedIndex = m_reader[m_readerIndex].mode;
            txtOpenTime.Text = m_reader[m_readerIndex].openTime.ToString();

            cbbAccMode.SelectedIndex = m_reader[m_readerIndex].logmode;

            // passback
            string strAreaIn = Encoding.ASCII.GetString(m_reader[m_readerIndex].pb.entry);
            //int nAreaIn = cbbEnterZone.Items.IndexOf(strAreaIn);
            int nAreaIn = cbbEnterZone.GetIndexOf(strAreaIn);
            if (nAreaIn > -1)
                cbbEnterZone.SelectedIndex = nAreaIn;
            else
                cbbEnterZone.SelectedIndex = 0;
            string strAreaOut = Encoding.ASCII.GetString(m_reader[m_readerIndex].pb.exit);
            //int nAreaOut = cbbExitZone.Items.IndexOf(strAreaOut);
            int nAreaOut = cbbExitZone.GetIndexOf(strAreaOut);
            if (nAreaIn > -1)
                cbbExitZone.SelectedIndex = nAreaOut;
            else
                cbbExitZone.SelectedIndex = 0;
            cbbAntiType.SelectedIndex = m_reader[m_readerIndex].pb.type;
            txtlevel.Text = m_reader[m_readerIndex].pb.type.ToString();

            dtpLockoutTime.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, m_reader[m_readerIndex].pb.time_hour, m_reader[m_readerIndex].pb.time_min, m_reader[m_readerIndex].pb.time_sec);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!CheckValidInput()) return;

            m_reader[m_readerIndex].type = (byte)cbbReaderType.SelectedIndex;

            Mcp040_partlock partLock = new Mcp040_partlock();
            partLock.lock1 = chkLock1.Checked;
            partLock.lock2 = chkLock2.Checked;
            partLock.lock3 = chkLock3.Checked;
            partLock.lock4 = chkLock4.Checked;
            partLock.part1 = chkPartition1.Checked;
            partLock.part2 = chkPartition2.Checked;
            partLock.part3 = chkPartition3.Checked;
            partLock.part4 = chkPartition4.Checked;
            if (m_reader[m_readerIndex].partlock == null)
            {
                m_reader[m_readerIndex].partlock = new byte[1];
            }
            m_reader[m_readerIndex].partlock[0] = partLock.GetByte();

            m_reader[m_readerIndex].mode = (byte)cbbMode.SelectedIndex;
            m_reader[m_readerIndex].openTime = Convert.ToByte(string.IsNullOrEmpty(txtOpenTime.Text) ? "0" : txtOpenTime.Text);

            m_reader[m_readerIndex].logmode = cbbAccMode.SelectedIndex < 0 ? (byte)0 : (byte)cbbAccMode.SelectedIndex;

            // Anti-passback  
            Encoding.ASCII.GetBytes(cbbEnterZone.Text, 0, SIZE.CODE4, m_reader[m_readerIndex].pb.entry, 0);
            Encoding.ASCII.GetBytes(cbbExitZone.Text, 0, SIZE.CODE4, m_reader[m_readerIndex].pb.exit, 0);


            m_reader[m_readerIndex].pb.type = (byte)cbbAntiType.SelectedIndex;

            m_reader[m_readerIndex].pb.time_hour = (byte)dtpLockoutTime.Value.Hour;
            m_reader[m_readerIndex].pb.time_min = (byte)dtpLockoutTime.Value.Minute;
            m_reader[m_readerIndex].pb.time_sec = (byte)dtpLockoutTime.Value.Second;

        }

        private bool CheckValidInput()
        {
            //int nOpenTime = Convert.ToInt32(txtOpenTime.Text);
            //if (nOpenTime < 0 || nOpenTime > 255)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
            //    txtOpenTime.Focus();
            //    return false;
            //}
            return true;

        }


    }

}
