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

namespace unis.presentation.view.terminal
{
    public partial class SetReaderNameFm : BasicStyle3Fm
    {
        public int m_TerminalID;
        public JOB m_procType;

        public string[] m_ReaderName = new string[Global.MAX_ACU_READER];
        public string[] m_WiegandName = new string[4];

        public byte[][] d_ReaderName = new byte[Global.MAX_ACU_READER][];
        public byte[][] l_ReaderName = new byte[Global.MAX_ACU_READER][];

        public byte[][] d_WiegandName = new byte[4][];
        public byte[][] l_WiegandName = new byte[4][];



        public delegate void UpdateDelegate(int Type, string[] ReaderName, string[] wiegandName);
        public event UpdateDelegate onUpdate;

        public SetReaderNameFm()
        {
            InitializeComponent();

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SET_READER_NAME); // Title
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_SET_READER_NAME);

            lblReader0.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 0;
            lblReader1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 1;
            lblReader2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 2;
            lblReader3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 3;
            lblReader4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 4;
            lblReader5.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 5;
            lblReader6.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 6;
            lblReader7.Text = MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 7;

            lblWiegand1.Text = "Wiegand1";// MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 1;
            lblWiegand2.Text = "Wiegand2";//MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 2;
            lblWiegand3.Text = "Wiegand3";//MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 3;
            lblWiegand4.Text = "Wiegand4";//MultiLanguage.GetText(MultiLanUnique.TDS_READER) + 4;

