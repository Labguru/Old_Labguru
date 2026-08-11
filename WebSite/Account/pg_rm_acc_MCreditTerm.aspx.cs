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
    public partial class pg_rm_acc_MCreditTerm : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MCreditDetails = 0;
        const byte pconstDataSet_Table_MCreditDetailsDetail = 0;
        const byte pconstDataSet_Table_RM_acc_mcredittermdetail = 0;

        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdDocumentInformation_Select = "Select";
        const string pconst_grdDocumentInformation_CreditTermID = "CreditTermID";
        const string pconst_grdDocumentInformation_CreditDocumentTypeID = "CreditDocumentTypeID";
        const string pconst_grdDocumentInformation_CreditDocumentType = "CreditDocumentType";
        const string pconst_grdDocumentInformation_SingleTransactionAmount = "SingleTransactionAmount";
        const string pconst_grdDocumentInformation_Createdby = "Createdby";
        const string pconst_grdDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdDocumentInformation_ModificationDate = "ModificationDate";

        const int pconst_grdDocumentInformation_ColIndex_Select = 0;
        const int pconst_grdDocumentInformation_ColIndex_CreditTermID = 1;
        const int pconst_grdDocumentInformation_ColIndex_CreditDocumentTypeID = 2;
        const int pconst_grdDocumentInformation_ColIndex_CreditDocumentType = 3;
        const int pconst_grdDocumentInformation_ColIndex_SingleTransactionAmount = 4;
        const int pconst_grdDocumentInformation_ColIndex_Createdby = 5;
        const int pconst_grdDocumentInformation_ColIndex_CreationDate = 6;
        const int pconst_grdDocumentInformation_ColIndex_ModifyBy = 7;
        const int pconst_grdDocumentInformation_ColIndex_ModificationDate = 8;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCreditLimit.ErrorMessage = (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCreditCurrency.ErrorMessage = (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCreditType.ErrorMessage = (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_MCreditDetails_DataSet"] == null ? null : (Session["RM_ACC_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["CreditTermID"] = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreditTermID"].ToString();

                txtCode.Text = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                txtCreditLimit.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,(Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreditLimit"].ToString());
                cmbCreditCurrency.SelectedValue = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbCreditType.SelectedValue = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreditTypeID"].ToString();

                lblCreatedBy.Text = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,(Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,(Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] = null;

                cmbCreditType.Enabled = false;
                cmbCreditCurrency.Enabled = false;
                //if (objWS_Account.Check_RM_ACC_MCreditTerm_IsMapped(Convert.ToInt32(ViewState["CreditTermID"])) == true)
                //{
                //    cmbCreditType.Enabled = false;
                //}
                //else
                //{
                //    cmbCreditType.Enabled = true;
                //}

                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["CreditTermID"]), objLogin_Information.LoginLanguageID);

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,(Session["RM_Acc_MCreditDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_MCreditDetails].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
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
                Sql_MyDataSet = (DataSet)Session["RM_ACC_MCreditDetails_DataSet"];
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreditLimit"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtCreditLimit.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCreditCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreditTypeID"] = Convert.ToByte(cmbCreditType.SelectedValue);

                Sql_MyDataSet.AcceptChanges();
                Session["RM_ACC_MCreditTerm_Details"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varCreditTermID, byte varLoginLanguageID)
        {
            if (Search_Detail_Information(varCreditTermID, varLoginLanguageID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                grdDocumentInformation.VirtualItemCount = (Session["RM_ACC_MCreditTerm_Details"] as DataSet).Tables[0].Rows.Count;
                grdDocumentInformation.DataSource = (DataSet)Session["RM_ACC_MCreditTerm_Details"];
                grdDocumentInformation.DataBind();
                ViewState["CreditTermDetail_Edit_Row"] = true;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCreditTermID, byte varLoginLanguageID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                SQL_MyDataSet_Detail_Information = objWS_Account.RM_ACC_MCreditTerm_Search_Detail_Information(varCreditTermID);
                Session["RM_ACC_MCreditTerm_Details"] = SQL_MyDataSet_Detail_Information;
                Session["RM_ACC_MCreditTerm_Details_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm) + ",'" + ViewState["CreditTermID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm) + ",'" + ViewState["CreditTermID"].ToString() + "',0,0,true,0)", true);
        }

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                txtCreditLimit.Text = "";
                cmbCreditCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbCreditType.Enabled = true;
                cmbCreditCurrency.Enabled = true;
                cmbCreditType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                
                //Grid New Code
                ViewState["CreditTermID"] = 0;

                Session["RM_ACC_MCreditDetails_DataAdapter"] = null;
                Session["RM_ACC_MCreditDetails_DataSet"] = null;
                Session["RM_ACC_MCreditTerm_Details"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CreditTermID"]), objLogin_Information.LoginLanguageID);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["RM_ACC_MCreditTerm_Details"] as DataSet);

                for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MCreditDetails].Rows[i][pconst_grdDocumentInformation_Select] = (grdDocumentInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MCreditDetails].Rows[i][pconst_grdDocumentInformation_SingleTransactionAmount] = Convert.ToDecimal((grdDocumentInformation.Items[i][pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDocumentInformation.Items[i][pconst_grdDocumentInformation_SingleTransactionAmount].Controls[0] as TextBox).Text));

                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["RM_ACC_MCreditTerm_Details"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["RM_ACC_MCreditTerm_Details"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            //if (Convert.ToDecimal(txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditLimit.Text) == 0)
            //{
            //    ajxmngr.Alert((Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditLimit);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            if (txtCreditLimit.Text == "")
            {
                ajxmngr.Alert((Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditLimit);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToDecimal(txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtCreditLimit.Text)) == 0)
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["RM_ACC_MCreditTerm_Details"] as DataSet).Tables[0], pconst_grdDocumentInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_ColIndex_Select]) == true)
                {
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_SingleTransactionAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_SingleTransactionAmount]) == 0)
                    {
                        ajxmngr.Alert((Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_SingleTransactionAmount, true);
                        ViewState["CreditTermDetail_Edit_Row"] = true;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        
                    }
                    if (
                        Convert.ToDecimal(txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtCreditLimit.Text)) != 0
                    && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MCreditDetailsDetail].Rows[i][pconst_grdDocumentInformation_SingleTransactionAmount]) > Convert.ToDecimal(txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtCreditLimit.Text)))
                    )
                    {
                        ajxmngr.Alert((Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentInformation, i, pconst_grdDocumentInformation_SingleTransactionAmount, true);
                        ViewState["CreditTermDetail_Edit_Row"] = true;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm), Convert.ToInt32(ViewState["CreditTermID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }


        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbCreditCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
        }

        #endregion

        #region  Grid Related Code..

        protected void grdDocumentInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdDocumentInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
                //ViewState["CreditTermDetail_Edit_Row"] = true;
            }
            else
            {
                foreach (GridDataItem dataItem in grdDocumentInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;

                }
                //ViewState["CreditTermDetail_Edit_Row"] = true;
            }
        }

        protected void grdDocumentInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            
        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["RM_ACC_MCreditTerm_Details"] as DataSet;
            for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
            {
                (grdDocumentInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentInformation_Select]);
            }
        }

        protected void grdDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CreditTermDetail_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
                {
                    grdDocumentInformation.Items[i].Edit = true;
                }
                grdDocumentInformation.Rebind();
                SetSelectColumnForAttributes();
                ViewState["CreditTermDetail_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdDocumentInformation, pconst_grdDocumentInformation_SingleTransactionAmount, pconst_grdDocumentInformation_CreationDate, pconst_grdDocumentInformation_ModificationDate);
        }

        protected void grdDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdDocumentInformation, pconst_grdDocumentInformation_SingleTransactionAmount);

           }
        }

        protected void grdDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDocumentInformation, e);
               
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdDocumentInformation_SingleTransactionAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);             


                //(item[pconst_grdDocumentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDocumentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdDocumentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdDocumentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdDocumentInformation, pconst_grdDocumentInformation_SingleTransactionAmount, pconst_grdDocumentInformation_CreationDate, pconst_grdDocumentInformation_ModificationDate);
            

            }
        }

        protected void grdDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDocumentInformation.DataSource = (Session["RM_ACC_MCreditTerm_Details"] as DataSet);
            }
        }

        #endregion


        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCreditType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_CreditType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm,objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RM_Acc_MCreditTerm_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, hlnkHelp);
                    {
                       // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMCreditTerm);
                    }

                    Fill_Combo();
                    Set_Validator_Error_Message();

                    Set_Default_Value_In_Controls();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CreditTermID"] = 0;
                    
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["CreditTermDetail_Edit_Row"] = true;

                    

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CreditTermID"]), objLogin_Information.LoginLanguageID);
                    Set_Operation_Button();
                    //Grid New Code

                    //multilanguage
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["RM_ACC_MCreditTerm_Details"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Account = new WS_DentaSoft.WS_Account();

                        string varCreditTermCode;
                        int varCreditTermID;
                        int varError_Number = 0;

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["RM_ACC_MCreditDetails_DataSet"];

                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Account.RM_ACC_MCreditTerm_Update(
                                    Convert.ToInt32(ViewState["CreditTermID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtCreditLimit.Text)),
                                    Convert.ToByte(cmbCreditCurrency.SelectedValue), Convert.ToByte(cmbCreditType.SelectedValue), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                    (DataSet)Session["RM_ACC_MCreditTerm_Details"],
                                    (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] as DataSet).Copy()));

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Account.RM_ACC_MCreditTerm_Insert(
                                    txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtCreditLimit.Text)), Convert.ToByte(cmbCreditCurrency.SelectedValue), Convert.ToByte(cmbCreditType.SelectedValue),
                                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), out varCreditTermCode, out varCreditTermID, (DataSet)Session["RM_ACC_MCreditTerm_Details"],
                                    (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm)] as DataSet).Copy()));


                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control(true);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCreditTermCode;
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
                        }
                        catch (Exception ex)
                        {  
                            //$$$ If Screen is in edit mode
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {       ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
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
                    SearchResult = objWS_Account.RM_ACC_MCreditTerm_Search(
                        txtCode.Text.Trim(), "", 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_Account.RM_ACC_MCreditTerm_Search(
                        txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCreditCurrency.SelectedValue), Convert.ToByte(cmbCreditType.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["RM_ACC_MCreditDetails_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_MCreditDetails_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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
                    Sql_MyDataSet = (DataSet)Session["RM_ACC_MCreditDetails_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows.Count;

                    int varDeleteCreditTermID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows[pvarDataSet_RowCounter]["CreditTermID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.RM_ACC_MCreditTerm_Delete(varDeleteCreditTermID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["RM_ACC_MCreditDetails_DataSet"] = Sql_MyDataSet;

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
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            Sql_MyDataSet.RejectChanges();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }
                catch (Exception ex)
                {   
                    Sql_MyDataSet.RejectChanges();

                    ajxmngr.Alert(ex.Message);
                    
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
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
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_MCreditDetails_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_ACC_MCreditDetails_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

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

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);

            if (My_DataRow["ID"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["RM_ACC_MCreditDetails_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.

                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MCreditDetails].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

    }
}
