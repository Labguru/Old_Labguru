using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TStageConfiguration : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TTeethStageConfiguration = 0;
        const byte pconstDataSet_Table_PP_TTeethStageConfigurationDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_ProductToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_AvailableTeethNumber = "TeethNumber";

        string[] varShadePreference = new string[32];
        const string pconst_Edit = "Edit";
        const string pconst_Delete = "Delete";
        const string pconst_ToothDetailID = "ToothDetailID";
        const string pconst_ModuleID = "ModuleID";
        const string pconst_ModuleSSCID = "ModuleSSCID";
        const string pconst_ReferenceID = "ModuleReferenceID";
        const string pconst_JobEntryDetailID = "JobEntryDetailID";
        const string pconst_ToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_ShortClose = "ShortClose";
        const string pconst_JobDesignID = "JobDesignID";
        const string pconst_JobDesignCode = "JobDesignCode";
        const string pconst_JobDesign = "JobDesign";
        const string pconst_ShadeID = "ShadeID";
        const string pconst_ShadeID_Old = "ShadeID_Old";
        const string pconst_ShadeCode = "ShadeCode";
        const string pconst_Shade = "Shade";
        const string pconst_JobPreferenceID = "JobPreferenceID";
        const string pconst_JobPreferenceCode = "JobPreferenceCode";
        const string pconst_JobPreference = "JobPreference";
        const string pconst_HasMultipalShade = "HasMultipalShade";


        const string pconst_grdProductInformation_Edit = "Edit";
        const string pconst_grdProductInformation_Delete = "Delete";
        const string pconst_grdProductInformation_JobEntryDetailID = "JobEntryDetailID";
        const string pconst_grdProductInformation_ReferenceID = "ModuleReferenceID";
        const string pconst_grdProductInformation_JobEntryID = "JobEntryID";
        const string pconst_grdProductInformation_ProductID = "ProductID";
        const string pconst_grdProductInformation_ProductCode = "ProductCode";
        const string pconst_grdProductInformation_Product = "Product";
        const string pconst_grdProductInformation_JobDesignID = "JobDesignID";
        const string pconst_grdProductInformation_JobDesignCode = "JobDesignCode@";
        const string pconst_grdProductInformation_JobDesignCod = "JobDesignCode";
        const string pconst_grdProductInformation_JobDesign = "JobDesign";
        const string pconst_grdProductInformation_IsStageDesignWise = "RequiredDesignWise";
        const string pconst_grdProductInformation_SelectedToothNumber = "SelectedToothNumber";
        const string pconst_grdProductInformation_ToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_grdProductInformation_NoOfUnit = "NoOfUnit";
        const string pconst_grdProductInformation_AlloyID = "AlloyID";
        const string pconst_grdProductInformation_AlloyComID = "AlloyID";
        const string pconst_grdProductInformation_AlloyCode = "AlloyCode@";
        const string pconst_grdProductInformation_Alloy = "Alloy$"; 
        const string pconst_grdProductInformation_Weight = "Weight";
        const string pconst_grdProductInformation_Price = "Price";
        const string pconst_grdProductInformation_AlloyComCode = "AlloyCode";
        const string pconst_grdProductInformation_AlloyCom = "Alloy";
        const string pconst_grdProductInformation_UserCanChangeAlloy = "UserCanChangeAlloy";
        const string pconst_grdProductInformation_ProcessPlanID = "ProcessPlanID";
        const string pconst_grdProductInformation_Latest = "Latest";
        const string pconst_grdProductInformation_Remark = "Remark";
        const string pconst_grdProductInformation_Remark1 = "Remark1";
        const string pconst_grdProductInformation_Createdby = "Createdby";
        const string pconst_grdProductInformation_CreationDate = "CreationDate";
        const string pconst_grdProductInformation_ModifyBy = "ModifyBy";
        const string pconst_grdProductInformation_ModificationDate = "ModificationDate";
        const string pconst_grdProductInformation_JobEntryDesignDetailID = "JobEntryDesignDetailID";

        const int pconst_grdProductInformation_ColIndex_Edit = 0;
        const int pconst_grdProductInformation_ColIndex_Delete = 1;
        const int pconst_grdProductInformation_ColIndex_JobEntryDetailID = 2;
        const int pconst_grdProductInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdProductInformation_ColIndex_JobEntryID = 4;
        const int pconst_grdProductInformation_ColIndex_ProductID = 5;
        const int pconst_grdProductInformation_ColIndex_ProductCode = 6;
        const int pconst_grdProductInformation_ColIndex_Product = 7;
        const int pconst_grdProductInformation_ColIndex_JobDesignID = 8;
        const int pconst_grdProductInformation_ColIndex_JobDesignCode = 9;
        const int pconst_grdProductInformation_ColIndex_JobDesign = 10;
        const int pconst_grdProductInformation_ColIndex_IsStageDesignWise = 11;
        const int pconst_grdProductInformation_ColIndex_SelectedToothNumber = 12;
        const int pconst_grdProductInformation_ColIndex_ToothNumberSequenceID = 13;
        const int pconst_grdProductInformation_ColIndex_NoOfUnit = 14;
        const int pconst_grdProductInformation_ColIndex_Weight = 15;
        const int pconst_grdProductInformation_ColIndex_Price = 16;
        const int pconst_grdProductInformation_ColIndex_AlloyID = 17;
        const int pconst_grdProductInformation_ColIndex_AlloyCode = 18;
        const int pconst_grdProductInformation_ColIndex_Alloy = 19;
        const int pconst_grdProductInformation_ColIndex_Remark = 20;
        const int pconst_grdProductInformation_ColIndex_Remark1 = 21;
        const int pconst_grdProductInformation_ColIndex_Createdby = 22;
        const int pconst_grdProductInformation_ColIndex_CreationDate = 23;
        const int pconst_grdProductInformation_ColIndex_ModifyBy = 24;
        const int pconst_grdProductInformation_ColIndex_ModificationDate = 25;

        //<< Grid ---Stage info ---const

        const string pconst_grd_Select = "Select";
        const string pconst_grd_ProcessCode = "ProcessCode";
        const string pconst_grd_Stage = "Process";
        const string pconst_grd_ProcessID = "ProcessID";
        const string pconst_grd_DueDate = "DueDate";
        const string pconst_grd_SendDate = "SendDate";
        const string pconst_grd_ReceiveDate = "ReceiveDate";
        const string pconst_grd_Remark = "Remark";
        const string pconst_grd_Remark1 = "Remark1";
        const string pconst_grd_ProductID = "ProductID";
        const string pconst_grd_JobDesignID = "JobDesignID";


        const int pconst_grd_ColIndex_Select = 0;
        const int pconst_grd_ColIndex_ProcessCode = 1;
        const int pconst_grd_ColIndex_Stage = 2;
        const int pconst_grd_ColIndex_ProcessID = 3;
        const int pconst_grd_ColIndex_DueDate = 4;
        const int pconst_grd_ColIndex_SendDate = 5;
        const int pconst_grd_ColIndex_ReceiveDate = 6;
        const int pconst_grd_ColIndex_Remark = 7;
        const int pconst_grd_ColIndex_Remark1 = 8;
        //>>>>>>>>


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvImpressionNo.ErrorMessage = (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, true, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TStageandTeethConfiguration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ModuleSoftwareSubComponentID"] = Request["ModuleSoftwareSubComponentID"];
                    ViewState["ModuleID"] = Request["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request["ModuleReferenceID"];
                    Fill_Combo();
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TStageandTeethConfiguration, hlnkHelp);
                    Set_Validator_Error_Message();
                    ViewState["ProductID"] = 0;
                    ViewState["JobInDetailID"] = 0;
                    ViewState["JobDesignID"] = 0;
                    ViewState["ProcessPlanID"] = 0;
                    ViewState["SearchDataChanged"] = false;
                    ViewState["JobEntryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["ShadeGuide"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                    ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                    ViewState["Item2"] = true;
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(0, 0, true);
                    Set_Grid_Value_From_DataSet_StageInformation(0, 0, 0, 0, 0, 0, 0, true);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdFreshStageInfo.Columns[pconst_grd_ColIndex_Remark1].Visible = true;
                        grdProductInformation.Columns[pconst_grdProductInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdFreshStageInfo.Columns[pconst_grd_ColIndex_Remark1].Visible = false;
                        grdProductInformation.Columns[pconst_grdProductInformation_ColIndex_Remark1].Visible = false;
                    }                    
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Session["Teeth_ShadeIDs"] = varShadePreference;
                    Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                    Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        //protected void Set_Atribute_For_Search_Component_And_Link_Window()
        //{
        //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
        //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtJobDesignCode, txtJobDesignCode.ID, imgbtnJobDesignCode.ID, "", 0, "");

        //}

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobEntryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProductInformation);
                    Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobEntryID, false);

                    Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobEntryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobEntryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProductInformation.DataSource = (DataSet)Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"];
                    grdProductInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        #region Search_ToothDetail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ToothDetail_Information(int varJobEntryID, int varReferenceID, bool varOldJobEntry)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //Grid New Code
                //*** Screen wise changes for parameter
                // sanjay
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothDetail(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobEntryID, Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleID"].ToString()), true, varOldJobEntry);

                Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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


        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
                Session["PP_TJobEntry_DataAdapter"] = null;
                Session["PP_TJobEntry_DataSet"] = null;
                Session["Teeth_ShadeIDs"] = null;
                ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                chkFullAndFinal.Checked = false;
                chkFullAndFinal.Enabled = false;
                btnGetDetail.Enabled = false;
                DesableAllTeeth();
                ClearLable();
                AddShadesAttribute(false);
                cmbImpressionNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet_Original"] as DataSet).Tables[0].Rows.Clear();
                (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdProductInformation.DataSource = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
                grdProductInformation.DataBind();
                grdFreshStageInfo.DataSource = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet);
                grdFreshStageInfo.Rebind();
                Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                throw ex;
            }
        }

        #endregion
        private void DesableAllTeeth()
        {
            for (int i = 1; i <= 16; i++)
            {
                (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Enabled = false;

            }
            for (int i = 17; i <= 32; i++)
            {
                (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Enabled = false;

            }
        }
        private void ClearLable()
        {
            for (int i = 1; i <= 17; i++)
            {
                grdTeethLeft.Columns[i].HeaderText = "";
                grdTeethRight.Columns[i].HeaderText = "";
            }

        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        int varError_Number = 0;
                        int varModuleID;
                        if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry))
                        {
                            varModuleID = 0;
                        }
                        else
                        {
                            varModuleID = Convert.ToInt32(ViewState["ModuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleID"]);
                        }
                        try
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_TStageConfiguration_DesignDetail_Information_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]), varModuleID, Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["JobInDetailID"]), objLogin_Information.LoginUserID,
                            (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet), (Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] as DataSet), (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet), (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet), (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                }
                            }
                        }
                        catch
                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                            }
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        private void GetModuleWiseTeethNumberingSystem(short varModuleSoftwareSubComponentID, int varModuleID)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Module_TeethNumberingSystem(varModuleSoftwareSubComponentID, varModuleID);
            if (varModuleSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                setTeethNumberingLabel(Sql_MyDataSet);
            }
            else if (varModuleSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
            {
                EnableProductWiseTeethNumber(Sql_MyDataSet);
            }
        }
        private void EnableProductWiseTeethNumber(DataSet Sql_MyDataSet)
        {
            if (Sql_MyDataSet.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    if (i < 16)
                    {
                        (grdTeethLeft.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]);
                        (grdTeethLeft.Items[1][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]);
                        (grdShadeLeft.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                        (grdShadeLeft.Items[1][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                    }
                    else
                    {
                        (grdTeethRight.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]);
                        (grdTeethRight.Items[1][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]);
                        (grdShadeRight.Items[0][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                        (grdShadeRight.Items[1][Sql_MyDataSet.Tables[0].Rows[i][pconst_ProductToothNumberSequenceID].ToString()].Controls[0] as TextBox).Enabled = (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_AvailableTeethNumber]));
                    }
                }

            }
        }

        //>>>>>>>>>>> 

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", true);
        }

        #endregion

        protected void cmbImpressionNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToBoolean(ViewState["SearchDataChanged"]) == true)
                {
                    ViewState["SearchDataChanged"] = false;
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();

                    try
                    {
                        Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
                        ViewState["JobEntryID"] = cmbImpressionNo.SelectedValue;
                        ViewState["JobInDetailID"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblJobInDetailID") as Label).Text);
                        ViewState["JobInDetailReferenceID"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblJobInDetailReferenceID") as Label).Text);
                        ViewState["ReferenceID"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                        ViewState["ShadeGuide"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblShadeGuideID") as Label).Text); //PreferenceFeedBackID
                        ViewState["PreferenceFeedBackID"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblPreferenceFeedBackID") as Label).Text); //
                        ViewState["FullAndFinal"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("chkFullAndFinal") as CheckBox).Checked); //
                        chkFullAndFinal.Checked = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("chkFullAndFinal") as CheckBox).Checked); 
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbImpressionNo.SelectedValue), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text), false);
                        SetShortCloseDesabled();
                        ViewState["Set_Edit_Delete_Column"] = true;
                        Search_ToothDetail_Information(Convert.ToInt32(cmbImpressionNo.SelectedValue), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text), false);
                        ClearControls(false);
                        ViewState["Item2"] = true;
                        chkFullAndFinal.Enabled = true;
                        btnGetDetail.Enabled = true;
                        grdProductInformation.Rebind();
                        Session["Teeth_ShadeIDs"] = varShadePreference;
                        GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text));
                        SetInitialProductDetail();
                        if (Convert.ToBoolean(ViewState["FullAndFinal"]) == false)
                        {
                            Set_Grid_Value_From_DataSet_StageInformation(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobInDetailID"]), Convert.ToInt32(ViewState["JobInDetailReferenceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"]), Convert.ToInt32(ViewState["ProcessPlanID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProcessPlanID"].ToString()), Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"]), false);
                            grdFreshStageInfo.Rebind();
                        }

                    }
                    catch  
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);

                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                        Sql_MyDataSet = null;
                        SQL_MyDataAdapter = null;
                    }
                }
            }
            else
            {
                ClearControls(false);
                ViewState["JobEntryID"] = 0;
                ViewState["JobInDetailID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["ShadeGuide"] = 0;
                ViewState["ProductID"] = 0;
                ViewState["JobInDetailID"] = 0;
                ViewState["JobDesignID"] = 0;
                ViewState["ProcessPlanID"] = 0;
                (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet_Original"] as DataSet).Tables[0].Rows.Clear();
                (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdProductInformation.DataSource = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
                grdProductInformation.DataBind();
                grdFreshStageInfo.DataSource = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet);
                grdFreshStageInfo.Rebind();
                ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                for (int i = 1; i <= 17; i++)
                {
                    grdTeethLeft.Columns[i].HeaderText = "";
                    grdTeethRight.Columns[i].HeaderText = "";

                }
            }

        }

        private DataSet UnSelectAllStageConfirmation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = false;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_DueDate] = objLogin_Information.NullDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_SendDate] = objLogin_Information.NullDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_ReceiveDate] = objLogin_Information.NullDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Remark] = "";
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Remark1] = "";
                }
                Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                grdFreshStageInfo.Rebind();
            }
            catch
            {

            }
            finally
            {

            }
            return SQL_MyDataSet_Detail_Information;
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                               
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                       
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_FullAndFinal"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                UnSelectAllStageConfirmation();
                            }
                            else
                            {
                                chkFullAndFinal.Checked = false;
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkFullAndFinal.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_FullAndFinal"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        } 
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TStageandTeethConfiguration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdProductInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductInformation"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdProductInformation_AlloyCode)
                                                    {

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductInformation_AlloyID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductInformation_Alloy].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["grdProductInformation"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdProductInformation_AlloyID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductInformation_Alloy].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                               if (varSearchComponent_Grid[2] == grdShadeLeft.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeLeft_EditRow"];
                                                    varShadePreference = (Session["Teeth_ShadeIDs"] as string[]);
                                                    varControlArrayList.Add(hdfShadeID);
                                                    varControlArrayList.Add(grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    varShadePreference[Convert.ToInt32(varSearchComponent[2]) - 1] = hdfShadeID.Value;

                                                    if ((grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeLeft.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                    }
                                                }
                                                if (varSearchComponent_Grid[2] == grdShadeRight.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeRight_EditRow"];
                                                    varShadePreference = (Session["Teeth_ShadeIDs"] as string[]);
                                                    varControlArrayList.Add(hdfShadeID);
                                                    varControlArrayList.Add(grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    varShadePreference[Convert.ToInt32(varSearchComponent[2]) - 1] = hdfShadeID.Value;
                                                    if ((grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdShadeRight.Items[Convert.ToInt32(varSearchComponent_Grid[0])][varSearchComponent[2]].Controls[0] as TextBox));
                                                    }
                                                }


                                                Session["Teeth_ShadeIDs"] = varShadePreference;
                                            }

                                        }
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }
        //>>>>>>>>

        protected void grdProductInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProductInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProductInformation, (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail], pconst_grdProductInformation_Edit, pconst_grdProductInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }


        //Grid New Code
        protected void grdProductInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductInformation.DataSource = (DataSet)Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"];
            }
        }

        //<<<<<<<<  stages grid coding part



        protected void grdFreshStageInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFreshStageInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdFreshStageInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdFreshStageInfo);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if ((item[pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate)
                {
                    (item[pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }
                if ((item[pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate)
                {
                    (item[pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }
                if ((item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate)
                {
                    (item[pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }
            }
        }
        protected void grdFreshStageInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                if (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] != null)
                {
                    grdFreshStageInfo.DataSource = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                }
            }
        }


      
        //New Added Code
        protected void grdFreshStageInfo_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdFreshStageInfo.Items.Count; i++)
            {
                grdFreshStageInfo.Items[i].Edit = true;
            }
            grdFreshStageInfo.Rebind();

        }

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet);
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                if (chkFullAndFinal.Checked == true)
                {
                    for (int i = 0; i < dr.Length; i++)
                    {
                        if ((grdFreshStageInfo.Items[i][pconst_grd_Select].Controls[0] as CheckBox).Checked == true)
                        {
                            ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                for (int i = 0; i < dr.Length; i++)
                {
                    dr[i][pconst_grd_Select] = (grdFreshStageInfo.Items[i][pconst_grd_Select].Controls[0] as CheckBox).Checked;
                    dr[i][pconst_grd_DueDate] = (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdFreshStageInfo.Items[i][pconst_grd_DueDate].Controls[0] as RadDatePicker).SelectedDate;
                    dr[i][pconst_grd_SendDate] = (grdFreshStageInfo.Items[i][pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdFreshStageInfo.Items[i][pconst_grd_SendDate].Controls[0] as RadDatePicker).SelectedDate;
                    dr[i][pconst_grd_ReceiveDate] = (grdFreshStageInfo.Items[i][pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdFreshStageInfo.Items[i][pconst_grd_ReceiveDate].Controls[0] as RadDatePicker).SelectedDate;
                    dr[i][pconst_grd_Remark] = (grdFreshStageInfo.Items[i][pconst_grd_Remark].Controls[0] as TextBox).Text;
                    dr[i][pconst_grd_Remark1] = (grdFreshStageInfo.Items[i][pconst_grd_Remark1].Controls[0] as TextBox).Text;
                }
                Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] = SQL_MyDataSet_Detail_Information;

                //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && Convert.ToInt32(ViewState["ProductID"]) != 0 && Convert.ToInt32(ViewState["ProductID"]) != 0 && Convert.ToInt32(ViewState["JobDesignID"]) != 0)
                //{
                //    SQL_MyDataSet_ProductDetail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
                //    DataRow[] dr_Detail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                //    dr_Detail[0][pconst_grdProductInformation_Edit] = true;
                //    Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_ProductDetail_Information;
                //}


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


        #region Set_Grid_Value_From_DataSet_StageInformation

        private void Set_Grid_Value_From_DataSet_StageInformation(int varJobEntryID, int varModuleDetailID, int varJobInDetailReferenceID, int varRefereceID, int varProductID, int varProcessPlanID, int varJobDesignID, bool varFromPageLoad)
        {
            Search_Detail_Information_StageInformation(varJobEntryID, varRefereceID, varModuleDetailID, varJobInDetailReferenceID, varProductID, varProcessPlanID, varJobDesignID, varFromPageLoad);
            grdFreshStageInfo.DataSource = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + varProductID + " and JobDesignID= " + varJobDesignID);
            // }

        }

        #endregion

        #region Search_Detail_Information_StageInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_StageInformation(int varJobEntryID, int varRefereceID, int varModuleDetailID, int varJobInDetailReferenceID, int varProductID, int varProcessPlanID, int varJobDesignID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFreshStageInfo);
                    Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter                   
                    if (SearchForExistingProcessPlan(varProcessPlanID, varProductID, varJobDesignID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_StageDetail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varRefereceID, varJobEntryID, varProductID, varProcessPlanID, Convert.ToInt32(ViewState["ModuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleID"].ToString()), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"].ToString()), false, false);

                        Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] = SQL_MyDataSet_Detail_Information;//UpdateJobDesign(SQL_MyDataSet_Detail_Information, varProcessPlanID, varProductID, varJobDesignID);           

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

        #endregion


        private DataSet UpdateJobDesign(DataSet SQL_MyDataSet_StageDetail_Information, int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            try
            {
                DataRow[] dr = SQL_MyDataSet_StageDetail_Information.Tables[0].Select("ProcessPlanID=" + varProcessPlanID);
                for (int i = 0; i < dr.Length; i++)
                {
                    dr[i][pconst_grd_JobDesignID] = varJobDesignID;
                    dr[i][pconst_grd_ProductID] = varProductID;
                }

            }
            catch
            {

            }
            finally
            {

            }
            return SQL_MyDataSet_StageDetail_Information;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchForExistingProcessPlan(int varProcessPlanID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductInformation_ProductID]) == varProductID && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductInformation_JobDesignID]) == varJobDesignID)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private bool CheckForMultipleShadesForTeethSequence(string varSelectedTeeth)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) == null)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ShadeDetail(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["ShadeGuide"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ShadeGuide"].ToString()), false);
                Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = SQL_MyDataSet_Detail_Information;
               // DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"] + " and ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                if (dr.Length > 1)
                {
                    return true;
                }
            }
            else if ((Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet) != null)
            {
              //  DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                DataRow[] dr = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"] + " and ToothNumberSequenceID = " + varSelectedTeeth + " and Delete = " + false);
                if (dr.Length > 1)
                {
                    return true;
                }
            }
            return false;
        }
        protected void grdProductInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdProductInformation"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAlloy_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, ((e.Item as GridEditableItem)[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProductInformation_AlloyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProductInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdProductInformation_Alloy].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProductInformation_Alloy].Controls[0] as TextBox).TextChanged += new EventHandler(txtAlloy_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, ((e.Item as GridEditableItem)[pconst_grdProductInformation_Alloy].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProductInformation_AlloyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProductInformation.ID);
                }

            }
        }
        protected void grdProductInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProductInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdProductInformation);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProductInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProductInformation_Weight].Controls[0] as RadNumericTextBox), (item[pconst_grdProductInformation_Remark].Controls[0] as TextBox));
               
                if ((item[pconst_grdProductInformation_UserCanChangeAlloy].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdProductInformation_Alloy].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdProductInformation_Alloy].Controls[0] as TextBox).ReadOnly = true;
                }
                (item[pconst_grdProductInformation_Weight].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProductInformation_Weight].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdProductInformation_Weight].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                (item[pconst_grdProductInformation_Weight].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                (item[pconst_grdProductInformation_Price].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProductInformation_Price].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdProductInformation_Price].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                (item[pconst_grdProductInformation_Price].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
               
                if (objLogin_Information.ChangePrice == true)
                {
                    (item[pconst_grdProductInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdProductInformation_Price].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
            }

          
        }

        protected void txtAlloy_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProductInformation_AlloyCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdProductInformation_AlloyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProductInformation_Alloy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdProductInformation_AlloyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductInformation_Alloy].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void grdProductInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (e.CommandName == RadGrid.UpdateCommandName)
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else if (grdProductInformation.EditItems.Count ==0)
            {
                ClearControls(false);
                ViewState["ProcessPlanID"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_ProcessPlanID].Text;
                ViewState["ProductID"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_ProductID].Text;
                ViewState["ProductCode"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_ProductCode].Text;
                ViewState["Product"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_Product].Text;
                ViewState["JobDesignID"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_JobDesignID].Text;
                ViewState["JobDesignCode"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_JobDesignCode].Text;
                ViewState["JobDesign"] = grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_JobDesign].Text;
               // SetMultipleShadeIndication(Convert.ToInt32(ViewState["ProductID"]),Convert.ToInt32(ViewState["JobDesignID"]));
                SetControlValueFromDetailDataset(Convert.ToInt32(grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_ProductID].Text), Convert.ToInt32(grdProductInformation.Items[e.Item.ItemIndex][pconst_grdProductInformation_JobDesignID].Text));
                grdFreshStageInfo.Rebind();
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[e.Item.ItemIndex];

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (e.Canceled == false)
                    {

                        DataSet_Row[pconst_grdProductInformation_Edit] = true;
                        Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                    ////if (varCompulsary_Column_UniqueName != "")
                    ////{
                    ////    Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                    ////    e.Canceled = true;
                    ////}
                    //else
                    //{
                    //    if (e.Canceled == false)
                    //    {

                    //        DataSet_Row[pconst_grdProductInformation_Edit] = true;
                    //        Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //}               
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        //<< job entr new formate coding part--------

        //<<<<<<<<<<<--------Left Grid-----------

        protected void grdTeethLeft_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (Convert.ToBoolean(ViewState["Item2"]) == true)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    for (int i = 1; i <= 16; i++)
                    {
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).ID = i.ToString();
                        //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).AutoPostBack = true;
                        // ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chk_grdTeethLeft_CheckChanged);
                    }
                    ViewState["Item2"] = false;
                }
                else
                {
                    ViewState["Item2"] = true;
                }
            }
        }

        protected void grdTeethLeft_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTeethLeft, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdTeethLeft_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdTeethLeft"]) == true)
            {
                for (int i = 0; i < grdTeethLeft.Items.Count; i++)
                {
                    if (i < grdTeethLeft.Items.Count)
                    {
                        grdTeethLeft.Items[i].Edit = true;
                    }
                }
                grdTeethLeft.Rebind();
                ViewState["SetReadOnlyColumn_grdTeethLeft"] = false;
            }
        }

        protected void grdTeethRight_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (Convert.ToBoolean(ViewState["Item2"]) == true)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    for (int i = 17; i <= 32; i++)
                    {
                        ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).ID = i.ToString();
                        // ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).AutoPostBack = true;
                        // ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chk_grdTeethLeft_CheckChanged);
                    }
                    ViewState["Item2"] = false;
                }
                else
                {
                    ViewState["Item2"] = true;
                }
            }
        }

        protected void grdTeethRight_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTeethRight, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdTeethRight_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdTeethRight"]) == true)
            {
                for (int i = 0; i < grdTeethRight.Items.Count; i++)
                {
                    if (i < grdTeethRight.Items.Count)
                    {
                        grdTeethRight.Items[i].Edit = true;
                    }
                }
                grdTeethRight.Rebind();
                ViewState["SetReadOnlyColumn_grdTeethRight"] = false;
            }
        }


        protected void grdShadeLeft_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdShadeLeft_EditRow"] = e;

                for (int i = 1; i <= 16; i++)
                {
                    ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ID = i.ToString();
                    ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).TextChanged += new EventHandler(txt_grdShadeLeft_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox), HttpUtility.UrlEncode(i.ToString().ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeLeft.ID);
                }

            }
        }

        protected void grdShadeLeft_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShadeLeft, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdShadeLeft_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShadeLeft.DataSource = (DataSet)Session["PP_TStageAndTeethConfiguration_ShadeLeft"];
            }
        }

        protected void grdShadeLeft_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdShadeLeft"]) == true)
            {

                for (int i = 0; i < grdShadeLeft.Items.Count; i++)
                {
                    if (i < grdShadeLeft.Items.Count)
                    {
                        grdShadeLeft.Items[i].Edit = true;
                    }
                }
                grdShadeLeft.Rebind();
                ViewState["SetReadOnlyColumn_grdShadeLeft"] = false;
            }
        }

        protected void grdShadeRight_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdShadeRight_EditRow"] = e;

                for (int i = 17; i <= 32; i++)
                {
                    ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ID = i.ToString();
                    ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).AutoPostBack = true;
                    // ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox).TextChanged += new EventHandler(txt_grdShadeLeft_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, ((e.Item as GridEditableItem)[i.ToString()].Controls[0] as TextBox), HttpUtility.UrlEncode(i.ToString().ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeRight.ID);

                }

            }
        }

        protected void grdShadeRight_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShadeRight, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdShadeRight_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShadeRight.DataSource = (DataSet)Session["PP_TStageAndTeethConfiguration_grdShadeRight"];
            }
        }

        protected void grdShadeRight_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_grdShadeRight"]) == true)
            {
                for (int i = 0; i < grdShadeRight.Items.Count; i++)
                {
                    if (i < grdShadeRight.Items.Count)
                    {
                        grdShadeRight.Items[i].Edit = true;
                    }
                }
                grdShadeRight.Rebind();
                ViewState["SetReadOnlyColumn_grdShadeRight"] = false;
            }

        }

        protected void chk_grdTeethLeft_CheckChanged(object sender, EventArgs e)
        {
            if (cmbImpressionNo.SelectedValue != "")
            {
                if ((sender as CheckBox).Checked == true)
                {
                    if (Convert.ToInt32((sender as CheckBox).ID) <= 16)
                    {
                        (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = false;
                        (grdTeethLeft.Items[1][(sender as CheckBox).ID].Controls[0] as CheckBox).Enabled = true;
                        (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + ViewState["ShadeGuide"] + "','" + (sender as CheckBox).ID + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', ' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + "')");
                        if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (grdShadeLeft.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + (sender as CheckBox).ID + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["ProductCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductCode"].ToString()) + "','" + (ViewState["Product"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Product"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', '" + (ViewState["JobDesignCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignCode"].ToString()) + "','" + (ViewState["JobDesign"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesign"].ToString()) + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        }
                    }
                    else
                    {

                        (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = false;
                        (grdTeethRight.Items[1][(sender as CheckBox).ID].Controls[0] as CheckBox).Enabled = true;
                        (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + ViewState["ShadeGuide"] + "','" + (sender as CheckBox).ID + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', ' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + "')");
                        if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (grdShadeRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + (sender as CheckBox).ID + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["ProductCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductCode"].ToString()) + "','" + (ViewState["Product"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Product"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', '" + (ViewState["JobDesignCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignCode"].ToString()) + "','" + (ViewState["JobDesign"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesign"].ToString()) + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        }
                    }

                }
                else
                {
                    if (Convert.ToInt32((sender as CheckBox).ID) <= 16)
                    {
                        (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = true;
                        (grdTeethLeft.Items[1][(sender as CheckBox).ID].Controls[0] as CheckBox).Enabled = false;
                        (grdTeethLeft.Items[1][(sender as CheckBox).ID].Controls[0] as CheckBox).Checked = false;
                        (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
                        (grdShadeLeft.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");
                        if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (grdShadeLeft.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + (sender as CheckBox).ID + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["ProductCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductCode"].ToString()) + "','" + (ViewState["Product"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Product"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', '" + (ViewState["JobDesignCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignCode"].ToString()) + "','" + (ViewState["JobDesign"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesign"].ToString()) + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        }
                    }
                    else
                    {
                        (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).ReadOnly = true;
                        (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Text = "";
                        (grdShadeRight.Items[0][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");
                        (grdTeethRight.Items[1][(sender as CheckBox).ID].Controls[0] as CheckBox).Enabled = false;
                        (grdTeethRight.Items[1][(sender as CheckBox).ID].Controls[0] as CheckBox).Checked = false;
                        if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (grdTeethRight.Items[1][(sender as CheckBox).ID].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + (sender as CheckBox).ID + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["ProductCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductCode"].ToString()) + "','" + (ViewState["Product"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Product"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', '" + (ViewState["JobDesignCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignCode"].ToString()) + "','" + (ViewState["JobDesign"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesign"].ToString()) + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        }

                    }
                }
                ViewState["Item2"] = true;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }
        }

        protected void txt_grdShadeLeft_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbImpressionNo.SelectedValue != "" && cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (CheckForMultipleShadesForTeethSequence((sender as TextBox).ID) == true)
                {
                    ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    (sender as TextBox).Text = "";
                    return;
                }
                varShadePreference = (Session["Teeth_ShadeIDs"] as string[]);

                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode((sender as TextBox).ID.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (sender as TextBox).Text.Trim(), "", Convert.ToInt32(ViewState["ShadeGuide"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ShadeGuide"]), false);
                varShadePreference[Convert.ToInt32((sender as TextBox).ID) - 1] = My_DataRow["ID"].ToString();
                (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                ViewState["SearchComponentButtonClicked"] = false;
                Session["Teeth_ShadeIDs"] = varShadePreference;
                if ((varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox));
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                (varGridEditableItem[(sender as TextBox).ID].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }

        }

        private void CountNoOfSelectedTeethAndUpdateDetailDataSet()
        {

            bool varSelectedTooth = false;
            string varSelectedTeethSequenceID = "", varSelectedTeeth = "", varShortClosed = "";
            int varselectedTeethCount = 0;
            int varCounter = 1;
            try
            {
                for (int i = 1; i <= 16; i++)
                {
                    varSelectedTooth = (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Checked;
                    if (varCounter == 9)
                    {
                        varCounter++;
                    }
                    if (varSelectedTooth == true)
                    {
                        varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + i;
                        varSelectedTeeth = varSelectedTeeth + "," + grdTeethLeft.Columns[varCounter].HeaderText;
                        if ((grdTeethLeft.Items[1][i.ToString()].Controls[0] as CheckBox).Checked == true)
                        {
                            varShortClosed = varShortClosed + "," + i;
                        }
                        varselectedTeethCount++;
                    }
                    varCounter++;
                }
                varCounter = 1;
                for (int i = 17; i <= 32; i++)
                {
                    varSelectedTooth = (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Checked;
                    if (varCounter == 9)
                    {
                        varCounter++;
                    }
                    if (varSelectedTooth == true)
                    {
                        varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + i;
                        varSelectedTeeth = varSelectedTeeth + "," + grdTeethRight.Columns[varCounter].HeaderText;
                        if ((grdTeethRight.Items[1][i.ToString()].Controls[0] as CheckBox).Checked == true)
                        {
                            varShortClosed = varShortClosed + "," + i;
                        }
                        varselectedTeethCount++;
                    }
                    varCounter++;
                }
                if (varselectedTeethCount != 0)
                {
                    //if (Saving_ValidationForTeeth(varSelectedTeethSequenceID.Substring(1)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    Update_Detail_Dataset(varSelectedTeethSequenceID.Substring(1), varSelectedTeeth.Substring(1), varselectedTeethCount);
                    CreateNewDatasetForTeethDetail(Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"]), Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"]), varShortClosed == "" ? "" : varShortClosed.Substring(1));
                    grdProductInformation.Rebind();
                    ViewState["SetReadOnlyColumn_grdShadeLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethLeft"] = true;
                    ViewState["SetReadOnlyColumn_grdTeethRight"] = true;
                    ViewState["SetReadOnlyColumn_grdShadeRight"] = true;
                    //}
                    //else
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                    //}
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }

            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #region Search_Detail_Information_New //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_New()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {

                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.JobEntry_Create_EmptyDataset();
                Session["PP_TStageAndTeethConfiguration_ShadeLeft"] = SQL_MyDataSet_Detail_Information;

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

        //#region Set_Grid_Value_From_New//Grid New Code

        //private void Set_Grid_Value_ShadeAndTeeth()
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_New() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdShadeLeft.DataSource = (DataSet)Session["PP_TStageAndTeethConfiguration_ShadeLeft"];
        //             grdShadeLeft.DataBind();
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //    }
        //}

        //#endregion


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_ValidationForStages()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet).Tables[0], pconst_grd_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                    grdFreshStageInfo.Focus();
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


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_ValidationForTeeth(string varSelectedTeethSequenceID)
        {
            try
            {
                string[] arr = varSelectedTeethSequenceID.Split(',');
                for (int i = 0; i < arr.Length; i++)
                {
                    if (Convert.ToInt32(arr[i]) <= 16)
                    {
                        if ((grdShadeLeft.Items[0][arr[i]].Controls[0] as TextBox).Text == "")
                        {
                            if (CheckForMultipleShadesForTeethSequence(arr[i]) == false)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if ((grdShadeRight.Items[0][arr[i]].Controls[0] as TextBox).Text == "")
                        {
                            if (CheckForMultipleShadesForTeethSequence(arr[i]) == false)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }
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


        protected void imgbtnAdd_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (cmbImpressionNo.SelectedValue != "" && cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    Update_Into_Detail_DataSet();
                    CountNoOfSelectedTeethAndUpdateDetailDataSet();
                    SetMultipleShadeIndication(0, 0);
                    grdFreshStageInfo.DataSource = (Session["PP_TStageAndTeethConfiguration_StagesDetail_DataSet"] as DataSet).Tables[0].Select("ProductID = " + ViewState["ProductID"] + " and JobDesignID= " + ViewState["JobDesignID"]);
                    grdFreshStageInfo.DataBind();
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                }
            }
        }

        private void ClearControls(bool ClearLabels)
        {
            for (int i = 1; i <= 16; i++)
            {
                (grdTeethLeft.Items[0][i.ToString()].Controls[0] as CheckBox).Checked = false;
                (grdTeethLeft.Items[1][i.ToString()].Controls[0] as CheckBox).Checked = false;
                (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Text = "";
            }
            for (int i = 17; i <= 32; i++)
            {
                (grdTeethRight.Items[0][i.ToString()].Controls[0] as CheckBox).Checked = false;
                (grdTeethRight.Items[1][i.ToString()].Controls[0] as CheckBox).Checked = false;
                (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Text = "";
            }
            Session["Teeth_ShadeIDs"] = varShadePreference;
        }

        private bool CheckForExistingTeethSequence(int varProductID, int varJobDesignID, string varSelectedTeethSequence, string[] varShadePreferenceIDs, string varShortClose)
        {
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID + " and Delete =" + false);
            try
            {
                if (dr_TeethDetail.Length > 0)
                {
                    for (int i = 0; i < dr_TeethDetail.Length; i++)
                    {
                        if (dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() == varSelectedTeethSequence)
                        {
                            if (varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] != dr_TeethDetail[i][pconst_ShadeID_Old].ToString())
                            {
                                if (varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] != null && varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] != "")
                                {
                                    dr_TeethDetail[i][pconst_ShadeID] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                                    dr_TeethDetail[i][pconst_ShadeID_Old] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];// == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                                }
                                else
                                {
                                    dr_TeethDetail[i][pconst_ShadeID] = 0.ToString();//: varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                                    dr_TeethDetail[i][pconst_ShadeID_Old] = 0.ToString();
                                }
                                //dr_TeethDetail[i][pconst_ShadeID] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] == null ? 0.ToString() : varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];
                               // dr_TeethDetail[i][pconst_ShadeID_Old] = varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1] == null ? 0.ToString() : varShadePreferenceIDs[Convert.ToInt32(varSelectedTeethSequence) - 1];
                                if (Convert.ToInt32(varSelectedTeethSequence) <= 16)
                                {
                                    dr_TeethDetail[i][pconst_ShadeCode] = (grdShadeLeft.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text; // (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;
                                    dr_TeethDetail[i][pconst_Shade] = (grdShadeLeft.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text;// (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;
                                }
                                else
                                {
                                    dr_TeethDetail[i][pconst_ShadeCode] = (grdShadeRight.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text; // (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;
                                    dr_TeethDetail[i][pconst_Shade] = (grdShadeRight.Items[0][varSelectedTeethSequence].Controls[0] as TextBox).Text; // (FindControl(pconst_txtShade + varSelectedTeethSequence.ToString()) as RadTextBox).Text;

                                }


                            }
                            if (CheckForMultipleShadesForTeethSequence(varSelectedTeethSequence) == true)
                            {
                                dr_TeethDetail[i][pconst_HasMultipalShade] = true;
                                dr_TeethDetail[i][pconst_ShadeID] = 0.ToString();
                                dr_TeethDetail[i][pconst_ShadeID_Old] = 0.ToString();
                                dr_TeethDetail[i][pconst_ShadeCode] = "";
                                dr_TeethDetail[i][pconst_Shade] = "";
                            }
                            else
                            {
                                dr_TeethDetail[i][pconst_HasMultipalShade] = false;

                            }
                            dr_TeethDetail[i][pconst_Edit] = true;


                            if (varShortClose.Contains(varSelectedTeethSequence) == true)
                            {
                                dr_TeethDetail[i][pconst_ShortClose] = true;
                            }
                            else
                            {
                                dr_TeethDetail[i][pconst_ShortClose] = false;
                            }

                            Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
                            return true;
                        }

                    }
                }
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {

            }
            return false;
        }

        private bool CheckForNotExistingTeethSequence(int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] as DataSet);
            DataRow[] dr_ProductDetail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            string varToothNumberSequenceID = dr_ProductDetail[0][pconst_grdProductInformation_ToothNumberSequenceID].ToString();
            string[] arr = varToothNumberSequenceID.Split(',');
            int varCount = 0;
            try
            {
                if (SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dr_TeethDetail.Length; i++)
                    {
                        varCount = 0;
                        for (int j = 0; j < arr.Length; j++)
                        {
                            if (dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() != arr[j].ToString() == true)
                            {
                                varCount++;
                            }
                        }
                        if (varCount == arr.Length)
                        {
                            dr_TeethDetail[i][pconst_Delete] = true;
                        }
                    }
                    SQL_MyDataSet_TeethDetail_Information.AcceptChanges();
                    Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
                }
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {

            }
            return false;
        }

        private void CreateNewDatasetForTeethDetail(int varProductID, int varJobDesignID, string varShortClose)
        {
            string[] varShadePreference = (Session["Teeth_ShadeIDs"] as string[]);
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
            SQL_MyDataSet_TeethDetail_Information = (Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID + " and Delete =" + false);

            DataRow[] dr_Detail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            string[] varSelectedTeethSequence = dr_Detail[0][pconst_grdProductInformation_ToothNumberSequenceID].ToString().Split(',');
            for (int i = 0; i < varSelectedTeethSequence.Length; i++)
            {
                if (CheckForExistingTeethSequence(varProductID, varJobDesignID, varSelectedTeethSequence[i], varShadePreference, varShortClose) == false)
                {
                    DataRow dr_TeethDetailNewRow = SQL_MyDataSet_TeethDetail_Information.Tables[0].NewRow();
                    dr_TeethDetailNewRow[pconst_ToothDetailID] = 0;
                    dr_TeethDetailNewRow[pconst_ReferenceID] = 0;
                    dr_TeethDetailNewRow[pconst_JobEntryDetailID] = 0;
                    dr_TeethDetailNewRow[pconst_ModuleID] = Convert.ToInt32(ViewState["ModuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleID"].ToString());
                    dr_TeethDetailNewRow[pconst_ModuleSSCID] = Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]);// Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn);
                    dr_TeethDetailNewRow[pconst_ToothNumberSequenceID] = varSelectedTeethSequence[i].ToString();
                    dr_TeethDetailNewRow[pconst_JobDesignID] = dr_Detail[0][pconst_JobDesignID];
                    dr_TeethDetailNewRow[pconst_JobDesignCode] = dr_Detail[0][pconst_JobDesignCode];
                    dr_TeethDetailNewRow[pconst_JobDesign] = dr_Detail[0][pconst_JobDesign];
                    if (varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] != null && varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] != "")
                    {
                        dr_TeethDetailNewRow[pconst_ShadeID] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                        dr_TeethDetailNewRow[pconst_ShadeID_Old] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_ShadeID] = 0.ToString();//: varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                        dr_TeethDetailNewRow[pconst_ShadeID_Old] = 0.ToString();
                    }
                    //dr_TeethDetailNewRow[pconst_ShadeID] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                    //dr_TeethDetailNewRow[pconst_ShadeID_Old] = varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32(varSelectedTeethSequence[i]) - 1];// varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1] == null ? 0.ToString() : varShadePreference[Convert.ToInt32((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.Substring((FindControl(pconst_txtShade + varSelectedTeethSequence[i].ToString()) as RadTextBox).ID.IndexOf('e') + 1)) - 1];
                    if (Convert.ToInt32(varSelectedTeethSequence[i]) <= 16)
                    {
                        dr_TeethDetailNewRow[pconst_ShadeCode] = (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;// == null ? (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox) : (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                        dr_TeethDetailNewRow[pconst_Shade] = (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_ShadeCode] = (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;// == null ? (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox) : (grdShadeLeft.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                        dr_TeethDetailNewRow[pconst_Shade] = (grdShadeRight.Items[0][varSelectedTeethSequence[i].ToString()].Controls[0] as TextBox).Text;
                    }

                    dr_TeethDetailNewRow[pconst_JobPreferenceID] = 0;
                    dr_TeethDetailNewRow[pconst_JobPreferenceCode] = "";
                    dr_TeethDetailNewRow[pconst_JobPreference] = "";
                    dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;
                    if (CheckForMultipleShadesForTeethSequence(varSelectedTeethSequence[i].ToString()) == true)
                    {
                        dr_TeethDetailNewRow[pconst_HasMultipalShade] = true;
                        dr_TeethDetailNewRow[pconst_ShadeID] = 0.ToString();
                        dr_TeethDetailNewRow[pconst_ShadeID_Old] = 0.ToString();
                        dr_TeethDetailNewRow[pconst_ShadeCode] = "";
                        dr_TeethDetailNewRow[pconst_Shade] = "";
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_HasMultipalShade] = false;

                    }
                    dr_TeethDetailNewRow[pconst_Edit] = false;
                    dr_TeethDetailNewRow[pconst_Delete] = false;
                    dr_TeethDetailNewRow[pconst_grdProductInformation_ProductID] = dr_Detail[0][pconst_grdProductInformation_ProductID];
                    if (varShortClose.Contains(varSelectedTeethSequence[i].ToString()) == true)
                    {
                        dr_TeethDetailNewRow[pconst_ShortClose] = true;
                    }
                    else
                    {
                        dr_TeethDetailNewRow[pconst_ShortClose] = false;
                    }

                    SQL_MyDataSet_TeethDetail_Information.Tables[0].Rows.Add(dr_TeethDetailNewRow);
                }

            }

            Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] = SQL_MyDataSet_TeethDetail_Information;
            CheckForNotExistingTeethSequence(varProductID, varJobDesignID);

        }

        private void SetControlValueFromDetailDataset(int varProductID, int varJobDesignID)
        {
            varShadePreference = Session["Teeth_ShadeIDs"] as string[];
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_TeethDetail_Information = (Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] as DataSet);
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
            DataRow[] dr_TeethDetail = SQL_MyDataSet_TeethDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID + " and Delete =" + false);
            DataRow[] dr_ProductDetail = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID + "and JobDesignID= " + varJobDesignID);
            if (dr_ProductDetail.Length > 0)
            {
                ViewState["ProcessPlanID"] = dr_ProductDetail[0][pconst_grdProductInformation_ProcessPlanID].ToString();
                ViewState["ProductID"] = dr_ProductDetail[0][pconst_grdProductInformation_ProductID].ToString();
                ViewState["JobDesignID"] = dr_ProductDetail[0][pconst_grdProductInformation_JobDesignID].ToString();
                ViewState["ProductCode"] = dr_ProductDetail[0][pconst_grdProductInformation_ProductCode].ToString();
                ViewState["Product"] = dr_ProductDetail[0][pconst_grdProductInformation_Product].ToString();
                ViewState["JobDesignCode"] = dr_ProductDetail[0][pconst_grdProductInformation_JobDesignCod].ToString();
                ViewState["JobDesign"] = dr_ProductDetail[0][pconst_grdProductInformation_JobDesign].ToString();

                GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), Convert.ToInt32(ViewState["ProductID"]));
                AddShadesAttribute(true);
                SetMultipleShadeIndication(Convert.ToInt32(ViewState["ProductID"]),Convert.ToInt32(ViewState["JobDesignID"]));
                for (int i = 0; i < dr_TeethDetail.Length; i++)
                {

                    if (Convert.ToInt32(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) <= 16)
                    {
                        (grdTeethLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked = true;
                        (grdShadeLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Text = dr_TeethDetail[i][pconst_ShadeCode].ToString();
                        //(grdShadeLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ReadOnly = false;
                        //(grdShadeLeft.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + ViewState["ShadeGuide"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID] + "','" + Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + "')");
                        //if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //{
                        //    (grdShadeLeft.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() + "','" + ViewState["ProductID"] + "','" + ViewState["ProductCode"]+ "','" + ViewState["Product"] + "','" + ViewState["JobDesignID"]+ "', '" + ViewState["JobDesignCode"]+ "','" + ViewState["JobDesign"] + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        //}
                        (grdTeethLeft.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked = Convert.ToBoolean(dr_TeethDetail[i][pconst_ShortClose]);
                        // (grdTeethLeft.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = true;
                        varShadePreference[Convert.ToByte(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) - 1] = dr_TeethDetail[i][pconst_ShadeID].ToString();
                    }
                    else
                    {
                        (grdTeethRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked = true;
                        (grdShadeRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Text = dr_TeethDetail[i][pconst_ShadeCode].ToString();
                        //(grdShadeRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ReadOnly = false;
                        // (grdShadeRight.Items[0][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + ViewState["ShadeGuide"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID] + "','" + Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + "')");
                        (grdTeethRight.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Checked = Convert.ToBoolean(dr_TeethDetail[i][pconst_ShortClose]);
                        // (grdTeethRight.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as CheckBox).Enabled = true;
                        //  if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        // {
                        //    (grdShadeRight.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() + "','" + ViewState["ProductID"] + "','" + ViewState["ProductCode"] + "','" + ViewState["Product"] + "','" + ViewState["JobDesignID"] + "', '" + ViewState["JobDesignCode"] + "','" + ViewState["JobDesign"] + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        //  (grdShadeRight.Items[1][dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + dr_TeethDetail[i][pconst_ToothNumberSequenceID].ToString() + "','" + (ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + (ViewState["ProductCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductCode"].ToString()) + "','" + (ViewState["Product"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Product"].ToString()) + "','" + (ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "', '" + (ViewState["JobDesignCode"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignCode"].ToString()) + "','" + (ViewState["JobDesign"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesign"].ToString()) + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        // }
                        varShadePreference[Convert.ToByte(dr_TeethDetail[i][pconst_ToothNumberSequenceID]) - 1] = dr_TeethDetail[i][pconst_ShadeID].ToString();

                    }
                }

                Session["Teeth_ShadeIDs"] = varShadePreference;
            }
        }

        private void AddShadesAttribute(bool varAddAttribute)
        {
            if (varAddAttribute == true)
            {
                for (int i = 1; i <= 32; i++)
                {
                    if (i <= 16)
                    {
                        (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + ViewState["ShadeGuide"] + "','" + i.ToString() + "','" + Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + "')");
                        if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + ViewState["ProductID"] + "','" + ViewState["ProductCode"] + "','" + ViewState["Product"] + "','" + ViewState["JobDesignID"] + "', '" + ViewState["JobDesignCode"] + "','" + ViewState["JobDesign"] + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        }
                    }
                    else
                    {
                        (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + ViewState["ShadeGuide"] + "','" + i.ToString() + "','" + Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()) + "','" + Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + "')");
                        if (ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Add("ondblclick", "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + ViewState["ProductID"] + "','" + ViewState["ProductCode"] + "','" + ViewState["Product"] + "','" + ViewState["JobDesignID"] + "', '" + ViewState["JobDesignCode"] + "','" + ViewState["JobDesign"] + "','" + Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text) + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + "')");
                        }
                    }
                }
            }
            else
            {
                for (int i = 1; i <= 32; i++)
                {
                    if (i <= 16)
                    {
                        (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + i.ToString() + "','" + ViewState["ProductID"] + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        (grdShadeLeft.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + ViewState["ProductID"] + "','" + ViewState["ProductCode"] + "','" + ViewState["Product"] + "','" + hdfJobDesign.Value + "', '" + ViewState["JobDesignCode"] + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                    }
                    else
                    {
                        (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForMultipleShade('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + hdfShadeGuide.Value + "','" + i.ToString() + "','" + ViewState["ProductID"] + "','" + hdfJobDesign.Value + "', ' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + "')");
                        (grdShadeRight.Items[1][i.ToString()].Controls[0] as TextBox).Attributes.Remove("ondblclick");//, "OpenFormForJobPreference('" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "','" + ViewState["JobEntryID"] + "','" + ViewState["ReferenceID"] + "','" + i.ToString() + "','" + ViewState["ProductID"] + "','" + ViewState["ProductCode"] + "','" + ViewState["Product"] + "','" + hdfJobDesign.Value + "', '" + ViewState["JobDesignCode"] + "','" + txtJobDesign.Text + "','" + hdfCustomerID.Value + "',' " + (ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + "')");
                    }
                }
            }
        }


        private void SetInitialProductDetail()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {

                SetControlValueFromDetailDataset(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdProductInformation_ProductID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdProductInformation_JobDesignID]));
                if (ViewState["ProductID"].ToString() != "" && ViewState["JobDesignID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != "" && ViewState["PreferenceFeedBackID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    Search_JobPreferenceDetail_Information(
                    Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                    Convert.ToInt32(ViewState["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobEntryID"].ToString()),
                    Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"].ToString()),
                    Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"].ToString()),
                    Convert.ToInt32(Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text)));
                }
            }
        }
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_JobPreferenceDetail_Information(int varModuleReferenceID, int varModuleID, int varProductID, int varJobDesignID, int varCustomerID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] == null)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothPreferenceDetail(
                        BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        varModuleReferenceID,
                        varModuleID,
                        varProductID,
                        varJobDesignID,
                        varCustomerID
                        );
                    Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = SQL_MyDataSet_Detail_Information;
                }
                else
                {
                    if (CheckForExistingProductDesign(0, varProductID, varJobDesignID) == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothPreferenceDetail(
                            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            varModuleReferenceID,
                            varModuleID,
                            varProductID,
                            varJobDesignID,
                            varCustomerID
                            );
                        (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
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

        #endregion

        private bool CheckForExistingProductDesign(int varToothNumberSequenceID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] == null)
            {
                return false;
            }
            else
            {
                SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID =" + varJobDesignID);

                if (dr.Length > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }

        private void SetGridNumberOfTeeth()
        {
            DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_TeethDetail_Information = new DataSet();
            SQL_MyDataSet_ProductDetail_Information = (DataSet)Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"];
            SQL_MyDataSet_TeethDetail_Information = (DataSet)Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"];
            DataRow[] dr;

            for (int i = 0; i < SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows.Count; i++)
            {
                string varSelectedTeeth = "";
                string varSelectedTeethSequenceID = "";
                dr = SQL_MyDataSet_TeethDetail_Information.Tables[0].Select("ProductID = " + SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdProductInformation_ProductID].ToString() + " and JobDesignID = " + SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdProductInformation_JobDesignID].ToString());
                if (dr.Length > 0)
                {
                    for (int j = 0; j < dr.Length; j++)
                    {

                        if (Convert.ToInt32(dr[j][pconst_ToothNumberSequenceID]) <= 16)
                        {
                            varSelectedTeeth = varSelectedTeeth + "," + grdTeethLeft.Columns[Convert.ToInt32(dr[j][pconst_ToothNumberSequenceID]) - 1].HeaderText;//(FindControl(pconst_Lable + dr[j][pconst_ToothNumberSequenceID]) as Label).Text; //dr[j][pconst_ToothNumberSequenceID];
                            varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + dr[j][pconst_ToothNumberSequenceID].ToString();
                        }
                        else
                        {
                            varSelectedTeethSequenceID = varSelectedTeethSequenceID + "," + dr[j][pconst_ToothNumberSequenceID].ToString();
                            varSelectedTeeth = varSelectedTeeth + "," + grdTeethRight.Columns[Convert.ToInt32(dr[j][pconst_ToothNumberSequenceID]) - 17].HeaderText;//(FindControl(pconst_Lable + dr[j][pconst_ToothNumberSequenceID]) as Label).Text; //dr[j][pconst_ToothNumberSequenceID];
                        }
                    }

                    SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdProductInformation_SelectedToothNumber] = varSelectedTeeth.Substring(1);
                    SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i][pconst_grdProductInformation_ToothNumberSequenceID] = varSelectedTeethSequenceID.Substring(1);
                }
            }
            Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_ProductDetail_Information;
        }

        private void setTeethNumberingLabel(DataSet Sql_MyDataSet)
        {
            if (Sql_MyDataSet.Tables[0].Rows.Count > 0)
            {
                int varRowIndex = 0;
                for (int i = 1; i <= 17; i++)
                {
                    if (i == 9)
                    {
                        i++;
                    }
                    grdTeethLeft.Columns[i].HeaderText = Sql_MyDataSet.Tables[0].Rows[0][varRowIndex].ToString();
                    grdTeethRight.Columns[i].HeaderText = Sql_MyDataSet.Tables[0].Rows[0][(varRowIndex + 16)].ToString();
                    varRowIndex++;
                }
                grdTeethLeft.Rebind();
                grdTeethRight.Rebind();


            }
        }
        protected void chkFullAndFinal_CheckChanged(object sender, EventArgs e)
        {
            if (chkFullAndFinal.Checked == true && grdFreshStageInfo.Items.Count>0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_FullAndFinal"] = true;
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (chkFullAndFinal.Checked == false)
            {
                Set_Grid_Value_From_DataSet_StageInformation(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobInDetailID"]), Convert.ToInt32(ViewState["JobInDetailReferenceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"]), Convert.ToInt32(ViewState["ProcessPlanID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProcessPlanID"].ToString()), Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"]), false);
                               
            }
        }


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductInformation"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAlloy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProductInformation_AlloyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAlloy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProductInformation_Alloy].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade))
                {
                    if (varGridSearchComponent[2] == grdShadeLeft.ID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeLeft_EditRow"];

                        txt_grdShadeLeft_TextChanged(((e1.Item as GridEditableItem)[varGridSearchComponent[3]].Controls[0] as TextBox), e);
                    }
                    if (varGridSearchComponent[2] == grdShadeRight.ID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShadeRight_EditRow"];

                        txt_grdShadeLeft_TextChanged(((e1.Item as GridEditableItem)[varGridSearchComponent[3]].Controls[0] as TextBox), e);
                    }
                }

            }
        }


        private void Update_Detail_Dataset(string varSelectedTeethSequenceID, string varSelectedTeeth, int varselectedTeethCount)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
            DataRow[] dr;
            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + Convert.ToInt32(ViewState["ProductID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProductID"]) + " and JobDesignID = " + Convert.ToInt32(ViewState["JobDesignID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDesignID"]));

            dr[0][pconst_grdProductInformation_SelectedToothNumber] = varSelectedTeeth;
            dr[0][pconst_grdProductInformation_ToothNumberSequenceID] = varSelectedTeethSequenceID;
            dr[0][pconst_grdProductInformation_NoOfUnit] = varselectedTeethCount;

            Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }

        private void SetShortCloseDesabled()
        {
            for (int i = 1; i <= 16; i++)
            {
                (grdTeethLeft.Items[1][i.ToString()].Controls[0] as CheckBox).Enabled = false;
            }
            for (int i = 17; i <= 32; i++)
            {
                (grdTeethRight.Items[1][i.ToString()].Controls[0] as CheckBox).Enabled = false;
            }
        }


        //>>> ends here

        private void SetMultipleShadeIndication(int varProductID, int varDesignID)
        {
            for (int i = 1; i <= 16; i++)
            {
                (grdShadeLeft.Items[0][i.ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.Color.White;
            }
            for (int i = 17; i <= 32; i++)
            {
                (grdShadeRight.Items[0][i.ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.Color.White;
            }
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_TeethDetail_DataSet"] as DataSet);
            DataRow[] dr;
            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID= " + varDesignID);
            if (dr.Length > 0)
            {
                for (int i = 0; i < dr.Length; i++)
                {
                    if (Convert.ToBoolean(dr[i][pconst_HasMultipalShade]) == true)
                    {
                        if (Convert.ToInt32(dr[i][pconst_ToothNumberSequenceID]) <= 16)
                        {
                            (grdShadeLeft.Items[0][dr[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_MultiShadeIndication); ;

                        }
                        else
                        {
                            (grdShadeRight.Items[0][dr[i][pconst_ToothNumberSequenceID].ToString()].Controls[0] as TextBox).ControlStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_MultiShadeIndication); ;
                        }
                    }
                }
            }


        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {          
           
            try
            {

                if ((grdProductInformation.EditItems.Count != 0) || (grdProductInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdProductInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Saving_Validation_WeightPrice() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }   
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_WeightPrice()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet).Copy();
            DataRow[] dr;
            int varProoductID = 0;
            int varAlloyID = 0;
            decimal varWeight = 0;
            decimal varPrice = 0;
            bool varIsValid = false;
            decimal varUnits = 0;
            decimal varMaximumRate = 0;
            decimal varMinimumRate = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_Delete]) == false)
                {
                    varProoductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_ProductID]);
                    varAlloyID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_AlloyID]);
                    varWeight = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_Weight].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_Weight]);
                    varPrice = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_Price]);

                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Select("ProductID = " + varProoductID + " and Weight <>" + varWeight + " and Weight <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_ProductCode]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProductInformation, i, pconst_grdProductInformation_Weight);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Select("ProductID = " + varProoductID + " and Price <>" + varPrice + " and Price <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_ProductCode]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProductInformation, i, pconst_grdProductInformation_Price);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Select("ProductID = " + varProoductID + " and AlloyID <>" + varAlloyID + " and AlloyID <>" + 0);
                    if (dr.Length > 0)
                    {
                        ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TTeethStageConfigurationDetail].Rows[i][pconst_grdProductInformation_ProductCode]);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProductInformation, i, pconst_grdProductInformation_AlloyCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (varPrice != 0)
                    {
                        if (objWS_ProductionPlanning.Check_PP_MPricelist_Valid(Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text), Convert.ToDateTime((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblTransactionDate") as Label).Text), Convert.ToByte(objLogin_Information.LocalCurrencyID), varProoductID, varUnits, varPrice, out varIsValid, out varMaximumRate, out varMinimumRate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (varIsValid == false)
                            {
                                ajxmngr.Alert((ViewState["PP_TStageAndTeethConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProductInformation, i, pconst_grdProductInformation_Price);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                    }
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }


}