            btnOk.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_OK);
            btnCancel.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnOk.Font = Font;
            btnCancel.Font = Font;
        }

        private void SetReaderNameFm_Load(object sender, EventArgs e)
        {
            byte[][] l_ReaderName = new byte[Global.MAX_ACU_READER][];
            for (int i = 0; i < Global.MAX_ACU_READER; i++)
            {
                d_ReaderName[i] = new byte[128];
                l_ReaderName[i] = new byte[4];
            }

            for (int i = 0; i < 4; i++)
            {
                d_WiegandName[i] = new byte[128];
                l_WiegandName[i] = new byte[4];
            }

            //string strQ = string.Format("where L_ID={0}", m_TerminalID);
            string strQ = string.Format("where L_TID={0}", m_TerminalID);
            //byte retVal = SocketManager.UDBClient.dbRecordRead("tTerminal", 8, strQ,
            byte retVal = SocketManager.UDBClient.dbRecordRead("iACUInfo", 12, strQ,
                "C_ReaderName0", UDBClient.DefColType.COL_VCHAR, d_ReaderName[0], d_ReaderName[0].Length, l_ReaderName[0],
                "C_ReaderName1", UDBClient.DefColType.COL_VCHAR, d_ReaderName[1], d_ReaderName[1].Length, l_ReaderName[1],
                "C_ReaderName2", UDBClient.DefColType.COL_VCHAR, d_ReaderName[2], d_ReaderName[2].Length, l_ReaderName[2],
                "C_ReaderName3", UDBClient.DefColType.COL_VCHAR, d_ReaderName[3], d_ReaderName[3].Length, l_ReaderName[3],
                "C_ReaderName4", UDBClient.DefColType.COL_VCHAR, d_ReaderName[4], d_ReaderName[4].Length, l_ReaderName[4],
                "C_ReaderName5", UDBClient.DefColType.COL_VCHAR, d_ReaderName[5], d_ReaderName[5].Length, l_ReaderName[5],
                "C_ReaderName6", UDBClient.DefColType.COL_VCHAR, d_ReaderName[6], d_ReaderName[6].Length, l_ReaderName[6],
                "C_ReaderName7", UDBClient.DefColType.COL_VCHAR, d_ReaderName[7], d_ReaderName[7].Length, l_ReaderName[7],
                "C_WiegandName1", UDBClient.DefColType.COL_VCHAR, d_WiegandName[0], d_WiegandName[0].Length, l_WiegandName[0],
                "C_WiegandName2", UDBClient.DefColType.COL_VCHAR, d_WiegandName[1], d_WiegandName[1].Length, l_WiegandName[1],
                "C_WiegandName3", UDBClient.DefColType.COL_VCHAR, d_WiegandName[2], d_WiegandName[2].Length, l_WiegandName[2],
                "C_WiegandName4", UDBClient.DefColType.COL_VCHAR, d_WiegandName[3], d_WiegandName[3].Length, l_WiegandName[3]
                );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtReader0.Text = Common.GetString(d_ReaderName[0], 0, BitConverter.ToInt32(l_ReaderName[0], 0));
                txtReader1.Text = Common.GetString(d_ReaderName[1], 0, BitConverter.ToInt32(l_ReaderName[1], 0));
                txtReader2.Text = Common.GetString(d_ReaderName[2], 0, BitConverter.ToInt32(l_ReaderName[2], 0));
                txtReader3.Text = Common.GetString(d_ReaderName[3], 0, BitConverter.ToInt32(l_ReaderName[3], 0));
                txtReader4.Text = Common.GetString(d_ReaderName[4], 0, BitConverter.ToInt32(l_ReaderName[4], 0));
                txtReader5.Text = Common.GetString(d_ReaderName[5], 0, BitConverter.ToInt32(l_ReaderName[5], 0));
                txtReader6.Text = Common.GetString(d_ReaderName[6], 0, BitConverter.ToInt32(l_ReaderName[6], 0));
                txtReader7.Text = Common.GetString(d_ReaderName[7], 0, BitConverter.ToInt32(l_ReaderName[7], 0));

                txtWiegand1.Text = Common.GetString(d_WiegandName[0], 0, BitConverter.ToInt32(l_WiegandName[0], 0));
                txtWiegand2.Text = Common.GetString(d_WiegandName[1], 0, BitConverter.ToInt32(l_WiegandName[1], 0));
                txtWiegand3.Text = Common.GetString(d_WiegandName[2], 0, BitConverter.ToInt32(l_WiegandName[2], 0));
                txtWiegand4.Text = Common.GetString(d_WiegandName[3], 0, BitConverter.ToInt32(l_WiegandName[3], 0));
            }
            else if(retVal ==(byte)UDBClient.DefRsp.RSP_NODATA && m_procType == JOB.PROC_MODIFY)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iACUInfo", 13,
                "L_TID", UDBClient.DefColType.COL_LONG, m_TerminalID, 4,
                "C_ReaderName0", UDBClient.DefColType.COL_VCHAR, d_ReaderName[0], Common.GetLength(d_ReaderName[0]),
                "C_ReaderName1", UDBClient.DefColType.COL_VCHAR, d_ReaderName[1], Common.GetLength(d_ReaderName[1]),
                "C_ReaderName2", UDBClient.DefColType.COL_VCHAR,  d_ReaderName[2], Common.GetLength(d_ReaderName[2]),
                "C_ReaderName3", UDBClient.DefColType.COL_VCHAR,  d_ReaderName[3], Common.GetLength(d_ReaderName[3]),
                "C_ReaderName4", UDBClient.DefColType.COL_VCHAR, d_ReaderName[4], Common.GetLength(d_ReaderName[4]),
                "C_ReaderName5", UDBClient.DefColType.COL_VCHAR, d_ReaderName[5], Common.GetLength(d_ReaderName[5]),
                "C_ReaderName6", UDBClient.DefColType.COL_VCHAR,  d_ReaderName[6], Common.GetLength(d_ReaderName[6]),
                "C_ReaderName7", UDBClient.DefColType.COL_VCHAR,  d_ReaderName[7], Common.GetLength(d_ReaderName[7]),
                "C_WiegandName1", UDBClient.DefColType.COL_VCHAR, d_WiegandName[0], Common.GetLength(d_WiegandName[0]),
                "C_WiegandName2", UDBClient.DefColType.COL_VCHAR,  d_WiegandName[1], Common.GetLength(d_WiegandName[1]),
                "C_WiegandName3", UDBClient.DefColType.COL_VCHAR,  d_WiegandName[2], Common.GetLength(d_WiegandName[2]),
                "C_WiegandName4", UDBClient.DefColType.COL_VCHAR, d_WiegandName[3], Common.GetLength(d_WiegandName[3])
                );
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            m_ReaderName[0] = txtReader0.Text;
            m_ReaderName[1] = txtReader1.Text;
            m_ReaderName[2] = txtReader2.Text;
            m_ReaderName[3] = txtReader3.Text;
            m_ReaderName[4] = txtReader4.Text;
            m_ReaderName[5] = txtReader5.Text;
            m_ReaderName[6] = txtReader6.Text;
            m_ReaderName[7] = txtReader7.Text;

            m_WiegandName[0] = txtWiegand1.Text;
            m_WiegandName[1] = txtWiegand2.Text;
            m_WiegandName[2] = txtWiegand3.Text;
            m_WiegandName[3] = txtWiegand4.Text;

            if (onUpdate != null)
                onUpdate(1, m_ReaderName, m_WiegandName);

            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}


