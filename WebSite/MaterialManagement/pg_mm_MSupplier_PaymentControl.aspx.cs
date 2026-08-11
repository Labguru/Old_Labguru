using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MSupplier_PaymentControl : System.Web.UI.Page
    {
        //*** Replace MM_MSupplier_PaymentControl  With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

            const byte pconstDataSet_Table_Supplier_PaymentControl = 0;

            //*** Changes required if module is different
            WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
            int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
            
                //*** Screen wise changes
                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    rqfvCode.Enabled = false;
                //}
                txtPaymentTerms.Focus();
                //*** Screen wise changes
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["MM_MSupplier_PaymentControl_DataSet"] as DataSet)==null?null:(Session["MM_MSupplier_PaymentControl_DataSet"] as DataSet).Tables[pconstDataSet_Table_Supplier_PaymentControl]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["MM_MSupplier_PaymentControlScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MSupplier_PaymentControlScreen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_PaymentControl_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtPaymentTerms.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PayTermCode"]).ToString();
                lblPaymentTermDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PayTerm"]).ToString();
                txtToleranceGroup.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupCode"]).ToString();
                lblToleranceGroupDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupCode"]).ToString();
                chkIndividualPayment.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["IndividualPayment"];
                chkBlockPayment.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["BlockPayment"];
                cmbPaymentBlockReason.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["UserDefinedPaymentBlockRegionID"].ToString();
                txtBillOfExchangeLimit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["BillOfExchangeLimit"].ToString();
                txtToleranceGroupVI.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["InvoiceVerificationToleranceGroupCode"]).ToString();
                lblToleranceGroupVIDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["InvoiceVerificationToleranceGroupCode"]).ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count.ToString();
            }
            catch
            {
                
                
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();

                
            }
            finally
            {
                Sql_MyDataSet = null;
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
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_PaymentControl_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PayTermCode"]) = txtPaymentTerms.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PayTermCode"] = lblPaymentTerms.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupCode"] = txtToleranceGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupCode"] = lblToleranceGroupDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["IndividualPayment"] = chkIndividualPayment.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["BlockPayment"] = chkBlockPayment.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["UserDefinedPaymentBlockRegionID"] = chkBlockPayment.Checked ? Convert.ToInt32(cmbPaymentBlockReason.SelectedValue):0;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["BillOfExchangeLimit"] = txtBillOfExchangeLimit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["InvoiceVerificationToleranceGroupCode"] = txtToleranceGroupVI.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MSupplier_PaymentControl_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                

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
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();

                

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
                txtPaymentTerms.Text = "";
                txtBillOfExchangeLimit.Text = "";
                txtToleranceGroup.Text = "";
                txtToleranceGroupVI.Text = "";
                lblCode.Text = "";
                lblDescription.Text = "";
                lblDescription.Text = "";
                lblPaymentTermDescription.Text = "";
                lblToleranceGroupDescription.Text = "";
                lblToleranceGroupVIDescription.Text = "";
                chkBlockPayment.Checked = false;
                chkIndividualPayment.Checked = false;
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

                Session["MM_MSupplier_PaymentControlDataAdapter"] = null;
                Session["MM_MSupplier_PaymentControl_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    txtCode.ReadOnly = true;
                //    //txtDescription.Focus();
                //}
                //else
                //{
                //    txtCode.Focus();
                //}
                txtPaymentTerms.Focus();
            }
            catch
            {
                
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
            finally
            {
                
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Fill_Combo();

                ViewState["SupplierID"] = Convert.ToInt32(Request.QueryString["SupplierID"]);

                lblCode.Text = Request.QueryString["Code"].ToString();
                lblDescription.Text = Request.QueryString["Description"].ToString();

                Search(Convert.ToInt32(Request.QueryString["SupplierID"]), objLogin_Information.LoginReferenceID);

                lblCopmany.Text = objLogin_Information.LoginCompany;
               // lblCompanyLanguage.Text = objLogin_Information.SelectedCompanyLanguage;

                //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                
                

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_PaymentControl);
                    Session["MM_MSupplier_PaymentControlScreen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_PaymentControl, HyperLinkScreen_Help);
                    //if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutoCodeIncrement].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutoCodeIncrement].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //{
                    //    pvarAutomaticNumberingSystem = true;
                    //}
                    //ViewState["AutomaticNumberingSystem"] = pvarAutomaticNumberingSystem;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    //if (pvarAutomaticNumberingSystem == true)
                    //{
                    //    txtCode.ReadOnly = true;
                    //    //txtDescription.Focus();
                    //}
                    //else
                    //{
                    //    txtCode.Focus();
                    //}

                    txtPaymentTerms.Focus();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                    Search(Convert.ToInt32(Request.QueryString["SupplierID"]), objLogin_Information.LoginReferenceID);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //string varSupplier_PaymentControlCode;
            int varError_Number = 0;

            try
            {
                


                //$$$ If Screen is in edit mode then update record
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["MM_MSupplier_PaymentControl_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_MaterialManagement.MM_MSupplier_PaymentControl_Update(Convert.ToInt32(ViewState["SupplierID"]), objLogin_Information.LoginReferenceID, txtPaymentTerms.Text.Trim(), txtToleranceGroup.Text.Trim(), chkIndividualPayment.Checked, chkBlockPayment.Checked, chkBlockPayment.Checked ? Convert.ToInt32(cmbPaymentBlockReason.SelectedValue) : 0, Convert.ToDecimal(txtBillOfExchangeLimit.Text.Trim()), txtToleranceGroupVI.Text.Trim());

                    Sql_MyDataSet = null;

                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        //$$$ If insert into dataset is sucessful
                        if (Update_Into_DataSet())
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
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
                //$$$ If Screen is in insert mode then inseert recor
                else
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_MaterialManagement.MM_MSupplier_PaymentControl_Insert(Convert.ToInt32(ViewState["SupplierID"]), objLogin_Information.LoginReferenceID, txtPaymentTerms.Text.Trim(), txtToleranceGroup.Text.Trim(), chkIndividualPayment.Checked, chkBlockPayment.Checked, chkBlockPayment.Checked ? Convert.ToInt32(cmbPaymentBlockReason.SelectedValue) : 0, Convert.ToDecimal(txtBillOfExchangeLimit.Text.Trim()), txtToleranceGroupVI.Text.Trim());

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " ";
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
            catch
            {
                //$$$ If Screen is in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                }
                //$$$ If Screen is in insert mode
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString(); 
                }
            }
            finally
            {
                objWS_MaterialManagement = null;
                
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //Search( int varSupplierID);
        }

        protected void Search(int varSupplierID, int varReferenceID)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                

                //*** Screen wise changes for parameter
                SearchResult = objWS_MaterialManagement.MM_MSupplier_PaymentControl_Search(varSupplierID, varReferenceID, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_MSupplier_PaymentControl_DataSet"] = Sql_MyDataSet;
                    Session["MM_MSupplier_PaymentControlDataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
                
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
            //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();

            //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //    try
            //    {
            //        Sql_MyDataSet = (DataSet)Session["MM_MSupplier_PaymentControl_DataSet"];


            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count;

            //        int varDeletedSupplierID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["SupplierID"];
            //        //int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows[pvarDataSet_RowCounter]["ReferenceID"]; 

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_MaterialManagement.MM_MSupplier_PaymentControl_Delete(varDeletedSupplierID, objLogin_Information.LoginReferenceID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["MM_MSupplier_PaymentControl_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_MaterialManagement = null;
            //        Sql_MyDataSet = null;

            //    }
            //}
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            

            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_PaymentControl_DataSet"];
                

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();
                
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MSupplier_PaymentControlDataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MSupplier_PaymentControl_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_PaymentControl].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
                }
                finally
                {
                    Sql_MyDataSet = null;
                    
                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            string sSearchText = string.Empty;
            string windowsize = string.Empty;
            //if (this.ddlHospitals.SelectedValue != GeneralConstants.SELECT)
            //{
            //    sSearchText = this.ddlHospitals.SelectedSupplier.Text;
            ////}

            //windowsize = "width=632,height=386";
            //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        }
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPaymentBlockReason, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_PaymentControl, objLogin_Information.LoginLanguageID, false);
        }

        protected void chkBatchManagement_CheckedChanged(object sender, EventArgs e)
        {
            cmbPaymentBlockReason.Enabled = chkBlockPayment.Checked;
        }
    }
}
