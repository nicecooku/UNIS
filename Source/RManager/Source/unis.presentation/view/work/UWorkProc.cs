using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using unis.datamodel;
using unis.socket;
using unis.socket.client;
using unis.common;
using unis.common.work;

namespace unis.presentation.view.work
{
    public class UWorkProc
    {
        private LogManager log = new common.LogManager(LogType.Manager);
        /// <summary>
        /// 특별 근무 지정
        /// </summary>
        List<SpecialShift> m_lstSpecShift = new List<SpecialShift>();
        /// <summary>
        /// // HIWORD:Type, LOWORD:time
        /// </summary>
        List<int> m_lstEvent = new List<int>();
        /// <summary>
        /// 근무 시간 등록 (psd) 기본 근무 시간 및 근태 처리 기준 기본 사항
        /// </summary>
        ShiftData m_shiftData = new ShiftData();
        /// <summary>
        /// 근태 결과값 (wr)
        /// </summary>
        WorkResult m_workResult = new WorkResult();
        /// <summary>
        /// 근무 일정 (pwd)
        /// </summary>
        WorkData m_workData = new WorkData();
        /// <summary>
        /// 집계 결과값 (ws)
        /// </summary>
        WorkSummary m_workSummary = new WorkSummary();
        /// <summary>
        /// 근태 처리할 사원 정보 (pei)
        /// </summary>
        EmployeeInfo m_employeeInfo = new EmployeeInfo();

        /// <summary>
        /// 근태 처리 시작 날짜
        /// </summary>
        string m_strPeriod1;
        /// <summary>
        /// 근태 처리 종료 날짜
        /// </summary>
        string m_strPeriod2;


        // 단일 구간 적용 Shift 전역변수
        int m_sh1tm1, m_sh1tm2; // 제1Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
        int m_sh2tm1, m_sh2tm2; // 제2Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
        int m_sh3tm1, m_sh3tm2; // 제3Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
        int m_sh4tm1, m_sh4tm2; // 제4Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
        int m_sh5tm1, m_sh5tm2; // 제5Shift 출퇴근 시각(단일구간에서는 실제 시작/종료시각)
        int m_sh1time, m_sh2time, m_sh3time, m_sh4time, m_sh5time; // Shift별 실제 근무시간



        /// <summary>
        /// 마지막으로 발생한 에러 메시지
        /// </summary>
        public string LastErrorMessage { get; set; }

        public bool SetProcResultEnv(string period1, string period2)
        {
            m_strPeriod1 = period1;
            m_strPeriod2 = period2;

            // 휴일 자료 생성
            if (!CreateHolidayInfo()) return false;
            // 특별 근무 자료 생성
            if (!CreateSpecialShiftList()) return false;

            return true;
        }

        private bool CreateHolidayInfo()
        {
            // 일단은 여기서 생성하고 향후 다시 처리해보자
            // 휴일은 최대 32개까지만 처리함.(이정도면 충분?)

            foreach (CodeName cn in SystemConfig.HolidayInfo.GetCodeNames())
            {
                if (cn.Code == Global.NONE_DEFINED  /* || cn.ExInfo == null*/) continue;
                HolidayInfo pHI = new HolidayInfo();
                if (!MakeHolidayInfo(pHI, cn.Code)) return false;
                cn.ExInfo = pHI;
            }

            return true;
        }

