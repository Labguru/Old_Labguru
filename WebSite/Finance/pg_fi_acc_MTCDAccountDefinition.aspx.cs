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
using System.Collections;


namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_MTCDAccountDefinition : System.Web.UI.Page
    {
        //*** Replace FI_ACC_MTCDAccountDefination With the your table name
        //*** Replace WS_Finance With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TCDAccountDefination = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;

        int pvarDataSet_RowCounter;

        ///Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAccountDefinationInformation_Edit = "Edit";
        const string pconst_grdAccountDefinationInformation_Delete = "Delete";
        const string pconst_grdAccountDefinationInformation_TCDAccountDefinationDetailID = "TCDAccountDefinationDetailID";
        const string pconst_grdAccountDefinationInformation_TCDAccountDefinationID = "TCDAccountDefinationID";
        const string pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID = "AccountDefinationUsageTypeID#";
        const string pconst_grdAccountDefinationInformation_AccountDefinationUsageType = "AccountDefinationUsageType";
        const string pconst_grdAccountDefinationInformation_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdAccountDefinationInformation_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdAccountDefinationInformation_ChartOfAccount = "ChartOfAccount$";

        const string pconst_grdAccountDefinationInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdAccountDefinationInformation_Currency = "Currency@";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountDefinationInformation_CreditDebitID = "CreditDebitID";
        const string pconst_grdAccountDefinationInformation_CreditDebit = "CreditDebit";
        const string pconst_grdAccountDefinationInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAccountDefinationInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdAccountDefinationInformation_Createdby = "Createdby";
        const string pconst_grdAccountDefinationInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountDefinationInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountDefinationInformation_ModificationDate = "ModificationDate";
        const string pconst_grdAccountDefinationInformation_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdAccountDefinationInformation_OdooID = "OdooID#";
        const string pconst_grdAccountDefinationInformation_OdooText = "OdooText";

        const int pconst_grdAccountDefinationInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountDefinationInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountDefinationInformation_ColIndex_TCDAccountDefinationDetailID = 2;
        const int pconst_grdAccountDefinationInformation_ColIndex_TCDAccountDefinationID = 3;
        const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID = 4;
        const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageType = 5;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID = 6;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountCode = 7;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccount = 8;

        const int pconst_grdAccountDefinationInformation_ColIndex_OrganizationUnitID = 9;

        const int pconst_grdAccountDefinationInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdAccountDefinationInformation_ColIndex_Currency = 11;


        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID = 12;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountCode = 13;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount = 14;

        const int pconst_grdAccountDefinationInformation_ColIndex_CreditDebitID = 15;
        const int pconst_grdAccountDefinationInformation_ColIndex_CreditDebit = 16;
    
      
        const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom = 17;
        const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo = 18;
        const int pconst_grdAccountDefinationInformation_ColIndex_OdooID = 19;
        const int pconst_grdAccountDefinationInformation_ColIndex_OdooText = 20;
        const int pconst_grdAccountDefinationInformation_ColIndex_Createdby = 21;
        const int pconst_grdAccountDefinationInformation_ColIndex_CreationDate = 22;
        const int pconst_grdAccountDefinationInformation_ColIndex_ModifyBy = 23;
        const int pconst_grdAccountDefinationInformation_ColIndex_ModificationDate = 24; 

        //const int pconst_grdAccountDefinationInformation_ColIndex_Edit = 0;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Delete = 1;
        //const int pconst_grdAccountDefinationInformation_ColIndex_TCDAccountDefinationDetailID = 2;
        //const int pconst_grdAccountDefinationInformation_ColIndex_TCDAccountDefinationID = 3;
        //const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID = 4;
        //const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageType = 5;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID = 6;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountCode = 7;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccount = 8;

        //const int pconst_grdAccountDefinationInformation_ColIndex_OrganizationUnitID = 9;


        //const int pconst_grdAccountDefinationInformation_ColIndex_CurrencyID = 10;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Currency = 11;


        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID = 12;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountCode = 13;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount = 14;

        //const int pconst_grdAccountDefinationInformation_ColIndex_CreditDebitID = 15;
        //const int pconst_grdAccountDefinationInformation_ColIndex_CreditDebit = 16;


        //const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom = 17;
        //const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo = 18;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Createdby = 19;
        //const int pconst_grdAccountDefinationInformation_ColIndex_CreationDate = 20;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ModifyBy = 21;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ModificationDate = 22;
        //const int pconst_grdAccountDefinationInformation_ColIndex_OdooID = 23;
        //const int pconst_grdAccountDefinationInformation_ColIndex_OdooText = 24;
        ///Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, txtTCDCode, txtTCDCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, hlnkHelp);
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                if ((grdAccountDefinationInformation.EditItems.Count != 0) || (grdAccountDefinationInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Tables[0], pconst_grdAccountDefinationInformation_GeneralLedgerAccountID, pconst_grdAccountDefinationInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MTCDAccountDefination_Detail"];
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]) ==0)
                    {
                        ajxmngr.Alert("Please Select Organization Unit");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformation, i, pconst_grdAccountDefinationInformation_OrganizationUnitID, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAccountDefinationInformation, (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_TCDAccountDefination], pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom, pconst_grdAccountDefinationInformation_EffectiveFrom, pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo, pconst_grdAccountDefinationInformation_EffectiveTo, pconst_grdAccountDefinationInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID, pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformation_ColIndex_OrganizationUnitID, pconst_grdAccountDefinationInformation_ColIndex_CreditDebitID, pconst_grdAccountDefinationInformation_ColIndex_CurrencyID,pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID,pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAccountDefinationInformation, (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAccountDefinationInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID,pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformation_ColIndex_OrganizationUnitID, pconst_grdAccountDefinationInformation_ColIndex_CurrencyID,pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID,pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


            }
            catch(Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTCDAccountDefinationID, bool varFromPageLoad)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformation);
                if (varTCDAccountDefinationID == 0 && varFromPageLoad == true)
                {
                    Session["FI_ACC_MTCDAccountDefination_Detail"] = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDefinationInformation);
                    Session["FI_ACC_MTCDAccountDefination_Detail_Original"] = (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Copy();
                }
                else if (varTCDAccountDefinationID == 0 && varFromPageLoad == false)
                {
                    (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MTCDAccountDefination_Detail_Original"] = (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_MTCDAccountDefination_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, varTCDAccountDefinationID, objLogin_Information.LoginCompanyChartOfAccountID);

                    Session["FI_ACC_MTCDAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MTCDAccountDefination_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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

        #region Set_Grid_Value_From_DataSet //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varTCDAccountDefinationID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varTCDAccountDefinationID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAccountDefinationInformation.DataSource = (DataSet)Session["FI_ACC_MTCDAccountDefination_Detail"];
                    grdAccountDefinationInformation.VirtualItemCount = (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdAccountDefinationInformation.CurrentPageIndex = 0;
                    grdAccountDefinationInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MTCDAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                //Grid New Code
                ViewState["TCDAccountDefinationID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCDAccountDefinationID"];
                //Grid New Code
                hdfParentTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["ParentTCDID"].ToString();
                txtTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCDCode"].ToString();
                txtTCD.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCD"].ToString();
                //*** Screen wise changes

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet((int)ViewState["TCDAccountDefinationID"], false);
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MTCDAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["ParentTCDID"] = Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCDCode"] = txtTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCD"] = txtTCD.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_ACC_MTCDAccountDefination_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(bool varFromClear)
        {
            try
            {
                //*** Screen wise changes

                if (varFromClear == true)
                {
                    hdfParentTCDID.Value = "";
                    txtTCDCode.Text = "";
                    txtTCD.Text = "";
                }
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_ACC_MTCDAccountDefination_DataAdapter"] = null;
                Session["FI_ACC_MTCDAccountDefination_DataSet"] = null;

                //Grid New Code
                ViewState["TCDAccountDefinationID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet((int)ViewState["TCDAccountDefinationID"], true);
                hdfSearchComponent.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["TCDAccountDefinationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    //multilanguage
                    Set_Grid_Value_From_DataSet((int)ViewState["TCDAccountDefinationID"], true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformation, null);
                    //Grid New Code

                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    //string varTCDAccountDefinationCode;
                    int varTCDAccountDefinationID;
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_ACC_MTCDAccountDefination_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters

                            varError_Number = objWS_Finance.FI_ACC_MTCDAccountDefination_Update(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCDAccountDefinationID"].ToString()), Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value), objLogin_Information.LoginUserID, (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet));
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    //Grid New Code
                                    //$$$ If update suceesful then search for detail information again.
                                    Set_Grid_Value_From_DataSet((int)ViewState["TCDAccountDefinationID"], false);
                                    //Grid New Code
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control(false);
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_ACC_MTCDAccountDefination_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet), out varTCDAccountDefinationID);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                            }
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                    }
                    finally
                    {
                        objWS_Finance = null;
                    }
                }
            }
        }

        protected void Search_Click()
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Finance.FI_ACC_MTCDAccountDefination_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_ACC_MTCDAccountDefination_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_MTCDAccountDefination_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control(false);
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
            }
            finally
            {
                objWS_Finance = null;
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
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MTCDAccountDefination_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows.Count;

                    int varDeletedTCDAccountDefinationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows[pvarDataSet_RowCounter]["TCDAccountDefinationID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Finance.FI_ACC_MTCDAccountDefination_Delete(varDeletedTCDAccountDefinationID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_ACC_MTCDAccountDefination_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control(false);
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

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                }
                finally
                {
                    objWS_Finance = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(true);
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
            }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_MTCDAccountDefination_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_ACC_MTCDAccountDefination_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCDAccountDefination].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(false);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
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
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control(false);
                Set_Operation_Button();
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdAccountDefinationInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAccountDefinationInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountDefinationInformation, (Session["FI_ACC_MTCDAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_TCDAccountDefination], pconst_grdAccountDefinationInformation_Edit, pconst_grdAccountDefinationInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdAccountDefinationInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountDefinationInformation.DataSource = ((DataSet)Session["FI_ACC_MTCDAccountDefination_Detail"]);
            }
        }

        protected void grdAccountDefinationInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                (item[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                (item[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode;
                (item[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount;
                (item[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformation_EffectiveTo].Controls[0] as RadDatePicker));
            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdAccountDefinationInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAccountDefinationInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbUsage_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCreditDebit_SelectedIndexChanged);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                }
            }
        }

        protected void grdAccountDefinationInformation_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["FI_ACC_MTCDAccountDefination_Detail"] = null;
                Session["FI_ACC_MTCDAccountDefination_Detail"] = (Session["FI_ACC_MTCDAccountDefination_Detail_Original"] as DataSet).Copy();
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
                    else
                    {
                        ViewState["SetReadOnlyColumn_FI_ACC_MTCDAccountDefination"] = true;
                        grdAccountDefinationInformation.Rebind();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (Convert.ToInt32(hdfParentTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentTCDID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                        e.Canceled = true;
                    }

                    if ((grdAccountDefinationInformation.EditItems.Count != 0) || (grdAccountDefinationInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdAccountDefinationInformation.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MTCDAccountDefination_Detail"];
                Session["FI_ACC_MTCDAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_ChartOfAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccountCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccount);
                    }
                }

                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_OrganizationUnitID)
                {
                    ajxmngr.Alert("Please Select Organization Unit.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_OrganizationUnitID);
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_CurrencyID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_CurrencyID);
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccount);
                    }
                }
                //if (varColumnUniqueName == pconst_grdAccountDefinationInformation_CreditDebitID)
                //{
                //    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_CreditDebitID);
                //}
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_EffectiveFrom);

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MTCDAccountDefination_Detail"];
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
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdAccountDefinationInformation_Delete] = false;
                            DataSet_Row[pconst_grdAccountDefinationInformation_TCDAccountDefinationDetailID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["FI_ACC_MTCDAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                            grdAccountDefinationInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdAccountDefinationInformation_Edit] = true;
                            Session["FI_ACC_MTCDAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                        }

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountDefinationInformation.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MTCDAccountDefination_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString()));
                    Session["FI_ACC_MTCDAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                }
            }
        }


        protected void cmbUsage_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
            }
        }

        protected void cmbCreditDebit_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox));
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                && ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != ""))
            //&& (Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue) != 0) )
            {
                if (Convert.ToByte(hdfTCDAppliedOnID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTCDAppliedOnID.Value) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
                {
                    if ((Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase)) )
                    {

                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow,
                            BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            objLogin_Information.LoginCompanyID,
                            (sender as TextBox).Text,
                            Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text),
                            BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable,
                            /*true,
                            Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DUT_AND_TAX),
                            Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.IND_INCOME),
                            Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DI_INCOME)*/
                            false,
                            0,
                            0,
                            0
                            );
                    }
                    //else if ((Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase)) && (Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)))
                    //{
                    //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow,
                    //        BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                    //        objLogin_Information.OrganizationLanguageID,
                    //        objLogin_Information.LoginLanguageID,
                    //        objLogin_Information.LoginCompanyID,
                    //        (sender as TextBox).Text,
                    //        Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text),
                    //         BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable,
                    //        /*true,
                    //        Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DUT_AND_TAX),
                    //        Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DI_EXPEN),
                    //        Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.IND_EXPENCE)*/
                    //         false,
                    //        0,
                    //        0,
                    //        0
                    //        );
                    //}
                    else if ((Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales)))
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow,
                            BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            objLogin_Information.LoginCompanyID,
                            (sender as TextBox).Text,
                            Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text),
                            BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Receivable,
                            /*true,
                            Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DUT_AND_TAX),
                            Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.IND_INCOME),
                            Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DI_INCOME)*/
                             false,
                            0,
                            0,
                            0
                            );
                    }
                    //else if ((Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales)) && (Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)))
                    //{
                    //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow,
                    //         BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                    //         objLogin_Information.OrganizationLanguageID,
                    //         objLogin_Information.LoginLanguageID,
                    //         objLogin_Information.LoginCompanyID,
                    //         (sender as TextBox).Text,
                    //         Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text),
                    //         BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Receivable,
                    //        /* true,
                    //         Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DUT_AND_TAX),
                    //         Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DI_EXPEN),
                    //         Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.IND_EXPENCE)*/
                    //         false,
                    //         0,
                    //         0,
                    //         0
                    //         );
                    //}
                    else
                    {
                        My_DataRow = null;
                    }
                    if (My_DataRow != null)
                    {
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    }
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow,
                        BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginCompanyID,
                        (sender as TextBox).Text,
                        Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text),
                        BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable,
                        /*true,
                        Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DUT_AND_TAX),
                        Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.IND_INCOME),
                        Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DI_INCOME)*/
                        false,
                        0,
                        0,
                        0
                        );

                    if (My_DataRow != null)
                    {
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    }
                }
            }
            else
            {
                if (Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox));
                }
                else if ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox));
                }
                //else if (Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue) == 0)
                //{
                //    ajxmngr.Alert((Session["FI_ACC_MTCDAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CurrencyID].Controls[0] as RadComboBox));
                //}
            }

            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void dsUsageAccountType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype, (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination, objLogin_Information.LoginLanguageID, true);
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                    txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTCDCode_TextChanged(sender, e);
        }

        protected void txtTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, txtTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTCDCode.ID, out My_DataRow,
                //BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, "", txtTCDCode.Text.Trim(), 0, 0, false, 0, 0, 0, "", true, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh), 0, 0);
                 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), 0, 0, "", txtTCDCode.Text, 0, 0, false, 0, 0, 0, 0, "", false, true, 0);

            ViewState["ImageButtonClicked"] = false;

            hdfParentTCDID.Value = My_DataRow["ParentTCDID"].ToString();
            txtTCDCode.Text = My_DataRow["Code"].ToString();
            txtTCD.Text = My_DataRow["Description"].ToString();
            hdfTCDAppliedOnID.Value = My_DataRow["TCDAppliedOnID"].ToString();

            Search_Click();
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition);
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
                                #region cases
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:

                                    if (varSearchComponent[2].ToString() == txtTCDCode.ID.ToString())
                                    {
                                        varControlArrayList.Add(hdfParentTCDID);
                                        varControlArrayList.Add(txtTCDCode);
                                        varControlArrayList.Add(txtTCD);
                                        varControlArrayList.Add(hdfTCDAppliedOnID);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                        if (hdfParentTCDID.Value != "")
                                        {
                                            Search_Click();
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTCDCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {
                                        if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_ChartOfAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CreditDebitID].Controls[0] as RadComboBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdAccountDefinationInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_EffectiveFrom].Controls[0] as RadDatePicker));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdAccountDefinationInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDefinationInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_EffectiveFrom].Controls[0] as RadComboBox));

                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdAccountDefinationInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                #endregion
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void dsOrganizationUnit_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.OrganizationLanguageID,
                 objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
        }
        //protected void dsOdoo_Init(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.OrganizationLanguageID,
        //         objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
        //    //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
        //}
    }
}
