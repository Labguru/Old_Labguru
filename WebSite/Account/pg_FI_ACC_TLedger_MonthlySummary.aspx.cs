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
using AjaxControlToolkit;



namespace DentaSoft.Account
{
    public partial class pg_FI_ACC_TLedger_MonthlySummary : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_fi_acc_TLedger_MonthlySummary = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdLedgerMonthlySummaryDetail_Edit = "Edit";
        const string pconst_grdLedgerMonthlySummaryDetail_Delete = "Delete";
        const string pconst_grdLedgerMonthlySummaryDetail_MonthlySummaryID = "MonthlySummaryID";
        const string pconst_grdLedgerMonthlySummaryDetail_SummaryMonth = "SummaryMonth";
        const string pconst_grdLedgerMonthlySummaryDetail_Month = "Month";
        const string pconst_grdLedgerMonthlySummaryDetail_OpeningBalance = "OpeningBalance";
        const string pconst_grdLedgerMonthlySummaryDetail_Debit = "Debit";
        const string pconst_grdLedgerMonthlySummaryDetail_Credit = "Credit";
        const string pconst_grdLedgerMonthlySummaryDetail_ClosingBalance = "ClosingBalance";
        const string pconst_grdLedgerMonthlySummaryDetail_Remark = "Remark#";

        const string pconst_grdLedgerMonthlySummaryDetail_OldOpeningBalance = "OldOpeningBalance";
        const string pconst_grdLedgerMonthlySummaryDetail_CreatedBy = "CreatedBy";
        const string pconst_grdLedgerMonthlySummaryDetail_CreationDate = "CreationDate";
        const string pconst_grdLedgerMonthlySummaryDetail_ModifyBy = "ModifyBy";
        const string pconst_grdLedgerMonthlySummaryDetail_ModificationDate = "ModificationDate";


        //*** Changes required grid column index constants
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_Edit = 0;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_Delete = 1;

        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_MonthlySummaryID = 2;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_SummaryMonth = 3;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_Month = 4;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_OpeningBalance = 5;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_Debit = 6;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_Credit = 7;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_ClosingBalance = 8;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_Remark = 9;

        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_OldOpeningBalance = 10;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_CreatedBy = 11;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_CreationDate = 12;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_ModifyBy = 13;
        const int pconst_grdLedgerMonthlySummaryDetail_ColIndex_ModificationDate = 14;

