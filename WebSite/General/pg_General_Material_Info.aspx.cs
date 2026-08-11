using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.General
{
    public partial class pg_General_Material_Info : System.Web.UI.Page
    {
        //*** Replace Common_Material_Info With the your table name
        //*** Replace WS_General With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Common_Material_Info = 0;
        const byte pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial = 0;
        const byte pconstDataSet_Table_Common_Material_Info_RecievedCustomerMaterial = 1;
        const byte ErrorMessageTable = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_General objWS_General;

        const string pconst_grdRecievedMaterialInfo_Edit = "Edit";
        const string pconst_grdRecievedMaterialInfo_Delete = "Delete";
        const string pconst_grdRecievedMaterialInfo_MaterialInformationID = "MaterialInformationID";
        const string pconst_grdRecievedMaterialInfo_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdRecievedMaterialInfo_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdRecievedMaterialInfo_ModuleID = "ModuleID";
        const string pconst_grdRecievedMaterialInfo_Module = "Module";
        const string pconst_grdRecievedMaterialInfo_JobEntryID = "JobEntryID";
        const string pconst_grdRecievedMaterialInfo_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdRecievedMaterialInfo_JobEntryNo = "JobEntryNo";
        const string pconst_grdRecievedMaterialInfo_MaterialTypeID = "MaterialTypeID";
        const string pconst_grdRecievedMaterialInfo_MaterialType = "MaterialType";
        const string pconst_grdRecievedMaterialInfo_MaterialID = "MaterialID#";
        const string pconst_grdRecievedMaterialInfo_MaterialCode = "MaterialCode@";
        const string pconst_grdRecievedMaterialInfo_Material = "Material$";
        const string pconst_grdRecievedMaterialInfo_MovementTypeID = "MovementTypeID";
        const string pconst_grdRecievedMaterialInfo_MovementType = "MovementType";
        const string pconst_grdRecievedMaterialInfo_Quantity = "Quantity#";
        const string pconst_grdRecievedMaterialInfo_CreatedBy = "CreatedBy";
        const string pconst_grdRecievedMaterialInfo_CreationDate = "CreationDate";
        const string pconst_grdRecievedMaterialInfo_ModifyBy = "ModifyBy";
        const string pconst_grdRecievedMaterialInfo_ModificationDate = "ModificationDate";


        const int pconst_grdRecievedMaterialInfo_ColIndex_Edit = 0;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Delete = 1;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialInformationID = 2;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModuleReferenceID = 3;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModuleSoftwareSubComponentID = 4;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModuleID = 5;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Module = 6;
        const int pconst_grdRecievedMaterialInfo_ColIndex_JobEntryID = 7;
        const int pconst_grdRecievedMaterialInfo_ColIndex_JobEntryReferenceID = 8;
        const int pconst_grdRecievedMaterialInfo_ColIndex_JobEntryNo = 9;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialTypeID = 10;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialType = 11;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialID = 12;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialCode = 13;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Material = 14;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MovementTypeID = 15;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MovementType = 16;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Quantity = 17;
        const int pconst_grdRecievedMaterialInfo_ColIndex_CreatedBy = 18;
        const int pconst_grdRecievedMaterialInfo_ColIndex_CreationDate = 19;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModifyBy = 20;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModificationDate = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvImpressionNo.ErrorMessage = ((Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                rqfvImpressionNoGetDetail.ErrorMessage = ((Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString()); ;
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varMaterialInformationID, int varModuleReferenceID, short varModuleSoftwareSubComponentID, int varModuleID, byte varMaterialTypeID, int varMaterialID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_General = new WS_DentaSoft.WS_General();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_General.Common_Material_Info_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID),Convert.ToInt16(objLogin_Information.LoginUserID), Convert.ToInt32(varMaterialInformationID), varModuleReferenceID, varModuleSoftwareSubComponentID, varModuleID, varMaterialTypeID, varMaterialID,0);

                Session["General_Material_Info_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["General_Material_Info_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                Session["General_Material_Info_Detail_DataSet_Original_Empty"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varMaterialInformationID, int varModuleReferenceID, short varModuleSoftwareSubComponentID, int varModuleID, byte varMaterialTypeID, int varMaterialID)
        {
            try
            {
                if (Search_Detail_Information(varMaterialInformationID, varModuleReferenceID, varModuleSoftwareSubComponentID, varModuleID, varMaterialTypeID, varMaterialID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {                    
                    if ((Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length > 0)
                    {
                        grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)+"and JobEntryID="+Convert.ToInt32(cmbImpressionNo.SelectedValue=="" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                    }
                    else
                    {
                        grdRecievedMaterialInfo.DataSource =  (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0];
                    }
                    grdRecievedMaterialInfo.VirtualItemCount = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length;
                                        
                    rdTabMaterialInformation.SelectedIndex = 0;
                    rdMulPageMaterialInformation.SelectedIndex = 0;
                    Set_Operation_Button();
                }

            }

            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(Session["General_Material_Info_Detail_DataSet"]);

            try
            {
                if ((grdRecievedMaterialInfo.EditItems.Count != 0) || (grdRecievedMaterialInfo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdRecievedMaterialInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0], pconst_grdRecievedMaterialInfo_MaterialID, pconst_grdRecievedMaterialInfo_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdRecievedMaterialInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdRecievedMaterialInfo,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0], pconst_grdRecievedMaterialInfo_ColIndex_MaterialInformationID, pconst_grdRecievedMaterialInfo_ColIndex_Delete, false, pconst_grdRecievedMaterialInfo_ColIndex_MaterialTypeID, pconst_grdRecievedMaterialInfo_ColIndex_MaterialID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdRecievedMaterialInfo);
                    
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "",true);
        }

        #endregion     


        #region  Fill Customer Info
        protected void Fill_CustomerInfo()
        {
            ViewState["LogIn_ReferenceID"] = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text;
            hdfCustomerCode.Value = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text;
            txtCustomerCode.Text = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerCode") as Label).Text;
            txtCustomerDescription.Text = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerDesc") as Label).Text;
        }
        #endregion
                  

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_General.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["General_Material_Info_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, hlnkHelp);
                    ViewState["MaterialInformationID"] = 0;
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];
                   
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["ModuleSoftwareSubComponentID"];
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"];
                    ViewState["JobEntryID"] = 0;
                    ViewState["JobEntryReferenceID"] = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                    ViewState["Set_Edit_Delete_Column"] = true;
                  
                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Fill_CustomerInfo();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialInformationID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), 0, 0);
                    Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobEntryReferenceID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdRecievedMaterialInfo, null);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_General = null;
                }
            }
        }
        
        #region Search_Detail_Information_CustomerMaterialSummeryInfo //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CustomerMaterialSummeryInfo(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerMaterialSummeryInfo);
                    Session["Customer_Material_Summery_Info"] = SQL_MyDataSet_Detail_Information;
                    Session["Customer_Material_Summery_Info_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    //objWS_General = new WS_DentaSoft.WS_General();

                    ////Grid New Code
                    ////*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_General.ge.PP_TJobEntry_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobInquiryID);

                    //Session["PP_TJobInquiry_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //Session["PP_TJobInquiry_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo//Grid New Code

        private void Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information_CustomerMaterialSummeryInfo(varJobInquiryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCustomerMaterialSummeryInfo.DataSource = (DataSet)Session["Customer_Material_Summery_Info"];
                    grdCustomerMaterialSummeryInfo.VirtualItemCount = (Session["Customer_Material_Summery_Info"] as DataSet).Tables[0].Rows.Count;
                    grdCustomerMaterialSummeryInfo.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            objWS_General = new WS_DentaSoft.WS_General();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = objWS_General.Material_Info_Search_Customer_Material_Summary(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["OrganizationUnitID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbImpressionNo.SelectedValue),Convert.ToInt32(ViewState["LogIn_ReferenceID"]), 0, 0, Convert.ToInt32(hdfCustomerCode.Value), chkIncludeAllImpression.Checked, false);
                Session["Customer_Material_Info"] = Sql_MyDataSet;
                rdTabCustomerMaterialSummery_TabClick(sender, e);               
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_General = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }


        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["General_Material_Info_Detail_DataSet"];

                        int varJobEntryReferenceID =Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_General.General_Material_Info_Save(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(cmbImpressionNo.SelectedValue), varJobEntryReferenceID, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Session["General_Material_Info_Detail_DataSet"] as DataSet);
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialInformationID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), 0, 0);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                }

                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                }

                finally
                {
                    objWS_General = null;
                }
            }
        }
     
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialInformationID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), 0, 0);
                Set_Operation_Button();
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

        protected void dsMovementTypeID_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMovement, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MovementType);
            }
            catch
            {

            }
            
        }
        //code for cmbImpression 
        protected void cmbImpressionNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e )
        {
            if (cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbImpressionNo.SelectedValue !="")
            {
                Fill_CustomerInfo();
           
                ViewState["JobEntryID"] = Request.QueryString["JobEntryID"];
                ViewState["JobEntryReferenceID"] = Request.QueryString["JobEntryReferenceID"];
                
                if ((Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length > 0)
                {
                    grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                }
                else
                {
                    grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0];
                }
                grdRecievedMaterialInfo.VirtualItemCount = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue)).Length;
                grdRecievedMaterialInfo.Rebind();
            }
            else
            {
                grdRecievedMaterialInfo.Rebind();
            }
        }

        // GRID RELATED CODING -----------------------------------

        protected void grdRecievedMaterialInfo_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["General_Material_Info_Detail_DataSet"];
                DataRow[] dr = null;
                DataRow[] drRecievedMaterial = null;
                if (rdTabMaterialInformation.SelectedIndex == 0)
                {
                    dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    //dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                }
                else if (rdTabMaterialInformation.SelectedIndex == 1)
                {
                    dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                   // dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                }
                if (dr != null)
                {
                    if (dr.Length > 0)
                    {
                        DataTable dtRecievedMaterial = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Copy();
                        dtRecievedMaterial.TableName = "RecievedMaterial";
                        dtRecievedMaterial.Rows.Clear();
                        if (rdTabMaterialInformation.SelectedIndex == 0)
                        {
                            drRecievedMaterial = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                            //dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                        }
                        else if (rdTabMaterialInformation.SelectedIndex == 1)
                        {
                            drRecievedMaterial = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                            //dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                            
                        }

                        for (int i = 0; i < dr.Length; i++)
                        {
                            drRecievedMaterial[i] = dtRecievedMaterial.NewRow();
                            for (int j = 0; j < dr[i].ItemArray.Length; j++)
                            {
                                drRecievedMaterial[i][j] = dr[i].ItemArray[j];
                            }
                            dtRecievedMaterial.Rows.Add(drRecievedMaterial[i]);
                        }
                        for (int i = 0; i < grdRecievedMaterialInfo.Items.Count; i++)
                        {
                            BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdRecievedMaterialInfo, dtRecievedMaterial, pconst_grdRecievedMaterialInfo_Edit, pconst_grdRecievedMaterialInfo_Delete, i);
                        }
                        ViewState["Set_Edit_Delete_Column"] = false;
                    }
                }
            }            
        }

        protected void grdRecievedMaterialInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //(Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("JobEntryIR = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                if (rdTabMaterialInformation.SelectedIndex == 0)
                {
                    DataRow[] dr;
                    //dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                    if (dr.Length == 0)
                    {
                        grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet_Original_Empty"] as DataSet).Tables[0];

                    }
                    else
                    {
                        grdRecievedMaterialInfo.DataSource = dr;
                    }
                                       
                }
                else if (rdTabMaterialInformation.SelectedIndex == 1)
                {
                    DataRow[] dr;
                    //dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    dr = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                    if (dr.Length == 0)
                    {
                        grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet_Original_Empty"] as DataSet).Tables[0];
                    }
                    else
                    {
                        grdRecievedMaterialInfo.DataSource = dr;
                    }                    
                }
            }
        }

        protected void grdRecievedMaterialInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdRecievedMaterialInfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdRecievedMaterialInfo, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Quantity].Controls[0] as RadNumericTextBox).Text = 1.ToString();
                
                if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut))
                {
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MovementTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobMovementType.Out).ToString();
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MovementTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobMovementType.In).ToString();
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdRecievedMaterialInfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox), (item[pconst_grdRecievedMaterialInfo_Quantity].Controls[0] as RadNumericTextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdRecievedMaterialInfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox), (item[pconst_grdRecievedMaterialInfo_Quantity].Controls[0] as RadNumericTextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    hdfItemCommandLabelName.Value = pconst_grdRecievedMaterialInfo_MaterialCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdRecievedMaterialInfo_Material + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }                
            }
        }

        protected void grdRecievedMaterialInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdRecievedMaterialInfo_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtMaterialCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_MaterialCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).TextChanged += new EventHandler(txtMaterialCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_Material.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);
                }
            }
        }

        protected void grdRecievedMaterialInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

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
                Session["General_Material_Info_Detail_DataSet"] = null;
                Session["General_Material_Info_Detail_DataSet"] = (Session["General_Material_Info_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if ((grdRecievedMaterialInfo.EditItems.Count != 0) || (grdRecievedMaterialInfo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    if (cmbImpressionNo.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo); 
                    }
                }
            }

        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["General_Material_Info_Detail_DataSet"];
                    DataRow[] MS_DataRow = null;
                    if (rdTabMaterialInformation.SelectedIndex == 0)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    }
                    else if (rdTabMaterialInformation.SelectedIndex == 1)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    }

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                        {
                            DataSet_Row = MS_DataRow[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                                {
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_Delete] = false;
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_MaterialInformationID] = 0;
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_JobEntryID] = cmbImpressionNo.SelectedValue;

                                    if (rdTabMaterialInformation.SelectedIndex == 0)
                                    {
                                        DataSet_Row[pconst_grdRecievedMaterialInfo_MaterialTypeID] = Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material);
                                    }
                                    else if (rdTabMaterialInformation.SelectedIndex == 1)
                                    {
                                        DataSet_Row[pconst_grdRecievedMaterialInfo_MaterialTypeID] = Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material);
                                    }

                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Rows.Add(DataSet_Row);
                                }
                                Session["General_Material_Info_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdRecievedMaterialInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                                {
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_Edit] = true;
                                }
                                Session["General_Material_Info_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdRecievedMaterialInfo.Items.Count + " );", true);
                        }
                    }
                }

                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["General_Material_Info_Detail_DataSet"];
                    DataRow[] MS_DataRow = null;
                    if (rdTabMaterialInformation.SelectedIndex == 0)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    }
                    else if (rdTabMaterialInformation.SelectedIndex == 1)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    }


                    if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                    {
                        MS_DataRow[e.Item.ItemIndex][pconst_grdRecievedMaterialInfo_Delete] = !Convert.ToBoolean(MS_DataRow[e.Item.ItemIndex][pconst_grdRecievedMaterialInfo_Delete]);
                    }

                    Session["General_Material_Info_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtMaterialCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_MaterialCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text.ToString(), Convert.ToByte(rdTabMaterialInformation.SelectedIndex == 0 ? BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material : BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material), true);
            ////Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, (sender as TextBox).Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text.ToString(), Convert.ToByte(rdTabMaterialInformation.SelectedIndex == 0 ? BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material : BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material), true);
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_MaterialID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdRecievedMaterialInfo_MaterialID)
                {
                   // ajxmngr.Alert((Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    ajxmngr.Alert((Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdRecievedMaterialInfo_Quantity)
                {
                    //ajxmngr.Alert((Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    ajxmngr.Alert((Session["General_Material_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void rdTabMaterialInformation_TabClick(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Clear_Grid(grdRecievedMaterialInfo);

            if (rdTabMaterialInformation.SelectedIndex == 0)
            {
                grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                grdRecievedMaterialInfo.VirtualItemCount = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue)).Length;
                grdRecievedMaterialInfo.DataBind();
            }
            else if (rdTabMaterialInformation.SelectedIndex == 1)
            {
                grdRecievedMaterialInfo.DataSource = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue));
                grdRecievedMaterialInfo.VirtualItemCount = (Session["General_Material_Info_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material) + "and JobEntryID=" + Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue)).Length;
                grdRecievedMaterialInfo.DataBind();
            }           
            ViewState["Set_Edit_Delete_Column"] = true;
        }


        protected void rdTabCustomerMaterialSummery_TabClick(object sender, EventArgs e)
        {
            if (Session["Customer_Material_Info"] != null)
            {
                if (rdTabCustomerMaterialSummery.SelectedIndex == 0)
                {
                    grdCustomerMaterialSummeryInfo.DataSource = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    grdCustomerMaterialSummeryInfo.VirtualItemCount = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length;
                    grdCustomerMaterialSummeryInfo.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);


                }
                else if (rdTabCustomerMaterialSummery.SelectedIndex == 1)
                {
                    grdCustomerMaterialSummeryInfo.DataSource = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    grdCustomerMaterialSummeryInfo.VirtualItemCount = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material)).Length;
                    grdCustomerMaterialSummeryInfo.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                }
            }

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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdRecievedMaterialInfo.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdRecievedMaterialInfo_MaterialCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["grdRecievedMaterialInfo_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    if (varSearchComponent[1].ToString() == pconst_grdRecievedMaterialInfo_Material)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["grdRecievedMaterialInfo_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdRecievedMaterialInfo_Row"] = null;
                                                }
                                            }

                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtMaterialCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtMaterialCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox), e);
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
            }
        }
        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                cmbImpressionNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtCustomerDescription.Text = "";
                txtCustomerCode.Text = "";
                hdfCustomerCode.Value = "";
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");                
                grdCustomerMaterialSummeryInfo.Rebind();
                rdTabCustomerMaterialSummery.Tabs[0].Selected = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion                        



        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}