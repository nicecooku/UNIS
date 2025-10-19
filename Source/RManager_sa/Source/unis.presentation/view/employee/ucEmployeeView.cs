using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.socket.client;
using unis.datamodel;
using unis.common;
using unis.common.file_IO;
using System.IO;
using unis.presentation.view.employee;
using System.Threading;
using UNIONCOMM.SDK.UCBioBSP;
using unis.presentation.popup;
using unis.controls;

namespace unis.presentation.view.user
{
    public partial class ucEmployee : UserControl, IBasicStyle
    {
        public delegate void ChangeBlacklistHandler(JOB type, int uid);
        public event ChangeBlacklistHandler onChangeBlacklist;

        ImageList m_imglst;
        //bool m_isEventLine;

        private LogManager log = new common.LogManager(LogType.Manager);
        private LogManager udb_log = new common.LogManager(LogType.Database);

        //string[] m_listColumn = { "TDS_NAME", "TDS_UNIQUEID", "TDS_LOCATION", "TDS_BRANCH", "TDS_DEPARTMENT", "TDS_TITLE", "TDS_AUTHORITY", "TDS_ACCESSGROUP", "TDS_CODE_TA", "TDS_CODE_PAYROLL", "TDS_CODE_MEAL", "TDS_FINGERPRINT_COUNT", "TDS_CARD_COUNT", "TDS_FACE_COUNT", "TDS_REG_SERVER" };
        const string m_listColumn = "TDS_NAME/120/true,TDS_UNIQUEID/120/true,TDS_LOCATION/125/true,TDS_BRANCH/125/true,TDS_DEPARTMENT/125/true,TDS_TITLE/125/true,TDS_AUTHORITY/125/true,TDS_ACCESSGROUP/125/true,TDS_CODE_TA/120/true,TDS_CODE_PAYROLL/120/true,TDS_CODE_MEAL/120/true,TDS_FINGERPRINT_COUNT/120/true,TDS_CARD_COUNT/120/true,TDS_FACE_COUNT/120/true,TDS_IRIS_COUNT/120/true,TDS_REG_SERVER/120/true";
        ColumnInfos m_colLst;

        LoadingCircle m_loadingCircle;

        ContextPopup m_lstMenu;
        ucListMenuPopup ctmPopup;

        private int m_selectedUser = 0;

        private readonly object _syncLock = new object();

        public ucEmployee()
        {
            InitializeComponent();

            m_colLst = new ColumnInfos();
            FileManager fileMgr = new FileManager();
            string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\EmployeeListColumn.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strReadDat))
            {
                m_colLst.Set(m_listColumn.Split(','));
            }
            else
            {
                m_colLst.Set(strReadDat.Split(','));
                if (m_colLst.Count < 2)
                    m_colLst.Set(m_listColumn.Split(','));
            }

            //Page당 로우 개수 저장 및 가져오기
            string strReadDatPerPage = fileMgr.ReadToEnd(string.Format(@"{0}\config\EmployeeListPerPage.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strReadDatPerPage))
            {
                lsvEmployee.PageRowCount = 1000; //기본 1000개 나중에 기본값 정하여 수정
                fileMgr.Write(string.Format(@"{0}\config\EmployeeListPerPage.dat", Global.StartupPath), "1000", System.IO.FileMode.Create);
            }
            else
            {
                lsvEmployee.PageRowCount = int.Parse(strReadDatPerPage);
            }

            LoadingCircle();

            // context menu
            ctmPopup = new ucListMenuPopup();
            ctmPopup.onClick += ctmPopup_onClick;
            m_lstMenu = new ContextPopup(ctmPopup);
            //m_lstMenu.Resizable = true;

        }

        public void LoadingCircle()
        {
            m_loadingCircle = new LoadingCircle();
            m_loadingCircle.Location = new Point(21, 52);
            m_loadingCircle.Size = new System.Drawing.Size(50, 50);
            m_loadingCircle.Active = true;
            m_loadingCircle.InnerCircleRadius = 10;
            m_loadingCircle.OuterCircleRadius = 15;
            m_loadingCircle.SpokeThickness = 3;
            pnlMain.Controls.Add(m_loadingCircle);
            m_loadingCircle.BringToFront();
        }

        public void RemoveCircle()
        {
            m_loadingCircle.Visible = false;
            m_loadingCircle.Active = false;
            pnlMain.Controls.Remove(m_loadingCircle);
            m_loadingCircle = null;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER);

            //btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER);
            //btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER);
            //btnSendUserToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL);
            //btnTerminalUsrMgr.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR);
            //btnSearchAuthMethod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_EMPLOYE);
            //btnMobileKeyMgr.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_MANAGEMENT);
            
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSetColumns.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            btnRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            
            mnuRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            mnuSetColumn.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            mnu_findUser.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

#if _UNIS_BASIC
            btnMobileKeyMgr.Hide();
#endif

            int cCount = 0;
            this.lsvEmployee.ClearColumns();

            ColumnHeaderEx column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            column.Width = 25;
            //column.ImageIndex = cCount;
            this.lsvEmployee.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // m_ResourceManager.GetString(item);
            column.Width = 80;
            //column.ImageIndex = cCount;
            this.lsvEmployee.AddColumn(column);

            foreach (ColumnInfo item in m_colLst.Gets())
            {
                string name = item.Name;
                int size = item.Size;
                bool visible = item.Visible;

                if (!SystemConfig.bUnisWork)
                    if (name == "TDS_CODE_TA" || name == "TDS_CODE_PAYROLL")
                        continue;
                if (!SystemConfig.bUnisMeal)
                    if (name == "TDS_CODE_MEAL")
                        continue;
                if (visible)
                {
                    column = new ColumnHeaderEx();
                    column.ColumnText = MultiLanguage.GetText(name); // m_ResourceManager.GetString(item);                    
                    column.Width = size;
                    //column.ImageIndex = cCount;
                    this.lsvEmployee.AddColumn(column);
                }
                else // 포함 안됨
                {
                    //column = new ColumnHeaderEx();

                    //column.Text = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                    //column.Width = 0;
                    //column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    //this.lsvEmployee.Columns.Add(column);                  
                }
                cCount++;
            }

            lsvEmployee.UpdateColumns();

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;

            lblUsrInfo_ID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblUsrInfo_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblUsrInfo_notice.Text = MultiLanguage.GetText(MultiLanUnique.TDC_USER_MESSAGE);
            //lblAuthType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            lblAuthCombination.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COMBINATION);
            chkFP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            chkFPCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            chkPw.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            chkCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            chkFace.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            chkIris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS);
            chkMobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);
            //chkIRIS.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                  lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            btnAdd.Font = font;
            btnDelete.Font = font;
            btnSendUserToTerminal.Font = font;
            btnTerminalUsrMgr.Font = font;
            btnMobileKeyMgr.Font = font;

            pophelpCtrl.TextFontName = font.Name;

            // 위치 지정
            //btnSearchAuthMethod.Location = new Point(pnlTop.Width - btnSearchAuthMethod.Width - 60, 20);
#if _UNIS_BASIC
            btnTerminalUsrMgr.Location = new Point(pnlTop.Width - btnTerminalUsrMgr.Width - 60, 20);
#else
            btnMobileKeyMgr.Location = new Point(pnlTop.Width - btnMobileKeyMgr.Width - 60, 20);
            btnTerminalUsrMgr.Location = new Point(btnMobileKeyMgr.Location.X - btnTerminalUsrMgr.Width - 20, 20);