        //Grid New Code


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvLedgerMonthlySummaryCode.ErrorMessage = (Session["fi_acc_TLedger_MonthlySummary_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["fi_acc_TLedger_MonthlySummary_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["fi_acc_TLedger_MonthlySummary_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_TLedger_MonthlySummary].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_old = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdLedgerMonthlySummaryDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                DataSet Sql_MyDataSet = (Session["FI_ACC_TLedger_MonthlySummaryDetail"] as DataSet);


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDepreciationCategoryID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdLedgerMonthlySummaryDetail);
                if (varDepreciationCategoryID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdLedgerMonthlySummaryDetail);
                    Session["FI_ACC_TLedger_MonthlySummaryDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_ACC_TLedger_MonthlySummaryDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDepreciationCategoryID == 0 && varFromPageLoad == false)
                {
                    (Session["FI_ACC_TLedger_MonthlySummaryDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_TLedger_MonthlySummaryDetail_Original"] = (Session["FI_ACC_TLedger_MonthlySummaryDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_TLedger_MonthlySummary_Search_Detail_Information(varDepreciationCategoryID, 0, 0);

                    Session["FI_ACC_TLedger_MonthlySummaryDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_TLedger_MonthlySummaryDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                if ((SQL_MyDataSet_Detail_Information != null) && (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_acc_TLedger_MonthlySummary].Rows.Count != 0) && (SQL_MyDataSet_Detail_Information.IsInitialized != false))
                {
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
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

        private void Set_Grid_Value_From_DataSet(int varDepreciationCategoryID, bool varFromPageLoad)
        {
            try
            {

                if (Search_Detail_Information(varDepreciationCategoryID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdLedgerMonthlySummaryDetail.DataSource = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];
                    grdLedgerMonthlySummaryDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLedgerMonthlySummaryDetail);
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtLedgerMonthlySummaryCode, txtLedgerMonthlySummaryCode.ID, imgbtnLedgerMonthlySummaryCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCustomerDebitCreditNoteWOInvDetailInformation.Columns[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_ColIndex_GeneralLedgerAccountCode].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerDebitCreditNoteWOInvDetailInformation.ID);
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            ViewState["AccountCategoryID"] = 0;
            ViewState["AssetRuleAssignmentID"] = 0;

            txtLedgerMonthlySummaryCode.Text = "";
            txtAccountCategoryDescription.Text = "";
            hdfAccountCategoryID.Value = "";

            hdfAssetClassDefinationID.Value = "";

            tltpDataOffice.Visible = false;
            tltpDataOffice1.Visible = false;

            ViewState["ScreenInEditMode"] = false;

            lblCreatedBy.Text = "";
            lblCreationDate.Text = "";
            lblModificationDate.Text = "";
            lblModifyBy.Text = "";

            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            //Grid New Code


            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AccountCategoryID"]), true);

            ViewState["grdLedgerMonthlySummaryDetail_ItemsCount"] = 0;
            Session["FI_ACC_TLedger_MonthlySummaryDetail"] = null;

            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TLedger_MonthlySummary) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
            //Grid New Code
        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);

            if (!Page.IsPostBack)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TLedger_MonthlySummary, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["fi_acc_TLedger_MonthlySummary_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;


                    //Grid New Code
                    ViewState["AssetRuleAssignmentID"] = 0;
                    ViewState["AccountCategoryID"] = 0;

                    ViewState["grdLedgerMonthlySummaryDetail_ItemsCount"] = 0;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AccountCategoryID"]), true);
                    //Grid New Code
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdLedgerMonthlySummaryDetail, null);


                    Set_Operation_Button();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
                }
                finally
                {
                    objWS_Account = null;

                }
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                try
                {
                    //*** Screen wise changes for parameters
                    


                    varError_Number = objWS_Account.FI_ACC_TLedger_MonthlySummary_Save_Detail_Information(Convert.ToInt32(hdfAccountCategoryID.Value), (Session["FI_ACC_TLedger_MonthlySummaryDetail"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TLedger_MonthlySummary) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail +
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TLedger_MonthlySummary) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));
                    //Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    //$$$ If insert into database is sucessful
                    tltpDataOffice.Visible = false;
                    tltpDataOffice1.Visible = false;
                    if (varError_Number == 0)
                    {
                        //Clear_Page_Control();
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfAccountCategoryID.Value), false);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
           
            //tltpDataOffice.Enabled = false;
            //tltpDataOffice1.Enabled = false;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
            

        }

        /// <summary>
        /// SUDHIR 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        protected void txtLedgerMonthlySummaryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtLedgerMonthlySummaryCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtLedgerMonthlySummaryCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtLedgerMonthlySummaryCode.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);

            ViewState["ImageButtonClicked"] = false;
            hdfAccountCategoryID.Value = My_DataRow["ID"].ToString();
            txtLedgerMonthlySummaryCode.Text = My_DataRow["Code"].ToString();
            txtAccountCategoryDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                Clear_Page_Control();
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
            }
            if (txtLedgerMonthlySummaryCode.Text != "")
            {
                ViewState["AccountCategoryID"] = hdfAccountCategoryID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AccountCategoryID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
            }

            tltpDataOffice.Visible = false;
            tltpDataOffice1.Visible = false;

        }


        protected void imgbtnLedgerMonthlySummaryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtLedgerMonthlySummaryCode_TextChanged(sender, e);
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdLedgerMonthlySummaryDetail_PreRender(object source, EventArgs e)
        {

            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];
                for (int i = 0; i < grdLedgerMonthlySummaryDetail.Items.Count; i++)
                {

                }

            }

        }

        protected void grdLedgerMonthlySummaryDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLedgerMonthlySummaryDetail.DataSource = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdLedgerMonthlySummaryDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdLedgerMonthlySummaryDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLedgerMonthlySummaryDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;




                (item[pconst_grdLedgerMonthlySummaryDetail_ClosingBalance].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdLedgerMonthlySummaryDetail_ClosingBalance].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdLedgerMonthlySummaryDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdLedgerMonthlySummaryDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdLedgerMonthlySummaryDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdLedgerMonthlySummaryDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdLedgerMonthlySummaryDetail_Remark, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);


            }

            if (e.Item is GridCommandItem)
            {
            }

        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdLedgerMonthlySummaryDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdLedgerMonthlySummaryDetail_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdLedgerMonthlySummaryDetail_OpeningBalance].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLedgerMonthlySummaryDetail_OpeningBalance].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtOpeningBalanceAmount_TextChanged);
            }
        }
        protected void txtOpeningBalanceAmount_TextChanged(object sender, EventArgs e)
        {
            //TextBox imgbtnview = sender as TextBox;
            RadNumericTextBox imgbtnview = sender as RadNumericTextBox;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            decimal varOpeingAmt;
            decimal varDebitAmt;
            decimal varCreditAmt;
            decimal varClosingAmt;
            if ((item["OpeningBalance"].Controls[0] as RadNumericTextBox).Text.ToString() != "&nbsp;" && (item["Debit"].Controls[0] as RadNumericTextBox).Text.ToString() != "&nbsp;" && (item["Credit"].Controls[0] as RadNumericTextBox).Text.ToString() != "&nbsp;")
            {
                varOpeingAmt = Convert.ToDecimal((item["OpeningBalance"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : Convert.ToDecimal((item["OpeningBalance"].Controls[0] as RadNumericTextBox).Text));
                varDebitAmt = Convert.ToDecimal((item["Debit"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : Convert.ToDecimal((item["Debit"].Controls[0] as RadNumericTextBox).Text));
                varCreditAmt = Convert.ToDecimal((item["Credit"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : Convert.ToDecimal((item["Credit"].Controls[0] as RadNumericTextBox).Text));

                varClosingAmt = varOpeingAmt + varDebitAmt - varCreditAmt;

                (item["ClosingBalance"].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varClosingAmt);
            }
        }
        protected void lnkbtnCrDeSummary_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnviewCart = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnviewCart.NamingContainer;

            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            objWS_Account = new WS_DentaSoft.WS_Account();

            int varMonth;
            if ((item["SummaryMonth"]).Text.ToString() != "&nbsp;")
            {
                varMonth = Convert.ToInt32((item["SummaryMonth"]).Text.ToString() == "" ? BL_Common.Common.Const_Zero_Value : Convert.ToInt32((item["SummaryMonth"]).Text.ToString()));

                SQL_MyDataSet_Detail_Information1 = objWS_Account.FI_ACC_TLedger_MonthlySummary_Search_Detail_Information(Convert.ToInt32(hdfAccountCategoryID.Value == "" ? "0" : hdfAccountCategoryID.Value), 1, varMonth);

                grdAddressInformation.DataSource = SQL_MyDataSet_Detail_Information1;
                grdAddressInformation.DataBind();
                tltpDataOffice.Visible = true;
               
                tltpDataOffice.Show();
            }
        }
        protected void lnkbtnViewStatus_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            objWS_Account = new WS_DentaSoft.WS_Account();
            if (txtLedgerMonthlySummaryCode.Text != "")
            {
                SQL_MyDataSet_Detail_Information1 = objWS_Account.FI_ACC_TLedger_MonthlySummary_Search_Detail_Information(Convert.ToInt32(hdfAccountCategoryID.Value == "" ? "0" : hdfAccountCategoryID.Value), 2, 0);
                grdAddressInformation_New.DataSource = SQL_MyDataSet_Detail_Information1;
                grdAddressInformation_New.DataBind();
                tltpDataOffice1.Visible = true;
                tltpDataOffice1.Show();            
            }
            else
            {   
                ////ajxmngr.Alert("Please Provide Account Code.");
                //ajxmngr.Alert((Session["fi_acc_TLedger_MonthlySummary_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
            }
        }
        //Grid New Code
        protected void grdLedgerMonthlySummaryDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                Session["FI_ACC_TLedger_MonthlySummaryDetail"] = null;
                Session["FI_ACC_TLedger_MonthlySummaryDetail"] = (Session["FI_ACC_TLedger_MonthlySummaryDetail_Original"] as DataSet).Copy();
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

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    ViewState["AccountCategoryID"] = hdfAccountCategoryID.Value;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdLedgerMonthlySummaryDetail, true) == false)
                    {
                        e.Canceled = true;
                    }

                    if (txtLedgerMonthlySummaryCode.Text == "")
                    {
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
                    }
                }
            }
        }
        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varColumnUniqueName == pconst_grdLedgerMonthlySummaryDetail_Remark)
            {
                ajxmngr.Alert("Please Provide Remark");
                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLedgerMonthlySummaryDetail, varItemIndex, pconst_grdLedgerMonthlySummaryDetail_Remark);
            }
        }
        #endregion

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];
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
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdLedgerMonthlySummaryDetail_Delete] = false;
                                DataSet_Row[pconst_grdLedgerMonthlySummaryDetail_MonthlySummaryID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["FI_ACC_TLedger_MonthlySummaryDetail"] = SQL_MyDataSet_Detail_Information;
                                grdLedgerMonthlySummaryDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdLedgerMonthlySummaryDetail_Edit] = true;
                                Session["FI_ACC_TLedger_MonthlySummaryDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdLedgerMonthlySummaryDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TLedger_MonthlySummaryDetail"];
                    Session["FI_ACC_TLedger_MonthlySummaryDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLedgerMonthlySummaryDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOpeningBalanceAmount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLedgerMonthlySummaryDetail_OpeningBalance].Controls[0] as TextBox), e);
                    }

                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TLedger_MonthlySummary);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TLedger_MonthlySummary:
                                    {
                                        if (varSearchComponent[2].ToString() == txtLedgerMonthlySummaryCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfAccountCategoryID);
                                            varControlArrayList.Add(txtLedgerMonthlySummaryCode);
                                            varControlArrayList.Add(txtAccountCategoryDescription);
                                            varControlArrayList.Add(hdfAssetClassDefinationID);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_12, varSearchComponent.Length);
                                            ViewState["AccountCategoryID"] = hdfAccountCategoryID.Value;
                                            if (hdfAccountCategoryID.Value != "")
                                            {
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AccountCategoryID"]), false);
                                                Set_Operation_Button();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
                                            }
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtLedgerMonthlySummaryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountCategoryID);
                                            varControlArrayList.Add(txtLedgerMonthlySummaryCode);
                                            varControlArrayList.Add(txtAccountCategoryDescription);

                                            txtLedgerMonthlySummaryCode.Text = "";
                                            txtAccountCategoryDescription.Text = "";
                                            hdfAccountCategoryID.Value = "";

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfAccountCategoryID.Value == "")
                                            {
                                                Clear_Page_Control();
                                                Set_Operation_Button();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLedgerMonthlySummaryCode);
                                            }
                                            else
                                            {
                                                ViewState["AccountCategoryID"] = hdfAccountCategoryID.Value;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AccountCategoryID"]), false);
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
    }
}


