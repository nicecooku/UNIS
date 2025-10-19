using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class CodeName
    {
        /// <summary>
        /// 지정 코드
        /// </summary>
        public virtual string Code { get; set; }
        /// <summary>
        /// 지정 이름
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// 기타 사항
        /// </summary>
        public object ExInfo { get; set; }

    }

    public class CodeNames
    {
        private List<CodeName> Members = new List<CodeName>();

        public bool Contains(string code)
        {
            foreach (CodeName member in Members)
            {
                if (member.Code == code)
                    return true;
            }
            return false;
        }

        public void Add(CodeName CodeName)
        {
            if (string.IsNullOrEmpty(CodeName.Code))
                return;

            if (!Contains(CodeName.Code))
                Members.Add(CodeName);
        }

        public void Add(string code, string name)
        {
            CodeName member = new CodeName();
            member.Code = code;
            member.Name = name;

            Add(member);
        }

        public void Add(string code, string name, int zoneOut)
        {
            CodeName member = new CodeName();
            member.Code = code;
            member.Name = name;
            member.ExInfo = zoneOut;

            Add(member);
        }

        public void Update(CodeName CodeName)
        {
            foreach (CodeName member in Members)
            {
                if (member.Code == CodeName.Code)
                {
                    member.Name = CodeName.Name;
                    member.ExInfo = CodeName.ExInfo;
                    return;
                }
            }

            //Remove(CodeName.Code);
            Add(CodeName);
        }

        public List<CodeName> GetCodeNames()
        {
            return Members;
        }

        public CodeName GetCodeName(string code)
        {
            foreach (CodeName member in Members)
            {
                if (member.Code == code)
                    return member;
            }
            return new CodeName() { Code = "****", Name = "" };
        }

        public int Count
        {
            get { return Members.Count; }
        }

        public bool Remove(string code)
        {
            foreach (CodeName item in Members)
            {
                if (item.Code == code)
                {
                    return Members.Remove(item);
                }
            }
            return false;
        }

        public void Clear()
        {
            Members.Clear();
        }

        public void Sort()
        {
            Members = Members.OrderBy(o => o.Code).ToList();
        }
    }
}
