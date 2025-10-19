using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.presentation.view.visitor;
using unis.common;
using unis.common.file_IO;
using unis.datamodel;
using System.IO;
using UNIONCOMM.SDK.UCBioBSP;
using unis.presentation.popup;
using unis.socket;
using unis.controls;
using unis.socket.client;

namespace unis.presentation.view.visitor
{
    public partial class ucVisitorView : UserControl, IBasicStyle
    {
        public delegate void ChangeBlacklistHandler(JOB type, int uid);
        public event ChangeBlacklistHandler onChangeBlacklist;

        private LogManager log = new common.LogManager(LogType.Manager);
        private LogManager udb_log = new common.LogManager(LogType.Database);

        ImageList m_imglst;
        //bool m_isEventLine;

        //string[] m_listColumn = { "TDS_NAME", "TDS_SOCIALID", "TDS_LOCATION", "TDS_VISITOR_COMPANY", "TDS_VISITOR_INFO", "TDS_ACCESSGROUP", "TDS_VISIT_BRANCH", "TDS_VISIT_DEPARTMENT", "TDS_VISIT_PERSON", "TDS_VISIT_PURPOSE", "TDS_FINGERPRINT_COUNT", "TDS_CARD_COUNT" /*, "TDS_FACE_COUNT"*/ };
        const string m_listColumn = "TDS_NAME/120/true,TDS_SOCIALID/120/true,TDS_LOCATION/120/true,TDS_VISITOR_COMPANY/120/true,TDS_VISITOR_INFO/120/true,TDS_ACCESSGROUP/120/true,TDS_VISIT_BRANCH/120/true,TDS_VISIT_DEPARTMENT/120/true,TDS_VISIT_PERSON/120/true,TDS_VISIT_PURPOSE/120/true,TDS_FINGERPRINT_COUNT/120/true,TDS_CARD_COUNT/120/true";
        ColumnInfos m_colLst;

        ContextPopup m_lstMenu;
        LoadingCircle m_loadingCircle;
        ucListMenuPopup ctmPopup;

        public ucVisitorView()
        {
            InitializeComponent();

            m_colLst = new ColumnInfos();
            FileManager fileMgr = new FileManager();
            string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\VisitorListColumn.dat", Global.StartupPath));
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
            string strReadDatPerPage = fileMgr.ReadToEnd(string.Format(@"{0}\config\VisitorListPerPage.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strReadDatPerPage))
            {
                lsvVisitor.PageRowCount = 1000; //기본 1000개 나중에 기본값 정하여 수정
                fileMgr.Write(string.Format(@"{0}\config\VisitorListPerPage.dat", Global.StartupPath), "1000", System.IO.FileMode.Create);
            }
            else
            {
                lsvVisitor.PageRowCount = int.Parse(strReadDatPerPage);
            }

            m_loadingCircle = new LoadingCircle();
            m_loadingCircle.Location = new Point(21, 52);
            m_loadingCircle.Size = new System.Drawing.Size(50, 50);
            m_loadingCircle.Active = true;
            m_loadingCircle.InnerCircleRadius = 10;
            m_loadingCircle.OuterCircleRadius = 15;
            m_loadingCircle.SpokeThickness = 3;
            pnlMain.Controls.Add(m_loadingCircle);
            m_loadingCircle.BringToFront();

            // context menu
            ctmPopup = new ucListMenuPopup();
            ctmPopup.onClick += ctmPopup_onClick;
            m_lstMenu = new ContextPopup(ctmPopup);
            //m_lstMenu.Resizable = true;

        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR);

            //btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_VISITOR);
            //btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_VISITOR);

            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSetColumns.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            btnRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);

            //btnSearchAuthMethod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_METHOD_VISITOR);
            //mnuRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);
            //mnuSetColumn.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETCOLUMNS);
            //mnu_findUser.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            //int cCount = 0;
            this.lsvVisitor.ClearColumns();

            ColumnHeaderEx column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            column.Width = 25;
            //column.ImageIndex = cCount;
            this.lsvVisitor.AddColumn(column);
            column = new ColumnHeaderEx();
            column.ColumnText = MultiLanguage.GetText(MultiLanUnique.TDS_ID); // m_ResourceManager.GetString(item);
            column.Width = 80;
            //column.ImageIndex = cCount;
            this.lsvVisitor.AddColumn(column);

            foreach (ColumnInfo item in m_colLst.Gets())
            {
                string name = item.Name;
                int size = item.Size;
                bool visible = item.Visible;

                if (visible)
                {
                    column = new ColumnHeaderEx();
                    column.ColumnText = MultiLanguage.GetText(name); // m_ResourceManager.GetString(item);                    
                    column.Width = size;
                    //column.ImageIndex = cCount;
                    this.lsvVisitor.AddColumn(column);
                }
                else // 포함 안됨
                {
                    //column = new ColumnHeader();

                    //column.Text = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                    //column.Width = 0;
                    //column.TextAlign = HorizontalAlignment.Center;
                    //column.ImageIndex = cCount;
                    //this.lsvEmployee.Columns.Add(column);
                }
            }
            lsvVisitor.UpdateColumns();


            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            btnAdd.Font = font;
            btnDelete.Font = font;

            pophelpCtrl.TextFontName = font.Name;

            // 위치 지정
            //btnSearchAuthMethod.Location = new Point(pnlTop.Width - btnSearchAuthMethod.Size.Width - 60, 20);

            btnSave.Location = new Point(pnlTop.Width - btnSave.Size.Width - 60, 20);
            btnRefresh.Location = new Point(btnSave.Location.X - btnRefresh.Size.Width - 20, 20);
            btnSetColumns.Location = new Point(btnRefresh.Location.X - btnSetColumns.Size.Width - 20, 20);
            btnFind.Location = new Point(btnSetColumns.Location.X - btnFind.Size.Width - 20, 20);

            pnlTop.Invalidate();
        }