#endif
            btnSave.Location = new Point(pnlTop.Width - btnSave.Size.Width - 60, 20);
            btnRefresh.Location = new Point(btnSave.Location.X - btnRefresh.Size.Width - 20, 20);
            btnSetColumns.Location = new Point(btnRefresh.Location.X - btnSetColumns.Size.Width - 20, 20);
            btnFind.Location = new Point(btnSetColumns.Location.X - btnFind.Size.Width - 20, 20);

            pnlTop.Invalidate();
        }

        public void InitData()
        {

            try
            {
                //SetImgList();  // 리스트에 사용자 사진 보여줌            
                this.SafeInvoke(l => m_loadingCircle.Visible = true);

                if (lsvEmployee.Paging == true)
                {
                    //전체 페이지 설정
                    List<User> userList = SystemConfig.UserInfo.GetUsers(Global.USER_EMPLOYE, 1);
                    int nTotalCount = userList.Count();
                    lsvEmployee.m_TotalPages = nTotalCount / lsvEmployee.m_PageRowCount;

                    if (nTotalCount % lsvEmployee.m_PageRowCount > 0)
                        lsvEmployee.m_TotalPages++;

                    lsvEmployee.AddComboPage();
                }

                SetListData();  

                this.SafeInvoke(l =>
                {
                    RemoveCircle();

                    btnAdd.Enabled = true;
                    btnDelete.Enabled = true;
                    btnSendUserToTerminal.Enabled = true;
                    btnTerminalUsrMgr.Enabled = true;
                    btnMobileKeyMgr.Enabled = true;
                    //btnSearchAuthMethod.Enabled = true;

                    m_lstMenu.Hide();


                    if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                        btnShwoSlideMenu.Visible = true;
                    else
                        btnShwoSlideMenu.Visible = false;
                });
            }
            catch (Exception ex)
            { MessageBoxEx.Show(ex.ToString()); }


        }

        public void Destroy()
        {

        }

        private delegate void SetUserListDataDelegate();
        private void SetEmpData()
        {
            //SetImgList();  // 리스트에 사용자 사진 보여줌
            SetListData();
        }

        #endregion

        #region Setting Image on Listview
        /// <summary>
        /// 사용 안함
        /// </summary>
        //private void SetImgList() 
        //{
        //    // 메모리상에 있는걸 보여줌
        //    m_imglst = new ImageList();
        //    m_imglst.ImageSize = new Size(30, 30);
        //    //int index = 0;
        //    List<UserPicture> usrPicture = SystemConfig.UserPictureInfo.GetUserPictures();
        //    for (int i = 0; i < usrPicture.Count; i++)
        //    {
        //        SetUserPictureImgList(usrPicture[i]);
        //    }
        //    this.SafeInvoke(l => lsvEmployee.SmallImageList = m_imglst);
        //}

        private void SetUserPictureImgList(UserPicture up)
        {
            try
            {
                int i = 0;
                byte[] bArrLen = new byte[4];
                for (i = 0; i < 4; i++)
                {
                    bArrLen[i] = up.Picture[i + 4];
                }
                int nLen = BitConverter.ToInt32(bArrLen, 0);
                //byte[] bimgArr = new byte[up.Picture.Length - 8];
                byte[] bimgArr = new byte[nLen];

                for (i = 0; i < bimgArr.Length; i++)
                {
                    bimgArr[i] = up.Picture[i + 8];
                }
                if (bimgArr.Length > 0)
                {
                    MemoryStream ms = new MemoryStream(bimgArr);
                    Bitmap nimg = new Bitmap(ms);
                    m_imglst.Images.Add(up.ID.ToString(), nimg);
                }
            }
            catch { }
        }
        #endregion

        private void RefreshData()
        {
            UDBClient udbClient = new UDBClient("RefreshUser");
            try
            {
                string Version = "";
                byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string dest = "";
                    if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                        udbClient.svrDisconnect();
                        return;
                    }
                    if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
                        udbClient.svrDisconnect();
                        return;
                    }
                }
                else
                {
                    udb_log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return;
                }

                // 사원 정보만 지우기 위해 루프문으로 
                WaitDialog.Message("Delete user memory");
                List<User> users = SystemConfig.UserInfo.GetUsers(Global.USER_EMPLOYE, 1);
                foreach (User usr in users) //메모리 삭제            
                {
                    SystemConfig.UserInfo.Remove(usr.ID);
                    //SystemConfig.EmployeeInfo.Remove(usr.ID);

                    //SystemConfig.UserCardInfo.Remove(usr.ID);
                }
                SystemConfig.EmployeeInfo.Clear();

                DBFunction dbFunc = new DBFunction();
                dbFunc.onUpdateMsg += dbFunc_onUpdateMsg;

                dbFunc.GetEmployeeListEx(SystemConfig.UserInfo, SystemConfig.EmployeeInfo, udbClient); // 새로 추가
                //WaitDialog.Message("Get user card info");
                //foreach (Employee emp in SystemConfig.EmployeeInfo.GetEmployees())
                //{
                //    SystemConfig.UserCardInfo.Add(dbFunc.GetUserCard(emp.ID));
                //}
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            finally
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
                //InitData();
            }
        }

        public void dbFunc_onUpdateMsg(string msg, int cCount, int tCount)
        {
            WaitDialog.Message(MultiLanguage.GetText(msg), cCount, tCount);
        }

        private void SetListData_Normal()
        {
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr) return; // 출력 권한자만 볼수있음

            this.SafeInvoke(l =>
                {
                    lsvEmployee.Items.Clear();
                    lsvEmployee.Refresh();
                });

            List<User> userList = SystemConfig.UserInfo.GetUsers(Global.USER_EMPLOYE, 1);
            int nCount = userList.Count();
            
            bool isName = m_colLst.Visible("TDS_NAME");
            bool isUniqueid = m_colLst.Visible("TDS_UNIQUEID");
            bool isLocation = m_colLst.Visible("TDS_LOCATION");
            bool isBranch = m_colLst.Visible("TDS_BRANCH");
            bool isDept = m_colLst.Visible("TDS_DEPARTMENT");
            bool isTitle = m_colLst.Visible("TDS_TITLE");
            bool isAuthority = m_colLst.Visible("TDS_AUTHORITY");
            bool isAccessGroup = m_colLst.Visible("TDS_ACCESSGROUP");
            bool isTna = m_colLst.Visible("TDS_CODE_TA");
            bool isPayroll = m_colLst.Visible("TDS_CODE_PAYROLL");
            bool isMeal = m_colLst.Visible("TDS_CODE_MEAL");
            bool isFPCount = m_colLst.Visible("TDS_FINGERPRINT_COUNT");
            bool isCardCount = m_colLst.Visible("TDS_CARD_COUNT");
            bool isFaceCount = m_colLst.Visible("TDS_FACE_COUNT");
            bool isIrisCount = m_colLst.Visible("TDS_IRIS_COUNT");
            bool isRegServer = m_colLst.Visible("TDS_REG_SERVER");

            ListViewItem[] lviArr = new ListViewItem[nCount];
            for (int i = 0; i < nCount; i++)
            {
                int uid = userList[i].ID;

                User usr = userList[i]; // SystemConfig.UserInfo.GetUser(uid);
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);  //속도개선

                if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                {
                    //if (SystemConfig.LogonInfo.cOffice != emp.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cOffice != emp.Office && emp.Office != Global.NONE_DEFINED) continue;
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                {
                    if (SystemConfig.LogonInfo.cOffice != emp.Office && emp.Office != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cPost != emp.Post && emp.Post != Global.NONE_DEFINED) continue;
                }

                ListViewItem lvi = new ListViewItem("", userList[i].ID.ToString());
                lvi.Name = userList[i].ID.ToString();
                lvi.SubItems.Add(userList[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                if (isName)
                    lvi.SubItems.Add(userList[i].Name);
                if (isUniqueid)
                    lvi.SubItems.Add(userList[i].Unique);
                if (isLocation)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, userList[i].PassbackStatus));
                if (isBranch)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
                if (isDept)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
                if (isTitle)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff));
                if (isAuthority)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority));
                if (isAccessGroup)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, userList[i].AccessGroup));
                if (SystemConfig.bUnisWork)
                {
                    if (isTna)
                    {
                        CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(emp.Work);
                        if (!string.IsNullOrEmpty(emp.Work) && cn != null)
                            lvi.SubItems.Add(string.Format("{0} : {1}", cn.Code, cn.Name));
                        else
                            lvi.SubItems.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                    }
                    if (isPayroll)
                    {
                        CodeName cn = SystemConfig.WorkMoneyInfo.GetCodeName(emp.Money);
                        if (!string.IsNullOrEmpty(emp.Money) && cn != null)
                            lvi.SubItems.Add(string.Format("{0} : {1}", cn.Code, cn.Name));
                        else
                            lvi.SubItems.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                    }
                }
                if (SystemConfig.bUnisMeal)
                {
                    if (isMeal)
                    {
                        MealType mealType = SystemConfig.MealTypeInfo.GetMealType(emp.Meal);

                        if (!string.IsNullOrEmpty(emp.Meal) && mealType != null)
                            lvi.SubItems.Add(string.Format("{0} : {1}", mealType.Code, mealType.Name));
                        else
                            lvi.SubItems.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                    }
                }

                // 지문 개수
                if (isFPCount)
                {
                    lvi.SubItems.Add(usr.FingerCount.ToString());
                }
                // 카드 개수
                //DBFunction dbFunc = new DBFunction(); 
                int nCardCount = usr.CardCount; // dbFunc.GetUserCard(userList[i].ID).Count; // SystemConfig.UserCardInfo.GetUserCardList(userList[i].ID).Count;
                if (isCardCount)
                    lvi.SubItems.Add(nCardCount.ToString());
                // 얼굴 개수               
                if (isFaceCount)
                    lvi.SubItems.Add(usr.FaceCount.ToString());
                // 홍채 개수               
                if (isIrisCount)
                    lvi.SubItems.Add(usr.IrisCount.ToString());
                // 서버 등록 여부
                if (isRegServer)
                    lvi.SubItems.Add(usr.RegServer == 0 ? "X" : "O");

                if (usr.FingerCount == 0 && nCardCount == 0 && usr.FaceCount == 0 && usr.IrisCount == 0)
                    lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);  //Color.Red;

                lviArr[i] = lvi;

            }

            this.SafeInvoke(l =>
            {
                lsvEmployee.AddRangeItem(lviArr);
                
                pophelpCtrl.TitleText = MultiLanguage.GetText(MultiLanUnique.TDS_USER_INFO);// "Employee List";
                pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvEmployee.Items.Count);
            });
        }

        private void SetListData()
        {
            if (lsvEmployee.Paging)
                SetListData_Paging();
            else
                SetListData_Normal();
        }

        private void SetListData_Paging()
        {
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr) return; // 출력 권한자만 볼수있음

            this.SafeInvoke(l =>
            {
                lsvEmployee.Items.Clear();
                lsvEmployee.Refresh();
            });

            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);

            List<User> userList = SystemConfig.UserInfo.GetUsers(Global.USER_EMPLOYE, 1);
            
            int nTotalCount = userList.Count();
            int nStart = (lsvEmployee.m_Page - 1) * lsvEmployee.m_PageRowCount;
            int nEnd = nStart + lsvEmployee.m_PageRowCount;
            if (nEnd > nTotalCount) nEnd = nTotalCount;
            int nCount = nEnd - nStart;

            bool isName = m_colLst.Visible("TDS_NAME");
            bool isUniqueid = m_colLst.Visible("TDS_UNIQUEID");
            bool isLocation = m_colLst.Visible("TDS_LOCATION");
            bool isBranch = m_colLst.Visible("TDS_BRANCH");
            bool isDept = m_colLst.Visible("TDS_DEPARTMENT");
            bool isTitle = m_colLst.Visible("TDS_TITLE");
            bool isAuthority = m_colLst.Visible("TDS_AUTHORITY");
            bool isAccessGroup = m_colLst.Visible("TDS_ACCESSGROUP");
            bool isTna = m_colLst.Visible("TDS_CODE_TA");
            bool isPayroll = m_colLst.Visible("TDS_CODE_PAYROLL");
            bool isMeal = m_colLst.Visible("TDS_CODE_MEAL");
            bool isFPCount = m_colLst.Visible("TDS_FINGERPRINT_COUNT");
            bool isCardCount = m_colLst.Visible("TDS_CARD_COUNT");
            bool isFaceCount = m_colLst.Visible("TDS_FACE_COUNT");
            bool isIrisCount = m_colLst.Visible("TDS_IRIS_COUNT");
            bool isRegServer = m_colLst.Visible("TDS_REG_SERVER");

            ListViewItem[] lviArr = new ListViewItem[nCount];
            int idx = 0;
            for (int i = nStart; i < nEnd; i++)
            {
                int uid = userList[i].ID;

                User usr = userList[i]; // SystemConfig.UserInfo.GetUser(uid);
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);  

                if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                {
                    //if (SystemConfig.LogonInfo.cOffice != emp.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cOffice != emp.Office && emp.Office != Global.NONE_DEFINED) continue;
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                {
                    if (SystemConfig.LogonInfo.cOffice != emp.Office && emp.Office != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cPost != emp.Post && emp.Post != Global.NONE_DEFINED) continue;
                }

                ListViewItem lvi = new ListViewItem("", userList[i].ID.ToString());
                lvi.Name = userList[i].ID.ToString();
                lvi.SubItems.Add(userList[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                if (isName)
                    lvi.SubItems.Add(userList[i].Name);
                if (isUniqueid)
                    lvi.SubItems.Add(userList[i].Unique);
                if (isLocation)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, userList[i].PassbackStatus));
                if (isBranch)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
                if (isDept)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
                if (isTitle)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff));
                if (isAuthority)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority));
                if (isAccessGroup)
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, userList[i].AccessGroup));
                if (SystemConfig.bUnisWork)
                {
                    if (isTna)
                    {
                        CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(emp.Work);
                        if (!string.IsNullOrEmpty(emp.Work) && cn != null)
                            lvi.SubItems.Add(string.Format("{0} : {1}", cn.Code, cn.Name));
                        else
                            lvi.SubItems.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                    }
                    if (isPayroll)
                    {
                        CodeName cn = SystemConfig.WorkMoneyInfo.GetCodeName(emp.Money);
                        if (!string.IsNullOrEmpty(emp.Money) && cn != null)
                            lvi.SubItems.Add(string.Format("{0} : {1}", cn.Code, cn.Name));
                        else
                            lvi.SubItems.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                    }
                }
                if (SystemConfig.bUnisMeal)
                {
                    if (isMeal)
                    {
                        MealType mealType = SystemConfig.MealTypeInfo.GetMealType(emp.Meal);

                        if (!string.IsNullOrEmpty(emp.Meal) && mealType != null)
                            lvi.SubItems.Add(string.Format("{0} : {1}", mealType.Code, mealType.Name));
                        else
                            lvi.SubItems.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                    }
                }

                // 지문 개수
                if (isFPCount)
                {
                    lvi.SubItems.Add(usr.FingerCount.ToString());
                }
                // 카드 개수
                //DBFunction dbFunc = new DBFunction(); 
                int nCardCount = usr.CardCount; // dbFunc.GetUserCard(userList[i].ID).Count; // SystemConfig.UserCardInfo.GetUserCardList(userList[i].ID).Count;
                if (isCardCount)
                    lvi.SubItems.Add(nCardCount.ToString());
                // 얼굴 개수               
                if (isFaceCount)
                    lvi.SubItems.Add(usr.FaceCount.ToString());
                // 홍채 개수               
                if (isIrisCount)
                    lvi.SubItems.Add(usr.IrisCount.ToString());
                // 서버 등록 여부
                if (isRegServer)
                    lvi.SubItems.Add(usr.RegServer == 0 ? "X" : "O");

                if (usr.FingerCount == 0 && nCardCount == 0 && usr.FaceCount == 0 && usr.IrisCount == 0)
                    lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);  //Color.Red;

                lviArr[idx] = lvi;
                idx++;
            }

            WaitDialog.Close();

            this.SafeInvoke(l =>
            {
                lsvEmployee.AddRangeItem(lviArr);
                lsvEmployee.RefreshPage();
                
                pophelpCtrl.TitleText = MultiLanguage.GetText(MultiLanUnique.TDS_USER_INFO);// "Employee List";
                if (lsvEmployee.Paging)
                    pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), nCount);
                else
                    pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvEmployee.Items.Count);
            });

        }

        public void UpdateIDLen()
        {
            int nCount = lsvEmployee.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                int nId = Convert.ToInt32(lsvEmployee.Items[i].SubItems[1].Text);
                lsvEmployee.Items[i].SubItems[1].Text = nId.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            }
        }

        public void InsertViewItemWithID(int uid)
        {
            lock (_syncLock)
            {
                int idx = -1;
                this.SafeInvoke(l => idx = GetListItemWithID(uid));
                if (idx >= 0) return;

                DBFunction dbFunc = new DBFunction();
                User user = SystemConfig.UserInfo.GetUser(uid);
                if (user == null)
                {
                    user = dbFunc.GetUser(uid);
                    SystemConfig.UserInfo.Add(user);
                }
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);
                if (emp == null)
                {
                    emp = dbFunc.GetEmployee(uid);
                    SystemConfig.EmployeeInfo.Add(emp);
                }

                //List<UserCard> usrCards = SystemConfig.UserCardInfo.GetUserCardList(uid);
                //if (usrCards == null || usrCards.Count == 0)
                //{
                //    usrCards = dbFunc.GetUserCard(uid);
                //    SystemConfig.UserCardInfo.Add(usrCards);
                //}

                ListViewItem lvi = new ListViewItem("", user.ID.ToString());
                lvi.Name = user.ID.ToString();
                lvi.SubItems.Add(user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                if (m_colLst.Visible("TDS_NAME"))
                    lvi.SubItems.Add(user.Name);
                if (m_colLst.Visible("TDS_UNIQUEID"))
                    lvi.SubItems.Add(user.Unique);
                if (m_colLst.Visible("TDS_LOCATION"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus));
                if (m_colLst.Visible("TDS_BRANCH"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
                if (m_colLst.Visible("TDS_DEPARTMENT"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
                if (m_colLst.Visible("TDS_TITLE"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff));
                if (m_colLst.Visible("TDS_AUTHORITY"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority));
                if (m_colLst.Visible("TDS_ACCESSGROUP"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup));
                if (SystemConfig.bUnisWork)
                {
                    if (m_colLst.Visible("TDS_CODE_TA"))
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.WorkTypeInfo.GetCodeName(emp.Work)));

                    if (m_colLst.Visible("TDS_CODE_PAYROLL"))
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.WorkMoneyInfo.GetCodeName(emp.Money)));

                }
                if (SystemConfig.bUnisMeal)
                {
                    if (m_colLst.Visible("TDS_CODE_MEAL"))
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.MealTypeInfo.GetMealType(emp.Meal)));
                }

                int nFingerCount = 0, nCardCount = 0, nFaceCount = 0, nIrisCount = 0;
                nCardCount = dbFunc.GetUserCard(user.ID).Count; // SystemConfig.UserCardInfo.GetUserCardList(user.ID).Count;

                // 지문 카운트            
                UserFinger usrFinger = dbFunc.GetUserFinger(uid);
                if (usrFinger == null || string.IsNullOrEmpty(usrFinger.strTextFIR))
                {
                    if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                        lvi.SubItems.Add("0");
                }
                else
                {
                    UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                    tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                    tFir.TextFIR = usrFinger.strTextFIR;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                    UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                    inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                    inFir.InputFIR.TextFIR = tFir;
                    UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                    export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                    user.FingerCount = nFingerCount = pExportData.FingerNum;

                    if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                        lvi.SubItems.Add(nFingerCount.ToString());

                    // 지문 정보 읽어서 리스트 추가하자(유사지문 체크위해 로그온 사용자 범위아니라도 모두 추가함)
                    if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                    {
                        UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                        Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usrFinger.ID, out sampleInfo);
                    }
                }

                // 카드 개수
                if (m_colLst.Visible("TDS_CARD_COUNT"))
                    lvi.SubItems.Add(nCardCount.ToString());
                // 얼굴 개수            
                UserFace usrFace = dbFunc.GetUserFace(uid);

                if (usrFace == null || usrFace.Face == null)
                {
                    if (m_colLst.Visible("TDS_FACE_COUNT"))
                        lvi.SubItems.Add("0");
                }
                else
                {
                    byte[] bArr = new byte[4];
                    Common.memcpy(bArr, 0, usrFace.Face, 8, 4);
                    nFaceCount = BitConverter.ToInt32(bArr, 0);

                    if (m_colLst.Visible("TDS_FACE_COUNT"))
                        lvi.SubItems.Add(nFaceCount.ToString());

                    user.FaceCount = nFaceCount;    // 얼굴 카운트 메모리에 저장
                }
                // 홍채 개수            
                UserIris usrIris = dbFunc.GetUserIris(uid);

                if (usrIris == null || usrIris.Iris == null)
                {
                    if (m_colLst.Visible("TDS_IRIS_COUNT"))
                        lvi.SubItems.Add("0");
                }
                else
                {
                    byte[] bArr = new byte[4];
                    Common.memcpy(bArr, 0, usrIris.Iris, 8, 4);
                    nIrisCount = BitConverter.ToInt32(bArr, 0);

                    if (m_colLst.Visible("TDS_IRIS_COUNT"))
                        lvi.SubItems.Add(nIrisCount.ToString());

                    user.IrisCount = nIrisCount; // 홍채 카운트 메모리에 저장
                }
                if (m_colLst.Visible("TDS_REG_SERVER"))
                {
                    lvi.SubItems.Add(user.RegServer == 0 ? "X" : "O");
                }

                if (nFingerCount == 0 && nCardCount == 0 && nFaceCount == 0 && nIrisCount == 0)
                    lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor); // Color.Red;

                if (lsvEmployee.Paging)
                    lsvEmployee.InsertItemUserList(0, lvi);
                else
                    lsvEmployee.InsertItem(0, lvi);
                //lsvEmployee.Items.Add(lvi);
                //lsvEmployee.Items[lsvEmployee.Items.Count - 1].EnsureVisible();
                if (lsvEmployee.Paging)
                    pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvEmployee.m_AllUserCount);
                else
                    pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvEmployee.Items.Count);
            }
        }

        public void ModifyViewItemWithID(int id, bool isFPAndFAUp = true)
        {
            lock (_syncLock)
            {
                DBFunction dbFunc = new DBFunction();

                User user = SystemConfig.UserInfo.GetUser(id);
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(id);

                UserFinger usrFinger = null;
                UserFace usrFace = null;
                if (isFPAndFAUp)
                {
                    usrFinger = dbFunc.GetUserFinger(id);
                    usrFace = dbFunc.GetUserFace(id);
                }
                UserIris usrIris = null;
                if (isFPAndFAUp)
                {
                    usrFinger = dbFunc.GetUserFinger(id);
                    usrIris = dbFunc.GetUserIris(id);
                }
                int colIndex = 1;
                int index = GetListItemWithID(id);
                if (index > -1)
                {
                    lsvEmployee.Items[index].SubItems[colIndex++].Text = user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    if (m_colLst.Visible("TDS_NAME"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = user.Name;
                    if (m_colLst.Visible("TDS_UNIQUEID"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = user.Unique;
                    if (m_colLst.Visible("TDS_LOCATION"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus);
                    if (m_colLst.Visible("TDS_BRANCH"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office);
                    if (m_colLst.Visible("TDS_DEPARTMENT"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post);
                    if (m_colLst.Visible("TDS_TITLE"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff);
                    if (m_colLst.Visible("TDS_AUTHORITY"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority);
                    if (m_colLst.Visible("TDS_ACCESSGROUP"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup);

                    if (SystemConfig.bUnisWork)
                    {
                        if (m_colLst.Visible("TDS_CODE_TA"))
                        {
                            lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.WorkTypeInfo.GetCodeName(emp.Work));
                        }
                        if (m_colLst.Visible("TDS_CODE_PAYROLL"))
                        {
                            lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.WorkMoneyInfo.GetCodeName(emp.Money));
                        }
                    }
                    if (SystemConfig.bUnisMeal)
                    {
                        if (m_colLst.Visible("TDS_CODE_MEAL"))
                        {
                            lsvEmployee.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.MealTypeInfo.GetMealType(emp.Meal));
                        }
                    }

                    int nFingerCount = 0, nCardCount = 0, nFaceCount = 0, nIrisCount = 0;
                    nCardCount = dbFunc.GetUserCard(user.ID).Count; // SystemConfig.UserCardInfo.GetUserCardList(user.ID).Count;

                    // 지문 카운트                
                    if (isFPAndFAUp)
                    {  //if (usrFinger == null || usrFinger.TextFIR == null)
                        if (usrFinger == null || string.IsNullOrEmpty(usrFinger.strTextFIR))
                        {
                            if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                                lsvEmployee.Items[index].SubItems[colIndex++].Text = "0";
                            if (Global.BioAPI_fastSearch != null)
                                Global.BioAPI_fastSearch.RemoveUser((uint)id);
                        }
                        else
                        {
                            UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                            tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                            tFir.TextFIR = usrFinger.strTextFIR;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                            UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                            inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                            inFir.InputFIR.TextFIR = tFir;
                            UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                            UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                            export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                            nFingerCount = pExportData.FingerNum;

                            if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                                lsvEmployee.Items[index].SubItems[colIndex++].Text = nFingerCount.ToString();

                            // 지문 정보 읽어서 리스트 추가하자(유사지문 체크위해 로그온 사용자 범위아니라도 모두 추가함)
                            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                            {
                                Global.BioAPI_fastSearch.RemoveUser((uint)id);// DeleteFpDataFromFastSearchDB(d_id);
                                UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                                Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usrFinger.ID, out sampleInfo);
                            }
                        }
                    }
                    else
                    {
                        if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                            nFingerCount = Convert.ToInt32(lsvEmployee.Items[index].SubItems[colIndex++].Text);
                        else
                            nFingerCount = user.FingerCount;
                    }
                    // 카드 개수
                    if (m_colLst.Visible("TDS_CARD_COUNT"))
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = nCardCount.ToString();
                    // 얼굴 개수                
                    if (isFPAndFAUp)
                    {
                        if (usrFace == null || usrFace.Face == null)
                        {
                            if (m_colLst.Visible("TDS_FACE_COUNT"))
                                lsvEmployee.Items[index].SubItems[colIndex++].Text = "0";
                        }
                        else
                        {
                            byte[] bArr = new byte[4];
                            Common.memcpy(bArr, 0, usrFace.Face, 8, 4);
                            nFaceCount = BitConverter.ToInt32(bArr, 0);
                            user.FingerCount = nFaceCount;

                            if (m_colLst.Visible("TDS_FACE_COUNT"))
                                lsvEmployee.Items[index].SubItems[colIndex++].Text = nFaceCount.ToString();
                        }
                    }
                    else
                    {
                        if (m_colLst.Visible("TDS_FACE_COUNT"))
                            nFaceCount = Convert.ToInt32(lsvEmployee.Items[index].SubItems[colIndex++].Text);
                        else
                            nFaceCount = user.FaceCount;
                    }
                    // 홍채 개수                
                    if (isFPAndFAUp)
                    {
                        if (usrIris == null || usrIris.Iris == null)
                        {
                            if (m_colLst.Visible("TDS_IRIS_COUNT"))
                                lsvEmployee.Items[index].SubItems[colIndex++].Text = "0";
                        }
                        else
                        {
                            byte[] bArr = new byte[4];
                            Common.memcpy(bArr, 0, usrIris.Iris, 8, 4);
                            nIrisCount = BitConverter.ToInt32(bArr, 0);
                            user.IrisCount = nIrisCount;

                            if (m_colLst.Visible("TDS_IRIS_COUNT"))
                                lsvEmployee.Items[index].SubItems[colIndex++].Text = nIrisCount.ToString();
                        }
                    }
                    else
                    {
                        if (m_colLst.Visible("TDS_IRIS_COUNT"))
                            nIrisCount = Convert.ToInt32(lsvEmployee.Items[index].SubItems[colIndex++].Text);
                        else
                            nIrisCount = user.IrisCount;
                    }
                    if (m_colLst.Visible("TDS_REG_SERVER"))
                    {
                        lsvEmployee.Items[index].SubItems[colIndex++].Text = user.RegServer == 0 ? "X" : "O";
                    }

                    if (nFingerCount == 0 && nCardCount == 0 && nFaceCount == 0 && nIrisCount == 0)
                        lsvEmployee.Items[index].ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor); //Color.Red;
                    else
                        lsvEmployee.Items[index].ForeColor = Color.White;
                }
                else
                {
                    InsertViewItemWithID(id);
                    return;
                }
            }
        }

        public void ModifyViewItemWithCode(JOB job, MultiLanUnique col, string code, string name)
        {
            lock (_syncLock)
            {
                for (int index = 0; index < lsvEmployee.Items.Count; index++)
                {
                    int colIndex = 1;

                    if (m_colLst.Visible("TDS_NAME"))
                        colIndex++;
                    if (m_colLst.Visible("TDS_UNIQUEID"))
                        colIndex++;
                    if (m_colLst.Visible("TDS_LOCATION"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_LOCATION && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_BRANCH"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_BRANCH && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_DEPARTMENT"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_DEPARTMENT && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_TITLE"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_TITLE && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_AUTHORITY"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_AUTHORITY && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_ACCESSGROUP"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_ACCESSGROUP && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_CODE_TA"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_CODE_TA && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_CODE_PAYROLL"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_CODE_PAYROLL && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }
                    if (m_colLst.Visible("TDS_CODE_MEAL"))
                    {
                        colIndex++;
                        if (col == MultiLanUnique.TDS_CODE_MEAL && code == Common.GetCode(lsvEmployee.Items[index].SubItems[colIndex].Text))
                        {
                            if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                            else if (job == JOB.PROC_DELETE)
                                lsvEmployee.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            continue;
                        }
                    }



                }
            }
        }

        public void DeleteViewItemWithID(int uid)
        {
            lock (_syncLock)
            {
                int nindex = GetListItemWithID(uid);
                if (nindex >= 0)
                {
                    lsvEmployee.Items[nindex].Remove();

                    if (lsvEmployee.Paging)
                        lsvEmployee.DeleteItemUserList(nindex);

                    //DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
                    if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                    {
                        Global.BioAPI_fastSearch.RemoveUser((uint)uid);// DeleteFpDataFromFastSearchDB(d_id);
                    }

                    if (lsvEmployee.Paging)
                        pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvEmployee.m_AllUserCount);
                    else
                        pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGEMPLOYEELIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvEmployee.Items.Count);
                }
            }
        }

        public void ChangeBlacklistWithID(int id)
        {
            // 사용자 뷰에서 삭제하고 블랙리스트 뷰에 추가함.

            int nItem = GetListItemWithID(id);
            if (nItem >= 0)
                lsvEmployee.Items[nItem].Remove();

            if (onChangeBlacklist != null)
                onChangeBlacklist(JOB.PROC_INSERT, id);
        }

        void ctmPopup_onClick(ClickType type)
        {
            m_lstMenu.Hide();
            if (type == ClickType.Refresh)
            {
                WaitDialog.Show(false);
                WaitDialog.Message(Global.strProcessing);

                RefreshData();
                //SetImgList();
                WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_INIT_EMPLOYELIST));
                SetListData();
                WaitDialog.Close();
            }
            else if (type == ClickType.SetColumns)
            {
                SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Employee);
                if (setColumn.ShowDialog(this) == DialogResult.OK)
                {
                    FileManager fileMgr = new FileManager();
                    string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\EmployeeListColumn.dat", Global.StartupPath));

                    //string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));

                    InitControlText();
                    SetListData();

                }
            }
            else if (type == ClickType.Find)
            {
                FindUserFm dlg = new FindUserFm(Global.USER_EMPLOYE);
                dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick += dlg_onDoubleClick;
                dlg.ShowDialog(this);
                dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick -= dlg_onDoubleClick;
            }
            else if (type == ClickType.Save)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv) |*.csv";
                sfd.FileName = string.Format("EmployeeViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
                if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                    return;
                }

                WaitDialog.Show(true);
                WaitDialog.Message(Global.strProcessing);

                lsvEmployee.SaveTextFile(sfd.FileName, 1, true);
                WaitDialog.Close();
            }

        }



        private void mnuRefresh_Click(object sender, EventArgs e)
        {
            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);
            RefreshData();
            //SetImgList();
            SetListData();
            WaitDialog.Close();
        }

        private void mnuSetColumn_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Employee);
            if (setColumn.ShowDialog(this) == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\EmployeeListColumn.dat", Global.StartupPath));
                //string[] strTemp = strReadDat.Split(new char[] { ',' });
                m_colLst.Set(strReadDat.Split(','));

                InitControlText();
//                SetListData();

            }
        }

        private void mnu_findUser_Click(object sender, EventArgs e)
        {
            FindUserFm dlg = new FindUserFm(Global.USER_EMPLOYE);
            dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.ShowDialog(this);
            dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
        }

        void dlg_onFind(int id, int page)
        {
            if (lsvEmployee.Paging == true)
            {
                lsvEmployee.m_Page = page;
                //lsvEmployee.MovePage();
                SetListData();
                
                int idx = lsvEmployee.Items.IndexOfKey(id.ToString());
                if (idx > -1)
                {
                    lsvEmployee.SelectedItems.Clear();
                    lsvEmployee.Items[idx].EnsureVisible();
                    lsvEmployee.Items[idx].Selected = true;
                    lsvEmployee.Items[idx].Focused = true;
                }
            }
            else
            {
                int idx = lsvEmployee.Items.IndexOfKey(id.ToString());
                if (idx > -1)
                {
                    lsvEmployee.SelectedItems.Clear();
                    lsvEmployee.Items[idx].EnsureVisible();
                    lsvEmployee.Items[idx].Selected = true;
                    lsvEmployee.Items[idx].Focused = true;
                }
            }
            
        }

        void dlg_onDoubleClick(int uid, int page)
        {
            if (lsvEmployee.Paging == false)
            {
                if (lsvEmployee.Items.IndexOfKey(uid.ToString()) < 0) return;
            }
                
            if (uid < 0) return;

#if _UNIS_BASIC
            InfoEmployeeFm_Basic upDlg = new InfoEmployeeFm_Basic(JOB.PROC_MODIFY);
            upDlg.onUpdate += new InfoEmployeeFm_Basic.UpdateDelegate(upDlg_onUpdate);
            upDlg.UserID = uid;
            upDlg.ShowDialog(this);
#else
            
            InfoEmployeeFm upDlg = new InfoEmployeeFm(JOB.PROC_MODIFY);
            upDlg.onUpdate += new InfoEmployeeFm.UpdateDelegate(upDlg_onUpdate);
            upDlg.UserID = uid;
            upDlg.ShowDialog(this);
#endif
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_add)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER));
                return;
            }

