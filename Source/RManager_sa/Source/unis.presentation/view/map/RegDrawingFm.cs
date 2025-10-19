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
using System.IO;
using System.Drawing.Drawing2D;
using unis.socket.client;
using unis.socket;

namespace unis.presentation.view.map
{
    public partial class RegDrawingFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        //public delegate void UpdateDelegate(JOB proc, string code);
        //public event UpdateDelegate onUpdate;

        /// <summary>
        /// 현재 선택된 도면 위치
        /// </summary>
        private MapImages m_curMapImages = new MapImages();
        //private List<string> m_delCode = new List<string>();
        /// <summary>
        /// del 키로 삭제한 단말기
        /// </summary>
        private List<string> m_delCode;

        Byte[] ImgBuffer;
        private string m_fileName;
        private int m_fileSize;

        public RegDrawingFm()
        {
            InitializeComponent();

            //InitControlText();

            m_delCode = new List<string>();

            this.DialogResult = DialogResult.Cancel;
        }

        private void RegDrawingFm_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETDRAWING);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDC_METHOD_SET_DRAWING);

            // Text 변경
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnGetImg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GETIMAGE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnGetImg.Font = Font;
            btnSave.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData()
        {
            foreach (MapImage item in SystemConfig.MapImgs.GetMapImages())
            {
                if (item.Code == Global.NONE_DEFINED)
                {
                    ptbDrawing.BackgroundImage = item.FileImage;
                    ImgBuffer = (byte[])item.FileData.Clone();
                    m_fileName = item.FileName;
                    m_fileSize = item.FileSize;
                }
                else
                {
                    if (item.PosX != -1 && item.PosY != -1)
                    {
                        if (item.PosX > 640)
                            item.PosX = 600;
                        if (item.PosY > 480)
                            item.PosY = 400;
                        ucMapZone map = new ucMapZone(item.Code, item.Name);
                        map.Location = new Point(item.PosX, item.PosY);
                        map.onUpdate += new ucMapZone.UpdateDelegate(map_onUpdate);
                        map.onMoving += new ucMapZone.ControlMoveDelegate(map_onMoving);
                        Control ctrl = (Control)map;
                        ctrl.Name = item.Code;
                        ptbDrawing.Controls.Add(ctrl);

                        MapImage mapCtrl = new MapImage();
                        mapCtrl.Code = item.Code;
                        mapCtrl.Name = item.Name;
                        mapCtrl.FileName = item.FileName;
                        mapCtrl.FileSize = item.FileSize;
                        mapCtrl.FileData = item.FileData;
                        mapCtrl.PosX = item.PosX;
                        mapCtrl.PosY = item.PosY;
                        m_curMapImages.Add(mapCtrl);
                    }
                }
            }
        }

        void map_onUpdate(JOB type, string code)
        {
            if (type == JOB.PROC_DELETE)
            {
                m_curMapImages.Remove(code);
                ptbDrawing.Controls.RemoveByKey(code);
                m_delCode.Add(code);
            }
        }

        void map_onMoving(string code, int x, int y)
        {
            if (ptbDrawing.Width < x + 50 || ptbDrawing.Height < y + 50)
                return ;

            MapImage mi = m_curMapImages.GetMapImage(code);
            mi.PosX = x;
            mi.PosY = y;
            m_curMapImages.Update(mi);            
        }

        private void btnGetImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|GIF (*.gif)|*.gif";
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 데이타 저장 (도면파일 Copy, 도면 이미지 저장, 도면 아이템 저장)
            // 도면 변경시 도면 저장
            byte retVal;
            string strQ;

            //string destFile;
            if (ptbDrawing.BackgroundImage != null)
            {
                if (m_curMapImages.Count < 1)
                {
                    MessageBoxEx.Show("There is no selected zone map.");
                    return;
                }

                if (m_fileName != (SystemConfig.MapImgs.GetMapImage(Global.NONE_DEFINED) != null ? SystemConfig.MapImgs.GetMapImage(Global.NONE_DEFINED).Name : "")
                    && m_fileSize != (SystemConfig.MapImgs.GetMapImage(Global.NONE_DEFINED) != null ? SystemConfig.MapImgs.GetMapImage(Global.NONE_DEFINED).FileSize : 0))
                {
                    MapImage mapimg = new MapImage();
                    mapimg.Code = Global.NONE_DEFINED;
                    mapimg.Name = "Whole Image";
                    mapimg.FileName = m_fileName;
                    mapimg.FileSize = m_fileSize;

                    // 도면 이미지 저장(삭제 ==> 재저장)
                    strQ = string.Format("where C_Code = '{0}'", Global.NONE_DEFINED);
                    retVal = SocketManager.UDBClient.dbRecordDelete("tMapImage", strQ);

                    string d_code = Global.NONE_DEFINED; // 전체도면
                    string d_name = "Whole Image";
                    byte[] d_fileData = ImgBuffer;// Common.ImageToByteArray(ptbDrawing.BackgroundImage, m_fileName.Remove(0, m_fileName.Length - 3));

                    retVal = SocketManager.UDBClient.dbRecordWrite("tMapImage", 5,
                            "C_Code", UDBClient.DefColType.COL_CHAR, d_code, Common.GetLength(d_code),
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                            "C_FileName", UDBClient.DefColType.COL_CHAR, m_fileName, Common.GetLength(m_fileName),
                            "L_FileSize", UDBClient.DefColType.COL_LONG, m_fileSize, 4,
                            "B_FileData", UDBClient.DefColType.COL_LVBINARY, d_fileData, d_fileData.Length);

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[W:tMapImage] Fail to Save Map Image");
                        return;
                    }
                    mapimg.FileData = (byte[])d_fileData.Clone();
                    SystemConfig.MapImgs.Update(mapimg);
                }

                // Item 모두 저장(모두 삭제 ==> 재저장)
                retVal = SocketManager.UDBClient.dbRecordDelete("iMapDrawing", "");

                foreach (MapImage item in m_curMapImages.GetMapImages())
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iMapDrawing", 3,
                            "C_MapCode", UDBClient.DefColType.COL_CHAR, item.Code, Common.GetLength(item.Code),
                            "L_PosX", UDBClient.DefColType.COL_LONG, item.PosX, 4,
                            "L_PosY", UDBClient.DefColType.COL_LONG, item.PosY, 4);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK) break;

                    MapImage mapimg = SystemConfig.MapImgs.GetMapImage(item.Code);
                    mapimg.PosX = item.PosX;
                    mapimg.PosY = item.PosY;
                }

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_MAPIMAGE, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_DRAWINGPOSITION, LOG.PROC_INSERT, "", m_fileName);
            }

            // 키보드로 Delete한 맵 적용
            foreach (string delCode in m_delCode)
            {
                MapImage mi = SystemConfig.MapImgs.GetMapImage(delCode);
                mi.PosX = -1;
                mi.PosY = -1;
                SystemConfig.MapImgs.Update(mi);
            }

            this.DialogResult = DialogResult.OK;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string strQ;
            // 도면 정보 삭제
            strQ = string.Format("where c_code = '{0}'", Global.NONE_DEFINED);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("tMapImage", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tMapImage] Fail to Delete Map Image");
                return;
            }
            SystemConfig.MapImgs.Remove(Global.NONE_DEFINED);

            // 해당 도면 정보 삭제(전체 테이블 삭제)
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapDrawing", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:iMapDrawing] Fail to Delete Map Item(Drawing)");
                return;
            }

            List<MapImage> mapList = SystemConfig.MapImgs.GetMapImages();
            for (int i = 0; i < SystemConfig.MapImgs.Count; i++)
            {
                mapList[i].PosX = -1;
                mapList[i].PosY = -1;
            }

            // 화면 초기화
            ptbDrawing.BackgroundImage = null;
            m_curMapImages.Clear();

            SocketFunction socFunc = new SocketFunction();
            socFunc.BroadcastClientModify(JOB.CLASS_MAPIMAGE, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_DRAWINGPOSITION, LOG.PROC_DELETE, "");

            this.DialogResult = DialogResult.OK;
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

                //int tid;
                SelectItemMapFm dlg = new SelectItemMapFm(MapType.Drawing);
                dlg.MapCode = Global.NONE_DEFINED;
                dlg.DelCode = m_delCode;
                dlg.MapImages = m_curMapImages;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    m_delCode.Remove(dlg.MapCode);

                    ucMapZone map = new ucMapZone(dlg.MapCode, dlg.Name);
                    map.Location = new Point(e.X, e.Y);
                    map.onUpdate += new ucMapZone.UpdateDelegate(map_onUpdate);
                    map.onMoving += new ucMapZone.ControlMoveDelegate(map_onMoving);
                    Control ctrl = (Control)map;
                    ctrl.Name = dlg.MapCode;
                    ptbDrawing.Controls.Add(ctrl);

                    MapImage mt = new MapImage();
                    mt.Code = dlg.MapCode;
                    mt.Name = dlg.Name;
                    mt.PosX = e.X;
                    mt.PosY = e.Y;
                    m_curMapImages.Add(mt);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
