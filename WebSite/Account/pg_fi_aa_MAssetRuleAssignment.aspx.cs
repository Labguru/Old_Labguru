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

namespace DentaSoft.Account
{
    public partial class pg_fi_aa_MAssetRuleAssignment : System.Web.UI.Page
    {
        #region Varibles_Declaration

            const byte pconstDataSet_Table_TStockReturn = 0;
            const byte pconstDataSet_Table_StockReturnDetail = 0;

            //*** Changes required if module is different
            WS_DentaSoft.WS_Account objWS_Account;

            //Grid New Code
            //*** Changes required grid column uniquename constants
            const string pconst_grdAssetRuleAssignmentDetail_Edit = "Edit";
            const string pconst_grdAssetRuleAssignmentDetail_Delete = "Delete";//
            const string pconst_grdAssetRuleAssignmentDetail_SerialNo = "SerialNo";
            const string pconst_grdAssetRuleAssignmentDetail_DepreciationRulesID = "DepreciationRulesID#";
            const string pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode = "DepreciationRulesCode";
            const string pconst_grdAssetRuleAssignmentDetail_DepreciationRules = "DepreciationRules";
            const string pconst_grdAssetRuleAssignmentDetail_EffectiveDate = "EffectiveDate";
            const string pconst_grdAssetRuleAssignmentDetail_ExpiryDate = "ExpiryDate";
            const string pconst_grdAssetRuleAssignmentDetail_Remark = "Remark";
            const string pconst_grdAssetRuleAssignmentDetail_Remark1 = "Remark1";
            const string pconst_grdAssetRuleAssignmentDetail_CreatedBy = "CreatedBy";
            const string pconst_grdAssetRuleAssignmentDetail_CreationDate = "CreationDate";
            const string pconst_grdAssetRuleAssignmentDetail_ModifyBy = "ModifyBy";
            const string pconst_grdAssetRuleAssignmentDetail_ModificationDate = "ModificationDate";
            const string pconst_grdAssetRuleAssignmentDetail_AssetRuleAssignmentID = "AssetRuleAssignmentID";

            //*** Changes required grid column index constants
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_Edit = 0;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_Delete = 1;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_SerialNo = 2;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRulesID = 3;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRulesCode = 4;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRules = 5;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_EffectiveDate = 6;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_ExpiryDate = 7;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_Remark = 8;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_Remark1 = 9;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_CreatedBy = 10;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_CreationDate = 11;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_ModifyBy = 12;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_ModificationDate = 13;
            const int pconst_grdAssetRuleAssignmentDetail_ColIndex_AssetRuleAssignmentID = 14;
            //Grid New Code

        #endregion

        #region Set_Validator_Message

