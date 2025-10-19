using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 식수 코드
    /// </summary>
    public class MealType : CodeName
    {
        /// <summary>
        /// 식수코드
        /// </summary>
        public override string Code { get; set; }
        /// <summary>
        /// 식수코드 이름
        /// </summary>
        public override string Name { get; set; }
        /// <summary>
        /// 일제한 (0 이면 제한없음)
        /// </summary>
        public int DayLimit { get; set; }
        /// <summary>
        /// 월제한 (0 이면 제한없음)
        /// </summary>
        public int MonthLimit { get; set; }
        /// <summary>
        /// 식수기간 ([YN]/YYYYMMDD/YYYYMMDD)
        /// </summary>
        public string Period { get; set; }
    }

    public class MealTypes : CodeNames
    {
        private List<MealType> Members = new List<MealType>();

        public bool Contains(string code)
        {
            foreach (MealType member in Members)
            {
                if (member.Code == code)
                    return true;
            }
            return false;
        }

        public void Add(MealType mealType)
        {
            if (string.IsNullOrEmpty(mealType.Code))
                return;

            if (!Contains(mealType.Code))
                Members.Add(mealType);
        }

        public void Add(string code, string name)
        {
            MealType member = new MealType();
            member.Code = code;
            member.Name = name;

            Add(member);
        }

        public void Update(MealType mealType)
        {
            Remove(mealType.Code);
            Add(mealType);
        }

        public List<MealType> GetMealTypes()
        {
            return Members;
        }

        public MealType GetMealType(string code)
        {
            foreach (MealType member in Members)
            {
                if (member.Code == code)
                    return member;
            }
            return null;
        }

        public int Count
        {
            get { return Members.Count; }
        }

        public bool Remove(string code)
        {
            foreach (MealType item in Members)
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
    }
}
