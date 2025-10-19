using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.map
{
    public partial class ucRegTerminalDraw : UserControl, IBasicStyle
    {
        public Terminals m_availableTerminals;
        public MapTerminals m_mapTerminals;
        public MapImages m_mapImages;

        public ucRegTerminalDraw()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            //lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_fileName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME);

        }

        public void InitFont(Font font)
        {
            btnRegist.Font = font;
            btnModify.Font = font;
            btnDelete.Font = font;
        }

        public void InitData()
        {
            lsvData.Items.Clear();

            foreach (MapImage mapImg in m_mapImages.GetMapImages())
            {
                if (mapImg.Code != Global.NONE_DEFINED)
                {
                    ListViewItem lvi = new ListViewItem(mapImg.Code);
                    lvi.Name = mapImg.Code;
                    lvi.SubItems.Add(mapImg.Name);
                    lvi.SubItems.Add(mapImg.FileName);
                    lsvData.Items.Add(lvi);
                }
            }
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        private void btnRegist_Click(object sender, EventArgs e)
        {
            RegTerminalDrawFm dlg = new RegTerminalDrawFm();
            dlg.Type = 0;
            foreach (Terminal item in m_availableTerminals.GetTerminals())
            {
                dlg.AvailableTerminals.Add(item.Clone());
            }
            foreach (MapTerminal item in m_mapTerminals.GetMapTerminals())
            {
                dlg.MapTerminals.Add(item.Clone());
            }
            foreach (MapImage item in m_mapImages.GetMapImages())
            {
                dlg.MapImages.Add(item.Clone());
            }

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                m_availableTerminals = dlg.AvailableTerminals;
                m_mapTerminals = dlg.MapTerminals;
                m_mapImages = dlg.MapImages;

                MapImage mapImg = m_mapImages.GetMapImage(dlg.Code);
                ListViewItem lvi = new ListViewItem(dlg.Code);
                lvi.Name = dlg.Code;
                lvi.SubItems.Add(mapImg.Name);
                lvi.SubItems.Add(mapImg.FileName);
                lsvData.Items.Add(lvi);
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1) return;

            RegTerminalDrawFm dlg = new RegTerminalDrawFm();
            dlg.Type = 1;
            dlg.Code = lsvData.SelectedItems[0].SubItems[0].Text;
            foreach (Terminal item in m_availableTerminals.GetTerminals())
            {
                dlg.AvailableTerminals.Add(item.Clone());
            }
            foreach (MapTerminal item in m_mapTerminals.GetMapTerminals())
            {
                dlg.MapTerminals.Add(item.Clone());
            }
            foreach (MapImage item in m_mapImages.GetMapImages())
            {
                dlg.MapImages.Add(item.Clone());
            }
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                m_availableTerminals = dlg.AvailableTerminals;
                m_mapTerminals = dlg.MapTerminals;
                m_mapImages = dlg.MapImages;

                lsvData_SelectedIndexChanged(this, new EventArgs());
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1) return;

            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DETECT))
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.YesNo) == DialogResult.No) return;

            string strCode = lsvData.SelectedItems[0].SubItems[0].Text;
            lsvData.Items.RemoveByKey(strCode);
            foreach (MapTerminal item in m_mapTerminals.GetMapTerminals(strCode))
            {
                m_availableTerminals.Add(new Terminal() { ID = item.TID });
            }
            m_mapImages.Remove(strCode);
            m_mapTerminals.Remove(strCode);
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1) return;

            string strCode = lsvData.SelectedItems[0].SubItems[0].Text.Trim();

            if (string.IsNullOrEmpty(strCode)) return;

            //txtCode.Text = strCode;
            //txtName.Text = lsvData.SelectedItems[0].SubItems[1].Text.Trim();

            MapImage mapimg = m_mapImages.GetMapImage(strCode);
            if (mapimg != null && mapimg.FileData != null && mapimg.FileData.Length > 0)
                ptbDrawing.BackgroundImage = mapimg.FileImage;
            //m_fileName = mapimg.FileName;
            //m_fileSize = mapimg.FileSize;


            ptbDrawing.Controls.Clear();
            foreach (MapTerminal item in m_mapTerminals.GetMapTerminals(strCode))
            {
                if (item.PosX > 640)
                    item.PosX = 320;
                if (item.PosY > 480)
                    item.PosY = 240;
                ucMapTerminal map = new ucMapTerminal(item.TID, SystemConfig.TerminalInfo.GetTerminal(item.TID).Name);
                map.Location = new Point(item.PosX, item.PosY);
                //map.onUpdate += new ucMapTerminal.UpdateDelegate(map_onUpdate);
                //map.onMoving += new ucMapTerminal.ControlMoveDelegate(map_onMoving);
                Control ctrl = (Control)map;
                ctrl.Name = item.TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                ptbDrawing.Controls.Add(map);

                //MapTerminal mapCtrl = new MapTerminal();
                //mapCtrl.MapCode = item.MapCode;
                //mapCtrl.TID = item.TID;
                //mapCtrl.Type = item.Type;
                //mapCtrl.PosX = item.PosX;
                //mapCtrl.PosY = item.PosY;
                //m_curMapTerminals.Add(mapCtrl);
            }
        }

        private void btnRegist_Load(object sender, EventArgs e)
        {

        }

    }
}
