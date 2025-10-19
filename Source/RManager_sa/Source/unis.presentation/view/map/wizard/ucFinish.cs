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

namespace unis.presentation.view.map
{
    public partial class ucFinish : UserControl, IBasicStyle
    {
        public MapTerminals m_mapTerminals;
        public MapImages m_mapImages;

        public ucFinish()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbMapList.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_DRAWINGLIST);
            grbTerminalLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TERMINALIMAGE);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            col_mapCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_tid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
        }

        public void InitFont(Font font)
        {
        
        }

        public void InitData()
        {
            lsvMap.Items.Clear();
            foreach (MapImage mapImg in m_mapImages.GetMapImages())
            {               
                    ListViewItem lvi = new ListViewItem(mapImg.Code);
                    lvi.Name = mapImg.Code;
                    lvi.SubItems.Add(mapImg.Name);
                    lsvMap.Items.Add(lvi);               
            }

            lsvTerminal.Items.Clear();
            foreach (MapTerminal mapTerminal in m_mapTerminals.GetMapTerminals())
            {
                ListViewItem lvi = new ListViewItem(mapTerminal.MapCode);
                lvi.Name = mapTerminal.MapCode;
                lvi.SubItems.Add(mapTerminal.TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lsvTerminal.Items.Add(lvi);
            }
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
