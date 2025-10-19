using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.socket.client;
using unis.socket;

namespace unis.presentation.view.map
{
    public enum MapType
    {
        Drawing,
        Terminal
    }

    public partial class SelectItemMapFm : BasicStyleFm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public MapImages MapImages { get; set; }
        public MapTerminals MapTerminals { get; set; }

        public string MapCode { get; set; }
        public int TID { get; set; }
        public new string Name { get; set; }

        private MapType m_type;
        /// <summary>
        /// del키로 삭제된 리스트 다시 넣기 위해 사용
        /// </summary>
        public List<string> DelCode;

        public SelectItemMapFm(MapType type)
        {
            InitializeComponent();

            m_type = type;

            this.DialogResult = DialogResult.Cancel;

        }

        private void SelectTerminalMapFm_Load(object sender, EventArgs e)
        {
            RefreshContent();
        }

        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            if (m_type == MapType.Drawing)
            { // Title 변경
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_DRAWING);

                col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
                col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                col_type.Text = "";
                col_type.Width = 0;

            }
            else if (m_type == MapType.Terminal)
            {
                this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_TERMINAL);

                col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
                col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
                col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TYPE);
            }

            // Text 변경
            btnSelect.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SELECT);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSelect.Font = Font;
            btnClose.Font = Font;
        }
        #endregion

        private void RefreshContent()
        {
            if (m_type == MapType.Drawing)
            {
                foreach (MapImage item in SystemConfig.MapImgs.GetMapImages())
                {
                    if (item.Code == Global.NONE_DEFINED) continue;

                    string strQ;
                    strQ = string.Format("where C_MapCode = '{0}'", item.Code);

                    byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
                    //byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

                    byte retVal = SocketManager.UDBClient.dbRecordRead("iMapDrawing", 1, strQ,
                                "C_MapCode", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        if (!MapImages.Contains(item.Code))
                        {
                            ListViewItem lvi = new ListViewItem(item.Code);
                            lvi.Name = item.Code;
                            lvi.SubItems.Add(item.Name);
                            lsvMapItem.Items.Add(lvi);
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[FR:tTerminal] Fail to Terminal Info");
                    }

                }

                // del 키로 지웠던 단말기 추가
                foreach (string item in DelCode)
                {
                    if (lsvMapItem.Items.ContainsKey(item))
                        continue;
                    MapImage mapImg = SystemConfig.MapImgs.GetMapImage(item);
                    ListViewItem lvi = new ListViewItem(item);
                    lvi.Name = item;
                    lvi.SubItems.Add(mapImg.Name);
                    lsvMapItem.Items.Add(lvi);
                }
            }
            else if (m_type == MapType.Terminal)
            {
                byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
                byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
                byte[] d_fnwork = new byte[4]; byte[] l_fnwork = new byte[4];
                byte[] d_fnmeal = new byte[4]; byte[] l_fnmeal = new byte[4];
                byte[] d_fnschool = new byte[4]; byte[] l_fnschool = new byte[4];

                byte retVal;
                string strQ;
                strQ = string.Format("where (L_ID) not in (select L_TID from iMapTerminal where C_MapCode <> '{0}')", MapCode);
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tTerminal", 5, strQ,
                            "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "L_FnWork", UDBClient.DefColType.COL_LONG, d_fnwork, d_fnwork.Length, l_fnwork,
                            "L_FnMeal", UDBClient.DefColType.COL_LONG, d_fnmeal, d_fnmeal.Length, l_fnmeal,
                            "L_FnSchool", UDBClient.DefColType.COL_LONG, d_fnschool, d_fnschool.Length, l_fnschool);

                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            // 미사용 단말기 정보 ListCtrl로 아이템을 Insert한다                    
                            int tid = BitConverter.ToInt32(d_id, 0);
                            if (!SystemConfig.MapTerminals.Contains(tid) && !MapTerminals.Contains(tid))
                            {
                                string name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                                int fnWork = BitConverter.ToInt32(d_fnwork, 0);
                                int fnMeal = BitConverter.ToInt32(d_fnmeal, 0);
                                int fnSchool = BitConverter.ToInt32(d_fnschool, 0);

                                ListViewItem lvi = new ListViewItem(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                lvi.Name = tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                                lvi.SubItems.Add(name);
                                string str = "";
                                if (fnMeal == 1) str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_MEAL);
                                else if (fnSchool == 1) str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_SCHOOL);
                                else if (fnWork == 1) str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_WORK);
                                else str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_ACCESS);
                                lvi.SubItems.Add(str);
                                lsvMapItem.Items.Add(lvi);
                            }
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[FR:tTerminal] Fail to Terminal Info");

                    }
                }
                finally
                { retVal = SocketManager.UDBClient.dbFetchEnd(); }
            }

            // del 키로 지웠던 단말기 추가
            foreach (string item in DelCode)
            {
                if (lsvMapItem.Items.ContainsKey(item.ToString()))
                    continue;
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(Convert.ToInt32(item));
                ListViewItem lvi = new ListViewItem(item.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lvi.Name = item;
                lvi.SubItems.Add(t.Name);
                string str = "";
                if (t.FnMeal == 1) str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_MEAL);
                else if (t.FnSchool == 1) str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_SCHOOL);
                else if (t.FnWork == 1) str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_WORK);
                else str = MultiLanguage.GetText(MultiLanUnique.TDC_ITEM_ACCESS);
                lvi.SubItems.Add(str);
                lsvMapItem.Items.Add(lvi);
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lsvMapItem.SelectedItems.Count > 0)
            {
                if (m_type == MapType.Drawing)
                {
                    MapCode = lsvMapItem.SelectedItems[0].SubItems[0].Text;
                }
                else if (m_type == MapType.Terminal)
                {
                    TID = Convert.ToInt32(lsvMapItem.SelectedItems[0].SubItems[0].Text);
                }
                Name = lsvMapItem.SelectedItems[0].SubItems[1].Text;

                this.DialogResult = DialogResult.OK;
            }

            this.Close();
        }

        private void lsvTerminal_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (m_type == MapType.Drawing)
            {
                MapCode = lsvMapItem.SelectedItems[0].SubItems[0].Text;
            }
            else if (m_type == MapType.Terminal)
            {
                TID = Convert.ToInt32(lsvMapItem.SelectedItems[0].SubItems[0].Text);
            }
            Name = lsvMapItem.SelectedItems[0].SubItems[1].Text;
            this.DialogResult = DialogResult.OK;

            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
