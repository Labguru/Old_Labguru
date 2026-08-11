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
using MetaCube;
using System.Collections;
using AjaxControlToolkit;

namespace DentaSoft.Finance
{
    public partial class pg_FI_ACC_MGeneralLedgerAccount_MISMapping : System.Web.UI.Page
    {
        //*** Replace   With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration


        const byte pconstDataSet_Table_ExpenseTypeAccountDefinationDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;


        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdMIS_Edit = "Edit";
        const string pconst_grdMIS_Delete = "Delete";
        const string pconst_grdMIS_MISMappingID = "MISMappingID";
        const string pconst_grdMIS_ExpenseledgerID = "ExpenseledgerID#";
        const string pconst_grdMIS_Expenseledger = "Expenseledger#";
        const string pconst_grdMIS_PayableledgerID = "PayableledgerID#";
        const string pconst_grdMIS_Payableledger = "Payableledger";
        const string pconst_grdMIS_Remarks = "Remarks";
        const string pconst_grdMIS_Createdby = "Createdby";
        const string pconst_grdMIS_CreationDate = "CreationDate";
        const string pconst_grdMIS_ModifyBy = "ModifyBy";
        const string pconst_grdMIS_ModificationDate = "ModificationDate";

        const int pconst_grdMIS_ColIndex_Edit = 0;
        const int pconst_grdMIS_ColIndex_Delete = 1;
        const int pconst_grdMIS_ColIndex_MISMappingID = 2;
        const int pconst_grdMIS_ColIndex_ExpenseledgerID = 3;
        const int pconst_grdMIS_ColIndex_Expenseledger = 4;
        const int pconst_grdMIS_ColIndex_PayableledgerID = 5;
        const int pconst_grdMIS_ColIndex_Payableledger = 6;
        const int pconst_grdMIS_ColIndex_Remarks = 7;
        const int pconst_grdMIS_ColIndex_Createdby = 8;
        const int pconst_grdMIS_ColIndex_CreationDate = 9;
        const int pconst_grdMIS_ColIndex_ModifyBy = 10;
        const int pconst_grdMIS_ColIndex_ModificationDate = 11;


        //Grid New Code