        private bool MakeHolidayInfo(HolidayInfo pHI, string code)
        {
            bool bResult = true;

            if (pHI == null) pHI = new HolidayInfo();
            pHI.HoliCount = 0;
            string strQ;
            strQ = string.Format("where C_Code = '{0}'", code);

            byte[] d_holiday = new byte[5]; byte[] l_holiday = new byte[4];
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iHoliday", 1, strQ,
                "C_Holiday", UDBClient.DefColType.COL_CHAR, d_holiday, d_holiday.Length, l_holiday);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string holiday = Common.GetString(d_holiday, 0, BitConverter.ToInt32(l_holiday, 0));
                        //memcpy(&pHI.holiday[pHI.holiCount * 4], d_holiday, 4);
                        pHI.Holiday += pHI.HoliCount == 0 ? holiday : string.Format(",{0}", holiday);
                        pHI.HoliCount++;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:iHoliday] Fail to get Holiday Info.!!!");
                    LastErrorMessage = "[FR:iHoliday] Fail to get Holiday Info.!!!";
                    bResult = false;
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
            return bResult;
        }

        private bool CreateSpecialShiftList()
        {
            m_lstSpecShift.Clear(); // 일단 이전꺼 모두 삭제하고

            bool bResult = true;
            string strQ;
            strQ = string.Format("where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", m_strPeriod1, m_strPeriod2);

            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_workdate = new byte[10]; byte[] l_workdate = new byte[4];
            byte[] d_shiftcode = new byte[5]; byte[] l_shiftcode = new byte[4];

            byte retVal = SocketManager.UDBClient.dbFetchRead("wSpecialShift", 3, strQ,
                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                "C_WorkDate", UDBClient.DefColType.COL_CHAR, d_workdate, d_workdate.Length, l_workdate,
                "C_ShiftCode", UDBClient.DefColType.COL_CHAR, d_shiftcode, d_shiftcode.Length, l_shiftcode);
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    SpecialShift pSS = new SpecialShift();

                    pSS.UID = BitConverter.ToInt32(d_uid, 0);
                    pSS.WorkDate = Common.GetString(d_workdate, 0, BitConverter.ToInt32(l_workdate, 0));
                    pSS.ShiftCode = Common.GetString(d_shiftcode, 0, BitConverter.ToInt32(l_shiftcode, 0));
                    m_lstSpecShift.Add(pSS);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error("[FR:wSpecialShift] Fail to get Special Shift Info.!!!");
                LastErrorMessage = "[FR:wSpecialShift] Fail to get Special Shift Info.!!!";
                bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();

            return bResult;
        }

        public bool ProcResultOneEmploye(User user, bool fIgnore)
        {
            bool bResult = true;

            User usr = user;
            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
            m_employeeInfo.uid = user.ID;
            m_employeeInfo.name = user.Name;
            m_employeeInfo.unique = user.Unique;
            m_employeeInfo.dInclude = emp.IncludeDate;
            m_employeeInfo.dRetired = emp.RetiredDate;
            m_employeeInfo.cOffice = emp.Office;
            CodeName cn = SystemConfig.BranchInfo.GetCodeName(emp.Office);
            if (cn == null)
            {
                m_employeeInfo.cOffice = Global.NONE_DEFINED;
                m_employeeInfo.nOffice = "";
            }
            else
            {
                m_employeeInfo.nOffice = cn.Name;
            }
            m_employeeInfo.cPost = emp.Post;
            cn = SystemConfig.DepartmentInfo.GetCodeName(emp.Post);
            if (cn == null)
            {
                m_employeeInfo.cPost = Global.NONE_DEFINED;
                m_employeeInfo.nPost = "";
            }
            else
            {
                m_employeeInfo.nPost = cn.Name;
            }
            m_employeeInfo.cStaff = emp.Staff;
            cn = SystemConfig.StaffInfo.GetCodeName(emp.Staff);
            if (cn == null)
            {
                m_employeeInfo.cStaff = Global.NONE_DEFINED;
                m_employeeInfo.nStaff = "";
            }
            else
            {
                m_employeeInfo.nStaff = cn.Name;
            }
            m_employeeInfo.cWork = emp.Work;
            cn = SystemConfig.WorkTypeInfo.GetCodeName(emp.Work);
            if (cn == null)
            {
                m_employeeInfo.cWork = Global.NONE_DEFINED;
                m_employeeInfo.nWork = "";
            }
            else
            {
                m_employeeInfo.nWork = cn.Name;
            }
            m_employeeInfo.cMoney = emp.Money;

            // 입사일, 퇴사일 조정
            if (m_employeeInfo.dInclude == null || m_employeeInfo.dInclude.Length < 8) m_employeeInfo.dInclude = "20010101";
            if (m_employeeInfo.dRetired == null || m_employeeInfo.dRetired.Length < 8) m_employeeInfo.dRetired = "90090909";

            m_lstEvent.Clear();

            // 해당 사원의 근태 정보 얻기
            CodeName pCN = SystemConfig.WorkTypeInfo.GetCodeName(m_employeeInfo.cWork);
            if (pCN == null) // 해당 근태 없으면 미지정자로 처리
            {
                m_employeeInfo.cWork = Global.NONE_DEFINED;
            }

            if (emp.Work == Global.NONE_DEFINED || string.IsNullOrEmpty(emp.Work.Trim())) // 근태 미지정자 처리
            {
                bResult = ProcessUndefinedWork(m_employeeInfo, fIgnore);
                return bResult;
            }

            // 실제 근태 처리	
            m_workData = (WorkData)pCN.ExInfo;

            // 마지막 퇴근시간 Event List에 삽입
            if (!SetEventLastOutTime(m_employeeInfo.uid, m_strPeriod1)) return false;
            // 처리기간 출입 기록을 모두 Event List에 삽입(기간 하루전 ~ 기간 다음날)
            if (!SetEventEnterRecord(m_employeeInfo.uid)) return false;

            // 기간중 제외기록 모두삭제
            if (!DeleteExceptRecord(m_employeeInfo.uid)) return false;

            // 기준일 날짜계산==>날짜 순환하며 근태 처리 시행
            int step = Common.GetDiffDays(m_workData.BasicDay, m_strPeriod1);
            step = step % m_workData.SpinCount;
            if (step < 0) step += m_workData.SpinCount;
            // 주어진 기간동안 Looping
            m_workResult.workDate = m_strPeriod1;
            while (bResult && string.Compare(m_workResult.workDate, m_strPeriod2) <= 0)
            {
                // 고용기간내만 처리함(잔류 기록 삭제)
                // 사원 등록에서 고용기간 작업후 적용
                //if ((string.Compare(m_workResult.workDate, m_employeeInfo.dInclude) < 0) || (string.Compare(m_workResult.workDate, m_employeeInfo.dRetired) > 0))
                //{
                //    // 잔류 기록 삭제
                //    if (!DeleteNotHiredResult(m_employeeInfo.uid, m_workResult.workDate)) return false;
                //    // 다음날로 이동
                //    m_workResult.workDate = Common.GetDiffDate(m_workResult.workDate, 1);
                //    continue;
                //}
                // 결과값 초기화
                ResetWorkResult();

                // Shift Data 얻기
                SetTodayShiftCode(m_employeeInfo.uid, m_workData, step);
                pCN = SystemConfig.WorkShiftInfo.GetCodeName(m_workResult.cShift);

                if (pCN != null)
                {
                    m_workResult.nShift = pCN.Name;
                    m_shiftData = (ShiftData)pCN.ExInfo;
                    if (m_shiftData != null) //삭제된 근무코드 제외(by kks)
                    {
                        // 출퇴근 시각 계산(외출, 중퇴 처리)
                        if (!CalculateInOutTime()) return false;

                        // 고정 Time Event 삽입(Except, Range)
                        InsertExceptTimeEvent();

                        // Shift 근무시간 계산(중간 제외시간 동시 처리)
                        if (m_shiftData.MultiRange == 0) CalculateSingleRangeShiftTime();
                        else CalculateMultiRangeShiftTime(); // 다중 구간 근무계산(Shift 별로 계산함)

                        // 각 근무시간 계산(ShiftTime.WorkTime)
                        CalculateWorkTime();

                        // 근무시간에 따른 지급금액 계산
                        CalulateWorkMoney(m_employeeInfo);
                    }

                    // 근태 결과 Database에 기록
                    if (!WriteWorkResult(m_employeeInfo, m_workResult, fIgnore)) return false;

                    // 이벤트 다시 정리함.(전날 이벤트 삭제, 날짜당기면서 근태관련 이벤트 삭제)
                    ArrangeTimeEvent();
                }
                // 다음날 이동 ==> 당일 퇴근 전날 퇴근으로 이벤트 삽입
                int prevOutTime = m_workResult.outtime - 1440;
                if (prevOutTime < 0) prevOutTime = 0;
                InsertNextTimeEvent(UWorkDefine.WE_PREVOUT, (ushort)prevOutTime); // 전날 퇴근 삽입
                m_workResult.workDate = Common.GetDiffDate(m_workResult.workDate, 1);
                step++; if (step >= m_workData.SpinCount) step = 0;
            }

            // Free Event
            m_lstEvent.Clear();
            return bResult;
        }

        private bool ProcessUndefinedWork(EmployeeInfo pEI, bool fIgnore)
        {
            bool bResult = true;

            // 기간중 제외기록 모두삭제
            if (!DeleteExceptRecord(pEI.uid)) bResult = false;

            // 결과값 초기화
            ResetWorkResult();
            m_workResult.cShift = Global.NONE_DEFINED2;
            m_workResult.nShift = ""; // 일단 이름 없이 처리 ==> 출력시 "미지정" 표시


            m_workResult.workDate = m_strPeriod1;
            while (Convert.ToInt32(m_workResult.workDate) <= Convert.ToInt32(m_strPeriod2))
            {
                // 고용기간내만 처리함(잔류 기록 삭제)
                // 사원 등록에서 고용기간 작업후 적용
                if ((string.Compare(m_workResult.workDate, pEI.dInclude) < 0) || (string.Compare(m_workResult.workDate, pEI.dRetired) > 0))
                {
                    // 잔류 기록 삭제
                    if (!DeleteNotHiredResult(pEI.uid, m_workResult.workDate)) bResult = false;
                    // 다음날로 이동
                    m_workResult.workDate = Common.GetDiffDate(m_workResult.workDate, 1);
                    continue;
                }

                // 근태 결과 Database에 기록
                if (!WriteWorkResult(pEI, m_workResult, fIgnore)) bResult = false;

                m_workResult.workDate = Common.GetDiffDate(m_workResult.workDate, 1);
            }
            return bResult;
        }



        private void ResetWorkResult()
        {
            // 근무일, Shift는 제외하고 결과값만 초기화
            m_workResult.complete = 1; // 기본으로는 완성으로 시작
            m_workResult.workState = 0; // 일단 무시
            m_workResult.intime = m_workResult.outtime = -1;
            m_workResult.latetime = m_workResult.lacktime = 0;
            m_workResult.wtin[0] = m_workResult.wtout[0] = m_workResult.wtin[1] = m_workResult.wtout[1] = m_workResult.wtin[2] = m_workResult.wtout[2] = m_workResult.wtin[3] = m_workResult.wtout[3] = m_workResult.wtin[4] = m_workResult.wtout[4] = m_workResult.wtin[5] = m_workResult.wtout[5] = -1;
            m_workResult.wtlate[0] = m_workResult.wtlack[0] = m_workResult.wtlate[1] = m_workResult.wtlack[1] = m_workResult.wtlate[2] = m_workResult.wtlack[2] = m_workResult.wtlate[3] = m_workResult.wtlack[3] = m_workResult.wtlate[4] = m_workResult.wtlack[4] = m_workResult.wtlate[5] = m_workResult.wtlack[5] = 0;
            m_workResult.wttime[0] = m_workResult.wttime[1] = m_workResult.wttime[2] = m_workResult.wttime[3] = m_workResult.wttime[4] = m_workResult.wttime[5] = 0;
            //#if	0	//Neis
            //    wr.wt1Deducttime = wr.wt2Deducttime = wr.wt3Deducttime = wr.wt4Deducttime = wr.wt5Deducttime = wr.wt6Deducttime = 0;
            //#endif            
            m_workResult.paymoney = 0;
            m_workResult.fmodify = 0; // 미수정
            m_workResult.remark = "";
            // 공용 변수 초기화
            m_sh1tm1 = m_sh1tm2 = m_sh2tm1 = m_sh2tm2 = m_sh3tm1 = m_sh3tm2 = m_sh4tm1 = m_sh4tm2 = m_sh5tm1 = m_sh5tm2 = -1; // 초기화
            m_sh1time = m_sh2time = m_sh3time = m_sh4time = m_sh5time = 0; // Shift별 근무시간 초기화

        }

        private bool DeleteNotHiredResult(int uid, string wdate)
        {
            bool bResult = true;

            string strQ = string.Format("where L_UID = {0} and C_WorkDate = '{1}'", uid, wdate);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("wWorkResult", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                LastErrorMessage = "[D:wWorkResult] Fail to Delete Not_Hired_Record.!!!";
                log.Error(LastErrorMessage);
                bResult = false;
            }
            return bResult;
        }

        private bool DeleteExceptRecord(int uid)
        {
            bool bResult = true;

            string strQ = string.Format("where L_UID = {0} and C_WorkDate >= '{1}' and C_WorkDate <= '{2}'", uid, m_strPeriod1, m_strPeriod2);
            byte retVal = SocketManager.UDBClient.dbRecordDelete("wExceptRecord", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                LastErrorMessage = "[D:wExceptRecord] Fail to Delete Except_Record.!!!";
                log.Error(LastErrorMessage);
                bResult = false;
            }
            return bResult;
        }

        private bool WriteWorkResult(EmployeeInfo pei, WorkResult wr, bool fIgnore)
        {
            bool bResult = true;

            byte[] d_modify = new byte[4];
            byte[] d_intime = new byte[4];
            byte[] d_outtime = new byte[4];
            byte[] l_modify = new byte[4];
            byte[] l_intime = new byte[4];
            byte[] l_outtime = new byte[4];
            int longLen = 4;

            string strQ = "";
            strQ = string.Format("where L_UID = {0} and C_WorkDate = '{1}'", pei.uid, wr.workDate);
            byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkResult", 3, strQ,
                            "L_Modify", UDBClient.DefColType.COL_LONG, d_modify, longLen, l_modify,
                            "L_InTime", UDBClient.DefColType.COL_LONG, d_intime, longLen, l_intime,
                            "L_OutTime", UDBClient.DefColType.COL_LONG, d_outtime, longLen, l_outtime);

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) // Error 처리
            {
                LastErrorMessage = "[R:wWorkResult] Fail to read Modify_Flag.!!!";
                log.Error(LastErrorMessage);
                bResult = false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // 기존 결과 없음 ==> 무조건 삽입
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("wWorkResult", 52,
                                "L_UID", UDBClient.DefColType.COL_LONG, pei.uid, longLen,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, pei.name, Common.GetLength(pei.name),
                                "C_Unique", UDBClient.DefColType.COL_VCHAR, pei.unique, Common.GetLength(pei.unique),
                                "C_OfficeCode", UDBClient.DefColType.COL_CHAR, pei.cOffice, Common.GetLength(pei.cOffice),
                                "C_OfficeName", UDBClient.DefColType.COL_VCHAR, pei.nOffice, Common.GetLength(pei.nOffice),
                                "C_PostCode", UDBClient.DefColType.COL_CHAR, pei.cPost, Common.GetLength(pei.cPost),
                                "C_PostName", UDBClient.DefColType.COL_VCHAR, pei.nPost, Common.GetLength(pei.nPost),
                                "C_StaffCode", UDBClient.DefColType.COL_CHAR, pei.cStaff, Common.GetLength(pei.cStaff),
                                "C_StaffName", UDBClient.DefColType.COL_VCHAR, pei.nStaff, Common.GetLength(pei.nStaff),
                                "C_WorkDate", UDBClient.DefColType.COL_CHAR, wr.workDate, Common.GetLength(wr.workDate),
                                "C_ShiftCode", UDBClient.DefColType.COL_CHAR, wr.cShift, Common.GetLength(wr.cShift),
                                "C_ShiftName", UDBClient.DefColType.COL_VCHAR, wr.nShift, Common.GetLength(wr.nShift),
                                "L_MultiRange", UDBClient.DefColType.COL_LONG, wr.multiRange, longLen,
                                "L_Complete", UDBClient.DefColType.COL_LONG, wr.complete, longLen,
                                "L_WorkState", UDBClient.DefColType.COL_LONG, wr.workState, longLen,
                                "L_InTime", UDBClient.DefColType.COL_LONG, wr.intime, longLen,
                                "L_OutTime", UDBClient.DefColType.COL_LONG, wr.outtime, longLen,
                                "L_LateTime", UDBClient.DefColType.COL_LONG, wr.latetime, longLen,
                                "L_LackTime", UDBClient.DefColType.COL_LONG, wr.lacktime, longLen,
                                "L_WT1In", UDBClient.DefColType.COL_LONG, wr.wtin[0], longLen,
                                "L_WT1Out", UDBClient.DefColType.COL_LONG, wr.wtout[0], longLen,
                                "L_WT1Late", UDBClient.DefColType.COL_LONG, wr.wtlate[0], longLen,
                                "L_WT1Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[0], longLen,
                                "L_WT1Time", UDBClient.DefColType.COL_LONG, wr.wttime[0], longLen,
                                "L_WT2In", UDBClient.DefColType.COL_LONG, wr.wtin[1], longLen,
                                "L_WT2Out", UDBClient.DefColType.COL_LONG, wr.wtout[1], longLen,
                                "L_WT2Late", UDBClient.DefColType.COL_LONG, wr.wtlate[1], longLen,
                                "L_WT2Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[1], longLen,
                                "L_WT2Time", UDBClient.DefColType.COL_LONG, wr.wttime[1], longLen,
                                "L_WT3In", UDBClient.DefColType.COL_LONG, wr.wtin[2], longLen,
                                "L_WT3Out", UDBClient.DefColType.COL_LONG, wr.wtout[2], longLen,
                                "L_WT3Late", UDBClient.DefColType.COL_LONG, wr.wtlate[2], longLen,
                                "L_WT3Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[2], longLen,
                                "L_WT3Time", UDBClient.DefColType.COL_LONG, wr.wttime[2], longLen,
                                "L_WT4In", UDBClient.DefColType.COL_LONG, wr.wtin[3], longLen,
                                "L_WT4Out", UDBClient.DefColType.COL_LONG, wr.wtout[3], longLen,
                                "L_WT4Late", UDBClient.DefColType.COL_LONG, wr.wtlate[3], longLen,
                                "L_WT4Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[3], longLen,
                                "L_WT4Time", UDBClient.DefColType.COL_LONG, wr.wttime[3], longLen,
                                "L_WT5In", UDBClient.DefColType.COL_LONG, wr.wtin[4], longLen,
                                "L_WT5Out", UDBClient.DefColType.COL_LONG, wr.wtout[4], longLen,
                                "L_WT5Late", UDBClient.DefColType.COL_LONG, wr.wtlate[4], longLen,
                                "L_WT5Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[4], longLen,
                                "L_WT5Time", UDBClient.DefColType.COL_LONG, wr.wttime[4], longLen,
                                "L_WT6In", UDBClient.DefColType.COL_LONG, wr.wtin[5], longLen,
                                "L_WT6Out", UDBClient.DefColType.COL_LONG, wr.wtout[5], longLen,
                                "L_WT6Late", UDBClient.DefColType.COL_LONG, wr.wtlate[5], longLen,
                                "L_WT6Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[5], longLen,
                                "L_WT6Time", UDBClient.DefColType.COL_LONG, wr.wttime[5], longLen,
                                "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, wr.paymoney, 8,
                                "L_Modify", UDBClient.DefColType.COL_LONG, wr.fmodify, longLen,
                                "C_Remark", UDBClient.DefColType.COL_VCHAR, wr.remark, Common.GetLength(wr.remark)
                                );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    LastErrorMessage = "[W:wWorkResult] Fail to write Work Result.!!!";
                    log.Error(LastErrorMessage);
                    bResult = false;
                }
            }
            else // 데이타 있음 fIgore에 따라 처리
            {
                if (fIgnore || BitConverter.ToInt32(d_modify, 0) == 0)// 근태결과 업데이트
                {
                    retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkResult", 50, strQ,
                                    "C_Name", UDBClient.DefColType.COL_VCHAR, pei.name, Common.GetLength(pei.name),
                                    "C_Unique", UDBClient.DefColType.COL_VCHAR, pei.unique, Common.GetLength(pei.unique),
                                    "C_OfficeCode", UDBClient.DefColType.COL_CHAR, pei.cOffice, Common.GetLength(pei.cOffice),
                                    "C_OfficeName", UDBClient.DefColType.COL_VCHAR, pei.nOffice, Common.GetLength(pei.nOffice),
                                    "C_PostCode", UDBClient.DefColType.COL_CHAR, pei.cPost, Common.GetLength(pei.cPost),
                                    "C_PostName", UDBClient.DefColType.COL_VCHAR, pei.nPost, Common.GetLength(pei.nPost),
                                    "C_StaffCode", UDBClient.DefColType.COL_CHAR, pei.cStaff, Common.GetLength(pei.cStaff),
                                    "C_StaffName", UDBClient.DefColType.COL_VCHAR, pei.nStaff, Common.GetLength(pei.nStaff),
                                    "C_ShiftCode", UDBClient.DefColType.COL_CHAR, wr.cShift, Common.GetLength(wr.cShift),
                                    "C_ShiftName", UDBClient.DefColType.COL_VCHAR, wr.nShift, Common.GetLength(wr.nShift),
                                    "L_MultiRange", UDBClient.DefColType.COL_LONG, wr.multiRange, longLen,
                                    "L_Complete", UDBClient.DefColType.COL_LONG, wr.complete, longLen,
                                    "L_WorkState", UDBClient.DefColType.COL_LONG, wr.workState, longLen,
                                    "L_InTime", UDBClient.DefColType.COL_LONG, wr.intime, longLen,
                                    "L_OutTime", UDBClient.DefColType.COL_LONG, wr.outtime, longLen,
                                    "L_LateTime", UDBClient.DefColType.COL_LONG, wr.latetime, longLen,
                                    "L_LackTime", UDBClient.DefColType.COL_LONG, wr.lacktime, longLen,
                                    "L_WT1In", UDBClient.DefColType.COL_LONG, wr.wtin[0], longLen,
                                    "L_WT1Out", UDBClient.DefColType.COL_LONG, wr.wtout[0], longLen,
                                    "L_WT1Late", UDBClient.DefColType.COL_LONG, wr.wtlate[0], longLen,
                                    "L_WT1Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[0], longLen,
                                    "L_WT1Time", UDBClient.DefColType.COL_LONG, wr.wttime[0], longLen,
                                    "L_WT2In", UDBClient.DefColType.COL_LONG, wr.wtin[1], longLen,
                                    "L_WT2Out", UDBClient.DefColType.COL_LONG, wr.wtout[1], longLen,
                                    "L_WT2Late", UDBClient.DefColType.COL_LONG, wr.wtlate[1], longLen,
                                    "L_WT2Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[1], longLen,
                                    "L_WT2Time", UDBClient.DefColType.COL_LONG, wr.wttime[1], longLen,
                                    "L_WT3In", UDBClient.DefColType.COL_LONG, wr.wtin[2], longLen,
                                    "L_WT3Out", UDBClient.DefColType.COL_LONG, wr.wtout[2], longLen,
                                    "L_WT3Late", UDBClient.DefColType.COL_LONG, wr.wtlate[2], longLen,
                                    "L_WT3Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[2], longLen,
                                    "L_WT3Time", UDBClient.DefColType.COL_LONG, wr.wttime[2], longLen,
                                    "L_WT4In", UDBClient.DefColType.COL_LONG, wr.wtin[3], longLen,
                                    "L_WT4Out", UDBClient.DefColType.COL_LONG, wr.wtout[3], longLen,
                                    "L_WT4Late", UDBClient.DefColType.COL_LONG, wr.wtlate[3], longLen,
                                    "L_WT4Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[3], longLen,
                                    "L_WT4Time", UDBClient.DefColType.COL_LONG, wr.wttime[3], longLen,
                                    "L_WT5In", UDBClient.DefColType.COL_LONG, wr.wtin[4], longLen,
                                    "L_WT5Out", UDBClient.DefColType.COL_LONG, wr.wtout[4], longLen,
                                    "L_WT5Late", UDBClient.DefColType.COL_LONG, wr.wtlate[4], longLen,
                                    "L_WT5Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[4], longLen,
                                    "L_WT5Time", UDBClient.DefColType.COL_LONG, wr.wttime[4], longLen,
                                    "L_WT6In", UDBClient.DefColType.COL_LONG, wr.wtin[5], longLen,
                                    "L_WT6Out", UDBClient.DefColType.COL_LONG, wr.wtout[5], longLen,
                                    "L_WT6Late", UDBClient.DefColType.COL_LONG, wr.wtlate[5], longLen,
                                    "L_WT6Lack", UDBClient.DefColType.COL_LONG, wr.wtlack[5], longLen,
                                    "L_WT6Time", UDBClient.DefColType.COL_LONG, wr.wttime[5], longLen,
                                    "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, wr.paymoney, 8,
                                    "L_Modify", UDBClient.DefColType.COL_LONG, wr.fmodify, longLen,
                                    "C_Remark", UDBClient.DefColType.COL_VCHAR, wr.remark, Common.GetLength(wr.remark)
                                    );

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        LastErrorMessage = "[U:wWorkResult] Fail to update Work_Result.!!!";
                        log.Error(LastErrorMessage);
                        bResult = false;
                    }
                }
                else // 기존자료 유지 ==> 읽어들인 출퇴근 시간으로 수정
                {
                    wr.intime = BitConverter.ToInt32(d_intime, 0);
                    wr.outtime = BitConverter.ToInt32(d_outtime, 0);
                }
            }
            return bResult;
        }


        private bool SetEventLastOutTime(int uid, string sPeriod1)
        {
            bool bResult = true;
            // 전날 퇴근시간 얻기 ==> 당일 기준으로 변경
            string sDate = Common.GetDiffDate(sPeriod1, -1);
            string strQ;
            strQ = string.Format("where L_UID = {0} and C_WorkDate = '{1}'", uid, sDate);
            byte[] d_prevOutTime = new byte[4];
            byte[] len = new byte[4];
            byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkResult", 1, strQ,
                            "L_OutTime", UDBClient.DefColType.COL_LONG, d_prevOutTime, d_prevOutTime.Length, len);
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                LastErrorMessage = "[R:wWorkResult] Fail to Get Prev_Out_Time.!!!";
                log.Error(LastErrorMessage);
                bResult = false;
            }

            if (bResult)
            {
                int prevOutTime = BitConverter.ToInt32(d_prevOutTime, 0);
                if (prevOutTime > 1440) prevOutTime -= 1440; // 전날 기준을 오늘기준으로
                else prevOutTime = 0; // 전전날 퇴근 ==> 전날 00:00에 퇴근 추정삽입
                // 이벤트 리스트 헤드에 삽입
                m_lstEvent.Add(Common.MAKELONG((ushort)prevOutTime, UWorkDefine.WE_PREVOUT));
            }
            return bResult;
        }

        private bool SetEventEnterRecord(int uid)
        {
            bool bResult = true;
            string str;
            string prevDate;

            byte[] d_date = new byte[10]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[10]; byte[] l_time = new byte[4];
            byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];

            int tm;

            ushort etype = 0;

            string strQ;
            // 해당사원의 최종 퇴근후부터 마지막 다음날까지의 기록 삽입(단, 인증성공 및 근태용 단말기의 기록만)
            prevDate = Common.GetDiffDate(m_strPeriod1, -1);
            tm = Common.LOWORD(m_lstEvent[0]);
            WorkUtil wUtil = new WorkUtil();
            string strTime = wUtil.ConvDHHMMfromMinute(tm);
            string strDate = "";
            if (strTime.ToCharArray()[0] == '-') // 전날
            {
                strDate = prevDate;
            }
            else // 당일
            {
                strDate = m_strPeriod1;
            }
            strQ = string.Format("where a.L_UID = {0} and a.L_Result = 0 and ((a.C_Date = '{1}' and a.C_Time > '{2}{3}59') or (a.C_Date > '{4}')) and a.C_Date <= '{5}' and a.L_TID = b.L_Id and b.L_FnWork = 1 ORDER BY C_Date, C_Time",
                uid, strDate, strTime.Substring(1, 2), strTime.Substring(4, 2), strDate, Common.GetDiffDate(m_strPeriod2, 1));


            byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter a, tTerminal b", 3, strQ,
                "a.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                "a.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                "a.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode);

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int mode = BitConverter.ToInt32(d_mode, 0);
                    if (mode == 1)
                    {
                        etype = UWorkDefine.WE_ENTER1; // 출근
                    }
                    else if (mode == 2) etype = UWorkDefine.WE_ENTER2; // 퇴근
                    else if (mode == 4) etype = UWorkDefine.WE_ENTER4; // 외근
                    else if (mode == 5) etype = UWorkDefine.WE_ENTER5; // 귀사
                    else etype = UWorkDefine.WE_ENTER3; // 일반

                    // 시간계산
                    strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                    //if(strDate =="20160922" )
                    //{

                    //}
                    //if (strDate == "20160923")
                    //{

                    //}
                    int diffdays = Common.GetDiffDays(prevDate, strDate);
                    str = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                    tm = (Convert.ToInt32(str.Remove(2)) * 60) + Convert.ToInt32(str.Substring(2, 2)) + (diffdays * 1440);
                    int nMakeLong = Common.MAKELONG((ushort)tm, etype);
                    int nh = Common.HIWORD(nMakeLong);
                    int nl = Common.LOWORD(nMakeLong);

                    //ushort snh = (ushort)Common.HIWORD(nMakeLong);
                    //ushort snl = (ushort)Common.LOWORD(nMakeLong);

                    //if (nl < 1440)
                    //{

                    //}
                    //if (snl < 1440)
                    //{

                    //}

                    m_lstEvent.Add(Common.MAKELONG((ushort)tm, etype));
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                LastErrorMessage = "[FR:tEnter] Fail to get Enter Record.!!!";
                log.Error(LastErrorMessage);
                bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();


            //hwang: 20151207 => 근태정보 수정시 반영되도록 처리
            byte[] d_AccessTime = new byte[4]; byte[] l_AccessTime = new byte[4];

            strQ = string.Format("where C_WorkDate between '{0}' and '{1}' and L_UID = {2}", m_strPeriod1, m_strPeriod2, m_employeeInfo.uid);
            retVal = SocketManager.UDBClient.dbFetchRead("wTempWorkResult", 3, strQ,
                "C_WorkDate", UDBClient.DefColType.COL_VCHAR, d_date, d_date.Length, l_date,
                "L_AccessTime", UDBClient.DefColType.COL_LONG, d_AccessTime, d_AccessTime.Length, l_AccessTime,
                "L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode);

            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int mode = BitConverter.ToInt32(d_mode, 0);
                    
                    if (mode == 1) etype = UWorkDefine.WE_ENTER1; // 출근
                    else if (mode == 2) etype = UWorkDefine.WE_ENTER2; // 퇴근
                    else if (mode == 4) etype = UWorkDefine.WE_ENTER4; // 외근
                    else if (mode == 5) etype = UWorkDefine.WE_ENTER5; // 귀사
                    else etype = UWorkDefine.WE_ENTER3; // 일반

                    //시간계산
                    int diffdays = Common.GetDiffDays(prevDate, Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0)));
                    tm = BitConverter.ToInt32(d_AccessTime, 0) + ((diffdays - 1) * 1440);
                    if (etype == UWorkDefine.WE_ENTER1) InsertPrevTimeEvent(etype, (ushort)tm); // 출근만 이전으로 넣고
                    else InsertNextTimeEvent(etype, (ushort)tm); // 나머지는 모두 이후로 넣음
                }
            }
            SocketManager.UDBClient.dbFetchEnd();
            //~hwang


            return bResult;
        }

        private void SetTodayShiftCode(int uid, WorkData pwd, int step)
        {
            m_workResult.cShift = "";
            // 특별 근무 코드 체크
            SpecialShift pSS = FindSpecialShift(uid, m_workResult.workDate);
            if (pSS != null)
            {
                m_workResult.cShift = pSS.ShiftCode;
                return;
            }

            // 공휴일 체크
            if (pwd.HoliCode != Global.NONE_DEFINED)
            {
                CodeName pCN = SystemConfig.HolidayInfo.GetCodeName(pwd.HoliCode);
                if (pCN != null)
                {
                    HolidayInfo pHI = (HolidayInfo)pCN.ExInfo;
                    if (pHI != null)
                    {
                        string[] strArrHoliCount = pHI.Holiday.Split(',');
                        for (int i = 0; i < pHI.HoliCount; i++)
                        {
                            if (strArrHoliCount[i] == m_workResult.workDate.Remove(0, 4))
                            {
                                m_workResult.cShift = pwd.HoliShift;
                                return;
                            }
                        }
                    }
                }
            }

            // 근태 근무 체크
            if (pwd != null)
            {
                if (pwd.ShiftCode.Length >= 2 * step + 2)
                {//wr.cShift = pwd.ShiftCode.Remove(0, 2 * step).Remove(2);
                    m_workResult.cShift = pwd.ShiftCode.Substring(2 * step, 2);
                }
                return;
            }

            // 미지정 설정
            m_workResult.cShift = Global.NONE_DEFINED2;
            return;
        }

        private SpecialShift FindSpecialShift(long uid, string wdate)
        {
            foreach (SpecialShift pSS in m_lstSpecShift)
            {
                if (uid == pSS.UID && wdate == pSS.WorkDate)
                    return pSS;
            }
            return null;
        }

        // 출퇴근 시각 계산
        private bool CalculateInOutTime()
        {
            bool bResult = true;
            // 출퇴근 범위 이벤트에 입력

            InsertPrevTimeEvent(UWorkDefine.WE_RANGETIME1, (ushort)m_shiftData.RangeTime1);
            InsertNextTimeEvent(UWorkDefine.WE_RANGETIME2, (ushort)m_shiftData.RangeTime2);

            //int eVal;
            ushort eType, eTime;


            bool bEnterFlag = false;
            int prevout = 0;	// 전날 퇴근(0:전날퇴근전, 1:전날퇴근후==>이후 기록만 유효함)
            int frange = 0;	// 처리 구간 내외(0:구간외:기록무시, 1:구간내:기록유효)
            int exitin = -1, moutin = -1; // 외출, 중퇴 계산위한 시작시간(-1:계산중아님, 그외:계산시작시각==>제외구간 진행되고 있음)

            int[] eventArr = (int[])m_lstEvent.ToArray().Clone();
            for (int nEvent = 0; nEvent < eventArr.Length; nEvent++)
            //for (int nEvent = 0; nEvent < m_lstEvent.Count; nEvent++)            
            //foreach (int item in m_lstEvent)
            {
                //int item = m_lstEvent[nEvent];
                int item = eventArr[nEvent];

                eType = (ushort)Common.HIWORD(item);
                eTime = (ushort)Common.LOWORD(item);


                switch (eType)
                {
                    case UWorkDefine.WE_PREVOUT:
                        prevout = 1; // 전날 퇴근 확인 ==> 인자부터 오늘 근태 조진다.
                        break;
                    case UWorkDefine.WE_RANGETIME1: // 메인 출퇴근 시간대 시작
                        frange = 1;
                        break;
                    case UWorkDefine.WE_RANGETIME2: // 메인 출퇴근 시간대 종료
                        frange = 0;
                        // 진행중인 외출/중퇴 종결처리
                        if (exitin != -1)
                        {
                            if (!WriteExceptRecord(0, exitin, eTime)) bResult = false;
                            InsertNextTimeEvent(UWorkDefine.WE_EXCEPT_EXIT_TM2, eTime); // 기록 제외(외출) 구간 종료 Time Event 삽입
                            exitin = -1;
                        }
                        if (moutin != -1)
                        {
                            if (!WriteExceptRecord(1, moutin, eTime)) bResult = false;
                            InsertNextTimeEvent(UWorkDefine.WE_EXCEPT_MOUT_TM2, eTime); // 기록 제외(중퇴) 구간 종료 Time Event 삽입
                            moutin = -1;
                        }
                        break;
                    // 각 출입기록 처리(출퇴근 시간대 내에서만 처리, 아님 결근)
                    case UWorkDefine.WE_ENTER1: // 출근
                    case UWorkDefine.WE_ENTER2: // 퇴근
                    case UWorkDefine.WE_ENTER3: // 일반
                    case UWorkDefine.WE_ENTER4: // 외근
                    case UWorkDefine.WE_ENTER5: // 귀사
                        if (prevout == 0 || frange != 1) break; // 전날 퇴근이후 구간범위 내에서만 기록 유효함
                        bEnterFlag = true; // 출퇴근 시간대에 뭔가 들어왔음
                        if (m_shiftData.InOutMode == 0) // 모든 모드 호환사용
                        {
                            if (m_workResult.intime == -1) m_workResult.intime = eTime; // 처음 한번만 출근
                            m_workResult.outtime = eTime; // 퇴근은 계속 누적
                        }
                        else // 출퇴근 출입모드만 출퇴근 인정 (매우 타이트 하게 처리)
                        {
                            if (eType == UWorkDefine.WE_ENTER1) // 출근
                            {
                                if (m_workResult.intime == -1)
                                {
                                    m_workResult.intime = eTime; // 처음 한번만 출근						

                                }
                            }
                            if (eType == UWorkDefine.WE_ENTER2) // 퇴근
                            {
                                m_workResult.outtime = eTime; // 퇴근은 계속 누적
                            }
                        }
                        // 기록 제외 구간 처리
                        if (m_shiftData.ExceptExit == 1) // 외출 제외 처리 함
                        {
                            if (exitin != -1) // 외출중 ==> 복귀처리
                            {
                                if (m_shiftData.ExceptRtnMode == 0) // 모드혼용 ==> 무조건 복귀 처리
                                {
                                    if (!WriteExceptRecord(0, exitin, eTime)) bResult = false;
                                    InsertNextTimeEvent(UWorkDefine.WE_EXCEPT_EXIT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
                                    exitin = -1;
                                }
                                else // 모드구분 ==> 복귀 모드에서만 취급
                                {
                                    if (eType == UWorkDefine.WE_ENTER5)
                                    {
                                        if (!WriteExceptRecord(0, exitin, eTime)) bResult = false;
                                        InsertNextTimeEvent(UWorkDefine.WE_EXCEPT_EXIT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
                                        exitin = -1;
                                    }
                                }
                            }
                            // 내부중이면서 외출기록 ==> 외출 구간 시작
                            if (exitin == -1 && eType == UWorkDefine.WE_ENTER4)
                            {
                                InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT_EXIT_TM1, eTime); // 기록 제외 구간 시작 Time Event 삽입(제외 시작은 앞쪽)
                                exitin = eTime;
                            }
                        }
                        if (m_shiftData.ExceptOut == 1) // 중간퇴근 제외 처리
                        {
                            if (moutin != -1) // 중간퇴근 중 ==> 재출근 처리
                            {
                                if (m_shiftData.ExceptInMode == 0) // 모드혼용 ==> 무조건 재출근 처리
                                {
                                    if (!WriteExceptRecord(1, moutin, eTime)) bResult = false;
                                    InsertNextTimeEvent(UWorkDefine.WE_EXCEPT_MOUT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
                                    moutin = -1;
                                }
                                else // 모드구분 ==> 출근 모드에서만 취급
                                {
                                    if (eType == UWorkDefine.WE_ENTER1)
                                    {
                                        if (!WriteExceptRecord(1, moutin, eTime)) bResult = false;
                                        InsertNextTimeEvent(UWorkDefine.WE_EXCEPT_MOUT_TM2, eTime); // 기록 제외 구간 종료 Time Event 삽입
                                        moutin = -1;
                                    }
                                }
                            }
                            // 현재 내부에 있고 퇴근 기록 ==> 중간퇴근 처리
                            if (moutin == -1 && eType == UWorkDefine.WE_ENTER2)
                            {
                                InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT_MOUT_TM1, eTime); // 기록 제외 구간 시작 Time Event 삽입(제외 시작은 앞쪽)
                                moutin = eTime;
                            }
                        }
                        break;
                }

            }

            // 출입흔적있으면 출퇴근 자동 처리 시행(결근시는 제외)
            if (bEnterFlag && m_shiftData.AutoInTime != -1)
            {
                if (m_workResult.intime == -1 || m_workResult.intime > m_shiftData.AutoInTime) m_workResult.intime = m_shiftData.AutoInTime;
            }
            if (bEnterFlag && m_shiftData.AutoOutTime != -1)
            {
                if (m_workResult.outtime == -1 || m_workResult.outtime < m_shiftData.AutoOutTime) m_workResult.outtime = m_shiftData.AutoOutTime;
            }

            // 출퇴근 시간 계산
            if (m_workResult.intime != -1 && m_workResult.outtime != -1) // 정상 출,퇴근
            {
                if (m_workResult.outtime > m_workResult.intime)
                {
                    m_workResult.complete = 1; // 완성
                    m_workResult.workState = 1; // 정상근무
                }
                else
                {
                    m_workResult.complete = 0; // 미완성
                    m_workResult.workState = 0; // 무시
                }
                // 지각 & 조퇴 처리
                if (m_shiftData.LateTime > -1 && m_workResult.intime > m_shiftData.LateTime) // 지각 처리
                {
                    m_workResult.latetime = m_workResult.intime - m_shiftData.LateTime;

                    // 고정 제외 시간 빼기                  
                    int nFixExcTime = 0;
                    if (m_shiftData.Except1TM1 != -1 && m_shiftData.Except1TM2 != -1)
                        nFixExcTime = GetFixedExclusionTime_LateTime(m_shiftData.Except1TM1, m_shiftData.Except1TM2);
                    if (m_shiftData.Except2TM1 != -1 && m_shiftData.Except2TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LateTime(m_shiftData.Except2TM1, m_shiftData.Except2TM2);
                    if (m_shiftData.Except3TM1 != -1 && m_shiftData.Except3TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LateTime(m_shiftData.Except3TM1, m_shiftData.Except3TM2);
                    if (m_shiftData.Except4TM1 != -1 && m_shiftData.Except4TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LateTime(m_shiftData.Except4TM1, m_shiftData.Except4TM2);
                    if (m_shiftData.Except5TM1 != -1 && m_shiftData.Except5TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LateTime(m_shiftData.Except5TM1, m_shiftData.Except5TM2);

                    m_workResult.latetime -= nFixExcTime;
                }
                if (m_shiftData.LackTime > -1 && m_workResult.outtime < m_shiftData.LackTime) // 조퇴 처리
                {
                    m_workResult.lacktime = m_shiftData.LackTime - m_workResult.outtime;

                    // 고정 제외 시간 빼기
                    int nFixExcTime = 0;
                    if (m_shiftData.Except1TM1 != -1 && m_shiftData.Except1TM2 != -1)
                        nFixExcTime = GetFixedExclusionTime_LackTime(m_shiftData.Except1TM1, m_shiftData.Except1TM2);
                    if (m_shiftData.Except2TM1 != -1 && m_shiftData.Except2TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LackTime(m_shiftData.Except2TM1, m_shiftData.Except2TM2);
                    if (m_shiftData.Except3TM1 != -1 && m_shiftData.Except3TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LackTime(m_shiftData.Except3TM1, m_shiftData.Except3TM2);
                    if (m_shiftData.Except4TM1 != -1 && m_shiftData.Except4TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LackTime(m_shiftData.Except4TM1, m_shiftData.Except4TM2);
                    if (m_shiftData.Except5TM1 != -1 && m_shiftData.Except5TM2 != -1)
                        nFixExcTime += GetFixedExclusionTime_LackTime(m_shiftData.Except5TM1, m_shiftData.Except5TM2);

                    m_workResult.lacktime -= nFixExcTime;
                }
            }
            else if (m_workResult.intime == -1 && m_workResult.outtime == -1) // 결근(출,퇴근 부재)
            {
                m_workResult.complete = 1; // 완성
                if (m_shiftData.IgnoreAbsent == 0) m_workResult.workState = 2; // 결근처리
                else m_workResult.workState = 0; //결근 무시
            }
            else //하나라도 -1이면 비정상 처리
            {
                m_workResult.complete = 0; // 미완성
                m_workResult.workState = 0; // 무시
            }

            // 출퇴근 시각 이벤트 삽입
            if (m_workResult.intime != -1) InsertPrevTimeEvent(UWorkDefine.WE_WORKIN, (ushort)m_workResult.intime); // 제일앞에 삽입
            if (m_workResult.outtime != -1) InsertNextTimeEvent(UWorkDefine.WE_WORKOUT, (ushort)m_workResult.outtime); // 제일뒤에 삽입

            return true;
        }

        /// <summary>
        /// 지각 시간에서 고정 시간 계산
        /// sdfsadff
        /// </summary>
        /// <param name="time1">시작 시간</param>
        /// <param name="time2">종료 시간</param>
        /// <returns></returns>
        private int GetFixedExclusionTime_LateTime(int time1, int time2)
        {
            /*     1.|-------|                    3.|-------|
             *  --------ㅜ------------------------------ㅜ--------------
             *          |정시출근 시간                   |  출근                           
             *  --------ㅗ------------------------------ㅗ--------------
             *                     2.|-------|  
             * */

            if (m_shiftData.LateTime > time1 && m_shiftData.LateTime < time2 && m_workResult.intime > time2)
                return time2 - m_shiftData.LateTime;
            else if (m_shiftData.LateTime < time1 && m_workResult.intime > time1 && m_workResult.intime > time2)
                return time2 - time1;
            else if (m_shiftData.LateTime < time1 && m_workResult.intime > time1 && m_workResult.intime < time2)
                return m_workResult.intime - time1;

            return 0;
        }

        /// <summary>
        /// 조퇴 시간에서 고정 시간 계산
        /// </summary>
        /// <param name="time1">시작 시간</param>
        /// <param name="time2">종료 시간</param>
        /// <returns></returns>
        private int GetFixedExclusionTime_LackTime(int time1, int time2)
        {
            /*             1.|-------|                3.|-------|
             *  -------------------------------------------ㅜ--------------
             *  |  근무 구간    |퇴근                       |정시퇴근 시간 
             *  -------------------------------------------ㅗ--------------
             *                           2.|--------|  
             * */

            if (m_workResult.outtime > time1 && m_workResult.outtime < time2 && m_shiftData.LackTime > time2)
            {
                return time2 - m_workResult.outtime;
            }
            else if (m_workResult.outtime < time1 && m_workResult.outtime < time2 && m_shiftData.LackTime > time2)
            {
                return time2 - time1;
                //return m_workResult.lacktime -= nTime;
            }
            else if (m_workResult.outtime < time1 && m_workResult.outtime < time2 && m_shiftData.LackTime > time1 && m_shiftData.LackTime < time2)
            {
                return m_shiftData.LackTime - time1;
                //return m_workResult.lacktime -= nTime;
            }

            return 0;
        }

        // 동일한 시간들중엔 맨앞에 넣음.
        private void InsertPrevTimeEvent(ushort eType, ushort eTime)
        {
            int tm;

            int nCount = m_lstEvent.Count;
            for (int i = 0; i < nCount; i++)
            {
                tm = Common.LOWORD(m_lstEvent[i]);
                if (eTime <= tm)
                {
                    //m_lstEvent.Remove(Common.MAKELONG(eTime, eType)); // 추가
                    m_lstEvent.Insert(i, Common.MAKELONG(eTime, eType));

                    return;
                }
            }
            m_lstEvent.Add(Common.MAKELONG(eTime, eType));
        }

        // 동일한 시간들중엔 맨뒤에 넣음.
        private void InsertNextTimeEvent(ushort eType, ushort eTime)
        {
            int tm;

            int nCount = m_lstEvent.Count;
            for (int i = 0; i < nCount; i++)
            {
                tm = Common.LOWORD(m_lstEvent[i]);
                if (eTime < tm)
                {
                    //m_lstEvent.Remove(Common.MAKELONG(eTime, eType)); // 추가
                    m_lstEvent.Insert(i, Common.MAKELONG(eTime, eType));
                    return;
                }
            }
            m_lstEvent.Add(Common.MAKELONG(eTime, eType));
        }

        public bool SetProcSummaryEnv(string period1, string period2)
        {
            m_strPeriod1 = period1;
            m_strPeriod2 = period2;
            return true;
        }

        public bool ProcSummaryOneEmploye(User user, string sumDate, bool fIgnore)
        {
            bool bResult = true;

            User usr = user;
            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
            m_employeeInfo.uid = user.ID;
            m_employeeInfo.name = user.Name;
            m_employeeInfo.unique = user.Unique;
            m_employeeInfo.dInclude = emp.IncludeDate;
            m_employeeInfo.dRetired = emp.RetiredDate;
            m_employeeInfo.cOffice = emp.Office;
            CodeName cn = SystemConfig.BranchInfo.GetCodeName(emp.Office);
            if (cn == null)
            {
                m_employeeInfo.cOffice = Global.NONE_DEFINED;
                m_employeeInfo.nOffice = "";
            }
            else
            {
                m_employeeInfo.nOffice = cn.Name;
            }
            m_employeeInfo.cPost = emp.Post;
            cn = SystemConfig.DepartmentInfo.GetCodeName(emp.Post);
            if (cn == null)
            {
                m_employeeInfo.cPost = Global.NONE_DEFINED;
                m_employeeInfo.nPost = "";
            }
            else
            {
                m_employeeInfo.nPost = cn.Name;
            }
            m_employeeInfo.cStaff = emp.Staff;
            cn = SystemConfig.StaffInfo.GetCodeName(emp.Staff);
            if (cn == null)
            {
                m_employeeInfo.cStaff = Global.NONE_DEFINED;
                m_employeeInfo.nStaff = "";
            }
            else
            {
                m_employeeInfo.nStaff = cn.Name;
            }
            m_employeeInfo.cWork = emp.Work;
            cn = SystemConfig.WorkTypeInfo.GetCodeName(emp.Work);
            if (cn == null)
            {
                m_employeeInfo.cWork = Global.NONE_DEFINED;
                m_employeeInfo.nWork = "";
            }
            else
            {
                m_employeeInfo.nWork = cn.Name;
            }
            m_employeeInfo.cMoney = emp.Money;


            // 해당 사원의 근태 정보 얻기
            CodeName pCN = SystemConfig.WorkTypeInfo.GetCodeName(m_employeeInfo.cWork);
            if (pCN != null)
            {
                m_workData = (WorkData)pCN.ExInfo;
            }

            // 집계 변수 초기화
            ResetWorkSummary();

            // 기간별 근무시간 집계
            if (!CalculateWorkSummary(m_strPeriod1, m_strPeriod2)) return false;

            // 기간별 집계결과 저장
            if (!WriteWorkSummary(m_employeeInfo, sumDate, fIgnore)) return false;

            return true;
        }

        private bool CalculateWorkSummary(string sPeriod1, string sPeriod2)
        {
            bool bResult = true;

            // 집계 변수 초기화
            m_workSummary = new WorkSummary();
            m_workSummary.period1 = m_strPeriod1;
            m_workSummary.period2 = m_strPeriod2;

            // 날짜의 근태결과 읽어서 모조리 합해간당(집계 해당 자료만)
            byte[] workState = new byte[4];
            byte[] latetime = new byte[4];
            byte[] lacktime = new byte[4];
            byte[] wt1late = new byte[4];
            byte[] wt1lack = new byte[4];
            byte[] wt1time = new byte[4];
            byte[] wt2late = new byte[4];
            byte[] wt2lack = new byte[4];
            byte[] wt2time = new byte[4];
            byte[] wt3late = new byte[4];
            byte[] wt3lack = new byte[4];
            byte[] wt3time = new byte[4];
            byte[] wt4late = new byte[4];
            byte[] wt4lack = new byte[4];
            byte[] wt4time = new byte[4];
            byte[] wt5late = new byte[4];
            byte[] wt5lack = new byte[4];
            byte[] wt5time = new byte[4];
            byte[] wt6late = new byte[4];
            byte[] wt6lack = new byte[4];
            byte[] wt6time = new byte[4];
            byte[] paymoney = new byte[8];
            int cntWorkDay = 0;
            byte[] longLen = new byte[4];
            byte[] doubleLen = new byte[8];

            string strQ = string.Format("where L_UID = {0} and C_WorkDate >= '{1}' and C_WorkDate <= '{2}'", m_employeeInfo.uid, m_strPeriod1, m_strPeriod2);

            byte retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 22, strQ,
                                "L_WorkState", UDBClient.DefColType.COL_LONG, workState, 4, longLen,
                                "L_LateTime", UDBClient.DefColType.COL_LONG, latetime, 4, longLen,
                                "L_LackTime", UDBClient.DefColType.COL_LONG, lacktime, 4, longLen,
                                "L_WT1Late", UDBClient.DefColType.COL_LONG, wt1late, 4, longLen,
                                "L_WT1Lack", UDBClient.DefColType.COL_LONG, wt1lack, 4, longLen,
                                "L_WT1Time", UDBClient.DefColType.COL_LONG, wt1time, 4, longLen,
                                "L_WT2Late", UDBClient.DefColType.COL_LONG, wt2late, 4, longLen,
                                "L_WT2Lack", UDBClient.DefColType.COL_LONG, wt2lack, 4, longLen,
                                "L_WT2Time", UDBClient.DefColType.COL_LONG, wt2time, 4, longLen,
                                "L_WT3Late", UDBClient.DefColType.COL_LONG, wt3late, 4, longLen,
                                "L_WT3Lack", UDBClient.DefColType.COL_LONG, wt3lack, 4, longLen,
                                "L_WT3Time", UDBClient.DefColType.COL_LONG, wt3time, 4, longLen,
                                "L_WT4Late", UDBClient.DefColType.COL_LONG, wt4late, 4, longLen,
                                "L_WT4Lack", UDBClient.DefColType.COL_LONG, wt4lack, 4, longLen,
                                "L_WT4Time", UDBClient.DefColType.COL_LONG, wt4time, 4, longLen,
                                "L_WT5Late", UDBClient.DefColType.COL_LONG, wt5late, 4, longLen,
                                "L_WT5Lack", UDBClient.DefColType.COL_LONG, wt5lack, 4, longLen,
                                "L_WT5Time", UDBClient.DefColType.COL_LONG, wt5time, 4, longLen,
                                "L_WT6Late", UDBClient.DefColType.COL_LONG, wt6late, 4, longLen,
                                "L_WT6Lack", UDBClient.DefColType.COL_LONG, wt6lack, 4, longLen,
                                "L_WT6Time", UDBClient.DefColType.COL_LONG, wt6time, 4, longLen,
                                "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, paymoney, 8, doubleLen);
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                m_workResult = new WorkResult();
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    m_workResult.workState = BitConverter.ToInt32(workState, 0);
                    m_workResult.latetime = BitConverter.ToInt32(latetime, 0);
                    m_workResult.lacktime = BitConverter.ToInt32(lacktime, 0);
                    m_workResult.wtlate[0] = BitConverter.ToInt32(wt1late, 0);
                    m_workResult.wtlack[0] = BitConverter.ToInt32(wt1lack, 0);
                    m_workResult.wttime[0] = BitConverter.ToInt32(wt1time, 0);
                    m_workResult.wtlate[1] = BitConverter.ToInt32(wt2late, 0);
                    m_workResult.wtlack[1] = BitConverter.ToInt32(wt2lack, 0);
                    m_workResult.wttime[1] = BitConverter.ToInt32(wt2time, 0);
                    m_workResult.wtlate[2] = BitConverter.ToInt32(wt3late, 0);
                    m_workResult.wtlack[2] = BitConverter.ToInt32(wt3lack, 0);
                    m_workResult.wttime[2] = BitConverter.ToInt32(wt3time, 0);
                    m_workResult.wtlate[3] = BitConverter.ToInt32(wt4late, 0);
                    m_workResult.wtlack[3] = BitConverter.ToInt32(wt4lack, 0);
                    m_workResult.wttime[3] = BitConverter.ToInt32(wt4time, 0);
                    m_workResult.wtlate[4] = BitConverter.ToInt32(wt5late, 0);
                    m_workResult.wtlack[4] = BitConverter.ToInt32(wt5lack, 0);
                    m_workResult.wttime[4] = BitConverter.ToInt32(wt5time, 0);
                    m_workResult.wtlate[5] = BitConverter.ToInt32(wt6late, 0);
                    m_workResult.wtlack[5] = BitConverter.ToInt32(wt6lack, 0);
                    m_workResult.wttime[5] = BitConverter.ToInt32(wt6time, 0);
                    m_workResult.paymoney = BitConverter.ToDouble(paymoney, 0);

                    // 근태 결과 집계 처리
                    if (m_workResult.workState == 1)
                        cntWorkDay++; // 기간동안 출근한 일수 카운트
                    m_workSummary.latetime += BitConverter.ToInt32(latetime, 0);
                    m_workSummary.lacktime += BitConverter.ToInt32(lacktime, 0);
                    m_workSummary.st1late += BitConverter.ToInt32(wt1late, 0);
                    m_workSummary.st1lack += BitConverter.ToInt32(wt1lack, 0);
                    m_workSummary.st1time += BitConverter.ToInt32(wt1time, 0);
                    m_workSummary.st2late += BitConverter.ToInt32(wt2late, 0);
                    m_workSummary.st2lack += BitConverter.ToInt32(wt2lack, 0);
                    m_workSummary.st2time += BitConverter.ToInt32(wt2time, 0);
                    m_workSummary.st3late += BitConverter.ToInt32(wt3late, 0);
                    m_workSummary.st3lack += BitConverter.ToInt32(wt3lack, 0);
                    m_workSummary.st3time += BitConverter.ToInt32(wt3time, 0);
                    m_workSummary.st4late += BitConverter.ToInt32(wt4late, 0);
                    m_workSummary.st4lack += BitConverter.ToInt32(wt4lack, 0);
                    m_workSummary.st4time += BitConverter.ToInt32(wt4time, 0);
                    m_workSummary.st5late += BitConverter.ToInt32(wt5late, 0);
                    m_workSummary.st5lack += BitConverter.ToInt32(wt5lack, 0);
                    m_workSummary.st5time += BitConverter.ToInt32(wt5time, 0);
                    m_workSummary.st6late += BitConverter.ToInt32(wt6late, 0);
                    m_workSummary.st6lack += BitConverter.ToInt32(wt6lack, 0);
                    m_workSummary.st6time += BitConverter.ToInt32(wt6time, 0);
                    m_workSummary.paymoney += BitConverter.ToDouble(paymoney, 0);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                LastErrorMessage = "[FR:wWorkResult] Fail to get Work_Result.!!!";
                bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();

            // 기타 집계 조건 처리(추가, 공제 처리 ==> 최대최소 처리 ==> 합산 처리 ==> 최대최소 재처리)
            m_workSummary.st1time = CompleteSummaryTime(m_workData.ST1, m_workSummary.st1time, cntWorkDay);
            m_workSummary.st2time = CompleteSummaryTime(m_workData.ST2, m_workSummary.st2time, cntWorkDay);
            m_workSummary.st3time = CompleteSummaryTime(m_workData.ST3, m_workSummary.st3time, cntWorkDay);
            m_workSummary.st4time = CompleteSummaryTime(m_workData.ST4, m_workSummary.st4time, cntWorkDay);
            m_workSummary.st5time = CompleteSummaryTime(m_workData.ST5, m_workSummary.st5time, cntWorkDay);
            m_workSummary.st6time = CompleteSummaryTime(m_workData.ST6, m_workSummary.st6time, cntWorkDay);

            // 합산 처리
            TransSummaryTime(m_workData.ST1.Trans, m_workSummary.st1time);
            TransSummaryTime(m_workData.ST2.Trans, m_workSummary.st2time);
            TransSummaryTime(m_workData.ST3.Trans, m_workSummary.st3time);
            TransSummaryTime(m_workData.ST4.Trans, m_workSummary.st4time);
            TransSummaryTime(m_workData.ST5.Trans, m_workSummary.st5time);
            TransSummaryTime(m_workData.ST6.Trans, m_workSummary.st6time);

            // 최소, 최대 처리
            m_workSummary.st1time = CalcMinMaxSummaryTime(m_workData.ST1, m_workSummary.st1time);
            m_workSummary.st2time = CalcMinMaxSummaryTime(m_workData.ST2, m_workSummary.st2time);
            m_workSummary.st3time = CalcMinMaxSummaryTime(m_workData.ST3, m_workSummary.st3time);
            m_workSummary.st4time = CalcMinMaxSummaryTime(m_workData.ST4, m_workSummary.st4time);
            m_workSummary.st5time = CalcMinMaxSummaryTime(m_workData.ST5, m_workSummary.st5time);
            m_workSummary.st6time = CalcMinMaxSummaryTime(m_workData.ST6, m_workSummary.st6time);

            return bResult;
        }

        private int CalcMinMaxSummaryTime(SumTimeDetail st, int sumtime)
        {
            if (sumtime < st.Min) sumtime = 0; // 최소 처리
            if (sumtime > st.Max) sumtime = st.Max; // 최대 처리
            return sumtime;
        }

        private void TransSummaryTime(int trans, int sumTime)
        {
            switch (trans)
            {
                case 0: // 미지정
                    break;
                case 1: // st1time
                    m_workSummary.st1time += sumTime;
                    break;
                case 2: // st2time
                    m_workSummary.st2time += sumTime;
                    break;
                case 3: // st3time
                    m_workSummary.st3time += sumTime;
                    break;
                case 4: // st4time
                    m_workSummary.st4time += sumTime;
                    break;
                case 5: // st5time
                    m_workSummary.st5time += sumTime;
                    break;
                case 6: // st6time
                    m_workSummary.st6time += sumTime;
                    break;
            }
            return;
        }

        private int CompleteSummaryTime(SumTimeDetail st, int sumtime, int cntDay)
        {
            // 추가, 공제 처리
            if (cntDay >= st.AddCondi) sumtime += st.AddTime;
            if (cntDay >= st.DelCondi) sumtime -= st.DelTime;
            if (sumtime < 0) sumtime = 0;
            // 최소. 최대 처리
            if (sumtime < st.Min) sumtime = 0; // 최소 처리
            if (sumtime > st.Max) sumtime = st.Max; // 최대 처리
            return sumtime;
        }

        private bool WriteWorkSummary(EmployeeInfo pei, string sumDate, bool fIgnore)
        {
            m_workSummary.sumDate = sumDate;
            if (string.IsNullOrEmpty(m_workSummary.remark)) m_workSummary.remark = "";

            bool bResult = true;
            byte[] d_modify = new byte[4];
            byte[] l_modify = new byte[4];
            int longLen = 4;
            string strQ = string.Format("where L_UID = {0} and C_SumDate = '{1}'", pei.uid, sumDate);
            byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkSummary", 1, strQ,
                            "L_Modify", UDBClient.DefColType.COL_LONG, d_modify, longLen, l_modify);

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) // Error 처리
            {
                LastErrorMessage = "[R:wWorkSummary] Fail to read Modify_Flag.!!!";
                bResult = false;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA) // 기존 결과 없음 ==> 무조건 삽입
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("wWorkSummary", 37,
                                "L_UID", UDBClient.DefColType.COL_LONG, pei.uid, longLen,
                                "C_Name", UDBClient.DefColType.COL_VCHAR, pei.name, Common.GetLength(pei.name),
                                "C_Unique", UDBClient.DefColType.COL_VCHAR, pei.unique, Common.GetLength(pei.unique),
                                "C_OfficeCode", UDBClient.DefColType.COL_CHAR, pei.cOffice, Common.GetLength(pei.cOffice),
                                "C_OfficeName", UDBClient.DefColType.COL_VCHAR, pei.nOffice, Common.GetLength(pei.nOffice),
                                "C_PostCode", UDBClient.DefColType.COL_CHAR, pei.cPost, Common.GetLength(pei.cPost),
                                "C_PostName", UDBClient.DefColType.COL_VCHAR, pei.nPost, Common.GetLength(pei.nPost),
                                "C_StaffCode", UDBClient.DefColType.COL_CHAR, pei.cStaff, Common.GetLength(pei.cStaff),
                                "C_StaffName", UDBClient.DefColType.COL_VCHAR, pei.nStaff, Common.GetLength(pei.nStaff),
                                "C_WorkCode", UDBClient.DefColType.COL_CHAR, pei.cWork, Common.GetLength(pei.cWork),
                                "C_WorkName", UDBClient.DefColType.COL_VCHAR, pei.nWork, Common.GetLength(pei.nWork),
                                "C_SumDate", UDBClient.DefColType.COL_CHAR, m_workSummary.sumDate, Common.GetLength(m_workSummary.sumDate),
                                "C_Period1", UDBClient.DefColType.COL_CHAR, m_workSummary.period1, Common.GetLength(m_workSummary.period1),
                                "C_Period2", UDBClient.DefColType.COL_CHAR, m_workSummary.period2, Common.GetLength(m_workSummary.period2),
                                "L_LateTime", UDBClient.DefColType.COL_LONG, m_workSummary.latetime, longLen,
                                "L_LackTime", UDBClient.DefColType.COL_LONG, m_workSummary.lacktime, longLen,
                                "L_ST1late", UDBClient.DefColType.COL_LONG, m_workSummary.st1late, longLen,
                                "L_ST1lack", UDBClient.DefColType.COL_LONG, m_workSummary.st1lack, longLen,
                                "L_ST1time", UDBClient.DefColType.COL_LONG, m_workSummary.st1time, longLen,
                                "L_ST2late", UDBClient.DefColType.COL_LONG, m_workSummary.st2late, longLen,
                                "L_ST2lack", UDBClient.DefColType.COL_LONG, m_workSummary.st2lack, longLen,
                                "L_ST2time", UDBClient.DefColType.COL_LONG, m_workSummary.st2time, longLen,
                                "L_ST3late", UDBClient.DefColType.COL_LONG, m_workSummary.st3late, longLen,
                                "L_ST3lack", UDBClient.DefColType.COL_LONG, m_workSummary.st3lack, longLen,
                                "L_ST3time", UDBClient.DefColType.COL_LONG, m_workSummary.st3time, longLen,
                                "L_ST4late", UDBClient.DefColType.COL_LONG, m_workSummary.st4late, longLen,
                                "L_ST4lack", UDBClient.DefColType.COL_LONG, m_workSummary.st4lack, longLen,
                                "L_ST4time", UDBClient.DefColType.COL_LONG, m_workSummary.st4time, longLen,
                                "L_ST5late", UDBClient.DefColType.COL_LONG, m_workSummary.st5late, longLen,
                                "L_ST5lack", UDBClient.DefColType.COL_LONG, m_workSummary.st5lack, longLen,
                                "L_ST5time", UDBClient.DefColType.COL_LONG, m_workSummary.st5time, longLen,
                                "L_ST6late", UDBClient.DefColType.COL_LONG, m_workSummary.st6late, longLen,
                                "L_ST6lack", UDBClient.DefColType.COL_LONG, m_workSummary.st6lack, longLen,
                                "L_ST6time", UDBClient.DefColType.COL_LONG, m_workSummary.st6time, longLen,
                                "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, m_workSummary.paymoney, 8,
                                "L_Modify", UDBClient.DefColType.COL_LONG, m_workSummary.fmodify, longLen,
                                "C_Remark", UDBClient.DefColType.COL_VCHAR, m_workSummary.remark, Common.GetLength(m_workSummary.remark));
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    LastErrorMessage = "[W:wWorkSummary] Fail to write Work_Summary.!!!";
                    bResult = false;
                }
            }
            else // 데이타 있음 fIgore에 따라 처리
            {
                if (fIgnore || BitConverter.ToInt32(d_modify, 0) == 0)// 근태결과 업데이트
                {
                    retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkSummary", 35, strQ,
                                        "C_Name", UDBClient.DefColType.COL_VCHAR, pei.name, Common.GetLength(pei.name),
                                        "C_Unique", UDBClient.DefColType.COL_VCHAR, pei.unique, Common.GetLength(pei.unique),
                                        "C_OfficeCode", UDBClient.DefColType.COL_CHAR, pei.cOffice, Common.GetLength(pei.cOffice),
                                        "C_OfficeName", UDBClient.DefColType.COL_VCHAR, pei.nOffice, Common.GetLength(pei.nOffice),
                                        "C_PostCode", UDBClient.DefColType.COL_CHAR, pei.cPost, Common.GetLength(pei.cPost),
                                        "C_PostName", UDBClient.DefColType.COL_VCHAR, pei.nPost, Common.GetLength(pei.nPost),
                                        "C_StaffCode", UDBClient.DefColType.COL_CHAR, pei.cStaff, Common.GetLength(pei.cStaff),
                                        "C_StaffName", UDBClient.DefColType.COL_VCHAR, pei.nStaff, Common.GetLength(pei.nStaff),
                                        "C_WorkCode", UDBClient.DefColType.COL_CHAR, pei.cWork, Common.GetLength(pei.cWork),
                                        "C_WorkName", UDBClient.DefColType.COL_VCHAR, pei.nWork, Common.GetLength(pei.nWork),
                                        "C_Period1", UDBClient.DefColType.COL_CHAR, m_workSummary.period1, Common.GetLength(m_workSummary.period1),
                                        "C_Period2", UDBClient.DefColType.COL_CHAR, m_workSummary.period2, Common.GetLength(m_workSummary.period2),
                                        "L_LateTime", UDBClient.DefColType.COL_LONG, m_workSummary.latetime, longLen,
                                        "L_LackTime", UDBClient.DefColType.COL_LONG, m_workSummary.lacktime, longLen,
                                        "L_ST1late", UDBClient.DefColType.COL_LONG, m_workSummary.st1late, longLen,
                                        "L_ST1lack", UDBClient.DefColType.COL_LONG, m_workSummary.st1lack, longLen,
                                        "L_ST1time", UDBClient.DefColType.COL_LONG, m_workSummary.st1time, longLen,
                                        "L_ST2late", UDBClient.DefColType.COL_LONG, m_workSummary.st2late, longLen,
                                        "L_ST2lack", UDBClient.DefColType.COL_LONG, m_workSummary.st2lack, longLen,
                                        "L_ST2time", UDBClient.DefColType.COL_LONG, m_workSummary.st2time, longLen,
                                        "L_ST3late", UDBClient.DefColType.COL_LONG, m_workSummary.st3late, longLen,
                                        "L_ST3lack", UDBClient.DefColType.COL_LONG, m_workSummary.st3lack, longLen,
                                        "L_ST3time", UDBClient.DefColType.COL_LONG, m_workSummary.st3time, longLen,
                                        "L_ST4late", UDBClient.DefColType.COL_LONG, m_workSummary.st4late, longLen,
                                        "L_ST4lack", UDBClient.DefColType.COL_LONG, m_workSummary.st4lack, longLen,
                                        "L_ST4time", UDBClient.DefColType.COL_LONG, m_workSummary.st4time, longLen,
                                        "L_ST5late", UDBClient.DefColType.COL_LONG, m_workSummary.st5late, longLen,
                                        "L_ST5lack", UDBClient.DefColType.COL_LONG, m_workSummary.st5lack, longLen,
                                        "L_ST5time", UDBClient.DefColType.COL_LONG, m_workSummary.st5time, longLen,
                                        "L_ST6late", UDBClient.DefColType.COL_LONG, m_workSummary.st6late, longLen,
                                        "L_ST6lack", UDBClient.DefColType.COL_LONG, m_workSummary.st6lack, longLen,
                                        "L_ST6time", UDBClient.DefColType.COL_LONG, m_workSummary.st6time, longLen,
                                        "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, m_workSummary.paymoney, 8,
                                        "L_Modify", UDBClient.DefColType.COL_LONG, m_workSummary.fmodify, longLen,
                                        "C_Remark", UDBClient.DefColType.COL_VCHAR, m_workSummary.remark, Common.GetLength(m_workSummary.remark));
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        LastErrorMessage = "[U:wWorkSummary] Fail to update Work_Summary.!!!";
                        bResult = false;
                    }
                }
            }
            return bResult;
        }



        private bool WriteExceptRecord(long exType, int extm1, int extm2)
        {
            bool bResult = true;

            int exTime = extm2 - extm1;
            if (exTime == 0) return true; // 외출 기록으로 근무 종료시

            int longLen = 4;
            byte retVal = SocketManager.UDBClient.dbRecordWrite("wExceptRecord", 16,
                            "L_UID", UDBClient.DefColType.COL_LONG, m_employeeInfo.uid, longLen,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, m_employeeInfo.name, Common.GetLength(m_employeeInfo.name),
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, m_employeeInfo.unique, Common.GetLength(m_employeeInfo.unique),
                            "C_OfficeCode", UDBClient.DefColType.COL_CHAR, m_employeeInfo.cOffice, Common.GetLength(m_employeeInfo.cOffice),
                            "C_OfficeName", UDBClient.DefColType.COL_VCHAR, m_employeeInfo.nOffice, Common.GetLength(m_employeeInfo.nOffice),
                            "C_PostCode", UDBClient.DefColType.COL_CHAR, m_employeeInfo.cPost, Common.GetLength(m_employeeInfo.cPost),
                            "C_PostName", UDBClient.DefColType.COL_VCHAR, m_employeeInfo.nPost, Common.GetLength(m_employeeInfo.nPost),
                            "C_StaffCode", UDBClient.DefColType.COL_CHAR, m_employeeInfo.cStaff, Common.GetLength(m_employeeInfo.cStaff),
                            "C_StaffName", UDBClient.DefColType.COL_VCHAR, m_employeeInfo.nStaff, Common.GetLength(m_employeeInfo.nStaff),
                            "C_WorkDate", UDBClient.DefColType.COL_CHAR, m_workResult.workDate, Common.GetLength(m_workResult.workDate),
                            "C_ShiftCode", UDBClient.DefColType.COL_CHAR, m_workResult.cShift, Common.GetLength(m_workResult.cShift),
                            "C_ShiftName", UDBClient.DefColType.COL_VCHAR, m_workResult.nShift, Common.GetLength(m_workResult.nShift),
                            "L_ExceptType", UDBClient.DefColType.COL_LONG, exType, longLen,
                            "L_ExceptTM1", UDBClient.DefColType.COL_LONG, extm1, longLen,
                            "L_ExceptTM2", UDBClient.DefColType.COL_LONG, extm2, longLen,
                            "L_ExceptTime", UDBClient.DefColType.COL_LONG, exTime, longLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                LastErrorMessage = "[W:wExceptRecord] Fail to write Except_Record.!!!";
                log.Error(LastErrorMessage);
                bResult = false;
            }
            return bResult;
        }

        public void InsertExceptTimeEvent()
        {
            // 고정 제외 시간 이벤트 삽입(시작은 동시간앞쪽, 종료는 동시간 뒤쪽)
            if (m_shiftData.Except1TM1 != -1) InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT1TM1, (ushort)m_shiftData.Except1TM1);
            if (m_shiftData.Except1TM2 != -1) InsertNextTimeEvent(UWorkDefine.WE_EXCEPT1TM2, (ushort)m_shiftData.Except1TM2);
            if (m_shiftData.Except2TM1 != -1) InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT2TM1, (ushort)m_shiftData.Except2TM1);
            if (m_shiftData.Except2TM2 != -1) InsertNextTimeEvent(UWorkDefine.WE_EXCEPT2TM2, (ushort)m_shiftData.Except2TM2);
            if (m_shiftData.Except3TM1 != -1) InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT3TM1, (ushort)m_shiftData.Except3TM1);
            if (m_shiftData.Except3TM2 != -1) InsertNextTimeEvent(UWorkDefine.WE_EXCEPT3TM2, (ushort)m_shiftData.Except3TM2);
            if (m_shiftData.Except4TM1 != -1) InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT4TM1, (ushort)m_shiftData.Except4TM1);
            if (m_shiftData.Except4TM2 != -1) InsertNextTimeEvent(UWorkDefine.WE_EXCEPT4TM2, (ushort)m_shiftData.Except4TM2);
            if (m_shiftData.Except5TM1 != -1) InsertPrevTimeEvent(UWorkDefine.WE_EXCEPT5TM1, (ushort)m_shiftData.Except5TM1);
            if (m_shiftData.Except5TM2 != -1) InsertNextTimeEvent(UWorkDefine.WE_EXCEPT5TM2, (ushort)m_shiftData.Except5TM2);
        }

        // 각 Shift별 근무시간만 산정함.
        private void CalculateSingleRangeShiftTime()
        {
            if (m_workResult.workState != 1 || m_workResult.complete != 1) return; // 결근 or 비정상시 처리안함

            // Shift별 Time Event 삽입(미지정은 제외)
            if (m_shiftData.SF1.Work != 0) InsertShiftTimeEvent(m_shiftData.SF1, UWorkDefine.WE_SHIFT1TM1, UWorkDefine.WE_SHIFT1TM2, m_workResult.intime, m_workResult.outtime); // 제1 근무
            if (m_shiftData.SF2.Work != 0) InsertShiftTimeEvent(m_shiftData.SF2, UWorkDefine.WE_SHIFT2TM1, UWorkDefine.WE_SHIFT2TM2, m_workResult.intime, m_workResult.outtime); // 제2 근무
            if (m_shiftData.SF3.Work != 0) InsertShiftTimeEvent(m_shiftData.SF3, UWorkDefine.WE_SHIFT3TM1, UWorkDefine.WE_SHIFT3TM2, m_workResult.intime, m_workResult.outtime); // 제3 근무
            if (m_shiftData.SF4.Work != 0) InsertShiftTimeEvent(m_shiftData.SF4, UWorkDefine.WE_SHIFT4TM1, UWorkDefine.WE_SHIFT4TM2, m_workResult.intime, m_workResult.outtime); // 제4 근무
            if (m_shiftData.SF5.Work != 0) InsertShiftTimeEvent(m_shiftData.SF5, UWorkDefine.WE_SHIFT5TM1, UWorkDefine.WE_SHIFT5TM2, m_workResult.intime, m_workResult.outtime); // 제5 근무

            // 로컬변수 초기화
            int finout = 0; // 출퇴근 구간 플레그(0:구간외, 1:구간내==>근무계산)
            int fsh1 = 0, fsh2 = 0, fsh3 = 0, fsh4 = 0, fsh5 = 0; // 각 Shift 구간 적용 플레그 (0:미적용, 1:구간내)
            int sh1in = -1, sh2in = -1, sh3in = -1, sh4in = -1, sh5in = -1;  // 구간별 계산위한 각 근무 시작시간(-1:계산중아님, 그외:계산시작시각)
            int fex1 = 0, fex2 = 0, fex3 = 0, fex4 = 0, fex5 = 0; // 각 고정제외시간 구간 적용 플레그(0:미적용, 1:구간내)
            int fexit = 0, fmout = 0; // 외출, 중간퇴근 구간 플레그(0:구간외, 1:구간내)

            //int eVal;
            ushort eType, eTime;

            foreach (int item in m_lstEvent)
            {
                eType = (ushort)Common.HIWORD(item);
                eTime = (ushort)Common.LOWORD(item);

                switch (eType)
                {
                    case UWorkDefine.WE_WORKIN: // 출근
                        finout = 1; // 출퇴근 구간 시작
                        // 근무 계산 시작 조건맞으면
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
                        {
                            // 이미 시작된 근무 진행시작
                            if (fsh1 == 1) { if (sh1in == -1) sh1in = eTime; if (m_sh1tm1 == -1) m_sh1tm1 = eTime; }
                            if (fsh2 == 1) { if (sh2in == -1) sh2in = eTime; if (m_sh2tm1 == -1) m_sh2tm1 = eTime; }
                            if (fsh3 == 1) { if (sh3in == -1) sh3in = eTime; if (m_sh3tm1 == -1) m_sh3tm1 = eTime; }
                            if (fsh4 == 1) { if (sh4in == -1) sh4in = eTime; if (m_sh4tm1 == -1) m_sh4tm1 = eTime; }
                            if (fsh5 == 1) { if (sh5in == -1) sh5in = eTime; if (m_sh5tm1 == -1) m_sh5tm1 = eTime; }
                        }
                        break;
                    case UWorkDefine.WE_WORKOUT: // 퇴근
                        finout = 0; // 출퇴근 구간 종료
                        // 진행중인 근무시간 종결처리
                        if (sh1in != -1) { m_sh1time += (eTime - sh1in); sh1in = -1; m_sh1tm2 = eTime; } // Shift 1
                        if (sh2in != -1) { m_sh2time += (eTime - sh2in); sh2in = -1; m_sh2tm2 = eTime; } // Shift 2
                        if (sh3in != -1) { m_sh3time += (eTime - sh3in); sh3in = -1; m_sh3tm2 = eTime; } // Shift 3
                        if (sh4in != -1) { m_sh4time += (eTime - sh4in); sh4in = -1; m_sh4tm2 = eTime; } // Shift 4
                        if (sh5in != -1) { m_sh5time += (eTime - sh5in); sh5in = -1; m_sh5tm2 = eTime; } // Shift 5
                        break;
                    case UWorkDefine.WE_SHIFT1TM1: // Shift 1 시작
                        fsh1 = 1;
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
                        { if (sh1in == -1) sh1in = eTime; if (m_sh1tm1 == -1) m_sh1tm1 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT2TM1: // Shift 2 시작
                        fsh2 = 1;
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
                        { if (sh2in == -1) sh2in = eTime; if (m_sh2tm1 == -1) m_sh2tm1 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT3TM1: // Shift 3 시작
                        fsh3 = 1;
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
                        { if (sh3in == -1) sh3in = eTime; if (m_sh3tm1 == -1) m_sh3tm1 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT4TM1: // Shift 4 시작
                        fsh4 = 1;
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
                        { if (sh4in == -1) sh4in = eTime; if (m_sh4tm1 == -1) m_sh4tm1 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT5TM1: // Shift 5 시작
                        fsh5 = 1;
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0) // 근무 계산 시작 조건
                        { if (sh5in == -1) sh5in = eTime; if (m_sh5tm1 == -1) m_sh5tm1 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT1TM2: // Shift 1 종료
                        fsh1 = 0;
                        if (sh1in != -1) { m_sh1time += (eTime - sh1in); sh1in = -1; m_sh1tm2 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT2TM2: // Shift 2 종료
                        fsh2 = 0;
                        if (sh2in != -1) { m_sh2time += (eTime - sh2in); sh2in = -1; m_sh2tm2 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT3TM2: // Shift 3 종료
                        fsh3 = 0;
                        if (sh3in != -1) { m_sh3time += (eTime - sh3in); sh3in = -1; m_sh3tm2 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT4TM2: // Shift 4 종료
                        fsh4 = 0;
                        if (sh4in != -1) { m_sh4time += (eTime - sh4in); sh4in = -1; m_sh4tm2 = eTime; }
                        break;
                    case UWorkDefine.WE_SHIFT5TM2: // Shift 5 종료
                        fsh5 = 0;
                        if (sh5in != -1) { m_sh5time += (eTime - sh5in); sh5in = -1; m_sh5tm2 = eTime; }
                        break;
                    case UWorkDefine.WE_EXCEPT_EXIT_TM1: // 기록제외(외출) 시작
                    case UWorkDefine.WE_EXCEPT_MOUT_TM1: // 기록제외(중퇴) 시작
                    case UWorkDefine.WE_EXCEPT1TM1: // 제외 1 시작
                    case UWorkDefine.WE_EXCEPT2TM1: // 제외 2 시작
                    case UWorkDefine.WE_EXCEPT3TM1: // 제외 3 시작
                    case UWorkDefine.WE_EXCEPT4TM1: // 제외 4 시작
                    case UWorkDefine.WE_EXCEPT5TM1: // 제외 5 시작
                        if (eType == UWorkDefine.WE_EXCEPT_EXIT_TM1) fexit = 1;
                        if (eType == UWorkDefine.WE_EXCEPT_MOUT_TM1) fmout = 1;
                        if (eType == UWorkDefine.WE_EXCEPT1TM1) fex1 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT2TM1) fex2 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT3TM1) fex3 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT4TM1) fex4 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT5TM1) fex5 = 1;
                        // 진행중인 근무계산 무조건 중단
                        if (sh1in != -1) { m_sh1time += (eTime - sh1in); sh1in = -1; m_sh1tm2 = eTime; }
                        if (sh2in != -1) { m_sh2time += (eTime - sh2in); sh2in = -1; m_sh2tm2 = eTime; }
                        if (sh3in != -1) { m_sh3time += (eTime - sh3in); sh3in = -1; m_sh3tm2 = eTime; }
                        if (sh4in != -1) { m_sh4time += (eTime - sh4in); sh4in = -1; m_sh4tm2 = eTime; }
                        if (sh5in != -1) { m_sh5time += (eTime - sh5in); sh5in = -1; m_sh5tm2 = eTime; }
                        break;
                    case UWorkDefine.WE_EXCEPT_EXIT_TM2: // 기록제외(외출) 종료
                    case UWorkDefine.WE_EXCEPT_MOUT_TM2: // 기록제외(중퇴) 종료
                    case UWorkDefine.WE_EXCEPT1TM2: // 제외 1 종료
                    case UWorkDefine.WE_EXCEPT2TM2: // 제외 2 종료
                    case UWorkDefine.WE_EXCEPT3TM2: // 제외 3 종료
                    case UWorkDefine.WE_EXCEPT4TM2: // 제외 4 종료
                    case UWorkDefine.WE_EXCEPT5TM2: // 제외 5 종료
                        if (eType == UWorkDefine.WE_EXCEPT_EXIT_TM2) fexit = 0;
                        if (eType == UWorkDefine.WE_EXCEPT_MOUT_TM2) fmout = 0;
                        if (eType == UWorkDefine.WE_EXCEPT1TM2) fex1 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT2TM2) fex2 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT3TM2) fex3 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT4TM2) fex4 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT5TM2) fex5 = 0;
                        // 중단된 근무 계산 다시 시작함
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
                        {
                            if (fsh1 == 1) { if (sh1in == -1) sh1in = eTime; if (m_sh1tm1 == -1) m_sh1tm1 = eTime; }
                            if (fsh2 == 1) { if (sh2in == -1) sh2in = eTime; if (m_sh2tm1 == -1) m_sh2tm1 = eTime; }
                            if (fsh3 == 1) { if (sh3in == -1) sh3in = eTime; if (m_sh3tm1 == -1) m_sh3tm1 = eTime; }
                            if (fsh4 == 1) { if (sh4in == -1) sh4in = eTime; if (m_sh4tm1 == -1) m_sh4tm1 = eTime; }
                            if (fsh5 == 1) { if (sh5in == -1) sh5in = eTime; if (m_sh5tm1 == -1) m_sh5tm1 = eTime; }
                        }
                        break;
                }
            }
        }

        private void InsertShiftTimeEvent(ShiftDetail sf, ushort eType1, ushort eType2, int inTime, int outTime)
        {
            if (sf.Work == 0 || sf.Type == 0) return; // 미지정

            if (sf.Type == 1) // 고정 구간 지정(tm1, tm2 지정)
            {
                InsertNextTimeEvent(eType1, (ushort)sf.Time1);
                InsertNextTimeEvent(eType2, (ushort)sf.Time2);
            }
            else if (sf.Type == 2) // 출근부터 퇴근까지(tm1, tm2 무시) ==> 출퇴근 시각으로 삽입
            {
                InsertNextTimeEvent(eType1, (ushort)inTime);
                InsertNextTimeEvent(eType2, (ushort)outTime);
            }
            else if (sf.Type == 3) // 출근후 tm1부터 tm2 동안 ==> tm1지정, tm1+tm2로 삽입
            {
                InsertNextTimeEvent(eType1, (ushort)(inTime + sf.Time1));
                InsertNextTimeEvent(eType2, (ushort)(inTime + sf.Time1 + sf.Time2));
            }
            return;
        }

        // 먼저 해당 Shift 구간에 대한 출퇴근 기록 생성하고 나서 근무시간 계산함.
        private void CalculateMultiRangeShiftTime()
        {
            // 처리순서 : 각 Shift 별 출퇴근 계산 ==> 각 Shift 별 근무시간 계산 ==> 구간 처리 관련 이벤트 삭제
            if (m_shiftData.SF1.Work != 0 && m_shiftData.SF1.Type != 0)
            {
                CalculateShiftRangeInOutTime(m_shiftData.SF1, ref m_sh1tm1, ref m_sh1tm2);
                m_sh1time = CalculateShiftRangeShiftTime(m_shiftData.SF1, m_sh1tm1, m_sh1tm2);
                RemoveMultiRangeTimeEvent();
            }
            if (m_shiftData.SF2.Work != 0 && m_shiftData.SF2.Type != 0)
            {
                CalculateShiftRangeInOutTime(m_shiftData.SF2, ref m_sh2tm1, ref m_sh2tm2);
                m_sh2time = CalculateShiftRangeShiftTime(m_shiftData.SF2, m_sh2tm1, m_sh2tm2);
                RemoveMultiRangeTimeEvent();
            }
            if (m_shiftData.SF3.Work != 0 && m_shiftData.SF3.Type != 0)
            {
                CalculateShiftRangeInOutTime(m_shiftData.SF3, ref m_sh3tm1, ref m_sh3tm2);
                m_sh3time = CalculateShiftRangeShiftTime(m_shiftData.SF3, m_sh3tm1, m_sh3tm2);
                RemoveMultiRangeTimeEvent();
            }
            if (m_shiftData.SF4.Work != 0 && m_shiftData.SF4.Type != 0)
            {
                CalculateShiftRangeInOutTime(m_shiftData.SF4, ref m_sh4tm1, ref m_sh4tm2);
                m_sh4time = CalculateShiftRangeShiftTime(m_shiftData.SF4, m_sh4tm1, m_sh4tm2);
                RemoveMultiRangeTimeEvent();
            }
            if (m_shiftData.SF5.Work != 0 && m_shiftData.SF5.Type != 0)
            {
                CalculateShiftRangeInOutTime(m_shiftData.SF5, ref m_sh5tm1, ref m_sh5tm2);
                m_sh5time = CalculateShiftRangeShiftTime(m_shiftData.SF5, m_sh5tm1, m_sh5tm2);
                RemoveMultiRangeTimeEvent();
            }
        }
        // 각 Shift별 구간에 다른 출퇴근 시간 산정함
        private void CalculateShiftRangeInOutTime(ShiftDetail sf, ref int inTime, ref int outTime)
        {
            inTime = outTime = -1; // 구간 출퇴근 시간 초기화

            // 구간 Time Event 삽입
            int rangetime1 = 0, rangetime2 = 0;
            if (sf.Range == 0) { rangetime1 = m_shiftData.RangeTime1; rangetime2 = m_shiftData.RangeTime2; }
            else if (sf.Range == 1) { rangetime1 = m_shiftData.Range1TM1; rangetime2 = m_shiftData.Range1TM2; }
            else if (sf.Range == 2) { rangetime1 = m_shiftData.Range2TM1; rangetime2 = m_shiftData.Range2TM2; }
            else if (sf.Range == 3) { rangetime1 = m_shiftData.Range3TM1; rangetime2 = m_shiftData.Range3TM2; }
            else if (sf.Range == 4) { rangetime1 = m_shiftData.Range4TM1; rangetime2 = m_shiftData.Range4TM2; }
            InsertPrevTimeEvent(UWorkDefine.WE_RANGE_TM1, (ushort)rangetime1);
            InsertNextTimeEvent(UWorkDefine.WE_RANGE_TM2, (ushort)rangetime2);

            // 로컬변수 초기화
            int prevout = 0;	// 전날 퇴근(0:전날퇴근전, 1:전날퇴근후==>기록 유효함)
            int frange = 0;		// 처리 구간 내외(0:구간외:기록무시, 1:구간내:기록유효)
            //int eVal;
            ushort eType, eTime;

            foreach (int item in m_lstEvent)
            {
                eType = (ushort)Common.HIWORD(item);
                eTime = (ushort)Common.LOWORD(item);

                switch (eType)
                {
                    case UWorkDefine.WE_PREVOUT:
                        prevout = 1; // 전날 퇴근 확인 ==> 이후 기록만 유효함.
                        break;
                    case UWorkDefine.WE_RANGE_TM1:
                        frange = 1;
                        break;
                    case UWorkDefine.WE_RANGE_TM2:
                        frange = 0;
                        break;
                    case UWorkDefine.WE_WORKIN:	// 구간내의 메인 출근 ==> 출근 기록 있는것으로 취급
                        if (prevout == 0 || frange != 1) break;
                        if (inTime == -1) inTime = eTime; // 최초 한번만 출근 처리
                        break;
                    case UWorkDefine.WE_WORKOUT:// 구간내의 메인 퇴근 ==> 퇴근 기록 있는것으로 취급
                        if (prevout == 0 || frange != 1) break;
                        outTime = eTime;
                        break;
                    case UWorkDefine.WE_ENTER1: // 출근
                    case UWorkDefine.WE_ENTER2: // 퇴근
                    case UWorkDefine.WE_ENTER3: // 일반
                    case UWorkDefine.WE_ENTER4: // 외출
                    case UWorkDefine.WE_ENTER5: // 복귀
                        if (prevout == 0 || frange != 1) break; // 전날 퇴근이후 구간범위 내에서만 기록 유효함
                        if (m_shiftData.InOutMode == 0) // 모든 모드 호환사용
                        {
                            if (inTime == -1) inTime = eTime; // 최초 한번만 출근 처리
                            outTime = eTime; // 퇴근은 누적처리
                        }
                        else // 출퇴근 출입모드만 출퇴근 인정 (매우 타이트 하게 처리)
                        {
                            if (eType == UWorkDefine.WE_ENTER1) // 출근
                            {
                                if (inTime == -1) inTime = eTime; // 최초 한번만 출근 처리
                            }
                            if (eType == UWorkDefine.WE_ENTER2) // 퇴근
                            {
                                outTime = eTime; // 퇴근은 누적처리
                            }
                        }
                        break;
                }
            }

            if (sf.AutoOut == 1 && inTime != -1 && outTime == -1) // 출근만 있고 퇴근없음 ==> 자동 퇴근처리
            {
                if (sf.Type == 1) // 고정 구간 ==> 구간 종료를 자동퇴근 처리
                    outTime = sf.Time2;
                else if (sf.Type == 2)  // 출퇴근 구간동안 ==> 구간 종료를 자동퇴근 처리
                    outTime = rangetime2;
                else if (sf.Type == 3) // 출근후 tm1부터 tm2 동안 ==> 출근후 tm1 + tm2를 자동퇴근 처리
                    outTime = inTime + sf.Time1 + sf.Time2;
            }

            // 구간 출퇴근 기록 이벤트 삽입
            if (inTime != -1) InsertPrevTimeEvent(UWorkDefine.WE_RANGE_IN, (ushort)inTime);
            if (outTime != -1) InsertPrevTimeEvent(UWorkDefine.WE_RANGE_OUT, (ushort)outTime);

            if (inTime == -1 && outTime == -1) // 결근
            {
                if (m_shiftData.IgnoreAbsent == 0) m_workResult.workState = 2; //결근 처리
            }
            else if (inTime != -1 && outTime != -1) // 출근
            {
                if (outTime > inTime) // 정상 출근 ==> 지각/조퇴체크
                {
                    if (sf.Type == 1) //고정구간만 지각/조퇴 정산
                    {
                        if (inTime > sf.Time1) m_workResult.latetime += (inTime - sf.Time1);
                        if (outTime < sf.Time2) m_workResult.lacktime += (sf.Time2 - outTime);
                    }
                    else if (sf.Type == 3) // 출근후 tm1부터 tm2 동안 ==> 퇴근만 조퇴처리
                    {
                        if (outTime < (inTime + sf.Time2)) m_workResult.lacktime += ((inTime + sf.Time2) - outTime);
                    }
                }
                else
                {
                    m_workResult.complete = 0; // 미완성
                }
            }
            else // 미완성
            {
                m_workResult.complete = 0; // 미완성
            }
        }

        // 먼저 해당 Shift 구간에 대한 출퇴근 기록 생성하고 나서 근무시간 계산함.
        private int CalculateShiftRangeShiftTime(ShiftDetail sf, int inTime, int outTime)
        {
            if (inTime == -1 || outTime == -1 || (outTime - inTime) <= 0) return 0; // 출퇴근 미완성시 처리없음

            int workTime = 0;
            // 해당 Shift Time Event 삽입
            if (sf.Work != 0) InsertShiftTimeEvent(sf, UWorkDefine.WE_SHIFT_TM1, UWorkDefine.WE_SHIFT_TM2, inTime, outTime);

            // 로컬변수 초기화
            int prevout = 0;	// 전날 퇴근(0:전날퇴근전, 1:전날퇴근후==>기록 유효함)
            int finout = 0;		// 출퇴근 구간 플레그(0:구간외, 1:구간내==>근무계산)
            int fshift = 0;		// Shift 구간 적용 플레그 (0:미적용, 1:구간내)
            int fexit = 0, fmout = 0; // 외출, 중간퇴근 구간 플레그(0:구간외, 1:구간내)
            int fex1 = 0, fex2 = 0, fex3 = 0, fex4 = 0, fex5 = 0; // 각 고정제외시간 구간 적용 플레그(0:미적용, 1:구간내)
            int shiftin = -1;	// Shift 근무 계산위한 시작시간(-1:계산중아님, 그외:계산시작시각)

            //int eVal;
            ushort eType, eTime;

            foreach (int item in m_lstEvent)
            {
                eType = (ushort)Common.HIWORD(item);
                eTime = (ushort)Common.LOWORD(item);

                switch (eType)
                {
                    case UWorkDefine.WE_PREVOUT:
                        prevout = 1; // 전날 퇴근 확인 ==> 이후 기록만 유효함.
                        break;
                    case UWorkDefine.WE_RANGE_IN: // 구간내 근무 시작
                        finout = 1; // 출퇴근 구간 시작
                        // 근무 계산 시작 조건맞으면
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
                        {
                            if (fshift == 1) // 이미 시작된 근무 진행시작
                            {
                                if (shiftin == -1) shiftin = eTime;
                            }
                        }
                        break;
                    case UWorkDefine.WE_RANGE_OUT: // 구간내 근무 종료
                        finout = 0; // 출퇴근 구간 종료
                        // 구간 종료 근무 계산 종료 처리
                        if (shiftin != -1)
                        {
                            workTime += (eTime - shiftin);
                            shiftin = -1;
                        }
                        break;
                    case UWorkDefine.WE_SHIFT_TM1: // Shift 시작
                        fshift = 1;
                        // 조건 맞으면 근무시간 계산진행
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
                        {
                            if (fshift == 1) // 이미 시작된 근무 진행시작
                            {
                                if (shiftin == -1) shiftin = eTime;
                            }
                        }
                        break;
                    case UWorkDefine.WE_SHIFT_TM2: // Shift 종료
                        fshift = 0;
                        // 근무 계산 종료 처리
                        if (shiftin != -1) { workTime += (eTime - shiftin); shiftin = -1; }
                        break;
                    case UWorkDefine.WE_EXCEPT_EXIT_TM1: // 기록제외(외출) 시작
                    case UWorkDefine.WE_EXCEPT_MOUT_TM1: // 기록제외(중퇴) 시작
                    case UWorkDefine.WE_EXCEPT1TM1: // 제외 1 시작
                    case UWorkDefine.WE_EXCEPT2TM1: // 제외 2 시작
                    case UWorkDefine.WE_EXCEPT3TM1: // 제외 3 시작
                    case UWorkDefine.WE_EXCEPT4TM1: // 제외 4 시작
                    case UWorkDefine.WE_EXCEPT5TM1: // 제외 5 시작
                        if (eType == UWorkDefine.WE_EXCEPT_EXIT_TM1) fexit = 1;
                        if (eType == UWorkDefine.WE_EXCEPT_MOUT_TM1) fmout = 1;
                        if (eType == UWorkDefine.WE_EXCEPT1TM1) fex1 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT2TM1) fex2 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT3TM1) fex3 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT4TM1) fex4 = 1;
                        if (eType == UWorkDefine.WE_EXCEPT5TM1) fex5 = 1;
                        // 진행중인 근무계산 무조건 중단(임시 중단)
                        if (shiftin != -1) { workTime += (eTime - shiftin); shiftin = -1; }
                        break;
                    case UWorkDefine.WE_EXCEPT_EXIT_TM2: // 기록제외(외출) 종료
                    case UWorkDefine.WE_EXCEPT_MOUT_TM2: // 기록제외(중퇴) 종료
                    case UWorkDefine.WE_EXCEPT1TM2: // 제외 1 종료
                    case UWorkDefine.WE_EXCEPT2TM2: // 제외 2 종료
                    case UWorkDefine.WE_EXCEPT3TM2: // 제외 3 종료
                    case UWorkDefine.WE_EXCEPT4TM2: // 제외 4 종료
                    case UWorkDefine.WE_EXCEPT5TM2: // 제외 5 종료
                        if (eType == UWorkDefine.WE_EXCEPT_EXIT_TM2) fexit = 0;
                        if (eType == UWorkDefine.WE_EXCEPT_MOUT_TM2) fmout = 0;
                        if (eType == UWorkDefine.WE_EXCEPT1TM2) fex1 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT2TM2) fex2 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT3TM2) fex3 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT4TM2) fex4 = 0;
                        if (eType == UWorkDefine.WE_EXCEPT5TM2) fex5 = 0;
                        // 조건 맞으면 계산중인 근무 다시 진행 처리
                        if (finout == 1 && fex1 == 0 && fex2 == 0 && fex3 == 0 && fex4 == 0 && fex5 == 0 && fexit == 0 && fmout == 0)
                        {
                            if (fshift == 1) // 이미 시작된 근무 진행시작
                            {
                                if (shiftin == -1) shiftin = eTime;
                            }
                        }
                        break;
                }
            }
            return workTime;
        }

        // 주어진 출퇴근 시간을 기준으로 근무시간만 재산정함(출퇴근 시간 수정시 근무시간 재처리함)
        public bool ProcWorkTimeForModify(EmployeeInfo pEI, string strDate, int inTime, int outTime)
        {
            bool bResult = true;
            m_employeeInfo = pEI;

            m_lstEvent.Clear();

            // 해당 사원의 근태 정보 얻기
            CodeName pCN = SystemConfig.WorkTypeInfo.GetCodeName(m_employeeInfo.cWork);
            if (pCN == null) // 해당 근태 없으면 미지정자로 처리
            {
                m_employeeInfo.cWork = Global.NONE_DEFINED;
                m_employeeInfo.nWork = ""; // 일단 이름 없이 처리 ==> 출력시 "미지정" 표시
            }

            if (m_employeeInfo.cWork == Global.NONE_DEFINED) // 근태 미지정자 처리
            {
                bResult = ProcessUndefinedWork(pEI, true);
                return bResult;
            }

            // 실제 근태 처리	
            m_workData = (WorkData)pCN.ExInfo;

            // 기준일 날짜계산==>날짜 순환하며 근태 처리 시행
            int step = Common.GetDiffDays(m_workData.BasicDay, strDate);
            step = step % m_workData.SpinCount;
            if (step < 0)
                step += m_workData.SpinCount;

            m_workResult.workDate = strDate; 	// 지정된 날짜만 처리함

            // 결과값 초기화
            ResetWorkResult();

            // Shift Data 얻기
            SetTodayShiftCode(m_employeeInfo.uid, m_workData, step);
            pCN = SystemConfig.WorkShiftInfo.GetCodeName(m_workResult.cShift);

            if (pCN != null)
            {
                m_workResult.nShift = pCN.Name;
                m_shiftData = (ShiftData)pCN.ExInfo;

                // 출퇴근 시각 셋팅
                if (!SetInOutTimeForModify(inTime, outTime)) return false;

                // 고정 Time Event 삽입(Except, Range)
                InsertExceptTimeEvent();

                // Shift 근무시간 계산(중간 제외시간 동시 처리)
                if (m_shiftData.MultiRange == 0)
                    CalculateSingleRangeShiftTime();
                else CalculateMultiRangeShiftTime(); // 다중 구간 근무계산(Shift 별로 계산함)

                // 각 근무시간 계산(ShiftTime.WorkTime)
                CalculateWorkTime();


                // 근무시간에 따른 지급금액 계산
                CalulateWorkMoney(m_employeeInfo);

                m_workResult.fmodify = 1; // 무조건 수정한것으로 기록

                // 근태 결과 Database에 기록
                if (!WriteWorkResult(m_employeeInfo, m_workResult, true)) return false;
            }

            // Free Event
            m_lstEvent.Clear();
            return bResult;
        }

        private void RemoveMultiRangeTimeEvent()
        {
            // 다중 출퇴근 구간과 관련된 삭제
            int eVal;
            short eType, eTime;

            int nOldPos = 0;
            //int nCount = m_lstEvent.Count;
            for (int i = m_lstEvent.Count; i <= 0; i--)
            {
                eVal = m_lstEvent[i];
                eType = (short)Common.HIWORD(eVal);
                eTime = (short)Common.LOWORD(eVal);

                // 출입기록은 하루씩 땡김(1440), 그외 이벤트 모두 삭제
                if (eType == UWorkDefine.WE_RANGE_IN || eType == UWorkDefine.WE_RANGE_OUT ||  // 구간 출퇴근
                    eType == UWorkDefine.WE_RANGE_TM1 || eType == UWorkDefine.WE_RANGE_TM2 || // 구간 범위
                    eType == UWorkDefine.WE_SHIFT_TM1 || eType == UWorkDefine.WE_SHIFT_TM2) // Shift 구간
                {
                    m_lstEvent.RemoveAt(i);
                    i = nOldPos;
                }
                nOldPos = i;
            }
        }

        private void CalculateWorkTime()
        {
            // 각 Shift 조건 처리
            m_sh1time = CompleteShiftTime(m_shiftData.SF1, m_sh1time);
            m_sh2time = CompleteShiftTime(m_shiftData.SF2, m_sh2time);
            m_sh3time = CompleteShiftTime(m_shiftData.SF3, m_sh3time);
            m_sh4time = CompleteShiftTime(m_shiftData.SF4, m_sh4time);
            m_sh5time = CompleteShiftTime(m_shiftData.SF5, m_sh5time);

            // 각 Shift 근무시간 WorkTime으로 전환
            ShiftTimeToWorkTime(m_shiftData.SF1, m_sh1tm1, m_sh1tm2, m_sh1time);
            ShiftTimeToWorkTime(m_shiftData.SF2, m_sh2tm1, m_sh2tm2, m_sh2time);
            ShiftTimeToWorkTime(m_shiftData.SF3, m_sh3tm1, m_sh3tm2, m_sh3time);
            ShiftTimeToWorkTime(m_shiftData.SF4, m_sh4tm1, m_sh4tm2, m_sh4time);
            ShiftTimeToWorkTime(m_shiftData.SF5, m_sh5tm1, m_sh5tm2, m_sh5time);

            // 각 근무시간 조건처리(할증 등) 후 근태시간완성
            m_workResult.wttime[0] = CompleteWorkTime(m_workData.WT1, m_workResult.wttime[0]);
            m_workResult.wttime[1] = CompleteWorkTime(m_workData.WT2, m_workResult.wttime[1]);
            m_workResult.wttime[2] = CompleteWorkTime(m_workData.WT3, m_workResult.wttime[2]);
            m_workResult.wttime[3] = CompleteWorkTime(m_workData.WT4, m_workResult.wttime[3]);
            m_workResult.wttime[4] = CompleteWorkTime(m_workData.WT5, m_workResult.wttime[4]);
            m_workResult.wttime[5] = CompleteWorkTime(m_workData.WT6, m_workResult.wttime[5]);
        }

        private int CompleteShiftTime(ShiftDetail sf, int shTime)
        {
            int tm;
            // 시간 단위 처리
            if (sf.Unit == 1) { tm = (shTime / 10) * 10; }// 10분 버림
            else if (sf.Unit == 2) { tm = shTime + 5; tm = (tm / 10) * 10; }// 10분 반올림
            else if (sf.Unit == 3) { tm = (shTime / 30) * 30; }// 30분 버림
            else if (sf.Unit == 4) { tm = shTime + 15; tm = (tm / 30) * 30; }// 30분 반올림
            else if (sf.Unit == 5) { tm = (shTime / 60) * 60; }// 60분 버림
            else if (sf.Unit == 6) { tm = shTime + 30; tm = (tm / 60) * 60; }// 60분 반올림
            else if (sf.Unit == 7) { tm = (shTime / 15) * 15; }// 15분 버림
            else if (sf.Unit == 8) { tm = shTime + 7; tm = (tm / 15) * 15; }// 15분 반올림
            else { tm = shTime; }// 분처리

            // 최소. 최대 처리
            if (tm < sf.Min) tm = 0; // 최소값 처리
            if (tm > sf.Max) tm = sf.Max; // 최대값 처리
            tm = (int)(tm * ((double)sf.Rate / 100.0)); // 할증 처리
            return tm;
        }

        private void ShiftTimeToWorkTime(ShiftDetail sf, int shIn, int shOut, int shTime)
        {
            int lateTime, lackTime;
            switch (sf.Work)
            {
                case 0: // 미지정
                    break;
                case 1: // WorkTime1
                    if (m_workResult.wtin[0] == -1) m_workResult.wtin[0] = shIn;		// 없으면 무조건 넣고
                    else m_workResult.wtin[0] = Math.Min(m_workResult.wtin[0], shIn);	// 있으면 먼저값 적용
                    if (m_workResult.wtout[0] == -1) m_workResult.wtout[0] = shOut;	// 없으면 무조건 넣고
                    else m_workResult.wtout[0] = Math.Max(m_workResult.wtout[0], shOut);	// 있으면 나중값 적용 
                    m_workResult.wttime[0] += shTime;
                    if (sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
                    {
                        if (shIn != -1) // 출근처리
                        {
                            lateTime = shIn - sf.Time1;
                            if (lateTime > 0) m_workResult.wtlate[0] += lateTime;
                        }
                        if (shOut != -1) // 퇴근처리
                        {
                            lackTime = sf.Time2 - shOut;
                            if (lackTime > 0) m_workResult.wtlack[0] += lackTime;
                        }
                    }
                    break;
                case 2: // WorkTime2
                    if (m_workResult.wtin[1] == -1) m_workResult.wtin[1] = shIn;		// 없으면 무조건 넣고
                    else m_workResult.wtin[1] = Math.Min(m_workResult.wtin[1], shIn);	// 있으면 먼저값 적용
                    if (m_workResult.wtout[1] == -1) m_workResult.wtout[1] = shOut;	// 없으면 무조건 넣고
                    else m_workResult.wtout[1] = Math.Max(m_workResult.wtout[1], shOut);	// 있으면 나중값 적용 
                    m_workResult.wttime[1] += shTime;
                    if (sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
                    {
                        if (shIn != -1) // 출근처리
                        {
                            lateTime = shIn - sf.Time1;
                            if (lateTime > 0) m_workResult.wtlate[1] += lateTime;
                        }
                        if (shOut != -1) // 퇴근처리
                        {
                            lackTime = sf.Time2 - shOut;
                            if (lackTime > 0) m_workResult.wtlack[1] += lackTime;
                        }
                    }
                    break;
                case 3: // WorkTime3
                    if (m_workResult.wtin[2] == -1) m_workResult.wtin[2] = shIn;		// 없으면 무조건 넣고
                    else m_workResult.wtin[2] = Math.Min(m_workResult.wtin[2], shIn);	// 있으면 먼저값 적용
                    if (m_workResult.wtout[2] == -1) m_workResult.wtout[2] = shOut;	// 없으면 무조건 넣고
                    else m_workResult.wtout[2] = Math.Max(m_workResult.wtout[2], shOut);	// 있으면 나중값 적용 
                    m_workResult.wttime[2] += shTime;
                    if (sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
                    {
                        if (shIn != -1) // 출근처리
                        {
                            lateTime = shIn - sf.Time1;
                            if (lateTime > 0) m_workResult.wtlate[2] += lateTime;
                        }
                        if (shOut != -1) // 퇴근처리
                        {
                            lackTime = sf.Time2 - shOut;
                            if (lackTime > 0) m_workResult.wtlack[2] += lackTime;
                        }
                    }
                    break;
                case 4: // WorkTime4
                    if (m_workResult.wtin[3] == -1) m_workResult.wtin[3] = shIn;		// 없으면 무조건 넣고
                    else m_workResult.wtin[3] = Math.Min(m_workResult.wtin[3], shIn);	// 있으면 먼저값 적용
                    if (m_workResult.wtout[3] == -1) m_workResult.wtout[3] = shOut;	// 없으면 무조건 넣고
                    else m_workResult.wtout[3] = Math.Max(m_workResult.wtout[3], shOut);	// 있으면 나중값 적용 
                    m_workResult.wttime[3] += shTime;
                    if (sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
                    {
                        if (shIn != -1) // 출근처리
                        {
                            lateTime = shIn - sf.Time1;
                            if (lateTime > 0) m_workResult.wtlate[3] += lateTime;
                        }
                        if (shOut != -1) // 퇴근처리
                        {
                            lackTime = sf.Time2 - shOut;
                            if (lackTime > 0) m_workResult.wtlack[3] += lackTime;
                        }
                    }
                    break;
                case 5: // WorkTime5
                    if (m_workResult.wtin[4] == -1) m_workResult.wtin[4] = shIn;		// 없으면 무조건 넣고
                    else m_workResult.wtin[4] = Math.Min(m_workResult.wtin[4], shIn);	// 있으면 먼저값 적용
                    if (m_workResult.wtout[4] == -1) m_workResult.wtout[4] = shOut;	// 없으면 무조건 넣고
                    else m_workResult.wtout[4] = Math.Max(m_workResult.wtout[4], shOut);	// 있으면 나중값 적용 
                    m_workResult.wttime[4] += shTime;
                    if (sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
                    {
                        if (shIn != -1) // 출근처리
                        {
                            lateTime = shIn - sf.Time1;
                            if (lateTime > 0) m_workResult.wtlate[4] += lateTime;
                        }
                        if (shOut != -1) // 퇴근처리
                        {
                            lackTime = sf.Time2 - shOut;
                            if (lackTime > 0) m_workResult.wtlack[4] += lackTime;
                        }
                    }
                    break;
                case 6: // WorkTime6
                    if (m_workResult.wtin[5] == -1) m_workResult.wtin[5] = shIn;		// 없으면 무조건 넣고
                    else m_workResult.wtin[5] = Math.Min(m_workResult.wtin[5], shIn);	// 있으면 먼저값 적용
                    if (m_workResult.wtout[5] == -1) m_workResult.wtout[5] = shOut;	// 없으면 무조건 넣고
                    else m_workResult.wtout[5] = Math.Max(m_workResult.wtout[5], shOut);	// 있으면 나중값 적용 
                    m_workResult.wttime[5] += shTime;
                    if (sf.Type == 1) // 고정 구간 Shift인 경우는 지각/조퇴 시간 체크
                    {
                        if (shIn != -1) // 출근처리
                        {
                            lateTime = shIn - sf.Time1;
                            if (lateTime > 0) m_workResult.wtlate[5] += lateTime;
                        }
                        if (shOut != -1) // 퇴근처리
                        {
                            lackTime = sf.Time2 - shOut;
                            if (lackTime > 0) m_workResult.wtlack[5] += lackTime;
                        }
                    }
                    break;
            }
            return;
        }

        private int CompleteWorkTime(WorkTimeDetail wd, int wTime)
        {
            int tm;
            // 시간 단위 처리
            if (wd.Unit == 1) { tm = (wTime / 10) * 10; }// 10분 버림
            else if (wd.Unit == 2) { tm = wTime + 5; tm = (tm / 10) * 10; }// 10분 반올림
            else if (wd.Unit == 3) { tm = (wTime / 30) * 30; }// 30분 버림
            else if (wd.Unit == 4) { tm = wTime + 15; tm = (tm / 30) * 30; }// 30분 반올림
            else if (wd.Unit == 5) { tm = (wTime / 60) * 60; }// 60분 버림
            else if (wd.Unit == 6) { tm = wTime + 30; tm = (tm / 60) * 60; }// 60분 반올림
            else if (wd.Unit == 7) { tm = (wTime / 15) * 15; }// 15분 버림
            else if (wd.Unit == 8) { tm = wTime + 7; tm = (tm / 15) * 15; }// 15분 반올림
            else { tm = wTime; }// 분처리

            // 추가, 공제처리
            if (tm >= wd.AddCondi) tm += wd.AddTime;
            if (tm >= wd.DelCondi) tm -= wd.DelTime;
            if (tm < 0) tm = 0;

            // 최소. 최대 처리
            if (tm < wd.Min) tm = 0; // 최소 처리
            if (tm > wd.Max) tm = wd.Max; // 최대 처리
            tm = (int)(tm * ((double)wd.Rate / 100.0)); // 할증 처리
            return tm;
        }

        private void ResetWorkSummary()
        {
            m_workSummary.sumDate = "00000000";
            m_workSummary.period1 = "00000000";
            m_workSummary.period2 = "00000000";
            m_workSummary.latetime = 0;
            m_workSummary.lacktime = 0;
            m_workSummary.st1late = m_workSummary.st1lack = m_workSummary.st1time = 0;
            m_workSummary.st2late = m_workSummary.st2lack = m_workSummary.st2time = 0;
            m_workSummary.st3late = m_workSummary.st3lack = m_workSummary.st3time = 0;
            m_workSummary.st4late = m_workSummary.st4lack = m_workSummary.st4time = 0;
            m_workSummary.st5late = m_workSummary.st5lack = m_workSummary.st5time = 0;
            m_workSummary.st6late = m_workSummary.st6lack = m_workSummary.st6time = 0;
            m_workSummary.paymoney = 0;
            m_workSummary.fmodify = 0;
            m_workSummary.remark = "";
        }

        private void CalulateWorkMoney(EmployeeInfo pei)
        {
            CodeName pCN = SystemConfig.WorkMoneyInfo.GetCodeName(pei.cMoney);
            if (pCN == null || pei.cMoney == Global.NONE_DEFINED) return;

            long nMinUnit;
            MoneyInfo pmi = (MoneyInfo)pCN.ExInfo;
            if (pmi.PayUnit == 1) nMinUnit = 30; // 30분급
            else if (pmi.PayUnit == 2) nMinUnit = 15; // 15분급
            else if (pmi.PayUnit == 3) nMinUnit = 10; // 10분급
            else if (pmi.PayUnit == 4) nMinUnit = 1; // 1분급

            else nMinUnit = 60; // 60분급(시간급)

            m_workResult.paymoney = 0;
            m_workResult.paymoney += (m_workResult.wttime[0] / nMinUnit) * pmi.WT1;
            m_workResult.paymoney += (m_workResult.wttime[1] / nMinUnit) * pmi.WT2;
            m_workResult.paymoney += (m_workResult.wttime[2] / nMinUnit) * pmi.WT3;
            m_workResult.paymoney += (m_workResult.wttime[3] / nMinUnit) * pmi.WT4;
            m_workResult.paymoney += (m_workResult.wttime[4] / nMinUnit) * pmi.WT5;
            m_workResult.paymoney += (m_workResult.wttime[5] / nMinUnit) * pmi.WT6;
        }

        private void ArrangeTimeEvent()
        {
            // 전날 퇴근 이벤트 삭제
            m_lstEvent.RemoveAt(0);

            ushort eType, eTime;
            int nCount = m_lstEvent.Count;

            for (int i = nCount - 1; i >= 0; i--)
            {
                int eVal = m_lstEvent[i];
                eType = (ushort)Common.HIWORD(eVal);
                eTime = (ushort)Common.LOWORD(eVal);

                if (eTime < 1440) // 이전날짜 것 삭제
                {
                    m_lstEvent.RemoveAt(i);
                }
                else
                {
                    // 출입기록은 하루씩 땡김(1440), 그외 이벤트 모두 삭제
                    if (eType == UWorkDefine.WE_ENTER1 || eType == UWorkDefine.WE_ENTER2 || eType == UWorkDefine.WE_ENTER3 || eType == UWorkDefine.WE_ENTER4 || eType == UWorkDefine.WE_ENTER5)
                    {
                        eTime -= 1440;
                        m_lstEvent[i] = Common.MAKELONG(eTime, eType);
                    }
                    else // 출입 기록외는 모두 삭제
                    {
                        m_lstEvent.RemoveAt(i);
                    }
                }
            }
        }

        // 출퇴근 시각 설정(출퇴근 수정시만 적용)
        bool SetInOutTimeForModify(int inTime, int outTime)
        {
            bool bResult = true;

            m_workResult.intime = inTime;
            m_workResult.outtime = outTime;

            bool bEnterFlag = false; // 일단 결근으로 시작
            if (m_workResult.intime != -1 || m_workResult.outtime != -1) bEnterFlag = true; // 출근 기록 있음

            // 출입흔적있으면 출퇴근 자동 처리 시행(결근시는 제외)
            if (bEnterFlag && m_shiftData.AutoInTime != -1)
            {
                if (m_workResult.intime == -1 || m_workResult.intime > m_shiftData.AutoInTime) m_workResult.intime = m_shiftData.AutoInTime;
            }
            if (bEnterFlag && m_shiftData.AutoOutTime != -1)
            {
                if (m_workResult.outtime == -1 || m_workResult.outtime < m_shiftData.AutoOutTime) m_workResult.outtime = m_shiftData.AutoOutTime;
            }

            // 출퇴근 시간 계산
            if (m_workResult.intime != -1 && m_workResult.outtime != -1) // 정상 출,퇴근
            {
                if (m_workResult.outtime > m_workResult.intime)
                {
                    m_workResult.complete = 1; // 완성
                    m_workResult.workState = 1; // 정상근무
                }
                else
                {
                    m_workResult.complete = 0; // 미완성
                    m_workResult.workState = 0; // 무시
                }
                // 지각 & 조퇴 처리
                if (m_shiftData.LateTime > -1 && m_workResult.intime > m_shiftData.LateTime) // 지각 처리
                {
                    m_workResult.latetime = m_workResult.intime - m_shiftData.LateTime;
                }
                if (m_shiftData.LackTime > -1 && m_workResult.outtime < m_shiftData.LackTime) // 조퇴 처리
                {
                    m_workResult.lacktime = m_shiftData.LackTime - m_workResult.outtime;
                }
            }
            else if (m_workResult.intime == -1 && m_workResult.outtime == -1) // 결근(출,퇴근 부재)
            {
                m_workResult.complete = 1; // 완성
                if (m_shiftData.IgnoreAbsent == 0) m_workResult.workState = 2; // 결근처리
                else m_workResult.workState = 0; //결근 무시
            }
            else //하나라도 -1이면 비정상 처리
            {
                m_workResult.complete = 0; // 미완성
                m_workResult.workState = 0; // 무시
            }

            // 출퇴근 시각 이벤트 삽입
            if (m_workResult.intime != -1) InsertPrevTimeEvent(UWorkDefine.WE_WORKIN, (ushort)m_workResult.intime); // 제일앞에 삽입
            if (m_workResult.outtime != -1) InsertNextTimeEvent(UWorkDefine.WE_WORKOUT, (ushort)m_workResult.outtime); // 제일뒤에 삽입

            return true;
        }

    }
}
