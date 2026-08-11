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


namespace DentaSoft.Account
{
    public partial class pg_acc_MGeneralLedgerAccount_AvailabilityRule : System.Web.UI.Page
    {
        //*** Replace SD_MDistrubutionChannel With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table. 

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD = 0;
        const byte pconstDataSet_Table_Comany_Detail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Select = "Select";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CalenderID = "CalenderID";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CompanyID = "CompanyID";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ComapnyCode = "ComapnyCode";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Comapny = "Comapny";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Comapny1 = "Comapny1";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CreatedBy = "Comapny";
        const string pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CreationDate = "CreationDate";

        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_Select = 0;
        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_GeneralLedgerAccountID = 1;
        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_CalenderID = 2;
        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_CompanyID = 3;
        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_ComapnyCode = 4;
        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_Comapny = 5;
        const int pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_Comapny1 = 6;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["ACC_MGeneralLedgerAccount_AvailabilityRule__Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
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

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["ACC_MGeneralLedgerAccount_AvailabilityRule__Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["ACC_MGeneralLedgerAccount_AvailabilityRule__Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varGeneralLedgerAccountID, int varChartOfAccountID, bool varFromClear)
        {
            try
            {
                if (Search_Detail_Information(varGeneralLedgerAccountID, varChartOfAccountID, varFromClear) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdMGeneralLedgerAccountAvailabilityRule.DataSource = (DataSet)Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"];
                    grdMGeneralLedgerAccountAvailabilityRule.DataBind();
                    ViewState["GeneralLedgerAccountInfo_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varGeneralLedgerAccountID, int varChartOfAccountID, bool varFromClear)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                if (varFromClear == true)
                {
                    (Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["ScreenInEditMode"] = false;
                }
                else
                {



                    SQL_MyDataSet_Detail_Information = objWS_Account.Acc_MGeneralLedgerAccount_AvailabilityRule_Search_Detail_Information(varGeneralLedgerAccountID, varChartOfAccountID);
                    Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] = SQL_MyDataSet_Detail_Information;
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet).Tables[0], pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Select) == true)
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                }
                Set_Operation_Button();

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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            DataTable Sql_MYDatatable = new DataTable();
            objWS_Account = new WS_DentaSoft.WS_Account();
            if (btn == BL_Common.Common.Enum_Operation_Button.Save)
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet).Tables[0], pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMGeneralLedgerAccountAvailabilityRule);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                Sql_MYDatatable = (Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet).Tables[0];

                // for (int i = 0; i < (Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                // {
                //    if (objWS_Account.SD_MACC_MGeneralLedgerAccount_AvailabilityRule_check_SD_msalesorganization_distributionchannel_IsMapped(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CompanyID].ToString())) == true)
                //    {
                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //  }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"];

                for (int i = 0; i < grdMGeneralLedgerAccountAvailabilityRule.Items.Count; i++)
                {

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Comany_Detail].Rows[i][pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Select] = (grdMGeneralLedgerAccountAvailabilityRule.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet;
            for (int i = 0; i < grdMGeneralLedgerAccountAvailabilityRule.MasterTableView.Items.Count; i++)
            {
                (grdMGeneralLedgerAccountAvailabilityRule.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Select]);
            }
            CheckChanged();
        }

        protected void CheckChanged()
        {
            DataTable Sql_MYDatatable = new DataTable();
            
            Sql_MYDatatable = (Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] as DataSet).Tables[pconstDataSet_Table_Comany_Detail];

            for (int i = 0; i < grdMGeneralLedgerAccountAvailabilityRule.Items.Count; i++)
            {
                if (Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_GeneralLedgerAccountID]) != 0)
                {

                    if (((bool)Sql_MYDatatable.Rows[i][pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_Select] == true))
                    {
                        (grdMGeneralLedgerAccountAvailabilityRule.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                    }

                }
            }
        }

        protected void grdMGeneralLedgerAccountAvailabilityRule_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMGeneralLedgerAccountAvailabilityRule, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMGeneralLedgerAccountAvailabilityRule, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
               // (item[pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdMGeneralLedgerAccountAvailabilityRule, pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CreationDate);
            }

        }


        protected void grdMGeneralLedgerAccountAvailabilityRule_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdMGeneralLedgerAccountAvailabilityRule_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdMGeneralLedgerAccountAvailabilityRule.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdMGeneralLedgerAccountAvailabilityRule.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnSearchCode.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.ACC_MGeneralLedgerAccount_AvailabilityRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["ACC_MGeneralLedgerAccount_AvailabilityRule__Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.ACC_MGeneralLedgerAccount_AvailabilityRule, hlnkHelp);


                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                       // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMGeneralLedgerAccountAvailabilityRule);
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    hdfGeneralLedgerAccountID.Value = Request.QueryString["ModuleID"].ToString();
                    txtGeneralLedgerAccountCode.Text = Request.QueryString["Code"].ToString();
                    txtDescription.Text = Request.QueryString["Description"].ToString();
                    hdfChartOfAccountID.Value = Request.QueryString["ChartOfAccountID"].ToString();

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdMGeneralLedgerAccountAvailabilityRule.Columns[pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_ColIndex_Comapny1].Visible = false;
                    }

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), false);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    ViewState["Search_From_TextChange"] = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varError_Number = 0;

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        try
                        {

                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_AvailabilityRule_SaveDetailInformation(Convert.ToInt32(hdfGeneralLedgerAccountID.Value),
                                                                                     (DataSet)Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"]);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), false);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                            }
                        }
                        catch (Exception ex)
                        {
                           
                            
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else 
                            {
                                ajxmngr.Alert(ex.Message);
                                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"];

                        int varDeleteGeneralLedgerAccountID = Convert.ToInt32(hdfGeneralLedgerAccountID.Value);

                        //*** Screen wise changes for parameter

                        varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_AvailabilityRule_Delete(varDeleteGeneralLedgerAccountID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["ACC_MGeneralLedgerAccount_AvailabilityRule_DataSet"] = Sql_MyDataSet;

                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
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
        }

        protected void grdMGeneralLedgerAccountAvailabilityRule_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["GeneralLedgerAccountInfo_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdMGeneralLedgerAccountAvailabilityRule.Items.Count; i++)
                {
                    grdMGeneralLedgerAccountAvailabilityRule.Items[i].Edit = true;
                }
                grdMGeneralLedgerAccountAvailabilityRule.Rebind();
                SetSelectColumn();
                ViewState["GeneralLedgerAccountInfo_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdMGeneralLedgerAccountAvailabilityRule, pconst_grd_ACC_MGeneralLedgerAccount_AvailabilityRule_CreationDate);
        }

        protected void imgbtnSearchCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCode.Text.Trim(), objLogin_Information.NullDate, hdfChartOfAccountID.Value, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,objLogin_Information.LoginUserID,objLogin_Information.LoginOrganizationUnitID,0, "", txtGeneralLedgerAccountCode.Text.Trim(), false, false, true);

            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), false);
            }
            else
            {
                hdfGeneralLedgerAccountID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), true);
            }

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
        }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.ACC_MGeneralLedgerAccount_AvailabilityRule);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                                varControlArrayList.Add(txtDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if ((hdfGeneralLedgerAccountID.Value == "") || (hdfGeneralLedgerAccountID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                                {

                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), true);
                                                }
                                                else
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfChartOfAccountID.Value), false);

                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }

                                        }
                                        break;
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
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



    }


}