#if _UNIS_BASIC
            InfoEmployeeFm_Basic addDlg = new InfoEmployeeFm_Basic(JOB.PROC_INSERT);
            addDlg.onUpdate += new InfoEmployeeFm_Basic.UpdateDelegate(addDlg_onUpdate);
            addDlg.ShowDialog(this);
#else
            InfoEmployeeFm addDlg = new InfoEmployeeFm(JOB.PROC_INSERT);
            addDlg.onUpdate += new InfoEmployeeFm.UpdateDelegate(addDlg_onUpdate);
            addDlg.ShowDialog(this);
#endif
        }

        private void lsvEmployee_PageChanged(object sender, EventArgs e)
        {
            if(lsvEmployee.m_Page == 0)
            {
                //전체 페이지 설정
                List<User> userList = SystemConfig.UserInfo.GetUsers(Global.USER_EMPLOYE, 1);
                int nTotalCount = userList.Count();
                lsvEmployee.m_TotalPages = nTotalCount / lsvEmployee.m_PageRowCount;

                if (nTotalCount % lsvEmployee.m_PageRowCount > 0)
                    lsvEmployee.m_TotalPages++;

                lsvEmployee.AddComboPage();
                lsvEmployee.m_Page = 1;
            }

            SetListData();
            
        }

        private void lsvEmployee_MouseClick(object sender, MouseEventArgs e)
        {
            // 사용안함
            //if (e.Button == System.Windows.Forms.MouseButtons.Right)
            //{
            //    if (!m_loadingCircle.Visible)
            //        m_lstMenu.Show(lsvEmployee);
            //}
        }

        private void lsvEmployee_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_mod)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MOD_USER));
                return;
            }

            if (lsvEmployee.SelectedItems.Count < 1) return;
            int uid = Convert.ToInt32(lsvEmployee.SelectedItems[0].SubItems[1].Text);
            if (uid < 0) return;

