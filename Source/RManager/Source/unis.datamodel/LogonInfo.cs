using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class LogonInfo
    {
        /// <summary>
        /// 로그온 관리자 ID(실제 User ID, 0:마스타관리자)
        /// </summary>
        public int uid;
		/// <summary>
        /// 로그온 관리자 이름
		/// </summary>
        public string sName;
		/// <summary>
        /// 로그온 관리자 소속 사업장 Code
		/// </summary>
        public string cOffice;
	    /// <summary>
        /// 로그온 관리자 소속 부서 Code
	    /// </summary>
        public string cPost;
		/// <summary>
        /// 마지막 로그온 일시
		/// </summary>
        public string sLastLogonTime;
	    /// <summary>
        /// 로그온시 패스워드 변경
	    /// </summary>
        public bool bChangePasswd;
        /// <summary>
        /// 로그온 관리자의 관리권한 정보
        /// </summary>
        public AuthorityItem auth;	
        /// <summary>
        /// 마스타 관리자 구분(0:일반 마스타, 1:Global Master, ... 기타)
        /// </summary>
        public byte masterType;	
    }
}
