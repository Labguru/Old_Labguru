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


namespace DentaSoft.LinkForms
{
    public partial class pg_pp_MCustomer_AllowWeight_AWMapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;

        const string pconst_grd_Edit = "Edit";
        const string pconst_grd_Delete = "Delete";
        const string pconst_grd_ProductID = "ProductID";
        const string pconst_grd_AlloyMappingID = "AlloyMappingID";
        const string pconst_grd_ProductCode = "ProductCode";        
        const string pconst_grd_Decription = "Description";
        const string pconst_grd_IgnoreWeight = "IgnoreWeight";
        const string pconst_grd_Weight = "Weight";
        const string pconst_grd_CreatedBy = "CreatedBy";
        const string pconst_grd_CreationDate = "CreationDate";
        const string pconst_grd_ModifiedBy = "ModifiedBy";
        const string pconst_grd_ModificationDate = "ModificationDate";


        const int pconst_grd_grdAWMapping_ColIndex_Edit = 0;
        const int pconst_grd_grdAWMapping_ColIndex_Delete = 1;
        const int pconst_grd_grdAWMapping_ColIndex_ProductID = 2;
        const int pconst_grd_grdAWMapping_ColIndex_AlloyMappingID = 3;
        const int pconst_grd_grdAWMapping_ColIndex_ProductCode = 4;
        const int pconst_grd_grdAWMapping_ColIndex_Decription = 5;
        const int pconst_grd_grdAWMapping_ColIndex_IgnoreWeight = 6;
        const int pconst_grd_grdAWMapping_ColIndex_Weight = 7;
        const int pconst_grd_grdAWMapping_ColIndex_CreatedBy = 8;
        const int pconst_grd_grdAWMapping_ColIndex_CreationDate = 9;
        const int pconst_grd_grdAWMapping_ColIndex_ModifiedBy = 10;
        const int pconst_grd_grdAWMapping_ColIndex_ModificationDate = 11;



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
                //*** Screen wise changes
                //Grid New Code

                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value));
                //Grid New Code
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0], pconst_grd_Edit) == true)
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();
                //for delete button satatus
                if ((ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataRow[] dr = (ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0].Select("Edit=true");
                    if (dr.Length != 0)
                    {
                        //btnDelete.Enabled = true;
                    }
                    else
                    {
                        //btnDelete.Enabled = false;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_AllowWeight_AWMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_AllowWeight_AWMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvCode.ErrorMessage = (ViewState["PP_MCustomer_AllowWeight_AWMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDescription.ErrorMessage = (ViewState["PP_MCustomer_AllowWeight_AWMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    rqfvCode.Enabled = false;
                //}
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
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

        private void Set_Grid_Value_From_DataSet(int varCustomerID)
        {
            try
            {
                if (Search_Detail_Information(varCustomerID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAWMapping.VirtualItemCount = (ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0].Rows.Count;
                    grdAWMapping.DataSource = (DataSet)ViewState["PP_MCustomer_AllowWeight_AWMapping"];
                    grdAWMapping.DataBind();

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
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

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_AllowWeight_AWMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_AllowWeight_AWMapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Edit_Delete_Column"] = true;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_AllowWeight_AWMapping, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Set_Validator_Error_Message();

                    ViewState["OrganizationMapping_Edit_Row"] = true;

                    hdfSupplierID.Value = Request.QueryString["ModuleID"].ToString();

                    Set_Control_Value_From_DataSet();


                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //Set_Operation_Button();

                    //if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    //{
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_OrganizationUnit1].Visible = false;
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_Company1].Visible = false;
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_OrganizationUnitCode].Visible = false;
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_CompanyCode].Visible = false;

                    //}
                    //else
                    //{
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_OrganizationUnit1].Visible = true;
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_Company1].Visible = true;
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_OrganizationUnitCode].Visible = true;
                    //    //grdAWMapping.Columns[pconst_grd_grdAWMapping_ColIndex_CompanyCode].Visible = true;
                    //}


                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_MCustomer_AllowWeight_AWMapping"] != null))
                //{
                     BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    string varSalesOrganizationIDCode = "";
                    int varError_Number = 0;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
 
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        //string varSalesOrganizationIDCode = "";
                        //int varError_Number = 0;
                        try
                        {


                            varError_Number = objWS_ProductionPlanning.PP_MCustomer_AllowWeight_AWMapping_Insert(Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginLanguageID, (DataSet)ViewState["PP_MCustomer_AllowWeight_AWMapping"]);

                            if (varError_Number == 0)
                            {
                                Search_Detail_Information(Convert.ToInt32(hdfSupplierID.Value));
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " " + varSalesOrganizationIDCode;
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
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                ////}
                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //}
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                for (int i = 0; i < (ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    //(ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0].Rows[i][pconst_grd_Select] = false;
                }
                int varError_Number = objWS_ProductionPlanning.PP_MCustomer_AllowWeight_AWMapping_Insert(Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginLanguageID, (DataSet)ViewState["PP_MCustomer_AllowWeight_AWMapping"]);

                if (varError_Number == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                    Set_Control_Value_From_DataSet();
                }
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_AllowWeight_AWMapping_Search(varCustomerID, 0);
                ViewState["PP_MCustomer_AllowWeight_AWMapping"] = SQL_MyDataSet_Detail_Information;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    ViewState["Search_From_TextChange"] = false;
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

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                SQL_MyDataSet_Detail_Information = (ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet);
                for (int i = 0; i < grdAWMapping.Items.Count; i++)
                {
                    // no need for this calculation
                    //decimal varAlloyRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight]));

                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Select] = (grdJobDispatch.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_CourierID] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdJobDispatch.Items[i][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_CourierCode] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_CourierCode].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Courier] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_Courier].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_OutgoingCourierAWBNo] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_OutgoingCourierAWBNo].Controls[0] as TextBox).Text;

                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_DeliveryBoyEmployeeID] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_DeliveryBoyEmployeeCode] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_DeliveryBoyEmployee] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_MobileNumber] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdJobDispatch.Items[i][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).Text;

                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Remark] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_Remark].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_UnitRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_TotalPrice] = Math.Round((Convert.ToDecimal((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Remark] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_Remark].Controls[0] as TextBox).Text;
                    //varTotalPrice = varTotalPrice + Math.Round((Convert.ToDecimal((grdJobDispatch.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                }

                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["PP_TJobDispatch_DataSet"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if ((grdAWMapping.EditItems.Count != 0) || (grdAWMapping.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAWMapping);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
           
            //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[0], pconst_grd_Edit) == true)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
            //    grdAWMapping.Focus();
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }



        protected void grdAWMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
           
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if ((item[pconst_grd_IgnoreWeight].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grd_Weight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grd_Weight].Controls[0] as RadNumericTextBox).ReadOnly = false; 
                }            
            }
        }


        //New Added Code
        protected void grdAWMapping_PreRender(object source, EventArgs e)
        {
           
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAWMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAWMapping, (ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet).Tables[pconstDataSet_Table_MSalesOrganization], pconst_grd_Edit, pconst_grd_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        //private void SetSelectColumn()
        //{
        //    // for applicable to 
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    SQL_MyDataSet_Detail_Information = ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet;
        //    for (int i = 0; i < grdAWMapping.MasterTableView.Items.Count; i++)
        //    {
        //        //(grdAWMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);

        //    }
        //}

        //protected void grdAWMapping_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //}

        //protected void grdAWMapping_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdAWMapping.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdAWMapping.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_AllowWeight_AWMapping);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }                
            }
        }

        //protected void txtCode_TextChanged(object sender, EventArgs e)
        //{

        //    DataRow My_DataRow; //DataSet My_DataSet = new DataSet(); SqlDataAdapter My_SqlDataAdapter;


        //    if ((hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        switch ((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSSCID.Value))
        //        {
        //            case BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
        //                {
        //                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
        //                    hdfSupplierID.Value = My_DataRow["ID"].ToString();
        //                    txtCode.Text = My_DataRow["Code"].ToString();
        //                    txtDescription.Text = My_DataRow["Description"].ToString();
        //                    ViewState["ID"] = My_DataRow["ID"].ToString();
        //                    if (My_DataRow["Description"].ToString() == "")
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //                    }
        //                    else
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
        //                    }
        //                    ViewState["ImageButtonClicked"] = false;
        //                    break;
        //                }

        //            case BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
        //                {
        //                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
        //                    hdfSupplierID.Value = My_DataRow["ID"].ToString();
        //                    txtCode.Text = My_DataRow["Code"].ToString();
        //                    txtDescription.Text = My_DataRow["Description"].ToString();
        //                    ViewState["ID"] = My_DataRow["ID"].ToString();
        //                    if (My_DataRow["Description"].ToString() == "")
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //                    }
        //                    else
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
        //                    }
        //                    ViewState["ImageButtonClicked"] = false;
        //                    break;
        //                }
        //                break;
        //        }
        //    }

        //    if (hdfSupplierID.Value != "")
        //    {
        //        ViewState["ID"] = hdfSupplierID.Value;
        //        Set_Control_Value_From_DataSet();
        //    }
        //    else
        //    {
        //        ViewState["ID"] = 0;
        //        Set_Control_Value_From_DataSet();
        //    }
        //}


        //protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCode_TextChanged(sender, e);
        //}




        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdAWMapping_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSoftwareSubComponentID.Value = "";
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
                ViewState["Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdAWMapping.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_AllowWeight_AWMapping"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdAWMapping.EditItems.Count != 0) || (grdAWMapping.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdAWMapping.Rebind();
                    }
                }
            }
        }


        protected void grdAWMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAWMapping.DataSource = (ViewState["PP_MCustomer_AllowWeight_AWMapping"] as DataSet);
            }
        }


        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_AllowWeight_AWMapping"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MSalesOrganization].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAWMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MSalesOrganization].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        //Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdAWMapping.ID)
                                {
                                    //DataSet_Row[pconst_grdLabguruRequirement_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MSalesOrganization].Rows.Add(DataSet_Row);
                                }

                                ViewState["PP_MCustomer_AllowWeight_AWMapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAWMapping.ID)
                                {
                                    DataSet_Row[pconst_grd_Edit] = true;
                                }
                                ViewState["PP_MCustomer_AllowWeight_AWMapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAWMapping.Items.Count + " );", true);
                        }
                    }
                }               
            }
            catch 
            {
                e.Canceled = true;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void chkWeight_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grd_Weight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grd_Weight].Controls[0] as RadNumericTextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
            }
            else
            {
                (varGridEditableItem[pconst_grd_Weight].Controls[0] as RadNumericTextBox).ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grd_Weight].Controls[0] as RadNumericTextBox));
            }
           
        }

        protected void grdAWMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grd_IgnoreWeight].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grd_IgnoreWeight].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkWeight_CheckedChanged);                
            }
        }
    }
}