#if _UNIS_BASIC
            InfoEmployeeFm_Basic upDlg = new InfoEmployeeFm_Basic(JOB.PROC_MODIFY);
            upDlg.onUpdate += new InfoEmployeeFm_Basic.UpdateDelegate(upDlg_onUpdate);
            upDlg.UserID = uid;
            upDlg.ShowDialog(this);
#else
            InfoEmployeeFm upDlg = new InfoEmployeeFm(JOB.PROC_MODIFY);
            upDlg.onUpdate += new InfoEmployeeFm.UpdateDelegate(upDlg_onUpdate);
            upDlg.UserID = uid;
            upDlg.ShowDialog(this);
#endif
        }

        //private void lsvEmployee_onSelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (lsvEmployee.SelectedItems.Count < 1) return;
        //    int uid = Convert.ToInt32(lsvEmployee.SelectedItems[0].SubItems[1].Text);
        //    string strFPNo = GetColumnValue(lsvEmployee.SelectedIndices[0], "TDS_FINGERPRINT_COUNT");
        //    string strCardNo = GetColumnValue(lsvEmployee.SelectedIndices[0], "TDS_CARD_COUNT");
        //    string strFaceNo = GetColumnValue(lsvEmployee.SelectedIndices[0], "TDS_FACE_COUNT");
        //    ChangeUserView(uid, strFPNo, strCardNo, strFaceNo);
        //}

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_del)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER));
                return;
            }

            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);

            CodeNames cns = new CodeNames();
            for (int i = 0; i < lsvEmployee.Items.Count; i++)
            {
                if (lsvEmployee.Items[i].Checked)
                    cns.Add(lsvEmployee.Items[i].SubItems[1].Text, "");
            }

            DeleteConfirmFm dletefm = new DeleteConfirmFm(MainClassType.Employee, cns);
            WaitDialog.Close();
            dletefm.onDelete += new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
            dletefm.ShowDialog(this);
            
        }

        void addDlg_onUpdate(JOB info, int id)
        {
            if (info != JOB.PROC_INSERT) return;

            //UserPicture upic = SystemConfig.UserPictureInfo.GetUserPicture(id);
            //if (upic != null && upic.Picture.Length == SIZE.PICTURE_BUFF)
            //    SetUserPictureImgList(upic);

            InsertViewItemWithID(id);
        }

        void upDlg_onUpdate(JOB info, int id)
        {
            if (info == JOB.PROC_BLACKLIST)
                ChangeBlacklistWithID(id);

            if (info != JOB.PROC_MODIFY) return;

            ModifyViewItemWithID(id);

        }



        void dletefm_onDelete(int id, bool isSucces)
        {
            if (isSucces)
                DeleteViewItemWithID(id);
        }

        private int GetListItemWithID(int id)
        {
            int nCount = lsvEmployee.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (Convert.ToInt32(lsvEmployee.Items[i].SubItems[1].Text) == id)
                    return i;

            }
            return -1;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            //pnlUserInfo.Visible = false;
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        //private bool SetBioBSPInfo()  // 일단 현재 BSP 정보 읽고 수정항목 수정한후 다시 설정함.
        //{
        //    // UCBioAPI 기본값 셋팅
        //    m_initInfo0 = new UCBioAPI.Type.INIT_INFO_0();

        //    uint err = Global.ucBioAPI.GetInitInfo(out m_initInfo0);
        //    if (err != UCBioAPI.Error.NONE)
        //    {
        //        AlarmMsgPopup.Show(string.Format("Failed to get init information! (Error : 0x{0:D2}x)", err));
        //        return false;
        //    }
        //    m_initInfo0.StructureType = 0;
        //    m_initInfo0.MaxFingersForEnroll = (uint)SystemConfig.ServerConfig.FingerPrint.regFpNum;	// 최대 지문 등록 갯수
        //    m_initInfo0.NecessaryEnrollNum = 0;			// 최소 지문 등록 갯수
        //    m_initInfo0.SamplesPerFinger = 2;			//한지문당 저장 템플릿 2개
        //    m_initInfo0.DefaultTimeout = 10000;			// 10초내 입력
        //    m_initInfo0.SecurityLevelForEnroll = 5;		// 등록 인증 레벨
        //    m_initInfo0.SecurityLevelForVerify = 6;		// 1:1 인증 레벨
        //    m_initInfo0.SecurityLevelForIdentify = 5;	// 1:N 인증 레벨

        //    err = Global.ucBioAPI.SetInitInfo(m_initInfo0);
        //    if (err != UCBioAPI.Error.NONE)
        //    {
        //        AlarmMsgPopup.Show(string.Format("Failed to set init information! (Error : 0x{0:D2}x)", err));
        //        return false;
        //    }

        //    // 지문 등록시 콜백 등록
        //    //UCBioAPI.Type.INIT_INFO_0 initInfo1 = new UCBioAPI.Type.INIT_INFO_0();
        //    //initInfo1.StructureType = 1;  // must be set 1

        //    //Global.ucBioAPI.SetInitInfo(initInfo1);

        //    //INIT_INFO_1 initInfo1;
        //    //memset(&initInfo1, 0, sizeof(UCBioAPI_INIT_INFO_1));
        //    //initInfo1.StructureType = 1;  // must be set 1
        //    //initInfo1.CallbackType = 0;
        //    //initInfo1.CallbackFunction = MyEnrollCallbackFunction;
        //    //initInfo1.CallbackUserParam = NULL;

        //    //err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 1, &initInfo1);

        //    return true;
        //}

        //private bool InitializeFastSearchEngine()
        //{
        //    // 지문 체크 레벨 지정
        //    SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;

        //    // 유사지문 등록여부
        //    if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0 || SystemConfig.ServerConfig.Gerneral.blacklist == 1) // 허용안함 ==> Fast Search 사용 ==> 없으면 생성, 블랙리스트 사용시 동일지문 체크위해 사용함.
        //    {
        //        if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == false)
        //        {
        //            m_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
        //            uint err = m_fastSearch.InitEngine();
        //            if (err == UCBioAPI.Error.NONE)
        //            {
        //                SystemConfig.ServerConfig.FingerPrint.InitFastSearch = true;
        //            }
        //            else
        //            {
        //                AlarmMsgPopup.Show(string.Format("Failed to initialize FastSearch Engine! (Error : 0x{0:D2}x)", err));
        //                SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
        //            }
        //        }
        //    }
        //    else // 유사지문 허용 ==> Fast Search 필요없음 ==> 있으면 해지
        //    {
        //        if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
        //        {
        //            UCBioAPI.FastSearch fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
        //            uint err = fastSearch.InitEngine();
        //            //UCBioAPI_TerminateFastSearchEngine(sc.hUCBioAPI);

        //            SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
        //        }
        //    }
        //    return true;
        //}

        public bool CreateFingerDataList()
        {
            // 유사지문 체크 안할때는 메모리 풀 안만듦 ==> 로딩 시간 단축위해 by kks
            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == false) return true;  // 유사지문 등록허용 함 ==> FastSearch Engine 사용안함
            //stFingerData	*pFD;

            Global.BioAPI_fastSearch.ClearDB();

            //UserFinger[] usrFingerArr = SystemConfig.UserFingerInfo.GetUserFingers().ToArray();
            DBFunction dbFunc = new DBFunction();
            List<UserFinger> usrFingers = dbFunc.GetUserFingerList();
            if (usrFingers == null) return false;
            UserFinger[] usrFingerArr = usrFingers.ToArray();
            for (int i = 0; i < usrFingerArr.Length; i++)
            {
                UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                tFir.IsWideChar = usrFingerArr[i].IsWideChar == 0 ? false : true;
                tFir.TextFIR = usrFingerArr[i].strTextFIR;// Common.GetString(usrFingerArr[i].TextFIR, 0, usrFingerArr[i].TextFirSize);
                UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFir.InputFIR.TextFIR = tFir;
                UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usrFingerArr[i].ID, out sampleInfo);


                //UCBioAPI_FIR_TEXTENCODE tFIR;
                //tFIR.IsWideChar = d_iswidechar;
                //tFIR.TextFIR = (char*)d_textfir;
                //UCBioAPI_INPUT_FIR inFIR;
                //inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
                //inFIR.InputFIR.TextFIR = &tFIR;

                //UCBioAPI_RETURN err = UCBioAPI_AddFIRToFastSearchDB(sc.hUCBioAPI, &inFIR, d_id, NULL);

