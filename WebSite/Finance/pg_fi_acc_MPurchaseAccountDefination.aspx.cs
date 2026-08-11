using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_MPurchaseAccountDefination : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PurchaseAccountDefination = 0;
        const byte pconstDataSet_Table_PurchaseAccountDefinationDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;

        int pvarDataSet_RowCounter;

        ///Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdPurchaseTypeAccountDefination_Edit = "Edit";
        const string pconst_grdPurchaseTypeAccountDefination_Delete = "Delete";
        const string pconst_grdPurchaseTypeAccountDefination_PurchaseTypeAccountDefinationID = "PurchaseTypeAccountDefinationID";
        const string pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdPurchaseTypeAccountDefination_ChartOfAccount = "ChartOfAccount$";
        const string pconst_grdPurchaseTypeAccountDefination_CurrencyID = "CurrencyID#";
        const string pconst_grdPurchaseTypeAccountDefination_Currency = "Currency";
        const string pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdPurchaseTypeAccountDefination_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdPurchaseTypeAccountDefination_EffectiveTo = "EffectiveTo";
        const string pconst_grdPurchaseTypeAccountDefination_Createdby = "Createdby";
        const string pconst_grdPurchaseTypeAccountDefination_CreationDate = "CreationDate";
        const string pconst_grdPurchaseTypeAccountDefination_ModifyBy = "ModifyBy";
        const string pconst_grdPurchaseTypeAccountDefination_ModificationDate = "ModificationDate";

        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_Edit = 0;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_Delete = 1;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_PurchaseTypeAccountDefinationID = 2;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_ChartOfAccountID = 3;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_ChartOfAccountCode = 4;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_ChartOfAccount = 5;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_CurrencyID = 6;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_Currency = 7;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_GeneralLedgerAccountID = 7;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_GeneralLedgerAccountCode = 8;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_GeneralLedgerAccount = 10;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_EffectiveFrom = 11;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_EffectiveTo = 12;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_Createdby = 13;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_CreationDate = 14;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_ModifyBy = 18;
        const int pconst_grdPurchaseTypeAccountDefination_ColIndex_ModificationDate = 19;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvPurchasetype.ErrorMessage = (Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                if ((grdPurchaseTypeAccountDefination.EditItems.Count != 0) || (grdPurchaseTypeAccountDefination.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPurchaseTypeAccountDefination);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_Acc_MPurchaseAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail], pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID, pconst_grdPurchaseTypeAccountDefination_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPurchaseTypeAccountDefination);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdPurchaseTypeAccountDefination, (Session["FI_Acc_MPurchaseAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_PurchaseAccountDefination], pconst_grdPurchaseTypeAccountDefination_ColIndex_EffectiveFrom, pconst_grdPurchaseTypeAccountDefination_EffectiveFrom, pconst_grdPurchaseTypeAccountDefination_ColIndex_EffectiveTo, pconst_grdPurchaseTypeAccountDefination_EffectiveTo, pconst_grdPurchaseTypeAccountDefination_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPurchaseTypeAccountDefination_ColIndex_ChartOfAccountID, pconst_grdPurchaseTypeAccountDefination_ColIndex_CurrencyID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPurchaseTypeAccountDefination);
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

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPurchaseTypeAccountDefinationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_Finance = new WS_DentaSoft.WS_Finance();

                //Grid New Code
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_MPurchaseAccountDefination_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, varPurchaseTypeAccountDefinationID);
                Session["FI_Acc_MPurchaseAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                Session["FI_Acc_MPurchaseAccountDefination_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Set_Grid_Value_From_DataSet //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varPurchaseTypeID)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdPurchaseTypeAccountDefination);
                if (Search_Detail_Information(varPurchaseTypeID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPurchaseTypeAccountDefination.DataSource = (DataSet)Session["FI_Acc_MPurchaseAccountDefination_Detail"];
                    grdPurchaseTypeAccountDefination.VirtualItemCount = (Session["FI_Acc_MPurchaseAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].Rows.Count;

                    grdPurchaseTypeAccountDefination.DataBind();

                    if (grdPurchaseTypeAccountDefination.Items.Count != 0)
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Update_Single_Row_In_Dataset

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_Acc_MPurchaseAccountDefination_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdPurchaseTypeAccountDefination_Delete] = false;
                                DataSet_Row[pconst_grdPurchaseTypeAccountDefination_PurchaseTypeAccountDefinationID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].Rows.Add(DataSet_Row);
                                Session["FI_Acc_MPurchaseAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdPurchaseTypeAccountDefination_Edit] = true;
                                Session["FI_Acc_MPurchaseAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPurchaseTypeAccountDefination.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_Acc_MPurchaseAccountDefination_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].Rows[(grdPurchaseTypeAccountDefination.CurrentPageIndex * grdPurchaseTypeAccountDefination.PageSize) + e.Item.ItemIndex][pconst_grdPurchaseTypeAccountDefination_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].Rows[(grdPurchaseTypeAccountDefination.CurrentPageIndex * grdPurchaseTypeAccountDefination.PageSize) + e.Item.ItemIndex][pconst_grdPurchaseTypeAccountDefination_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail].Rows[(grdPurchaseTypeAccountDefination.CurrentPageIndex * grdPurchaseTypeAccountDefination.PageSize) + e.Item.ItemIndex][pconst_grdPurchaseTypeAccountDefination_Delete].ToString()));
                    Session["FI_Acc_MPurchaseAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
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
        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MPurchaseAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                //Grid New Code
                ViewState["PurchaseTypeAccountDefinationID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PurchaseAccountDefination].Rows[pvarDataSet_RowCounter]["PurchaseTypeAccountDefinationID"];
                //Grid New Code

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet((int)ViewState["PurchaseTypeAccountDefinationID"]);
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PurchaseAccountDefination].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PurchaseAccountDefination].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PurchaseAccountDefination].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PurchaseAccountDefination].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();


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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PurchaseAccountDefination].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPurchaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.PurchaseTypeAcountDefination, false, true);
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {

                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                ViewState["ScreenInEditMode"] = false;

                Session["FI_Acc_MPurchaseAccountDefination_DataAdapter"] = null;
                Session["FI_Acc_MPurchaseAccountDefination_DataSet"] = null;

                //Grid New Code
                ViewState["PurchaseTypeAccountDefinationID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Fill_Combo();
                //Grid New Code
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PurchaseTypeAccountDefinationID"]));
                hdfSearchComponent.Value = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination, hlnkHelp);

                    Fill_Combo();
                    //Grid New Code
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue));
                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPurchaseTypeAccountDefination, null);
                    //Grid New Code
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;
                }
            }

        }
        protected void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {

            Set_Grid_Value_From_DataSet((Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue)));
            Set_Operation_Button();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            ////Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Finance.FI_ACC_MPurchaseAccountDefination_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination, objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue), objLogin_Information.LoginUserID, (Session["FI_Acc_MPurchaseAccountDefination_Detail"] as DataSet));

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {

                            //Grid New Code
                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue));
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);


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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    }
                    finally
                    {
                        objWS_Finance = null;
                    }
                }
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
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                int varError_Number = 0;
                int varPurchaseAccountDefinationID = 0;
                try
                {

                    //*** Screen wise changes for parameter
                    varError_Number = objWS_Finance.FI_ACC_MPurchaseAccountDefination_Delete(Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue), varPurchaseAccountDefinationID);

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue));
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);

                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                }
                finally
                {
                    objWS_Finance = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }
        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdPurchaseTypeAccountDefination_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdPurchaseTypeAccountDefination.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPurchaseTypeAccountDefination, (Session["FI_Acc_MPurchaseAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_PurchaseAccountDefinationDetail], pconst_grdPurchaseTypeAccountDefination_Edit, pconst_grdPurchaseTypeAccountDefination_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdPurchaseTypeAccountDefination_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPurchaseTypeAccountDefination.DataSource = (DataSet)Session["FI_Acc_MPurchaseAccountDefination_Detail"];
            }
        }
        protected void grdPurchaseTypeAccountDefination_ItemCreated(object source, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPurchaseAccountDefinationInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPurchaseTypeAccountDefination.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPurchaseTypeAccountDefination.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPurchaseTypeAccountDefination_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPurchaseTypeAccountDefination.ID);
                }
            }
        }
        protected void grdPurchaseTypeAccountDefination_ItemDataBound(object source, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPurchaseTypeAccountDefination, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPurchaseTypeAccountDefination, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPurchaseTypeAccountDefination, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox), (item[pconst_grdPurchaseTypeAccountDefination_EffectiveTo].Controls[0] as RadDatePicker));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPurchaseTypeAccountDefination, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox), (item[pconst_grdPurchaseTypeAccountDefination_EffectiveTo].Controls[0] as RadDatePicker));
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }
        protected void grdPurchaseTypeAccountDefination_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["FI_Acc_MPurchaseAccountDefination_Detail"] = null;
                Session["FI_Acc_MPurchaseAccountDefination_Detail"] = (Session["FI_Acc_MPurchaseAccountDefination_Detail_Original"] as DataSet).Copy();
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
                    if (cmbPurchaseType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    }

                    if (grdPurchaseTypeAccountDefination.EditItems.Count != 0 || grdPurchaseTypeAccountDefination.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPurchaseTypeAccountDefination, varItemIndex, pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPurchaseTypeAccountDefination, varItemIndex, pconst_grdPurchaseTypeAccountDefination_ChartOfAccount);
                    }
                }

                if (varColumnUniqueName == pconst_grdPurchaseTypeAccountDefination_CurrencyID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPurchaseTypeAccountDefination, varItemIndex, pconst_grdPurchaseTypeAccountDefination_CurrencyID);
                }
                if (varColumnUniqueName == pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPurchaseTypeAccountDefination, varItemIndex, pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode);
                }
                if (varColumnUniqueName == pconst_grdPurchaseTypeAccountDefination_EffectiveFrom)
                {
                    ajxmngr.Alert((Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPurchaseTypeAccountDefination, varItemIndex, pconst_grdPurchaseTypeAccountDefination_EffectiveFrom);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }
        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            if ((varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_CurrencyID].Controls[0] as RadComboBox));
            }
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            if (varChartOfAccountID != 0)
            {
                if (Convert.ToInt16(cmbPurchaseType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination_Asset))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, varChartOfAccountID, 0, true, Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.ASSET), 0, 0);
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, varChartOfAccountID, 0, true, Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.EXPENSES), 0, 0);
                }

                (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_EffectiveFrom].Controls[0] as RadDatePicker));
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_ACC_MPurchaseAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPurchaseAccountDefinationInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPurchaseAccountDefinationInformation_Row"];
                    txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPurchaseAccountDefination);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {
                                        if (varSearchComponent_Grid[2] == grdPurchaseTypeAccountDefination.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPurchaseAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccountCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_ChartOfAccount].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_CurrencyID].Controls[0] as RadComboBox));
                                                }
                                            }
                                            Session["grdPurchaseAccountDefinationInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdPurchaseTypeAccountDefination.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPurchaseAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPurchaseTypeAccountDefination_EffectiveFrom].Controls[0] as RadDatePicker));
                                                }
                                            }
                                            Session["grdPurchaseAccountDefinationInformation_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}
