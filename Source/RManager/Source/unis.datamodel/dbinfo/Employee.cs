using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 사원 정보
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// 사용자 id (인증 ID)
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 입사일(YYYYMMDD)
        /// </summary>
        public string IncludeDate { get; set; }
        /// <summary>
        /// 퇴사일(YYYYMMDD)
        /// </summary>
        public string RetiredDate { get; set; }
        /// <summary>
        /// 사업장 코드
        /// </summary>
        public string Office { get; set; }
        /// <summary>
        /// 부서 코드
        /// </summary>
        public string Post { get; set; }
        /// <summary>
        /// 직위 코드
        /// </summary>
        public string Staff { get; set; }
        /// <summary>
        /// 관리 권한 코드
        /// </summary>
        public string Authority { get; set; }
        /// <summary>
        /// 근태 코드
        /// </summary>
        public string Work { get; set; }
        /// <summary>
        /// 식수 코드
        /// </summary>
        public string Meal { get; set; }
        /// <summary>
        /// 시급 코드
        /// </summary>
        public string Money { get; set; }
        /// <summary>
        /// 전화번호
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 메일 주소
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 거주지 주소
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 기타 사항
        /// </summary>
        public string Remark { get; set; }
        
        /*
        // 모바일 키

        /// <summary>
        /// 핸드폰 번호
        /// </summary>
        public string MobilePhone { get; set; }
        /// <summary>
        /// 국가 코드
        /// </summary>
        public string CountryCode { get; set; }
        /// <summary>
        /// 키 타입
        /// </summary>
        public int KeyType { get; set; }
        /// <summary>
        /// 시작 날짜
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// 끝
        /// </summary>
        public string EndDate { get; set; }           
        */
     
    }

    public class Employees
    {
        private List<Employee> Members;// = new List<Employee>();

        public Employees()
        {
            Members = new List<Employee>();
        }
        public Employees(int nCount) //사용자 수 알면 이걸라해주는게 속도 빠름
        {
            Members = new List<Employee>(nCount);
        }

        private readonly object _syncLock = new object();

        public bool Contains(int id)
        {
            //int nCount = Members.Count();
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].ID == id)
            //        return true;
            //}

            int nCount = (from emp in Members where emp.ID == id select emp).Count();
            if (nCount > 0)
                return true;
            return false;
        }

        public void Add(Employee employee)
        {
            lock (_syncLock)
            {
                if (employee == null || employee.ID < 0)
                    return;

                //if (!Contains(employee.ID))
                    Members.Add(employee);
            }
        }

        public void Update(Employee employee)
        {
            lock (_syncLock)
            {
                if (employee == null || employee.ID < 0)
                    return;

                Remove(employee.ID);
                Add(employee);
            }
        }

        /// <summary>
        /// Code Update
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="type"> 1: 사업장, 2: 부서, 3: 직위, 5: 근태코드 , 6: 식수코드</param>
        /// <param name="value">code</param>
        public void Update(int uid, int type, string value)
        {
            lock (_syncLock)
            {
                Employee emp = GetEmployee(uid);

                if (type == 1) // 사업장                
                    emp.Office = value;
                else if (type == 2) // 부서
                    emp.Post = value;
                else if (type == 3) // 직위
                    emp.Staff = value;
                else if (type == 5) // 근태 코드
                    emp.Work = value;
                else if (type == 6) // 식수 코드
                    emp.Meal = value;

                Update(emp);
            }
        }

        /// <summary>
        /// Code Update
        /// </summary>
        /// <param name="type"> 1: 사업장, 2: 부서, 3: 직위, 5: 근태코드, 6: 식수코드</param>
        /// <param name="value">code</param>
        public void Updates(int type, string value)
        {
            lock (_syncLock)
            {
                List<Employee> tempMembers = new List<Employee>();

                int nCount = Members.Count();
                for (int i = 0; i < nCount; i++)
                {
                    if (type == 1) // 사업장                
                        Members[i].Office = value;
                    else if (type == 2) // 부서
                        Members[i].Post = value;
                    else if (type == 3) // 직위
                        Members[i].Staff = value;
                    else if (type == 5) // 근태 코드
                        Members[i].Work = value;
                    else if (type == 6) // 식수 코드
                        Members[i].Meal = value;

                    tempMembers.Add(Members[i]);
                }
                //foreach (Employee item in Members)
                //{
                //    if (type == 1) // 사업장                
                //        item.Office = value;
                //    else if (type == 2) // 부서
                //        item.Post = value;
                //    else if (type == 3) // 직위
                //        item.Staff = value;
                //    else if (type == 5) // 근태 코드
                //        item.Work = value;

                //    tempMembers.Add(item);
                //}

                Members = tempMembers;
            }
        }



        public List<Employee> GetEmployees()
        {
            lock (_syncLock)
            {
                return Members;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cmp">value</param>
        /// <param name="type">0:Office, 1:Department</param>
        /// <returns></returns>
        public List<Employee> GetEmployees(string cmp, EmployeeGetType type)
        {
            //Employees emps = new Employees();
            //int nCount = Members.Count();
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (type == EmployeeGetType.Office)
            //    {
            //        if (Members[i].Office == cmp)
            //            emps.Add(Members[i]);
            //    }
            //    else if (type == EmployeeGetType.Deparment)
            //        if (Members[i].Post == cmp)
            //            emps.Add(Members[i]);
            //}
            lock (_syncLock)
            {
                List<Employee> empList;
                if (type == EmployeeGetType.Office)
                    empList = (from emp in Members where emp.Office == cmp select emp).ToList();
                else if (type == EmployeeGetType.Deparment)
                    empList = (from emp in Members where emp.Post == cmp select emp).ToList();
                else
                    return Members;
                return empList;
            }
        }



        public Employee GetEmployee(int id)
        {
            //int nCount = Members.Count();
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (Members[i].ID == id)
            //        return Members[i];
            //}
            lock (_syncLock)
            {
                var collection = from emp in Members where emp.ID == id select emp;
                foreach (var item in collection)
                {
                    return (Employee)item;
                }

                return null;
            }
        }

        public int Count()
        {
            return Members.Count;
        }

        public bool Remove(int id)
        {
            lock (_syncLock)
            {
                int nCount = Members.Count();
                for (int i = 0; i < nCount; i++)
                {
                    if (Members[i].ID == id)
                    {
                        return Members.Remove(Members[i]);
                    }
                }
            }
            //foreach (Employee item in Members)
            //{
            //    if (item.ID == id)
            //    {
            //        return Members.Remove(item);
            //    }
            //}
            return false;
        }

        public void Clear()
        {
            lock (_syncLock)
            {
                Members.Clear();
            }
        }

        public enum EmployeeGetType
        {
            Office,
            Deparment
        }
    }
}
