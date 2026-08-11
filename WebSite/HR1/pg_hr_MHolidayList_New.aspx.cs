using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;
using DentaSoft;
using BL_Common;

namespace MetaCube.HR
{
    public partial class pg_hr_MHolidayList_New : System.Web.UI.Page
    {

        #region Variables_Declaration

        const byte pconstDataSet_Table_Holidaylist = 0;
        const byte pconstDataSet_Table_Holidaylistdetail = 0;

        WS_MetaCube.WS_HR objWS_HR;
        //int pvarDataSet_RowCounter;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdHolidayInformation_Edit = "Edit";
        const string pconst_grdHolidayInformation_Delete = "Delete";
        const string pconst_grdHolidayInformation_HolidayListID = "HolidayListID";
        const string pconst_grdHolidayInformation_CompanyID = "CompanyID";
        const string pconst_grdHolidayInformation_Date = "Date#";
        const string pconst_grdHolidayInformation_Description = "Description#";
        const string pconst_grdHolidayInformation_IsNationalHoliday = "IsNationalHoliday";
        const string pconst_grdHolidayInformation_Description1 = "Description1";
        const string pconst_grdHolidayInformation_City = "City";
        //const string pconst_grdHolidayInformation_CityID_Comp = "CityID#";
        const string pconst_grdHolidayInformation_Language = "Language";
        const string pconst_grdHolidayInformation_Createdby = "Createdby";
        const string pconst_grdHolidayInformation_CreationDate = "CreationDate";
        const string pconst_grdHolidayInformation_ModifyBy = "ModifyBy";
        const string pconst_grdHolidayInformation_ModificationDate = "ModificationDate";
        const string pconst_grdHolidayInformation_IsSalaryProcess = "IsSalaryProcess";



