using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Collections;

namespace DentaSoft
{
    public partial class pg_ctrl_Common_CostCenterDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconst_grdCostCenterDetail_Edit = "Edit";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_CostCenterDetailID = "CostCenterDetailID";
        const string pconst_grdCostCenterDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdCostCenterDetail_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdCostCenterDetail_RefDocID = "RefDocID";
        const string pconst_grdCostCenterDetail_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdCostCenterDetail_CostCenterID = "CostCenterID#";
        const string pconst_grdCostCenterDetail_CostCenterCode = "CostCenterCode@";
        const string pconst_grdCostCenterDetail_CostCenter = "CostCenter$";
        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_CreditDebit = "CreditDebit";
        const string pconst_grdCostCenterDetail_EmployeeID = "EmployeeID";
        const string pconst_grdCostCenterDetail_EmployeeCode = "EmployeeCode";
        const string pconst_grdCostCenterDetail_Employee = "Employee";
        const string pconst_grdCostCenterDetail_Amount = "Amount#";
        const string pconst_grdCostCenterDetail_Remark = "Remark";
        const string pconst_grdCostCenterDetail_Remark1 = "Remark1";
        const string pconst_grdCostCenterDetail_CreatedBy = "CreatedBy";
        const string pconst_grdCostCenterDetail_CreationDate = "CreationDate";
        const string pconst_grdCostCenterDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCostCenterDetail_ModificationDate = "ModificationDate";

