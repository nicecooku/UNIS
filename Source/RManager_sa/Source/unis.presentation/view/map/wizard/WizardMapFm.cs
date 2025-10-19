using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.socket.client;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.map
{
    public partial class WizardMapFm : BasicStyleFm
    {
        private LogManager udb_log = new common.LogManager(LogType.Database);

        ucSelectTotalMap m_selectTotalMap;
        ucRegTerminalDraw m_regTerminalDraw;
        ucRegDraw m_regDraw;
        ucFinish m_finish;


        public Terminals m_availableTerminals;
        private MapTerminals m_mapTerminals;
        private MapImages m_mapImages;


        Control[] m_pages;
        int m_pageIndex;

        public WizardMapFm()
        {
            InitializeComponent();

            // 데이터 초기화
            m_availableTerminals = new Terminals();
            m_mapTerminals = new MapTerminals();
            m_mapImages = new MapImages();

            foreach (Terminal item in SystemConfig.TerminalInfo.GetTerminals())
            {
                m_availableTerminals.Add(item);
            }
            foreach (MapTerminal item in SystemConfig.MapTerminals.GetMapTerminals())
            {
                m_mapTerminals.Add(item);
                m_availableTerminals.Remove(item.TID);
            }
            foreach (MapImage item in SystemConfig.MapImgs.GetMapImages())
            {
                m_mapImages.Add(item);
            }
            //


            m_selectTotalMap = new ucSelectTotalMap();
            m_regTerminalDraw = new ucRegTerminalDraw();
            m_regTerminalDraw.m_availableTerminals = m_availableTerminals;
            m_regTerminalDraw.m_mapTerminals = m_mapTerminals;
            m_regTerminalDraw.m_mapImages = m_mapImages;

            m_regDraw = new ucRegDraw();
            m_regDraw.m_mapImages = m_mapImages;

            m_finish = new ucFinish();

            m_pages = new Control[4] { m_selectTotalMap, m_regTerminalDraw, m_regDraw, m_finish };

            for (int i = 0; i < m_pages.Length; i++)
            {
                m_pages[i].Hide();
                m_pages[i].Dock = DockStyle.Fill;
                pnlPage.Controls.Add(m_pages[i]);
            }
            showPage(0);

            btnBefore.Enabled = false;


        }

        private void WizardMapFm_Load(object sender, EventArgs e)
        {
            m_selectTotalMap.InitData();
            //m_regTerminalDraw.InitData();
            //m_regDraw.InitData();
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_WIZARDMAP);

            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);
            btnBefore.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PREV);
            btnNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NEXT);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblTree1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITIALIZATION);
            lblTree2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETTERMINAL);
            lblTree3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETDRAWING);
            lblTree4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_DRAWINGS);
            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MAP_STEP1);


            m_selectTotalMap.InitControlText();
            m_regTerminalDraw.InitControlText();
            m_regDraw.InitControlText();
            m_finish.InitControlText();

        }

        public override void InitFont()
        {
            base.InitFont();

            btnBefore.Font = Font;
            btnNext.Font = Font;
            btnFinish.Font = Font;
            btnCancel.Font = Font;

            m_selectTotalMap.InitFont(Font);
            m_regTerminalDraw.InitFont(Font);
            m_regDraw.InitFont(Font);
            m_finish.InitFont(Font);
        }


        void showPage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pageIndex = i;
            m_pages[i].Show();
        }

        void hidePage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pages[i].Hide();
        }

        void next()
        {
            if (m_pageIndex == 0)
            {
                if (string.IsNullOrEmpty(m_selectTotalMap.txtMapPath.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SET_MAPIMAGE));
                }
                else
                {
                    hidePage(m_pageIndex);
                    showPage(m_pageIndex + 1);

                    m_mapImages.Remove(Global.NONE_DEFINED);
                    MapImage mapimg = new MapImage();
                    mapimg.Code = Global.NONE_DEFINED;
                    mapimg.Name = "Whole Image";
                    mapimg.FileName = m_selectTotalMap.txtMapPath.Text;
                    mapimg.FileData = m_selectTotalMap.ImgBuffer;
                    mapimg.FileSize = m_selectTotalMap.ImgBuffer.Length;
                    //mapimg.FileImage = m_selectTotalMap.picMap.Image;
                    m_mapImages.Add(mapimg);

                    this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_2;
                    m_regTerminalDraw.InitData();
                }
                btnBefore.Enabled = true;
            }
            else if (m_pageIndex == 1)
            {
                if (m_regTerminalDraw.lsvData.Items.Count > 0)
                {
                    hidePage(m_pageIndex);
                    showPage(m_pageIndex + 1);

                    this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_3;
                    m_regDraw.m_mapImages = m_mapImages = m_regTerminalDraw.m_mapImages;
                    m_mapTerminals = m_regTerminalDraw.m_mapTerminals;
                    m_regDraw.InitData();

                }
                else
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOEXISTMAPCODE));// "구역별 도면 코드를 추가하세요. 구역별 도면 코드가 하나라도 존재해야 전체 도면 이미지를 설정할 수 있습니다.");
            }
            else if (m_pageIndex == 2)
            {
                hidePage(m_pageIndex);
                showPage(m_pageIndex + 1);

                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_4;
                m_finish.m_mapImages = m_mapImages = m_regDraw.m_mapImages;
                m_finish.m_mapTerminals = m_mapTerminals = m_regTerminalDraw.m_mapTerminals;
                m_finish.InitData();
                btnNext.Enabled = false;
                btnFinish.Visible = true;

            }

            UpdateMessage();
        }

        void before()
        {
            if (m_pageIndex > 0)
            {
                hidePage(m_pageIndex);
                showPage(m_pageIndex - 1);

                //lblMealInfo.Visible = false;
                //picMealInfo.Visible = false;
            }

            if (m_pageIndex == 0)
            {
                btnBefore.Enabled = false;
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_1;
            }
            else if (m_pageIndex == 1)
            {
                btnBefore.Enabled = true;
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_2;
            }
            else if (m_pageIndex == 2)
            {
                btnNext.Enabled = true;
                btnFinish.Visible = false;
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_3;
            }
            else if (m_pageIndex == 3)
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_4;

            UpdateMessage();
        }

        private void UpdateMessage()
        {
            Font fnt = new Font(this.Font, FontStyle.Bold);
            lblTree1.Font = base.Font;
            lblTree2.Font = base.Font;
            lblTree3.Font = base.Font;
            lblTree4.Font = base.Font;

            if (m_pageIndex == 0)
            {
                lblTree1.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_DRAWINGS);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MAP_STEP1);
            }
            else if (m_pageIndex == 1)
            {
                lblTree2.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETTERMINAL);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MAP_STEP2);
            }
            else if (m_pageIndex == 2)
            {
                lblTree3.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_MAPSETDRAWING);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MAP_STEP3);
            }
            else if (m_pageIndex == 3)
            {
                lblTree4.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MAP_STEP4);
            }
        }



        private void btnBefore_Click(object sender, EventArgs e)
        {
            before();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            next();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            DBFunction dbFunc = new DBFunction();

            // 도면 이미지 저장
            byte retVal = SocketManager.UDBClient.dbRecordDelete("tMapImage", ""); // 이미지
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapDrawing", ""); // 위치
            SystemConfig.MapImgs.Clear();

            foreach (MapImage mapImg in m_mapImages.GetMapImages())
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("tMapImage", 5,
                           "C_Code", UDBClient.DefColType.COL_CHAR, mapImg.Code, Common.GetLength(mapImg.Code),
                           "C_Name", UDBClient.DefColType.COL_VCHAR, mapImg.Name, Common.GetLength(mapImg.Name),
                           "C_FileName", UDBClient.DefColType.COL_CHAR, mapImg.FileName, Common.GetLength(mapImg.FileName),
                           "L_FileSize", UDBClient.DefColType.COL_LONG, mapImg.FileSize, 4,
                           "B_FileData", UDBClient.DefColType.COL_LVBINARY, mapImg.FileData, mapImg.FileData.Length);

                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    udb_log.Error("[W:iMapItem] Fail to Regist Map Item");
                    return;
                }
                SystemConfig.MapImgs.Add(mapImg);

                if (mapImg.PosX > 0 && mapImg.PosY > 0)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iMapDrawing", 3,
                      "C_MapCode", UDBClient.DefColType.COL_CHAR, mapImg.Code, Common.GetLength(mapImg.Code),
                      "L_PosX", UDBClient.DefColType.COL_LONG, mapImg.PosX, 4,
                      "L_PosY", UDBClient.DefColType.COL_LONG, mapImg.PosY, 4);
                    //if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    //    break;
                }

                if (mapImg.Code == "****")
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_DRAWINGPOSITION, LOG.PROC_INSERT, "", mapImg.FileName);
                else
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOCATION, LOG.DETAIL_TERMINALPOSITION, LOG.PROC_INSERT, mapImg.Code);

            }

            // 단말기 위치 저장
            retVal = SocketManager.UDBClient.dbRecordDelete("iMapTerminal", "");
            SystemConfig.MapTerminals.Clear();
            foreach (MapTerminal mapTerminal in m_mapTerminals.GetMapTerminals())
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iMapTerminal", 6,
                     "C_MapCode", UDBClient.DefColType.COL_CHAR, mapTerminal.MapCode, Common.GetLength(mapTerminal.MapCode),
                     "L_TID", UDBClient.DefColType.COL_LONG, mapTerminal.TID, 4,
                     "L_Type", UDBClient.DefColType.COL_LONG, mapTerminal.Type, 4,
                     "L_PosX", UDBClient.DefColType.COL_LONG, mapTerminal.PosX, 4,
                     "L_PosY", UDBClient.DefColType.COL_LONG, mapTerminal.PosY, 4,
                     "L_Size", UDBClient.DefColType.COL_LONG, mapTerminal.Size, 4
                     );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    udb_log.Error("[W:iMapItem] Fail to Regist Map Item");
                    continue;
                }

                SystemConfig.MapTerminals.Add(mapTerminal);
            }

            SocketFunction socFunc = new SocketFunction();
            socFunc.BroadcastClientModify(JOB.CLASS_MAPIMAGE, JOB.PROC_MODIFY, 0, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST));
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