        const int pconst_grdHolidayInformation_ColIndex_Edit = 0;
        const int pconst_grdHolidayInformation_ColIndex_Delete = 1;
        const int pconst_grdHolidayInformation_ColIndex_HolidayListID = 2;
        const int pconst_grdHolidayInformation_ColIndex_CompanyID = 3;
        const int pconst_grdHolidayInformation_ColIndex_Date = 4;
        const int pconst_grdHolidayInformation_ColIndex_Description = 5;
        const int pconst_grdHolidayInformation_ColIndex_IsNationalHoliday = 6;
        const int pconst_grdHolidayInformation_ColIndex_Description1 = 7;
        const int pconst_grdHolidayInformation_ColIndex_City = 8;
        const int pconst_grdHolidayInformation_ColIndex_Language = 9;
        const int pconst_grdHolidayInformation_ColIndex_Createdby = 10;
        const int pconst_grdHolidayInformation_ColIndex_CreationDate = 11;
        const int pconst_grdHolidayInformation_ColIndex_ModifyBy = 12;
        const int pconst_grdHolidayInformation_ColIndex_ModificationDate = 13;
        const int pconst_grdHolidayInformation_ColIndex_IsSalaryProcess = 14;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion



        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_MHolidayList_New_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_MHolidayList_New_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion



        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varCompanyID, bool varFromPageLoad)
        {
            try
            {
                if ((Search_Detail_Information(varCompanyID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) || (Search_Detail_Information(varCompanyID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful))
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdHolidayInformation);
                    grdHolidayInformation.DataSource = (DataSet)ViewState["HR_HolidayList_New_Detail"];
                    grdHolidayInformation.DataBind();
                }

                if ((ViewState["HR_HolidayList_New_Detail"] as DataSet).Tables[0].Rows.Count != 0)
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varCompanyID,
                bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                if (varFromPageLoad == true)
                {
                    Sql_MyDataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdHolidayInformation);
                    ViewState["HR_HolidayList_New_Detail"] = Sql_MyDataSet.Copy();
                    (ViewState["HR_HolidayList_New_Detail"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    //Grid New Code
                    //*** Screen wise changes for parameter

                    returnVal = objWS_HR.HR_MHolodaylit_New_Search(Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), varCompanyID, Convert.ToInt32(cmbCalendar.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter);

                    if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                    {
                        Sql_MyDataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdHolidayInformation);
                    }
                }
                ViewState["HR_HolidayList_New_Detail"] = Sql_MyDataSet;
                Session["HR_HolidayList_Detail_Original"] = Sql_MyDataSet.Copy();
                Session["HR_HolidayList_DataAdapter"] = SQL_MyDataAdapter;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayInformation);
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
            return returnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_HolidayList_New_Detail"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdHolidayInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_HolidayList_New_Detail"] as DataSet).Tables[0], pconst_grdHolidayInformation_Date, pconst_grdHolidayInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdHolidayInformation, (ViewState["HR_HolidayList_New_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdHolidayInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdHolidayInformation_ColIndex_Date) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdHolidayInformation_IsNationalHoliday]) == false && Session["CityHolidayMappedDTO"] as List<CityHolidayMappedDTO> == null)
                    //{
                    //    ajxmngr.Alert("Please provide City for " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayInformation);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdHolidayInformation_Delete]) == false
                        && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdHolidayInformation_HolidayListID]) == 0)
                    {
                        int varCalendarID = Convert.ToInt32(cmbCalendar.SelectedValue == "" ? "0" : cmbCalendar.SelectedValue);
                        DateTime Date = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString());

                        bool varIsExists = objWS_HR.Check_calendar_Date(varCalendarID, Date);
                        if (!varIsExists)
                        {
                            ajxmngr.Alert("Given Holiday date Should be between Selected Calander Year!");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdHolidayInformation, i, pconst_grdHolidayInformation_Date, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ajxmngr.Alert(e.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_HolidayList_New_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdHolidayInformation_Delete] = false;
                                DataSet_Row[pconst_grdHolidayInformation_HolidayListID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["HR_HolidayList_New_Detail"] = SQL_MyDataSet_Detail_Information;
                                // grdHolidayInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdHolidayInformation_Edit] = true;
                                ViewState["HR_HolidayList_New_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdHolidayInformation.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_HolidayList_New_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdHolidayInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdHolidayInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdHolidayInformation_Delete].ToString()));
                    ViewState["HR_HolidayList_New_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdHolidayInformation_Date)
                {
                    ajxmngr.Alert((ViewState["HR_MHolidayList_New_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdHolidayInformation, varItemIndex, pconst_grdHolidayInformation_Date);
                }
                if (varColumnUniqueName == pconst_grdHolidayInformation_Description)
                {
                    ajxmngr.Alert("Please Provide Holiday Name.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdHolidayInformation, varItemIndex, pconst_grdHolidayInformation_Description);
                }
                //if (varColumnUniqueName == pconst_grdHolidayInformation_CityID_Comp)
                //{
                //    ajxmngr.Alert("Please Provide City.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdHolidayInformation, varItemIndex, pconst_grdHolidayInformation_CityID_Comp);
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            //varControlArrayList.Add(txtCompanyDec);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCompanyID.Value != "")
                                            {
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet(0, true);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayInformation);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        // #region Set_Component_Search_Attribues

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList) + ",'" + ViewState["HolidayID"].ToString() + "',0,0,true,0)");
        //}
        //#endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
        }

        protected void set_Login_Company()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)) || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompanyDec.Text = objLogin_Information.LoginCompany.ToString();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_MHolidayList_New_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Screen_Control_Text((ViewState["HR_MHolidayList_New_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmHolidaylist);

                    txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                    txtCompanyDec.Text = objLogin_Information.LoginCompany;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);


                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Description1].Visible = true;
                            grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Language].Visible = false;
                        }
                        else
                        {
                            grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Description1].Visible = false;
                            grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Language].Visible = true;
                        }
                    }
                    else
                    {
                        grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Description1].Visible = false;
                        grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Language].Visible = false;
                    }

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    Set_Validator_Error_Message();
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["HolidayListID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    set_Login_Company();
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //objWS_HR = new MetaCube.WebRef_Admin.WS_Admin();
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {


                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.HR_MHolidaylist_New_Insert(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(cmbCalendar.SelectedValue), (ViewState["HR_HolidayList_New_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    //$$$ If insert into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                //objWS_HR = new MetaCube.WebRef_Admin.WS_Admin();
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["HR_HolidayList_New_Detail"];

                    //*** Screen wise changes for parameter

                    varError_Number = objWS_HR.HR_MHolidaylist_New_Delete(Sql_MyDataSet);

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {

                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);

                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }

                    //$$$ If delete from database is not successful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                    }

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                //SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_HolidayList_DataAdapter"];
                //SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                //grdHolidayInformation.DataSource = Sql_MyDataSet;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);
                //    Set_Operation_Button();
                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow,
                0, 0, txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompanyDec.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayInformation);
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                //hdfCompanyID.Value = "";
                //txtCompanyCode.Text = "";
                //txtCompanyDec.Text = "";

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                Set_Grid_Value_From_DataSet(0, true);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Grid grdHolidayInformation

        protected void grdHolidayInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if ((e.CommandName == RadGrid.DeleteCommandName) || (e.CommandName == RadGrid.EditCommandName))
            {
                if (grdHolidayInformation.Items[e.Item.ItemIndex][pconst_grdHolidayInformation_IsSalaryProcess].Text == "" ||
                                    grdHolidayInformation.Items[e.Item.ItemIndex][pconst_grdHolidayInformation_IsSalaryProcess].Text == pconst_grdBlankSpace ? false : Convert.ToBoolean(grdHolidayInformation.Items[e.Item.ItemIndex][pconst_grdHolidayInformation_IsSalaryProcess].Text) == true
                                   )

                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete not allowed once salary process has been done.");
                    return;
                }
            }


            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdHolidayInformation.EditItems.Count != 0 || (grdHolidayInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
             (e.CommandName == RadGrid.CancelCommandName)
            )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["HR_HolidayList_New_Detail"] as DataSet);
                ViewState["HR_HolidayList_New_Detail"] = SQL_MyDataSet_Detail_Information;
            }
            //Session["CityHolidayMappedDTO"] = null;
        }

        protected void grdHolidayInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdHolidayInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdHolidayInformation_IsNationalHoliday].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdHolidayInformation_IsNationalHoliday].Controls[0] as CheckBox).CheckedChanged += new EventHandler(IsNationalHoliday_Change);

                //(item[pconst_grdHolidayInformation_Date].Controls[0] as RadDatePicker).Enabled = false;           
                //(item[pconst_grdHolidayInformation_Description].Controls[0] as TextBox).Enabled = false;

            }

        }

        protected void grdHolidayInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdHolidayInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdHolidayInformation, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdHolidayInformation_HolidayListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdHolidayInformation_HolidayListID].Controls[0] as RadNumericTextBox).Text);

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdHolidayInformation_Language].FindControl("imgbtnLanguage");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e.Item as GridEditableItem)[pconst_grdHolidayInformation_Date].Controls[0] as TextBox);

                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdHolidayInformation_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else
                {
                    ViewState["grdHolidayInformation_ItemsCount"] = grdHolidayInformation.Items.Count + 1;
                }

                if ((item[pconst_grdHolidayInformation_IsNationalHoliday].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdHolidayInformation_City].FindControl("lnkbtnCity") as LinkButton).Enabled = false;
                }
                else
                {
                    (item[pconst_grdHolidayInformation_City].FindControl("lnkbtnCity") as LinkButton).Enabled = true;
                }

                //imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdHolidayInformation_ItemsCount"].ToString() + ", false,0)");
                //if ((item[pconst_grdHolidayInformation_IsNationalHoliday].Controls[0] as CheckBox).Checked)
                //{
                //    //(item[pconst_grdHolidayInformation_CityID].Controls[0] as RadComboBox).SelectedValue = "0";
                //    (item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_City].UniqueName].Controls[0] as RadComboBox).SelectedValue = "0";
                //    (item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_City].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                //    grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_City].UniqueName = pconst_grdHolidayInformation_CityID;
                //}
                //else
                //{
                //    (item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_City].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                //    grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_City].UniqueName = pconst_grdHolidayInformation_CityID_Comp;
                //}

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdHolidayInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdHolidayInformation_Date].Controls[0] as RadDatePicker), (item[pconst_grdHolidayInformation_City].Controls[0] as LinkButton));

                //else
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdHolidayInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdHolidayInformation_Date].Controls[0] as RadDatePicker), (item[pconst_grdHolidayInformation_CityID_Comp].Controls[0] as RadComboBox));
                //}
                //IsNationalHoliday_Change((item[pconst_grdHolidayInformation_IsNationalHoliday].Controls[0] as CheckBox), e);
            }

        }

        protected void grdHolidayInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdHolidayInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdHolidayInformation, (ViewState["HR_HolidayList_New_Detail"] as DataSet).Tables[pconstDataSet_Table_Holidaylistdetail], pconst_grdHolidayInformation_Edit, pconst_grdHolidayInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["HR_HolidayList_New_Detail"] as DataSet);
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < grdHolidayInformation.Items.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsNationalHoliday"]) == true)
                    {
                        grdHolidayInformation.Items[i]["City"].Enabled = false;
                    }
                    else
                    {
                        grdHolidayInformation.Items[i]["City"].Enabled = true;
                    }
                }
            }
        }

        protected void grdHolidayInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdHolidayInformation.DataSource = (DataSet)ViewState["HR_HolidayList_New_Detail"];
            }
        }

        #endregion

        protected void cmbCalendar_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);

        }

        protected void IsNationalHoliday_Change(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked)
            {
                (varGridEditableItem[pconst_grdHolidayInformation_City].FindControl("lnkbtnCity") as LinkButton).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdHolidayInformation_City].FindControl("lnkbtnCity") as LinkButton).Enabled = true;
            }
        }
        //protected void dsCityID_Init(object sender, EventArgs e)
        //{
        //    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCityID_Init, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity);
        //}

        protected void lnkbtnCity_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;


                HiddenField varHolidayListID = (HiddenField)item.FindControl("HolidayListID");
                HiddenField varDate = (HiddenField)item.FindControl("Date");
                HiddenField varIsSalaryProcess = (HiddenField)item.FindControl("IsSalaryProcess");

                //int varHolidayListID = Convert.ToInt32((item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_HolidayListID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_HolidayListID].UniqueName].Controls[0] as RadNumericTextBox).Text);

                //int varHolidayListID = Convert.ToInt32((item["HolidayListID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((item["HolidayListID"].Controls[0] as RadNumericTextBox).Text)));
                //int varIsSalaryProcess = Convert.ToInt32((item["IsSalaryProcess"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((item["IsSalaryProcess"].Controls[0] as TextBox).Text)));

                //bool varIsSalaryProcess = Convert.ToBoolean((item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_IsSalaryProcess].UniqueName].Controls[0] as TextBox).Text);

                //if (Convert.ToInt32(varHolidayListID.Value) == 0)
                if (Convert.ToInt32(varHolidayListID.Value == "" ? "0" : varHolidayListID.Value) == 0)
                {
                    ajxmngr.Alert("Please Save the Record First.");
                    return;
                }
                //DateTime varDate = Convert.ToDateTime((item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Date].UniqueName].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (item[grdHolidayInformation.Columns[pconst_grdHolidayInformation_ColIndex_Date].UniqueName].Controls[0] as RadDatePicker).SelectedDate);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_MHolidayList_New_Mapping('" + varDate.Value + "','" + varHolidayListID.Value + "','" + varIsSalaryProcess.Value + "');", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_HR = null;
            }
        }
    }
}