#if _MAKE_TEMPLATE

			// 템프릿을 추출하여 저장
			CreateDirectoryWithFullPath("c:\\Template");

			CString strFile;
			// Text FIR을 따로 저장 by kks
			strFile.Format("c:\\Template\\%08d.fir", d_id);
			FILE* fp = fopen(strFile, "wb");
			if(fp)
			{
				fwrite(d_textfir, 1, l_textfir, fp); 
				fclose(fp);
			}

			UCBioAPI_EXPORT_DATA ExportData; memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));

			if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
			else // 기본 UNION Type
				err = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &inFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400); 

			int nIndex = 0;
			for(int i =0; i < ExportData.FingerNum; i ++)
			{
				strFile.Format("c:\\Template\\%08d_%d_0.min", d_id, nIndex);
				FILE* fp = fopen(strFile, "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[0].Data, 1, ExportData.FingerInfo[i].TemplateInfo[0].Length,fp); 
					fclose(fp);
				}
				strFile.Format("c:\\Template\\%08d_%d_1.min", d_id, nIndex);
				fp = fopen(strFile, "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[1].Data, 1, ExportData.FingerInfo[i].TemplateInfo[1].Length,fp); 
					fclose(fp);
				}
				nIndex ++;
			}
			UCBioAPI_FreeExportData(&ExportData);

