using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_TBankReconciliation_Update : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Account objWS_Account;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation_Update);
                    Session["RPT_FI_ACC_TBankReconciliation_Update_Detail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
                    Session["GLDetailStatement"] = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataBind();
                    if (objLogin_Information.ServerDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation_Update), Convert.ToInt32(objLogin_Information.LoginUserID), objLogin_Information.ServerDate, objLogin_Information.FinancialYearClose) == true)
                    {
                        btnSave.Enabled = false;
                        ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                        return;
                    }
                    else
                    {
                        if (objLogin_Information.FinancialYearClose == false)
                        {
                            btnSave.Enabled = true;
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        protected void txtInvoiceNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();

            if (txtInvoiceNo.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                return;
            }

            if (Convert.ToBoolean(objWS_Account.Check_FI_ACC_TBankReconciliation_Update(txtInvoiceNo.Text.Trim())) == false)
            {
                ajxmngr.Alert("Voucher No. does not exists.. !");
                txtInvoiceNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                return;
            }

            if ((Session["GLDetailStatement"] as DataSet).Tables[0].Rows.Count != 0)
            {
                string varInvoiceNo = txtInvoiceNo.Text.Trim();
                for (int i = 0; i < (Session["GLDetailStatement"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if ((Session["GLDetailStatement"] as DataSet).Tables[0].Rows[i]["RefDocNo"].ToString() == varInvoiceNo)
                    {
                        ajxmngr.Alert("Given Voucher No. is already exisits in grid.. !");
                        txtInvoiceNo.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                        return;
                    }
                }
            }


            DataSet ds = new DataSet();
            objWS_Account = new WS_DentaSoft.WS_Account();

            //*** Screen wise changes for parameter

            ds = objWS_Account.FI_ACC_TBankReconciliation_Search_Detail_Update(txtInvoiceNo.Text.Trim());


            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = (Session["GLDetailStatement"] as DataSet).Tables[0].NewRow();

                    dr["BankReconciliationDetailID"] = ds.Tables[0].Rows[i]["BankReconciliationDetailID"].ToString();
                    dr["ReferenceID"] = ds.Tables[0].Rows[i]["ReferenceID"].ToString();
                    dr["BankReconciliationID"] = ds.Tables[0].Rows[i]["BankReconciliationID"].ToString();
                    dr["RefDocSoftwareSubComponentID"] = ds.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString();
                    dr["RefDocSoftwareSubComponent"] = ds.Tables[0].Rows[i]["RefDocSoftwareSubComponent"].ToString();
                    dr["RefDocID"] = ds.Tables[0].Rows[i]["RefDocID"].ToString();
                    dr["RefDocReferenceID"] = ds.Tables[0].Rows[i]["RefDocReferenceID"].ToString();
                    dr["RefDocDate"] = ds.Tables[0].Rows[i]["RefDocDate"].ToString();
                    dr["RefDocNo"] = ds.Tables[0].Rows[i]["RefDocNo"].ToString();
                    dr["RecoDate"] = (ds.Tables[0].Rows[i]["RecoDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ds.Tables[0].Rows[i]["RecoDate"]));
                    dr["RecoNo"] = ds.Tables[0].Rows[i]["RecoNo"].ToString();
                    dr["Description"] = ds.Tables[0].Rows[i]["Description"].ToString();
                    dr["InstrumentNumber"] = ds.Tables[0].Rows[i]["InstrumentNumber"].ToString();
                    dr["InstrumentDate"] = (ds.Tables[0].Rows[i]["InstrumentDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ds.Tables[0].Rows[i]["InstrumentDate"]));
                    dr["DebitAmount"] = ds.Tables[0].Rows[i]["DebitAmount"].ToString();
                    dr["CreditAmount"] = ds.Tables[0].Rows[i]["CreditAmount"].ToString();
                    dr["bankDate"] = ds.Tables[0].Rows[i]["bankDate"].ToString();
                    dr["Bank"] = ds.Tables[0].Rows[i]["Bank"].ToString();
                    dr["Remark"] = ds.Tables[0].Rows[i]["Remark"].ToString();
                    dr["Remark1"] = ds.Tables[0].Rows[i]["Remark1"].ToString();
                    dr["ReferenceEntryNumber"] = ds.Tables[0].Rows[i]["ReferenceEntryNumber"].ToString();
                    dr["Createdby"] = ds.Tables[0].Rows[i]["Createdby"].ToString();
                    dr["CreationDate"] = ds.Tables[0].Rows[i]["CreationDate"].ToString();
                    dr["ModifyBy"] = ds.Tables[0].Rows[i]["ModifyBy"].ToString();
                    dr["ModificationDate"] = ds.Tables[0].Rows[i]["ModificationDate"].ToString();
                    dr["ReceiptRoute"] = ds.Tables[0].Rows[i]["ReceiptRoute"].ToString();

                    (Session["GLDetailStatement"] as DataSet).Tables[0].Rows.Add(dr);

                }

                grdGLDetail.DataSource = (Session["GLDetailStatement"] as DataSet);
                grdGLDetail.DataBind();
                txtInvoiceNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                ViewState["InvoiceInformation_Edit_Row"] = true;
            }
            else
            {
                ajxmngr.Alert("Bank Reco not done for provided Voucher No. !");
                txtInvoiceNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);

            }


        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation_Update);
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
                            }
                        }
                    }
                    break;
            }
        }
        protected void grdGLDetail_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (e.Column is GridBoundColumn)
            {
                if (ViewState["ExcludedColumnList"] != null)
                {
                    if (!(ViewState["ExcludedColumnList"] as string[]).Contains(e.Column.UniqueName))
                    {
                        (e.Column as GridBoundColumn).Aggregate = GridAggregateFunction.Sum;
                        if (e.Column.UniqueName == "TotalVarcharColumns")
                        {
                            (e.Column as GridBoundColumn).Visible = false;
                        }
                    }
                }
            }
        }
        protected void grdGLDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdGLDetail.DataSource = (Session["GLDetailStatement"] as DataSet).Tables[0];
            }
        }
        protected void grdGLDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdGLDetail.Rebind();
        }
        protected void grdGLDetail_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdGLDetail.Items.Count; i++)
            {
                grdGLDetail.Items[i].Edit = true;
            }
            grdGLDetail.Rebind();
        }
        protected void grdGLDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdGLDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdGLDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)["RefDocDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["RefDocDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["RefDocNo"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["RefDocNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["Description"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Description"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["InstrumentNumber"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["InstrumentNumber"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["InstrumentDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["InstrumentDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["DebitAmount"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["DebitAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["CreditAmount"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["CreditAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)["Remark"].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)["Remark"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)["Remark1"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Remark1"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ReferenceEntryNumber"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["ReferenceEntryNumber"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["Createdby"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Createdby"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["CreationDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["CreationDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ModifyBy"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["ModifyBy"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ModificationDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["ModificationDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ReceiptRoute"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["ReceiptRoute"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdGLDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item["RefDocDate"].Controls[0] as RadDatePicker), (item["Remark"].Controls[0] as TextBox));
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {


                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["GLDetailStatement"] as DataSet != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        int varID = 0;

                        objWS_Account = new WS_DentaSoft.WS_Account();

                        DataSet Sql_MyDataSet = new DataSet();
                        try
                        {
                            varID = objWS_Account.FI_ACC_TBankReconciliation_Save_Detail_Update(Session, (Session["GLDetailStatement"] as DataSet), objLogin_Information.LoginUserID);
                            if (varID == 0)
                            {
                                // btnGetDetails_Click(null, null);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                Clear_Grid();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                                Clear_Grid();
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            Clear_Grid();
                        }
                        finally
                        {
                            objWS_Account = null;
                        }
                        //$$$ If Screen is in edit mode then update record
                    }
                }
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["GLDetailStatement"] as DataSet);
                for (int i = 0; i < grdGLDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["bankDate"] = (grdGLDetail.Items[i]["bankDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdGLDetail.Items[i]["bankDate"].Controls[0] as RadDatePicker).SelectedDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["Remark"] = Convert.ToString((grdGLDetail.Items[i]["Remark"].Controls[0] as TextBox).Text);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["GLDetailStatement"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                // Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }
        private void Clear_Page_Control()
        {
            try
            {

                txtInvoiceNo.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Clear_Grid();

            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }


        private void Clear_Grid()
        {
            txtInvoiceNo.Text = "";
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //BL_Common.Grid_Common_Function.Clear_Grid(grdGLDetail);

            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
            Session["GLDetailStatement"] = SQL_MyDataSet_Detail_Information.Copy();
            grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
            grdGLDetail.DataBind();
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["GLDetailStatement"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    try
                    {
                        if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Bankdate"]) != objLogin_Information.NullDate))
                        {
                            if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Bankdate"]) > objLogin_Information.ServerDate.Date))
                            {
                                ajxmngr.Alert("Bank Date can't be future date" + ", Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNo"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdGLDetail, i, "Bankdate", false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"].ToString() != "" && Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Bankdate"]) < Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]))
                            {
                                ajxmngr.Alert(("Bank Date Must Be Greater Than Instrument Date. Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNo"].ToString()));
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdGLDetail, i, "Bankdate", false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Bankdate"]) < Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate"])))
                            {
                                ajxmngr.Alert("Bank Date can't be less than Transaction  date" + ", Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        protected void grdGLDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_FI_ACC_TBankReconciliation_Update_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);

                }

            }

        }
    }
}