        const int pconst_grdCostCenterDetail_ColIndex_Edit = 0;
        const int pconst_grdCostCenterDetail_ColIndex_Delete = 1;
        const int pconst_grdCostCenterDetail_ColIndex_CostCenterDetailID = 2;
        const int pconst_grdCostCenterDetail_ColIndex_RefDocSoftwareSubComponentID = 3;
        const int pconst_grdCostCenterDetail_ColIndex_RefDocID = 4;
        const int pconst_grdCostCenterDetail_ColIndex_RefDocReferenceID = 5;
        const int pconst_grdCostCenterDetail_ColIndex_RefDocDetailID = 6;
        const int pconst_grdCostCenterDetail_ColIndex_CostCenterID = 7;
        const int pconst_grdCostCenterDetail_ColIndex_CostCenterCode = 8;
        const int pconst_grdCostCenterDetail_ColIndex_CostCenter = 9;
        const int pconst_grdCostCenterDetail_ColIndex_DebitCreditID = 10;
        const int pconst_grdCostCenterDetail_ColIndex_DebitCredit = 11;
        const int pconst_grdCostCenterDetail_ColIndex_EmployeeID = 12;
        const int pconst_grdCostCenterDetail_ColIndex_EmployeeCode = 13;
        const int pconst_grdCostCenterDetail_ColIndex_Employee = 14;
        const int pconst_grdCostCenterDetail_ColIndex_Amount = 15;
        const int pconst_grdCostCenterDetail_ColIndex_Remark = 16;
        const int pconst_grdCostCenterDetail_ColIndex_Remark1 = 17;
        const int pconst_grdCostCenterDetail_ColIndex_CreatedBy = 18;
        const int pconst_grdCostCenterDetail_ColIndex_CreationDate = 19;
        const int pconst_grdCostCenterDetail_ColIndex_ModifyBy = 20;
        const int pconst_grdCostCenterDetail_ColIndex_ModificationDate = 21;

        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TCommonCostCenter, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCostCenterDetail);


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTranasctionType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MIS_ACCRUAL_SETUP, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
                   // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, cmbTranasctionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MIS_ACCRUAL_SETUP, objLogin_Information.LoginLanguageID, true);
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    ViewState["RowIndex"] = Request["RowIndex"].ToString();
                    ViewState["RefDocSoftwareSubComponentID"] = Request["RefDocSoftwareSubComponentID"];
                    ViewState["RefDocID"] = Request["RefDocID"];
                    ViewState["RefDocReferenceID"] = Request["RefDocReferenceID"];
                    ViewState["RefDocDetailID"] = Request["RefDocDetailID"];
                    ViewState["DebitCreditID"] = Request["DebitCreditID"];
                    ViewState["Single"] = Request["Single"];
                    ViewState["AccrualID"] = Request["AccrualID"];
                    
                   if (ViewState["RefDocSoftwareSubComponentID"].ToString()== "1051")
                    {

                        lblTranasctionType.Style.Add("display", "block");
                        txtTranasctionType.Style.Add("display", "block");
                        test.Visible = false;
                        cmbTranasctionType.SelectedValue = Convert.ToString(ViewState["AccrualID"]);
                        txtTranasctionType.Text=Convert.ToString(cmbTranasctionType.SelectedItem.Text);
                    }
                    else
                    {
                        test.Visible = true;
                        lblTranasctionType.Style.Add("display", "none");
                        txtTranasctionType.Style.Add("display", "none");

                    }


                    // tdTranasctionTypetext.Style.Add("display", "none");

                    txtPartyCode.Text = Server.UrlDecode(Request["PartyCode"]);
                    txtParty.Text = Server.UrlDecode(Request["Party"]);
                    txtInvoiceAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Request["NetAmount"]);
                    lnkbtnViewErrorDetails.Visible = false;
                    if(ViewState["RefDocSoftwareSubComponentID"].ToString() == "1051")
                     {
                                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] == null)
                                {
                                    SQL_MyDataSet_Detail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]), Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt32(ViewState["RefDocReferenceID"]), Convert.ToInt32(ViewState["RefDocDetailID"]), false,0);
                                    SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                                    Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] = SQL_MyDataSet_Detail_Information;
                                }
                                else if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                                {
                                    SQL_MyDataSet_Detail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]), Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt32(ViewState["RefDocReferenceID"]), Convert.ToInt32(ViewState["RefDocDetailID"]), false,0);
                                    SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Copy());
                                }

                    }
                    else
                    {
                            if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] == null)
                            {
                                SQL_MyDataSet_Detail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]), Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt32(ViewState["RefDocReferenceID"]), Convert.ToInt32(ViewState["RefDocDetailID"]), false);
                                SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] = SQL_MyDataSet_Detail_Information;
                            }
                            else if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                            {
                                SQL_MyDataSet_Detail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]), Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt32(ViewState["RefDocReferenceID"]), Convert.ToInt32(ViewState["RefDocDetailID"]), false);
                                SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                                (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Copy());
                            }
                    }
                    

                    ViewState["Set_Edit_Delete_Column"] = true;

                    //Set_Operation_Button();

                    // conditional check -----\

                    if (Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) || Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra))
                    {
                        grdCostCenterDetail.Columns[pconst_grdCostCenterDetail_ColIndex_DebitCreditID].Visible = true;
                    }


                    grdCostCenterDetail.DataSource = null;
                    grdCostCenterDetail.DataSource = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdCostCenterDetail.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);


                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdCostCenterDetail.Columns[pconst_grdCostCenterDetail_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdCostCenterDetail.Columns[pconst_grdCostCenterDetail_ColIndex_Remark1].Visible = false;
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {

                }
            }
        }


        //#region Set_Operation_Button

        //private void Set_Operation_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //    }
        //}

        //#endregion


        protected void grdCostCenterDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataTable SQL_MyDataTable_Detail_Information = new DataTable();
                SQL_MyDataTable_Detail_Information = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];

                for (int i = 0; i < grdCostCenterDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCostCenterDetail, SQL_MyDataTable_Detail_Information, pconst_grdCostCenterDetail_Edit, pconst_grdCostCenterDetail_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdCostCenterDetail,
                pconst_grdCostCenterDetail_Amount,
                pconst_grdCostCenterDetail_CreationDate,
                pconst_grdCostCenterDetail_ModificationDate);
        }

        //Grid New Code
        protected void grdCostCenterDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCostCenterDetail.DataSource = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                Session["CostcenterUpdated"]= (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdCostCenterDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCostCenterDetail, e, BL_Common.Common.Enum_SoftwareComponent.Controlling);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCostCenterDetail, e);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    item[pconst_grdCostCenterDetail_CostCenter].Controls[0].Focus();//added by v!vEk
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCostCenterDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox), (item[pconst_grdCostCenterDetail_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCostCenterDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox), (item[pconst_grdCostCenterDetail_Remark].Controls[0] as TextBox));
                    }

                    if (Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers) || Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra))
                    {
                        (item[pconst_grdCostCenterDetail_CreditDebitID].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdCostCenterDetail_CreditDebitID].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdCostCenterDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = ViewState["DebitCreditID"].ToString();
                    }

                    //(item[pconst_grdCostCenterDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdCostCenterDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                    //(item[pconst_grdCostCenterDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //(item[pconst_grdCostCenterDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdCostCenterDetail_Employee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCostCenterDetail_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdCostCenterDetail_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                    BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdCostCenterDetail,
                 pconst_grdCostCenterDetail_Amount,
                 pconst_grdCostCenterDetail_CreationDate,
                 pconst_grdCostCenterDetail_ModificationDate);

                }
                if (e.Item is GridCommandItem)
                {
                    hdfFixedColumnText1.Value = pconst_grdCostCenterDetail_CostCenter + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                }

            }
            catch
            {

            }
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }
        protected void grdCostCenterDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            try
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
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCostCenterDetail, true) == false)
                        {
                            e.Canceled = true;
                        }
                    }
                }
            }
            catch
            {

            }
        }

        //Grid New Code

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex, GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdCostCenterDetail_CostCenterID)
                {
                    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCostCenterDetail, varItemIndex, pconst_grdCostCenterDetail_CostCenterCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCostCenterDetail, varItemIndex, pconst_grdCostCenterDetail_CostCenter, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdCostCenterDetail_Amount)
                {
                    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCostCenterDetail, varItemIndex, pconst_grdCostCenterDetail_Amount, false);
                }
                //if (varColumnUniqueName == pconst_grdCostCenterDetail_CreditDebitID)
                //{
                //    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCostCenterDetail, varItemIndex, pconst_grdCostCenterDetail_CreditDebitID, false);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataTable SQL_MyDatatable_Detail_Information = new DataTable();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDatatable_Detail_Information = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDatatable_Detail_Information.NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDatatable_Detail_Information.Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex, e);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                                DataSet_Row[pconst_grdCostCenterDetail_Delete] = false;
                                DataSet_Row[pconst_grdCostCenterDetail_CostCenterDetailID] = 0;
                                bool varIsExist = false;
                                objWS_Account = new WS_DentaSoft.WS_Account();
                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCostCenterDetail_Row"];
                                string varEmployeeCode = ((e1.Item as GridEditableItem)["EmployeeCode"].Controls[0] as TextBox).Text;
                                varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_Employee_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), txtPartyCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                if (varIsExist == true && varEmployeeCode == "")
                                {
                                    e.Canceled = true;
                                    ajxmngr.Alert("Please Provide Employee as Mandatory for this Account.");
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCostCenterDetail, e.Item.ItemIndex, pconst_grdCostCenterDetail_EmployeeCode);
                                    return;
                                }
                                //else if ((varEmployeeCode == "") &&
                                //    ((Convert.ToInt32(ViewState["RefDocSoftwareSubComponentID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)
                                // || (Convert.ToInt32(ViewState["RefDocSoftwareSubComponentID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)
                                // || (Convert.ToInt32(ViewState["RefDocSoftwareSubComponentID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice)))
                                // {
                                //     e.Canceled = true;
                                //     ajxmngr.Alert("Please Provide Employee as Mandatory for this Account.");
                                //     BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCostCenterDetail, e.Item.ItemIndex, pconst_grdCostCenterDetail_EmployeeCode);
                                //     return;
                                // }
                                else
                                {
                                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Add(DataSet_Row);
                                    grdCostCenterDetail.VirtualItemCount = SQL_MyDatatable_Detail_Information.Rows.Count;
                                }
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCostCenterDetail_Edit] = true;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCostCenterDetail.Items.Count + " );", true);
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[e.Item.ItemIndex][pconst_grdCostCenterDetail_Delete] = !Convert.ToBoolean((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[e.Item.ItemIndex][pconst_grdCostCenterDetail_Delete]);
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDatatable_Detail_Information = null;

            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (CancelAllCostCenter() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
            }
        }

        protected void btnEscape_Click(object sender, EventArgs e)
        {
            if (CancelCostCenter() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
            }
        }


        protected void btnClose_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CancelAllCostCenter()
        {

            for (int i = 0; i < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
            {
                (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdCostCenterDetail_Delete] = true;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CancelCostCenter()
        {
            for (int i = 0; i < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
            {
                if (Convert.ToInt32((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdCostCenterDetail_RefDocID]) == 0 && Convert.ToInt32((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdCostCenterDetail_RefDocReferenceID]) == 0)
                {
                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdCostCenterDetail_Delete] = true;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCostCenterDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()], pconst_grdCostCenterDetail_CostCenterID, pconst_grdCostCenterDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCostCenterDetail, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCostCenterDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_ColIndex_CostCenterID, pconst_grdCostCenterDetail_ColIndex_EmployeeID, pconst_grdCostCenterDetail_ColIndex_Amount) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ DebitCredit Validation
                //decimal varDebit = 0;
                //decimal varCredit = 0;
                //decimal varTotalDebitCredit = 0;
                //varDebit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdCostCenterDetail_CreditDebitID.Remove(pconst_grdCostCenterDetail_CreditDebitID.Length-1), pconst_grdCostCenterDetail_Amount.Remove(pconst_grdCostCenterDetail_Amount.Length-1), pconst_grdCostCenterDetail_Delete, false));
                //varCredit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdCostCenterDetail_CreditDebitID.Remove(pconst_grdCostCenterDetail_CreditDebitID.Length - 1), pconst_grdCostCenterDetail_Amount.Remove(pconst_grdCostCenterDetail_Amount.Length-1), pconst_grdCostCenterDetail_Delete, false));
                //varTotalDebitCredit = varDebit - varCredit;

                //if (varTotalDebitCredit != 0)
                //{
                //    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (varDebit != Convert.ToDecimal(txtInvoiceAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInvoiceAmount.Text))
                //{
                //    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToBoolean(ViewState["Single"]) == true && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Select("Delete = false").Length > 1)
                {
                    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }




                Decimal varTotalAmount = 0;


                for (int i = 0; i < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdCostCenterDetail_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdCostCenterDetail_Amount.Remove(pconst_grdCostCenterDetail_Amount.Length - 1)]);
                    }
                }

                if (varTotalAmount != Convert.ToDecimal(txtInvoiceAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceAmount.Text)))
                {
                    ajxmngr.Alert((Session["Controlling_Common_CostCenterDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCostCenterDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                //$$ DebitCredit Validation
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void grdCostCenterDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCostCenterDetail_Row"] = e;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCostCenterDetail_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCostCenterDetail.ID);// ""

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCostCenterDetail_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCostCenterDetail.ID);
                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCostCenterDetail_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCostCenterDetail.ID);
                }
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdCostCenterDetail, pconst_grdCostCenterDetail_Amount);

            }
        }

        protected void grdCostCenterDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalDebitAmount = 0;
            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Count > 0)
            {
                foreach (DataRow row in (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows)
                {
                    //if (Convert.ToBoolean(row[pconst_grdCostCenterDetail_Delete]) == false &&  Convert.ToByte(row[pconst_grdCostCenterDetail_CreditDebitID.Remove(pconst_grdCostCenterDetail_CreditDebitID.Length-1)]) ==Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                    //{
                    //    varTotalDebitAmount = varTotalDebitAmount + Convert.ToDouble(row[pconst_grdCostCenterDetail_Amount.Remove(pconst_grdCostCenterDetail_Amount.Length-1)]);
                    //}
                    if (Convert.ToBoolean(row[pconst_grdCostCenterDetail_Delete]) == false)
                    {
                        varTotalDebitAmount = varTotalDebitAmount + Convert.ToDouble(row[pconst_grdCostCenterDetail_Amount.Remove(pconst_grdCostCenterDetail_Amount.Length - 1)]);
                    }
                }
            }
            e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalDebitAmount.ToString());
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        btnEscape_Click(sender, e);
                    }
                    break;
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCostCenterDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCostCenterDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCostCenterDetail_CostCenterCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_Employee].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_Amount].Controls[0] as TextBox));
                                                }

                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdCostCenterDetail_Row"] = null;
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCostCenterDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCostCenterDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCostCenterDetail_EmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_Employee].Controls[0] as TextBox);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                if (((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_Amount].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_Amount].Controls[0] as TextBox));
                                                }

                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdCostCenterDetail_Row"] = null;
                                        }

                                    }
                                    break;
                            }
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void txtCostCenter_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCostCenterDetail_CostCenterCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdCostCenterDetail_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["EmployeeID"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["EmployeeCode"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_Employee].Controls[0] as TextBox).Text = My_DataRow["Employee"].ToString();
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";

            if (((varGridEditableItem[pconst_grdCostCenterDetail_CostCenterID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCostCenterDetail_Amount].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdCostCenterDetail.ID)
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCostCenterDetail_Row"];

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCostCenter_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenterCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCostCenter_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_CostCenter].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCostCenterDetail_EmployeeCode.ToString()), out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Thirteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                                                                                                                                               //1, 0, 0
                );
            (varGridEditableItem[pconst_grdCostCenterDetail_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCostCenterDetail_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdCostCenterDetail_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCostCenterDetail_EmployeeCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCostCenterDetail_Amount].Controls[0] as TextBox));
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["Cost_Center_ErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            //if ((ViewState["hr_Other_E_D_DataSet"] as DataSet) != null && (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            //{
            //    ajxmngr.Alert("Cannot be upload file in screen edit mode");
            //    return;
            //}
            if (grdCostCenterDetail.Items.Count > 0 || grdCostCenterDetail.MasterTableView.IsItemInserted == true)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                return;
            }
            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "CostCenter")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "CostCenter")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    ds_result = objWS_Account.Import_Cost_Center((ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                        Convert.ToDecimal(txtInvoiceAmount.Text), Convert.ToInt32(objLogin_Information.LoginCompanyID), txtPartyCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    ds_result.Tables[0].TableName = ViewState["RowIndex"].ToString();

                    //(Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Clear();
                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Remove(ViewState["RowIndex"].ToString());
                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables.Add(ds_result.Tables[0].Copy());




                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["hr_Other_E_D_DataSet"] = ds_result;
                            ViewState["hr_Other_E_D_DataSet_new"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdCostCenterDetail);
                            grdCostCenterDetail.DataSource = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                            grdCostCenterDetail.DataBind();

                            ViewState["Cost_Center_ErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["hr_Other_E_D_DataSet"] = ds_result;
                            ViewState["hr_Other_E_D_DataSet_new"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdCostCenterDetail);
                            grdCostCenterDetail.DataSource = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                            grdCostCenterDetail.DataBind();

                            ViewState["Cost_Center_ErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        //ViewState["hr_Other_E_D_DataSet"] = ds_result;
                        //ViewState["hr_Other_E_D_DataSet_new"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdCostCenterDetail);
                        grdCostCenterDetail.DataSource = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Request["RefDocSoftwareSubComponentID"]] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                        grdCostCenterDetail.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["Cost_Center_ErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["Cost_Center_ErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
        }
    }
}