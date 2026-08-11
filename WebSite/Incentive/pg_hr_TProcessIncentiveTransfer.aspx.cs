using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.HR1
{
    public partial class pg_hr_TProcessIncentiveTransfer : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;
        const byte pconstDataSet_Table_HR_TProcessIncentiveTransfer = 0;
        int pvarDataSet_RowCounter;
        const string pconst_grdProcessSalaryTranfer_Edit = "Edit";
        const string pconst_grdProcessSalaryTranfer_Delete = "Delete";
        const string pconst_grdProcessSalaryTranfer_ProcessNo = "ProcessNo";
        const string pconst_grdProcessSalaryTranfer_TransferDate = "TransferDate#";
        const string pconst_grdProcessSalaryTranfer_Remarks = "Remarks";
        const string pconst_grdProcessSalaryTranfer_ActualTransfer = "ActualTransfer";

        const string pconst_grdBlankSpace = "&nbsp;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                cmbMonth.SelectedIndex = 0;
                // Set_Grid_Value_From_DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                DtpFromDate.SelectedDate = System.DateTime.Now.AddDays(-30);
                DtpToDate.SelectedDate = System.DateTime.Now;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbParentIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, 0, 0);

                if (objLogin_Information.ServerDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcessIncentiveTransfer), Convert.ToInt32(objLogin_Information.LoginUserID), objLogin_Information.ServerDate, objLogin_Information.FinancialYearClose) == true)
                {
                    btnSave.Enabled = false;
                    ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                    return;

                }
                else
                {
                    if (objLogin_Information.FinancialYearClose == false)
                    {
                        btnSave.Enabled = true;//Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    }
                }
            }
        }


        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet()
        {
            try
            {

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_HR = new WS_MetaCube.WS_HR();
                //Grid New Code
                //*** Screen wise changes for parameter                
                int varcmbvalue = Convert.ToInt32(cmbMonth.SelectedItem.Value);
                SQL_MyDataSet_Detail_Information = objWS_HR.Search_ProcessIncentiveTransfer(objLogin_Information.NullDate, 0, 0, "", 0, 0, objLogin_Information.LoginLanguageID, 
                    (cmbMonth.SelectedItem.Text == "" ? "" : cmbMonth.SelectedItem.Text), Convert.ToInt32((cmbMonth.Items[varcmbvalue].FindControl("lblYear") as Label).Text),
                    Convert.ToInt32(cmbParentIncentiveType.SelectedValue == ""?"0": cmbParentIncentiveType.SelectedValue),
                    Convert.ToInt32(cmbIncentiveType.SelectedValue == "" ? "0" : cmbIncentiveType.SelectedValue),
                    Convert.ToDateTime(DtpFromDate.SelectedDate), Convert.ToDateTime(DtpToDate.SelectedDate));
                ViewState["HR_TProcessIncentiveTransfer"] = SQL_MyDataSet_Detail_Information;
                grdProcessSalaryTranfer.DataSource = (DataSet)ViewState["HR_TProcessIncentiveTransfer"];
                grdProcessSalaryTranfer.VirtualItemCount = (ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows.Count;
                grdProcessSalaryTranfer.DataBind();

                if ((ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                throw ex;
            }
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdProcessSalaryTranfer_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProcessSalaryTranfer.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProcessSalaryTranfer, (ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0], pconst_grdProcessSalaryTranfer_Edit, pconst_grdProcessSalaryTranfer_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        protected void grdProcessSalaryTranfer_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProcessSalaryTranfer.DataSource = (ViewState["HR_TProcessIncentiveTransfer"] as DataSet);
            }
        }

        protected void grdProcessSalaryTranfer_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProcessSalaryTranfer, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessSalaryTranfer, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdProcessSalaryTranfer_TransferDate].Controls[0] as RadDatePicker), (item[pconst_grdProcessSalaryTranfer_Remarks].Controls[0] as TextBox));
                (item["InstrumentDate"].Controls[0] as RadDatePicker).Enabled = false;
                (item["ProcessDate"].Controls[0] as RadDatePicker).Enabled = false;
                //if ((item[pconst_grdProcessSalaryTranfer_ActualTransfer].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdProcessSalaryTranfer_TransferDate].Controls[0] as RadDatePicker).Enabled = false;
                //}
                //else
                //{
                //    (item[pconst_grdProcessSalaryTranfer_TransferDate].Controls[0] as RadDatePicker).Enabled = true;
                //}
            }
        }

        protected void grdProcessSalaryTranfer_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        protected void grdProcessSalaryTranfer_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                //if ((Convert.ToBoolean(grdProcessSalaryTranfer.Items[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_ActualTransfer].Text) == true) && (grdProcessSalaryTranfer.Items[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_ActualTransfer].Text != pconst_grdBlankSpace)
                //         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))

                if (grdProcessSalaryTranfer.Items[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_ActualTransfer].Text == "" ||
                                        grdProcessSalaryTranfer.Items[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_ActualTransfer].Text == pconst_grdBlankSpace ? false : Convert.ToBoolean(grdProcessSalaryTranfer.Items[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_ActualTransfer].Text) == true
                                       )

                {
                    e.Canceled = true;
                    ajxmngr.Alert("Salary Transfer has been done. Cannot update record.");
                    return;
                }
            }
            //hdfSearchComponent.Value = "";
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
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdProcessSalaryTranfer.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TProcessIncentiveTransfer"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdProcessSalaryTranfer.EditItems.Count != 0) || (grdProcessSalaryTranfer.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdProcessSalaryTranfer.Rebind();
                    }
                }
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TProcessIncentiveTransfer"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdProcessSalaryTranfer.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdProcessSalaryTranfer.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdProcessSalaryTranfer.ID)
                                {
                                    DataSet_Row[pconst_grdProcessSalaryTranfer_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }

                                ViewState["HR_TProcessIncentiveTransfer"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdProcessSalaryTranfer.ID)
                                {
                                    DataSet_Row["ProcessNo"] = DataSet_Row["ProcessNo1"];
                                    DataSet_Row[pconst_grdProcessSalaryTranfer_Edit] = true;
                                }
                                ViewState["HR_TProcessIncentiveTransfer"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProcessSalaryTranfer.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TProcessIncentiveTransfer"];
                    if (e.Item.OwnerGridID == grdProcessSalaryTranfer.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessSalaryTranfer_Delete].ToString()));
                        ViewState["HR_TProcessIncentiveTransfer"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TProcessIncentiveTransfer"];
            try
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                if ((grdProcessSalaryTranfer.EditItems.Count != 0) || (grdProcessSalaryTranfer.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessSalaryTranfer);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualTransfer"])==true)
                //    {
                //        ajxmngr.Alert("Record Already Save");
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProcessSalaryTranfer, i, pconst_grdProcessSalaryTranfer_ActualTransfer, true);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }





        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {


                if (varColumnUniqueName == pconst_grdProcessSalaryTranfer_TransferDate)
                {
                    ajxmngr.Alert("Please Provide Transfer Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProcessSalaryTranfer, varItemIndex, pconst_grdProcessSalaryTranfer_TransferDate, false);
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        if ((ViewState["HR_TProcessIncentiveTransfer"] as DataSet) == null || (ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            ajxmngr.Alert("No Records Found");
                            return;
                        }

                        if ((ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Select("Edit = 'True'").Count() == 0)
                        {
                            ajxmngr.Alert("No Record Found to update.");
                            return;
                        }
                        else
                        {
                            for (int i = 0; i < (ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows.Count; i++)
                            {
                                if (Convert.ToBoolean((ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows[i]["Edit"]) == true)
                                {
                                    DateTime dtProcessDate = Convert.ToDateTime((ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows[i]["ProcessDate"]);
                                    DateTime dtTransferDate = Convert.ToDateTime((ViewState["HR_TProcessIncentiveTransfer"] as DataSet).Tables[0].Rows[i]["TransferDate"]);

                                    if (dtTransferDate.Date < dtProcessDate.Date || dtTransferDate.Date > objLogin_Information.ServerDate.Date)
                                    {
                                        ajxmngr.Alert("Transfer Date cannot be less than ProcessDate or Transfer Date Cannot be greater than Server Date.");
                                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessSalaryTranfer, i, pconst_grdProcessSalaryTranfer_TransferDate);
                                        return;
                                    }
                                }
                            }

                            varID = objWS_HR.Save_TProcessIncentiveTransfer(Session, (ViewState["HR_TProcessIncentiveTransfer"] as DataSet));
                            if (varID == 0)
                            {

                                Set_Grid_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                ajxmngr.Alert("Record Saved Successfully.");
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }

            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessSalaryTranfer);
            }
        }

        protected void AccountEffect_Click(object sender, EventArgs e)//07-05-2018 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton AccountEffect = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)AccountEffect.NamingContainer;

                AccountEffect.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
                string varTransactionNo = (sender as LinkButton).Text;
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentive_Payment, varTransactionNo, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;

                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 2)).ToString();
                if (table1.Rows.Count != 0)
                {
                    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                }
                grdAccountEffect.DataBind();
                grdCostCenterEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }




        protected void lnkbtnTEmployeePaymentReceipt_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TEmployeePaymentReceipt('" + (sender as LinkButton).Text.Trim() + "');", true);
        }


        //rupesh setdate according to selectedmonths
        protected void cmbMonth_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(cmbMonth.Text))
            {
                // Set_Default_Value_In_Controls();
                Set_Grid_Value_From_DataSet();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            }
            else
            {

                int varcmbvalue = Convert.ToInt32(cmbMonth.SelectedItem.Value);
                string varcmbvaluetext = cmbMonth.SelectedItem.Text;
                int varSelectedYear = Convert.ToInt32((cmbMonth.Items[varcmbvalue].FindControl("lblYear") as Label).Text);
                Set_Grid_Value_From_DataSet();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            }



        }

        protected void cmbParentIncentiveType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, Convert.ToInt32(cmbParentIncentiveType.SelectedValue), 1);

            if (cmbIncentiveType.Items.Count > 1)
            {
                cmbIncentiveType.Items.Insert(0, new RadComboBoxItem("All", "0"));
            }
        }


        protected void DtpFromDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //DateTime dt = Convert.ToDateTime(DtpFromDate.SelectedDate);
            //string FromDatemonth = dt.ToString("MMM");


            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            //DateTime varFromDate = Convert.ToDateTime(DtpFromDate.SelectedDate);


            //if (varFromDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varFromDate.Date.Year != Convert.ToInt32(varSelectedYear))
            //{
            //    ajxmngr.Alert("Please select  Month ");
            //    DtpFromDate.Clear();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            //    return;
            //}
            //if (varFromDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varFromDate.Date.Year != Convert.ToInt32(varSelectedYear))
            //{
            //    ajxmngr.Alert("Please select From Date of Selected Month ");
            //    DtpFromDate.Clear();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpFromDate);
            //    return;
            //}


        }

        protected void DtpToDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //DateTime dt = Convert.ToDateTime(DtpToDate.SelectedDate);
            //string ToDateMonth = dt.ToString("MMM");


            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            //DateTime varToDate = Convert.ToDateTime(DtpToDate.SelectedDate);

            //if (cmbMonth.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please select  Month ");
            //    DtpToDate.Clear();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            //    return;
            //}
            //if (varToDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varToDate.Date.Year != Convert.ToInt32(varSelectedYear))
            //{
            //    ajxmngr.Alert("Please select To Date of Selected Month ");
            //    DtpToDate.Clear();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpToDate);
            //    return;
            //}
        }
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {


            //if (cmbMonth.SelectedValue == "0")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            //    ajxmngr.Alert("Please Select Month");
            //    return;
            //}


            if (cmbParentIncentiveType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Parent Incentive Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbParentIncentiveType);
                return;
            }

            if (DtpFromDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpFromDate);
                ajxmngr.Alert("Please Select From Date");
                return;
            }
            if (DtpToDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpToDate);
                ajxmngr.Alert("Please Select To Date");
                return;
            }


            Set_Grid_Value_From_DataSet();
            ViewState["FromDate"] = DtpFromDate.SelectedDate;
            ViewState["ToDate"] = DtpToDate.SelectedDate;
        }
    }
}