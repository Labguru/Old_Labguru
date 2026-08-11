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

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MScheduleVIMapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_acc_mscheduleVI_mapping = 0;
        //*** Changes required if module is different ChartofaccountID
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdScheduleVIMapping_Select = "Select";
        const string pconst_grdScheduleVIMapping_ScheduleVIMappingID = "ScheduleVIMappingID";
        const string pconst_grdScheduleVIMapping_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdScheduleVIMapping_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdScheduleVIMapping_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdScheduleVIMapping_ScheduleDetailsID = "ScheduleDetailsID#";
        const string pconst_grdScheduleVIMapping_ScheduleDetsID = "ScheduleDetailsID";
        const string pconst_grdScheduleVIMapping_AccountGroupCode = "AccountGroupCode";
        const string pconst_grdScheduleVIMapping_AccountGroup = "AccountGroup";
        const string pconst_grdScheduleVIMapping_Schedules = "Schedules";
        const string pconst_grdScheduleVIMapping_StatementHeading = "StatementHeading";
        const string pconst_grdScheduleVIMapping_ChartofaccountID = "ChartofaccountID";
        const string pconst_grdScheduleVIMapping_Chartofaccount = "Chartofaccount";
        const string pconst_grdScheduleVIMapping_Chartofaccount1 = "Chartofaccount1";
        const string pconst_grdScheduleVIMapping_Createdby = "Createdby";
        const string pconst_grdScheduleVIMapping_CreationDate = "CreationDate";
        const string pconst_grdScheduleVIMapping_ModifyBy = "ModifyBy";
        const string pconst_grdScheduleVIMapping_ModificationDate = "ModificationDate";

        const int pconst_grdScheduleVIMapping_ColIndex_Select = 0;
        const int pconst_grdScheduleVIMapping_ColIndex_ScheduleVIMappingID = 1;
        const int pconst_grdScheduleVIMapping_ColIndex_GeneralLedgerAccountID = 2;
        const int pconst_grdScheduleVIMapping_ColIndex_GeneralLedgerAccountCode = 3;
        const int pconst_grdScheduleVIMapping_ColIndex_GeneralLedgerAccount = 4;
        const int pconst_grdScheduleVIMapping_ColIndex_ScheduleDetailsID = 5;
        const int pconst_grdScheduleVIMapping_ColIndex_AccountGroupCode = 6;
        const int pconst_grdScheduleVIMapping_ColIndex_AccountGroup = 7;
        const int pconst_grdScheduleVIMapping_ColIndex_StatementHeading = 8;
        const int pconst_grdScheduleVIMapping_ColIndex_Schedules = 9;
        const int pconst_grdScheduleVIMapping_ColIndex_ChartofaccountID = 10;
        const int pconst_grdScheduleVIMapping_ColIndex_Chartofaccount = 11;
        const int pconst_grdScheduleVIMapping_ColIndex_Chartofaccount1 = 12;
        const int pconst_grdScheduleVIMapping_ColIndex_Createdby = 13;
        const int pconst_grdScheduleVIMapping_ColIndex_CreationDate = 14;
        const int pconst_grdScheduleVIMapping_ColIndex_ModifyBy = 15;
        const int pconst_grdScheduleVIMapping_ColIndex_ModificationDate = 16;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            rqfvChartOfAccountCode.ErrorMessage = (Session["FI_ACC_MScheduleVIMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MScheduleVIMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MScheduleVIMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MScheduleVIMapping"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                //Grid New Code
                ViewState["ScheduleVIMappingID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["ScheduleVIMappingID"];

                hdfChartOfAccountID.Value = (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["ChartofaccountID"].ToString();
                txtChartOfAccountCode.Text = (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"].ToString();
                txtChartOfAccount.Text = (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["Chartofaccount"].ToString();
                //*** Screen wise changes

                ////Grid New Code
                //ViewState["SetReadOnlyColumn"] = true;
                //Set_Grid_Value_From_DataSet((int)ViewState["ScheduleVIMappingID"], false);
                ////Grid New Code

                //lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                //lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                //lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                //lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                //txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);

            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varChartOfAccountID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (varFromPageLoad == true && varChartOfAccountID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScheduleVIMapping);
                    Session["FI_ACC_MScheduleVIMapping"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MScheduleVIMapping_Original"] = (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Copy();

                }
                else if (varFromPageLoad == false && varChartOfAccountID == 0)
                {
                    (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MScheduleVIMapping_Original"] = (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MScheduleVIMapping_Search_Detail_Information(0, varChartOfAccountID,
                        Convert.ToByte(cmbAccountCodes.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountCodes.SelectedValue), Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), Convert.ToInt16(cmbFinancialStatementHeading.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFinancialStatementHeading.SelectedValue),
                        Convert.ToInt16(cmbSchedules.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSchedules.SelectedValue));
                    Session["FI_ACC_MScheduleVIMapping"] = SQL_MyDataSet_Detail_Information;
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

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MScheduleVIMapping"];

                for (int i = 0; i < grdScheduleVIMapping.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScheduleVIMapping_Select] = (grdScheduleVIMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                Session["FI_ACC_MScheduleVIMapping"] = SQL_MyDataSet_Detail_Information;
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

        private void Set_Grid_Value_From_DataSet(int varChartOfAccountID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varChartOfAccountID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdScheduleVIMapping.DataSource = (DataSet)Session["FI_ACC_MScheduleVIMapping"];
                    grdScheduleVIMapping.VirtualItemCount = (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows.Count;
                    grdScheduleVIMapping.DataBind();
                    ViewState["SalesOrganizationInfo_Edit_Row"] = true;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0], pconst_grdScheduleVIMapping_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                grdScheduleVIMapping.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            for (int i = 0; i < grdScheduleVIMapping.Items.Count; i++)
            {
                if (Convert.ToBoolean((Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[i][pconst_grdScheduleVIMapping_Select]) == true)
                {
                    if (Convert.ToByte((Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[i]["ScheduleDetailsID"]) == 0)
                    {
                        ajxmngr.Alert((Session["FI_ACC_MScheduleVIMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        //Display_Message_For_Compulsary_Column(pconst_grdScheduleVIMapping_ItemID);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes
                txtChartOfAccountCode.Text = "";
                hdfChartOfAccountID.Value = "";
                txtChartOfAccount.Text = "";

                cmbFinancialStatementHeading.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbSchedules.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAccountGroup.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAccountCodes.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //*** Screen wise changes
                //lblCreatedBy.Text = "";
                //lblCreationDate.Text = "";
                //lblModificationDate.Text = "";
                //lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                //Grid New Code
                ViewState["ScheduleVIMappingID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), true);
                //Grid New Code

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }
            finally
            {

            }
        }

        #endregion

        #region  grdScheduleVIMapping

        protected void grdScheduleVIMapping_PreRender(object source, EventArgs e)
        {

            if (Convert.ToBoolean(ViewState["SalesOrganizationInfo_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdScheduleVIMapping.Items.Count; i++)
                {
                    if (i < grdScheduleVIMapping.Items.Count)
                    {

                        grdScheduleVIMapping.Items[i].Edit = true;
                        if ((bool)ViewState["ScheduleDetailsChange"] == false)
                        {
                            //(Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[i][pconst_grdScheduleVIMapping_StatementHeading] = cmbFinancialStatementHeading.Text;
                            //(Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[i][pconst_grdScheduleVIMapping_Schedules] = cmbSchedules.Text;
                            (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[i][pconst_grdScheduleVIMapping_Chartofaccount] = txtChartOfAccount.Text;
                        }
                    }
                }
                grdScheduleVIMapping.Rebind();
                SetSelectColumn();
                ViewState["SalesOrganizationInfo_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["FI_ACC_MScheduleVIMapping"] as DataSet;
            for (int i = 0; i < grdScheduleVIMapping.MasterTableView.Items.Count; i++)
            {
                (grdScheduleVIMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScheduleVIMapping_Select]);
            }
        }

        //Grid New Code
        protected void grdScheduleVIMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdScheduleVIMapping.DataSource = (DataSet)Session["FI_ACC_MScheduleVIMapping"];
            }
        }



        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        //protected void grdScheduleVIMapping_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        GridEditableItem item = (GridEditableItem)e.Item;
        //        int varModuleDetailID, varModuleReferenceID;

        //        varModuleDetailID = Convert.ToInt32((item[pconst_grdScheduleVIMapping_ScheduleVIMappingID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdScheduleVIMapping_ScheduleVIMappingID].Controls[0] as RadNumericTextBox).Text);

        //        (item[pconst_grdScheduleVIMapping_GeneralLedgerAccountCode].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdScheduleVIMapping_ColIndex_GeneralLedgerAccountCode].HeaderStyle.Width;
        //        (item[pconst_grdScheduleVIMapping_GeneralLedgerAccount].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdScheduleVIMapping_ColIndex_GeneralLedgerAccount].HeaderStyle.Width;
        //        (item[pconst_grdScheduleVIMapping_ScheduleDetailsID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdScheduleVIMapping_ColIndex_ScheduleDetailsID].HeaderStyle.Width;

        //        if (objLogin_Information.MultiLanguageSupported == true)
        //        {
        //            (item[pconst_grdScheduleVIMapping_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
        //            (item[pconst_grdScheduleVIMapping_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

        //            (item[pconst_grdScheduleVIMapping_GeneralLedgerAccountCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ForGrid(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + ",'" + pconst_grdScheduleVIMapping_GeneralLedgerAccountCode.ToString() + "')");

        //        }
        //        else
        //        {
        //            (item[pconst_grdScheduleVIMapping_GeneralLedgerAccount].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ForGrid(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + ",'" + pconst_grdScheduleVIMapping_GeneralLedgerAccountCode.ToString() + "')");

        //        }

        //    }
        //}

        //Grid New Code
        //$$$ binds dropdown columns combo with event.

        protected void grdScheduleVIMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["GridEvent"] = e;
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdScheduleVIMapping_ScheduleDetailsID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdScheduleVIMapping_ScheduleDetailsID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbScheduleDetails_SelectedIndexChanged);
            }
        }


        protected void cmbScheduleDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

                //if (grdScheduleVIMapping.Columns.Contains("#"))
                //{
                //    grdScheduleVIMapping.Columns.Remove(grdScheduleVIMapping.Columns.IndexOf("#"));
                //}

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_Account = new WS_DentaSoft.WS_Account();
                ViewState["ScheduleDetailsChange"] = true;

                SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MScheduleVIMapping_ScheduleDetail_Mapping(Convert.ToByte((sender as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadComboBox).SelectedValue));
                Session["ScheduleDetailsChange"] = SQL_MyDataSet_Detail_Information;


                (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[varGridEditableItem.ItemIndex][pconst_grdScheduleVIMapping_ScheduleDetsID] = (sender as RadComboBox).SelectedValue;
                (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[varGridEditableItem.ItemIndex][pconst_grdScheduleVIMapping_StatementHeading] = (Session["ScheduleDetailsChange"] as DataSet).Tables[0].Rows[0]["StatementHeading"].ToString();
                (Session["FI_ACC_MScheduleVIMapping"] as DataSet).Tables[0].Rows[varGridEditableItem.ItemIndex][pconst_grdScheduleVIMapping_Schedules] = (Session["ScheduleDetailsChange"] as DataSet).Tables[0].Rows[0]["Schedules"].ToString();
                grdScheduleVIMapping.Rebind();
            }
            else
            {
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion grdScheduleVIMapping_

        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartOfAccountCode, txtChartOfAccountCode.ID, imgbtnChartOfAccount.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MScheduleVIMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MScheduleVIMapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //Fill_Combo();
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MScheduleVIMapping, hlnkHelp);
                    
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTStockTransferReceipt);
                    }
                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {

                        grdScheduleVIMapping.Columns[pconst_grdScheduleVIMapping_ColIndex_Chartofaccount1].Visible = true;
                    }
                    else
                    {

                        grdScheduleVIMapping.Columns[pconst_grdScheduleVIMapping_ColIndex_Chartofaccount1].Visible = false;
                    }
                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["ScheduleVIMappingID"] = 0;

                    ViewState["SetReadOnlyColumn"]= true;
                    ViewState["ScheduleDetailsChange"]= false;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScheduleVIMappingID"]), true);
                    Set_Operation_Button();
                    Set_Component_Search_Attribute();
                    Fill_Combo();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                }
                finally
                {
                    objWS_Account = null;

                }
            }
        }

        protected void grdScheduleVIMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdScheduleVIMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdScheduleVIMapping.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdScheduleVIMapping.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                //string varUOMGroupCode;
                int varError_Number = 0;
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_ACC_MScheduleVIMapping"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        try
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_MScheduleVIMapping_Save_Detail_Information(Convert.ToInt16(hdfChartOfAccountID.Value), (DataSet)Session["FI_ACC_MScheduleVIMapping"]);
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), false);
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_Account = null;
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                   SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_MScheduleVIMapping_DataAdapter"];
                   SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_ACC_MScheduleVIMapping"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mscheduleVI_mapping].Rows.Count)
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
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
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

        protected void imgbtnChartOfAccount_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartOfAccountCode.Text.Trim(), true, true, txtChartOfAccountCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtChartOfAccountCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            hdfChartOfAccountID.Value = My_DataRow["ID"].ToString();
            txtChartOfAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartOfAccount.Text = My_DataRow["Description"].ToString();
            if (txtChartOfAccount.ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialStatementHeading);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }

        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAccountGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_accountgroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAccountCodes, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_mapunmap, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbFinancialStatementHeading, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_scheduleVI_statementheading, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSchedules, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_scheduleVI_schedules, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbFinancialStatementHeading.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFinancialStatementHeading.SelectedValue), true);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MScheduleVIMapping);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtChartOfAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfChartOfAccountID);
                                            varControlArrayList.Add(txtChartOfAccountCode);
                                            varControlArrayList.Add(txtChartOfAccount);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length,BL_Common.Common.Enum_SituationID.None);
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }

        }

        protected void dsScheduleDetailsID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsScheduleDetailsID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_scheduleVI_scheduledetails, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbSchedules.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSchedules.SelectedValue), true);
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (hdfChartOfAccountID.Value != "")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), false);
            }
            else
            {
                ajxmngr.Alert((Session["FI_ACC_MScheduleVIMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            }
        }


        protected void cmbFinancialStatementHeading_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSchedules, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_scheduleVI_schedules, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbFinancialStatementHeading.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFinancialStatementHeading.SelectedValue), true);
            //if (cmbFinancialStatementHeading.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSchedules, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_scheduleVI_schedules, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbFinancialStatementHeading.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFinancialStatementHeading.SelectedValue), true);
            //    grdScheduleVIMapping.Rebind();
            //}
            //else
            //{
            //    cmbSchedules.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //}
        }

        protected void cmbSchedules_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSchedules.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //dsScheduleDetailsID.SelectParameters.Clear();
                //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsScheduleDetailsID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_scheduleVI_scheduledetails, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbSchedules.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSchedules.SelectedValue), false);
                grdScheduleVIMapping.Rebind();
            }
        }
    }
}
