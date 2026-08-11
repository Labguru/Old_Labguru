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

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MExpenseType : System.Web.UI.Page
    {
        //WS_MetaCube.WS_Account objWS_Account;
        //int pvarDataSet_RowCounter;

        //*** Replace WS_Account With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_Acc_MExpenseType = 0;
        const byte pconstDataSet_Table_FI_acc_mexpensetypedetail = 0;

        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdExpenseTypeDetail_Edit = "Edit";
        const string pconst_grdExpenseTypeDetail_Delete = "Delete";
        const string pconst_grdExpenseTypeDetail_ExpenseTypeDetailID = "ExpenseTypeDetailID";
        const string pconst_grdExpenseTypeDetail_ExpenseTypeID = "ExpenseTypeID";
        const string pconst_grdExpenseTypeDetail_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode = "GeneralLedgerAccountCode#";
        const string pconst_grdExpenseTypeDetail_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdExpenseTypeDetail_Remark = "Remark";
        const string pconst_grdExpenseTypeDetail_Remark1 = "Remark1";
        const string pconst_grdExpenseTypeDetail_Createdby = "Createdby";
        const string pconst_grdExpenseTypeDetail_CreationDate = "CreationDate";
        const string pconst_grdExpenseTypeDetail_ModifyBy = "ModifyBy";
        const string pconst_grdExpenseTypeDetail_ModificationDate = "ModificationDate";
        const string pconst_grdExpenseTypeDetail_GeneralLedgerAccountCd = "GeneralLedgerAccountCode";

        const int pconst_grdExpenseTypeDetail_ColIndex_Edit = 0;
        const int pconst_grdExpenseTypeDetail_ColIndex_Delete = 1;
        const int pconst_grdExpenseTypeDetail_ColIndex_ExpenseTypeDetailID = 2;
        const int pconst_grdExpenseTypeDetail_ColIndex_ExpenseTypeID = 3;
        const int pconst_grdExpenseTypeDetail_ColIndex_GeneralLedgerAccountID = 4;
        const int pconst_grdExpenseTypeDetail_ColIndex_GeneralLedgerAccountCode = 5;
        const int pconst_grdExpenseTypeDetail_ColIndex_GeneralLedgerAccount = 6;
        const int pconst_grdExpenseTypeDetail_ColIndex_Remark = 7;
        const int pconst_grdExpenseTypeDetail_ColIndex_Remark1 = 8;
        const int pconst_grdExpenseTypeDetail_ColIndex_Createdby = 9;
        const int pconst_grdExpenseTypeDetail_ColIndex_CreationDate = 10;
        const int pconst_grdExpenseTypeDetail_ColIndex_ModifyBy = 11;
        const int pconst_grdExpenseTypeDetail_ColIndex_ModificationDate = 12;

        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                ////$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvCode.Enabled = false;
                }
                else
                {
                    rqfvCode.Enabled = true;
                }
                ////*** Screen wise changes
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_Acc_MExpenseType_DataSet"] == null ? null : (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["ExpenseTypeID"] = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["ExpenseTypeID"].ToString();
                txtCode.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtCode.Focus();
                ViewState["SetReadOnlyColumn"] = true;

                lblCreatedBy.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count.ToString();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ExpenseTypeID"]), false);
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdExpenseTypeDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MExpenseType_Detail"] as DataSet).Tables[0], pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode, pconst_grdExpenseTypeDetail_Delete, false) == false)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdExpenseTypeDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdExpenseTypeDetail, (Session["FI_Acc_MExpenseType_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdExpenseTypeDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdExpenseTypeDetail_ColIndex_GeneralLedgerAccountCode) == false)
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdExpenseTypeDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MExpenseType_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                Session["FI_Acc_MExpenseType_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varExpenseTypeID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varExpenseTypeID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdExpenseTypeDetail.DataSource = (DataSet)Session["FI_ACC_MExpenseType_Detail"];
                    grdExpenseTypeDetail.VirtualItemCount = (Session["FI_ACC_MExpenseType_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdExpenseTypeDetail.CurrentPageIndex = 0;
                    grdExpenseTypeDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varExpenseTypeID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdExpenseTypeDetail);
                if (varExpenseTypeID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdExpenseTypeDetail);
                    Session["FI_ACC_MExpenseType_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_ACC_MExpenseType_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varExpenseTypeID == 0 && varFromClearScreen == false)
                {
                    (Session["FI_ACC_MExpenseType_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MExpenseType_Detail_Original"] = (Session["FI_ACC_MExpenseType_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_Acc_MExpenseType_Search_Detail_Information(0, varExpenseTypeID);

                    Session["FI_ACC_MExpenseType_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MExpenseType_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MExpenseType_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdExpenseTypeDetail_Delete] = false;
                                DataSet_Row[pconst_grdExpenseTypeDetail_ExpenseTypeDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows.Add(DataSet_Row);

                                Session["FI_ACC_MExpenseType_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdExpenseTypeDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdExpenseTypeDetail_Edit] = true;
                                Session["FI_ACC_MExpenseType_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdExpenseTypeDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MExpenseType_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows[e.Item.ItemIndex][pconst_grdExpenseTypeDetail_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows[e.Item.ItemIndex][pconst_grdExpenseTypeDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows[e.Item.ItemIndex][pconst_grdExpenseTypeDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail].Rows[e.Item.ItemIndex][pconst_grdExpenseTypeDetail_Delete].ToString()));
                    Session["FI_ACC_MExpenseType_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdExpenseTypeDetail_GeneralLedgerAccountID)
                {
                    BL_Common.Error_Message.ShowAlert((Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExpenseTypeDetail, -1, pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                //Grid New Code
                ViewState["ExpenseTypeID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvCode.Enabled = false;
                }
                else
                {
                    rqfvCode.Enabled = true;
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_Acc_MExpenseType_DataAdapter"] = null;
                Session["FI_Acc_MExpenseType_DataSet"] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ExpenseTypeID"]), false);
                txtCode.Focus();
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void grdExpenseTypeDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdExpenseTypeDetail.DataSource = (DataSet)Session["FI_ACC_MExpenseType_Detail"];
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] = null;
                Session["FI_Acc_MExpenseType_DataAdapter"] = null;
                Session["FI_Acc_MExpenseType_DataSet"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
            }
        }

        protected void imgbtnCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_Acc_MExpenseType_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType, hlnkHelp);
                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        btnLanguage.Visible = false;
                    }
                    else
                    {
                        btnLanguage.Visible = true;
                    }
                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;
                        txtDescription.Focus();
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                        txtCode.Focus();
                    }
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ExpenseTypeID"] = 0;
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet((int)ViewState["ExpenseTypeID"], true);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdExpenseTypeDetail.Columns[pconst_grdExpenseTypeDetail_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdExpenseTypeDetail.Columns[pconst_grdExpenseTypeDetail_ColIndex_Remark1].Visible = false;
                    }
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                string varExpenseTypeCode;
                int varError_Number = 0;

                try
                {
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Account.FI_Acc_MExpenseType_Update(
                        Convert.ToInt32((Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["ExpenseTypeID"].ToString()),
                        txtCode.Text.Trim(), txtDescription.Text.Trim(), (Session["FI_ACC_MExpenseType_Detail"] as DataSet));

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            if (Update_Into_DataSet() == true)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ExpenseTypeID"]), false);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            //$$$ If update into dataset is not sucessful
                            else
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();

                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                        //$$$ If update into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                    }

                    //$$$ If Screen is in insert mode then insert record
                    else
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Account.FI_Acc_MExpenseType_Insert(
                           txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], (Session["FI_ACC_MExpenseType_Detail"] as DataSet),
                            out varExpenseTypeCode);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varExpenseTypeCode;
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                        }
                    }
                }
                catch
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_Acc_MExpenseType_Search(
                        0, txtCode.Text.Trim(), txtDescription.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_Acc_MExpenseType_Search(
                        0, txtCode.Text.Trim(), txtDescription.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_Acc_MExpenseType_DataSet"] = Sql_MyDataSet;
                    Session["FI_Acc_MExpenseType_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }

            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_Acc_MExpenseType_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count;

                    int varDeletedExpenseTypeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows[pvarDataSet_RowCounter]["ExpenseTypeID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_Acc_MExpenseType_Delete(varDeletedExpenseTypeID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_Acc_MExpenseType_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_Acc_MExpenseType_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_Acc_MExpenseType_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }

            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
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
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["FI_Acc_MExpenseType_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MExpenseType].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            if (varSearchComponent.Length > 1)
            {
                switch (Convert.ToInt16(varSearchComponent[1]))
                {
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MExpenseType:
                        {
                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                            {
                                varControlArrayList.Add(txtCode);
                                varControlArrayList.Add(txtDescription);

                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                {
                                    ViewState["Search_From_TextChange"] = true;
                                    btnSearch_Click(sender, e);
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                        {
                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                            if (varSearchComponent_Grid[2] == grdExpenseTypeDetail.ID)
                            {
                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdExpenseTypeDetail_Row"];
                                if (varSearchComponent[2].ToString() == pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode)
                                {
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox);
                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_UOMCode].Controls[0] as TextBox);
                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_UOM].Controls[0] as TextBox);
                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_UOMID].Controls[0] as RadNumericTextBox);
                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    hdfSearchComponent.Value = "";
                                }
                                Session["grdExpenseTypeDetail_Row"] = null;
                            }
                        }
                        break;
                }
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void grdExpenseTypeDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_ACC_MExpenseType_Detail"] = null;
                Session["FI_ACC_MExpenseType_Detail"] = (Session["FI_ACC_MExpenseType_Detail_Original"] as DataSet).Copy();
                ViewState["MExpenseType_Detail_SerialNo"] = 0;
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdExpenseTypeDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }

            }
        }

        protected void grdExpenseTypeDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdExpenseTypeDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdExpenseTypeDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdExpenseTypeDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
            }
        }

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //SqlDataAdapter My_SqlDataAdapter;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //if ((sender as TextBox).Text != "")
            //{
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdExpenseTypeDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdExpenseTypeDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            //    (varGridEditableItem[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            //    (varGridEditableItem[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            //}
        }

        protected void grdExpenseTypeDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdExpenseTypeDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdExpenseTypeDetail);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    grdExpenseTypeDetail.Columns[pconst_grdExpenseTypeDetail_ColIndex_Remark].UniqueName = pconst_grdExpenseTypeDetail_Remark;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdExpenseTypeDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdExpenseTypeDetail_Remark].Controls[0] as TextBox));
                }
                else
                {
                    grdExpenseTypeDetail.Columns[pconst_grdExpenseTypeDetail_ColIndex_Remark1].UniqueName = pconst_grdExpenseTypeDetail_Remark1;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdExpenseTypeDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdExpenseTypeDetail_Remark1].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfFixedColumnText1.Value = pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdExpenseTypeDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdExpenseTypeDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdExpenseTypeDetail, (Session["FI_ACC_MExpenseType_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mexpensetypedetail], pconst_grdExpenseTypeDetail_Edit, pconst_grdExpenseTypeDetail_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdExpenseTypeDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdExpenseTypeDetail_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    }
                }
            }
        }
    }

}
