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
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
using System.Collections;
using BL_Common;
using System.IO;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Ionic.Zip;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer_Documents : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grd_OrganizationUnit = "OrganizationUnit";
        const string pconst_grd_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grd_OrganizationUnit1 = "OrganizationUnit1";
        const string pconst_grd_OrganizationUnitCode = "OrganizationUnitCode";

        const string pconst_grd_Company = "Company";
        const string pconst_grd_CompanyID = "CompanyID";
        const string pconst_grd_Company1 = "Company1";
        const string pconst_grd_CompanyCode = "CompanyCode";

        const string pconst_grd_ModuleID = "ModuleID";
        const string pconst_grd_Createdby = "Createdby";
        const string pconst_grd_CreationDate = "CreationDate";


        const int pconst_grd_grdOrganizationMapping_ColIndex_Select = 0;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitCode = 1;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit = 2;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1 = 3;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitID = 4;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CompanyCode = 5;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Company = 6;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Company1 = 7;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CompanyID = 8;
        const int pconst_grd_grdOrganizationMapping_ColIndex_ModuleId = 9;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Transactions = 10;
        const int pconst_grd_grdOrganizationMapping_ColIndex_SMSEnabled = 11;
        const int pconst_grd_grdOrganizationMapping_ColIndex_EmailEnabled = 12;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Createdby = 13;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CreationDate = 14;

        string FromPageName = "";


        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;



        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Set_Operation_Button();

            }
            catch (Exception ex)
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Common_CommunicationRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Common_CommunicationRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                // BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_MCustomer_DataSet"] as DataSet) == null ? null : (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //rqfvCode.ErrorMessage = "Please Provide Code";

            }
            catch (Exception ex)
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
            //}
            //if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier)
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
            //}
        }

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(short varSoftwareSubComponentID, int varModuleID, byte varLoginLanguageID, int varLoginCompanyID, int varLoginOrganisationUnitID)
        {
            //try
            //{
            //    if (Search_Detail_Information(varSoftwareSubComponentID, varModuleID, varLoginLanguageID, varLoginCompanyID, varLoginOrganisationUnitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        grdOrganizationMapping.VirtualItemCount = (Session["Common_CommunicationRule"] as DataSet).Tables[0].Rows.Count;
            //        grdOrganizationMapping.DataSource = (DataSet)Session["Common_CommunicationRule"];
            //        grdOrganizationMapping.DataBind();

            //        ViewState["OrganizationMapping_Edit_Row"] = true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            //    throw ex;
            //}
        }

        #endregion

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                ViewState["OrganizationMapping_Edit_Row"] = false;//To stop object null reference exception

                try
                {
                    ViewState["FolderID"] = 0;
                   
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    txtCode.Text = Request.QueryString["Code"].ToString();
                    txtDescription.Text = Request.QueryString["Description"].ToString();
                    //string isFromItem =Request.QueryString["ISFromItem"].ToString();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Common_CommunicationRule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;
                    //btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Set_Validator_Error_Message();
                   
                    // Condition For ItemDocments upload All Types Files by Rupesh
                    if (Request.QueryString["PageNameForUploadFiles"]==null)
                    {
                        CommonFileUploadItemDocments.Visible = false;
                        CommonFileUpload.Visible = true;

                    }
                    else
                    {
                        FromPageName = Request.QueryString["PageNameForUploadFiles"];
                        if (FromPageName.ToUpper() == ("pg_mm_MItem").ToUpper())
                        {
                            CommonFileUploadItemDocments.Visible = true;
                            CommonFileUpload.Visible = false;
                        }
                        else
                        {
                            CommonFileUploadItemDocments.Visible = false;
                            CommonFileUpload.Visible = true;
                        }
                    }
                  
                   

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    //Start...Srinivas
                    if (Request.QueryString["PageNameForUploadFiles"] != null && Request.QueryString["PageID"] != null)
                    {
                        Session["PageNameForUploadFiles"] = Request.QueryString["PageNameForUploadFiles"].ToString();
                        Session["PageID"] = Request.QueryString["PageID"].ToString();
                    }
                    else
                    {
                        Session["PageNameForUploadFiles"] = "";
                        Session["PageID"] = "";
                    }

                    if (((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper()) //V!VeK
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                        ))
                    {
                        if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "JOB DELIVERY DOCUMENTS";
                        }
                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "Customer Invoice Client Service Documents";
                        }
                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "Employee Advance Documents";
                        }
                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "Loan Setup New Documents";
                        }
                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_tTDS) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "TDS Documents";
                        }
                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) == Convert.ToInt16(Request.QueryString["SSCID"]))))//V!VeK
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "EMPLOYEE DOCUMENTS";
                        }

                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "GOODS RECEIPT DOCUMENTS";
                        }

                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "SUNDRY PAYMENT DOCUMENTS";
                        }
                        else if (((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) == Convert.ToInt16(Request.QueryString["SSCID"]))))
                        {
                            ViewState["SSCID"] = Request.QueryString["SSCID"];
                            ViewState["ID"] = Request.QueryString["ModuleID"];
                            lblScreenInformation.Text = "ITEM DOCUMENTS";
                        }
                    }
                    //End...Srinivas





                    if (((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                    || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())//V!VeK
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                       || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                       
                   )
                )
                    {
                        ViewState["FolderID"] = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments :
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.CustomerInvoice_ClientService_Documents :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.EmployeeAdvanceDocuments :
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.LoanSetupNew :
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_tTDS) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.TDS :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) == Convert.ToInt16(Request.QueryString["SSCID"]) ?//V!VeK
                                            (int)BL_Common.Common.Enum_FolderID.Employee_Documents :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.GoodsReceipt :
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.ItemDocuments :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.SundryPayment : 0;
                    }
                    else
                    {
                        ViewState["FolderID"] = (int)BL_Common.Common.Enum_FolderID.CustomerDocuments;
                    }

                    if (Request.QueryString["SSCID"] != null && Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["SSCID"] = Request.QueryString["SSCID"];
                        ViewState["ID"] = Request.QueryString["ModuleID"];
                        // hdfSupplierID.Value = Request.QueryString["ModuleID"].ToString();
                        // hdfSSCID.Value = Request.QueryString["SSCID"].ToString();
                        Set_Control_Value_From_DataSet();
                    }
                    Set_Grid_Value_From_DataSet(true);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton, "") + "};";
                    //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
                    lnkbtnViewErrorDetails.Visible = false;//srinivas                    
                }
                catch
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "")
            {
                ajxmngr.Alert("Please provide customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return;

            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Document_FilesDTO documentFilesDTO = new Document_FilesDTO();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];

            //Start...Srinivas- added if condition
            DataSet serverFolderPath;
            if (((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                    || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())//V!VeK
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                       || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                   )
                )
            {
                serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath(
                                   Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments :
                                   Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.CustomerInvoice_ClientService_Documents :
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.EmployeeAdvanceDocuments :
                                   Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.LoanSetupNew :
                                   Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_tTDS) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.TDS :
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) == Convert.ToInt16(Request.QueryString["SSCID"]) ?//V!VeK
                                   (int)BL_Common.Common.Enum_FolderID.Employee_Documents :
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.GoodsReceipt :
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.ItemDocuments:
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                   (int)BL_Common.Common.Enum_FolderID.SundryPayment : 0
                                   );

            }
            else
            {
                serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDocuments);
            }
           

            //End...Srinivas
            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            string CurrentMonth = DateTime.Now.ToString("MMMM");
            string CurrentYear = DateTime.Now.ToString("yyyy");
            folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";

            int DocumentslocationID = Convert.ToInt32(serverFolderPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : serverFolderPath.Tables[0].Rows[0]["Documents_location"]);
            string ContainerName = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["ContainerName"]);
            string AzureFolderPath = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["FolderPath"]);
            AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth);
            string StorageConnectionString = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["StorageConnectionString"]);


            foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
            {
                if (Convert.ToBoolean(row["delete"]) == false && Convert.ToInt32(row["DocumentID"]) == 0)
                {
                    string FileType = Convert.ToString(row["FileType"]).ToUpper();
                    string FileName = Convert.ToString(row["FileName"]).ToUpper();
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        if (!System.IO.Directory.Exists(folderPath))
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }

                        byte[] imageBytes = (byte[])row["FileContent"];
                        if (imageBytes != null)
                        {
                            System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                            using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                            {
                                if (FileType.ToUpper() == "GIF" ||
                                    FileType.ToUpper() == "PNG" ||
                                    FileType.ToUpper() == "JPG" ||
                                    FileType.ToUpper() == "JPEG")
                                {
                                    if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                    if (FileType.ToUpper().Equals("PNG"))
                                        format = System.Drawing.Imaging.ImageFormat.Png;
                                    if (FileType.ToUpper().Equals("GIF"))
                                        format = System.Drawing.Imaging.ImageFormat.Gif;

                                    System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                    if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                        img.Save(folderPath + FileName + "." + FileType, format);
                                }
                                else
                                {
                                    if (FileType.ToUpper().Equals("PDF"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                        {
                                            byte[] wordContent = imageBytes;

                                            var tmpFile = folderPath + FileName + "." + FileType;
                                            var tmpFileStream = File.OpenWrite(tmpFile);
                                            tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                            tmpFileStream.Close();
                                        }
                                    }
                                    if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("EML"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("RAR") || FileType.ToUpper().Equals("RAR"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("ZIP") || FileType.ToUpper().Equals("ZIP"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                }
                            }

                        }
                    }
                    else
                    {
                        try
                        {
                            #region Cloud storage code...
                            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                            CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                            CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                            //container.CreateIfNotExists();

                            string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew/" + FileName + "." + FileType);
                            string key = Path.GetFileName(fullpath);
                            new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);

                            //Delte temp file 
                            if (File.Exists(fullpath))
                                File.Delete(fullpath);

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            lblMessage.Text = ex.Message;
                        }
                    }
                }

                documentFilesDTO.DocumentID = Convert.ToInt32(row["DocumentID"]);
                documentFilesDTO.VersionNumber = 1;
                if (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper()
                    || Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper()
                     || Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                {
                    documentFilesDTO.RelatedVersionID = Convert.ToInt32(ViewState["ID"]);
                }
                else
                {
                    documentFilesDTO.RelatedVersionID = 1;
                }


                documentFilesDTO.RelatedVersionNumber = 1;
                //Start...Srinivas-Below line commented and added new line
                //documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerDocuments;
                if (((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                         || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                         || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                         || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())//V!VeK
                          || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                           || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                            || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                       ))
                {
                    documentFilesDTO.FolderId = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery) == Convert.ToInt16(ViewState["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments :
                                              Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                             (int)BL_Common.Common.Enum_FolderID.CustomerInvoice_ClientService_Documents :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                             (int)BL_Common.Common.Enum_FolderID.EmployeeAdvanceDocuments :
                                              Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                             (int)BL_Common.Common.Enum_FolderID.LoanSetupNew :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_tTDS) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                             (int)BL_Common.Common.Enum_FolderID.TDS :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) == Convert.ToInt16(Request.QueryString["SSCID"]) ?//V!VeK
                                            (int)BL_Common.Common.Enum_FolderID.Employee_Documents :
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt16(Request.QueryString["SSCID"]) ?//V!VeK
                                            (int)BL_Common.Common.Enum_FolderID.GoodsReceipt :
                                             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) == Convert.ToInt16(Request.QueryString["SSCID"]) ?//V!VeK
                                            (int)BL_Common.Common.Enum_FolderID.ItemDocuments :
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) == Convert.ToInt16(Request.QueryString["SSCID"]) ?
                                            (int)BL_Common.Common.Enum_FolderID.SundryPayment : 0;
                }
                else
                {
                    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerDocuments;
                }
                //End...Srinivas

                documentFilesDTO.StatusID = 1;
                documentFilesDTO.Description = null;
                documentFilesDTO.FileName = row["FileName"].ToString();
                documentFilesDTO.VirtualFilePath = null;
                documentFilesDTO.PhysicalFilePath = folderPath;
                documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                documentFilesDTO.LastUpdatedOn = DateTime.Now;
                documentFilesDTO.IsDeleted = Convert.ToBoolean(row["Delete"]);
                documentFilesDTO.PublishOn = DateTime.Now;
                documentFilesDTO.ExpirationOn = DateTime.Now;
                documentFilesDTO.FileSize = row["FileSize"].ToString().ToUpper();
                documentFilesDTO.FileType = row["FileType"].ToString().ToUpper();
                documentFilesDTO.UploadedFileName = row["FileName"].ToString();
                documentFilesDTO.TransactionNumber = txtCode.Text;
                Guid emailAttachmentID = Guid.Empty;
                documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);
                //Start...Srinivas
                if (documentFilesDTO.IsDeleted == true &&
                   ((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                    || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                    || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                    || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())//V!VeK
                     || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                      || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                       || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                   )
                   )
                {
                    if (System.IO.File.Exists(folderPath + Convert.ToString(row["FileName"]).ToUpper() + "." + Convert.ToString(row["FileType"]).ToUpper()))
                        File.Delete(folderPath + Convert.ToString(row["FileName"]).ToUpper() + "." + Convert.ToString(row["FileType"]).ToUpper());
                }
                //End...Srinivas
            }

            Set_Grid_Value_From_DataSet(true);
            ajxmngr.Alert("Documents saved successfully.");

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"));
            FileInfo[] args = dinfo.GetFiles();

            for (int j = 0; j < args.Length; j++)
            {
                args[j].Delete();
            }

            lnkbtnViewErrorDetails.Visible = false;//Srinivas
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                // BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                //if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                //{
                //    hdfSoftwareSubComponentID.Value = "";
                //    return;
                //}
                //hdfSoftwareSubComponentID.Value = "";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (Session["Common_CommunicationRule"] != null)
                {
                    for (int i = 0; i < (Session["Common_CommunicationRule"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        (Session["Common_CommunicationRule"] as DataSet).Tables[0].Rows[i][pconst_grd_Select] = false;
                    }
                }
                // int varError_Number = objWS_ProductionPlanning.Common_CommunicationRule_Insert(Convert.ToInt16(hdfSSCID.Value), Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginLanguageID, (DataSet)Session["Common_CommunicationRule"]);

                //if (varError_Number == 0)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                //    Set_Control_Value_From_DataSet();
                //}
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varSoftwareSubComponentID, int varModuleID, byte varLoginLanguageID, int varLoginCompanyID, int varLoginOrganisationUnitID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //*** Screen wise changes for parameter
                // SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Common_CommunicationRule_Search(varSoftwareSubComponentID, varModuleID, varLoginLanguageID, varLoginCompanyID, varLoginOrganisationUnitID);
                Session["Common_CommunicationRule"] = SQL_MyDataSet_Detail_Information;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    ViewState["Search_From_TextChange"] = false;
                }


                //Search_Component                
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

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Common_CommunicationRule"];
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //for (int i = 0; i < grdOrganizationMapping.Items.Count; i++)
                //{
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSMSEnabled"] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSMSEnabled") as CheckBox).Checked;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsEmailEnabled"] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkEmailEnabled") as CheckBox).Checked;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSMSNotificationEnabled"] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSMSNotificationEnabled") as CheckBox).Checked;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactSource"] = (grdOrganizationMapping.Items[i]["ContactSource"].Controls[0] as RadComboBox).SelectedValue;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailSource"] = (grdOrganizationMapping.Items[i]["EmailSource"].Controls[0] as RadComboBox).SelectedValue;
                //    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RespondInTime"] = Convert.ToDateTime((grdOrganizationMapping.Items[i]["RespondInTime"].FindControl("dtpTimeIn") as RadTimePicker).SelectedDate);
                //    if ((grdOrganizationMapping.Items[i]["RespondInTime"].Controls[0] as RadTimePicker).SelectedDate != null)
                //    {
                //        DateTime varRespondInDateTime;
                //        TimeSpan varTime = new TimeSpan();
                //        varTime = (grdOrganizationMapping.Items[i]["RespondInTime"].Controls[0] as RadTimePicker).SelectedDate.Value.TimeOfDay;
                //        varRespondInDateTime = objLogin_Information.NullDate;
                //        varRespondInDateTime = varRespondInDateTime.AddMinutes(varTime.TotalMinutes);

                //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RespondInTime"] = Convert.ToDateTime(varRespondInDateTime);
                //    }
                //    else
                //    {
                //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RespondInTime"] = Convert.ToDateTime((grdOrganizationMapping.Items[i]["RespondInTime"].Controls[0] as RadTimePicker).SelectedDate);
                //    }
                //}

                Session["Common_CommunicationRule"] = SQL_MyDataSet_Detail_Information;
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Common_CommunicationRule"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //grdOrganizationMapping.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void dsCommonCommunication_Init(object sender, EventArgs e)
        {
            // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCommonCommunication, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_CommonCommunication);
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //SQL_MyDataSet_Detail_Information = Session["Common_CommunicationRule"] as DataSet;
        }

        protected void grdOrganizationMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }



        //protected void btnrdwinClose_Click(object sender, EventArgs e)
        //{
        //    ArrayList varControlArrayList = new ArrayList();


        //switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
        //{
        //    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
        //        {
        //            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));

        //        }
        //        break;
        //    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
        //        {
        //            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule);

        //            return;
        //        }
        //    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
        //        {
        //            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
        //            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
        //            {
        //                switch (Convert.ToInt16(varSearchComponent[1]))
        //                {
        //                    #region cases

        //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
        //                        {
        //                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
        //                            {
        //                                varControlArrayList.Add(hdfSupplierID);
        //                                varControlArrayList.Add(txtCode);
        //                                varControlArrayList.Add(txtDescription);

        //                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
        //                                ViewState["Search_From_TextChange"] = true;
        //                            }
        //                            break;
        //                        }

        //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
        //                        {
        //                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
        //                            {
        //                                varControlArrayList.Add(hdfSupplierID);
        //                                varControlArrayList.Add(txtCode);
        //                                varControlArrayList.Add(txtDescription);

        //                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                ViewState["Search_From_TextChange"] = true;
        //                            }
        //                            break;
        //                        }
        //                    #endregion
        //                }
        //            }
        //            ViewState["ID"] = hdfSupplierID.Value;
        //            if (ViewState["ID"] != null && hdfSupplierID.Value != "")
        //            {
        //                Set_Control_Value_From_DataSet();
        //            }
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

        //            Session[BL_Common.Common.Const_Search_Component_Session] = null;
        //            hdfSoftwareSubComponentID.Value = "";
        //        }
        //        break;
        //}

        //}

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ID"] = My_DataRow["ID"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            ViewState["ImageButtonClicked"] = false;
            ViewState["ID"] = 0;
            Set_Grid_Value_From_DataSet(true);

        }

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void ajxmngr1_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {

        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

        }


        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            string varResult = "";
            // Condition For ItemDocments upload All Types Files by Rupesh
            if (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
            {
                 varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRxItemDocments, Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"), Convert.ToString(Session["PageID"]), Convert.ToString(Session["PageNameForUploadFiles"]), 0, "");
            }
            else
            {
                 varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"), Convert.ToString(Session["PageID"]), Convert.ToString(Session["PageNameForUploadFiles"]), 0, "");
            }
           

            if (varResult == "")
            {
                if ((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                  || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                  || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                  || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                   || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                  || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())
                  || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                   || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                    || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                  )
                {
                    SetImageAvailableNew1();
                }
                //End...Srinivas
                else
                {
                    SetImageAvailableNew();
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                ajxmngr.Alert(varResult);
            }


        }


        //protected void LinkButton_Click(object sender, EventArgs e)
        //{
        //    //Start...Srinivas -if condition added
        //    if ((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
        //        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
        //        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
        //        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
        //         || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
        //        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())
        //        || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
        //         || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
        //        )
        //    {
        //        SetImageAvailableNew1();
        //    }
        //    //End...Srinivas
        //    else
        //    {
        //        SetImageAvailableNew();
        //    }

        //}
        //Start...Srinivas
        DataTable dtErrorDetails = null;
        private void SetImageAvailableNew1()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"));

            string partialName = Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_";
            FileInfo[] args = dinfo.GetFiles("*" + partialName + "*.*");

            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }

            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(Convert.ToInt32(ViewState["FolderID"]));
            int DocumentslocationID = 0;
            if (dsServerPath != null)
            {
                DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
            }

            string[] arrDuplicateFiles = null;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                dtErrorDetails = new DataTable();
                dtErrorDetails.Columns.Add("FileName");
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    //DataRow[] drPhysicalfile = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Select("CompleteFilePath <> ''");
                    //string[] varPhysicalFileExistsPath = drPhysicalfile.Select(k => Path.GetFileName(k["CompleteFilePath"].ToString())).ToArray();
                    string[] varPhysicalFileExistsPath = SQL_MyDataSet_Detail_Information.Tables[0].Rows.OfType<DataRow>().Select(k => k["FileName"].ToString() + "." + k["FileType"].ToString()).ToArray();
                    string[] varUploadedFilesPath = args.Select(f => f.Name.Replace(Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_", Request.QueryString["Code"].ToString() + "_")).ToArray();
                    string[] varAllFiles = new string[varPhysicalFileExistsPath.Length + varUploadedFilesPath.Length];

                    Array.Copy(varPhysicalFileExistsPath, varAllFiles, varPhysicalFileExistsPath.Length);
                    Array.Copy(varUploadedFilesPath, 0, varAllFiles, varPhysicalFileExistsPath.Length, varUploadedFilesPath.Length);


                    var duplicateFiles = varAllFiles.GroupBy(x => x)
                                .Where(g => g.Count() > 1)
                                .Select(y => y.Key)
                                .ToList();

                    arrDuplicateFiles = new string[duplicateFiles.Count];
                    int varCount = 0;
                    foreach (var file in duplicateFiles)
                    {
                        DataRow dr = dtErrorDetails.NewRow();
                        dr[0] = Convert.ToString(file);
                        dtErrorDetails.Rows.Add(dr);
                        arrDuplicateFiles[varCount] = Convert.ToString(file);
                        varCount += 1;
                    }
                }

                string varFileName, varFileType;
                string varFileNameWithoutExtension;
                long varFileLength;
                for (int j = 0; j < args.Length; j++)
                {

                    varFileName = args[j].Name.ToUpper();
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.')).Replace(Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_", Request.QueryString["Code"].ToString() + "_");

                    if (arrDuplicateFiles == null || !arrDuplicateFiles.Contains(varFileName.Replace(Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_", Request.QueryString["Code"].ToString() + "_")))
                    {
                        varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1).ToUpper();

                        byte[] varImageArray = new byte[varFileLength];
                        byte[] varImageArray1 = new byte[0];
                        DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew");
                            BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                            int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                            dr_NewRow["FileContent"] = varImageArray;
                            binReader.Close();
                        }
                        else
                        {
                            dr_NewRow["FileContent"] = varImageArray1;
                        }
                        dr_NewRow["FileName"] = varFileNameWithoutExtension.ToUpper();
                        dr_NewRow["FileType"] = varFileType.ToUpper();
                        dr_NewRow["FileSize"] = varFileLength;

                        //if (varFileType != "pdf")
                        //{
                        //    dr_NewRow["FileContent"] = varImageArray;
                        //}
                        //else
                        //{
                        //    string varFilePath1 = Context.Server.MapPath(Context.Request.ApplicationPath + "/Image/pdf_icon1.jpg");
                        //    byte[] byteImage = GetBytesFromImage(varFilePath1);
                        //    dr_NewRow["FileContent"] = byteImage;
                        // //   dr_NewRow["FileContent_New"] = varImageArray;
                        //}

                        dr_NewRow["Edit"] = false;
                        dr_NewRow["Delete"] = false;
                        dr_NewRow["DocumentID"] = 0;

                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                    }
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        args[j].Delete();
                    }
                }

            }

            ViewState["SetReadOnlyColumn_Attachment"] = true;
            ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataBind();

            if (dtErrorDetails.Rows.Count > 0)
            {
                ViewState["UploadErrorDetails"] = dtErrorDetails;
                lnkbtnViewErrorDetails.Visible = true;
            }
        }
        //End...Srinivas
        private void SetImageAvailableNew()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"));
            FileInfo[] args = dinfo.GetFiles();

            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }

            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(Convert.ToInt32(ViewState["FolderID"]));

            if (dsServerPath != null)
            {
                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                //DataRow[] dr;
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    string varFileName, varFileType;
                    string varFileNameWithoutExtension;
                    long varFileLength;
                    for (int j = 0; j < args.Length; j++)
                    {
                        varFileName = args[j].Name.ToUpper();
                        varFileLength = args[j].Length;
                        varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                        varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1).ToUpper();
                        byte[] varImageArray = new byte[varFileLength];
                        byte[] varImageArray1 = new byte[0];

                        DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();

                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew");
                            BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                            int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                            dr_NewRow["FileContent"] = varImageArray;
                            binReader.Close();
                        }
                        else
                        {
                            dr_NewRow["FileContent"] = System.DBNull.Value;
                        }

                        dr_NewRow["FileName"] = varFileNameWithoutExtension.ToUpper();
                        dr_NewRow["FileType"] = varFileType.ToUpper();
                        dr_NewRow["FileSize"] = varFileLength;

                        //if (varFileType != "pdf")
                        //{
                        //    dr_NewRow["FileContent"] = varImageArray;
                        //}
                        //else
                        //{
                        //    string varFilePath1 = Context.Server.MapPath(Context.Request.ApplicationPath + "/Image/pdf_icon1.jpg");
                        //    byte[] byteImage = GetBytesFromImage(varFilePath1);
                        //    dr_NewRow["FileContent"] = byteImage;
                        // //   dr_NewRow["FileContent_New"] = varImageArray;
                        //}

                        dr_NewRow["Edit"] = false;
                        dr_NewRow["Delete"] = false;
                        dr_NewRow["DocumentID"] = 0;
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                    }

                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        for (int j = 0; j < args.Length; j++)
                        {
                            args[j].Delete();
                        }
                    }
                }
            }

            ViewState["SetReadOnlyColumn_Attachment"] = true;
            ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataBind();
        }



        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                ViewState["SetReadOnlyColumn_Attachment"] = true;
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAttachments.DataSource = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet);
                    grdAttachments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        #endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                // objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttachments);

                //Start...Srinivas Added if-else condition and below line commented
                //SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.CustomerDocuments);

                if (((Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MJobDelivery").ToUpper())
                           || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper())
                           || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper())
                           || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper())
                            || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_hr_Ttds").ToUpper())
                            || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pp_MEmployee").ToUpper())
                            || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper())
                             || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper())
                              || (Convert.ToString(Session["PageNameForUploadFiles"]).ToUpper() == ("pg_mm_MItem").ToUpper())
                         )
                    )
                {
                    if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments);
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.CustomerInvoice_ClientService_Documents);
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.EmployeeAdvanceDocuments, Convert.ToInt32(ViewState["ID"]));
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.LoanSetupNew, Convert.ToInt32(ViewState["ID"]));
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_tTDS) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.TDS, Convert.ToInt32(ViewState["ID"]));
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) == Convert.ToInt16(ViewState["SSCID"]))//V!VeK
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.Employee_Documents);
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.GoodsReceipt);
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.ItemDocuments);
                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) == Convert.ToInt16(ViewState["SSCID"]))
                    {
                        SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.SundryPayment);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, (int)BL_Common.Common.Enum_FolderID.CustomerDocuments);
                }
                //End...Srinivas
                ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {
                        string path = Convert.ToString(drow["CompleteFilePath"]);
                        byte[] byteImage = new BL_Common.AzureStorage().GetBytesFromFilePath(path);
                        drow["FileContent"] = byteImage;
                    }
                    ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileType = "", strLength, strName;

            if (ViewState["PP_CustomerDocuments_DataSet"] != null)
            {
                byte[] varImage = null;
                varImage = ((ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent"] as byte[]);
                string varFilePath = ((ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["CompleteFilePath"].ToString());
                varFileType = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString().ToUpper();
                strLength = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
                strName = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString().ToUpper();

                //    string varImageFile = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString();
                if (varFileType.ToUpper() == "GIF" ||
                    varFileType.ToUpper() == "PNG" ||
                    varFileType.ToUpper() == "JPG" ||
                    varFileType.ToUpper() == "JPEG")
                {
                    if (varImage != null)
                    {
                        Session["QueryImage"] = varImage;
                        Page page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFiles();", true);
                    }
                    else
                    {
                        ajxmngr.Alert("Preview Not Available");
                    }
                }
                else
                {
                    if (varImage != null)
                    {
                        string filepath = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["PhysicalFilePath"].ToString();
                        string filename = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString() + "." + (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                        string ImageFile = filepath + filename;


                        varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                        viewPage(ImageFile, varFileType, filename);
                    }
                    else
                    {
                        ajxmngr.Alert("File cannot be viewed at this stage, please save row first");
                    }
                }
            }
        }

        void viewPage(string FilePath, string filetype, string filename)
        {
            string AzurePath = "";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
            }

            if (!FilePath.Contains(AzurePath))
            {
                FileInfo myfile = new FileInfo(FilePath);
                if (myfile.Exists)
                {
                    Response.ClearContent();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
                    // Add the file size into the response header
                    Response.AddHeader("Content-Length", myfile.Length.ToString());
                    // Set the ContentType
                    Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
                    // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                    Response.TransmitFile(myfile.FullName);
                }
            }
            else if (new BL_Common.AzureStorage().downloadFile_New(FilePath))
            {
                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                    string file = System.IO.Path.GetFileName(FilePath);
                    string downloadImagepath = @"C:\MyImages";
                    string finalFileName = string.Empty;
                    finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                    zip.AddFile(finalFileName, "Files").FileName = filename;

                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                    zip.Save(Response.OutputStream);


                    DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                    FileInfo[] args = dinfo.GetFiles();

                    for (int j = 0; j < args.Length; j++)
                    {
                        args[j].Delete();
                    }
                    Response.End();
                }
            }
            else
            {
                ajxmngr.Alert("File not available to download.");
            }
        }


        private string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xls":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }


        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        protected void grdAttachments_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdAttachments.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAttachments.EditItems.Count != 0 || grdAttachments.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                    if (e.Item.OwnerGridID == grdAttachments.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdAttachments_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttachments, (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);

                    if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "PNG" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "JPG"
                        || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "JPEG")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = false;

                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = false;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "PDF")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/pdf_icon3.jpg";

                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "XLS" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "XLSX")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/Excel_icon_2.png";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "TXT")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/txtfile_icon_1.jpg";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "DOC" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "DOCX")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/DocFile_icon1.png";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "EML")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/mail_tick.png";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                }

                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdAttachments_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttachments.DataSource = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet);
            }
        }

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
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            // int varMoveToRecordCounter;
            try
            {
                //  varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                //if (((varMoveToRecordCounter + 1) <= (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                //{
                //    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                //    Set_Control_Value_From_DataSet();
                //    Set_Navigate_Button();

                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                //}
                ////$$$ If provided record count information is not valid.
                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void btnSaveandMail_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

        }

        //protected void btnClear_Click(object sender, EventArgs e)
        //{

        //}

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                            {

                                varControlArrayList.Add(hdfCustomerID);
                                varControlArrayList.Add(txtCode);
                                varControlArrayList.Add(txtDescription);
                                varControlArrayList.Add(null);
                                varControlArrayList.Add(null);

                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                if (txtCode.Text != "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }
        //Start...Srinivas
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        //End...Srinivas

    }
}

