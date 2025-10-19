using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.work
{
    public partial class TransWorkResultFm : BasicStyleFm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        string m_strWorkID;
        string m_strWorkPw;

        public TransWorkResultFm()
        {
            InitializeComponent();
        }

        private void TransWorkResultFm_Load(object sender, EventArgs e)
        {
            //SystemConfig.RemoteConfig.w
            //GetPrivateProfileString("Trans Database", "UNIS_Work_ID", theApp.dbMainInfo.LogonID, UnisWorkID, sizeof(UnisWorkID), theApp.m_szINIPath);
            //GetPrivateProfileString("Trans Database", "UNIS_Work_PW", theApp.dbMainInfo.LogonPW, UnisWorkPW, sizeof(UnisWorkPW), theApp.m_szINIPath);

            //BYTE retVal;
            //if (udbWork.svrConnect(sc.udbServerIP, sc.udbServerPort) != (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    MessageBoxEx.Show("[C:UDB] Fail to connect UDB_Server");
            //    GetDlgItem(IDC_BT_PROCESS)->EnableWindow(FALSE);
            //    return TRUE;
            //}

            //retVal = udbWork.dbGetSource(ODBC_UNIS_WORK, UnisWorkID, UnisWorkPW);
            //if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    MessageBoxEx.Show("[UNIS_Work] Not registed at ODBC Management.!!!");
            //    GetDlgItem(IDC_BT_PROCESS)->EnableWindow(FALSE);
            //}
            //udbWork.svrDisconnect();

            //// 마지막 전송일 다음날 ~ 최종 근태 처리일까지 표시
            //string str;
            //str = theApp.GetProfileString("Work_Trans", "Last_Trans_Date", "20010101");
            //str = GetDiffDate(str, 1);
            //m_tPeriod1 = COleDateTime(atoi(str.Mid(0, 4)), atoi(str.Mid(4, 2)), atoi(str.Mid(6, 2)), 0, 0, 0);
            //str = theApp.GetProfileString("Work_Result", "Last_Proc_Date", "20010101");
            //m_tPeriod2 = COleDateTime(atoi(str.Mid(0, 4)), atoi(str.Mid(4, 2)), atoi(str.Mid(6, 2)), 0, 0, 0);

            //m_nTransData = 0;

            string str = SystemConfig.RemoteConfig.WorkLastProc.LastTransDate;
            if (string.IsNullOrEmpty(str))
            {
                DateTime nowTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                dtpStart.Value = nowTime;
            }
            else
            {
                str = str.Insert(6, "-").Insert(4, "-");
                dtpStart.Value = Convert.ToDateTime(str);
            }
            str = SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate;
            if (string.IsNullOrEmpty(str))
            {
                DateTime nowTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
                dtpEnd.Value = nowTime;
            }
            else
            {
                str = str.Insert(6, "-").Insert(4, "-");
                dtpEnd.Value = Convert.ToDateTime(str);
            }

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.DATABASE_CONFIG;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x00;    //get                        
            ph.Param3[1] = 0x04;    //Work DB    
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.DATABASE_CONFIG)
            {
                if (e.PacketHeader.Param3[0] == 0)
                {
                    if (e.PacketHeader.Param3[1] == 4) // Work dB
                    {
                        DATABASE_INFO dbinfo = new DATABASE_INFO();
                        DataManager.ByteToStruct(e.ExtraData, dbinfo);


                        string strOdbcName = Common.GetString(dbinfo.OdbcName);
                        m_strWorkID = Common.GetString(dbinfo.LogonID);
                        m_strWorkPw = Common.GetString(dbinfo.LogonPW);
                    }
                }
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT);

            // Text 변경
            btnSend.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TRANS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            //GetDlgItem(IDC_ST_FROMTO)MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO));
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblSendData.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TRANS_DATA);
            rdbWorkResult.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TRANS_DATA0);
            rdbSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TRANS_DATA1);
            rdbExceptRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TRANS_DATA2);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            UDBClient workUDB = new UDBClient("TransWorkResult UDB");
            string Version = "";
            byte retVal2 = workUDB.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
            if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (string.IsNullOrEmpty(m_strWorkID))
                    m_strWorkID = "unisuser";
                if (string.IsNullOrEmpty(m_strWorkPw))
                    m_strWorkPw = "unisamho";
                retVal2 = workUDB.dbConnect(Global.UNIS_Work, m_strWorkID, m_strWorkPw);
                if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (workUDB.fStateDB)
                    {
                        if (rdbWorkResult.Checked)
                        {
                            TransWorkResult(workUDB);
                        }
                        else if (rdbSummary.Checked)
                        {
                            TransWorkSummary(workUDB);
                        }
                        else if (rdbExceptRecord.Checked)
                        {
                            TransExceptRecord(workUDB);
                        }
                    }
                }
                else
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DB_CONN_FAIL), MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DB_CONN_FAIL), MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            workUDB.dbDisconnect();
            workUDB.svrDisconnect();
        }

        bool TransWorkResult(UDBClient udbWork)
        {
            if (dtpEnd.Value < dtpStart.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return false;
            }

            string sPeriod1, sPeriod2;
            sPeriod1 = dtpStart.Value.ToString("yyyyMMdd");
            sPeriod2 = dtpEnd.Value.ToString("yyyyMMdd");

            if (Common.GetDiffDays(sPeriod1, sPeriod2) > 31) // 전송 기간은 최대 31일로 제한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_31));
                return false;
            }

            byte retVal;
            string str;
            // 대상 테이블 데이타 모두 삭제
            str = string.Format("delete from wWorkResult where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", sPeriod1, sPeriod2);
            retVal = udbWork.dbExecuteQuery(str);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                str = "[D:wWorkResult] Fail to delete period Work_Result.!!!";
                MessageBoxEx.Show(str);
                return false;
            }

            // 해당 기간 데이타 전송 갯수 얻기
            string strQ;
            byte[] len = new byte[4];
            byte[] d_TotalCount = new byte[4];

            strQ = string.Format("where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", sPeriod1, sPeriod2);
            retVal = SocketManager.UDBClient.dbRecordRead("wWorkResult", 1, strQ,
                "count(1)", UDBClient.DefColType.COL_LONG, d_TotalCount, d_TotalCount.Length, len);
            int nTotalCount = BitConverter.ToInt32(d_TotalCount, 0);
            if (nTotalCount <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_TRANS_DATA));
                return false;
            }
            progressBar1.Minimum = 0;
            progressBar1.Maximum = nTotalCount;


            // 해당 기간 데이타 전송
            bool bResult = true;
            byte retVal1, retVal2;

            byte[] uid = new byte[4];
            byte[] name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] cOffice = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_cOffice = new byte[4];
            byte[] nOffice = new byte[SIZE.NAME + 1]; byte[] l_nOffice = new byte[4];
            byte[] cPost = new byte[SIZE.POST_CODE + 1]; byte[] l_cPost = new byte[4];
            byte[] nPost = new byte[SIZE.NAME + 1]; byte[] l_nPost = new byte[4];
            byte[] cStaff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_cStaff = new byte[4];
            byte[] nStaff = new byte[SIZE.NAME + 1]; byte[] l_nStaff = new byte[4];
            byte[] workDate = new byte[SIZE.DATEONLY + 1]; byte[] l_workDate = new byte[4];
            byte[] cShift = new byte[SIZE.CODE2 + 1]; byte[] l_cShift = new byte[4];
            byte[] nShift = new byte[SIZE.NAME + 1]; byte[] l_nShift = new byte[4];
            byte[] complete = new byte[4]; // 근태처리 완성여부(0:완성, 1:미완성)
            byte[] workState = new byte[4];	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
            byte[] multiRange = new byte[4]; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
            byte[] intime = new byte[4], outtime = new byte[4]; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
            byte[] latetime = new byte[4], lacktime = new byte[4];
            byte[] wt1in = new byte[4], wt1out = new byte[4], wt1late = new byte[4], wt1lack = new byte[4], wt1time = new byte[4];
            byte[] wt2in = new byte[4], wt2out = new byte[4], wt2late = new byte[4], wt2lack = new byte[4], wt2time = new byte[4];
            byte[] wt3in = new byte[4], wt3out = new byte[4], wt3late = new byte[4], wt3lack = new byte[4], wt3time = new byte[4];
            byte[] wt4in = new byte[4], wt4out = new byte[4], wt4late = new byte[4], wt4lack = new byte[4], wt4time = new byte[4];
            byte[] wt5in = new byte[4], wt5out = new byte[4], wt5late = new byte[4], wt5lack = new byte[4], wt5time = new byte[4];
            byte[] wt6in = new byte[4], wt6out = new byte[4], wt6late = new byte[4], wt6lack = new byte[4], wt6time = new byte[4];
            byte[] paymoney = new byte[8];
            byte[] fmodify = new byte[4];
            byte[] remark = new byte[251]; byte[] l_remark = new byte[4];

            int nCount = 0, nFailCount = 0;
            int longLen = 4;// sizeof(long);
            int doubleLen = 8;// sizeof(double);
            int longSize = 4;// sizeof(long);
            int doubleSize = 8;// sizeof(double);
            //long dateLen, nameLen, uniqueLen, cOfficeLen, nOfficeLen, cPostLen, nPostLen, cStaffLen, nStaffLen, cShiftLen, nShiftLen, remarkLen;

            retVal1 = SocketManager.UDBClient.dbFetchRead("wWorkResult", 52, strQ,
                         "C_WorkDate", UDBClient.DefColType.COL_CHAR, workDate, workDate.Length, l_workDate,
                         "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len,
                         "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name,
                         "C_Unique", UDBClient.DefColType.COL_VCHAR, unique, unique.Length, l_unique,
                         "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, cOffice, cOffice.Length, l_cOffice,
                         "C_OfficeName", UDBClient.DefColType.COL_VCHAR, nOffice, nOffice.Length, l_nOffice,
                         "C_PostCode", UDBClient.DefColType.COL_VCHAR, cPost, cPost.Length, l_cPost,
                         "C_PostName", UDBClient.DefColType.COL_VCHAR, nPost, nPost.Length, l_nPost,
                         "C_StaffCode", UDBClient.DefColType.COL_VCHAR, cStaff, cStaff.Length, l_cStaff,
                         "C_StaffName", UDBClient.DefColType.COL_VCHAR, nStaff, nStaff.Length, l_nStaff,
                         "C_ShiftCode", UDBClient.DefColType.COL_CHAR, cShift, cShift.Length, l_cShift,
                         "C_ShiftName", UDBClient.DefColType.COL_VCHAR, nShift, nShift.Length, l_nShift,
                         "L_WorkState", UDBClient.DefColType.COL_LONG, workState, longLen, len,
                         "L_Complete", UDBClient.DefColType.COL_LONG, complete, longLen, len,
                         "L_InTime", UDBClient.DefColType.COL_LONG, intime, longLen, len,
                         "L_OutTime", UDBClient.DefColType.COL_LONG, outtime, longLen, len,
                         "L_LateTime", UDBClient.DefColType.COL_LONG, latetime, longLen, len,
                         "L_LackTime", UDBClient.DefColType.COL_LONG, lacktime, longLen, len,
                         "L_MultiRange", UDBClient.DefColType.COL_LONG, multiRange, longSize, len,
                         "L_WT1In", UDBClient.DefColType.COL_LONG, wt1in, longLen, len,
                         "L_WT1Out", UDBClient.DefColType.COL_LONG, wt1out, longLen, len,
                         "L_WT1Late", UDBClient.DefColType.COL_LONG, wt1late, longLen, len,
                         "L_WT1Lack", UDBClient.DefColType.COL_LONG, wt1lack, longLen, len,
                         "L_WT1Time", UDBClient.DefColType.COL_LONG, wt1time, longLen, len,
                         "L_WT2In", UDBClient.DefColType.COL_LONG, wt2in, longLen, len,
                         "L_WT2Out", UDBClient.DefColType.COL_LONG, wt2out, longLen, len,
                         "L_WT2Late", UDBClient.DefColType.COL_LONG, wt2late, longLen, len,
                         "L_WT2Lack", UDBClient.DefColType.COL_LONG, wt2lack, longLen, len,
                         "L_WT2Time", UDBClient.DefColType.COL_LONG, wt2time, longLen, len,
                         "L_WT3In", UDBClient.DefColType.COL_LONG, wt3in, longLen, len,
                         "L_WT3Out", UDBClient.DefColType.COL_LONG, wt3out, longLen, len,
                         "L_WT3Late", UDBClient.DefColType.COL_LONG, wt3late, longLen, len,
                         "L_WT3Lack", UDBClient.DefColType.COL_LONG, wt3lack, longLen, len,
                         "L_WT3Time", UDBClient.DefColType.COL_LONG, wt3time, longLen, len,
                         "L_WT4In", UDBClient.DefColType.COL_LONG, wt4in, longLen, len,
                         "L_WT4Out", UDBClient.DefColType.COL_LONG, wt4out, longLen, len,
                         "L_WT4Late", UDBClient.DefColType.COL_LONG, wt4late, longLen, len,
                         "L_WT4Lack", UDBClient.DefColType.COL_LONG, wt4lack, longLen, len,
                         "L_WT4Time", UDBClient.DefColType.COL_LONG, wt4time, longLen, len,
                         "L_WT5In", UDBClient.DefColType.COL_LONG, wt5in, longLen, len,
                         "L_WT5Out", UDBClient.DefColType.COL_LONG, wt5out, longLen, len,
                         "L_WT5Late", UDBClient.DefColType.COL_LONG, wt5late, longLen, len,
                         "L_WT5Lack", UDBClient.DefColType.COL_LONG, wt5lack, longLen, len,
                         "L_WT5Time", UDBClient.DefColType.COL_LONG, wt5time, longLen, len,
                         "L_WT6In", UDBClient.DefColType.COL_LONG, wt6in, longLen, len,
                         "L_WT6Out", UDBClient.DefColType.COL_LONG, wt6out, longLen, len,
                         "L_WT6Late", UDBClient.DefColType.COL_LONG, wt6late, longLen, len,
                         "L_WT6Lack", UDBClient.DefColType.COL_LONG, wt6lack, longLen, len,
                         "L_WT6Time", UDBClient.DefColType.COL_LONG, wt6time, longLen, len,
                         "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, paymoney, 8, len,
                         "L_Modify", UDBClient.DefColType.COL_LONG, fmodify, longLen, len,
                         "C_Remark", UDBClient.DefColType.COL_VCHAR, remark, remark.Length, l_remark);
            if (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
            {
                while (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal1 = SocketManager.UDBClient.dbFetchGet();
                    if (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        WorkResult wr = new WorkResult();
                        wr.uid = BitConverter.ToInt32(uid, 0);
                        wr.name = Common.GetString(name, 0, BitConverter.ToInt32(l_name, 0));
                        wr.unique = Common.GetString(unique, 0, BitConverter.ToInt32(l_unique, 0));
                        wr.cOffice = Common.GetString(cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                        wr.nOffice = Common.GetString(nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                        wr.cPost = Common.GetString(cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                        wr.nPost = Common.GetString(nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                        wr.cStaff = Common.GetString(cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                        wr.nStaff = Common.GetString(nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                        wr.workDate = Common.GetString(workDate, 0, BitConverter.ToInt32(l_workDate, 0));
                        wr.cShift = Common.GetString(cShift, 0, BitConverter.ToInt32(l_cShift, 0));
                        wr.nShift = Common.GetString(nShift, 0, BitConverter.ToInt32(l_nShift, 0));

                        wr.complete = BitConverter.ToInt32(complete, 0);
                        wr.workState = BitConverter.ToInt32(workState, 0);
                        wr.multiRange = BitConverter.ToInt32(multiRange, 0);
                        wr.intime = BitConverter.ToInt32(intime, 0);
                        wr.outtime = BitConverter.ToInt32(outtime, 0);
                        wr.latetime = BitConverter.ToInt32(latetime, 0);
                        wr.lacktime = BitConverter.ToInt32(lacktime, 0);
                        wr.wtin[0] = BitConverter.ToInt32(wt1in, 0);
                        wr.wtout[0] = BitConverter.ToInt32(wt1out, 0);
                        wr.wtlate[0] = BitConverter.ToInt32(wt1late, 0);
                        wr.wtlack[0] = BitConverter.ToInt32(wt1lack, 0);
                        wr.wttime[0] = BitConverter.ToInt32(wt1time, 0);
                        wr.wtin[1] = BitConverter.ToInt32(wt2in, 0);
                        wr.wtout[1] = BitConverter.ToInt32(wt2out, 0);
                        wr.wtlate[1] = BitConverter.ToInt32(wt2late, 0);
                        wr.wtlack[1] = BitConverter.ToInt32(wt2lack, 0);
                        wr.wttime[1] = BitConverter.ToInt32(wt2time, 0);
                        wr.wtin[2] = BitConverter.ToInt32(wt3in, 0);
                        wr.wtout[2] = BitConverter.ToInt32(wt3out, 0);
                        wr.wtlate[2] = BitConverter.ToInt32(wt3late, 0);
                        wr.wtlack[2] = BitConverter.ToInt32(wt3lack, 0);
                        wr.wttime[2] = BitConverter.ToInt32(wt3time, 0);
                        wr.wtin[3] = BitConverter.ToInt32(wt4in, 0);
                        wr.wtout[3] = BitConverter.ToInt32(wt4out, 0);
                        wr.wtlate[3] = BitConverter.ToInt32(wt4late, 0);
                        wr.wtlack[3] = BitConverter.ToInt32(wt4lack, 0);
                        wr.wttime[3] = BitConverter.ToInt32(wt4time, 0);
                        wr.wtin[4] = BitConverter.ToInt32(wt5in, 0);
                        wr.wtout[4] = BitConverter.ToInt32(wt5out, 0);
                        wr.wtlate[4] = BitConverter.ToInt32(wt5late, 0);
                        wr.wtlack[4] = BitConverter.ToInt32(wt5lack, 0);
                        wr.wttime[4] = BitConverter.ToInt32(wt5time, 0);
                        wr.wtin[5] = BitConverter.ToInt32(wt6in, 0);
                        wr.wtout[5] = BitConverter.ToInt32(wt6out, 0);
                        wr.wtlate[5] = BitConverter.ToInt32(wt6late, 0);
                        wr.wtlack[5] = BitConverter.ToInt32(wt6lack, 0);
                        wr.wttime[5] = BitConverter.ToInt32(wt6time, 0);
                        wr.paymoney = BitConverter.ToDouble(paymoney, 0);
                        wr.fmodify = BitConverter.ToInt32(fmodify, 0);
                        wr.remark = Common.GetString(remark, 0, BitConverter.ToInt32(l_remark, 0));

                        retVal2 = udbWork.dbRecordWrite("wWorkResult", 52,
                                    "C_WorkDate", UDBClient.DefColType.COL_CHAR, wr.workDate, Common.GetLength(wr.workDate),
                                    "L_UID", UDBClient.DefColType.COL_LONG, wr.uid, longSize,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, wr.name, Common.GetLength(wr.name),
                                    "C_Unique", UDBClient.DefColType.COL_VCHAR, wr.unique, Common.GetLength(wr.unique),
                                    "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, wr.cOffice, Common.GetLength(wr.cOffice),
                                    "C_OfficeName", UDBClient.DefColType.COL_VCHAR, wr.nOffice, Common.GetLength(wr.nOffice),
                                    "C_PostCode", UDBClient.DefColType.COL_VCHAR, wr.cPost, Common.GetLength(wr.cPost),
                                    "C_PostName", UDBClient.DefColType.COL_VCHAR, wr.nPost, Common.GetLength(wr.nPost),
                                    "C_StaffCode", UDBClient.DefColType.COL_VCHAR, wr.cStaff, Common.GetLength(wr.cStaff),
                                    "C_StaffName", UDBClient.DefColType.COL_VCHAR, wr.nStaff, Common.GetLength(wr.nStaff),
                                    "C_ShiftCode", UDBClient.DefColType.COL_CHAR, wr.cShift, Common.GetLength(wr.cShift),
                                    "C_ShiftName", UDBClient.DefColType.COL_VCHAR, wr.nShift, Common.GetLength(wr.nShift),
                                    "L_WorkState", UDBClient.DefColType.COL_LONG, wr.workState, longSize,
                                    "L_Complete", UDBClient.DefColType.COL_LONG, wr.complete, longSize,
                                    "L_InTime", UDBClient.DefColType.COL_LONG, wr.intime, longSize,
                                    "L_OutTime", UDBClient.DefColType.COL_LONG, wr.outtime, longSize,
                                    "L_LateTime", UDBClient.DefColType.COL_LONG, wr.latetime, longSize,
                                    "L_LackTime", UDBClient.DefColType.COL_LONG, wr.lacktime, longSize,
                                    "L_MultiRange", UDBClient.DefColType.COL_LONG, wr.multiRange, longSize,
                                    "L_WT1In", UDBClient.DefColType.COL_LONG, wr.wtin[0], longSize,
                                    "L_WT1Out", UDBClient.DefColType.COL_LONG, wr.wtout[0], longSize,
                                    "L_WT1Late", UDBClient.DefColType.COL_LONG, wr.wtlate[0], longSize,
                                    "L_WT1Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[0], longSize,
                                    "L_WT1Time", UDBClient.DefColType.COL_LONG, wr.wttime[0], longSize,
                                    "L_WT2In", UDBClient.DefColType.COL_LONG, wr.wtin[1], longSize,
                                    "L_WT2Out", UDBClient.DefColType.COL_LONG, wr.wtout[1], longSize,
                                    "L_WT2Late", UDBClient.DefColType.COL_LONG, wr.wtlate[1], longSize,
                                    "L_WT2Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[1], longSize,
                                    "L_WT2Time", UDBClient.DefColType.COL_LONG, wr.wttime[1], longSize,
                                    "L_WT3In", UDBClient.DefColType.COL_LONG, wr.wtin[2], longSize,
                                    "L_WT3Out", UDBClient.DefColType.COL_LONG, wr.wtout[2], longSize,
                                    "L_WT3Late", UDBClient.DefColType.COL_LONG, wr.wtlate[2], longSize,
                                    "L_WT3Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[2], longSize,
                                    "L_WT3Time", UDBClient.DefColType.COL_LONG, wr.wttime[2], longSize,
                                    "L_WT4In", UDBClient.DefColType.COL_LONG, wr.wtin[3], longSize,
                                    "L_WT4Out", UDBClient.DefColType.COL_LONG, wr.wtout[3], longSize,
                                    "L_WT4Late", UDBClient.DefColType.COL_LONG, wr.wtlate[3], longSize,
                                    "L_WT4Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[3], longSize,
                                    "L_WT4Time", UDBClient.DefColType.COL_LONG, wr.wttime[3], longSize,
                                    "L_WT5In", UDBClient.DefColType.COL_LONG, wr.wtin[4], longSize,
                                    "L_WT5Out", UDBClient.DefColType.COL_LONG, wr.wtout[4], longSize,
                                    "L_WT5Late", UDBClient.DefColType.COL_LONG, wr.wtlate[4], longSize,
                                    "L_WT5Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[4], longSize,
                                    "L_WT5Time", UDBClient.DefColType.COL_LONG, wr.wttime[4], longSize,
                                    "L_WT6In", UDBClient.DefColType.COL_LONG, wr.wtin[5], longSize,
                                    "L_WT6Out", UDBClient.DefColType.COL_LONG, wr.wtout[5], longSize,
                                    "L_WT6Late", UDBClient.DefColType.COL_LONG, wr.wtlate[5], longSize,
                                    "L_WT6Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[5], longSize,
                                    "L_WT6Time", UDBClient.DefColType.COL_LONG, wr.wttime[5], longSize,
                                    "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, wr.paymoney, doubleSize,
                                    "L_Modify", UDBClient.DefColType.COL_LONG, wr.fmodify, longSize,
                                    "C_Remark", UDBClient.DefColType.COL_VCHAR, wr.remark, Common.GetLength(wr.remark));
                        if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            nCount++;
                            str = string.Format("Progress {0}/{1}", nCount, nTotalCount);
                            lblStatus.Text = str;
                            progressBar1.Value = nCount;
                        }
                        else
                        {
                            log.Error(string.Format("[FW:wWorkResult] Fail to put Work_Result.!!! {0},{1},{2}", wr.workDate, wr.uid, wr.name));
                            bResult = false;
                        }
                    }
                    //else
                    //{
                    //    bResult = false;
                    //}
                }
            }
            else  // if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[FR:wWorkResult] Fail to get Work_Result.!!!");
                bResult = false;
            }

            SocketManager.UDBClient.dbFetchEnd();

            if (bResult)
            {
                // 최종 전송일자 수정
                SystemConfig.RemoteConfig.WorkLastProc.LastTransDate = sPeriod2;
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));
            }

            return bResult;
        }

        bool TransWorkSummary(UDBClient udbWork)
        {
            // 집계 전송 기간은 월단위로만 가능(최대 1년치)

            if (dtpEnd.Value < dtpStart.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return false;
            }

            string sPeriod1, sPeriod2;
            sPeriod1 = dtpStart.Value.ToString("yyyyMM00");// string.Format("%04d%02d00", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth());
            sPeriod2 = dtpEnd.Value.ToString("yyyyMM99");//string.Format("%04d%02d99", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth());

            if ((dtpEnd.Value.Year - dtpStart.Value.Year) > 1) // 최대 1년치
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_366));
                return false;
            }

            byte retVal;
            string str;
            // 대상 테이블 데이타 모두 삭제
            str = string.Format("delete from wWorkSummary where C_SumDate >= '{0}' and C_SumDate <= '{1}'", sPeriod1, sPeriod2);
            retVal = udbWork.dbExecuteQuery(str);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                str = "[D:wWorkSummary] Fail to delete period Work_Summary.!!!";
                MessageBoxEx.Show(str);
                return false;
            }

            // 해당 기간 데이타 전송 갯수 얻기
            string strQ;
            byte[] len = new byte[4];
            byte[] d_totalCount = new byte[4];

            strQ = string.Format("where C_SumDate >= '{0}' and C_SumDate <= '{1}'", sPeriod1, sPeriod2);
            retVal = SocketManager.UDBClient.dbRecordRead("wWorkSummary", 1, strQ,
                "count(1)", UDBClient.DefColType.COL_LONG, d_totalCount, d_totalCount.Length, len);
            int nTotalCount = BitConverter.ToInt32(d_totalCount, 0);
            if (nTotalCount <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_TRANS_DATA));
                return false;
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = nTotalCount;

            // 해당 기간 데이타 전송
            bool bResult = true;
            byte retVal1, retVal2;
            int nCount = 0;
            int longLen = 4; //sizeof(long);
            int doubleLen = 8; // sizeof(double);
            int longSize = 4; // sizeof(long);
            int doubleSize = 8; // sizeof(double);

            byte[] d_sumDate = new byte[SIZE.DATEONLY + 1]; byte[] l_sumDate = new byte[4];
            byte[] d_uid = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_dInclude = new byte[SIZE.DATEONLY + 1]; byte[] l_dInclude = new byte[4]; // 입사일
            byte[] d_dRetired = new byte[SIZE.DATEONLY + 1]; byte[] l_dRetired = new byte[4]; // 퇴사일
            byte[] d_cOffice = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_cOffice = new byte[4];
            byte[] d_nOffice = new byte[SIZE.NAME + 1]; byte[] l_nOffice = new byte[4];
            byte[] d_cPost = new byte[SIZE.POST_CODE + 1]; byte[] l_cPost = new byte[4];
            byte[] d_nPost = new byte[SIZE.NAME + 1]; byte[] l_nPost = new byte[4];
            byte[] d_cStaff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_cStaff = new byte[4];
            byte[] d_nStaff = new byte[SIZE.NAME + 1]; byte[] l_nStaff = new byte[4];
            byte[] d_workDate = new byte[SIZE.DATEONLY + 1]; byte[] l_workDate = new byte[4];
            byte[] d_cShift = new byte[SIZE.CODE2 + 1]; byte[] l_cShift = new byte[4];
            byte[] d_nShift = new byte[SIZE.NAME + 1]; byte[] l_nShift = new byte[4];
            byte[] d_complete = new byte[4]; // 근태처리 완성여부(0:완성, 1:미완성)
            byte[] d_workState = new byte[4];	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
            byte[] d_cWork = new byte[SIZE.CODE4 + 1]; byte[] l_cWork = new byte[4];
            byte[] d_nWork = new byte[SIZE.NAME + 1]; byte[] l_nWork = new byte[4];
            byte[] d_period1 = new byte[SIZE.DATEONLY + 1]; byte[] l_period1 = new byte[4];
            byte[] d_period2 = new byte[SIZE.DATEONLY + 1]; byte[] l_period2 = new byte[4];
            byte[] d_multiRange = new byte[4]; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
            byte[] d_intime = new byte[4], d_outtime = new byte[4]; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
            byte[] d_latetime = new byte[4], d_lacktime = new byte[4];
            byte[] d_st1late = new byte[4], d_st1lack = new byte[4], d_st1time = new byte[4];
            byte[] d_st2late = new byte[4], d_st2lack = new byte[4], d_st2time = new byte[4];
            byte[] d_st3late = new byte[4], d_st3lack = new byte[4], d_st3time = new byte[4];
            byte[] d_st4late = new byte[4], d_st4lack = new byte[4], d_st4time = new byte[4];
            byte[] d_st5late = new byte[4], d_st5lack = new byte[4], d_st5time = new byte[4];
            byte[] d_st6late = new byte[4], d_st6lack = new byte[4], d_st6time = new byte[4];
            byte[] d_paymoney = new byte[8];
            byte[] d_fmodify = new byte[4];
            byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];

            retVal1 = SocketManager.UDBClient.dbFetchRead("wWorkSummary", 37, strQ,
                        "C_SumDate", UDBClient.DefColType.COL_CHAR, d_sumDate, d_sumDate.Length, l_sumDate,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize, len,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                        "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                        "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, d_cOffice, d_cOffice.Length, l_cOffice,
                        "C_OfficeName", UDBClient.DefColType.COL_VCHAR, d_nOffice, d_nOffice.Length, l_nOffice,
                        "C_PostCode", UDBClient.DefColType.COL_VCHAR, d_cPost, d_cPost.Length, l_cPost,
                        "C_PostName", UDBClient.DefColType.COL_VCHAR, d_nPost, d_nPost.Length, l_nPost,
                        "C_StaffCode", UDBClient.DefColType.COL_VCHAR, d_cStaff, d_cStaff.Length, l_cStaff,
                        "C_StaffName", UDBClient.DefColType.COL_VCHAR, d_nStaff, d_nStaff.Length, l_nStaff,
                        "C_WorkCode", UDBClient.DefColType.COL_CHAR, d_cWork, d_cWork.Length, l_cWork,
                        "C_WorkName", UDBClient.DefColType.COL_VCHAR, d_nWork, d_nWork.Length, l_nWork,
                        "C_Period1", UDBClient.DefColType.COL_CHAR, d_period1, d_period1.Length, l_period1,
                        "C_Period2", UDBClient.DefColType.COL_CHAR, d_period2, d_period2.Length, l_period2,
                        "L_LateTime", UDBClient.DefColType.COL_LONG, d_latetime, longSize, len,
                        "L_LackTime", UDBClient.DefColType.COL_LONG, d_lacktime, longSize, len,
                        "L_ST1Late", UDBClient.DefColType.COL_LONG, d_st1late, longSize, len,
                        "L_ST1Lack", UDBClient.DefColType.COL_LONG, d_st1lack, longSize, len,
                        "L_ST1Time", UDBClient.DefColType.COL_LONG, d_st1time, longSize, len,
                        "L_ST2Late", UDBClient.DefColType.COL_LONG, d_st2late, longSize, len,
                        "L_ST2Lack", UDBClient.DefColType.COL_LONG, d_st2lack, longSize, len,
                        "L_ST2Time", UDBClient.DefColType.COL_LONG, d_st2time, longSize, len,
                        "L_ST3Late", UDBClient.DefColType.COL_LONG, d_st3late, longSize, len,
                        "L_ST3Lack", UDBClient.DefColType.COL_LONG, d_st3lack, longSize, len,
                        "L_ST3Time", UDBClient.DefColType.COL_LONG, d_st3time, longSize, len,
                        "L_ST4Late", UDBClient.DefColType.COL_LONG, d_st4late, longSize, len,
                        "L_ST4Lack", UDBClient.DefColType.COL_LONG, d_st4lack, longSize, len,
                        "L_ST4Time", UDBClient.DefColType.COL_LONG, d_st4time, longSize, len,
                        "L_ST5Late", UDBClient.DefColType.COL_LONG, d_st5late, longSize, len,
                        "L_ST5Lack", UDBClient.DefColType.COL_LONG, d_st5lack, longSize, len,
                        "L_ST5Time", UDBClient.DefColType.COL_LONG, d_st5time, longSize, len,
                        "L_ST6Late", UDBClient.DefColType.COL_LONG, d_st6late, longSize, len,
                        "L_ST6Lack", UDBClient.DefColType.COL_LONG, d_st6lack, longSize, len,
                        "L_ST6Time", UDBClient.DefColType.COL_LONG, d_st6time, longSize, len,
                        "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, d_paymoney, d_paymoney.Length, len,
                        "L_Modify", UDBClient.DefColType.COL_LONG, d_fmodify, longSize, len,
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);
            if (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
            {
                while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    WorkSummary ws = new WorkSummary();
                    ws.sumDate = Common.GetString(d_sumDate, 0, BitConverter.ToInt32(l_sumDate, 0));
                    ws.uid = BitConverter.ToInt32(d_uid, 0);
                    ws.name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    ws.unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    ws.cOffice = Common.GetString(d_cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                    ws.nOffice = Common.GetString(d_nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                    ws.cPost = Common.GetString(d_cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                    ws.nPost = Common.GetString(d_nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                    ws.cStaff = Common.GetString(d_cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                    ws.nStaff = Common.GetString(d_nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                    ws.nWork = Common.GetString(d_nWork, 0, BitConverter.ToInt32(l_nWork, 0));
                    ws.cWork = Common.GetString(d_cWork, 0, BitConverter.ToInt32(l_cWork, 0));
                    ws.period1 = Common.GetString(d_period1, 0, BitConverter.ToInt32(l_period1, 0));
                    ws.period2 = Common.GetString(d_period2, 0, BitConverter.ToInt32(l_period2, 0));
                    ws.latetime = BitConverter.ToInt32(d_latetime, 0);
                    ws.lacktime = BitConverter.ToInt32(d_lacktime, 0);
                    ws.st1late = BitConverter.ToInt32(d_st1late, 0); ws.st2late = BitConverter.ToInt32(d_st2late, 0); ws.st3late = BitConverter.ToInt32(d_st3late, 0); ws.st4late = BitConverter.ToInt32(d_st4late, 0); ws.st5late = BitConverter.ToInt32(d_st5late, 0); ws.st6late = BitConverter.ToInt32(d_st6late, 0);
                    ws.st1lack = BitConverter.ToInt32(d_st1lack, 0); ws.st2lack = BitConverter.ToInt32(d_st2lack, 0); ws.st3lack = BitConverter.ToInt32(d_st3lack, 0); ws.st4lack = BitConverter.ToInt32(d_st4lack, 0); ws.st5lack = BitConverter.ToInt32(d_st5lack, 0); ws.st6lack = BitConverter.ToInt32(d_st6lack, 0);
                    ws.st1time = BitConverter.ToInt32(d_st1time, 0); ws.st2time = BitConverter.ToInt32(d_st2time, 0); ws.st3time = BitConverter.ToInt32(d_st3time, 0); ws.st4time = BitConverter.ToInt32(d_st4time, 0); ws.st5time = BitConverter.ToInt32(d_st5time, 0); ws.st6time = BitConverter.ToInt32(d_st6time, 0);
                    ws.paymoney = BitConverter.ToDouble(d_paymoney, 0);
                    ws.fmodify = BitConverter.ToInt32(d_fmodify, 0);
                    ws.remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                    retVal2 = udbWork.dbRecordWrite("wWorkSummary", 37,
                        "C_SumDate", UDBClient.DefColType.COL_CHAR, ws.sumDate, Common.GetLength(ws.sumDate),
                        "L_UID", UDBClient.DefColType.COL_LONG, ws.uid, longSize,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, ws.name, Common.GetLength(ws.name),
                        "C_Unique", UDBClient.DefColType.COL_VCHAR, ws.unique, Common.GetLength(ws.unique),
                        "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, ws.cOffice, Common.GetLength(ws.cOffice),
                        "C_OfficeName", UDBClient.DefColType.COL_VCHAR, ws.nOffice, Common.GetLength(ws.nOffice),
                        "C_PostCode", UDBClient.DefColType.COL_VCHAR, ws.cPost, Common.GetLength(ws.cPost),
                        "C_PostName", UDBClient.DefColType.COL_VCHAR, ws.nPost, Common.GetLength(ws.nPost),
                        "C_StaffCode", UDBClient.DefColType.COL_VCHAR, ws.cStaff, Common.GetLength(ws.cStaff),
                        "C_StaffName", UDBClient.DefColType.COL_VCHAR, ws.nStaff, Common.GetLength(ws.nStaff),
                        "C_WorkCode", UDBClient.DefColType.COL_CHAR, ws.cWork, Common.GetLength(ws.cWork),
                        "C_WorkName", UDBClient.DefColType.COL_VCHAR, ws.nWork, Common.GetLength(ws.nWork),
                        "C_Period1", UDBClient.DefColType.COL_CHAR, ws.period1, Common.GetLength(ws.period1),
                        "C_Period2", UDBClient.DefColType.COL_CHAR, ws.period2, Common.GetLength(ws.period2),
                        "L_LateTime", UDBClient.DefColType.COL_LONG, ws.latetime, longSize,
                        "L_LackTime", UDBClient.DefColType.COL_LONG, ws.lacktime, longSize,
                        "L_ST1Late", UDBClient.DefColType.COL_LONG, ws.st1late, longSize,
                        "L_ST1Lack", UDBClient.DefColType.COL_LONG, ws.st1lack, longSize,
                        "L_ST1Time", UDBClient.DefColType.COL_LONG, ws.st1time, longSize,
                        "L_ST2Late", UDBClient.DefColType.COL_LONG, ws.st2late, longSize,
                        "L_ST2Lack", UDBClient.DefColType.COL_LONG, ws.st2lack, longSize,
                        "L_ST2Time", UDBClient.DefColType.COL_LONG, ws.st2time, longSize,
                        "L_ST3Late", UDBClient.DefColType.COL_LONG, ws.st3late, longSize,
                        "L_ST3Lack", UDBClient.DefColType.COL_LONG, ws.st3lack, longSize,
                        "L_ST3Time", UDBClient.DefColType.COL_LONG, ws.st3time, longSize,
                        "L_ST4Late", UDBClient.DefColType.COL_LONG, ws.st4late, longSize,
                        "L_ST4Lack", UDBClient.DefColType.COL_LONG, ws.st4lack, longSize,
                        "L_ST4Time", UDBClient.DefColType.COL_LONG, ws.st4time, longSize,
                        "L_ST5Late", UDBClient.DefColType.COL_LONG, ws.st5late, longSize,
                        "L_ST5Lack", UDBClient.DefColType.COL_LONG, ws.st5lack, longSize,
                        "L_ST5Time", UDBClient.DefColType.COL_LONG, ws.st5time, longSize,
                        "L_ST6Late", UDBClient.DefColType.COL_LONG, ws.st6late, longSize,
                        "L_ST6Lack", UDBClient.DefColType.COL_LONG, ws.st6lack, longSize,
                        "L_ST6Time", UDBClient.DefColType.COL_LONG, ws.st6time, longSize,
                        "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, ws.paymoney, doubleSize,
                        "L_Modify", UDBClient.DefColType.COL_LONG, ws.fmodify, longSize,
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, ws.remark, Common.GetLength(ws.remark));

                    if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        nCount++;
                        str = string.Format("Progress {0}/{1}", nCount, nTotalCount);
                        lblStatus.Text = str;
                        progressBar1.Value = nCount;
                    }
                    else
                    {
                        log.Error(string.Format("[FW:wWorkSummary] Fail to write Work_Summary.!!! {0},{1},{2}", ws.sumDate, ws.uid, ws.name));
                        bResult = false;
                    }

                }
            }
            else if (retVal1 == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[FR:wWorkSummary] Fail to get Work_Summary.!!!");
                bResult = false;
            }

            SocketManager.UDBClient.dbFetchEnd();

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));
            }

            return bResult;
        }

        bool TransExceptRecord(UDBClient udbWork)
        {
            if (dtpEnd.Value < dtpStart.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return false;
            }

            string sPeriod1, sPeriod2;
            sPeriod1 = dtpStart.Value.ToString("yyyyMMdd"); //.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
            sPeriod2 = dtpEnd.Value.ToString("yyyyMMdd"); //.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());

            if (Common.GetDiffDays(sPeriod1, sPeriod2) > 31) // 전송 기간은 최대 31일로 제한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_31));
                return false;
            }

            byte retVal;
            string str;
            // 대상 테이블 데이타 모두 삭제
            str = string.Format("delete from wExceptRecord where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", sPeriod1, sPeriod2);
            retVal = udbWork.dbExecuteQuery(str);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                str = "[D:wExceptRecord] Fail to delete period Except_Record.!!!";
                MessageBoxEx.Show(str);
                return false;
            }

            // 해당 기간 데이타 전송 갯수 얻기
            string strQ;
            byte[] len = new byte[4];
            byte[] d_nTotalCount = new byte[4];

            strQ = string.Format("where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", sPeriod1, sPeriod2);
            retVal = SocketManager.UDBClient.dbRecordRead("wExceptRecord", 1, strQ,
                "count(1)", UDBClient.DefColType.COL_LONG, d_nTotalCount, d_nTotalCount.Length, len);
            int nTotalCount = BitConverter.ToInt32(d_nTotalCount, 0);
            if (nTotalCount <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_TRANS_DATA));
                return false;
            }
            progressBar1.Minimum = 0;
            progressBar1.Maximum = nTotalCount;

            // 해당 기간 데이타 전송
            bool bResult = true;
            byte retVal1, retVal2;
            int nCount = 0;
            int longLen = 4; // sizeof(long);
            int doubleLen = 8; // sizeof(double);
            int longSize = 4; // sizeof(long);
            int doubleSize = 8; // sizeof(double);
            int nameLen, uniqueLen, cOfficeLen, nOfficeLen, cPostLen, nPostLen, cStaffLen, nStaffLen, cShiftLen, dateLen, nShiftLen;

            byte[] d_uid = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_dInclude = new byte[SIZE.DATEONLY + 1]; byte[] l_dInclude = new byte[4]; // 입사일
            byte[] d_dRetired = new byte[SIZE.DATEONLY + 1]; byte[] l_dRetired = new byte[4]; // 퇴사일
            byte[] d_cOffice = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_cOffice = new byte[4];
            byte[] d_nOffice = new byte[SIZE.NAME + 1]; byte[] l_nOffice = new byte[4];
            byte[] d_cPost = new byte[SIZE.POST_CODE + 1]; byte[] l_cPost = new byte[4];
            byte[] d_nPost = new byte[SIZE.NAME + 1]; byte[] l_nPost = new byte[4];
            byte[] d_cStaff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_cStaff = new byte[4];
            byte[] d_nStaff = new byte[SIZE.NAME + 1]; byte[] l_nStaff = new byte[4];
            byte[] d_workDate = new byte[SIZE.DATEONLY + 1]; byte[] l_workDate = new byte[4];
            byte[] d_cShift = new byte[SIZE.CODE2 + 1]; byte[] l_cShift = new byte[4];
            byte[] d_nShift = new byte[SIZE.NAME + 1]; byte[] l_nShift = new byte[4];
            byte[] d_excepttype = new byte[4];
            byte[] d_excepttm1 = new byte[4];
            byte[] d_excepttm2 = new byte[4];
            byte[] d_excepttime = new byte[4];

            retVal1 = SocketManager.UDBClient.dbFetchRead("wExceptRecord", 16, strQ,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longSize, len,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                        "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                        "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, d_cOffice, d_cOffice.Length, l_cOffice,
                        "C_OfficeName", UDBClient.DefColType.COL_VCHAR, d_nOffice, d_nOffice.Length, l_nOffice,
                        "C_PostCode", UDBClient.DefColType.COL_VCHAR, d_cPost, d_cPost.Length, l_cPost,
                        "C_PostName", UDBClient.DefColType.COL_VCHAR, d_nPost, d_nPost.Length, l_nPost,
                        "C_StaffCode", UDBClient.DefColType.COL_VCHAR, d_cStaff, d_cStaff.Length, l_cStaff,
                        "C_StaffName", UDBClient.DefColType.COL_VCHAR, d_nStaff, d_nStaff.Length, l_nStaff,
                        "C_WorkDate", UDBClient.DefColType.COL_CHAR, d_workDate, d_workDate.Length, l_workDate,
                        "C_ShiftCode", UDBClient.DefColType.COL_CHAR, d_cShift, d_cShift.Length, l_cShift,
                        "C_ShiftName", UDBClient.DefColType.COL_VCHAR, d_nShift, d_nShift.Length, l_nShift,
                        "L_ExceptType", UDBClient.DefColType.COL_LONG, d_excepttype, longSize, len,
                        "L_ExceptTM1", UDBClient.DefColType.COL_LONG, d_excepttm1, longSize, len,
                        "L_ExceptTM2", UDBClient.DefColType.COL_LONG, d_excepttm2, longSize, len,
                        "L_ExceptTime", UDBClient.DefColType.COL_LONG, d_excepttime, longSize, len);
            if (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
            {
                while (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal1 = SocketManager.UDBClient.dbFetchGet();
                    if (retVal1 == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        ExceptRecord er = new ExceptRecord();
                        er.uid = BitConverter.ToInt32(d_uid, 0);
                        er.name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        er.unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        er.dInclude = Common.GetString(d_dInclude, 0, BitConverter.ToInt32(l_dInclude, 0));
                        er.dRetired = Common.GetString(d_dRetired, 0, BitConverter.ToInt32(l_dRetired, 0));
                        er.cOffice = Common.GetString(d_cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                        er.nOffice = Common.GetString(d_nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                        er.cPost = Common.GetString(d_cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                        er.nPost = Common.GetString(d_nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                        er.cStaff = Common.GetString(d_cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                        er.nStaff = Common.GetString(d_nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                        er.workDate = Common.GetString(d_workDate, 0, BitConverter.ToInt32(l_workDate, 0));
                        er.cShift = Common.GetString(d_cShift, 0, BitConverter.ToInt32(l_cShift, 0));
                        er.nShift = Common.GetString(d_nShift, 0, BitConverter.ToInt32(l_nShift, 0));
                        er.excepttype = BitConverter.ToInt32(d_excepttype, 0);
                        er.excepttm1 = BitConverter.ToInt32(d_excepttm1, 0);
                        er.excepttm2 = BitConverter.ToInt32(d_excepttm2, 0);
                        er.excepttime = BitConverter.ToInt32(d_excepttime, 0);


                        retVal2 = udbWork.dbRecordWrite("wExceptRecord", 16,
                                    "L_UID", UDBClient.DefColType.COL_LONG, er.uid, longSize,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, er.name, Common.GetLength(er.name),
                                    "C_Unique", UDBClient.DefColType.COL_VCHAR, er.unique, Common.GetLength(er.unique),
                                    "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, er.cOffice, Common.GetLength(er.cOffice),
                                    "C_OfficeName", UDBClient.DefColType.COL_VCHAR, er.nOffice, Common.GetLength(er.nOffice),
                                    "C_PostCode", UDBClient.DefColType.COL_VCHAR, er.cPost, Common.GetLength(er.cPost),
                                    "C_PostName", UDBClient.DefColType.COL_VCHAR, er.nPost, Common.GetLength(er.nPost),
                                    "C_StaffCode", UDBClient.DefColType.COL_VCHAR, er.cStaff, Common.GetLength(er.cStaff),
                                    "C_StaffName", UDBClient.DefColType.COL_VCHAR, er.nStaff, Common.GetLength(er.nStaff),
                                    "C_WorkDate", UDBClient.DefColType.COL_CHAR, er.workDate, Common.GetLength(er.workDate),
                                    "C_ShiftCode", UDBClient.DefColType.COL_CHAR, er.cShift, Common.GetLength(er.cShift),
                                    "C_ShiftName", UDBClient.DefColType.COL_VCHAR, er.nShift, Common.GetLength(er.nShift),
                                    "L_ExceptType", UDBClient.DefColType.COL_LONG, er.excepttype, longSize,
                                    "L_ExceptTM1", UDBClient.DefColType.COL_LONG, er.excepttm1, longSize,
                                    "L_ExceptTM2", UDBClient.DefColType.COL_LONG, er.excepttm2, longSize,
                                    "L_ExceptTime", UDBClient.DefColType.COL_LONG, er.excepttime, longSize);

                        if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            nCount++;
                            str = string.Format("Progress {0}/{1}", nCount, nTotalCount);
                            lblStatus.Text = str;
                        }
                        else
                        {
                            log.Error(string.Format("[FW:wExceptRecord] Fail to write Except_Record.!!! {0},{1}", er.uid, er.name));
                            bResult = false;
                        }
                    }
                    //else
                    //{
                    //    bResult = false;
                    //}

                }
            }
            else if (retVal1 == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[FR:wExceptRecord] Fail to get Except_Record.!!!");
                bResult = false;
            }

            SocketManager.UDBClient.dbFetchEnd();

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));
            }

            return bResult;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TransWorkResultFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }




    }
}