#endif // _MAKE_TEMPLATE


            }
            return false;
        }

        private void btnSendUserToTerminal_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_send)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL));
                return;
            }

            if (!SystemConfig.LogonInfo.auth.TerminalMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR));
                return;
            }

            if (lsvEmployee.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_SelectList = lsvEmployee.CheckedItems.Cast<ListViewItem>().Select(item => item.SubItems[1].Text).ToList();
            dlg.m_SendType = unis.socket.SocketManager.CMD.SEND_USER3;
            dlg.ShowDialog(this);

        }

        private void btnTerminalUsrMgr_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Emp_terminalMgm)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR));
                return;
            }

            TerminalUsrMgrFm dlg = new TerminalUsrMgrFm();
            dlg.onUpdate += new TerminalUsrMgrFm.UpdateDelegate(dlg_onUpdate);
            dlg.ShowDialog(this);
            dlg.Dispose();

        }

        void dlg_onUpdate(JOB info, int id)
        {
            if (info == JOB.PROC_MODIFY) // 일반 사용자일 경우
            {
                this.SafeInvoke(l => ModifyViewItemWithID(id));
            }
            else if (info == JOB.PROC_BLACKLIST) // 블랙리스트일 경우 
            {
                this.SafeInvoke(l =>ChangeBlacklistWithID(id));
            }
        }

        private void btnSearchAuthMethod_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER));
                return;
            }

            SearchAuthTypeFm dlg = new SearchAuthTypeFm();
            dlg.JobType = JOB.CLASS_EMPLOYE;
            dlg.ShowDialog(this);
        }

        private void btnMobileKeyMgr_Click(object sender, EventArgs e)
        {
            unis.presentation.view.employee.mobileKey.MobileKeyMgrFm dlg = new employee.mobileKey.MobileKeyMgrFm();
            dlg.ShowDialog();

        }

        private void ucEmployee_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Height - pnlTop.Height);

            if (m_loadingCircle != null)
                m_loadingCircle.Location = new Point(lsvEmployee.Width / 2, lsvEmployee.Height / 2);
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            // button 사이 | 그려주기
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnFind.Location.X + btnFind.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnFind.Location.X + btnFind.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSetColumns.Location.X + btnSetColumns.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSetColumns.Location.X + btnSetColumns.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnRefresh.Location.X + btnRefresh.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnRefresh.Location.X + btnRefresh.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSave.Location.X + btnSave.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSave.Location.X + btnSave.Size.Width + 11, 22, 1, 12));


            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));

        }

        private void btnClearCardNum_Click(object sender, EventArgs e)
        {
            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            foreach (User usr in SystemConfig.UserInfo.GetUsers())
            {
                string str;
                str = string.Format("where L_ID = {0}", usr.ID);
                byte retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 1, str,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, usr.Name, Common.GetLength(usr.Name));

                //UpdateCardInfo(usr.ID);

                Thread.Sleep(10);
            }

            WaitDialog.Close();
        }

        void ChangeUserView(int uid, string fpNo, string cardNo, string faceNo, string irisNo)
        {
            if (m_selectedUser == uid && pnlUserInfo.Visible)
            {
                pnlUserInfo.Visible = false;
            }
            else
            {
                m_selectedUser = uid;
                pnlUserInfo.Visible = true;

                DBFunction dbFunc = new DBFunction();
                UserPicture usrPic = dbFunc.GetUserPictuer(uid);
                picUser.Image = usrPic == null ? null : usrPic.GetImage();

                User user = SystemConfig.UserInfo.GetUser(uid);
                txtUsrInfo_ID.Text = user.ID.ToString();
                txtUsrInfo_name.Text = user.Name;
                txtUsrInfo_notice.Text = user.UserMessage;

                byte[] auth_ex = new byte[2];
                Common.memcpy(auth_ex, 0, user.AuthValue);

                USER_PROPERTY up = new USER_PROPERTY();
                up.SetByte(auth_ex[0]);
                USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
                up_ex.SetByte(auth_ex[1]);

                chkFP.Checked = up.finger;
                chkFPCard.Checked = up.fpcard;
                chkPw.Checked = up.password;
                chkCard.Checked = up.card;
                chkFace.Checked = up_ex.face;
                chkIris.Checked = up_ex.iris;
                chkMobileKey.Checked = up_ex.mobilekey;

                if (up.operation)
                    rdbAuthAnd.Checked = true;
                else
                    rdbAuthOR.Checked = true;

                lblFPNo.Text = fpNo;
                lblCardNo.Text = cardNo;
                lblFaceNo.Text = faceNo;
                lblIrisNo.Text = irisNo;

                byte[] d_date = new byte[SIZE.DATEONLY + 10]; byte[] l_date = new byte[4];
                byte[] d_time = new byte[SIZE.TIMEONLY + 10]; byte[] l_time = new byte[4];

                byte retVal = SocketManager.UDBClient.dbRecordRead(DBTable.tEnter, 2, string.Format("Where L_UID = {0} and L_Result = 0 order by C_Date desc, C_Time desc", uid),
                           "top 1 C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                           "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time
                           );

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                    strDate = strDate.Insert(4, "-").Insert(7, "-");
                    string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                    strTime = strTime.Insert(2, ":").Insert(5, ":");

                    txtUsrInfo_lastAuthTime.Text = string.Format("{0} {1}", strDate, strTime);
                }
                else
                {
                    txtUsrInfo_lastAuthTime.Text = "";
                }
            }

        }

        private string GetColumnValue(int row, string name)
        {
            for (int i = 0; i < lsvEmployee.Columns.Length; i++)
            {
                if (lsvEmployee.Columns[i].ColumnText == MultiLanguage.GetText(name))
                    return lsvEmployee.Items[row].SubItems[i].Text;
            }

            return null;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindUserFm dlg = new FindUserFm(Global.USER_EMPLOYE, lsvEmployee.m_PageRowCount);
            dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick += dlg_onDoubleClick;
            dlg.ShowDialog(this);
            dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick -= dlg_onDoubleClick;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);

            RefreshData();
            //SetImgList();
            WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_INIT_EMPLOYELIST));
            SetListData();
            WaitDialog.Close();
        }

        private void btnSetColumns_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Employee);
            if (setColumn.ShowDialog(this) == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\EmployeeListColumn.dat", Global.StartupPath));

                //string[] strTemp = strReadDat.Split(new char[] { ',' });
                m_colLst.Set(strReadDat.Split(','));

                InitControlText();
                SetListData();

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("EmployeeViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvEmployee.SaveTextFile(sfd.FileName, 1, true);
            WaitDialog.Close();
        }

        

        //byte UpdateCardInfo(int uid)
        //{
        //    byte retVal = (byte)UDBClient.DefRsp.RSP_OK;

        //    string strWhere;
        //    strWhere = string.Format("where L_UID={0}", uid);
        //    SocketManager.UDBClient.dbRecordDelete("iUserCard", strWhere);

        //    foreach (UserCard item in SystemConfig.UserCardInfo.GetUserCardList(uid))
        //    {
        //        retVal = SocketManager.UDBClient.dbRecordWrite("iUserCard", 2,
        //            "C_CardNum", UDBClient.DefColType.COL_VCHAR, item.CardNum, Common.GetLength(item.CardNum),
        //            "L_UID", UDBClient.DefColType.COL_LONG, uid, 4);

        //    }

        //    return retVal;
        //}

    }
}
