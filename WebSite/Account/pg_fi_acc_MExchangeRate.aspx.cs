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
    public partial class pg_fi_acc_MExchangeRate : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_acc_mexchangerate = 0;
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter =0 ;

        const string pconst_grdExchangerate_Edit = "Edit";
        const string pconst_grdExchangerate_Delete = "Delete";
        const string pconst_grdExchangerate_AsOnDate = "AsOnDate";
        const string pconst_grdExchangerate_FromCurrency = "FromCurrency#";
        const string pconst_grdExchangerate_FromCurrencyDesc = "FromCurrencyDesc";
        const string pconst_grdExchangerate_ToCurrency = "ToCurrency#";
        const string pconst_grdExchangerate_ToCurrencyDesc = "ToCurrencyDesc";
        const string pconst_grdExchangerate_ExchangeRate = "ExchangeRate#";
        const string pconst_grdExchangerate_TolerencePercentage = "TolerencePercentage";
        const string pconst_grdExchangerate_TolerenceLimit = "TolerenceLimit";
        const string pconst_grdExchangerate_Latest = "Latest";
        const string pconst_grdExchangerate_Createdby = "Createdby";
        const string pconst_grdExchangerate_CreationDate = "CreationDate";
        const string pconst_grdExchangerate_ModifyBy = "ModifyBy";
        const string pconst_grdExchangerate_ModificationDate = "ModificationDate";
        const string pconst_grdExchangerate_TolerencePercentage_Old = "TolerencePercentage_Old";
        const string pconst_grdExchangerate_TolerenceLimit_Old = "TolerenceLimit_Old";

        const int pconst_grdExchangerate_ColIndex_Edit = 0;
        const int pconst_grdExchangerate_ColIndex_Delete = 1;
        const int pconst_grdExchangerate_ColIndex_AsOnDate = 2;
        const int pconst_grdExchangerate_ColIndex_FromCurrency = 3;
        const int pconst_grdExchangerate_ColIndex_FromCurrencyDesc = 4;
        const int pconst_grdExchangerate_ColIndex_ToCurrency = 5;
        const int pconst_grdExchangerate_ColIndex_ToCurrencyDesc = 6;
        const int pconst_grdExchangerate_ColIndex_ExchangeRate = 7;
        const int pconst_grdExchangerate_ColIndex_TolerencePercentage = 8;
        const int pconst_grdExchangerate_ColIndex_TolerenceLimit = 9;
        const int pconst_grdExchangerate_ColIndex_Latest = 10;
        const int pconst_grdExchangerate_ColIndex_Createdby = 11;
        const int pconst_grdExchangerate_ColIndex_CreationDate = 12;
        const int pconst_grdExchangerate_ColIndex_ModifyBy = 13;
        const int pconst_grdExchangerate_ColIndex_ModificationDate = 14;
        const int pconst_grdExchangerate_ColIndex_TolerencePercentage_Old = 15;
        const int pconst_grdExchangerate_ColIndex_TolerenceLimit_Old = 16;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                rqfvEffectiveFromDate.ErrorMessage = (Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(DateTime varAsonDate, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varAsonDate, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdExchangerate.DataSource = (DataSet)Session["FI_acc_mexchangerate_DataSet"];
                    grdExchangerate.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExchangerate);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(DateTime varAsonDate, bool varFromClearScreen)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdExchangerate);

                if (varFromClearScreen == true)
                {
                    (Session["FI_acc_mexchangerate_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SearchResult = objWS_Account.FI_acc_mexchangerate_Search(Convert.ToDateTime(txtEffectiveFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFromDate.Text))), out Sql_MyDataSet, out SQL_MyDataAdapter);

                    Session["FI_acc_mexchangerate_DataSet"] = Sql_MyDataSet;
                    Session["FI_acc_mexchangerate_DataAdapter"] = SQL_MyDataAdapter;

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["ScreenInEditMode"] = true;
                        ViewState["Latest"] = Convert.ToBoolean((Session["FI_acc_mexchangerate_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows[pvarDataSet_RowCounter][pconst_grdExchangerate_Latest]);
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        ViewState["Latest"] = false;
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
            return returnVal;

        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_mexchangerate_DataSet"];
            try
            {
                if ((grdExchangerate.EditItems.Count != 0) || (grdExchangerate.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExchangerate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_acc_mexchangerate_DataSet"] as DataSet).Tables[0], pconst_grdExchangerate_FromCurrencyDesc, pconst_grdExchangerate_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExchangerate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdExchangerate, (Session["FI_acc_mexchangerate_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdExchangerate_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdExchangerate_ColIndex_FromCurrency, pconst_grdExchangerate_ColIndex_ToCurrency) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExchangerate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFromDate.Text)).Date > objLogin_Information.ServerDate.Date)
                {
                    ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_FromCurrency.Remove(pconst_grdExchangerate_FromCurrency.Length - 1)].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_FromCurrency.Remove(pconst_grdExchangerate_FromCurrency.Length - 1)].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_FromCurrency.Remove(pconst_grdExchangerate_FromCurrency.Length - 1)].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, i, pconst_grdExchangerate_FromCurrency, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_ToCurrency.Remove(pconst_grdExchangerate_ToCurrency.Length - 1)].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_ToCurrency.Remove(pconst_grdExchangerate_ToCurrency.Length - 1)].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_ToCurrency.Remove(pconst_grdExchangerate_ToCurrency.Length - 1)].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, i, pconst_grdExchangerate_ToCurrency, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_FromCurrency.Remove(pconst_grdExchangerate_FromCurrency.Length - 1)]) == Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_ToCurrency.Remove(pconst_grdExchangerate_ToCurrency.Length - 1)]))
                    {
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, i, pconst_grdExchangerate_FromCurrency, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_TolerenceLimit]) != 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdExchangerate_TolerencePercentage]) != 0)
                    {
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, i, pconst_grdExchangerate_TolerencePercentage, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                txtEffectiveFromDate.Text = "";
                ViewState["Latest"] = false;
                ViewState["ScreenInEditMode"] = false;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text == "" ?  objLogin_Information.NullDate.ToShortDateString() : txtEffectiveFromDate.Text)), true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnEffectiveFromDate);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void dtpEffectiveFromDate_OnSelectedDateChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Grid_Value_From_DataSet(Convert.ToDateTime(txtEffectiveFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtEffectiveFromDate.Text))), false);
            Set_Operation_Button();
            SetDeleteSaveButton();
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode, txtShortclosereasontypecode.ID, imgbtnShortclosereasontype.ID, "", 0, "");
            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            //}
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            //}
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.One, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate, txtEffectiveFromDate, txtEffectiveFromDate.ID, imgbtnEffectiveFromDate.ID, "", 0, "");
        }

        #endregion

        protected void imgbtnEffectiveFromDate_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            Open_ComponentSearch_DateWise();
            //dtpEffectiveFromDate_OnSelectedDateChanged(sender, e);
        }

        public void Open_ComponentSearch_DateWise()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate, txtEffectiveFromDate.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEffectiveFromDate.ID.ToString(), out MyDataRow);
            ViewState["ImageButtonClicked"] = false;
            //hdfCompanyID.Value = MyDataRow["ID"].ToString();
            if (MyDataRow["Transactiondate"].ToString() != "")
            {
                txtEffectiveFromDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, MyDataRow["Transactiondate"].ToString());
                Set_Grid_Value_From_DataSet(Convert.ToDateTime(txtEffectiveFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtEffectiveFromDate.Text))), false);
            }
            else
            {
                txtEffectiveFromDate.Text = "";
            }
            Set_Operation_Button();
            //txtCompany.Text = MyDataRow["Description"].ToString();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMExchangeRate);
                    
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate, hlnkHelp);
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ImageButtonClicked"] = false;
                    txtEffectiveFromDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objLogin_Information.ServerDate.ToShortDateString());
                    Set_Grid_Value_From_DataSet(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)), false);
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varError_Number = 0;
                    try
                    {
                        varError_Number = objWS_Account.FI_acc_mexchangerate_Save(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)),
                            Session["FI_acc_mexchangerate_DataSet"] as DataSet);

                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)), false);
                            SetDeleteSaveButton();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                        }

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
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

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            //aaaa
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void grdExchangerate_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //GridEditableItem item = (GridEditableItem)e.Item;
                //RadComboBox cmbFromCurrency = (item[pconst_grdExchangerate_FromCurrency].FindControl("cmbFromCurrency") as RadComboBox);
                //string varClassCode, varDescription;

                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFromCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                //varClassCode = (cmbFromCurrency.Items[cmbFromCurrency.SelectedIndex].FindControl("lblISOCode") as Label).Text;
                //varDescription = (cmbFromCurrency.Items[cmbFromCurrency.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //((e.Item as GridEditableItem)[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).Text = varDescription;

                //((e.Item as GridEditableItem)[pconst_grdExchangerate_FromCurrency].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdExchangerate_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged); ;

                ((e.Item as GridEditableItem)[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbFromCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdExchangerate_ToCurrency].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdExchangerate_ToCurrency].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbToCurrency_SelectedIndexChanged);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdExchangerate, pconst_grdExchangerate_ExchangeRate, pconst_grdExchangerate_TolerencePercentage, pconst_grdExchangerate_TolerenceLimit);
            }
        }
        protected void cmbFromCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {            
            //GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            //RadComboBox cmbFromCurrency = (varGridEditableItem[pconst_grdExchangerate_FromCurrency].FindControl("cmbFromCurrency") as RadComboBox);
            //string varDescription;
            
            //varDescription = (cmbFromCurrency.Items[cmbFromCurrency.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //((varGridEditableItem)[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).Text = varDescription;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();

            if (((varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox).SelectedValue) != "" &&
                ((varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox).SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, (sender as RadComboBox).SelectedValue.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdExchangerate_FromCurrency.ToString()), out My_DataRow, Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadComboBox).SelectedValue));
                (varGridEditableItem[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).Text = My_DataRow["description"].ToString();

                hdfSearchComponent.Value = "";                
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExchangerate_ToCurrency].Controls[0] as RadComboBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox));
            }
        }
        protected void cmbToCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            //RadComboBox cmbToCurrency = (varGridEditableItem[pconst_grdExchangerate_FromCurrency].FindControl("cmbToCurrency") as RadComboBox);
            //string varDescription;

            //varDescription = (cmbToCurrency.Items[cmbToCurrency.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //((varGridEditableItem)[pconst_grdExchangerate_ToCurrencyDesc].Controls[0] as TextBox).Text = varDescription;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();

            if (((varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox).SelectedValue) != "" &&
                ((varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox).SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, (sender as RadComboBox).SelectedValue.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdExchangerate_FromCurrency.ToString()), out My_DataRow, Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadComboBox).SelectedValue));
                (varGridEditableItem[pconst_grdExchangerate_ToCurrencyDesc].Controls[0] as TextBox).Text = My_DataRow["description"].ToString();

                hdfSearchComponent.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExchangerate_ExchangeRate].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdExchangerate_ToCurrencyDesc].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as TextBox));
            }
        }
        protected void grdExchangerate_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdExchangerate.DataSource = (DataSet)Session["FI_acc_mexchangerate_DataSet"];
            }
        }

        protected void grdExchangerate_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdExchangerate, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdExchangerate, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //RadComboBox cmbFromCurrency;
                //cmbFromCurrency = (item[pconst_grdExchangerate_FromCurrency].FindControl("cmbFromCurrency") as RadComboBox);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFromCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                //(cmbFromCurrency.Controls[0] as Label).Text = (item[pconst_grdExchangerate_FromCurrency].FindControl("cmbFromCurrency") as RadComboBox).Items[0].Text;


                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdExchangerate_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdExchangerate_TolerencePercentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Percentage);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdExchangerate_TolerenceLimit, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);

                (item[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdExchangerate_ToCurrencyDesc].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdExchangerate_ToCurrencyDesc].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdExchangerate_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdExchangerate_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdExchangerate_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdExchangerate_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdExchangerate,
                pconst_grdExchangerate_ExchangeRate,
                pconst_grdExchangerate_TolerencePercentage,
                pconst_grdExchangerate_TolerenceLimit,
                pconst_grdExchangerate_CreationDate,
                pconst_grdExchangerate_ModificationDate);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdExchangerate, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox), (item[pconst_grdExchangerate_TolerenceLimit].Controls[0] as TextBox));
            }

        }

        protected void grdExchangerate_PreRender(object source, EventArgs e)
        {           
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_mexchangerate_DataSet"];

                for (int i = 0; i < grdExchangerate.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdExchangerate, (Session["FI_acc_mexchangerate_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mexchangerate], pconst_grdExchangerate_Edit, pconst_grdExchangerate_Delete, i);
                   // (grdExchangerate.Items[i][pconst_grdExchangerate_FromCurrency].FindControl("cmbFromCurrency") as RadComboBox).SelectedValue = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows[i][pconst_grdExchangerate_FromCurrency].ToString();

                    //GridEditableItem varGridEditableItem = (grdExchangerate.Items[0]["cmbFromCurrency"].Controls[0] as RadComboBox).NamingContainer as GridEditableItem;

                    //RadComboBox cmbFromCurrency = (varGridEditableItem[pconst_grdExchangerate_FromCurrency].FindControl("cmbFromCurrency") as RadComboBox);
                    //string varDescription;

                    //varDescription = (cmbFromCurrency.Items[cmbFromCurrency.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    //((varGridEditableItem)[pconst_grdExchangerate_FromCurrencyDesc].Controls[0] as TextBox).Text = varDescription;
                }                
                //GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
                
                ViewState["Set_Edit_Delete_Column"] = false;

            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdExchangerate,
                pconst_grdExchangerate_ExchangeRate,
                pconst_grdExchangerate_TolerencePercentage,
                pconst_grdExchangerate_TolerenceLimit,
                pconst_grdExchangerate_CreationDate,
                pconst_grdExchangerate_ModificationDate);
        }

        protected void grdExchangerate_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();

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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)) > objLogin_Information.ServerDate.Date)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdExchangerate.EditItems.Count != 0) || (grdExchangerate.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    if (txtEffectiveFromDate.Text == "")
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    }
                    else if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)) < Convert.ToDateTime(objWS_Account.Check_Get_ExchangeRate_AsOnDate_Latest()))
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    }

                }

            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_mexchangerate_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdExchangerate_Delete] = false;
                                //DataSet_Row[pconst_grdExchangerate_MaterialRequestDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows.Add(DataSet_Row);

                                Session["FI_acc_mexchangerate_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdExchangerate.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdExchangerate_Edit] = true;
                                Session["FI_acc_mexchangerate_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdExchangerate.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)) < objLogin_Information.ServerDate.Date && (bool)ViewState["Latest"] == false)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    }
                    if (e.Canceled == false)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_mexchangerate_DataSet"];
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows[e.Item.ItemIndex][pconst_grdExchangerate_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows[e.Item.ItemIndex][pconst_grdExchangerate_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows[e.Item.ItemIndex][pconst_grdExchangerate_Delete].ToString()));
                        Session["FI_acc_mexchangerate_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                if (varColumnUniqueName == pconst_grdExchangerate_FromCurrency)
                {
                    ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, varItemIndex, pconst_grdExchangerate_FromCurrency, false);
                }
                if (varColumnUniqueName == pconst_grdExchangerate_ToCurrency)
                {
                    ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, varItemIndex, pconst_grdExchangerate_ToCurrency, false);
                }
                if (varColumnUniqueName == pconst_grdExchangerate_ExchangeRate)
                {
                    ajxmngr.Alert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdExchangerate, varItemIndex, pconst_grdExchangerate_ExchangeRate, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        protected void CheckCurrency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbFromCurrency = varGridEditableItem[pconst_grdExchangerate_FromCurrency].Controls[0] as RadComboBox;
            RadComboBox cmbToCurrency = varGridEditableItem[pconst_grdExchangerate_ToCurrency].Controls[0] as RadComboBox;

            if (cmbFromCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbToCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (cmbFromCurrency.SelectedValue == cmbToCurrency.SelectedValue)
                {
                    BL_Common.Error_Message.ShowAlert((Session["FI_acc_mexchangerate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                }
            }
        }

        protected void SetTolerence(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            TextBox txtTolerencePerc = varGridEditableItem[pconst_grdExchangerate_TolerencePercentage].Controls[0] as TextBox;
            TextBox txtTolerenceLimit = varGridEditableItem[pconst_grdExchangerate_TolerenceLimit].Controls[0] as TextBox;

            if (txtTolerencePerc.Text == "" || txtTolerenceLimit.Text == "")
            {
                if (txtTolerencePerc.Text == "")
                {
                    txtTolerencePerc.Enabled = false;

                }
                else if (txtTolerenceLimit.Text == "")
                {
                    txtTolerenceLimit.Enabled = false;
                    txtTolerencePerc.Enabled = true;
                }
            }
            if (txtTolerencePerc.Text != "" && txtTolerenceLimit.Text != "")
            {
                if (txtTolerencePerc.Text == "" || txtTolerencePerc.Text == "0")//&& txtTolerencePerc.Text != "0")
                {
                    txtTolerencePerc.Enabled = false;
                    txtTolerenceLimit.Enabled = true;
                }
                else if (txtTolerenceLimit.Text == "" || txtTolerenceLimit.Text == "0")
                {
                    txtTolerenceLimit.Enabled = false;
                    txtTolerencePerc.Enabled = true;
                }
            }

            if (txtTolerenceLimit.Text != "" && txtTolerenceLimit.Text != "0")
            {
                txtTolerencePerc.Text = "";
                txtTolerencePerc.Enabled = false;
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_acc_mexchangerate_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mexchangerate].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_acc_mexchangerate_DataSet"] = Sql_MyDataSet;
                        //grdExchangerate.DataSource = (DataSet)Session["FI_acc_mexchangerate_DataSet"];
                        grdExchangerate.Rebind();
                        Set_Operation_Button();
                        SetDeleteSaveButton();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Set_Grid_Value_From_DataSet(Convert.ToDateTime(txtEffectiveFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, txtEffectiveFromDate.Text))), false);
                    Set_Operation_Button();
                    SetDeleteSaveButton();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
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
                    //*** Screen wise changes for parameter
                    varError_Number = objWS_Account.FI_acc_mexchangerate_Delete(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, txtEffectiveFromDate.Text)), 0, 0);

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        public void SetDeleteSaveButton()
        {
            if ((bool)ViewState["Latest"] == false && grdExchangerate.Items.Count > 0)
            {
                btnDelete.Enabled = false;
                btnSave.Enabled = false;
            }
            else
            {                
                btnSave.Enabled = true;
                if (grdExchangerate.Items.Count > 0)
                {
                    btnDelete.Enabled = true;
                }
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(Request.QueryString["SSCID"]));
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
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate):
                                    {
                                        if (varSearchComponent[2].ToString() == txtEffectiveFromDate.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtEffectiveFromDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (txtEffectiveFromDate.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                dtpEffectiveFromDate_OnSelectedDateChanged(sender, e);
                                                //btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFromDate);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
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

        protected void calEffectiveFromDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEffectiveFromDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEffectiveFromDate.SelectedDate.ToShortDateString()));

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Grid_Value_From_DataSet(Convert.ToDateTime(calEffectiveFromDate.SelectedDate), false);
            Set_Operation_Button();
            SetDeleteSaveButton();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnEffectiveFromDate);
        }

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    Set_Grid_Value_From_DataSet(Convert.ToDateTime(txtEffectiveFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFromDate.Text))), false);
                    Set_Operation_Button();
                    SetDeleteSaveButton();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = Convert.ToDateTime(varSelectedDate).ToShortDateString();
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as TextBox).Text);

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    Set_Grid_Value_From_DataSet(Convert.ToDateTime(txtEffectiveFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEffectiveFromDate.Text))), false);
                    Set_Operation_Button();
                    SetDeleteSaveButton();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnEffectiveFromDate);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }
    }
}

