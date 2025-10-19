using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.loader
{
    public interface IUnisLoader
    {
        /// <summary>
        /// System에 필요한 모든 Resource 로드
        /// </summary>
        void Load();
        /// <summary>
        /// UNIS 클라이언트 구동시 필요한 외부 실행파일 실행
        /// </summary>
        void Start();
    }
}