        public void InitData()
        {
            this.SafeInvoke(l => m_loadingCircle.Visible = true);

            //SetImgList();  // 리스트에 사용자 사진 보여줌
            SetListData();

            this.SafeInvoke(l =>
            {
                m_loadingCircle.Visible = false;
                //pnlMain.Controls.Remove(m_loadingCircle);
                //m_loadingCircle = null;

                btnAdd.Enabled = true;
                btnDelete.Enabled = true;
                //btnSearchAuthMethod.Enabled = true;
                //m_lstMenu.Visible = true;

                m_lstMenu.Hide();


                if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                    btnShwoSlideMenu.Visible = true;
                else
                    btnShwoSlideMenu.Visible = false;
            });


        }

        public void Destroy()
        {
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
        //    foreach (UserPicture up in SystemConfig.UserPictureInfo.GetUserPictures())
        //    {
        //        SetUserPictureImgList(up);
        //    }
        //    this.SafeInvoke(l => lsvVisitor.SmallImageList = m_imglst);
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

        private void SetListData()
        {
            if (!SystemConfig.LogonInfo.auth.VisitorMgr) return; // 출력 권한자만 볼수있음

            this.SafeInvoke(l =>
                {
                    lsvVisitor.ClearItems();
                    lsvVisitor.Refresh();
                });


            //List<User> users = SystemConfig.UserInfo.GetUsers(Global.USER_VISITOR, SystemConfig.ServerConfig.Gerneral.blacklist == 0 ? 0 : 1);
            List<User> users = SystemConfig.UserInfo.GetUsers(Global.USER_VISITOR, 1);

            if (lsvVisitor.Paging == false)
                this.SafeInvoke(l => lsvVisitor.BeginUpdate());
            int nCount = users.Count();

            List<User> userList = users;

            if (nCount > 0)
            { }
            DBFunction dbFunc = new DBFunction();
            List<ListViewItem> lviList = new List<ListViewItem>();
            for (int i = 0; i < nCount; i++)
            {
                int uid = userList[i].ID;
                int idx = -1;
                this.SafeInvoke(l => idx = GetListItemWithID(uid));
                if (idx >= 0)
                    continue;

                Visitor visitor = SystemConfig.VisitorInfo.GetVisitor(uid);
                if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                {
                    if (SystemConfig.LogonInfo.cOffice != visitor.Office && visitor.Office != Global.NONE_DEFINED) continue;
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                {
                    if (SystemConfig.LogonInfo.cOffice != visitor.Office && visitor.Office != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cPost != visitor.Post && visitor.Post != Global.NONE_DEFINED) continue;
                }
                //UserFinger usrfinger = SystemConfig.UserFingerInfo.GetUserFinger(uid);
                //UserPicture upic = SystemConfig.UserPictureInfo.GetUserPicture(uid);
                //               UserFace usrface = SystemConfig.UserFaceInfo.GetUserFace(uid);

                ListViewItem lvi = new ListViewItem("", uid.ToString());
                lvi.Name = uid.ToString();
                lvi.SubItems.Add(uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                if (m_colLst.Visible("TDS_NAME"))
                    lvi.SubItems.Add(userList[i].Name);
                if (m_colLst.Visible("TDS_SOCIALID"))
                    lvi.SubItems.Add(userList[i].Unique);
                if (m_colLst.Visible("TDS_LOCATION"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, userList[i].PassbackStatus));
                if (m_colLst.Visible("TDS_VISITOR_COMPANY"))
                    lvi.SubItems.Add(visitor.Company);
                if (m_colLst.Visible("TDS_VISITOR_INFO"))
                    lvi.SubItems.Add(visitor.Info);
                if (m_colLst.Visible("TDS_ACCESSGROUP"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, userList[i].AccessGroup));
                if (m_colLst.Visible("TDS_VISIT_BRANCH"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, visitor.Office));
                if (m_colLst.Visible("TDS_VISIT_DEPARTMENT"))
                    lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, visitor.Post));
                if (m_colLst.Visible("TDS_VISIT_PERSON"))
                    lvi.SubItems.Add(visitor.Target);
                if (m_colLst.Visible("TDS_VISIT_PURPOSE"))
                    lvi.SubItems.Add(visitor.Goal);

                int nFingerCount = 0, nCardCount = 0 /*, nFaceCount = 0*/;                
                nCardCount =  dbFunc.GetUserCard(uid).Count; // SystemConfig.UserCardInfo.GetUserCardList(userList[i].ID).Count;

                // 지문 카운트
                /*
                if (usrfinger == null)
                {
                    nFingerCount = 0;
                }
                else
                {
                    UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                    tFir.IsWideChar = usrfinger.IsWideChar == 0 ? false : true;
                    tFir.TextFIR = Common.GetString(usrfinger.TextFIR, 0, usrfinger.TextFirSize);
                    UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                    inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                    inFir.InputFIR.TextFIR = tFir;
                    UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                    export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                    nFingerCount = pExportData.FingerNum;

                }
                */
                if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                {
                    //lvi.SubItems.Add(nFingerCount.ToString());
                    lvi.SubItems.Add(userList[i].FingerCount.ToString());
                }

                // 카드 개수
                if (m_colLst.Visible("TDS_CARD_COUNT"))
                    lvi.SubItems.Add(nCardCount.ToString());


                //// 얼굴 개수
                //if (m_colLst.Visible("TDS_FACE_COUNT"))
                //{
                //    if (usrface == null || usrface.Face == null)
                //        lvi.SubItems.Add("0");
                //    else
                //    {
                //        byte[] bArr = new byte[4];
                //        Common.memcpy(bArr, 0, usrface.Face, 8, 4);
                //        nFaceCount = BitConverter.ToInt32(bArr, 0);
                //        lvi.SubItems.Add(nFaceCount.ToString());
                //    }
                //}
                if (m_colLst.Visible("TDS_FACE_COUNT"))
                {
                    //lvi.SubItems.Add(nFaceCount.ToString());
                    lvi.SubItems.Add(userList[i].FaceCount.ToString());
                }

                //if (nFingerCount == 0 && nCardCount == 0 /* && nFaceCount == 0*/)
                if (userList[i].FingerCount == 0 && nCardCount == 0 /* && nFaceCount == 0*/)
                    lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);  //Color.Red;

                /* Row Color
                if (m_isEventLine) //(this.lsvEmployee.Items.Count % 2 == 0)//짝수인경우
                {
                    lvi.BackColor = SystemColors.GradientInactiveCaption;
                    m_isEventLine = false;
                }
                else
                {
                    lvi.BackColor = Color.WhiteSmoke;
                    m_isEventLine = true;
                }
                 * */

                lviList.Add(lvi);

                //this.SafeInvoke(l => lsvEmployee.Items.Add(lvi));

                //if (i % 1000 == 0)
                //{
                //    this.SafeInvoke(l => lsvEmployee.EndUpdate());
                //    this.SafeInvoke(l => lsvEmployee.Items[lsvEmployee.Items.Count - 1].EnsureVisible());
                //    this.SafeInvoke(l => lsvEmployee.Refresh());
                //    this.SafeInvoke(l => lsvEmployee.BeginUpdate());
                //}
                if (lsvVisitor.Paging)
                    lsvVisitor.AddDatatable(lvi, i, nCount, true);
            }
            if( lsvVisitor.Paging == false )
                this.SafeInvoke(l => lsvVisitor.AddRangeItem(lviList.ToArray()));


            if (nCount > 0)
            { }
            if( lsvVisitor.Paging == false )
                this.SafeInvoke(l => lsvVisitor.EndUpdate());
            this.SafeInvoke(l =>
            {
                pophelpCtrl.TitleText = MultiLanguage.GetText(MultiLanUnique.TDS_USER_INFO);// "Employee List";
                pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGVISITORLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT),nCount);
            });

        }

        public void InsertViewItemWithID(int uid)
        {
            if (GetListItemWithID(uid) >= 0) return;

            DBFunction dbFunc = new DBFunction();
            User user = SystemConfig.UserInfo.GetUser(uid);
            if (user == null)
            {
                user = dbFunc.GetUser(uid);
                SystemConfig.UserInfo.Add(user);
            }
            Visitor visitor = SystemConfig.VisitorInfo.GetVisitor(uid);
            if (visitor == null)
            {
                visitor = dbFunc.GetVisitor(uid);
                SystemConfig.VisitorInfo.Add(visitor);
            }           

            ListViewItem lvi = new ListViewItem("", user.ID.ToString());
            lvi.Name = user.ID.ToString();
            lvi.SubItems.Add(user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
            if (m_colLst.Visible("TDS_NAME"))
                lvi.SubItems.Add(user.Name);
            if (m_colLst.Visible("TDS_SOCIALID"))
                lvi.SubItems.Add(user.Unique);
            if (m_colLst.Visible("TDS_LOCATION"))
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus));
            if (m_colLst.Visible("TDS_VISITOR_COMPANY"))
                lvi.SubItems.Add(visitor.Company);
            if (m_colLst.Visible("TDS_VISITOR_INFO"))
                lvi.SubItems.Add(visitor.Info);
            if (m_colLst.Visible("TDS_ACCESSGROUP"))
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup));
            if (m_colLst.Visible("TDS_VISIT_BRANCH"))
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, visitor.Office));
            if (m_colLst.Visible("TDS_VISIT_DEPARTMENT"))
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, visitor.Post));
            if (m_colLst.Visible("TDS_VISIT_PERSON"))
                lvi.SubItems.Add(visitor.Target);
            if (m_colLst.Visible("TDS_VISIT_PURPOSE"))
                lvi.SubItems.Add(visitor.Goal);

            int nFingerCount = 0, nCardCount = 0/*, nFaceCount = 0*/;
            nCardCount = dbFunc.GetUserCard(user.ID).Count;  // SystemConfig.UserCardInfo.GetUserCardList(user.ID).Count;

            // 지문 카운트            
            UserFinger usrFinger = dbFunc.GetUserFinger(uid);
            if (m_colLst.Visible("TDS_FINGERPRINT_COUNT"))
                //if (usrFinger == null || usrFinger.TextFIR == null)
                if (usrFinger == null || string.IsNullOrEmpty(usrFinger.strTextFIR))
                {
                    lvi.SubItems.Add("0");
                }
                else
                {
                    UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                    tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                    tFir.TextFIR = usrFinger.strTextFIR;//Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                    UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                    inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                    inFir.InputFIR.TextFIR = tFir;
                    UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                    export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                    nFingerCount = pExportData.FingerNum;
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
            //// 얼굴 개수
            //if (m_colLst.Visible("TDS_FACE_COUNT"))
            //    if (usrface == null || usrface.Face == null)
            //        lvi.SubItems.Add("0");
            //    else
            //    {
            //        byte[] bArr = new byte[4];
            //        Common.memcpy(bArr, 0, usrface.Face, 8, 4);
            //        nFaceCount = BitConverter.ToInt32(bArr, 0);
            //        lvi.SubItems.Add(nFaceCount.ToString());
            //    }

            if (nFingerCount == 0 && nCardCount == 0/* && nFaceCount == 0*/)
                lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);  //Color.Red;

            //if (m_isEventLine) //(this.lsvEmployee.Items.Count % 2 == 0)//짝수인경우
            //{
            //    lvi.BackColor = SystemColors.GradientInactiveCaption;
            //    m_isEventLine = false;
            //}
            //else
            //{
            //    lvi.BackColor = Color.WhiteSmoke;
            //    m_isEventLine = true;
            //}

            lsvVisitor.InsertItem(0, lvi);
            //lsvEmployee.Items.Add(lvi);
            //lsvEmployee.Items[lsvEmployee.Items.Count - 1].EnsureVisible();
            pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGVISITORLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvVisitor.Items.Count);
        }

        public void ModifyViewItemWithID(int id, bool isFPAndFAUp = true)
        {
            User user = SystemConfig.UserInfo.GetUser(id);
            Visitor visitor = SystemConfig.VisitorInfo.GetVisitor(id);
            //UserFinger usrfinger = SystemConfig.UserFingerInfo.GetUserFinger(id);

            UserFinger usrFinger = null;
            if (isFPAndFAUp)
            {
                DBFunction dbFunc = new DBFunction();
                usrFinger = dbFunc.GetUserFinger(id);
            }
            //UserPicture upic = SystemConfig.UserPictureInfo.GetUserPicture(id);
            //          UserFace usrface = SystemConfig.UserFaceInfo.GetUserFace(id);

            //if (m_imglst.Images.ContainsKey(id.ToString()))
            //    m_imglst.Images.RemoveByKey(id.ToString());
            //if (upic != null && upic.Picture.Length == SIZE.PICTURE_BUFF)
            //{
            //    SetUserPictureImgList(upic);
            //}

            int colIndex = 1;
            int index = GetListItemWithID(id);
            if (index > -1)
            {
                //lsvEmployee.Items[index].ImageKey = id.ToString(); // 사진 이미지 보여줌
                lsvVisitor.Items[index].SubItems[colIndex++].Text = user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                if (m_colLst.Visible("TDS_NAME"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = user.Name;
                if (m_colLst.Visible("TDS_SOCIALID"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = user.Unique;
                if (m_colLst.Visible("TDS_LOCATION"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus);
                if (m_colLst.Visible("TDS_VISITOR_COMPANY"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = visitor.Company;
                if (m_colLst.Visible("TDS_VISITOR_INFO"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = visitor.Info;
                if (m_colLst.Visible("TDS_ACCESSGROUP"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup);
                if (m_colLst.Visible("TDS_VISIT_BRANCH"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.BranchInfo, visitor.Office);
                if (m_colLst.Visible("TDS_VISIT_DEPARTMENT"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo, visitor.Post);
                if (m_colLst.Visible("TDS_VISIT_PERSON"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = visitor.Target;
                if (m_colLst.Visible("TDS_VISIT_PURPOSE"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = visitor.Goal;

                int nFingerCount = 0, nCardCount = 0/*, nFaceCount = 0*/;
                DBFunction dbFunc = new DBFunction();
                nCardCount = dbFunc.GetUserCard(user.ID).Count; // SystemConfig.UserCardInfo.GetUserCardList(user.ID).Count;

                // 지문 카운트                
                if (m_colLst.Visible("TDS_FINGERPRINT_COUNT") && isFPAndFAUp)
                {   //if (usrFinger == null || usrFinger.TextFIR == null)
                    if (usrFinger == null || string.IsNullOrEmpty(usrFinger.strTextFIR))
                    {
                        lsvVisitor.Items[index].SubItems[colIndex++].Text = "0";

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
                        lsvVisitor.Items[index].SubItems[colIndex++].Text = nFingerCount.ToString();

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
                    colIndex++;
                }
                // 카드 개수
                if (m_colLst.Visible("TDS_CARD_COUNT"))
                    lsvVisitor.Items[index].SubItems[colIndex++].Text = nCardCount.ToString();
                //// 얼굴 개수                
                //if (m_colLst.Visible("TDS_FACE_COUNT"))
                //    if (usrface == null || usrface.Face == null)
                //        lsvVisitor.Items[index].SubItems[colIndex++].Text = "0";
                //    else
                //    {
                //        byte[] bArr = new byte[4];
                //        Common.memcpy(bArr, 0, usrface.Face, 8, 4);
                //        nFaceCount = BitConverter.ToInt32(bArr, 0);
                //        lsvVisitor.Items[index].SubItems[colIndex++].Text = nFaceCount.ToString();
                //    }

                if (nFingerCount == 0 && nCardCount == 0/* && nFaceCount == 0*/)
                    lsvVisitor.Items[index].ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor); //Color.Red;
                else
                    lsvVisitor.Items[index].ForeColor = Color.White;
            }
            else
            {
                InsertViewItemWithID(id);
                return;
            }
        }

        public void ModifyViewItemWithCode(JOB job, MultiLanUnique col, string code, string name)
        {
            for (int index = 0; index < lsvVisitor.Items.Count; index++)
            {
                int colIndex = 1;

                if (m_colLst.Visible("TDS_NAME"))
                    colIndex++;
                if (m_colLst.Visible("TDS_SOCIALID"))
                    colIndex++;
                if (m_colLst.Visible("TDS_LOCATION"))
                {
                    colIndex++;
                    if (col == MultiLanUnique.TDS_LOCATION && code == Common.GetCode(lsvVisitor.Items[index].SubItems[colIndex].Text))
                    {
                        if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                        else if (job == JOB.PROC_DELETE)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        continue;
                    }
                }
                if (m_colLst.Visible("TDS_VISITOR_COMPANY"))
                    colIndex++;
                if (m_colLst.Visible("TDS_VISITOR_INFO"))
                    colIndex++;
                if (m_colLst.Visible("TDS_ACCESSGROUP"))
                {
                    colIndex++;
                    if (col == MultiLanUnique.TDS_AUTHORITY && code == Common.GetCode(lsvVisitor.Items[index].SubItems[colIndex].Text))
                    {
                        if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                        else if (job == JOB.PROC_DELETE)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        continue;
                    }
                }
                if (m_colLst.Visible("TDS_VISIT_BRANCH"))
                {
                    colIndex++;
                    if (col == MultiLanUnique.TDS_BRANCH && code == Common.GetCode(lsvVisitor.Items[index].SubItems[colIndex].Text))
                    {
                        if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                        else if (job == JOB.PROC_DELETE)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        continue;
                    }
                }
                if (m_colLst.Visible("TDS_VISIT_DEPARTMENT"))
                {
                    colIndex++;
                    if (col == MultiLanUnique.TDS_DEPARTMENT && code == Common.GetCode(lsvVisitor.Items[index].SubItems[colIndex].Text))
                    {
                        if (job == JOB.PROC_INSERT || job == JOB.PROC_MODIFY)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", code, name);
                        else if (job == JOB.PROC_DELETE)
                            lsvVisitor.Items[index].SubItems[colIndex].Text = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        continue;
                    }
                }
            }
        }

        public void DeleteViewItemWithID(int uid)
        {
            int nindex = GetListItemWithID(uid);
            if (nindex >= 0)
            {
                lsvVisitor.Items[nindex].Remove();
            }

            //DeleteFpDataFromFastSearchDB(d_id); // FastSearch에서 지문 삭제
            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
            {
                Global.BioAPI_fastSearch.RemoveUser((uint)uid);// DeleteFpDataFromFastSearchDB(d_id);
            }

            pophelpCtrl.MessageText = string.Format("{0} \r\r{1}: {2}", MultiLanguage.GetText(MultiLanUnique.TDS_REGVISITORLIST), MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), lsvVisitor.Items.Count);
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
            else if (info == JOB.PROC_MODIFY)
                ModifyViewItemWithID(id);
            else if (info == JOB.PROC_DELETE)
                DeleteViewItemWithID(id);
        }

        public void ChangeBlacklistWithID(int id)
        {
            // 사용자 뷰에서 삭제하고 블랙리스트 뷰에 추가함.

            int nItem = GetListItemWithID(id);
            if (nItem >= 0)
                lsvVisitor.Items[nItem].Remove();

            if (onChangeBlacklist != null)
                onChangeBlacklist(JOB.PROC_INSERT, id);
        }

        private int LIstIndex(int id)
        {
            for (int i = 0; i < lsvVisitor.Items.Count; i++)
            {
                if (Convert.ToInt32(lsvVisitor.Items[i].SubItems[1].Text) == id)
                    return i;
            }
            return -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Visitor_add)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ADD_VISITOR));
                return;
            }

            InfoVisitorFm addDlg = new InfoVisitorFm(JOB.PROC_INSERT);
            addDlg.onUpdate += new InfoVisitorFm.UpdateDelegate(addDlg_onUpdate);
            addDlg.ShowDialog();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Visitor_del)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_VISITOR));
                return;
            }

            CodeNames cns = new CodeNames();
            for (int i = 0; i < lsvVisitor.Items.Count; i++)
            {
                if (lsvVisitor.Items[i].Checked)
                    cns.Add(lsvVisitor.Items[i].SubItems[1].Text, "");
            }

            DeleteConfirmFm dletefm = new DeleteConfirmFm(MainClassType.Visitor, cns);
            dletefm.onDelete += new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
            dletefm.ShowDialog();
        }

        void dletefm_onDelete(int id, bool isSucces)
        {
            if (isSucces)
                DeleteViewItemWithID(id);
        }



        private int GetListItemWithID(int id)
        {
            int nCount = lsvVisitor.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (Convert.ToInt32(lsvVisitor.Items[i].SubItems[1].Text) == id)
                    return i;
            }
            return -1;
        }

        private void btnMethodSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnSearchAuthMethod_Click(object sender, EventArgs e)
        {
            unis.presentation.view.employee.SearchAuthTypeFm dlg = new unis.presentation.view.employee.SearchAuthTypeFm();
            dlg.JobType = JOB.CLASS_VISITOR;
            //dlg.m_ucBioAPI = m_ucBioAPI;
            dlg.ShowDialog();
        }

        private void RefreshData()
        {
            UDBClient udbClient = new UDBClient("RefreshVisitor");
            try
            {
                string Version = "";
                byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //udb_log.Info(string.Format("User Thread UDB Version : {0}", Version));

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

                List<User> users = SystemConfig.UserInfo.GetUsers(Global.USER_VISITOR, 1);

                foreach (User usr in users)
                {
                    SystemConfig.UserInfo.Remove(usr.ID);
                    SystemConfig.VisitorInfo.Remove(usr.ID);
                    //SystemConfig.UserFingerInfo.Remove(usr.ID);
                    //SystemConfig.UserCardInfo.Remove(usr.ID);
                    //SystemConfig.UserPictureInfo.Remove(usr.ID);
                    //              SystemConfig.UserFaceInfo.Remove(usr.ID);
                }

                DBFunction dbFunc = new DBFunction();
                dbFunc.onUpdateMsg += dbFunc_onUpdateMsg;

                dbFunc.GetVisitorListEx(SystemConfig.UserInfo, SystemConfig.VisitorInfo, udbClient);        //새로추가
                //foreach (Visitor vst in SystemConfig.VisitorInfo.GetVisitors())
                //{
                    //SystemConfig.UserFingerInfo.Add(dbFunc.GetUserFinger(vst.ID));
                    //SystemConfig.UserCardInfo.Add(dbFunc.GetUserCard(vst.ID));
                    //SystemConfig.UserPictureInfo.Add(dbFunc.GetUserPictuer(vst.ID));
                    //              SystemConfig.UserFaceInfo.Add(dbFunc.GetUserFace(vst.ID));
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

        void ctmPopup_onClick(ClickType type)
        {
            m_lstMenu.Hide();

            if (type == ClickType.Refresh)
            {
                WaitDialog.Show(false);
                WaitDialog.Message(Global.strProcessing);

                RefreshData();
                //SetImgList();
                WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_INIT_VISITORLIST));
                SetListData();
                WaitDialog.Close();
            }
            else if (type == ClickType.SetColumns)
            {
                SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Visitor);
                if (setColumn.ShowDialog() == DialogResult.OK)
                {
                    FileManager fileMgr = new FileManager();
                    string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\VisitorListColumn.dat", Global.StartupPath));
                    string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));

                    InitControlText();
                    SetListData();

                }
            }
            else if (type == ClickType.Find)
            {
                FindUserFm dlg = new FindUserFm(Global.USER_VISITOR);
                dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick += dlg_onDoubleClick;
                dlg.ShowDialog();
                dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
                dlg.onDoubleClick -= dlg_onDoubleClick;
            }
            else if (type == ClickType.Save)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv) |*.csv";
                sfd.FileName = string.Format("VisitorViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
                if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                    return;
                }

                WaitDialog.Show(true);
                WaitDialog.Message(Global.strProcessing);

                lsvVisitor.SaveTextFile(sfd.FileName, 1, true);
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
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Visitor);
            if (setColumn.ShowDialog() == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\VisitorListColumn.dat", Global.StartupPath));
                if (!string.IsNullOrEmpty(strReadDat))
                {
                    string[] strTemp = strReadDat.Split(new char[] { ',' });
                    m_colLst.Set(strReadDat.Split(','));
                }

                InitControlText();
                SetListData();

            }
        }

        private void mnu_findUser_Click(object sender, EventArgs e)
        {
            FindUserFm dlg = new FindUserFm(Global.USER_VISITOR);
            dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.ShowDialog();
            dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
        }

        void dlg_onFind(int id, int page)
        {
            if (lsvVisitor.Paging == false)
            {
                int idx = lsvVisitor.Items.IndexOfKey(id.ToString());
                if (idx > -1)
                {
                    lsvVisitor.SelectedItems.Clear();
                    lsvVisitor.Items[idx].EnsureVisible();
                    lsvVisitor.Items[idx].Selected = true;
                    lsvVisitor.Items[idx].Focused = true;
                }
            }
        }

        void dlg_onDoubleClick(int uid, int page)
        {
            if (lsvVisitor.Paging == false)            
                if (lsvVisitor.Items.IndexOfKey(uid.ToString()) < 0) return;
            if (uid < 0) return;

            InfoVisitorFm upDlg = new InfoVisitorFm(JOB.PROC_MODIFY);
            upDlg.onUpdate += new InfoVisitorFm.UpdateDelegate(upDlg_onUpdate);
            upDlg.UserID = uid;
            upDlg.ShowDialog();
        }

        private void lsvVisitor_MouseClick(object sender, MouseEventArgs e)
        {
            // 컨텍스트 메뉴 사용안함
            //if (e.Button == System.Windows.Forms.MouseButtons.Right)
            //{
            //    if (!m_loadingCircle.Visible)
            //        m_lstMenu.Show(lsvVisitor);
            //}
        }

        private void lsvVisitor_DoubleClick(object sender, MouseEventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Visitor_mod)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MOD_VISITOR));
                return;
            }

            if (lsvVisitor.SelectedItems.Count < 1) return;
            int uid = Convert.ToInt32(lsvVisitor.SelectedItems[0].SubItems[1].Text);
            if (uid < 0) return;

            InfoVisitorFm upDlg = new InfoVisitorFm(JOB.PROC_MODIFY);
            upDlg.onUpdate += new InfoVisitorFm.UpdateDelegate(upDlg_onUpdate);
            upDlg.UserID = uid;
            upDlg.ShowDialog();
        }

        private void ucVisitorView_Resize(object sender, EventArgs e)
        {
            pnlMain.Location = new Point(0, pnlTop.Height);
            pnlMain.Size = new Size(this.Width, this.Size.Height - pnlTop.Height);

            if (m_loadingCircle != null)
                m_loadingCircle.Location = new Point(lsvVisitor.Width / 2, lsvVisitor.Height / 2);
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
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

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindUserFm dlg = new FindUserFm(Global.USER_VISITOR);
            dlg.onClick += new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick += dlg_onDoubleClick;
            dlg.ShowDialog();
            dlg.onClick -= new FindUserFm.FindUserDelegate(dlg_onFind);
            dlg.onDoubleClick -= dlg_onDoubleClick;
        }

        private void btnSetColumns_Click(object sender, EventArgs e)
        {
            SetListColumnFm setColumn = new SetListColumnFm(ColumnType.Visitor);
            if (setColumn.ShowDialog() == DialogResult.OK)
            {
                FileManager fileMgr = new FileManager();
                string strReadDat = fileMgr.ReadToEnd(string.Format(@"{0}\config\VisitorListColumn.dat", Global.StartupPath));
                string[] strTemp = strReadDat.Split(new char[] { ',' });
                m_colLst.Set(strReadDat.Split(','));

                InitControlText();
                SetListData();

            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //Refresh 로 기능변경
            WaitDialog.Show(false);
            WaitDialog.Message(Global.strProcessing);

            RefreshData();
            //SetImgList();
            WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_INIT_VISITORLIST));
            SetListData();
            WaitDialog.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("VisitorViewList_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvVisitor.SaveTextFile(sfd.FileName, 1, true);
            WaitDialog.Close();
        }


    }
}