            private void Set_Validator_Error_Message()
            {
                try
                {
                    //*** Screen wise changes
                    rqfvDepreciationCategoryCode.ErrorMessage = (Session["FI_AA_MDepreciationRulesAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                    //*** Screen wise changes
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Set_Operation_Button

            private void Set_Operation_Button()
            {
                try
                {
                    BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["FI_AA_MDepreciationRulesAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_MDepreciationRulesAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, true);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                    throw ex;
                }
            }

        #endregion

        #region Saving_Validation

            private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
            {
                
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRulesAssigment_Detail"];

                try
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetRuleAssignmentDetail, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet).Tables[0], pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode, pconst_grdAssetRuleAssignmentDetail_Delete, false) == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();
                        grdAssetRuleAssignmentDetail.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssetRuleAssignmentDetail, (Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssetRuleAssignmentDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRulesCode) == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                        grdAssetRuleAssignmentDetail.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }

        #endregion

        #region Search_Detail_Information //Grid New Code

            private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDepreciationCategoryID, bool varFromClearScreen)
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                try
                {
                    if (varFromClearScreen == true)
                    {
                        (Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet).Tables[0].Rows.Clear();
                        Session["FI_AA_MDepreciationRulesAssigment_Detail_Original"] = (Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet).Copy();
                    }
                    else
                    {
                        objWS_Account = new WS_DentaSoft.WS_Account();

                        //Grid New Code
                        //*** Screen wise changes for parameter
                        //SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_MDepreciationRulesAssigment_Search_Detail_Information(varDepreciationCategoryID,objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID);

                        Session["FI_AA_MDepreciationRulesAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                        Session["FI_AA_MDepreciationRulesAssigment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

            private void Set_Grid_Value_From_DataSet(int varDepreciationCategoryID, bool varFromClearScreen)
            {
                try
                {
                    if (Search_Detail_Information(varDepreciationCategoryID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdAssetRuleAssignmentDetail.DataSource = (DataSet)Session["FI_AA_MDepreciationRulesAssigment_Detail"];
                        grdAssetRuleAssignmentDetail.VirtualItemCount = (Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet).Tables[0].Rows.Count;

                        grdAssetRuleAssignmentDetail.CurrentPageIndex = 0;
                        grdAssetRuleAssignmentDetail.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
                }
            }

        #endregion

        private void Clear_Page_Control()
        {
            txtDepreciationCategoryCode.Text = "";
            txtDepreciationCategoryDescription.Text = "";
            hdfDepreciationCategoryID.Value = "";
            lblMessage.Text = "";

            //Grid New Code
            ViewState["DepreciationCategoryID"] = 0;
            ViewState["Set_Edit_Delete_Column"] = true;
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), true);
            //Grid New Code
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
                    //SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRulesAssigment);
                    Session["FI_AA_MDepreciationRulesAssigment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    
                    Set_Validator_Error_Message();

                    ViewState["DataSet_RowCounter"] = -1;
                    //Grid New Code
                    ViewState["DepreciationCategoryID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), false);
                    //Grid New Code

                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdAssetRuleAssignmentDetail.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRulesCode].Visible = false;

                    }
                    else
                    {
                        grdAssetRuleAssignmentDetail.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRulesCode].HeaderStyle.Font.Bold = true;
                    }

                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    txtDepreciationCategoryCode.Focus();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                }
                finally
                {
                    objWS_Account = null;
                    
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                
                int varError_Number = 0;

                try
                {
                    //*** Screen wise changes for parameters
                    //varError_Number = objWS_Account.FI_AA_MDepreciationRulesAssigment_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRulesAssigment, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfDepreciationCategoryID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRulesAssigment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRulesAssigment)] as DataSet)));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();

                }
                finally
                {
                    objWS_Account = null;
                    
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdAssetRuleAssignmentDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAssetRuleAssignmentDetail.Items.Count; i++)
                {
                    grdAssetRuleAssignmentDetail.Items[i][pconst_grdAssetRuleAssignmentDetail_SerialNo].Text = Convert.ToString((i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssetRuleAssignmentDetail, (Session["FI_AA_MDepreciationRulesAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_StockReturnDetail], pconst_grdAssetRuleAssignmentDetail_Edit, pconst_grdAssetRuleAssignmentDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdAssetRuleAssignmentDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetRuleAssignmentDetail.DataSource = (DataSet)Session["FI_AA_MDepreciationRulesAssigment_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAssetRuleAssignmentDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRulesCode].HeaderStyle.Width;
                (item[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_DepreciationRules].HeaderStyle.Width;
                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).Font.Bold = true;
                    (item[pconst_grdAssetRuleAssignmentDetail_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_Remark1].HeaderStyle.Width;
            
                }

                (item[pconst_grdAssetRuleAssignmentDetail_EffectiveDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_EffectiveDate].HeaderStyle.Width;
                (item[pconst_grdAssetRuleAssignmentDetail_ExpiryDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_ExpiryDate].HeaderStyle.Width;
                (item[pconst_grdAssetRuleAssignmentDetail_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAssetRuleAssignmentDetail_ColIndex_Remark].HeaderStyle.Width;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdAssetRuleAssignmentDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationRules_TextChanged);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationRules_TextChanged);

                    
                }
            }
        }

        protected void txtDepreciationRules_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
          //  DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;

            if ((sender as TextBox).Text != "")
            {
               // Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationSetUp, (sender as TextBox).Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);

                //(varGridEditableItem[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                //(varGridEditableItem[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                //(varGridEditableItem[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

               // ViewState["HasAttributeDetail"] = My_DataRow["HasAttributeDetail"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetRuleAssignmentDetail_DepreciationRulesCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAssetRuleAssignmentDetail_DepreciationRules].Controls[0] as TextBox).Text = "";

            }
        }
        //Grid New Code
        protected void grdAssetRuleAssignmentDetail_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["FI_AA_MDepreciationRulesAssigment_Detail"] = null;
                Session["FI_AA_MDepreciationRulesAssigment_Detail"] = (Session["FI_AA_MDepreciationRulesAssigment_Detail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetRuleAssignmentDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAssetRuleAssignmentDetail_DepreciationRulesID)
                {
                    lblMessage.Text = (Session["FI_AA_MDepreciationRulesAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRulesAssigment_Detail"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAssetRuleAssignmentDetail_Delete] = false;
                                DataSet_Row[pconst_grdAssetRuleAssignmentDetail_AssetRuleAssignmentID] = 0;
                                DataSet_Row[pconst_grdAssetRuleAssignmentDetail_SerialNo] = grdAssetRuleAssignmentDetail.Items.Count + 1;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_AA_MDepreciationRulesAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdAssetRuleAssignmentDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssetRuleAssignmentDetail_Edit] = true;
                                Session["FI_AA_MDepreciationRulesAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRulesAssigment_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetRuleAssignmentDetail_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssetRuleAssignmentDetail_Delete]);
                    Session["FI_AA_MDepreciationRulesAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtDepreciationCategoryCode_TextChanged(object sender, EventArgs e)
        {
            if (txtDepreciationCategoryCode.Text != "")
            {
                DataRow My_DataRow=null; DataSet My_DataSet = new DataSet();////SqlDataAdapter My_SqlDataAdapter;
               // Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, txtDepreciationCategoryCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                hdfDepreciationCategoryID.Value = My_DataRow["ID"].ToString();
                txtDepreciationCategoryDescription.Text = My_DataRow["Description"].ToString();
                txtDepreciationCategoryCode.Text = My_DataRow["Code"].ToString();
                if (hdfDepreciationCategoryID.Value != "")
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfDepreciationCategoryID.Value), false);
                }
            }
            else
            {
                hdfDepreciationCategoryID.Value = "";
                txtDepreciationCategoryDescription.Text = "";
                txtDepreciationCategoryCode.Text = "";
            }


        }
    }
        
}
