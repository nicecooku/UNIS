using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.socket.client;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.meal.wizard
{
    public partial class WizardMealFm : BasicStyleFm
    {
        ucInitMeal m_init;
        ucMealCode m_mealCode;
        ucMealsCode m_mealsCode;
        ucMealPay m_mealPay;
        Control[] m_pages;
        int m_pageIndex;

        public WizardMealFm()
        {
            InitializeComponent();

            m_init = new ucInitMeal();
            m_mealCode = new ucMealCode();
            m_mealsCode = new ucMealsCode();
            m_mealPay = new ucMealPay();

            m_pages = new Control[4] { m_init, m_mealCode, m_mealsCode, m_mealPay };

            for (int i = 0; i < m_pages.Length; i++)
            {
                m_pages[i].Hide();
                m_pages[i].Dock = DockStyle.Fill;
                pnlPage.Controls.Add(m_pages[i]);
            }
            showPage(0);

            btnBack.Enabled = false;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WIZARD);

            lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITIALIZATION);
            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CHOOSE_INITMEALCODE);


            lblMealInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_INFO);

            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);
            btnBack.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PREV);
            btnNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NEXT);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblTree1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITIALIZATION);
            lblTree2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE);
            lblTree3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE);
            lblTree4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnBack.Font = Font;
            btnNext.Font = Font;
            btnFinish.Font = Font;
            btnCancel.Font = Font;

            m_init.InitFont(Font);
            m_mealCode.InitFont(Font);
            m_mealsCode.InitFont(Font);
            m_mealPay.InitFont(Font);
        }

        void showPage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pageIndex = i;
            m_pages[i].Show();
        }

        void hidePage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pages[i].Hide();
        }

        void next()
        {
            if (m_pageIndex == 0)
            {
                hidePage(m_pageIndex);
                showPage(m_pageIndex + 1);

                m_mealCode.RefreshData(m_init.rdbInit.Checked);


                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_2;
                btnBack.Enabled = true;
                lblMealInfo.Visible = true;
                picMealInfo.Visible = true;
            }
            else if (m_pageIndex == 1)
            {
                if (m_mealCode.GetItemsCount > 0)
                {
                    hidePage(m_pageIndex);
                    showPage(m_pageIndex + 1);
                    this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_3;
                }
                else
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOEXISTMEALCODE));// "끼니 코드를 추가하세요. 끼니 코드가 하나라도 존재해야 식수 코드를 생성할 수 있습니다.");

                m_mealsCode.m_listviewItem = m_mealCode.lsvMeal.Items;
                m_mealsCode.RefreshData(m_init.rdbInit.Checked);
            }
            else if (m_pageIndex == 2)
            {
                if (m_mealsCode.GetItemsCount > 0)
                {
                    hidePage(m_pageIndex);
                    showPage(m_pageIndex + 1);
                    this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_4;

                    m_mealPay.RefreshData(m_init.rdbInit.Checked);

                    btnNext.Enabled = false;
                    btnFinish.Visible = true;
                }
                else
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOEXISTMEALSCODE)); //"식수 코드를 추가하세요.");

                //btnBefore.Enabled = true;

            }

            UpdateMessage();
        }

        void before()
        {
            if (m_pageIndex > 0)
            {
                hidePage(m_pageIndex);
                showPage(m_pageIndex - 1);

                lblMealInfo.Visible = false;
                picMealInfo.Visible = false;
            }

            if (m_pageIndex == 0)
            {
                btnBack.Enabled = false;
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_1;
            }
            else if (m_pageIndex == 1)
            {
                btnBack.Enabled = true;
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_2;
            }
            else if (m_pageIndex == 2)
            {
                btnNext.Enabled = true;
                btnFinish.Visible = false;
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_3;
            }
            else if (m_pageIndex == 3)
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step4_4;

            UpdateMessage();
        }

        private void UpdateMessage()
        {
            Font fnt = new Font(this.Font, FontStyle.Bold);
            lblTree1.Font = base.Font;
            lblTree2.Font = base.Font;
            lblTree3.Font = base.Font;
            lblTree4.Font = base.Font;

            if (m_pageIndex == 0)
            {
                lblTree2.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITIALIZATION); //"초기화 설정";
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CHOOSE_INITMEALCODE); //"모든 식수 코드값을 초기화 할지 선택합니다.";
            }
            else if (m_pageIndex == 1)
            {
                lblTree2.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_CODE); // "끼니 코드 설정";
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_CODE1); // "각 끼니에 대한 정보를 설정합니다. 끼니코드를 조합하여 식수코드를 구성합니다.";
            }
            else if (m_pageIndex == 2)
            {
                lblTree3.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ADD_MEALCODE); //"식수 코드 설정";
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_CODE2); // "식수코드를 설정합니다. 기존 끼니코드를 조합하여 식수코드를 생성합니다.";
            }
            else if (m_pageIndex == 3)
            {
                lblTree4.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALPAY); // "식단가 설정";
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_PAY); // "각 끼니별 메뉴별 식단가를 설정합니다.";
            }
        }

        private void btnBefore_Click(object sender, EventArgs e)
        {
            before();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            next();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            try
            {
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                
                bool isSuccess = true;
                // 식수관리DB 초기화
                isSuccess = InitAllMealCode();
                // 식수 코드1
                if (isSuccess)
                    isSuccess = AddMealCode();
                // 식수 코드2
                if (isSuccess)
                    isSuccess = AddMealsCode();
                // 식대 설정
                if (isSuccess)
                    isSuccess = SetPay();

                if (isSuccess)
                {
                    SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.Close();
                }
                else
                {
                    SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);                    
                }
            }
            catch
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool InitAllMealCode()
        {
            byte retVal = SocketManager.UDBClient.dbRecordDelete("iMeal", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:iMeal] Fail to Delete Item");
                return false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("tMealType", "where C_Code <> '****'");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:tMealType] Fail to Delete Item");
                return false;
            }
            else
                unis.datamodel.SystemConfig.MealTypeInfo.Clear();
            retVal = SocketManager.UDBClient.dbRecordDelete("iMealpay", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:iMealpay] Fail to Delete Item");
                return false;
            }
            retVal = SocketManager.UDBClient.dbRecordDelete("tMealInfo", "");
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:tMealInfo] Fail to Delete Item");
                return false;
            }

            SystemConfig.MealTypeInfo.Clear();

            //m_mealCode.RefreshData();
            //m_mealsCode.RefreshData();
            //m_mealPay.RefreshData();

            return true;
        }

        private bool AddMealCode()
        {
            DBFunction dbFunc = new DBFunction();
            for (int i = 0; i < m_mealCode.lsvMeal.Items.Count; i++)
            {
                string strCode = m_mealCode.lsvMeal.Items[i].SubItems[0].Text;
                string strName = m_mealCode.lsvMeal.Items[i].SubItems[1].Text;
                int nMealType = 0;
                if (m_mealCode.lsvMeal.Items[i].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST))
                    nMealType = 0;
                else if (m_mealCode.lsvMeal.Items[i].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH))
                    nMealType = 1;
                else if (m_mealCode.lsvMeal.Items[i].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER))
                    nMealType = 2;
                else if (m_mealCode.lsvMeal.Items[i].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK))
                    nMealType = 3;
                else if (m_mealCode.lsvMeal.Items[i].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK))
                    nMealType = 4;
                string strMealLimit = m_mealCode.lsvMeal.Items[i].SubItems[3].Text;

                string strTime = m_mealCode.lsvMeal.Items[i].SubItems[4].Text;
                string[] strArrTime = strTime.Split('~');
                string strSTime = strArrTime[0].Trim();
                string strETime = strArrTime[1].Trim();

                //if (strSTime.Length > 4) strSTime = strSTime.Remove(0, strSTime.Length - 4);
                //strSTime = strSTime.Insert(strSTime.Length - 2, ":");
                //if (strSTime.Remove(1) != "+") strSTime = "0" + strSTime;
                //if (strETime.Remove(1) != "+") strETime = "0" + strETime;

                string sQuery = string.Format("INSERT INTO iMeal (C_Code, C_Name, L_MealType, L_MealLimit, C_MealTime1, C_MealTime2) VALUES ('{0}', '{1}', {2}, {3}, '{4}', '{5}') ",
                       strCode, strName, nMealType, strMealLimit, strSTime, strETime);

                byte retVal = SocketManager.UDBClient.dbExecuteQuery(sQuery);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST));

                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_MEAL_CODE1, LOG.PROC_INSERT, strCode);
                }
                else
                {
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING));
                    return false;
                }
            }
            return true;
        }

        private bool AddMealsCode()
        {
            string sWhere;
            string sQry;
            byte[] szCode = new byte[SIZE.CODE4 + 1];
            byte[] szCode2 = new byte[SIZE.CODE4 + 1];

            byte[] szName = new byte[SIZE.NAME + 1];
            byte[] l_name = new byte[4];

            string szPeriod;

            byte[] l_szCode = new byte[4];
            int i = 0;
            int nJob = 0;
            bool IsSuccess = false;
            byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;

            //2016.01.19 황덕하 : 미지정 정보도 추가해야 함.
            sWhere = string.Format("where C_Code = '{0}'", "****");
            retVal = SocketManager.UDBClient.dbRecordRead("tMealType", 2, sWhere,
                "C_Code", UDBClient.DefColType.COL_CHAR, szCode, szCode.Length, l_szCode,
                "C_Name", UDBClient.DefColType.COL_VCHAR, szName, szName.Length, l_name);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MealType mt = new MealType();
                mt.Code = Common.GetString(szCode, 0, BitConverter.ToInt32(l_szCode, 0));
                mt.Name = Common.GetString(szName, 0, BitConverter.ToInt32(l_name, 0));
                SystemConfig.MealTypeInfo.Add(mt);
            }
            //

            DBFunction dbFunc = new DBFunction();
            foreach (MealTypeInfo mealinfo in m_mealsCode.m_mealTypeList)
            {

                szPeriod = mealinfo.MealType.Period;// string.Format("{0}/{1}/{2}", chkPeriod.Checked ? 'Y' : 'N', dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"));


                sWhere = string.Format(" WHERE C_Code = '{0}' ", mealinfo.MealType.Code);
                retVal = SocketManager.UDBClient.dbRecordRead("tMealType", 1, sWhere,
                    "C_Code", UDBClient.DefColType.COL_CHAR, szCode, szCode.Length, l_szCode);

                string strCode = Common.GetString(szCode, 0, BitConverter.ToInt32(l_szCode, 0));
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    sQry = string.Format("UPDATE tMealType SET C_Name = '{0}', L_DayLimit = {1}, L_MonthLimit= {2}, C_Period = '{3}' WHERE C_Code = '{4}' ",
                        mealinfo.MealType.Name, mealinfo.MealType.DayLimit, mealinfo.MealType.MonthLimit, szPeriod, strCode);
                    nJob = 2;
                }
                else
                {
                    sQry = string.Format("INSERT INTO tMealType (C_Code, C_Name, L_DayLimit, l_MonthLimit, C_Period) VALUES ('{0}', '{1}', {2}, {3}, '{4}') ",
                        mealinfo.MealType.Code, mealinfo.MealType.Name, mealinfo.MealType.DayLimit, mealinfo.MealType.MonthLimit, szPeriod);
                    nJob = 1;
                }

                retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    sQry = string.Format("DELETE FROM tMealInfo WHERE C_Code1 = '{0}' ", strCode);
                    retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        IsSuccess = true;
                        for (i = 0; i < mealinfo.CodeList.Count; i++)
                        {
                            sQry = string.Format(" INSERT INTO tMealInfo (C_Code1, C_Code2) VALUES ('{0}', '{1}')",
                                mealinfo.MealType.Code, mealinfo.CodeList[i]);
                            retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
                            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                            {
                                return false;
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }

                if (IsSuccess)
                {
                    MealType mt = new MealType();
                    mt.Code = mealinfo.MealType.Code;
                    mt.Name = mealinfo.MealType.Name;
                    mt.DayLimit = mealinfo.MealType.DayLimit;
                    mt.MonthLimit = mealinfo.MealType.MonthLimit;
                    mt.Period = szPeriod;

                    switch (nJob)
                    {
                        case 1:
                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST));
                            SystemConfig.MealTypeInfo.Add(mt);
                            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_MEAL_CODE2, LOG.PROC_INSERT, mealinfo.MealType.Code);
                            break;
                        case 2:
                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
                            SystemConfig.MealTypeInfo.Update(mt);
                            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_MEAL_CODE2, LOG.PROC_MODIFY, mealinfo.MealType.Code);
                            break;
                        default:
                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_SETTING));
                            break;
                    }
                }
                else
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING));
                }
            }

            return true;
        }

        public bool SetPay()
        {
            string sValues = "";

            for (int i = 0; i < 5; i++)
            {
                switch (i)
                {
                    case 0:
                        sValues = string.Format(" {0}, {1}, {2}, {3}, {4} ", i, string.IsNullOrEmpty(m_mealPay.txtBreakfast1.Text) ? "0" : m_mealPay.txtBreakfast1.Text
                            , string.IsNullOrEmpty(m_mealPay.txtBreakfast2.Text) ? "0" : m_mealPay.txtBreakfast2.Text
                            , string.IsNullOrEmpty(m_mealPay.txtBreakfast3.Text) ? "0" : m_mealPay.txtBreakfast3.Text
                            , string.IsNullOrEmpty(m_mealPay.txtBreakfast4.Text) ? "0" : m_mealPay.txtBreakfast4.Text);
                        break;
                    case 1:
                        sValues = string.Format(" {0}, {1}, {2}, {3}, {4} ", i, string.IsNullOrEmpty(m_mealPay.txtLunch1.Text) ? "0" : m_mealPay.txtLunch1.Text
                            , string.IsNullOrEmpty(m_mealPay.txtLunch2.Text) ? "0" : m_mealPay.txtLunch2.Text
                            , string.IsNullOrEmpty(m_mealPay.txtLunch3.Text) ? "0" : m_mealPay.txtLunch3.Text
                            , string.IsNullOrEmpty(m_mealPay.txtLunch4.Text) ? "0" : m_mealPay.txtLunch4.Text);
                        break;
                    case 2:
                        sValues = string.Format(" {0}, {1}, {2}, {3}, {4} ", i, string.IsNullOrEmpty(m_mealPay.txtDinner1.Text) ? "0" : m_mealPay.txtDinner1.Text
                            , string.IsNullOrEmpty(m_mealPay.txtDinner2.Text) ? "0" : m_mealPay.txtDinner2.Text
                            , string.IsNullOrEmpty(m_mealPay.txtDinner3.Text) ? "0" : m_mealPay.txtDinner3.Text
                            , string.IsNullOrEmpty(m_mealPay.txtDinner4.Text) ? "0" : m_mealPay.txtDinner4.Text);
                        break;
                    case 3:
                        sValues = string.Format(" {0}, {1}, {2}, {3}, {4} ", i, string.IsNullOrEmpty(m_mealPay.txtLateSnack1.Text) ? "0" : m_mealPay.txtLateSnack1.Text
                            , string.IsNullOrEmpty(m_mealPay.txtLateSnack2.Text) ? "0" : m_mealPay.txtLateSnack2.Text
                            , string.IsNullOrEmpty(m_mealPay.txtLateSnack3.Text) ? "0" : m_mealPay.txtLateSnack3.Text
                            , string.IsNullOrEmpty(m_mealPay.txtLateSnack4.Text) ? "0" : m_mealPay.txtLateSnack4.Text);
                        break;
                    case 4:
                        sValues = string.Format(" {0}, {1}, {2}, {3}, {4} ", i, string.IsNullOrEmpty(m_mealPay.txtSnack1.Text) ? "0" : m_mealPay.txtSnack1.Text
                            , string.IsNullOrEmpty(m_mealPay.txtSnack2.Text) ? "0" : m_mealPay.txtSnack2.Text
                            , string.IsNullOrEmpty(m_mealPay.txtSnack3.Text) ? "0" : m_mealPay.txtSnack3.Text
                            , string.IsNullOrEmpty(m_mealPay.txtSnack4.Text) ? "0" : m_mealPay.txtSnack4.Text);
                        break;
                }
                string strQuery = string.Format("INSERT INTO iMealPay (L_MealType, L_Menu1, L_Menu2, L_Menu3, L_Menu4) Values ( {0} )", sValues);
                byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    return false;
                }
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_SET_MEAL_COST, LOG.PROC_APPLY, "");
            return true;
        }


    }
}
