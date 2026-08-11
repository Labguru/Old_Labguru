using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_hr_TOtherIncomeLossDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration ---not done

        const byte HR_TOtherIncomeLossDetail = 0;
        //const byte pconst_grdOtherIncome_LeaveApplicationDetailID = 0;
        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        const string pconst_grdOtherIncome_Edit = "Edit";
        const string pconst_grdOtherIncome_Delete = "Delete";
        const string pconst_grdOtherIncome_OtherIncomeLossID = "OtherIncomeLossID";
        const string pconst_grdOtherIncome_TaxYearID = "TaxYearID";
        const string pconst_grdOtherIncome_EmployeeID = "EmployeeID#";
        const string pconst_grdOtherIncome_EmployeeCode = "EmployeeCode@";
        const string pconst_grdOtherIncome_Employee = "Employee$";
        const string pconst_grdOtherIncome_SourceOfIncomeID = "SourceOfIncomeID#";
        const string pconst_grdOtherIncome_SourceOfIncome = "SourceOfIncome";
        const string pconst_grdOtherIncome_AmountDeclared = "AmountDeclared#";
        const string pconst_grdOtherIncome_AmountDeclared1 = "AmountDeclared";
        const string pconst_grdOtherIncome_StatusID = "StatusID#";
        const string pconst_grdOtherIncome_Status = "Status";
        const string pconst_grdOtherIncome_Remark = "Remark";
        const string pconst_grdOtherIncome_Remark1 = "Remark1";
        const string pconst_grdOtherIncome_Createdby = "Createdby";
        const string pconst_grdOtherIncome_CreationDate = "CreationDate";
        const string pconst_grdOtherIncome_ModifyBy = "ModifyBy";
        const string pconst_grdOtherIncome_ModificationDate = "ModificationDate";
        //const string pconst_grdOtherIncome_AuthorizedBy = "AuthorizedBy";
        //const string pconst_grdOtherIncome_AuthorizedDate = "AuthorizedDate";
        //const string pconst_grdOtherIncome_OldStatusID = "OldStatusID";

        const int pconst_grdOtherIncome_ColIndex_Edit = 0;
        const int pconst_grdOtherIncome_ColIndex_Delete = 1;
        const int pconst_grdOtherIncome_ColIndex_OtherIncomeLossID = 2;
        const int pconst_grdOtherIncome_ColIndex_TaxYearID = 3;
        const int pconst_grdOtherIncome_ColIndex_EmployeeID = 4;
        const int pconst_grdOtherIncome_ColIndex_EmployeeCode = 5;
        const int pconst_grdOtherIncome_ColIndex_Employee = 6;
        //const int pconst_grdOtherIncome_ColIndex_SourceOfIncome = 7;
        const int pconst_grdOtherIncome_ColIndex_SourceOfIncomeID = 7;
        const int pconst_grdOtherIncome_ColIndex_AmountDeclared = 8;
        //const int pconst_grdOtherIncome_ColIndex_StatusID = 8;
        const int pconst_grdOtherIncome_ColIndex_Remark = 9;
        const int pconst_grdOtherIncome_ColIndex_Remark1 = 10;
        const int pconst_grdOtherIncome_ColIndex_Createdby = 11;
        const int pconst_grdOtherIncome_ColIndex_CreationDate = 12;
        const int pconst_grdOtherIncome_ColIndex_ModifyBy = 13;
        const int pconst_grdOtherIncome_ColIndex_ModificationDate = 14;
        //const int pconst_grdOtherIncome_ColIndex_AuthorizedBy = 15;
        //const int pconst_grdOtherIncome_ColIndex_AuthorizedDate = 16;
        //const int pconst_grdOtherIncome_ColIndex_OldStatusID = 17;
        #endregion

        #region Set_Validator_Message --- not done

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfTaxYear.ErrorMessage = (Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());

                throw ex;
            }
        }

        #endregion

        #region Saving_Validation--- not done
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdOtherIncome, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_TOtherIncomeLossDetail"] as DataSet).Tables[0], pconst_grdOtherIncome_OtherIncomeLossID, pconst_grdOtherIncome_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdOtherIncome.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                ///done just check it for repeated row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdOtherIncome, (Session["HR_TOtherIncomeLossDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdOtherIncome_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdOtherIncome_ColIndex_EmployeeID, pconst_grdOtherIncome_ColIndex_SourceOfIncomeID) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdOtherIncome.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                try
                {
                    DataSet Sql_MyDataSet = (Session["HR_TOtherIncomeLossDetail"] as DataSet);
                    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege(ajxmngr, Convert.ToByte(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdOtherIncome_ColIndex_OldStatusID]), Convert.ToByte(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdOtherIncome_ColIndex_StatusID]), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdOtherIncome_ColIndex_StatusID]) == 0 ? false : true, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful) //(enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false)
                        //{
                        //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdOtherIncome, i, pconst_grdOtherIncome_StatusID);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdOtherIncome_AmountDeclared1]) <= 0)
                        {
                            ajxmngr.Alert((Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                            ////ajxmngr.Alert((Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOtherIncome, i, pconst_grdOtherIncome_AmountDeclared, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                    }
                }
                catch
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Set_Operation_Button
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                // BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Control_Value_From_DataSet----not done
        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                ViewState["OtherIncomeLossID"] = "";//(Session["HR_TOtherIncomeLossDetail_DataSet"] as DataSet).Tables[HR_TOtherIncomeLossDetail].Rows[pvarDataSet_RowCounter]["OtherIncomeLossID"].ToString();
                //cmbTaxYear.SelectedValue = (Session["HR_TOtherIncomeLossDetail_DataSet"] as DataSet).Tables[HR_TOtherIncomeLossDetail].Rows[pvarDataSet_RowCounter]["TaxYearID"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);
                //Grid New Code

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Search_Detail_Information //Grid New Code--done except new search to be added
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varEmployeeID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOtherIncome);

                    Session["HR_TOtherIncomeLossDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_TOtherIncomeLossDetail_Original"] = (Session["HR_TOtherIncomeLossDetail"] as DataSet).Copy();
                }
                //else if (varFromPageLoad == false && varOtherIncomeLossID == 0)
                //{
                //    (Session["HR_TOtherIncomeLossDetail"] as DataSet).Tables[0].Rows.Clear();
                //    Session["HR_TOtherIncomeLossDetail_Original"] = (Session["HR_TOtherIncomeLossDetail"] as DataSet).Copy();
                //}
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_TOtherIncomeLoss_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID,
                    ViewState["OtherIncomeLossID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["OtherIncomeLossID"]),
                    Convert.ToInt32(cmbTaxYear.SelectedValue),
                    varEmployeeID,
                     out SQL_MyDataAdapter);
                    //Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),

                    Session["HR_TOtherIncomeLossDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_TOtherIncomeLossDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["HR_TOtherIncomeLossDetail_DataAdapter"] = SQL_MyDataAdapter;

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        #region Set_Grid_Value_From_DataSet not yet done
        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime(int varOtherIncomeLossID, int varTaxYearID, bool varFromPageLoad)
        //{
        //    DataSet SQL_My_DataSet;
        //    try
        //    {
        //        SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOtherIncome);
        //        Session["HR_TOtherIncomeLossDetail"] = SQL_My_DataSet;
        //        grdOtherIncome.DataSource = (DataSet)Session["HR_TOtherIncomeLossDetail"];
        //        grdOtherIncome.VirtualItemCount = (Session["HR_TOtherIncomeLossDetail"] as DataSet).Tables[0].Rows.Count;

        //        grdOtherIncome.CurrentPageIndex = 0;
        //        grdOtherIncome.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        SQL_My_DataSet = null;
        //    }
        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //}

        #region Set_Grid_Value_From_DataSet---  done
        //Grid New Code
        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOtherIncome.DataSource = (DataSet)Session["HR_TOtherIncomeLossDetail"];
                    grdOtherIncome.VirtualItemCount = (Session["HR_TOtherIncomeLossDetail"] as DataSet).Tables[0].Rows.Count;

                    grdOtherIncome.CurrentPageIndex = 0;
                    grdOtherIncome.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion
        #endregion
        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            try
            {



                cmbTaxYear.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTaxYear.Enabled = true;

                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
                hdfEmployeeID.Value = "";


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_TOtherIncomeLossDetail_DataAdapter"] = null;
                Session["HR_TOtherIncomeLossDetail_DataSet"] = null;
                ViewState["OtherIncomeLossID"] = 0;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), true);
                BL_Common.Grid_Common_Function.Clear_Grid(grdOtherIncome);
                Set_Grid_Command();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region set grid item display
        public void Set_Grid_Command()
        {
            if (cmbTaxYear.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)// || cmbTaxYear.SelectedValue == "")
                grdOtherIncome.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
            else
                grdOtherIncome.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.Top;

            grdOtherIncome.Rebind();

        }
        #endregion
        //used auto common calender not admin... temp using this until tax year not made
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTaxYear, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.RoleTypeID, objLogin_Information.LoginCompanyID, true);//, BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail, objLogin_Information.LoginLanguageID, true);

            Set_Grid_Command();
        }

        protected void Set_Search_Component_And_Language_Attribute()
        {
            imgEmployee.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + txtEmployeeCode.ID.ToString() + "')");
            txtEmployeeCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + txtEmployeeCode.ID.ToString() + "')");
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] = null;
                Session["HR_TOtherIncomeLossDetail_DataAdapter"] = null;
                Session["HR_TOtherIncomeLossDetail_DataSet"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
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
                    Fill_Combo();
                    ViewState["OtherIncomeLossID"] = "";

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    //Grid New Code
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), true);
                    //Grid New Code

                    Set_Operation_Button();
                    Set_Search_Component_And_Language_Attribute();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    cmbTaxYear.Focus();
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
        protected void Search_Top()//(object sender, EventArgs e)
        {
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdOtherIncome, false) == false)
            {
                return;
            }
            objWS_HR = new WS_MetaCube.WS_HR();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);
                Search_Detail_Information(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);
                Set_Operation_Button();
                ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                ViewState["ScreenInEditMode"] = true;
                cmbTaxYear.Enabled = false;
                txtEmployeeCode.Focus();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                cmbTaxYear.Focus();
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            Search_Top();


        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid == true)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {

                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["HR_TOtherIncomeLossDetail_DataSet"];
                        pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_HR.HR_TOtherIncomeLoss_Save(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail,
                            Convert.ToInt32(cmbTaxYear.SelectedValue),
                            objLogin_Information.LoginUserID,
                            (Session["HR_TOtherIncomeLossDetail"] as DataSet));

                        Sql_MyDataSet = null;

                        //$$$ If save into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If saving into dataset is sucessful

                            //Grid New Code
                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false);
                            //Grid New Code
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            txtEmployeeCode.Focus();

                        }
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        #region to be deleted
        //protected void btnSave_Click(object sender, EventArgs e)
        //{

        //    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //    {
        //        objWS_HR = new WS_MetaCube.WS_HR();
        //        int varError_Number = 0;
        //        try
        //        {

        //            //$$$ If update into database is not sucessful
        //            if ((bool)ViewState["ScreenInEditMode"] == true)
        //            {
        //                DataSet Sql_MyDataSet = new DataSet();
        //                Sql_MyDataSet = (DataSet)Session["HR_TOtherIncomeLossDetail_DataSet"];
        //                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

        //                //*** Screen wise changes for parameters
        //                varError_Number = objWS_HR.HR_TOtherIncomeLoss_Save(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail,
        //                    Convert.ToInt32(cmbTaxYear.SelectedValue),
        //                    objLogin_Information.LoginUserID,
        //                    (Session["HR_TOtherIncomeLossDetail"] as DataSet));

        //                Sql_MyDataSet = null;

        //                //$$$ If update into database is sucessful
        //                if (varError_Number == 0)
        //                {
        //                    //$$$ If insert into dataset is sucessful
        //                    //if ( true)
        //                    //{
        //                        //Grid New Code
        //                        //$$$ If update suceesful then search for detail information again.
        //                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["LeaveApplicationID"]),  false);
        //                        //Grid New Code
        //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //                    //}
        //                    ////$$$ If update into dataset is not sucessful
        //                    //else
        //                    //{
        //                    //    Clear_Page_Control();
        //                    //    Set_Operation_Button();

        //                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //                    //}
        //                }
        //                //$$$ If Screen is in insert mode then inseert record
        //                else
        //                {
        //                    //$$$ If Unique Key Violation 
        //                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                    {
        //                        ajxmngr.Alert( (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                    }
        //                    //$$$ If Other than Unique Key Violation 
        //                    else
        //                    {
        //                        ajxmngr.Alert( (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                    }
        //                }
        //            }
        //            //$$$ If Screen is in edit mode then update record
        //            else
        //            {
        //                //*** Screen wise changes for parameters
        //                //varError_Number = objWS_HR.HR_TOtherIncomeLossDetail_Insert(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail,
        //                //objLogin_Information.LoginTaxYearID,
        //                //objLogin_Information.LoginUserID,
        //                //objLogin_Information.LoginUserID,
        //                //(Session["HR_TOtherIncomeLossDetail"] as DataSet));

        //                //$$$ If insert into database is sucessful
        //                if (varError_Number == 0)
        //                {
        //                    Clear_Page_Control();
        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString();
        //                }
        //                //$$$ If insert into database is not sucessful
        //                else
        //                {
        //                    //$$$ If Unique Key Violation 
        //                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                    {
        //                        ajxmngr.Alert( (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                    }
        //                    //$$$ If Other than Unique Key Violation 
        //                    else
        //                    {
        //                        ajxmngr.Alert( (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
        //                    }
        //                }
        //            }
        //        }
        //        catch
        //        {
        //            //$$$ If Screen is in edit mode
        //            if ((bool)ViewState["ScreenInEditMode"] == true)
        //            {
        //                ajxmngr.Alert( (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //            }
        //            //$$$ If Screen is in insert mode
        //            else
        //            {
        //                ajxmngr.Alert( (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
        //            }
        //        }
        //        finally
        //        {
        //            objWS_HR = null;

        //        }
        //    }
        //}

        #endregion
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_TOtherIncomeLossDetail_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[HR_TOtherIncomeLossDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_TOtherIncomeLossDetail_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[HR_TOtherIncomeLossDetail].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        txtEmployeeCode.Focus();
                        lblMessage.Text = Sql_MyDataSet.Tables[HR_TOtherIncomeLossDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                        cmbTaxYear.Focus();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void grdOtherIncome_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdOtherIncome.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOtherIncome, (Session["HR_TOtherIncomeLossDetail"] as DataSet).Tables[HR_TOtherIncomeLossDetail], pconst_grdOtherIncome_Edit, pconst_grdOtherIncome_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdOtherIncome_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOtherIncome.DataSource = (DataSet)Session["HR_TOtherIncomeLossDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdOtherIncome_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOtherIncome, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOtherIncome, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdOtherIncome);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdOtherIncome_EmployeeCode.ToString()) + "')");
                    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + " , false, false";
                    //(item[pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
                }
                else
                {
                    (item[pconst_grdOtherIncome_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdOtherIncome_EmployeeCode.ToString()) + "')");
                    //(item[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()) + "')");
                    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + ",false,false";
                    //(item[pconst_grdOtherIncome_LeaveReasonUserDefineType].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdOtherIncome_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
                }

            }
        }

        protected void grdOtherIncome_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_TOtherIncomeLossDetail"] = null;
                Session["HR_TOtherIncomeLossDetail"] = (Session["HR_TOtherIncomeLossDetail_Original"] as DataSet).Copy();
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
                    if (grdOtherIncome.EditItems.Count != 0 || grdOtherIncome.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdOtherIncome_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["HR_TOtherIncomeLoss"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    (item[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                }
                else
                {
                    (item[pconst_grdOtherIncome_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    (item[pconst_grdOtherIncome_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                }

            }
        }



        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                //if (varColumnUniqueName == pconst_grdOtherIncome_NumberingsystemID)
                //{
                //    ajxmngr.Alert( (Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                //}
                if (varColumnUniqueName == pconst_grdOtherIncome_EmployeeID)
                {
                    ajxmngr.Alert((Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOtherIncome, -1, pconst_grdOtherIncome_EmployeeCode, false);
                }
                if (varColumnUniqueName == pconst_grdOtherIncome_SourceOfIncomeID)
                {
                    ajxmngr.Alert((Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOtherIncome, -1, pconst_grdOtherIncome_SourceOfIncomeID, false);
                }
                if (varColumnUniqueName == pconst_grdOtherIncome_AmountDeclared)
                {
                    ajxmngr.Alert((Session["HR_TOtherIncomeLossDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOtherIncome, -1, pconst_grdOtherIncome_AmountDeclared, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }


        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TOtherIncomeLossDetail"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);

                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdOtherIncome_Delete] = false;
                            DataSet_Row[pconst_grdOtherIncome_OtherIncomeLossID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["HR_TOtherIncomeLossDetail"] = SQL_MyDataSet_Detail_Information;
                            grdOtherIncome.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdOtherIncome_Edit] = true;
                            Session["HR_TOtherIncomeLossDetail"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TOtherIncomeLossDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOtherIncome_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOtherIncome_Delete]);
                    Session["HR_TOtherIncomeLossDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void dsSourceOfIncomeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsSourceOfIncomeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_sourceofincome);
        }

        //protected void dsStatusID_Init(object sender, EventArgs e)
        //{
        //    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStatusID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_SoftwareSubComponent.HR_TOtherIncomeLossDetail, objLogin_Information.LoginLanguageID, true);
        //}

        #region ontextchange --- done

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow;
            //SqlDataAdapter My_SqlDataAdapter; 
            DataSet My_DataSet = new DataSet(); 
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            if ((sender as TextBox).Text != "")
            {
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                //{
                //    if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows.Count > 1)
                //    {
                //        strModalWin.Append("<script language='javascript'>");
                //        strModalWin.Append("Open_Search_Component_Window_ForMultiple(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdOtherIncome_EmployeeCode.ToString()) + "')");
                //        strModalWin.Append("</script>");
                //        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "@@@@MyPopUpScript1", strModalWin.ToString(), false);
                //    }

                //    else
                //    {
                //        (varGridEditableItem[pconst_grdOtherIncome_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                //        (varGridEditableItem[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                //        (varGridEditableItem[pconst_grdOtherIncome_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                //    }
                //}
                //else
                //{
                //    (varGridEditableItem[pconst_grdOtherIncome_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox).Text = "";
                //    (varGridEditableItem[pconst_grdOtherIncome_Employee].Controls[0] as TextBox).Text = "";
                //}
            }
            else
            {
                (varGridEditableItem[pconst_grdOtherIncome_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdOtherIncome_Employee].Controls[0] as TextBox).Text = "";
            }
            (sender as TextBox).Focus();
        }

        //done
        protected void txtEmployeeCode_OnTextChange(object sender, EventArgs e)
        {
            try
            {

                if (txtEmployeeCode.Text != "")
                {
                    DataRow My_DataRow; DataSet My_DataSet = new DataSet(); //SqlDataAdapter My_SqlDataAdapter;
                    //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtEmployeeCode.Text.Trim(), true, true, txtEmployeeCode.ID, out My_DataRow);
                    hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                    txtEmployeeCode.Text = My_DataRow["Code"].ToString();
                    txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
                }
                else
                {
                    hdfEmployeeID.Value = "";
                    txtEmployeeCode.Text = "";
                    txtEmployeeDescription.Text = "";
                }
            }
            catch
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
            }
            txtEmployeeCode.Focus();
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList arr = new ArrayList();
            GridItemEventArgs e1 = (GridItemEventArgs)Session["HR_TOtherIncomeLoss"];
            if (Session[BL_Common.Common.Const_Search_Component_Result_Session] != null)
            {
                string[] split = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                if (split.Length > 1)
                {

                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee)
                    {
                        if (split[1].ToString() == txtEmployeeCode.ID.ToString())
                        {
                            arr.Add(txtEmployeeCode);
                            arr.Add(txtEmployeeDescription);
                            arr.Add(hdfEmployeeID);
                        }
                    }





                    if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee && split[1].ToString() == pconst_grdOtherIncome_EmployeeCode)
                    {

                        if (split[1].ToString() == pconst_grdOtherIncome_EmployeeCode)
                        {
                            arr.Add((e1.Item as GridEditableItem)[pconst_grdOtherIncome_EmployeeCode].Controls[0] as TextBox);
                            arr.Add((e1.Item as GridEditableItem)[pconst_grdOtherIncome_Employee].Controls[0] as TextBox);
                            arr.Add((e1.Item as GridEditableItem)[pconst_grdOtherIncome_EmployeeID].Controls[0] as RadNumericTextBox);
                        }
                    }

                    BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));
                    if (e1 != null)
                    {
                        if (((e1.Item as GridEditableItem)[pconst_grdOtherIncome_OtherIncomeLossID].Controls[0] as RadNumericTextBox).Text != "")
                        {
                            ViewState["Enable_Edit_Delete_Column"] = true;
                        }
                        else
                        {
                            ViewState["Enable_Edit_Delete_Column"] = false;
                        }
                    }
                }
                Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
            }
        }

        protected void cmbTaxYear_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Command();
        }
    }
}