        #endregion



        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {

        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["FI_ACC_MGeneralLedgerAccount_MISMapping"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["FI_ACC_MGeneralLedgerAccount_MISMapping"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion




        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varExpenseTypeAccountDefinationID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (ViewState["MISMapping_Detail"] as DataSet).Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows.Clear();
                    ViewState["MISMapping_Detail_Original"] = (ViewState["MISMapping_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Finance.Search_Detail_Information();

                    ViewState["MISMapping_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MISMapping_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid()
        {
            DataSet SQL_My_DataSet;
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdMIS);
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMIS);
                ViewState["MISMapping_Detail"] = SQL_My_DataSet;
                grdMIS.DataSource = (DataSet)ViewState["MISMapping_Detail"];
                grdMIS.DataBind();
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }



        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varExpenseTypeAccountDefinationID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varExpenseTypeAccountDefinationID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdMIS.DataSource = (DataSet)ViewState["MISMapping_Detail"];
                    grdMIS.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_acc_MExpenseTypeAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                BL_Common.Grid_Common_Function.Clear_Grid(grdMIS);



                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping)] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["FI_acc_MExpenseTypeAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                Sql_MyDataSet.AcceptChanges();
                Session["FI_acc_MExpenseTypeAccountDefination_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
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






                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;



                Session["FI_acc_MExpenseTypeAccountDefination_DataAdapter"] = null;
                Session["FI_acc_MExpenseTypeAccountDefination_DataSet"] = null;
                ViewState["ExpenseTypeAccountDefinationID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Grid_Common_Function.Clear_Grid(grdMIS);
                Set_Grid_Value_From_DataSet((int)ViewState["ExpenseTypeAccountDefinationID"], true);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping)] = null;



            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);

            if (!Page.IsPostBack)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["FI_ACC_MGeneralLedgerAccount_MISMapping"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["ExpenseTypeAccountDefinationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;


                    Set_Grid();
                    Set_Grid_Value_From_DataSet(0, false);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMIS, null);

                    Set_Operation_Button();


                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdMIS, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdMIS, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MISMapping_Detail"] as DataSet).Tables[0], pconst_grdMIS_ColIndex_MISMappingID, pconst_grdMIS_ColIndex_Delete, false, pconst_grdMIS_ColIndex_ExpenseledgerID, pconst_grdMIS_ColIndex_PayableledgerID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMIS);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MISMapping_Detail"] as DataSet).Tables[0], pconst_grdMIS_ExpenseledgerID, pconst_grdMIS_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMIS);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion



        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Finance.Save_MIS_Information(ViewState["MISMapping_Detail"] as DataSet, objLogin_Information.LoginUserID);
                        Set_Grid_Value_From_DataSet(0, false);
                        //$$$ If insert into database is sucessful 
                        lblMessage.Text = ("Record saved successfully.");
                        ajxmngr.Alert("Record saved successfully.");
                    }
                    catch (Exception ex)
                    {

                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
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
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });


            }
        }




        protected void grdMIS_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdMIS.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdMIS, (ViewState["MISMapping_Detail"] as DataSet).Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail], pconst_grdMIS_Edit, pconst_grdMIS_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdMIS, pconst_grdMIS_CreationDate, pconst_grdMIS_ModificationDate);
        }

        //Grid New Code
        protected void grdMIS_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMIS.DataSource = (DataSet)ViewState["MISMapping_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdMIS_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMIS, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMIS, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdMIS, pconst_grdMIS_CreationDate, pconst_grdMIS_ModificationDate);
                (item[pconst_grdMIS_ExpenseledgerID].Controls[0] as RadComboBox).DropDownWidth = 300;
                (item[pconst_grdMIS_PayableledgerID].Controls[0] as RadComboBox).DropDownWidth = 300;

                //RadComboBox cmbCurrency = (item[pconst_grdMIS_CurrencyID].Controls[0] as RadComboBox);
                //if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                //} 
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdMIS, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdMIS_ExpenseledgerID].Controls[0] as RadComboBox), (item[pconst_grdMIS_Remarks].Controls[0] as TextBox));
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdMIS_ExpenseledgerID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["FI_ACC_MGeneralLedgerAccount_MISMapping"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdMIS_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;
                ((e.Item as GridEditableItem)[pconst_grdMIS_ExpenseledgerID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdMIS_ExpenseledgerID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;


                ((e.Item as GridEditableItem)[pconst_grdMIS_PayableledgerID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdMIS_PayableledgerID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
            }
        }

        //Grid New Code
        protected void grdMIS_ItemCommand(object source, GridCommandEventArgs e)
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
                ViewState["MISMapping_Detail"] = null;
                ViewState["MISMapping_Detail"] = (ViewState["MISMapping_Detail_Original"] as DataSet).Copy();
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
                    if (grdMIS.EditItems.Count != 0 || (grdMIS.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdMIS_ExpenseledgerID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMIS, varRowIndex, pconst_grdMIS_ExpenseledgerID, false);
                    ajxmngr.Alert("Please select Expense Ledger");
                }
                if (varColumnUniqueName == pconst_grdMIS_PayableledgerID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMIS, varRowIndex, pconst_grdMIS_PayableledgerID, false);
                    ajxmngr.Alert("Please select Payable Ledger");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MISMapping_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdMIS_Delete] = false;
                                DataSet_Row[pconst_grdMIS_MISMappingID] = 0;
                                if (Convert.ToInt32(DataSet_Row.ItemArray[3]) == Convert.ToInt32(DataSet_Row.ItemArray[5]))
                                {
                                    e.Canceled = true;
                                    ajxmngr.Alert("Expense Ledger Account and Payable Ledger Account Should not be same.");
                                    ViewState["MISMapping_Detail"] = SQL_MyDataSet_Detail_Information;
                                    return;
                                }
                                else
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows.Add(DataSet_Row);
                                }
                                ViewState["MISMapping_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdMIS.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows.Count;
                            }
                            else
                            {
                                if (Convert.ToInt32(DataSet_Row.ItemArray[3]) == Convert.ToInt32(DataSet_Row.ItemArray[5]))
                                {
                                    e.Canceled = true;
                                    ajxmngr.Alert("Expense Ledger Account and Payable Ledger Account Should not be same.");
                                    ViewState["MISMapping_Detail"] = SQL_MyDataSet_Detail_Information;
                                    return;
                                }
                                DataSet_Row[pconst_grdMIS_Edit] = true;
                                ViewState["MISMapping_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdMIS.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MISMapping_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows[e.Item.ItemIndex][pconst_grdMIS_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows[e.Item.ItemIndex][pconst_grdMIS_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ExpenseTypeAccountDefinationDetail].Rows[e.Item.ItemIndex][pconst_grdMIS_Delete].ToString()));
                    ViewState["MISMapping_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


        }


        int Other = (int)BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others;
        protected void dsExpenseledger_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsExpenseledger, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping, objLogin_Information.LoginCompanyChartOfAccountID, Other, 0, 0);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void dsPayableledger_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPayableledger, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping, objLogin_Information.LoginCompanyChartOfAccountID, Other, 0, 0);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


    }
}
