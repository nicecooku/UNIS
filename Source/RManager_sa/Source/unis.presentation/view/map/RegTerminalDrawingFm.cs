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
using unis.socket.client;
using unis.socket;
using System.IO;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace unis.presentation.view.map
{
    public partial class RegTerminalDrawingFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB proc, string code);
        public event UpdateDelegate onUpdate;

        Byte[] ImgBuffer;

        public Size ImgSize
        {
            get { return ptbDrawing.Size; }
            set { ptbDrawing.Size = value; }
        }

        private MapTerminals m_curMapTerminals;
        /// <summary>
        /// del 키로 삭제한 단말기
        /// </summary>
        private List<string> m_delTerminal;
        private string m_fileName;
        private int m_fileSize;


        public RegTerminalDrawingFm()
        {
            InitializeComponent();

            //InitControlText();
            RefreshData();

            m_curMapTerminals = new MapTerminals();
            m_delTerminal = new List<string>();

            this.DialogResult = DialogResult.Cancel;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETTERMINAL);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDC_METHOD_SET_TERMINAL);

            // Text 변경
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnGetImg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GETIMAGE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_fileName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnGetImg.Font = Font;
            btnRegist.Font = Font;
            btnModify.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData()
        {
            lsvRegData.Items.Clear();

            foreach (MapImage mapimg in SystemConfig.MapImgs.GetMapImages())
            {
                if (mapimg.Code != Global.NONE_DEFINED)
                {
                    ListViewItem lvi = new ListViewItem(mapimg.Code);
                    lvi.SubItems.Add(mapimg.Name);
                    lvi.SubItems.Add(mapimg.FileName);
                    lsvRegData.Items.Add(lvi);
                }
            }

            //byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
            //byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            //byte[] d_filename = new byte[SIZE.NAME + 1]; byte[] l_filename = new byte[4];

            //string str;
            //str = string.Format("where C_Code <> '{0}' order by c_code", Global.NONE_DEFINED);
            //byte retVal = SocketManager.UDBClient.dbFetchRead("tMapImage", 3, str,
            //    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
            //    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            //    "C_FileName", UDBClient.DefColType.COL_VCHAR, d_filename, d_filename.Length, l_filename);

            //while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbFetchGet();
            //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
            //        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
            //        string strFileName = Common.GetString(d_filename, 0, BitConverter.ToInt32(l_filename, 0));

            //        ListViewItem lvi = new ListViewItem(strCode);
            //        lvi.SubItems.Add(strName);
            //        lvi.SubItems.Add(strFileName);
            //        lsvRegData.Items.Add(lsv);
            //    }
            //}
            //if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            //{
            //    log.Error("[FR:tMapImage] Fail to get Map Image List.!!!");
            //}
            //SocketManager.UDBClient.dbFetchEnd();
        }

        private void ptbDrawing_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                //Control control = (Control)sender;
                //Point curPoint = control.PointToScreen(new Point(e.X, e.Y));
                //Point mPoint = Control.MousePosition;

                if (ptbDrawing.BackgroundImage == null)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SET_MAPIMAGE));
                    return;
                }

                if (string.IsNullOrEmpty(txtCode.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    txtCode.Focus();
                    return;
                }

                // int tid;
                SelectItemMapFm dlg = new SelectItemMapFm(MapType.Terminal);
                dlg.MapCode = txtCode.Text;
                dlg.MapTerminals = m_curMapTerminals;
                dlg.DelCode = m_delTerminal;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    m_delTerminal.Remove(dlg.TID.ToString());

                    ucMapTerminal map = new ucMapTerminal(dlg.TID, dlg.Name);
                    map.Location = new Point(e.X, e.Y);
                    map.ShowContextMenu = false;
                    map.onUpdate += new ucMapTerminal.UpdateDelegate(map_onUpdate);
                    map.onMoving += new ucMapTerminal.ControlMoveDelegate(map_onMoving);
                    Control ctrl = (Control)map;
                    ctrl.Name = dlg.TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                    ptbDrawing.Controls.Add(ctrl);

                    MapTerminal mt = new MapTerminal();
                    mt.MapCode = txtCode.Text;
                    mt.TID = dlg.TID;
                    mt.PosX = e.X;
                    mt.PosY = e.Y;                    
                    mt.Type = SystemConfig.TerminalInfo.GetTerminal(dlg.TID).Type;
                    m_curMapTerminals.Add(mt);
                }
            }
        }

        private void lsvRegData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvRegData.SelectedItems.Count < 1) return;

            string strCode = lsvRegData.SelectedItems[0].SubItems[0].Text.Trim();

            if (string.IsNullOrEmpty(strCode)) return;

            txtCode.Text = strCode;
            txtName.Text = lsvRegData.SelectedItems[0].SubItems[1].Text.Trim();
            m_delTerminal.Clear(); // 초기화

            MapImage mapimg = SystemConfig.MapImgs.GetMapImage(strCode);
            ptbDrawing.BackgroundImage = mapimg.FileImage;
            ImgBuffer = (byte[])mapimg.FileData.Clone();

            m_fileName = mapimg.FileName;
            m_fileSize = mapimg.FileSize;


            ptbDrawing.Controls.Clear();
            //int nCount = ptbDrawing.Controls.Count;
            //for (int i = nCount - 1; i > 0; i--) // Label control를 제외한 모든 컨트롤 제거
            //{
            //    ptbDrawing.Controls.RemoveAt(i);
            //}
            m_curMapTerminals.Clear();
            foreach (MapTerminal item in SystemConfig.MapTerminals.GetMapTerminals(strCode))
            {
                if (item.PosX > 640)
                    item.PosX = 320;
                if (item.PosY > 480)
                    item.PosY = 240;
                ucMapTerminal map = new ucMapTerminal(item.TID, SystemConfig.TerminalInfo.GetTerminal(item.TID).Name);
                map.Location = new Point(item.PosX, item.PosY);
                map.ShowContextMenu = false;
                map.UpdateSize(item.Size);
                map.onUpdate += new ucMapTerminal.UpdateDelegate(map_onUpdate);
                map.onMoving += new ucMapTerminal.ControlMoveDelegate(map_onMoving);
                Control ctrl = (Control)map;
                ctrl.Name = item.TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                //ptbDrawing.Controls.Add(map);
                ptbDrawing.Controls.Add(ctrl);

                MapTerminal mapCtrl = new MapTerminal();
                mapCtrl.MapCode = item.MapCode;
                mapCtrl.TID = item.TID;
                mapCtrl.Type = item.Type;
                mapCtrl.PosX = item.PosX;
                mapCtrl.PosY = item.PosY;
                mapCtrl.Size = item.Size;
                m_curMapTerminals.Add(mapCtrl);
            }
        }

        void map_onUpdate(JOB type, int tid)
        {
            if (type == JOB.PROC_DELETE)
            {
                m_curMapTerminals.Remove(tid);
                ptbDrawing.Controls.RemoveByKey(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                m_delTerminal.Add(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
            }
        }

        void map_onMoving(int tid, int x, int y)
        {
            MapTerminal mt = m_curMapTerminals.GetMapTerminal(tid);
            mt.PosX = x;
            mt.PosY = y;
            m_curMapTerminals.Update(mt);
        }

        private void btnGetImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png";
            ofd.FilterIndex = 2;
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                m_fileName = ofd.SafeFileName;
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
                m_fileSize = (int)fs.Length;
                Bitmap nimg = new Bitmap(fs);

                Bitmap newImage = new Bitmap(nimg.Width, nimg.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                    gr.DrawImage(nimg, new Rectangle(0, 0, nimg.Width, nimg.Height));
                }
                ptbDrawing.BackgroundImage = newImage;
                ImgBuffer = Common.ImageToByteArray(nimg, ofd.SafeFileName.Remove(0, ofd.SafeFileName.Length - 3));

                fs.Close();
                fs = null;
                nimg.Dispose();
                nimg = null;
            }
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }
            if (m_curMapTerminals.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_TERMINAL));
                return;
            }
            if (SystemConfig.MapImgs.Contains(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }


            // 도면 이미지 저장
            byte[] d_fileData = ImgBuffer;// Common.ImageToByteArray(ptbDrawing.BackgroundImage, m_fileName.Remove(0, m_fileName.Length - 3));

            //long longLen = 4;
            byte retVal = SocketManager.UDBClient.dbRecordWrite("tMapImage", 5,
                    "C_Code", UDBClient.DefColType.COL_CHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                    "C_FileName", UDBClient.DefColType.COL_CHAR, m_fileName, Common.GetLength(m_fileName),
                    "L_FileSize", UDBClient.DefColType.COL_LONG, m_fileSize, 4,
                    "B_FileData", UDBClient.DefColType.COL_LVBINARY, d_fileData, d_fileData.Length);

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:iMapItem] Fail to Regist Map Item");
                return;
            }
            MapImage mapimg = new MapImage();
            mapimg.Code = txtCode.Text.Trim();
            mapimg.Name = txtName.Text;
            mapimg.FileName = m_fileName;
            mapimg.FileSize = m_fileSize;
            mapimg.FileData = (byte[])d_fileData.Clone();
            SystemConfig.MapImgs.Add(mapimg);

            // Item 모두 저장
            foreach (MapTerminal item in m_curMapTerminals.GetMapTerminals())
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iMapTerminal", 6,
                    "C_MapCode", UDBClient.DefColType.COL_CHAR, item.MapCode, Common.GetLength(item.MapCode),
                    "L_TID", UDBClient.DefColType.COL_LONG, item.TID, 4,
                    "L_Type", UDBClient.DefColType.COL_LONG, item.Type, 4,
                    "L_PosX", UDBClient.DefColType.COL_LONG, item.PosX, 4,
                    "L_PosY", UDBClient.DefColType.COL_LONG, item.PosY, 4,
                    "L_Size", UDBClient.DefColType.COL_LONG, item.Size, 4
                    );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iMapItem] Fail to Regist Map Item");
                    continue;
                }

                SystemConfig.MapTerminals.Add(item);
            }

            ListViewItem lvi = new ListViewItem(txtCode.Text);
            lvi.SubItems.Add(txtName.Text);
            lvi.SubItems.Add(m_fileName);
            lsvRegData.Items.Add(lvi);

            onUpdate(JOB.PROC_INSERT, txtCode.Text);

            SocketFunction socFunc = new SocketFunction();
            socFunc.BroadcastClientModify(JOB.CLASS_MAPIMAGE, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_TERMINALPOSITION, LOG.PROC_INSERT, txtCode.Text);

            // 화면 초기화
            ptbDrawing.Controls.Clear();
            ptbDrawing.BackgroundImage = null;
            txtCode.Text = "";
            txtName.Text = "";
            txtCode.Focus();
            m_curMapTerminals.Clear();

        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (m_curMapTerminals.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_TERMINAL));
                return;
            }
            if (!SystemConfig.MapImgs.Contains(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_MODIFY), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            // 도면 이미지 저장  
            string d_code = txtCode.Text;
            string d_name = txtName.Text;
            int longLen = 4;
            byte retVal;
            string strQ;
            strQ = string.Format("where c_code = '{0}'", txtCode.Text);

            MapImage mapimg = SystemConfig.MapImgs.GetMapImage(txtCode.Text);
            if (mapimg.FileName != m_fileName)
            {
                byte[] d_fileData = ImgBuffer;// Common.ImageToByteArray(ptbDrawing.BackgroundImage, m_fileName.Remove(0, m_fileName.Length - 3));

                retVal = SocketManager.UDBClient.dbRecordUpdate("tMapImage", 4, strQ,
                        "c_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                        "C_FileName", UDBClient.DefColType.COL_CHAR, m_fileName, Common.GetLength(m_fileName),
                        "L_FileSize", UDBClient.DefColType.COL_LONG, m_fileSize, longLen,
                        "B_FileData", UDBClient.DefColType.COL_LVBINARY, d_fileData, d_fileData.Length);
            }
            else // 동일한 이미지
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tMapImage", 1, strQ,
                       "c_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name));
            }
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[W:iMapItem] Fail to Regist Map Item");
                return;
            }

            mapimg.Name = txtName.Text;
            mapimg.FileName = m_fileName;
            mapimg.FileSize = m_fileSize;
            mapimg.FileData = (byte[])Common.ImageToByteArray(ptbDrawing.BackgroundImage, m_fileName.Remove(0, m_fileName.Length - 3)).Clone();
            SystemConfig.MapImgs.Update(mapimg);



            // 단말기 위치 저장
            strQ = string.Format("where C_MapCode = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapTerminal", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iMapTerminal] Fail to Delete Map Item");
                return;
            }
            SystemConfig.MapTerminals.Remove(txtCode.Text);

            // 단말기 위치 모두 저장
            foreach (MapTerminal item in m_curMapTerminals.GetMapTerminals())
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iMapTerminal", 6,
                    "C_MapCode", UDBClient.DefColType.COL_CHAR, item.MapCode, Common.GetLength(item.MapCode),
                    "L_TID", UDBClient.DefColType.COL_LONG, item.TID, 4,
                    "L_Type", UDBClient.DefColType.COL_LONG, item.Type, 4,
                    "L_PosX", UDBClient.DefColType.COL_LONG, item.PosX, 4,
                    "L_PosY", UDBClient.DefColType.COL_LONG, item.PosY, 4,
                    "L_Size", UDBClient.DefColType.COL_LONG, item.Size, 4
                    );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Error("[W:iMapTerminal] Fail to Regist Map Item");
                    continue;
                }

                SystemConfig.MapTerminals.Add(item);
            }

            int nindex = GetListItemWithCode(txtCode.Text);
            lsvRegData.Items[nindex].SubItems[1].Text = txtName.Text;
            lsvRegData.Items[nindex].SubItems[2].Text = m_fileName;

            onUpdate(JOB.PROC_MODIFY, txtCode.Text);

            SocketFunction socFunc = new SocketFunction();
            socFunc.BroadcastClientModify(JOB.CLASS_MAPIMAGE, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_TERMINALPOSITION, LOG.PROC_MODIFY, txtCode.Text);

            // 화면 초기화
            ptbDrawing.Controls.Clear();
            ptbDrawing.BackgroundImage = null;
            txtCode.Text = "";
            txtName.Text = "";
            txtCode.Focus();
            m_curMapTerminals.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }
            if (!SystemConfig.MapImgs.Contains(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string strQ;
            // 도면 정보 삭제
            strQ = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("tMapImage", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tMapImage] Fail to Delete Map Image");
                return;
            }

            strQ = string.Format("where C_MapCode = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapDrawing", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iMapTerminal] Fail to Delete Map Item(Terminal)");
                return;
            }
            SystemConfig.MapImgs.Remove(txtCode.Text);

            // 해당 도면 단말기 정보 삭제            
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapTerminal", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iMapTerminal] Fail to Delete Map Item(Terminal)");
                return;
            }

            SystemConfig.MapTerminals.Remove(txtCode.Text);
            m_curMapTerminals.Remove(txtCode.Text);

            onUpdate(JOB.PROC_DELETE, txtCode.Text);

            SocketFunction socFunc = new SocketFunction();
            socFunc.BroadcastClientModify(JOB.CLASS_MAPIMAGE, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_TERMINALPOSITION, LOG.PROC_DELETE, txtCode.Text);

            // 화면 초기화
            int nindex = GetListItemWithCode(txtCode.Text);
            lsvRegData.Items.RemoveAt(nindex);
            ptbDrawing.Controls.Clear();
            ptbDrawing.BackgroundImage = null;
            txtCode.Text = "";
            txtName.Text = "";
            txtCode.Focus();
            m_curMapTerminals.Clear();

        }

        private int GetListItemWithCode(string code)
        {
            int nCount = lsvRegData.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (lsvRegData.Items[i].SubItems[0].Text.Trim() == code.Trim())
                    return i;
            }
            return -1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
