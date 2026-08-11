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

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MInterestIndicator  : System.Web.UI.Page
    {
        //*** Replace FI_ACC_MInterestIndicator With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

            const byte pconstDataSet_Table_InterestIndicator = 0;
            const byte pconstDataSet_Table_InterestIndicatorDetail = 0;

            //*** Changes required if module is different
            WS_DentaSoft.WS_Account objWS_Account;
            int pvarDataSet_RowCounter;
        
            const string pconst_grdInterestIndicator_Edit = "Edit";
            const string pconst_grdInterestIndicator_Delete = "Delete";
            const string pconst_grdInterestIndicator_InterestIndicatorDetailID = "InterestIndicatorDetailID";
            const string pconst_grdInterestIndicator_InterestIndicatorID = "InterestIndicatorID";
            const string pconst_grdInterestIndicator_CurrencyID = "CurrencyID";
            const string pconst_grdInterestIndicator_AmountFrom = "AmountFrom";
            const string pconst_grdInterestIndicator_Rate = "Rate";
            const string pconst_grdInterestIndicator_Createdby = "Createdby";
            const string pconst_grdInterestIndicator_CreationDate = "CreationDate";
            const string pconst_grdInterestIndicator_ModifyBy = "ModifyBy";
            const string pconst_grdInterestIndicator_ModificationDate = "ModificationDate";

            const int pconst_grdInterestIndicator_ColIndex_Edit = 0;
            const int pconst_grdInterestIndicator_ColIndex_Delete = 1;
            const int pconst_grdInterestIndicator_ColIndex_InterestIndicatorDetailID = 2;
            const int pconst_grdInterestIndicator_ColIndex_InterestIndicatorID = 3;
            const int pconst_grdInterestIndicator_ColIndex_CurrencyID = 4;
            const int pconst_grdInterestIndicator_ColIndex_AmountFrom = 5;
            const int pconst_grdInterestIndicator_ColIndex_Rate = 6;
            const int pconst_grdInterestIndicator_ColIndex_Createdby = 7;
            const int pconst_grdInterestIndicator_ColIndex_CreationDate = 8;
            const int pconst_grdInterestIndicator_ColIndex_ModifyBy = 9;
            const int pconst_grdInterestIndicator_ColIndex_ModificationDate = 10;

        #endregion

        #region Set_Validator_Message

            private void Set_Validator_Error_Message()
            {
                try
                {
                    //*** Screen wise changes
                    rqfvCode.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                    rqfvDescription.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                    rqfvPenaltyOn.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                    rqfvPenaltyType.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                    rqfvApplicability.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                    rqfvDays.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                    rqfvCalculateFrom.ErrorMessage = (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                    //$$$ If code generation setting is automatic.
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        rqfvCode.Enabled = false;
                    }
                    
                    //*** Screen wise changes
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Set_Navigate_Button

            protected void Set_Navigate_Button()
            {
                try
                {
                    BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_ACC_MInterestIndicator_DataSet"] == null ? null : (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Saving_Validation

            private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
            {
                try
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdInterestIndicator, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MInterestIndicatorDetail"] as DataSet).Tables[0], pconst_grdInterestIndicator_CurrencyID, pconst_grdInterestIndicator_Delete, false) == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();
                        grdInterestIndicator.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdInterestIndicator, (Session["FI_ACC_MInterestIndicatorDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdInterestIndicator_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdInterestIndicator_ColIndex_CurrencyID, pconst_grdInterestIndicator_ColIndex_AmountFrom) == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                        grdInterestIndicator.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                                       
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }

            #endregion

        #region Set_Operation_Button

            private void Set_Operation_Button()
            {
                try
                {
                    BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                    Set_Navigate_Button();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Set_Control_Value_From_DataSet

            private void Set_Control_Value_From_DataSet()
            {
                try
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    ViewState["InterestIndicatorID"] = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["InterestIndicatorID"].ToString();
                    txtCode.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    txtDescription.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    cmbPenaltyOn.SelectedValue = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["PenaltyOnID"].ToString();
                    cmbPenaltyType.SelectedValue = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"].ToString();
                    cmbApplicability.SelectedValue = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["ApplicabilityID"].ToString();
                    txtDays.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Days"].ToString();
                    cmbCalculateFrom.SelectedValue = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["CalculateFromID"].ToString();
                    txtRemark.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                    imgbtnSearchCode.Enabled = false;
                    //*** Screen wise changes

                    lblCreatedBy.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                    lblModifyBy.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblCreationDate.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                    lblModificationDate.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = (Session["FI_ACC_MInterestIndicator_DataSet"] as DataSet).Tables[pconstDataSet_Table_InterestIndicator].Rows.Count.ToString();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InterestIndicatorID"]), false);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();                
                    throw ex;
                }
            }

        #endregion

        #region Update_Into_DataSet

            protected bool Update_Into_DataSet()
            {
                bool varReturnVal = true;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MInterestIndicator_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["PenaltyOnID"] = cmbPenaltyOn.SelectedValue;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["PenaltyTypeID"] = cmbPenaltyType.SelectedValue;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["ApplicabilityID"] = cmbApplicability.SelectedValue;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Days"] = txtDays.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["CalculateFromID"] = cmbCalculateFrom.SelectedValue;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                    
                    //*** Screen wise changes

                    Sql_MyDataSet.AcceptChanges();
                    Session["FI_ACC_MInterestIndicator_DataSet"] = Sql_MyDataSet;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                    varReturnVal = false;
                }
                finally
                {
                    Sql_MyDataSet = null;
                }

                return varReturnVal;
            }

        #endregion

        #region Delete_From_DataSet

            protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
            {
                bool varReturnVal = true;
                try
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter].Delete();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                    varReturnVal = false;
                }
                return varReturnVal;
            }

        #endregion

        #region Clear_Page_Control

            private void Clear_Page_Control()
            {
                try
                {
                    //*** Screen wise changes
                    ViewState["InterestIndicatorID"] = 0;
                    txtCode.Text = "";
                    txtDescription.Text = "";
                    cmbPenaltyOn.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbPenaltyType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbApplicability.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbCalculateFrom.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtDays.Text = "";
                    txtRemark.Text = "";
                    cmbPenaltyOn.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbPenaltyType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbApplicability.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbCalculateFrom.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    imgbtnSearchCode.Enabled = true;

                    Session["FI_ACC_MInterestIndicator_DataAdapter"] = null;
                    Session["FI_ACC_MInterestIndicator_DataSet"] = null;

                    cmbApplicability.Enabled = true;
                    rqfvApplicability.Enabled = true;

                    txtDays.Enabled = true;
                    rqfvDays.Enabled = true;

                    cmbCalculateFrom.Enabled = true;
                    rqfvCalculateFrom.Enabled = true;

                    (Session["FI_ACC_MInterestIndicatorDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MInterestIndicatorDetail_Original"] = (Session["FI_ACC_MInterestIndicatorDetail"] as DataSet).Copy();
                    //*** Screen wise changes

                    lblCreatedBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModificationDate.Text = "";
                    lblModifyBy.Text = "";

                    lblRecord.Text = "";
                    txtRecord.Text = "";
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        txtCode.ReadOnly = true;
                        txtDescription.Focus();
                    }
                    else
                    {
                        txtCode.Focus();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Fill_Combo

            protected void Fill_Combo()
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPenaltyOn, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_penaltyon, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPenaltyType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_penaltytype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbApplicability, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_applicability, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCalculateFrom, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_calculatefrom, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

            private void Set_Grid_Value_From_DataSet(int varInterestIndicatorID, bool varFromPageLoad)
            {
                try
                {
                    if (Search_Detail_Information(varInterestIndicatorID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdInterestIndicator.DataSource = (DataSet)Session["FI_ACC_MInterestIndicatorDetail"];
                        grdInterestIndicator.VirtualItemCount = (Session["FI_ACC_MInterestIndicatorDetail"] as DataSet).Tables[0].Rows.Count;

                        grdInterestIndicator.CurrentPageIndex = 0;
                        grdInterestIndicator.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Search_Detail_Information //Grid New Code

            private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varInterestIndicatorID, bool varFromPageLoad)
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                try
                {
                    if (varFromPageLoad == true)
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInterestIndicator);
                        Session["FI_ACC_MInterestIndicatorDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["FI_acc_minterestindicatordetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }                
                    else
                    {
                        objWS_Account = new WS_DentaSoft.WS_Account();

                        //Grid New Code
                        //*** Screen wise changes for parameter
                        SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MInterestIndicator_Search_Detail_Information(0,varInterestIndicatorID);

                        Session["FI_ACC_MInterestIndicatorDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["FI_acc_minterestindicatordetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        protected void Set_Component_Search_Attribute()
        {
            imgbtnSearchCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MInterestIndicator) + ",'" + txtCode.ID.ToString() + "')");
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] = null;
                Session["FI_ACC_MInterestIndicatorDetail"] = null;
                Session["FI_ACC_MInterestIndicatorDetail_Original"] = null;
                Session["FI_ACC_MInterestIndicator_DataAdapter"] = null;
                Session["FI_ACC_MInterestIndicator_DataSet"] = null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MInterestIndicator, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MInterestIndicator_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;                    

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;
                        txtCode.ReadOnly = true;
                        txtDescription.Focus();
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                        txtCode.Focus();
                    }
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["InterestIndicatorID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InterestIndicatorID"]), true);
                    //Grid New Code

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Component_Search_Attribute();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    string varInterestIndicatorCode;
                    int varInterestIndicatorID = 0;
                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_ACC_MInterestIndicator_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_MInterestIndicator_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["InterestIndicatorID"]), txtCode.Text.Trim(),
                            txtDescription.Text.Trim(), Convert.ToByte(cmbPenaltyOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyOn.SelectedValue), Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue.ToString()),
                            Convert.ToByte(cmbApplicability.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApplicability.SelectedValue), Convert.ToByte(txtDays.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDays.Text.Trim()), Convert.ToByte(cmbCalculateFrom.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalculateFrom.SelectedValue),
                            txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], (DataSet)Session["FI_ACC_MInterestIndicatorDetail"]);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InterestIndicatorID"]), false);
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                                }
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_MInterestIndicator_Insert(
                            txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbPenaltyOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyOn.SelectedValue), Convert.ToByte(cmbPenaltyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue),
                            Convert.ToByte(cmbApplicability.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApplicability.SelectedValue), Convert.ToByte(txtDays.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDays.Text.Trim()), Convert.ToByte(cmbCalculateFrom.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalculateFrom.SelectedValue),
                            txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], (DataSet)Session["FI_ACC_MInterestIndicatorDetail"], out varInterestIndicatorCode, out varInterestIndicatorID);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varInterestIndicatorCode;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        
                      
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        }
                    }
                    finally
                    {
                        objWS_Account = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_ACC_MInterestIndicator_Search(
                0, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbPenaltyOn.SelectedValue=="" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyOn.SelectedValue), 
                Convert.ToByte(cmbPenaltyType.SelectedValue=="" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPenaltyType.SelectedValue), Convert.ToByte(cmbApplicability.SelectedValue==""? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApplicability.SelectedValue),
                Convert.ToByte(txtDays.Text.Trim()=="" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDays.Text.Trim()), Convert.ToByte(cmbCalculateFrom.SelectedValue=="" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalculateFrom.SelectedValue), txtRemark.Text.Trim(),
                out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_ACC_MInterestIndicator_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_MInterestIndicator_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MInterestIndicator_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows.Count;

                    int varDeletedInterestIndicatorID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows[pvarDataSet_RowCounter]["InterestIndicatorID"];

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_ACC_MInterestIndicator_Delete(varDeletedInterestIndicatorID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_ACC_MInterestIndicator_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MInterestIndicator_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_MInterestIndicator_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_ACC_MInterestIndicator_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_InterestIndicator].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void grdInterestIndicator_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInterestIndicator.DataSource = (DataSet)Session["FI_ACC_MInterestIndicatorDetail"];
            }
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void grdInterestIndicator_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdInterestIndicator_AmountFrom].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdInterestIndicator_ColIndex_AmountFrom].HeaderStyle.Width;
                (item[pconst_grdInterestIndicator_Rate].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdInterestIndicator_ColIndex_Rate].HeaderStyle.Width;
            }
        }

        protected void grdInterestIndicator_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdInterestIndicator.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInterestIndicator, (Session["FI_ACC_MInterestIndicatorDetail"] as DataSet).Tables[pconstDataSet_Table_InterestIndicatorDetail], pconst_grdInterestIndicator_Edit, pconst_grdInterestIndicator_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdInterestIndicator_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["FI_ACC_MInterestIndicatorDetail"] = null;
                Session["FI_ACC_MInterestIndicatorDetail"] = (Session["FI_acc_minterestindicatordetail_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdInterestIndicator, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList arr = new ArrayList();

            if (Session[BL_Common.Common.Const_Search_Component_Result_Session] != null)
            {
                string[] split = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MInterestIndicator)
                {
                    if (split[1].ToString() == txtCode.ID.ToString())
                    {
                        arr.Add(txtCode);
                        arr.Add(txtDescription);
                    }
                }

                BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));

                Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdInterestIndicator_InterestIndicatorDetailID)
                {
                    lblMessage.Text = (Session["Fi_Acc_MTCD_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
               
                 //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MInterestIndicatorDetail"];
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
                        if (e.Canceled == false)
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdInterestIndicator_Delete] = false;
                                DataSet_Row[pconst_grdInterestIndicator_InterestIndicatorDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_ACC_MInterestIndicatorDetail"] = SQL_MyDataSet_Detail_Information;
                                grdInterestIndicator.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdInterestIndicator_Edit] = true;
                                Session["FI_ACC_MInterestIndicatorDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MInterestIndicatorDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInterestIndicator_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInterestIndicator_Delete]);
                    Session["FI_ACC_MInterestIndicatorDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
                e.Canceled = true;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
    }
}
