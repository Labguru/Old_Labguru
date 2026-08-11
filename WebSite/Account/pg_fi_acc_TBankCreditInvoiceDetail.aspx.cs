using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_TBankCreditInvoiceDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration....>> VAIBHAV....

        const byte pconstDataSet_Table_FI_acc_tbankcreditdetail_invoicedetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdInvoiceDetail_Edit = "Edit";
        const string pconst_grdInvoiceDetail_Delete = "Delete";
        const string pconst_grdInvoiceDetail_BankCreditDetailID = "BankCreditDetailID";
        const string pconst_grdInvoiceDetail_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdInvoiceDetail_RefDocSoftwaresubcomponent = "RefDocSoftwaresubcomponent";
        const string pconst_grdInvoiceDetail_RefDocID = "RefDocID";
        const string pconst_grdInvoiceDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdInvoiceDetail_RefDocNo = "RefDocNo";
        const string pconst_grdInvoiceDetail_RefDocDate = "RefDocDate";
        const string pconst_grdInvoiceDetail_RefDocAmount = "RefDocAmount";
        const string pconst_grdInvoiceDetail_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdInvoiceDetail_Amount = "Amount";
        const string pconst_grdInvoiceDetail_OldAmount = "OldAmount";
        const string pconst_grdInvoiceDetail_Createdby = "Createdby";
        const string pconst_grdInvoiceDetail_CreationDate = "CreationDate";
        const string pconst_grdInvoiceDetail_ModifyBy = "ModifyBy";
        const string pconst_grdInvoiceDetail_ModificationDate = "ModificationDate";

        const int pconst_grdInvoiceDetail_ColIndex_Edit = 0;
        const int pconst_grdInvoiceDetail_ColIndex_Delete = 1;
        const int pconst_grdInvoiceDetail_ColIndex_BankCreditDetailID = 2;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocSoftwaresubcomponentID = 3;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocSoftwaresubcomponent = 4;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocID = 5;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocReferenceID = 6;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocNo = 7;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocDate = 8;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocAmount = 9;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocBalanceAmount = 10;
        const int pconst_grdInvoiceDetail_ColIndex_Amount = 11;
        const int pconst_grdInvoiceDetail_ColIndex_OldAmount = 12;
        const int pconst_grdInvoiceDetail_ColIndex_Createdby = 13;
        const int pconst_grdInvoiceDetail_ColIndex_CreationDate = 14;
        const int pconst_grdInvoiceDetail_ColIndex_ModifyBy = 15;
        const int pconst_grdInvoiceDetail_ColIndex_ModificationDate = 16;

        #endregion

        #region Set_Validator_Message....>> VAIBHAV....

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes

                rqfvDucumentType.ErrorMessage = (Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDocumentNumber.ErrorMessage = (Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button....>> VAIBHAV....

        protected void Set_Navigate_Button()
        {
            //try
            //{
            //    BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_TBankCreditDetail_DataSet"] == null ? null : (Session["FI_TBankCreditDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_TBankCreditInvoiceDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            //}
            //catch (Exception ex)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            //    throw ex;
            //}
        }
        #endregion

        #region Set_Operation_Button....>> VAIBHAV....

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation....>> VAIBHAV....

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TBankCreditInvoiceDetail"];
            try
            {

                //DateTime varEffectiveFrom;
                //DateTime varEffectiveTo;

                decimal total;
                total = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]) > Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocAmount]))
                    {
                        ajxmngr.Alert((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Amount, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_BankCreditDetailID]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Delete]) == false))
                    {
                        total = total + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]);
                    }
                    else if ((Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_BankCreditDetailID]) != 0) && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_OldAmount])))
                    {
                        total = total + (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]) - Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_OldAmount]));
                    }
                    else if ((Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_BankCreditDetailID]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Delete]) == true))
                    {
                        total = total - (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_OldAmount]));
                    }

                }
                if (total > Convert.ToDecimal(ViewState["BalanceAmount"]))
                {
                    ajxmngr.Alert((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varBankCreditDetailID, int varBankCreditDetailReferenceID, short varInvoiceTypeID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varBankCreditDetailID, varBankCreditDetailReferenceID, varInvoiceTypeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdInvoiceDetail.DataSource = (DataSet)Session["FI_ACC_TBankCreditInvoiceDetail"];
                    grdInvoiceDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region GetBalanceAmount

        private void GetBalanceAmount()
        {
            decimal balanceAmount;
            objWS_Account = new WS_DentaSoft.WS_Account();

            balanceAmount = objWS_Account.Get_FI_acc_tbankcreditdetail_balanceamount(Convert.ToInt32(ViewState["BankCreditDetailID"]));
            ViewState["BalanceAmount"] = balanceAmount;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varBankCreditDetailID, int varBankCreditDetailReferenceID, short varInvoiceTypeID, bool varFromClearScreen)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varBankCreditDetailID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceDetail);
                    Session["FI_ACC_TBankCreditInvoiceDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_ACC_TBankCreditInvoiceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varBankCreditDetailID == 0 && varFromClearScreen == false)
                {
                    (Session["FI_ACC_TBankCreditInvoiceDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_TBankCreditInvoiceDetail_Original"] = (Session["FI_ACC_TBankCreditInvoiceDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_TBankCreditDetails_InvoiceDetail_SearchDetail
                        (objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        varBankCreditDetailID, varBankCreditDetailReferenceID, varInvoiceTypeID, txtInvoceNoFrom.Text.Trim(), txtInvoceNoTo.Text.Trim(),
                        Convert.ToDateTime(txtInvoiceDateFrom.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceDateFrom.Text))),
                        Convert.ToDateTime(txtInvoiceDateTo.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceDateTo.Text))));

                    Session["FI_ACC_TBankCreditInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_TBankCreditInvoiceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                cmbDucumentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtDocumentNumber.Text = "";
                hdfDocumentNumberID.Value = "";
                hdfReferenceID.Value = "";
                txtApplicationDate.Text = "";

                txtAmount.Text = "";

                txtSupplierCode.Text = "";
                txtSupplier.Text = "";

                txtInvoiceDateFrom.Text = "";
                txtInvoiceDateTo.Text = "";

                txtInvoceNoFrom.Text = "";
                txtInvoceNoTo.Text = "";

                Set_Calendar_Property(txtInvoiceDateFrom, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtInvoiceDateTo, objLogin_Information.ServerDate);
               
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                ViewState["BankCreditDetailID"] = 0;
                ViewState["BankCreditDetailReferenceID"] = 0;
                ViewState["BankCreditInvoiceDetailID"] = 0;
                ViewState["BalanceAmount"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_TBankCreditDetail_DataAdapter"] = null;
                Session["FI_TBankCreditDetail_DataSet"] = null;

                //Set_Default_Value_In_Controls_As_Per_RoleType();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankCreditDetailID"]), Convert.ToInt32(ViewState["BankCreditDetailReferenceID"]), Convert.ToInt16(cmbInvoiceType.SelectedValue), false);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                }
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo....>> VAIBHAV....

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDucumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.BankCreditDetail_DocumentType, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.BankCreditDetail_InvoiceDetail_InvoiceType, false, false);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail, txtDocumentNumber, txtDocumentNumber.ID, imgbtnDocumentNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail, txtDocumentNumber, txtDocumentNumber.ID, imgbtnDocumentNumber.ID, "", 0, "");
        }

        #region Set_Default_Values....>> VAIBHAV....

        protected void Set_Default_Values()
        {
            cmbDucumentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail);
            cmbDucumentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBabkCreditDetail_InvoiceDetail, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBabkCreditDetail_InvoiceDetail);
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBabkCreditDetail_InvoiceDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmBankCreditInvoiceDetail);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBabkCreditDetail_InvoiceDetail, hlnkHelp);
                    ViewState["BankCreditDetailID"] = Request.QueryString["ModuleID"].ToString();
                    ViewState["BankCreditDetailReferenceID"] = Request.QueryString["ModuleReferenceID"].ToString();
                    ViewState["TransactionNumber"] = Request.QueryString["TransactionNumber"].ToString();
                    ViewState["SSCID"] = Request.QueryString["SSCID"].ToString();


                    ViewState["BankCreditInvoiceDetailID"] = 0;
                    ViewState["BalanceAmount"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["StatusID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    Set_Validator_Error_Message();
                    Fill_Combo();

                    Set_Operation_Button();
                    Set_Default_Values();
                    //                    Set_Default_Value_In_Controls_As_Per_RoleType();

                    txtDocumentNumber.Text = ViewState["TransactionNumber"].ToString();
                    cmbDucumentType.SelectedValue = ViewState["SSCID"].ToString();
                    hdfDocumentNumberID.Value = ViewState["BankCreditDetailID"].ToString();
                    txtDocumentNumber_TextChanged(sender, e);
                    GetBalanceAmount();
                    btnGetDetail_Click(sender, e);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDucumentType);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #region Operation Buttons Events.....>> VAIBHAV....

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    int varError_Number = 0;

                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            varError_Number = objWS_Account.FI_ACC_TBankCreditDetails_InvoiceDetail_SaveDetail(
                                Convert.ToInt32(hdfDocumentNumberID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentNumberID.Value),
                                Convert.ToInt32(hdfReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceID.Value),
                                objLogin_Information.LoginUserID, (Session["FI_ACC_TBankCreditInvoiceDetail"] as DataSet));

                            if (varError_Number == 0)
                            {
                                GetBalanceAmount();
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankCreditDetailID"]), Convert.ToInt32(ViewState["BankCreditDetailReferenceID"]), Convert.ToInt16(cmbInvoiceType.SelectedValue), true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Account = null;
                    }
                }
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdInvoiceDetail);
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdInvoiceDetail);
                    //txtDocumentNumber_TextChanged(sender, e);
                    GetBalanceAmount();
                    btnGetDetail_Click(sender, e);
                }
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (txtDocumentNumber.Text != "")
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                 //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdInvoiceDetail);
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankCreditDetailID"]), Convert.ToInt32(ViewState["BankCreditDetailReferenceID"]), Convert.ToInt16(cmbInvoiceType.SelectedValue), false);
                    ViewState["ScreenInEditMode"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
            }
        }

        #region Image Button....

        protected void imgbtnDocumentNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNumber_TextChanged(sender, e);
        }

        #endregion

        #region Textchanged.....

        protected void txtDocumentNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdInvoiceDetail.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_DocumentNo"] = true;
                return;
            }
            if (cmbDucumentType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail, txtDocumentNumber.Text.Trim(), true, true, txtDocumentNumber.ID, out My_DataRow, Convert.ToInt16(cmbDucumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDucumentType.SelectedValue), Convert.ToInt32(hdfDocumentNumberID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentNumberID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNumber.Text.Trim(), 0, 0, Convert.ToDateTime(txtApplicationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtApplicationDate.Text))),BL_Common.Common.Enum_SituationID.None);
                hdfDocumentNumberID.Value = My_DataRow["ID"].ToString();
                ViewState["BankCreditDetailID"] = My_DataRow["ID"].ToString();
                hdfReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                ViewState["BankCreditDetailReferenceID"] = My_DataRow["ReferenceID"].ToString();
                txtDocumentNumber.Text = My_DataRow["TransactionNumber"].ToString();

                cmbDucumentType.SelectedValue = My_DataRow["BankCreditTypeSoftwarewsubcomponentID"].ToString();

                if (Convert.ToString(My_DataRow["Transactiondate"]) != "")
                {
                    txtApplicationDate.Text = Convert.ToDateTime(My_DataRow["Transactiondate"]).ToShortDateString();
                }
                
                txtAmount.Text = My_DataRow["Amount"].ToString();
                txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
                txtSupplier.Text = My_DataRow["Supplier"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDucumentType);
            }
        }

        #endregion

        #region Grid All Events & Related Too....>> VAIBHAV....

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {
            if (Session["FI_ACC_TBankCreditInvoiceDetail"] != null)
            {
                DataSet ds = (Session["FI_ACC_TBankCreditInvoiceDetail"] as DataSet);

                for (int i = 0; i < ds.Tables[pconstDataSet_Table_FI_acc_tbankcreditdetail_invoicedetail].Rows.Count; i++)
                {
                    if (ds.Tables[pconstDataSet_Table_FI_acc_tbankcreditdetail_invoicedetail].Rows[i][pconst_grdInvoiceDetail_BankCreditDetailID].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        grdInvoiceDetail.Items[i].BackColor = System.Drawing.Color.Aqua;
                    }
                }
            }
            
            

            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceDetail, ((Session["FI_ACC_TBankCreditInvoiceDetail"] as DataSet)).Tables[pconstDataSet_Table_FI_acc_tbankcreditdetail_invoicedetail], pconst_grdInvoiceDetail_Edit, pconst_grdInvoiceDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdInvoiceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceDetail.DataSource = (DataSet)Session["FI_ACC_TBankCreditInvoiceDetail"];
            }
        }

        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdInvoiceDetail);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdInvoiceDetail_Amount].Controls[0] as RadNumericTextBox), (item[pconst_grdInvoiceDetail_Amount].Controls[0] as RadNumericTextBox));

            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdInvoiceDetail_RefDocNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdInvoiceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdInvoiceDetail_Row"] = e;
            }
        }

        protected void grdInvoiceDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["FI_ACC_TBankCreditInvoiceDetail"] = null;
                Session["FI_ACC_TBankCreditInvoiceDetail"] = (Session["FI_ACC_TBankCreditInvoiceDetail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdInvoiceDetail.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        #endregion

        #region Update_Single_Row & Display_Message_For_Compulsory....>> VAIBHAV....

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TBankCreditInvoiceDetail"];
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
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdInvoiceDetail_Delete] = false;
                                DataSet_Row[pconst_grdInvoiceDetail_BankCreditDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_ACC_TBankCreditInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdInvoiceDetail_Edit] = true;
                                Session["FI_ACC_TBankCreditInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TBankCreditInvoiceDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceDetail_Delete].ToString()));
                    Session["FI_ACC_TBankCreditInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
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
                if (varColumnUniqueName == pconst_grdInvoiceDetail_Amount)
                {
                    ajxmngr.Alert((Session["FI_acc_TBankCreditDetail_InvoiceDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceDetail, varItemIndex, pconst_grdInvoiceDetail_Amount, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        { }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBabkCreditDetail_InvoiceDetail);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DocumentNo"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, true);
                                txtDocumentNumber_TextChanged(sender, e);
                            }
                            else
                            {
                                //hdfOrganizationUnitID.Value = ViewState["OUID"].ToString();
                                //txtOrganizationUnitCode.Text = ViewState["OUCode"].ToString();
                                //txtOrganizationUnit.Text = ViewState["OU"].ToString();
                                //hdfOUCalendarStartingDate.Value = ViewState["OUCalendar"].ToString();
                            }
                            ViewState["ConfirmationPostBack_DocumentNO"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDocumentNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDocumentNumberID);
                                            varControlArrayList.Add(cmbDucumentType);
                                            varControlArrayList.Add(txtDocumentNumber);
                                            varControlArrayList.Add(txtApplicationDate);
                                            varControlArrayList.Add(txtAmount);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);
                                            varControlArrayList.Add(hdfReferenceID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            ViewState["Search_From_TextChange"] = true;

                                            ViewState["BankCreditDetailID"] = hdfDocumentNumberID.Value;
                                            ViewState["BankCreditDetailReferenceID"] = hdfReferenceID.Value;

                                            if (hdfDocumentNumberID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Calendar_Property(sender, varSelectedDate);
                    if (txtInvoiceDateFrom.Text != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceDateTo);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceDateFrom);
                    }
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calInvoiceDateFrom_SelectionChanged(object sender, EventArgs e)
        {
            pceInvoiceDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDateFrom.SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceDateTo);
        }

        protected void calInvoiceDateTo_SelectionChanged(object sender, EventArgs e)
        {
            pceInvoiceDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDateTo.SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoceNoFrom);
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtInvoiceDateFrom.ID)
            {
                calInvoiceDateFrom.VisibleDate = varDate;
                calInvoiceDateFrom.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtInvoiceDateTo.ID)
            {
                calInvoiceDateTo.VisibleDate = varDate;
                calInvoiceDateTo.SelectedDate = varDate;
            }
        }
    }
}
