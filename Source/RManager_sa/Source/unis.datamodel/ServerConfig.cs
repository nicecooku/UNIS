using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class ServerConfig
    {
        /// <summary>
        /// Master Password
        /// </summary>
        public string MasterPwd;

        /// <summary>
        /// 기본 정보
        /// </summary>
        public ServerGeneralConfig Gerneral { get; set; }
        /// <summary>
        /// 지문 정보
        /// </summary>
        public FingerPrintConfig FingerPrint { get; set; }
        /// <summary>
        /// 긴급 상황 
        /// </summary>
        public EmergencyConfig Emergency { get; set; }
        /// <summary>
        /// 근태 옵션
        /// </summary>
        public TimeAttendance TNA { get; set; }
        /// <summary>
        /// 필수 항목
        /// </summary>
        public NecessityFieldConfig NecessityField { get; set; }


        /// <summary>
        /// 단말기 ID 자릿수
        /// </summary>
        public int tidCipher;
        /// <summary>
        /// 사용자 ID 자릿수
        /// </summary>
        public int uidCipher;
        /// <summary>
        /// 고유번호 자릿수
        /// </summary>
        public int uniqueCipher;

        //public int CaptureQulity;		// 지문 센서 Capture Qulity 0:기본값(50) 사용, 1~100의 값         

        public int NvrLivePort;
        public int NvrSearchPort;

    }

    public class ServerGeneralConfig
    {
        /// <summary>
        /// 고유번호 생성방식(0:별도, 1:UID 동일하게 사용)
        /// </summary>
        public int uniquetype;
        /// <summary>
        /// 자동다운로드 방식(0:수동, 1:자동)
        /// </summary>
        public int autodown;
        /// <summary>
        /// 자동 동기화 시 단말기 연결 유무에 따라 다운로드 생성 (0:단말된 단말기 Command 생성, 1:단절된 단말기 Command 생성하지 않음)
        /// </summary>
        public int autoSynUserOnlyConnTerminal;
        /// <summary>
        /// Download Time([0]:Hour, [1]:Min)
        /// </summary>
        public byte[] downtime;
        /// <summary>
        /// 인증결과 자동 업로드 방식(0:수동, 1:자동)
        /// </summary>
        public int autoup;
        /// <summary>
        /// Terminal socket port
        /// </summary>
        public int tSockPort;
        /// <summary>
        /// 단말기 폴링 타임
        /// </summary>
        public int polltime;
        /// <summary>
        /// Min Visitor ID
        /// </summary>
        public int minVid;
        /// <summary>
        /// Max Visitor ID
        /// </summary>
        public int maxVid;
        /// <summary>
        /// Vid 범위 사용 유무
        /// </summary>
        public int useVid;
        /// <summary>
        /// 로그 저장 방식(0:모든로그 저장, 1:인증성공만 저장)
        /// </summary>
        public int savemode;
        /// <summary>
        /// 정상 출입문 이벤트(열림/닫힘) 처리(0:저장안함, 1:저장함)
        /// </summary>
        public int doorevent;
        /// <summary>
        /// 외부 전송시 사진 정보 보냄(0:안보냄, 1:보냄)
        /// </summary>
        public int transPicture;
        /// <summary>
        /// 사진 로그 저장 경로
        /// </summary>
        public string picturepath;
        /// <summary>
        /// 사진(Jpeg) 로그 저장 경로
        /// </summary>
        public string picturepath2;
        /// <summary>
        /// 단말기 사용자 업로드 시 덮어쓰기
        /// </summary>
        public int IsUserOverwrite;
        /// <summary>
        /// 블랙리스트 관리유무(0:관리안함, 1:관리함)
        /// </summary>
        public int blacklist;
        /// <summary>
        /// 인증 로그 보관 일수(0..5000)
        /// </summary>
        public int accesslogdays;
        /// <summary>
        /// 이벤트 로그 보관 일수(0..5000)
        /// </summary>
        public int eventlogdays;
        /// <summary>
        /// 단말기 명령 보관 일수(0..5000)
        /// </summary>
        public int cmddowndays;
        /// <summary>
        /// 자료 입출력시 인증매체 포함유무(0:미포함, 1:포함)
        /// </summary>
        public int authdata;
        /// <summary>
        /// 이중인증 방지시간(초단위)
        /// </summary>
        public int blockingTime;
        /// <summary>
        /// 암호화된 패킷 사용(0:사용안함, 1:사용함)
        /// </summary>
        public int encryptedPacket;
        /// <summary>
        /// 암호화된 사용자 정보 사용(0:사용안함, 1:사용함)
        /// 마스터비밀번호: SHA256 사용자정보:SEED
        /// </summary>
        public int encryptedUserinfo;
        /// <summary>
        /// 관리자 출입통제 권한제한 사용 유무(0:제한없음, 1:제한있음)
        /// </summary>
        public int adminRestrict;
        /// <summary>
        /// 출입그룹미지정자(NONE_DEFINED) 사용자는 출입불가(기존 : 미지정자 출입허용)
        /// </summary>
        public int defNotAccess;
        /// <summary>
        /// 서버에서 사용하는 언어 (이메일 등)
        /// </summary>
        public int Language;
        /// <summary>
        /// 메인 로고 사진 데이터
        /// </summary>
        public byte[] MainLogoData;

        /// <summary>
        /// Unique ID로 관리자 로그인 (true: Unique로, false: UID로)
        /// </summary>
        public int LoginAsUniqueID;

        ///// <summary>
        ///// 서버 얼굴인증
        ///// </summary>
        //public int FaceServerAuth;
        //public string FaceSerial;

        //#Elevator
        /// <summary>
        /// 엘이베이터 연동 관련 지하층 설정 정보
        /// </summary>
        public int BasementFloorCount;

        /// <summary>
        /// 엘이베이터 연동 관련 지상층 설정 정보
        /// </summary>
        public int GroundFloorCount;
        
        //~#Elevator

        public Image GetLogoImage()
        {
            if (MainLogoData == null || MainLogoData.Length == 0)
                return null;

            byte[] bArrPicture = MainLogoData;
            int i = 0;
            byte[] bArrLen = new byte[4];
            for (i = 0; i < 4; i++)
            {
                bArrLen[i] = bArrPicture[i];
            }
            int nLen = BitConverter.ToInt32(bArrLen, 0);
            if (nLen < 1) return null;

            byte[] bimgArr = new byte[nLen];

            for (i = 0; i < bimgArr.Length; i++)
            {
                bimgArr[i] = bArrPicture[i + 4];
            }
            if (bimgArr.Length > 0)
            {
                MemoryStream ms = new MemoryStream(bimgArr);
                Bitmap nimg = new Bitmap(ms);
                return nimg;
            }

            return null;
        }
    }

    public class FingerPrintConfig
    {
        /// <summary>
        /// 유사지문 등록 허용함(0:허용안함, 1:허용함)
        /// </summary>
        public int regSameFp;
        /// <summary>
        /// 유사지문 체크 인증레벨(1..9)
        /// </summary>
        public int levelSameFp;
        /// <summary>
        /// 지문등록 최대 개수(1..10  *기본 3)
        /// </summary>
        public int regFpNum;

        /// <summary>
        /// 단말기로 다운로드하는 지문 최대 개수(기본 10개)
        /// </summary>
        public int downFpNum;
        /// <summary>
        /// 다말기로 다운로드 되는 지문 순위
        /// </summary>
        public string fingerOrder;

        /// <summary>
        /// 사원용 최대 지문 등록갯수 입력채움(*0:아님, 1:채움)
        /// </summary>
        public int fillFingerEmploye;

        /// <summary>
        /// 지문 템플릿 포맷
        /// </summary>
        public int TemplateFormat;
        /// <summary>
        /// (사용 안함)
        /// </summary>
        public int FingerFormat;

        /// <summary>
        /// 인증 성공한 지문 이미지 저장
        /// </summary>
        public int IsAuthorizedFingerSave;
        /// <summary>
        /// 인증 실패한 지문 이미지 저장
        /// </summary>
        public int IsUnAuthorizedFingerSave;
        /// <summary>
        /// 지문 이미지 저장 경로
        /// </summary>
        public string FingerPath;

        /// <summary>
        /// 지문 센서 Capture Qulity 0:기본값(50) 사용, 1~100의 값
        /// </summary>
        public int CaptureQulity;

        public int DeviceID;
        public bool InitFastSearch;

        public int EnrollUserID;

        /// <summary>
        /// 지문으로 사용자 검색, 0:사용안함,1:사용자 찾기에 지문 찾기 활성화
        /// </summary>
        public int FindUserByFP;

        public int LiveDetectLevel;
    }

    public class EmergencyConfig
    {
        // 긴급 상황 정보
        public int fireRange;
        public int fireOpen;
        public int fireAlarm;
        public int fireFinish;
        public int panicRange;
        public int panicOpen;
        public int panicAlarm;
        public int panicFinish;
        public int crisisRange;
        public int crisisOpen;
        public int crisisAlarm;
        public int crisisFinish;
        public int panicDuress;
        public int mcpAlarm;
    }

    public class TimeAttendance
    {// 근태 관련 Config
        /// <summary>
        /// 금액 표시 소숫점 자리수
        /// </summary>
        public int moneyDigit;
        /// <summary>
        /// 시간 표시 형태(0:시분형태, 1:숫자형태)
        /// </summary>
        public int timeShape;
        /// <summary>
        /// 시간 숫자 표시 분자리수(1~4) * 0:시간표시 시분형태
        /// </summary>
        public int minuteDigit;
        /// <summary>
        /// 집계 단위(0:월단위, 1:1주단위, 2:2주단위, 3:수동)
        /// </summary>
        public int sumPeriodType;
        /// <summary>
        /// 집계 시작일(월단위:일자, 주단위:요일-1:일요일, 7:토요일)
        /// </summary>
        public int sumStartDay;
        /// <summary>
        /// 자동근태 처리시각(-1:없음, 0~4320:처리함 ==> +:금일 어제 근태 처리함. -:금일 내일 근태 처리함(??))
        /// </summary>
        public int autoExecTime;
        /// <summary>
        /// 마지막 근태 처리일(YYYYMMDD)
        /// </summary>
        public string wLastResultDate;
        /// <summary>
        /// 마지막 집계 처리일(YYYYMMDD)
        /// </summary>
        public string wLastSumDate;
        /// <summary>
        /// 마지막 집계 처리주(주단위 집계에서만 유효)
        /// </summary>
        public int wLastSumWeek;

        //근태 Neis 연동설정
        /// <summary>
        /// Neis  사용여부
        /// </summary>
        public int nNeisUsed;		
		/// <summary>
        /// Neis 파일 저장 경로
		/// </summary>
        public string NeisSavePath;
        /// <summary>
        /// 새올 사용여부
        /// </summary>
        public int nSaeAllUsed;
        /// </summary>
        /// 시도행정 사용여부 - 191209 otk
        /// </summary>
        public int nSidoUsed;
        /// </summary>
        /// 시도행정 저장 경로 - 191209 otk
        /// </summary>
        public string SidoSavePath;

        // 주간 52시간 처리 관련 옵션
        public int nStartWeekDay;   // 주단위 집계 시작일(0:일, 1월.. 6:토)
        public int nAlarmWeekTotal;  // 주간 전체근무 경고시간(모든 근무시간 합계)
        public int nAlarmWeekExtra;  // 주간 초과근무 경고시간(조기, 연장, 야간, 휴일 합계)
    }

    public class NecessityFieldConfig
    {
        public NeedsField[] Employee;
        public NeedsField[] Visitor;
        public NeedsField[] Terminal;

        public int nfCntEmploye;
        public int nfCntVisitor;
        public int nfCntTerminal;

    }

    public class NeedsField
    {
        public string Title;
        public bool Default;
        public bool Necessify;
    }  

}
