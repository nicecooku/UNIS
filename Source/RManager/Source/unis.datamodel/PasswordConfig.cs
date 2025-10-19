using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class PasswordConfig
    {
        /// <summary>
        /// 비밀번호 최소 길이
        /// </summary>
        public  int nLengthMin { get; set; }		
        /// <summary>
        /// 비밀번호 최대 길이
        /// </summary>
        public  int nLengthMax { get; set; }		// 
        /// <summary>
        /// 비밀번호 사용 가능 일 수 (0 이면 제한 없음)
        /// </summary>
        public  int nDayLimit { get; set; }			// 
        /// <summary>
        /// 과거 비밀번호 사용불가 'Y', 'N'
        /// </summary>
        public  string szNotAllowOldPW { get; set; }	// ]
        /// <summary>
        /// 비밀번호 인증 실패 횟수
        /// </summary>
        public  int nWrongLimit { get; set; }			// 
        /// <summary>
        /// 연속문자 사용불가 
        /// </summary>
        public string szNotAllowDupChar { get; set; }	// 
        /// <summary>
        /// 최초 로그온할 때 비밀번호 변경
        /// </summary>
        public string szFirstChgPW { get; set; }		// 
        /// <summary>
        /// 대소문자 구분안함
        /// </summary>
        public string szUpperLowerSame { get; set; }	// 
        /// <summary>
        /// ID와 동일 비밀번호 불가
        /// </summary>
        public string szNotAllowSameID { get; set; }	//
        /// <summary>
        /// 비밀번호 생성 제한 조건 사용
        /// </summary>
        public string szCreateOpt { get; set; }		//
        /// <summary>
        /// 대문자 사용
        /// </summary>
        public string szOptUpper { get; set; }			// 
        /// <summary>
        /// 소문자 사용
        /// </summary>
        public string szOptLower { get; set; }			// 
        /// <summary>
        /// 숫자 사용
        /// </summary>
        public string szOptNumber { get; set; }		// 
        /// <summary>
        /// 특수문자 사용
        /// </summary>
        public string szOptSymbol { get; set; }		// 
        /// <summary>
        /// 비밀번호 초기화 (0:지정값, 1:사원번호)
        /// </summary>
        public  int nInitValue { get; set; }			// 
        /// <summary>
        /// 비밀번호 초기화시 설정할 비밀번호
        /// </summary>
        public  string szInitPwd { get; set; }			// 

    }
}
