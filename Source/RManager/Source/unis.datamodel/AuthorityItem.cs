using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class AuthorityItem
    {
        /// <summary>
        /// 0:부서, 1:사업장, 2:전체
        /// </summary>
        public int mgrScope;

        /// <summary>
        /// 모니터링 관리
        /// </summary>
        public bool MonitorMgr;
        /// <summary>
        /// 원격 관리자 모니터링
        /// </summary>
        public bool Monitor_client;
        /// <summary>
        /// 단말기 상태 모니터링
        /// </summary>
        public bool Monitor_terminal;
        /// <summary>
        /// 인증 기록 리스트 모니터링
        /// </summary>
        public bool Monitor_authLog;
        /// <summary>
        /// 이벤트 리스트 모니터링
        /// </summary>
        public bool Monitor_event;
        /// <summary>
        /// 단말기 관리
        /// </summary>
        public bool TerminalMgr;
        /// <summary>
        /// 단말기 추가
        /// </summary>
        public bool Terminal_add;
        /// <summary>
        /// 단말기 수정
        /// </summary>
        public bool Terminal_mod;
        /// <summary>
        /// 단말기 삭제
        /// </summary>
        public bool Terminal_del;
        /// <summary>
        /// 펌웨어 전송
        /// </summary>
        public bool Terminal_upgrade;
        /// <summary>
        /// 단말기 옵션 설정
        /// </summary>
        public bool Terminal_option;
        /// <summary>
        /// 단말기 관리자 지정
        /// </summary>
        public bool Terminal_admin;
        /// <summary>
        /// 단말기로 설정 파일 전송
        /// </summary>
        public bool Terminal_sendfile;
        /// <summary>
        /// 사원 관리
        /// </summary>
        public bool EmployeeMgr;
        /// <summary>
        /// 사원 추가
        /// </summary>
        public bool Emp_add;
        /// <summary>
        /// 사원 수정
        /// </summary>
        public bool Emp_mod;
        /// <summary>
        /// 사원 삭제
        /// </summary>
        public bool Emp_del;
        /// <summary>
        /// 사원 단말로 전송
        /// </summary>
        public bool Emp_send;
        /// <summary>
        /// 단말기 사용자 관리
        /// </summary>
        public bool Emp_terminalMgm;
        /// <summary>
        /// 관리자 설정 권한
        /// </summary>
        public bool Emp_regAdmin;
        /// <summary>
        /// 방문객 관리
        /// </summary>
        public bool VisitorMgr;
        /// <summary>
        /// 방문객 추가
        /// </summary>
        public bool Visitor_add;
        /// <summary>
        /// 방문객 수정
        /// </summary>
        public bool Visitor_mod;
        /// <summary>
        /// 방문객 삭제
        /// </summary>
        public bool Visitor_del;
        /// <summary>
        /// 블랙리스트 관리
        /// </summary>
        public bool BlacklistMgr;
        /// <summary>
        /// 블랙리스트 전환
        /// </summary>
        public bool Blacklist_change;
        /// <summary>
        /// 블랙리스트 해제
        /// </summary>
        public bool Blacklist_release;
        /// <summary>
        /// 블랙리스트 삭제
        /// </summary>
        public bool Blacklist_del;
        /// <summary>
        /// 블랙리스트 수정
        /// </summary>
        public bool Blacklist_mod;
        /// <summary>
        /// 출입통제 관리
        /// </summary>
        public bool AccessMgr;
        /// <summary>
        /// 출입통제 설정
        /// </summary>
        public bool Access_set;
        /// <summary>
        /// 위치 형상화 관리
        /// </summary>
        public bool MapMgr;
        /// <summary>
        /// 위치 형상화 설정
        /// </summary>
        public bool Map_set;
        /// <summary>
        /// 근태 관리
        /// </summary>
        public bool TNAMgr;
        /// <summary>
        /// 근태 설정
        /// </summary>
        public bool Tna_set;
        /// <summary>
        /// 특별 근무 지정
        /// </summary>
        public bool Tna_special;
        /// <summary>
        /// 근태 관리
        /// </summary>
        public bool Tna_work;
        /// <summary>
        /// 근무 현황 조회
        /// </summary>
        public bool Tna_outWorkState;
        /// <summary>
        /// 제외 기록 조회
        /// </summary>
        public bool Tna_outExceptRecord;
        /// <summary>
        /// 근태 집계 관리
        /// </summary>
        public bool Tna_summary;
        /// <summary>
        /// 근태 결과 전송
        /// </summary>
        public bool Tna_sendResult;
        /// <summary>
        /// 근태 자료 삭제
        /// </summary>
        public bool Tna_delData;
        /// <summary>
        /// 식수 관리
        /// </summary>
        public bool MealMgr;
        /// <summary>
        /// 식수 기록 조회
        /// </summary>
        public bool Meal_outRecord;
        /// <summary>
        /// 식수 기록 삭제
        /// </summary>
        public bool Meal_delData;
        /// <summary>
        /// 부서별 식수 조회
        /// </summary>
        public bool Meal_outDept;
        /// <summary>
        /// 개인별 식수 조회
        /// </summary>
        public bool Meal_outPerson;
        /// <summary>
        /// 식수 설정
        /// </summary>
        public bool Meal_set;
        /// <summary>
        /// 로그 관리
        /// </summary>
        public bool LogMgr;
        /// <summary>
        /// 인증 기록 조회
        /// </summary>
        public bool Log_outRecord;
        /// <summary>
        /// 인증 기록 삭제
        /// </summary>
        public bool Log_delRecord;
        /// <summary>
        /// 데이터 백업
        /// </summary>
        public bool DataBackup;
        /// <summary>
        /// 환경 설정 관리
        /// </summary>
        public bool SetMgr;
        /// <summary>
        /// 로컬 환경 설정
        /// </summary>
        public bool Set_local;
        /// <summary>
        /// 서버 환경 설정
        /// </summary>
        public bool Set_server;
        /// <summary>
        /// 비밀번호 설정
        /// </summary>
        public bool Set_pwd;
        /// <summary>
        /// 메일 설정
        /// </summary>
        public bool Set_mail;
        /// <summary>
        /// 근태 옵션 설정
        /// </summary>
        public bool Set_work;
        /// <summary>
        /// 기타 옵션 설정
        /// </summary>
        public bool Set_etc;
        // 기타       
        /// <summary>
        /// 기준 정보 관리
        /// </summary>
        public bool RegInfo;
    }



    //public class AuthorityItem
    //{
    //    // Mgr Scope

    //    /// <summary>
    //    /// 0:부서, 1:사업장, 2:전체
    //    /// </summary>
    //    public int mgrScope; 
    //    // Mgr Config
    //    public bool setLocal;
    //    public bool regInfo;
    //    public bool dataBackup;
    //    // Mgr Access(사업장 이상 권한자만 허용)
    //    public bool mgrTerminal;
    //    public bool regControl;
    //    public bool delControl;
    //    public bool setShutdown;
    //    // Mgr USer
    //    public bool regAdmin;
    //    public bool modAdmin;
    //    public bool regEmploye;
    //    public bool modEmploye;
    //    public bool outEmploye;
    //    public bool regVisitor;
    //    public bool outVisitor;
    //    // Mgr Blacklist
    //    public bool chgBlacklist;
    //    public bool relBlacklist;
    //    public bool modBlacklist;
    //    public bool delBlacklist;
    //    // Mgr Work
    //    public bool regMoney;
    //    public bool regWork;
    //    public bool setWork;
    //    public bool modWork;
    //    // Mgr Meal
    //    public bool regMeal;
    //    public bool setMeal;
    //    public bool modMeal;
    //    // Mgr Delete
    //    public bool delResult;	// Log
    //    public bool delWork;
    //    public bool delMeal;
    //    // Customized Feature
    //    public bool customized;
    //    // 환경 설정
    //    public bool setServer;
    //    public bool setPwd;
    //    public bool setMail;
    //    public bool setWorkOption;
    //    public bool setEtc;
    //}
}
