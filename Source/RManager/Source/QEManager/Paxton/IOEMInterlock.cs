using Paxton.Net2.OemClientLibrary;
using System.Collections.Generic;

namespace PaxtonInterlock
{
    public interface IOEMInterlock
    {
        int SampleTest(int first, int seconde);

        bool Initialize(string remotingHost, int remotingPort);
        bool AuthenticateUser(string userName, string password);

        List<IUserView> GetChangedUser();
        UserInfo[] GetUsers(ref int userCount);
        ItemList[] GetDepartments(ref int departmentsCount);
        ItemList[] GetAccessLevels(ref int accessLevelsCount);
        ItemList[] GetCards(int uID, ref int cardCount);
        ItemList[] GetCardsSet(int userID, ref int cardCount);

        Door[] LoadDoorsList();

        bool AddUserRecord(int accessId, int deptId, bool antiPassbackInd, bool alarmUserInd, string fName, string mName, string sName,
            string telNo, string telEx, string pinCode, string pictureFileName, string activateDate, int cardNumber, int cardTypeId,
            bool isActive, string faxNo, string expiryDate, string[] customFields);
        bool AddCard(int newCardNo, int cardtypeid, int uid);
        bool AddDepartment(string deptName);

        bool UpdateUserRecord(int uId, int accessId, int deptId, bool antiPassbackInd, bool alarmUserInd, string fName, string mName, string sName,
            string telNo, string telExtension, string pinCode, string pictureFileName, string activateDate,
            bool activeInd, string faxNo, string expiryDate, string[] customFields);
        bool UpdateDepartment(int deptId, string deptName);
        //bool UpdateCard(int modCardNo, int cardType, int uid);

        bool DeleteCard(int cardNumber);
        bool DeleteDepartment(int deptId);
        bool DeleteAccessLevel(int accessId);


        void GetCountInfo(ref int totalUserCount, ref int activeUserCount, ref int lastUserID, ref int departmentCount, ref int accessLevelCount);
        //string LastErrorMessage { get;}

        string LastErrorMessage { get; }

        bool IsConnected { get; set; }

        bool Dispose();

        /*
        
        bool UpdateOemSetting(string name, byte[] data);

        */

    }
}
