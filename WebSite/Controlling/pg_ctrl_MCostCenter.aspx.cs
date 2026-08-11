using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.Controlling
{
    public partial class pg_ctrl_MCostCenter : System.Web.UI.Page
    {
        //*** Replace CTRL_MCostCenter With the your table name
        //*** Replace WS_Controlling With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_CTRL_MCostCenter = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_Controlling objWS_Controlling;
        int pvarDataSet_RowCounter;



        const string pconst_grdEmployeeInformation_Edit = "Edit";
        const string pconst_grdEmployeeInformation_Delete = "Delete";
        const string pconst_grdEmployeeInformation_CostCenterDetailID = "CostCenterDetailID";
        const string pconst_grdEmployeeInformation_ControllingAreaID = "ControllingAreaID#";
        const string pconst_grdEmployeeInformation_ControllingAreaCode = "ControllingAreaCode@";
        const string pconst_grdEmployeeInformation_ControllingArea = "ControllingArea$";
        const string pconst_grdEmployeeInformation_FromDate = "FromDate#";
        const string pconst_grdEmployeeInformation_ToDate = "ToDate";
        const string pconst_grdEmployeeInformation_Remarks = "Remarks";
        const string pconst_grdEmployeeInformation_Createdby = "Createdby";
        const string pconst_grdEmployeeInformation_CreationDate = "CreationDate";
        const string pconst_grdEmployeeInformation_Modificationby = "Modificationby";
        const string pconst_grdEmployeeInformation_ModificationDate = "ModificationDate";



        const int pconst_grdEmployeeInformation_ColIndex_Edit = 0;
        const int pconst_grdEmployeeInformation_ColIndex_Delete = 1;
        const int pconst_grdEmployeeInformation_ColIndex_CostCenterDetailID = 2;
        const int pconst_grdEmployeeInformation_ColIndex_ControllingAreaID = 3;
        const int pconst_grdEmployeeInformation_ColIndex_ControllingAreaCode = 4;
        const int pconst_grdEmployeeInformation_ColIndex_ControllingArea = 5;
        const int pconst_grdEmployeeInformation_ColIndex_FromDate = 6;
        const int pconst_grdEmployeeInformation_ColIndex_ToDate = 7;
        const int pconst_grdEmployeeInformation_ColIndex_Remarks = 8;
        const int pconst_grdEmployeeInformation_ColIndex_Createdby = 9;
        const int pconst_grdEmployeeInformation_ColIndex_CreationDate = 10;
        const int pconst_grdEmployeeInformation_ColIndex_Modificationby = 11;
        const int pconst_grdEmployeeInformation_ColIndex_ModificationDate = 12;



        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvParentCostCenter.ErrorMessage = (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCostCenterGroup.ErrorMessage = (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvControllingArea.ErrorMessage = (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["CTRL_MCostCenter_DataSet"] == null ? null : (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                txtCode.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                hdfCostCenterID.Value = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                ViewState["CostCenterID"] = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();

                hdfCostCenterGroupID.Value = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterGroupID"].ToString();
                txtCostCenterGroupCode.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterGroupCode"].ToString();
                txtCostCenterGroupDescription.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterGroup"].ToString();

                hdfParentCostCenterID.Value = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ParentCostCenterID"].ToString();
                txtParentCostCenterCode.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ParentCostCenterCode"].ToString();
                txtParentCostCenterDescription.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ParentCostCenter"].ToString();

                chkIsPrimary.Checked = (bool)(Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["IsPrimary"];
                hdfEmployeeID.Value = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Employee"].ToString();

                hdfCityGroupID.Value = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CityGroupID"].ToString();
                txtCityGroupCode.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CityGroupCode"].ToString();
                txtCityGroupDescription.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CityGroup"].ToString();



                hdfControllingAreaID.Value = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ControllingAreaID"].ToString();
                txtControllingAreaCode.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ControllingAreacode"].ToString();
                txtControllingArea.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ControllingArea"].ToString();
                chkIsDeactivate.Checked = (bool)(Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["IsDeactivate"];

                Set_Grid_Value_From_DataSet(false, false);

                if (chkIsPrimary.Checked == true)
                {
                    lblParentCostCenter.Font.Bold = false;
                }
                else
                {
                    lblParentCostCenter.Font.Bold = true;
                }

                // parent cost center and CHKiSPrimary will be readonly in edit mode as new form created for changing parent 
                // cost center..
                rqfvParentCostCenter.Enabled = false;
                txtParentCostCenterCode.ReadOnly = true;
                imgbtnParentCostCenterCode.Enabled = false;
                chkIsPrimary.Enabled = false;
                txtControllingAreaCode.ReadOnly = true;
                imgbtnControllingArea.Enabled = false;

                //*** Screen wise changes
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] = null;
                //Set_MultiLanguage_Attribute();
                lblCreatedBy.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["CTRL_MCostCenter_DataSet"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["CTRL_MCostCenter_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                }

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["IsPrimary"] = chkIsPrimary.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ParentCostCenterID"] = Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ParentCostCenterCode"] = txtParentCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ParentCostCenter"] = txtParentCostCenterDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["EmployeeID"] = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployeeDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CityGroupID"] = Convert.ToInt32(hdfCityGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCityGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CityGroupCode"] = txtCityGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CityGroup"] = txtCityGroupDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterGroupID"] = Convert.ToInt32(hdfCostCenterGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterGroupCode"] = txtCostCenterGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterGroup"] = txtCostCenterGroupDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ControllingAreaID"] = Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ControllingAreaCode"] = txtControllingAreaCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["ControllingArea"] = txtControllingArea.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsDeactivate.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["CTRL_MCostCenter_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                txtCode.Text = "";
                txtDescription.Text = "";
                chkIsPrimary.Checked = false;
                hdfCostCenterID.Value = "";

                hdfParentCostCenterID.Value = "";
                txtParentCostCenterCode.Text = "";
                txtParentCostCenterDescription.Text = "";
                txtParentCostCenterCode.ReadOnly = false;
                rqfvParentCostCenter.Enabled = true;
                lblParentCostCenter.Font.Bold = true;
                imgbtnParentCostCenterCode.Enabled = true;

                hdfCostCenterGroupID.Value = "";
                txtCostCenterGroupCode.Text = "";
                txtCostCenterGroupDescription.Text = "";

                txtControllingArea.Text = "";
                txtControllingAreaCode.Text = "";
                hdfControllingAreaID.Value = "";


                txtEmployeeDescription.Text = "";
                txtEmployeeCode.Text = "";
                hdfEmployeeID.Value = "";

                txtCityGroupDescription.Text = "";
                txtCityGroupCode.Text = "";
                hdfCityGroupID.Value = "";

                ViewState["CostCenterID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkIsPrimary.Enabled = true;
                txtControllingAreaCode.ReadOnly = false;
                imgbtnControllingArea.Enabled = true;

                chkIsDeactivate.Checked = false;
                chkIsDeactivate.Enabled = false;

                //*** Screen wise changes FSFSFSFSDFS
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                Set_Grid_Value_From_DataSet(true, false);


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["CTRL_MCostCenter_DataAdapter"] = null;
                Session["CTRL_MCostCenter_DataSet"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] = null;

                //Set_MultiLanguage_Attribute();
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            try
            {
                objWS_Controlling = new WS_MetaCube.WS_Controlling();
                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0], pconst_grdEmployeeInformation_ControllingArea, pconst_grdEmployeeInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdEmployeeInformation, (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdEmployeeInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeInformation_ColIndex_ControllingAreaID, pconst_grdEmployeeInformation_ColIndex_FromDate) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (objWS_Controlling.Check_CostCenter_IsMapped(Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value)) == true)
                    {
                        ajxmngr.Alert((Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Controlling), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter), Convert.ToInt32(ViewState["CostCenterID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] = SQL_MyDataSet_MultiLanguage_Information;


                    byte varReturnType;
                    if (chkIsPrimary.Checked == false)
                    {
                        varReturnType = objWS_Controlling.Check_CTRL_MCostCenter_Parent_Available(Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value));

                        switch (varReturnType)
                        {
                            //case (byte)BL_Common.Common.Enum_SituationID.One:
                            //    {
                            //        ajxmngr.Alert((Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //    break;
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    ajxmngr.Alert((Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                    DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                    DateTime varEffectiveFrom = objLogin_Information.NullDate; ;

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        varOldEffectiveFrom = varEffectiveFrom;
                        varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"].ToString());

                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterDetailID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_Delete].ToString()) == false)
                        {
                            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("CostCenterDetailID <> 0  and  FromDate > '" + varEffectiveFrom.ToShortDateString() + "'");
                            if (dr != null && dr.Length > 0)
                            {
                                ajxmngr.Alert("Cannot provide From Date Less than Previous From Date records.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_FromDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterDetailID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_Edit].ToString()) == true)
                        {
                            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  ToDate > '" + varEffectiveFrom.ToShortDateString() + "'");
                            if (dr != null && dr.Length > 0)
                            {
                                ajxmngr.Alert("Cannot provide From Date Less than Previous From Date records.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_FromDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_Delete].ToString()) == true)
                        {
                            ajxmngr.Alert("Cannot Delete Previous Record.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_FromDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if ((bool)ViewState["ScreenInEditMode"] == false)
                    {
                        if (objWS_Controlling.Ctrl_MControllingArea_IsDeactivate(Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value)) == true)
                        {
                            ajxmngr.Alert("System Will Not Allow To Save Deactivated Controlling Area.");
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Controlling_Area]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtControllingAreaCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch(Exception e)
            {
                ajxmngr.Alert(e.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Controlling = null;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode, txtParentCostCenterCode.ID, imgbtnParentCostCenterCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup, txtCostCenterGroupCode, txtCostCenterGroupCode.ID, imgbtnCostCenterGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea, txtControllingAreaCode, txtControllingAreaCode.ID, imgbtnControllingArea.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup, txtCityGroupCode, txtCityGroupCode.ID, imgbtnCityGroup.ID, "", 0, "");
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter) + ",'" + ViewState["CostCenterID"].ToString() + "',0,0,true,'')");
        //}

        protected void
            Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Controlling = new WS_MetaCube.WS_Controlling();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Controlling.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, hlnkHelp);
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmCostCenter, 14003, 2, "A", "Metacube", "Common_i18N");
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCostCenter);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["CostCenterID"] = 0;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Validator_Error_Message();
                    Set_Operation_Button();

                    //Set_MultiLanguage_Attribute();
                    ViewState["Search_From_TextChange"] = false;

                    chkIsDeactivate.Enabled = false;

                    lblParentCostCenter.Font.Bold = true;
                    Set_Grid_Value_From_DataSet(true, false);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Controlling = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Controlling = new WS_MetaCube.WS_Controlling();

                    string varItemGroupCode = "";
                    int varError_Number = 0;
                    int varItemGroupID = 0;
                    string varMessage = "";

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["CTRL_MCostCenter_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            if (chkIsDeactivate.Checked)
                            {
                                BL_Common.Form_Common_Method.Check_For_Employee_Mapping((short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter,
                                    Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString()), out varMessage);

                                if (varMessage != "")
                                {
                                    ajxmngr.Alert(varMessage);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return;
                                }
                            }

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Controlling.CTRL_MCostCenter_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterID"], txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            Convert.ToInt32(hdfCostCenterGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterGroupID.Value), chkIsPrimary.Checked ? 0 : Convert.ToInt32(hdfParentCostCenterID.Value),
                            Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value),
                            chkIsPrimary.Checked, (bool)ViewState["AutomaticNumberingSystem"],
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] as DataSet).Copy()),
                            (DataSet)ViewState["HR_MEmployeeShiftMapping"],
                            Convert.ToInt32(hdfCityGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCityGroupID.Value),
                            chkIsDeactivate.Checked
                            );
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();                                    
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }

                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Controlling.CTRL_MCostCenter_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            Convert.ToInt32(hdfCostCenterGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterGroupID.Value),
                            chkIsPrimary.Checked ? 0 : Convert.ToInt32(hdfParentCostCenterID.Value),
                            Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value),
                            chkIsPrimary.Checked, (bool)ViewState["AutomaticNumberingSystem"],
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter)] as DataSet).Copy()), out varItemGroupCode, out varItemGroupID,
                            (DataSet)ViewState["HR_MEmployeeShiftMapping"], Convert.ToInt32(hdfCityGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCityGroupID.Value)
                            );

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varItemGroupCode;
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }

                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Controlling = null;

                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Controlling = new WS_MetaCube.WS_Controlling();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Controlling.CTRL_MCostCenter_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Controlling.CTRL_MCostCenter_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(),
                    Convert.ToInt32(hdfCostCenterGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterGroupID.Value),
                    Convert.ToInt32(hdfParentCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCostCenterID.Value),
                    Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), chkIsPrimary.Checked, false,
                    out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["CTRL_MCostCenter_DataSet"] = Sql_MyDataSet;
                    Session["CTRL_MCostCenter_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    chkIsDeactivate.Enabled = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    chkIsDeactivate.Enabled = false;

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Controlling = null;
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return;
                }

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                objWS_Controlling = new WS_MetaCube.WS_Controlling();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["CTRL_MCostCenter_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows.Count;

                    int varDeletedCostCenterID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows[pvarDataSet_RowCounter]["CostCenterID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Controlling.CTRL_MCostCenter_Delete(varDeletedCostCenterID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["CTRL_MCostCenter_DataSet"] = Sql_MyDataSet;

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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            Sql_MyDataSet.RejectChanges();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    Sql_MyDataSet.RejectChanges();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_Controlling = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Controlling) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter) + ",'" + ViewState["CostCenterID"].ToString() + "',0,0,true,0)", true);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["CTRL_MCostCenter_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["CTRL_MCostCenter_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["CTRL_MCostCenter_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_CTRL_MCostCenter].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow, txtCode.Text, 0, 0, objLogin_Information.LoginCompanyID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtParentCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCostCenterID);
                                            varControlArrayList.Add(txtParentCostCenterCode);
                                            varControlArrayList.Add(txtParentCostCenterDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfParentCostCenterID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea:
                                    {
                                        if (varSearchComponent[2].ToString() == txtControllingAreaCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfControllingAreaID);
                                            varControlArrayList.Add(txtControllingAreaCode);
                                            varControlArrayList.Add(txtControllingArea);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtControllingAreaCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtControllingAreaCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
                                            }
                                            hdfParentCostCenterID.Value = "";
                                            txtParentCostCenterCode.Text = "";
                                            txtParentCostCenterDescription.Text = "";
                                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtParentCostCenterCode.ID, (sender as Control).ID, true);
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdEmployeeInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                                                if (varSearchComponent[2].ToString() == pconst_grdEmployeeInformation_ControllingArea)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingAreaID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingAreaCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["EmployeeInformation"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingAreaID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_FromDate].Controls[0] as RadDatePicker));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["EmployeeInformation"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterGroupID);
                                            varControlArrayList.Add(txtCostCenterGroupCode);
                                            varControlArrayList.Add(txtCostCenterGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostCenterGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {

                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeDescription);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmployeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCityGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCityGroupID);
                                            varControlArrayList.Add(txtCityGroupCode);
                                            varControlArrayList.Add(txtCityGroupDescription);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCityGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCityGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }

                                        }
                                    }
                                    break;


                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }


        }
        #endregion

        protected void txtParentCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            //if (hdfControllingAreaID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfControllingAreaID.Value != "")
            //{
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCostCenterCode.ID, out My_DataRow, txtParentCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfControllingAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControllingAreaID.Value), BL_Common.Common.Enum_SituationID.Two);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtParentCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCostCenterCode.ID, out My_DataRow, txtParentCostCenterCode.Text.Trim(), Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, 0, BL_Common.Common.Enum_SituationID.Two);

            hdfParentCostCenterID.Value = My_DataRow["ID"].ToString();
            txtParentCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtParentCostCenterDescription.Text = My_DataRow["Description"].ToString();
            //}
            //else
            //{
            //    ajxmngr.Alert((Session["CTRL_MCostCenter_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtControllingAreaCode);
            //}
            if (hdfParentCostCenterID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnCostCenterGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterGroupCode_TextChanged(sender, e);
        }

        protected void txtCostCenterGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup, txtCostCenterGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterGroupCode.ID, out My_DataRow);
            hdfCostCenterGroupID.Value = My_DataRow["ID"].ToString();
            txtCostCenterGroupCode.Text = My_DataRow["Code"].ToString();
            txtCostCenterGroupDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnParentCostCenterCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCostCenterCode_TextChanged(sender, e);
        }

        protected void chkIsPrimary_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsPrimary.Checked == true)
            {
                txtParentCostCenterCode.Text = "";
                txtParentCostCenterCode.ReadOnly = true;
                rqfvParentCostCenter.Enabled = false;
                hdfParentCostCenterID.Value = "";
                txtParentCostCenterDescription.Text = "";
                imgbtnParentCostCenterCode.Enabled = false;
                lblParentCostCenter.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                txtParentCostCenterCode.ReadOnly = false;
                rqfvParentCostCenter.Enabled = true;
                imgbtnParentCostCenterCode.Enabled = true;
                lblParentCostCenter.Font.Bold = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void txtControllingAreaCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea, txtControllingAreaCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtControllingAreaCode.ID, out My_DataRow);
            hdfControllingAreaID.Value = My_DataRow["ID"].ToString();
            txtControllingAreaCode.Text = My_DataRow["Code"].ToString();
            txtControllingArea.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (txtControllingAreaCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtControllingAreaCode);
            }
            hdfParentCostCenterID.Value = "";
            txtParentCostCenterCode.Text = "";
            txtParentCostCenterDescription.Text = "";
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtParentCostCenterCode.ID, (sender as Control).ID, true);
        }
        protected void imgbtnControllingArea_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtControllingAreaCode_TextChanged(sender, e);
        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                                                                                                                                             //, 1, 0, 0
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void txtCityGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup, txtCityGroupCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCityGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCityGroupID.Value = My_DataRow["ID"].ToString();
            txtCityGroupCode.Text = My_DataRow["Code"].ToString();
            txtCityGroupDescription.Text = My_DataRow["Description"].ToString();
            if (hdfCityGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCityGroupCode);
            }
        }
        protected void imgbtnCityGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCityGroupCode_TextChanged(sender, e);
        }


        protected void grdEmployeeInformation_ItemCommand(object source, GridCommandEventArgs e)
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
                ViewState["HR_MEmployeeShiftMapping"] = null;
                ViewState["HR_MEmployeeShiftMapping"] = (Session["HR_MEmployeeShiftMapping_Original"] as DataSet).Copy();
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
                    if (grdEmployeeInformation.EditItems.Count != 0 || grdEmployeeInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdEmployeeInformation_ControllingAreaID)
                {
                    ajxmngr.Alert("Please Provide Controlling Area");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_ControllingArea, false);
                }
                if (varColumnUniqueName == pconst_grdEmployeeInformation_FromDate)
                {
                    ajxmngr.Alert("Please Provide From Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_FromDate, false);
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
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
                                DataSet_Row[pconst_grdEmployeeInformation_Delete] = false;
                                DataSet_Row[pconst_grdEmployeeInformation_ColIndex_CostCenterDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdEmployeeInformation_Edit] = true;
                                ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString()));
                    ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdEmployeeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["EmployeeInformation"] = e;

                ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox).TextChanged += new EventHandler(txtGrdControllingAreaCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_ControllingArea.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);
            }
        }

        protected void grdEmployeeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdEmployeeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox), (item[pconst_grdEmployeeInformation_Remarks].Controls[0] as TextBox));
            }
            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EmployeeCode].UniqueName + "," + grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Employee].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdEmployeeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeInformation, (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[pconstDataSet_Table_CTRL_MCostCenter], pconst_grdEmployeeInformation_Edit, pconst_grdEmployeeInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                    txtGrdControllingAreaCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox), e);

                }
            }
        }



        protected void txtGrdControllingAreaCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea,
                (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_ControllingArea.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdEmployeeInformation_ControllingAreaID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeInformation_ControllingAreaCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdEmployeeInformation_ControllingAreaID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_FromDate].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_ControllingArea].Controls[0] as TextBox));
            }
        }



        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation);
                    grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                    grdEmployeeInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation);
                    ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEmployeeShiftMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEmployeeShiftMapping_Original"] = (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Copy();
                }
                else
                {
                    objWS_Controlling = new WS_MetaCube.WS_Controlling();

                    SQL_MyDataSet_Detail_Information = objWS_Controlling.Search_Detail_Information(
                       Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value)
                       );

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployeeShiftMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployeeShiftMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();                        
                    }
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

    }
}
