using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.OleDb;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobInquiry_Bulk : System.Web.UI.Page
    {

        #region Variable Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        byte pvarInvoiceGenerated = 0;

        const byte pconstDataSet_Table_PP_TComments = 0;
        const byte pconstDataSet_Table_PP_TJobInquiry = 0;
        const byte pconstDataSet_Table_PP_TJobInquiryDetail = 1;

        const string pconst_grdCommentsDetail_Edit = "Edit";
        const string pconst_grdCommentsDetail_Delete = "Delete";
        const string pconst_grdCommentsDetail_CommentID = "CommentID";
        const string pconst_grdCommentsDetail_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdCommentsDetail_ModuleID = "ModuleID";
        const string pconst_grdCommentsDetail_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdCommentsDetail_JobEntryID = "JobEntryID";
        const string pconst_grdCommentsDetail_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdCommentsDetail_JobEntryNo = "JobEntryNo";
        const string pconst_grdCommentsDetail_ProductID = "ProductID";
        const string pconst_grdCommentsDetail_ProductCode = "ProductCode";
        const string pconst_grdCommentsDetail_Product = "Product";
        const string pconst_grdCommentsDetail_JobDesignID = "JobDesignID";
        const string pconst_grdCommentsDetail_JobDesignCode = "JobDesignCode@";
        const string pconst_grdCommentsDetail_JobDesign = "JobDesign";
        const string pconst_grdCommentsDetail_Comment = "Comment#";
        const string pconst_grdCommentsDetail_Comment1 = "Comment1";
        const string pconst_grdCommentsDetail_CommentDate = "CommentDate#";
        const string pconst_grdCommentsDetail_Createdby = "Createdby";
        const string pconst_grdCommentsDetail_CreationDate = "CreationDate";
        const string pconst_grdCommentsDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCommentsDetail_ModificationDate = "ModificationDate";
        const string pconst_grdCommentsDetail_Comm = "Comment";
        const string pconst_grdCommentsDetail_Comm1 = "Comment1";
        const string pconst_grdCommentsDetail_JobDesignCd = "JobDesignCode";
        const string pconst_grdCommentsDetail_ProductCd = "ProductCode";
        const string pconst_grdBlankSpace = "&nbsp;";

        const int pconst_grdCommentsDetail_ColIndex_Edit = 0;
        const int pconst_grdCommentsDetail_ColIndex_Delete = 1;
        const int pconst_grdCommentsDetail_ColIndex_CommentID = 2;
        const int pconst_grdCommentsDetail_ColIndex_ModuleReferenceID = 3;
        const int pconst_grdCommentsDetail_ColIndex_ModuleID = 4;
        const int pconst_grdCommentsDetail_ColIndex_ModuleSoftwareSubComponentID = 5;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryID = 6;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryReferenceID = 7;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryNo = 8;
        const int pconst_grdCommentsDetail_ColIndex_CommentDate = 9;
        const int pconst_grdCommentsDetail_ColIndex_Comment = 10;
        const int pconst_grdCommentsDetail_ColIndex_Comment1 = 11;
        const int pconst_grdCommentsDetail_ColIndex_ProductID = 12;
        const int pconst_grdCommentsDetail_ColIndex_ProductCode = 13;
        const int pconst_grdCommentsDetail_ColIndex_Product = 14;
        const int pconst_grdCommentsDetail_ColIndex_JobDesignID = 15;
        const int pconst_grdCommentsDetail_ColIndex_JobDesignCode = 16;
        const int pconst_grdCommentsDetail_ColIndex_JobDesign = 17;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"];

                //*** Screen wise changes

                rqfvImpressionNo.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationUnit.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString(); ;
                //////$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                ajxmngr.Alert(Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                Sql_MyCommonErrorMessage_DataSet = null;
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                if (ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] == null)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                }
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString() + " Error on SET OPERATION: " + ex.Message + ":" + ex.InnerException);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TJobInquiry_DataSet"] as DataSet) == null ? null : (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }
        #endregion

        #region Fill_Combo

        protected void Fill_Combo(int varModuleID, int varModuleReferenceId)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill_ScanClass(Session, cmbRXID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_RXID, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), varModuleID, varModuleReferenceId, true);
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(ViewState["Comments_Detail"]);

            try
            {
                if ((grdCommentDetailInfo.EditItems.Count != 0) || (grdCommentDetailInfo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Comments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_CommentID, pconst_grdCommentsDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdCommentDetailInfo,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Comments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_ColIndex_ModuleReferenceID, pconst_grdCommentsDetail_ColIndex_Delete, false, pconst_grdCommentsDetail_ColIndex_CommentDate, pconst_grdCommentsDetail_ColIndex_ProductID, pconst_grdCommentsDetail_ColIndex_JobDesignID) == false)
                //{
                //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdCommentDetailInfo, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Comments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_ColIndex_ModuleReferenceID, pconst_grdCommentsDetail_ColIndex_Delete, false, pconst_grdCommentsDetail_ColIndex_Comment, pconst_grdCommentsDetail_ColIndex_ProductID, pconst_grdCommentsDetail_ColIndex_JobDesignID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctor, txtDoctor.ID, imgbtndoctor.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtPatient, txtPatient.ID, imgbtnPatient.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtReferenceCustomerCode, txtReferenceCustomerCode.ID, imgbtnReferenceCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, hlnkHelp);
        }

        #endregion

        #region Show_Report_Of_Invoice
        protected void lnkbtnInvoice_Click(object sender, EventArgs e)
        {
            if (txtImpressionNo.Text == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    ReportDocument myReportDocument = new ReportDocument();
                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        if (chkInvoiceGenerated.Checked == true)
                        {
                            myReportDocument.Load(Server.MapPath("../Reports/rpt_pp_CustomerInvoice_Register.rpt"));
                            if (objWS_ProductionPlanning.Show_RPT_PP_Customer_Invoice_Register(Session, this, myReportDocument,
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID,
                                objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginReferenceID,
                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                txtImpressionNo.Text,
                                txtImpressionNo.Text,
                                Convert.ToDateTime(objLogin_Information.NullDate),
                                Convert.ToDateTime(objLogin_Information.NullDate),
                                true,
                                txtOrganizationUnit.Text,
                                txtCustomer.Text,
                                txtBranch.Text, 0, 0, Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful
                                )
                            {
                                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return;
                            }
                        }
                        else if (chkJobDeleveted.Checked == true)
                        {
                            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_pp_Delivery_Challan.rpt"));
                            if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID,
                                objLogin_Information.LoginRoleTypeID,
                                objLogin_Information.LoginOrganizationUnitID,
                                objLogin_Information.LoginUserID,
                                Convert.ToInt32(ViewState["JobDeliveryID"]),
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(ViewState["JobDeliveryReferenceID"]), "", "", true, Convert.ToInt32(ViewState["JobInquiry_EntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobInquiry_EntryReferenceID"]), (null as DataSet), 0, Convert.ToDateTime(dtpJobdeliverydate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return;

                            }
                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }
                    else
                    {

                        if (txtCustomerDeliveryno.Text != "")
                        {
                            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_pp_CustomerServiceInvoice.rpt"));

                            if (objWS_ProductionPlanning.Show_RPT_PP_CustomerServiceInvoice(Session, this, myReportDocument,
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                                Convert.ToInt32(hdfCustomerServiceInvoiceReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerServiceInvoiceReferenceID.Value),
                                Convert.ToInt32(Convert.ToInt32(hdfCustomerServiceInvoiceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerServiceInvoiceID.Value)), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                               "", "", (null as DataSet), Convert.ToByte(6),
                               Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                               Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return;
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }
        #endregion

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region ActivateRelatedButtons()
        private void ActivateRelatedButtons()
        {
            short varModuleSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);
            if (lnkbtnMaterialSummary.Enabled == true)
            {
                lnkbtnMaterialSummary.Attributes.Add("OnClick", "Open_MaterialSummary('" + Convert.ToInt32(ViewState["JobInquiry_EntryID"]) + "','" + Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + txtImpressionNo.Text + "')");
            }
            if (lnkbtnStageConfiguration.Enabled == true)
            {
                lnkbtnStageConfiguration.Attributes.Add("OnClick", "Open_StageConfiguration('" + Convert.ToInt32(ViewState["JobInquiry_EntryID"]) + "','" + Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "')");
            }
            if (lnkbtnJobProgressDetail.Enabled == true)
            {
                lnkbtnJobProgressDetail.Attributes.Add("OnClick", "Open_JobProgressDetail('" + Convert.ToInt32(ViewState["JobInquiry_EntryID"]) + "','" + Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + txtImpressionNo.Text + "')");
            }
            if (lnkbtnProductRate.Enabled == true)
            {
                lnkbtnProductRate.Attributes.Add("OnClick", "Open_ProductRateInformation('" + Convert.ToInt32(ViewState["JobInquiry_EntryID"]) + "','" + Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + txtImpressionNo.Text + "')");
            }
            if (lnkbtnJobInOutMovement.Enabled == true)
            {
                lnkbtnJobInOutMovement.Attributes.Add("OnClick", "Open_JobInOutMovement('" + Convert.ToInt32(ViewState["JobInquiry_EntryID"]) + "','" + Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + txtImpressionNo.Text + "')");
            }
            if (btnView.Enabled == true)
            {
                btnView.Attributes.Add("OnClick", "Open_ImageDetailWindow_New('" + ViewState["DBCode"].ToString() + "','" + Convert.ToInt32(ViewState["ModuleID"].ToString()) + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "')");
            }
            if (lnkbtnStageConfiguration.Enabled == true)
            {
                lnkbtnStageConfiguration.Attributes.Add("OnClick", "Open_StageConfiguration('" + Convert.ToInt32(ViewState["JobInquiry_EntryID"]) + "','" + Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToInt32(hdfOrganizationUnitID.Value) + "')");
            }

            if (lnkbtnviewAttempt.Enabled == true)
            {
                lnkbtnviewAttempt.Attributes.Add("OnClick", "Open_TicketAttachments('" + hdfTicketID.Value + "','" + hdfTicketReferenceID.Value + "',2,'" + hdfTicketNo.Value + "','" + txtImpressionNo.Text.Trim() + "')");
            }
        }

        private void EnableRelatedButtons()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            lnkbtnStageConfiguration.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TStageandTeethConfiguration, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            lnkbtnMaterialSummary.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.General_Material_Summary, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            lnkbtnJobProgressDetail.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProgressInfo, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            lnkbtnInvoice.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            lnkbtnProductRate.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TProductRate, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            lnkbtnJobInOutMovement.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.pp_TJobInOutMovement, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
        }
        #endregion

        #region Clear_Page_Control
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["JobInquiry_EntryID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["JobInquiry_EntryReferenceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["ProductID"] = "";
                lblDeliveryCourier.Text = "Delivery Courier";
                pvarInvoiceGenerated = 0;
                ViewState["ScreenInEditMode"] = false;
                hdfBranchID.Value = "";
                hdfDoctor.Value = "";
                dtpImpressionDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                chkInvoiceGenerated.Checked = false;
                chkJobDeleveted.Checked = false;
                btnView.Enabled = false;
                hdfInCourierNoCode.Value = "";
                chkInvoiceGenerated.Checked = false;
                chkJobDeleveted.Checked = false;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }

                cmbRXID.Items.Clear();
                hdfBranchID.Value = "";
                lnkJobProgressDetail.Text = "";
                txtAcceptingOrgUnit.Text = "";
                txtAcceptno.Text = "";
                txtAcceptOrgUnit.Text = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfCustomerID.Value = "";

                txtCustomerDeliveryno.Text = "";
                txtDeliveryCourier.Text = "";
                hlnkDeliverytrackingURL.Text = "";
                txtDispatchCourier.Text = "";
                txtDispatchJobno.Text = "";
                txtDispatchOrgUnit.Text = "";
                txtDoctor.Text = "";
                txtFinishJobno.Text = "";
                txtImpressionNo.Text = "";
                txtjobDeliveryno.Text = "";
                txtJobEntryRefJobNo.Text = "";
                txtJobType.Text = "";
                //txtOrganizationUnit.Text = "";
                //txtOrganizationUnitCode.Text = "";
                txtPatient.Text = "";
                hlnkTrackingURL.Text = "";
                txtCollectJobNumber.Text = "";
                hlnkCollectTranckingURL.Text = "";
                txtCollectCourier.Text = "";
                dtpCollectJobDate.SelectedDate = null;

                txtStatus.Text = "";
                txtProgressDetail.Text = "";

                hdfCustomerServiceInvoiceID.Value = "";
                hdfCustomerServiceInvoiceReferenceID.Value = "";
                dtpAcceptDate.SelectedDate = null;
                dtpCustomerDeliveryDate.SelectedDate = null;
                dtpDispatchDate.SelectedDate = null;
                dtpexptDeliveryDate.SelectedDate = null;
                dtpFinishJobDate.SelectedDate = null;
                dtpJobdeliverydate.SelectedDate = null;
                // btnShowHide.Visible = false;
                cmbRXID.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;


                //txtRedoReasonCode.Text = "";
                //txtRedoReasonDescription.Text = "";
                //dtpSendDate.SelectedDate = null;
                //txtCorrectionReasonCode.Text = "";
                //txtCorrectionReasonDescription.Text = "";
                //dtpReceivedDate.SelectedDate = null;
                //txtInCourierCode.Text = "";
                //txtInCourierDescription.Text = "";
                //lnkbtnncomingCourierAWBNumber.Text = "";
                //txtOutCourierCode.Text = "";
                //txtOutCourierDescription.Text = "";
                //lnkOutgoingCourierAWBNumber.Text = "";
                //lnkInwardTrackingno.Text = "";
                //lnkOutwardTrackingNo.Text = "";
                //lnkbtnStageConfiguration.Enabled = false;
                //lnkbtnMaterialSummary.Enabled = false;
                //lnkbtnJobProgressDetail.Enabled = false;
                //lnkbtnJobInOutMovement.Enabled = false;
                //lnkbtnInvoice.Enabled = false;
                //lnkbtnProductRate.Enabled = false;
                //lnkbtnStageConfiguration.Enabled = false;

                hdfIsGroupCustomer.Value = "";
                txtReferenceCustomer.Text = "";
                txtReferenceCustomerCode.Text = "";
                hdfReferenceCustomerID.Value = "";
                imgbtnReferenceCustomer.Enabled = true;
                txtReferenceCustomerCode.ReadOnly = false;
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                pnlDetailedInfo.Visible = false;
                hdfTicketNo.Value = "";
                pnlMultipleTxt.Visible = true;
                hdfTicketID.Value = "";
                hdfTicketReferenceID.Value = "";

                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                {
                    SetLoginProprties();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["DataSet_RowCounter"] = -1;
                Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                Session["PP_TJobInquiry_DataAdapter"] = null;
                ViewState["PP_TJobInquiry_DataSet"] = null;
                btnDiscard.ForeColor = System.Drawing.Color.Green;
                btnDiscard.Text = "Discard";
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), true);
                Set_Operation_Button();

                grdContactInformation.DataSource = null;
                grdContactInformation.DataBind();

                RadTextBox1.Text = "";
                RadTextBox2.Text = "";
                RadTextBox3.Text = "";
                RadTextBox4.Text = "";
                RadTextBox5.Text = "";
                RadTextBox6.Text = "";
                RadTextBox7.Text = "";
                RadTextBox8.Text = "";
                RadTextBox9.Text = "";
                RadTextBox10.Text = "";
                RadTextBox11.Text = "";
                RadTextBox12.Text = "";
                RadTextBox13.Text = "";
                RadTextBox14.Text = "";
                RadTextBox15.Text = "";
                RadTextBox16.Text = "";
                RadTextBox17.Text = "";
                RadTextBox18.Text = "";
                RadTextBox19.Text = "";
                RadTextBox20.Text = "";
                //RadTextBox21.Text = "";
                //RadTextBox22.Text = "";
                //RadTextBox23.Text = "";
                //RadTextBox24.Text = "";


                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, RadTextBox1);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varJobInquiryID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCommentDetailInfo);
                    // SQL_MyDataSet_Detail_Information.Tables.Add(SQL_MyDataSet_Detail_Information_TCDDetail.Tables[0].Copy());

                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Comments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varJobInquiryID == 0 && varFromClearScreen == false)
                {
                    (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["Comments_Detail_Original"] = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TComments_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, varJobInquiryID, varReferenceID, 0, 0, "", out SQL_MyDataAdapter);
                    Session["Comments_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Comments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobInquiryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCommentDetailInfo.DataSource = (DataSet)ViewState["Comments_Detail"];
                    grdCommentDetailInfo.VirtualItemCount = (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdCommentDetailInfo.CurrentPageIndex = 0;
                    grdCommentDetailInfo.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ////*** Screen wise changes
                ViewState["JobInquiry_EntryID"] = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString();
                ViewState["JobInquiry_EntryReferenceID"] = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                txtImpressionNo.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ImpressionNo"].ToString();


                dtpImpressionDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ImpressionDate"].ToString());
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["EntryDate"].ToString());

                txtJobType.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["JobType"].ToString();
                txtJobEntryRefJobNo.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();

                hdfCustomerID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                {
                    txtCustomerCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                    txtCustomer.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                }
                else
                {
                    txtCustomerCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerCode"].ToString();
                    txtCustomer.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceCustomer"].ToString();
                }

                hdfBranchID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["BranchID"].ToString();
                txtBranchCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["BranchCode"].ToString();
                txtBranch.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Branch"].ToString();
                chkDiscard.Checked = Convert.ToBoolean((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["IsDiscard"]);
                txtPatient.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Patient"].ToString();

                hdfDoctor.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DoctorID"].ToString();
                txtDoctor.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Doctor"].ToString();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                       BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                       BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                       objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfBranchID.Value), 0, false, true, false, true);
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                Search_Detail_Information_For_ClassInformation();
                string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), 0, objLogin_Information.LoginFinancialYearID);

                ViewState["DBCode"] = varDBCode;
                Fill_Combo(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]));
                cmbRXID.SelectedValue = (BL_Common.Form_Common_Method.Get_SelectedRXID(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), varDBCode)).ToString();

                // cmbRXID.SelectedValue = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["RXID"].ToString();
                if (cmbRXID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbRXID.SelectedIndex = 1;
                }
                ViewState["ModuleID"] = cmbRXID.SelectedValue;
                if (cmbRXID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnView.Enabled = true;
                }
                else
                {
                    btnView.Enabled = false;
                }
                //cmbRXID.Text = "";

                //lnkbtnTrackingUrl.NavigateUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["TrackingURL"].ToString();
                //lnkbtnTrackingUrl.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["TrackingURL"].ToString();

                txtCustomerCourier.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DeliveryDescription"].ToString();
                hlnkCustomerTrackingURL.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceTrackingno"].ToString();
                hlnkCustomerTrackingURL.NavigateUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceTrackingURL"].ToString();


                hdfReferenceCustomerID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerID"].ToString();
                txtReferenceCustomerCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceCustomerCode"].ToString();
                txtReferenceCustomer.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ReferenceCustomer"].ToString();
                hdfIsGroupCustomer.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"].ToString();

                chkInvoiceGenerated.Checked = Convert.ToBoolean((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"].ToString());
                chkJobDeleveted.Checked = Convert.ToBoolean((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["JobDelivered"].ToString());

                ViewState["JobDeliveryID"] = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["JobDeliveryID"].ToString();
                ViewState["JobDeliveryReferenceID"] = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["JobDeliveryReferenceID"].ToString();

                hdfTicketNo.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["TicketNo"].ToString();
                hdfTicketID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["TicketRegisterID"].ToString();
                hdfTicketReferenceID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["TicketReferenceID"].ToString();

                if (hdfTicketNo.Value != "")
                {
                    lnkbtnviewAttempt.Enabled = true;
                }
                else
                {
                    lnkbtnviewAttempt.Enabled = false;
                }

                //lnkbtnTrackingUrl.PostBackUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["TrackingURL"].ToString();

                //txtBranch.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Branch"].ToString();
                lnkJobProgressDetail.Text = "";
                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                {
                    if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                    {

                        txtReferenceCustomerCode.ReadOnly = true;
                        imgbtnReferenceCustomer.Enabled = false;

                    }
                    else
                    {
                        txtReferenceCustomerCode.ReadOnly = false;
                        imgbtnReferenceCustomer.Enabled = true;
                    }
                }
                else
                {
                    txtReferenceCustomerCode.ReadOnly = true;
                    imgbtnReferenceCustomer.Enabled = false;
                }

                txtCollectJobNumber.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CollectJobno"].ToString();
                txtCollectCourier.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CollectCourier"].ToString();
                hlnkCollectTranckingURL.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Collecttrackingno"].ToString();
                hlnkCollectTranckingURL.NavigateUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CollecttrackingURL"].ToString();

                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CollectDate"] == DBNull.Value)
                {
                    dtpCollectJobDate.SelectedDate = null;
                }
                else
                {

                    dtpCollectJobDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CollectDate"]);
                }

                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["AcceptDate"] == DBNull.Value)
                {
                    dtpAcceptDate.SelectedDate = null;
                }
                else
                {

                    dtpAcceptDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["AcceptDate"]);
                }
                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceDate"] == DBNull.Value)
                {
                    dtpCustomerDeliveryDate.SelectedDate = null;
                }
                else
                {

                    dtpCustomerDeliveryDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceDate"]);
                }

                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DispatchDate"] == DBNull.Value)
                {
                    dtpDispatchDate.SelectedDate = null;
                }
                else
                {

                    dtpDispatchDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DispatchDate"]);
                }

                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["exptDeliveryDate"] == DBNull.Value)
                {
                    dtpexptDeliveryDate.SelectedDate = null;
                    //   dtpDueDate.SelectedDate = null;
                }
                else
                {

                    dtpexptDeliveryDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["exptDeliveryDate"]);
                    //  dtpDueDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["exptDeliveryDate"]);
                }


                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["FinishJobDate"] == DBNull.Value)
                {
                    dtpFinishJobDate.SelectedDate = null;
                }
                else
                {

                    dtpFinishJobDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["FinishJobDate"]);
                }


                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Jobdeliverydate"] == DBNull.Value)
                {
                    dtpJobdeliverydate.SelectedDate = null;
                }
                else
                {

                    dtpJobdeliverydate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Jobdeliverydate"]);
                }

                txtDoctor.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Doctor"].ToString();

                txtDispatchJobno.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DispatchJobno"].ToString();

                txtDispatchCourier.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DispatchCourier"].ToString();

                hlnkDeliverytrackingURL.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Deliverytrackingno"].ToString();
                hlnkDeliverytrackingURL.NavigateUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Deliverytrackingurl"].ToString();

                txtAcceptno.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Acceptno"].ToString();

                txtAcceptOrgUnit.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["AcceptOrgUnit"].ToString();

                txtDispatchOrgUnit.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DispatchOrgUnit"].ToString();

                txtAcceptingOrgUnit.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["AcceptingOrgUnit"].ToString();

                txtjobDeliveryno.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["jobDeliveryno"].ToString();

                txtDispatchCourier.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DispatchCourier"].ToString();

                hlnkDeliverytrackingURL.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Deliverytrackingno"].ToString();
                hlnkDeliverytrackingURL.NavigateUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Deliverytrackingurl"].ToString();
                if ((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DeliveryCourier"].ToString() != "")
                {
                    lblDeliveryCourier.Text = "Delivery Courier";
                    txtDeliveryCourier.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DeliveryCourier"].ToString();
                }
                else
                {
                    lblDeliveryCourier.Text = "Delivery Person";
                    txtDeliveryCourier.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["DeliveryPerson"].ToString();
                }

                hlnkTrackingURL.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Dispatchtrackingno"].ToString();
                hlnkTrackingURL.NavigateUrl = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Dispatchtrackingurl"].ToString();

                txtCustomerDeliveryno.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceNo"].ToString();

                hdfCustomerServiceInvoiceID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceID"].ToString();
                hdfCustomerServiceInvoiceReferenceID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CustomerServiceInvoiceReferenceID"].ToString();

                txtFinishJobno.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["FinishJobno"].ToString();

                txtStatus.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["Status"].ToString();

                txtProgressDetail.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["ProgressDetail"].ToString();
                ViewState["BranchNo"] = hdfBranchID.Value;
                ViewState["ClientCode"] = hdfCustomerID.Value;

                //txtRedoReasonCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["RedoReasionCode"].ToString();
                //txtRedoReasonDescription.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["RedoReasion"].ToString();
                //dtpSendDate.SelectedDate = DateTime.Now;
                //txtCorrectionReasonCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CorrectionReasionCode"].ToString();
                //txtCorrectionReasonDescription.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["CorrectionReasion"].ToString();
                //dtpReceivedDate.SelectedDate = DateTime.Now;
                //txtInCourierCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["IncommingCourierCode"].ToString();
                //txtInCourierDescription.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["IncommingCourier"].ToString();
                //lnkbtnncomingCourierAWBNumber.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["IncomingAWBNo"].ToString();
                //txtOutCourierCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OutCourierCode"].ToString();
                //txtOutCourierDescription.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OutCourier"].ToString();
                //lnkOutgoingCourierAWBNumber.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OutGoingAWBNo1"].ToString();
                //lnkInwardTrackingno.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["InwardTrackingno"].ToString();
                //lnkOutwardTrackingNo.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OutwardTrackingNo"].ToString();

                hdfOrganizationUnitID.Value = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                pvarInvoiceGenerated = Convert.ToByte((Convert.ToBoolean((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["InvoiceGenerated"]) == true ? 1 : 0));
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), false);
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                chkDiscard.Checked = Convert.ToBoolean((ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows[pvarDataSet_RowCounter]["IsDiscard"]);
                if (chkDiscard.Checked == true)
                {
                    btnDiscard.ForeColor = System.Drawing.Color.Red;
                    btnDiscard.Text = "Keep";
                }
                else
                {
                    btnDiscard.ForeColor = System.Drawing.Color.Green;
                    btnDiscard.Text = "Discard";
                }
                pnlDetailedInfo.Visible = true;
                pnlMultipleTxt.Visible = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    btnView.Enabled = false;
                    Set_Validator_Error_Message();
                    ViewState["ModuleID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["JobInquiry_EntryID"] = 0;
                    ViewState["JobInquiry_EntryReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["SetReadOnlyColumn_JobInquiry"] = true;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ProductID"] = "0";
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), true);
                    EnableRelatedButtons();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommentDetailInfo, null);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                    {
                        SetLoginProprties();
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    if (Request["JobEntry"] != null)
                    {
                        dtpDueDate.Visible = true;
                        lblDueDate.Visible = true;
                        txtImpressionNo.Text = Request["JobEntry"].ToString();
                        SearchImpression(null, null);
                    }
                    if (Request["JobEntryID"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        ViewState["JobInquiry_EntryID"] = Request["JobEntryID"].ToString();
                        ViewState["JobInquiry_EntryReferenceID"] = Request["ReferenceID"].ToString();
                        btnSearch_Click(sender, e);
                        txtCustomerCode.ReadOnly = true;
                        txtReferenceCustomerCode.ReadOnly = true;
                        txtBranchCode.ReadOnly = true;
                        txtDoctor.ReadOnly = true;
                        txtPatient.ReadOnly = true;
                        txtImpressionNo.ReadOnly = true;
                        txtJobEntryRefJobNo.ReadOnly = true;
                        btnShowHide.Visible = false;
                        btnSearch.Visible = false;
                        imgbtnCustomerCode.Enabled = false;
                        imgbtnReferenceCustomer.Enabled = false;
                        imgbtnBranchCode.Enabled = false;
                        imgbtndoctor.Enabled = false;
                        imgbtnPatient.Enabled = false;
                        imgbtnImpressionNo.Enabled = false;
                        pnlDetailedInfo.Visible = true;
                        //pnlNavigationButton.Visible = false;
                        // pnlOperationButton.Visible = false;
                        lblScreenInformation.Text = "CASE DETAIL";
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, RadTextBox1);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error on Page Load: " + ex.Message + ":" + ex.InnerException);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private void SetLoginProprties()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtOrganizationUnitCode.Visible = false;
            txtOrganizationUnit.Visible = false;
            imgbtnOrganizationUnitCode.Visible = false;
            lblOrganizationUnitCode.Visible = false;
            txtReferenceCustomerCode.ReadOnly = true;
            imgbtnReferenceCustomer.Enabled = false;
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login)
            {
                hdfCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                txtCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                txtCustomer.Text = objLogin_Information.LoginCustomer;
                txtCustomerCode.ReadOnly = true;
                txtCustomer.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;

            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
            {
                hdfCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                txtCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                txtCustomer.Text = objLogin_Information.LoginCustomer;
                txtCustomerCode.ReadOnly = true;
                txtCustomer.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;

                hdfBranchID.Value = objLogin_Information.LoginBranchID.ToString();
                txtBranchCode.Text = objLogin_Information.LoginBranchCode;
                txtBranch.Text = objLogin_Information.LoginBranch;
                txtBranchCode.ReadOnly = true;
                imgbtnBranchCode.Enabled = false;
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
            {
                hdfCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                txtCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                txtCustomer.Text = objLogin_Information.LoginCustomer;
                txtCustomerCode.ReadOnly = true;
                txtCustomer.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;

                hdfBranchID.Value = objLogin_Information.LoginBranchID.ToString();
                txtBranchCode.Text = objLogin_Information.LoginBranchCode;
                txtBranch.Text = objLogin_Information.LoginBranch;
                txtBranchCode.ReadOnly = true;
                imgbtnBranchCode.Enabled = false;

                hdfDoctor.Value = objLogin_Information.LoginDoctorID.ToString();
                txtDoctor.Text = objLogin_Information.LoginDoctor;
                txtDoctor.ReadOnly = true;
                imgbtndoctor.Enabled = false;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
        }

        #region Operation Buttons
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    int varCommentID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record   

                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["Comments_Detail"];

                        if (Request["JobEntry"] != null)
                        {
                            try
                            {

                                if (dtpDueDate.SelectedDate <= dtpImpressionDate.SelectedDate)
                                {
                                    ajxmngr.Alert("New Due Date Should be Greater than Imression Date");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                                    return;
                                }

                                varError_Number = objWS_ProductionPlanning.PP_TComments_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments,
                                Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                                Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry),
                                Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                                Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginRoleTypeID,
                                out varCommentID, (ViewState["Comments_Detail"] as DataSet), (ViewState["Comments_Detail"] as DataSet));
                                Sql_MyDataSet = null;

                                if (dtpDueDate.SelectedDate != null)
                                {
                                    objWS_ProductionPlanning.Update_DueDate(Convert.ToString(txtImpressionNo.Text.Trim()),
                                    Convert.ToDateTime(dtpDueDate.SelectedDate), "".Trim(), objLogin_Information.LoginUserID, 0);

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                                }

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    if ((bool)(ViewState["ScreenInEditMode"]) == true)
                                    {
                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), false);
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        Clear_Page_Control();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }



                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

                            }

                        }
                        else
                        {

                            //*** Screen wise changes for parameters         ViewState["JobInquiry_EntryID"]ViewState["JobInquiry_EntryReferenceID"]           

                            varError_Number = objWS_ProductionPlanning.PP_TComments_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments,
                            Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                            Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry),
                            Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                            Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginRoleTypeID,
                            out varCommentID, (ViewState["Comments_Detail"] as DataSet), (ViewState["Comments_Detail"] as DataSet));
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                if ((bool)(ViewState["ScreenInEditMode"]) == true)
                                {
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), false);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                }
                                else
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString() + " Error on SAVE: " + ex.Message + ":" + ex.InnerException);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    }

                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void btnDiscard_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    int varCommentID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record   

                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["Comments_Detail"];

                        varError_Number = objWS_ProductionPlanning.PP_TComments_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments,
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                        Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry),
                        Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginRoleTypeID,
                        out varCommentID, (ViewState["Comments_Detail"] as DataSet), (ViewState["Comments_Detail"] as DataSet));
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            varError_Number = objWS_ProductionPlanning.DiscardCase(
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry),
                        Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginRoleTypeID,
                        btnDiscard.ForeColor == System.Drawing.Color.Green ? true : false);
                            if (btnDiscard.ForeColor == System.Drawing.Color.Green)
                            {
                                btnDiscard.ForeColor = System.Drawing.Color.Red;
                                btnDiscard.Text = "Keep";
                                chkDiscard.Checked = true;
                            }
                            else
                            {
                                btnDiscard.ForeColor = System.Drawing.Color.Green;
                                btnDiscard.Text = "Discard";
                                chkDiscard.Checked = false;
                            }
                            Sql_MyDataSet = null;
                            if ((bool)(ViewState["ScreenInEditMode"]) == true)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), false);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    }

                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter

                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobInquiry_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                        (ViewState["JobInquiry_EntryID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["JobInquiry_EntryID"])),
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobInquiry_EntryReferenceID"]),
                        "", "", 0, 0, 0, 0, "", objLogin_Information.NatureOfBusinessID, out Sql_MyDataSet, out SQL_MyDataAdapter, 0);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobInquiry_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, (ViewState["JobInquiry_EntryID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["JobInquiry_EntryID"])), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LoginReferenceID.ToString() : ViewState["JobInquiry_EntryReferenceID"]), txtJobEntryRefJobNo.Text.Trim(), txtPatient.Text, (hdfCustomerID.Value == "" ? 0 : Convert.ToInt32(hdfCustomerID.Value)), (hdfReferenceCustomerID.Value == "" ? 0 : Convert.ToInt32(hdfReferenceCustomerID.Value)), (hdfBranchID.Value == "" ? 0 : Convert.ToInt32(hdfBranchID.Value)), Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), "", objLogin_Information.NatureOfBusinessID, out Sql_MyDataSet, out SQL_MyDataAdapter, 0);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_TJobInquiry_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobInquiry_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                }
                //$$$ If in search system not found record
                else
                {
                    // btnShowHide.Visible = false;
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString() + " Error on SEARCH: " + ex.Message + ":" + ex.InnerException);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCommentDetailInfo);
                ViewState["ScreenInEditMode"] = false;
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error on CLEAR: " + ex.Message + ":" + ex.InnerException);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }
        #endregion

        #region Navigation Buttons

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_TJobInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobInquiry].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        #endregion

        #region Image Button Click // Component Search

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }
        protected void imgbtnCustomerCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnBranchCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChanged(sender, e);
        }
        protected void imgbtnPatient_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatient_TextChanged(sender, e);
        }
        protected void imgbtndoctor_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctor_TextChanged(sender, e);
        }
        protected void imgbtnReferenceCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceCustomerCode_TextChanged(sender, e);
        }
        #endregion

        protected void cmbRXID_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewState["ModuleID"] = cmbRXID.SelectedValue;
            ActivateRelatedButtons();
        }

        #region Text Change

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode_.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode_.Text.Trim(), 0, 0, 0, 0, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value != "")
            {

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();

                hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtBranch.Text = My_DataRow["Branch"].ToString();
                hdfIsGroupCustomer.Value = My_DataRow["IsGroupCustomer"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfCustomerID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                {
                    hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                    txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                    txtReferenceCustomer.Text = txtCustomer.Text;
                    txtReferenceCustomerCode.ReadOnly = true;
                    imgbtnReferenceCustomer.Enabled = false;

                }
                else
                {
                    hdfReferenceCustomerID.Value = "";
                    txtReferenceCustomerCode.Text = "";
                    txtReferenceCustomer.Text = "";
                    txtReferenceCustomerCode.ReadOnly = false;
                    imgbtnReferenceCustomer.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                }


            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtReferenceCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                if (hdfCustomerID.Value != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtReferenceCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtReferenceCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    hdfReferenceCustomerID.Value = My_DataRow["ID"].ToString();
                    txtReferenceCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtReferenceCustomer.Text = My_DataRow["Description"].ToString();
                    hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtBranch.Text = My_DataRow["Branch"].ToString();
                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Description"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                    }
                }
                else
                {
                    txtReferenceCustomerCode.Text = "";
                    ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                hdfDoctor.Value = "";
                txtDoctor.Text = "";
            }
            else
            {
                txtReferenceCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }


        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                int barBranchID = 0;
                barBranchID = Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) : Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, barBranchID, 0, "", txtBranchCode.Text.Trim(), 0, false, 0, true);
                ViewState["ImageButtonClicked"] = false;

                hdfBranchID.Value = My_DataRow["ID"].ToString();
                txtBranchCode.Text = My_DataRow["Code"].ToString();
                txtBranch.Text = My_DataRow["Description"].ToString();

                if (hdfBranchID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                }
            }
            else
            {
                txtBranchCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtDoctor_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctor.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctor.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), "", txtDoctor.Text.Trim(), true);
                ViewState["ImageButtonClicked"] = false;

                hdfDoctor.Value = My_DataRow["ID"].ToString();
                txtDoctor.Text = My_DataRow["Description"].ToString();
                if (hdfDoctor.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                }
            }
            else
            {
                txtDoctor.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtPatient_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (hdfCustomerID.Value != "")
            //{
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient, txtPatient.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatient.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, "", txtPatient.Text, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
            Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true, false, false);
            ViewState["ImageButtonClicked"] = false;
            txtPatient.Text = My_DataRow["Patient"].ToString();
            if (txtPatient.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            //}
            //else
            //{
            //    ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //  }
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
            //{
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtImpressionNo.ID, out My_DataRow, 
            //BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, 
            //objLogin_Information.OrganizationLanguageID, 
            //objLogin_Information.LoginLanguageID, 
            //objLogin_Information.LoginUserID, 
            //objLogin_Information.LoginRoleTypeID,
            //0, 
            //objLogin_Information.LoginReferenceID,
            //Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //0, 0, 
            //txtImpressionNo.Text,
            //objLogin_Information.NullDate, 
            //"", 
            //objLogin_Information.NullDate,
            //"",
            //objLogin_Information.NullDate,
            //Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 
            //0,
            //Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
            //Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value),
            //0, 
            //"", 0,
            //"", 0, 0, 0
            //);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient,
            txtImpressionNo.Text.Trim(),
            false,
            Convert.ToBoolean(ViewState["ImageButtonClicked"]),
            txtImpressionNo.ID, out My_DataRow,
            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
            objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID,
            objLogin_Information.LoginRoleTypeID,
            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            objLogin_Information.LoginUserID,
            objLogin_Information.LoginReferenceID, 0,
            txtImpressionNo.Text.Trim(),
            txtPatient.Text.Trim(),
            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
            Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
            Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
            Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true, false, true);
            txtImpressionNo.Text = My_DataRow["Code"].ToString();
            ViewState["JobInquiry_EntryID"] = My_DataRow["ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ID"].ToString();
            ViewState["JobInquiry_EntryReferenceID"] = My_DataRow["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ReferenceID"].ToString();

            if (txtImpressionNo.Text != "")
            {
                btnSearch_Click(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            else
            {
                Clear_Page_Control();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            //}
            //else
            //{
            //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtImpressionNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtImpressionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtImpressionNo.Text.Trim(), "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, 0, 0, 0);
            //    if (My_DataRow["TransactionNumber"].ToString() != "")
            //    {
            //        txtImpressionNo.Text = My_DataRow["TransactionNumber"].ToString();
            //        ViewState["JobInquiry_EntryID"] = My_DataRow["ID"].ToString();
            //        ViewState["JobInquiry_EntryReferenceID"] = My_DataRow["ReferenceID"].ToString();
            //        ViewState["Search_From_TextChange"] = true;
            //        btnSearch_Click(sender, e);
            //    }
            //    else
            //    {
            //        Clear_Page_Control(true);
            //        cmbRXID.Items.Clear();
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            //    }
            //}
            ViewState["ImageButtonClicked"] = false;

        }

        protected void SearchImpression(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient,
            txtImpressionNo.Text.Trim(),
            false,
            Convert.ToBoolean(ViewState["ImageButtonClicked"]),
            txtImpressionNo.ID, out My_DataRow,
            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
            objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID,
            objLogin_Information.LoginRoleTypeID,
            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            objLogin_Information.LoginUserID,
            objLogin_Information.LoginReferenceID, 0,
            txtImpressionNo.Text.Trim(),
            txtPatient.Text.Trim(),
            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
            Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value),
            Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
            Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true, false, true);
            txtImpressionNo.Text = My_DataRow["Code"].ToString();
            ViewState["JobInquiry_EntryID"] = My_DataRow["ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ID"].ToString();
            ViewState["JobInquiry_EntryReferenceID"] = My_DataRow["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ReferenceID"].ToString();
            ViewState["Search_From_TextChange"] = true;
            btnSearch_Click(null, null);


        }


        protected void txtProduct_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (ViewState["JobInquiry_EntryID"].ToString() != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommentsDetail_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), 0, (sender as TextBox).Text.ToString());
                (varGridEditableItem[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleID"].ToString();
                (varGridEditableItem[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                ViewState["ProductID"] = My_DataRow["ModuleID"].ToString();

                //      After Changing product all the designs provided according to previous product should be set to null....
                {
                    (varGridEditableItem[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).Text = "";
                }

            }
            else
            {
                (varGridEditableItem[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            }

            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void txtJobdesign_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (ViewState["ProductID"].ToString() != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), Convert.ToInt32(ViewState["ProductID"]), (sender as TextBox).Text.ToString());
                (varGridEditableItem[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox));
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        #endregion

        #region Grid CommentDetailInfo

        protected void grdCommentDetailInfo_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCommentDetailInfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCommentDetailInfo, (ViewState["Comments_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TComments], pconst_grdCommentsDetail_Edit, pconst_grdCommentsDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdCommentDetailInfo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCommentDetailInfo.DataSource = (ViewState["Comments_Detail"] as DataSet);
            }
        }

        protected void grdCommentDetailInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {
                if ((grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_CommentID].Text == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_CommentID].Text == pconst_grdBlankSpace)
                   && (e.CommandName != RadGrid.EditCommandName))
                {
                    Update_Single_Row_In_Dataset(e);
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                else
                {
                    e.Canceled = true;
                    ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["Comments_Detail"] = null;
                ViewState["Comments_Detail"] = (ViewState["Comments_Detail_Original"] as DataSet).Copy();
                ViewState["TJournalVoucher_Detail_SerialNo"] = 0;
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
                ViewState["SetReadOnlyColumn_JobInquiry"] = true;
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (ViewState["JobInquiry_EntryID"].ToString() == "")
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());

                    }
                }
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    ViewState["ReferenceJobEntryReferenceID"] = grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_JobEntryReferenceID].Text;
                    ViewState["RefJobEntryID"] = grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_JobEntryID].Text;

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_JobInquiry"] = true;
                        grdCommentDetailInfo.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdCommentDetailInfo.EditItems.Count != 0) || (grdCommentDetailInfo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdCommentDetailInfo.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Comments_Detail"];
                ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdCommentDetailInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCommentsDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProduct_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobdesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).TextChanged += new EventHandler(txtProduct_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_Product.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobdesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesign.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);
                }
            }
        }

        protected void grdCommentDetailInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommentDetailInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCommentDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //multilanguage                
                if ((item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                    else
                    {
                        (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                    }
                }
                (item[pconst_grdCommentsDetail_Comment].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item[pconst_grdCommentsDetail_Comment].Controls[0] as TextBox).Rows = 3;
                if ((item[pconst_grdCommentsDetail_CommentID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;

                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_Comment].UniqueName = pconst_grdCommentsDetail_Comment;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                }
                else
                {
                    grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_Comment1].UniqueName = pconst_grdCommentsDetail_Comment1;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdCommentsDetail_CommentDate + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdCommentsDetail_Comment1)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_Comment);
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdCommentsDetail_Comment)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_Comment);
                    }
                }


                if (varColumnUniqueName == pconst_grdCommentsDetail_CommentDate)
                {
                    ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_CommentDate);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Comments_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdCommentsDetail_Delete] = false;
                                DataSet_Row[pconst_grdCommentsDetail_CommentID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Add(DataSet_Row);

                                ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdCommentDetailInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCommentsDetail_Edit] = true;
                                ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCommentDetailInfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Comments_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentDetailInfo.CurrentPageIndex * grdCommentDetailInfo.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentDetailInfo.CurrentPageIndex * grdCommentDetailInfo.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentDetailInfo.CurrentPageIndex * grdCommentDetailInfo.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete].ToString()));
                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProduct_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProduct_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobdesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobdesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);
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

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            ViewState["JobInquiry_EntryID"] = hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value;
                                            ViewState["JobInquiry_EntryReferenceID"] = hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value;
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            ViewState["JobInquiry_EntryID"] = hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value;
                                            ViewState["JobInquiry_EntryReferenceID"] = hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value;

                                            if (txtImpressionNo.Text != "")
                                            {
                                                // ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(null, null);
                                            }
                                            else
                                            {
                                                //  Clear_Page_Control(true);
                                                //  cmbRXID.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBranchID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctor.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctor);
                                            varControlArrayList.Add(txtDoctor);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctor.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPatient.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtPatient);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtPatient.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["JobInquiry_EntryID"] = hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value;
                                            ViewState["JobInquiry_EntryReferenceID"] = hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value;


                                            if (txtImpressionNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobEntryRefJobNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfIsGroupCustomer);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null); // PRODUCT
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                            if (Convert.ToBoolean(hdfIsGroupCustomer.Value == "" ? false.ToString() : hdfIsGroupCustomer.Value) == false)
                                            {
                                                hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                                                txtReferenceCustomerCode.Text = txtCustomerCode.Text;
                                                txtReferenceCustomer.Text = txtCustomer.Text;
                                                txtReferenceCustomerCode.ReadOnly = true;
                                                imgbtnReferenceCustomer.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);

                                            }
                                            else
                                            {
                                                hdfReferenceCustomerID.Value = "";
                                                txtReferenceCustomerCode.Text = "";
                                                txtReferenceCustomer.Text = "";
                                                txtReferenceCustomerCode.ReadOnly = false;
                                                imgbtnReferenceCustomer.Enabled = true;
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtReferenceCustomerCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfReferenceCustomerID);
                                            varControlArrayList.Add(txtReferenceCustomerCode);
                                            varControlArrayList.Add(txtReferenceCustomer);
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtReferenceCustomerCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCommentDetailInfo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdCommentsDetail_ProductCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                    Session["grdCommentsDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == pconst_grdCommentsDetail_Product)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                    Session["grdCommentsDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == pconst_grdCommentsDetail_JobDesignCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    Session["grdCommentsDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == pconst_grdCommentsDetail_JobDesign)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    Session["grdCommentsDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdCommentsDetail_Row"] = null;
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCommentDetailInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                                            if (varSearchComponent[1].ToString() == pconst_grdCommentsDetail_JobDesignCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdCommentsDetail_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }

        protected void AnyLink_Click(object sender, EventArgs e)
        {
            if (txtImpressionNo.Text == "")
            {
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }
        protected void btnShowHide_click(object sender, EventArgs e)
        {
            if (txtImpressionNo.Text != "")
            {
                pnlDetailedInfo.Visible = !pnlDetailedInfo.Visible;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
        }
        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                Convert.ToInt32(hdfBranchID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.DataBind();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion


        protected void btnMultipleSearch_Click(object sender, EventArgs e)
        {
            string varInput = "";
            if (RadTextBox1.Text != "")
            {
                varInput = varInput + "," + RadTextBox1.Text.Trim().ToString();
            }
            if (RadTextBox2.Text != "")
            {
                varInput = varInput + "," + RadTextBox2.Text.Trim().ToString();
            }
            if (RadTextBox3.Text != "")
            {
                varInput = varInput + "," + RadTextBox3.Text.Trim().ToString();
            }
            if (RadTextBox4.Text != "")
            {
                varInput = varInput + "," + RadTextBox4.Text.Trim().ToString();
            }
            if (RadTextBox5.Text != "")
            {
                varInput = varInput + "," + RadTextBox5.Text.Trim().ToString();
            }
            if (RadTextBox6.Text != "")
            {
                varInput = varInput + "," + RadTextBox6.Text.Trim().ToString();
            }
            if (RadTextBox7.Text != "")
            {
                varInput = varInput + "," + RadTextBox7.Text.Trim().ToString();
            }
            if (RadTextBox8.Text != "")
            {
                varInput = varInput + "," + RadTextBox8.Text.Trim().ToString();
            }
            if (RadTextBox9.Text != "")
            {
                varInput = varInput + "," + RadTextBox9.Text.Trim().ToString();
            }
            if (RadTextBox10.Text != "")
            {
                varInput = varInput + "," + RadTextBox10.Text.Trim().ToString();
            }
            if (RadTextBox11.Text != "")
            {
                varInput = varInput + "," + RadTextBox11.Text.Trim().ToString();
            }
            if (RadTextBox12.Text != "")
            {
                varInput = varInput + "," + RadTextBox12.Text.Trim().ToString();
            }
            if (RadTextBox13.Text != "")
            {
                varInput = varInput + "," + RadTextBox13.Text.Trim().ToString();
            }
            if (RadTextBox14.Text != "")
            {
                varInput = varInput + "," + RadTextBox14.Text.Trim().ToString();
            }
            if (RadTextBox15.Text != "")
            {
                varInput = varInput + "," + RadTextBox15.Text.Trim().ToString();
            }
            if (RadTextBox16.Text != "")
            {
                varInput = varInput + "," + RadTextBox16.Text.Trim().ToString();
            }
            if (RadTextBox17.Text != "")
            {
                varInput = varInput + "," + RadTextBox17.Text.Trim().ToString();
            }
            if (RadTextBox18.Text != "")
            {
                varInput = varInput + "," + RadTextBox18.Text.Trim().ToString();
            }
            if (RadTextBox19.Text != "")
            {
                varInput = varInput + "," + RadTextBox19.Text.Trim().ToString();
            }
            if (RadTextBox20.Text != "")
            {
                varInput = varInput + "," + RadTextBox20.Text.Trim().ToString();
            }
            //if (RadTextBox21.Text != "")
            //{
            //    varInput = varInput + "," + RadTextBox21.Text.Trim().ToString();
            //}
            //if (RadTextBox22.Text != "")
            //{
            //    varInput = varInput + "," + RadTextBox22.Text.Trim().ToString();
            //}
            //if (RadTextBox23.Text != "")
            //{
            //    varInput = varInput + "," + RadTextBox23.Text.Trim().ToString();
            //}
            //if (RadTextBox24.Text != "")
            //{
            //    varInput = varInput + "," + RadTextBox24.Text.Trim().ToString();
            //}

            if (varInput != "")
            {
                SearchCasesinBulk(varInput.Substring(1), ",");
                // BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID.ToString(), false);
            }
            else
            {
                ajxmngr.Alert("Please Provide Input in atleast one input box");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, RadTextBox1);

            }
        }

        protected void btnBulkSearch_Click(object sender, EventArgs e)
        {

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    DataTable DT_BulkCase = new DataTable();
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                    string strNewPath = Server.MapPath("~/Import/" + strFileName);
                    DT_BulkCase = GetDataset(strFileType, strNewPath);
                    if (DT_BulkCase != null && DT_BulkCase.Rows.Count > 0)
                    {
                        string varInput = "";
                        for (int i = 0; i < DT_BulkCase.Rows.Count; i++)
                        {
                            varInput = varInput + "," + DT_BulkCase.Rows[i][0].ToString();
                        }

                        SearchCasesinBulk(varInput.Substring(1), ",");
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSearch.ID.ToString(), false);
                    }
                }
                else
                {
                    ajxmngr.Alert("Only Excel file allowed");
                }
            }
            else
            {
                ajxmngr.Alert("Please Select file to search cases");
            }
        }

        public DataTable GetDataset
            (string varFileType,
                string varFilePath
            )
        {
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;
            OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(varFileType, varFilePath));
            try
            {
                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);

                return My_Excel_DataTable;
            }
            catch (Exception ex)
            {
                My_Return_DataSet = null;
                throw ex;
            }
        }

        protected void SearchCasesinBulk(string varInputData, string varSeparator)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SearchResult = objWS_ProductionPlanning.PP_TJobInquiry_Search_XML(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry,
                    objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    objLogin_Information.LoginUserID, 0,
                    objLogin_Information.LoginReferenceID, txtJobEntryRefJobNo.Text.Trim(), txtPatient.Text,
                    (hdfCustomerID.Value == "" ? 0 : Convert.ToInt32(hdfCustomerID.Value)),
                    (hdfReferenceCustomerID.Value == "" ? 0 : Convert.ToInt32(hdfReferenceCustomerID.Value)),
                    (hdfBranchID.Value == "" ? 0 : Convert.ToInt32(hdfBranchID.Value)),
                    Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value),
                     varInputData, varSeparator,
                    out Sql_MyDataSet, out SQL_MyDataAdapter);
                ViewState["Search_From_TextChange"] = false;

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_TJobInquiry_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobInquiry_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                }
                else
                {
                    // btnShowHide.Visible = false;
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString() + " Error on SEARCH: " + ex.Message + ":" + ex.InnerException);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


    }
}
