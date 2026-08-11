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
    public partial class pg_Common_TCDDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconstDataSet_Table_Invoice_Slab_Information = "Table1";
        const string pconstDataSet_Table_Invoice_OtherTCD_Information = "Table2";

        const string pconst_grdItemLevelTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdItemLevelTCD_TCDID = "TCDID";
        const string pconst_grdItemLevelTCD_TCDCode = "TCDCode@";
        const string pconst_grdItemLevelTCD_TCD = "TCD";
        const string pconst_grdItemLevelTCD_TCD1 = "TCD1";
        const string pconst_grdItemLevelTCD_Percentage = "Percentage";
        const string pconst_grdItemLevelTCD_Amount = "Amount";
        const string pconst_grdItemLevelTCD_SupplierID = "SupplierID";
        const string pconst_grdItemLevelTCD_SupplierCode = "SupplierCode";
        const string pconst_grdItemLevelTCD_Supplier = "Supplier";
        const string pconst_grdItemLevelTCD_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdItemLevelTCD_GeneralLedgerAccountCode = "GeneralLedgerAccountCode@";
        const string pconst_grdItemLevelTCD_GeneralLedgerAccount = "GeneralLedgerAccount$";
        const string pconst_grdItemLevelTCD_CommonGroupTCDDetailID = "CommonGroupTCDDetailID";
        const string pconst_grdItemLevelTCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdItemLevelTCD_ModuleID = "ModuleID";
        const string pconst_grdItemLevelTCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdItemLevelTCD_Fixed = "Fixed";
        const string pconst_grdItemLevelTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdItemLevelTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdItemLevelTCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdItemLevelTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdItemLevelTCD_Remark = "Remark";
        const string pconst_grdItemLevelTCD_Select = "Select";
        const string pconst_grdItemLevelTCD_Value = "Value";
        const int pconst_grdItemLevelTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdItemLevelTCD_ColIndex_TCDID = 1;
        const int pconst_grdItemLevelTCD_ColIndex_TCDCode = 2;
        const int pconst_grdItemLevelTCD_ColIndex_TCD = 3;
        const int pconst_grdItemLevelTCD_ColIndex_TCD1 = 4;
        const int pconst_grdItemLevelTCD_ColIndex_TCDType = 5;
        const int pconst_grdItemLevelTCD_ColIndex_HasEffectOnNetRate = 6;
        const int pconst_grdItemLevelTCD_ColIndex_Percentage = 7;
        const int pconst_grdItemLevelTCD_ColIndex_Amount = 8;
        const int pconst_grdItemLevelTCD_ColIndex_SupplierID = 9;
        const int pconst_grdItemLevelTCD_ColIndex_SupplierCode = 10;
        const int pconst_grdItemLevelTCD_ColIndex_Supplier = 11;
        const int pconst_grdItemLevelTCD_ColIndex_GeneralLedgerAccountID = 12;
        const int pconst_grdItemLevelTCD_ColIndex_GeneralLedgerAccountCode = 13;
        const int pconst_grdItemLevelTCD_ColIndex_GeneralLedgerAccount = 14;
        const int pconst_grdItemLevelTCD_ColIndex_CommonGroupTCDDetailID = 15;
        const int pconst_grdItemLevelTCD_ColIndex_ModuleSoftwareSubComponentID = 16;
        const int pconst_grdItemLevelTCD_ColIndex_ModuleID = 17;
        const int pconst_grdItemLevelTCD_ColIndex_ModuleReferenceID = 18;
        const int pconst_grdItemLevelTCD_ColIndex_Fixed = 19;
        const int pconst_grdItemLevelTCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdItemLevelTCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdItemLevelTCD_ColIndex_TCDLevelID = 22;
        const int pconst_grdItemLevelTCD_ColIndex_RoundTypeID = 23;
        WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
        //Grid New Code

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    DataSet SQL_MyDataSet_Common_TCDDetail = new DataSet();

                    ViewState["SSCID"] = Request["SSCID"];
                    ViewState["ModuleDetailID"] = Request["ModuleDetailID"];
                    ViewState["ModuleReferenceID"] = Request["ModuleReferenceID"];
                    ViewState["TransactionDate"] = Request["TransactionDate"];
                    ViewState["GroupTCDID"] = Request["GroupTCDID"];
                    ViewState["SerialNo"] = Request.QueryString["SerialNo"].ToString();
                    ViewState["GrossAmount"] = Request.QueryString["TotalAmount"].ToString();
                    ViewState["TCDLevel"] = Request.QueryString["TCDLevel"].ToString();
                    ViewState["TCDType"] = Request.QueryString["TCDType"].ToString();
                    txtAmount.Text = Request.QueryString["TotalAmount"].ToString();
                    //byte varSituationID = 0; ;
                    //if (Convert.ToByte(ViewState["TCDType"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_DentaSoft.REGULAR))
                    //{
                    //    varSituationID = 0;
                    //}
                    //else if (Convert.ToByte(ViewState["TCDType"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_DentaSoft.OTHER))
                    //{
                    //    varSituationID = 1;
                    //}
                    
                    txtGroupTCDCode.Text = Request.QueryString["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = Request.QueryString["GroupTCD"].ToString();
                    if (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] == null)
                    {
                        SQL_MyDataSet_Common_TCDDetail = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,objLogin_Information.LoginLanguageID, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(Request.QueryString["ModuleDetailID"]), Convert.ToInt32(Request.QueryString["ModuleReferenceID"]), Convert.ToInt32(ViewState["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GroupTCDID"]), Convert.ToDateTime(ViewState["TransactionDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ViewState["TransactionDate"])),Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),0);
                        SQL_MyDataSet_Common_TCDDetail.Tables[0].TableName = Request["SerialNo"];
                        Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] = SQL_MyDataSet_Common_TCDDetail;
                    }
                    else if ((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables.Contains(Request["SerialNo"]) == false)
                    {
                        SQL_MyDataSet_Common_TCDDetail = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(Request.QueryString["ModuleDetailID"]), Convert.ToInt32(Request.QueryString["ModuleReferenceID"]), Convert.ToInt32(ViewState["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GroupTCDID"]), Convert.ToDateTime(ViewState["TransactionDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ViewState["TransactionDate"])), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                        SQL_MyDataSet_Common_TCDDetail.Tables[0].TableName = Request["SerialNo"];
                        (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables.Add(SQL_MyDataSet_Common_TCDDetail.Tables[Request["SerialNo"]].Copy());
                    }

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {                       
                        grdItemLevelTCD.Columns[pconst_grdItemLevelTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {                       
                        grdItemLevelTCD.Columns[pconst_grdItemLevelTCD_ColIndex_TCD1].Visible = false;
                    }

                    //Set_Invoice_TCD();
                    grdItemLevelTCD.DataSource = null;
                    grdItemLevelTCD.DataSource = (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]];
                    grdItemLevelTCD.DataBind();
                    ViewState["Set_Edit_Delete_Column_ItemLevel_TCD"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemLevelTCD);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {

                }
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //DataSet SQL_MyDataSet_Detail_Information;
                //SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet);
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[Request["SerialNo"]].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_SupplierIsMandatory].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //    {
                //        // ajxmngr.Alert((Session["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                Set_Invoice_TCD();
                //if (ViewState["GrossAmount"].ToString() == "" || ViewState["GrossAmount"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCompute);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //else
                //{
                //    Set_Invoice_TCD();
                    
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        # region  Invoice Level TCD
        //<< TCD RELATED CODE CONTRACT -- to Integrate in other form just copy and pest......... this block

        protected void grdItemLevelTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_ItemLevel_TCD"]) == true)
            {
                for (int i = 0; i < grdItemLevelTCD.Items.Count; i++)
                {
                    //if ((grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                   // {
                        grdItemLevelTCD.Items[i].Edit = true;
                   // }
                }
                ViewState["Set_Edit_Delete_Column_ItemLevel_TCD"] = false;
                grdItemLevelTCD.Rebind();
            }
        }

        protected void grdItemLevelTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemLevelTCD.DataSource = (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]];
            }
        }

        protected void grdItemLevelTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemLevelTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemLevelTCD, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
          
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToByte((item[pconst_grdItemLevelTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemLevelTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdItemLevelTCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdItemLevelTCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdItemLevelTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemLevelTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdItemLevelTCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdItemLevelTCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if ((item[pconst_grdItemLevelTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdItemLevelTCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdItemLevelTCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                (item[pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        protected void grdItemLevelTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            if ((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows.Count > 0)
            {
                foreach (DataRow row in (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows)
                {
                     //&& Convert.ToBoolean(row[pconst_grdItemLevelTCD_HasEffectOnNetRate]) 
                    if (Convert.ToByte(row[pconst_grdItemLevelTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdItemLevelTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemLevelTCD_Amount].ToString());
                    }
                   
                }
                if (e.Column.UniqueName == pconst_grdItemLevelTCD_Amount)
                {
                    e.Result = varTotalAmount;
                    txtTCDAmount.Text = varTotalAmount.ToString();
                    Session["ItemLevelTCDAmount"] = varTotalAmount.ToString();
                }

            }


        }

        protected void grdItemLevelTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemLevelTCD_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_Percentage].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_Percentage].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPercent_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtAmount_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccount_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemLevelTCD_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemLevelTCD.ID);

                ((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
              //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemLevelTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemLevelTCD.ID);

            }
        }

        //protected void txtGeneralLedgerAccount_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow;

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemLevelTCD_GeneralLedgerAccountCode.ToString()), out My_DataRow);
        //    (varGridEditableItem[pconst_grdItemLevelTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemLevelTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    if ((varGridEditableItem[pconst_grdItemLevelTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemLevelTCD_Remark].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
        //    }
        //    ViewState["SearchComponentButtonClicked"] = false;
        //}

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //GridEditableItem grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])] = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow=null;
             string[] varItemIndex = hdfSearchComponent.Value.Split(',');
             if (hdfSearchComponent.Value != "")
             {
               //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemLevelTCD_SupplierCode.ToString()), out My_DataRow);
                 (grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                 (grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                 (grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                 if ((grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                 {
                     BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                 }
                 else
                 {
                     if (objLogin_Information.MultiLanguageSupported == true)
                     {
                         BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox));
                     }
                     else
                     {
                         BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox));
                     }
                 }
             }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
           // objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(ViewState["GrossAmount"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GrossAmount"]), 0, (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]], (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
           // Session["ItemLevelTCDAmount"] = objWS_General.Compute_Net_Amount(0, Convert.ToDecimal(ViewState["GrossAmount"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GrossAmount"]),(Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]]).ToString();            
            grdItemLevelTCD.Rebind();
        }

        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
           // objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(ViewState["GrossAmount"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GrossAmount"]), 0, (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]], (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
           // Session["ItemLevelTCDAmount"] = objWS_General.Compute_Net_Amount(0, Convert.ToDecimal(ViewState["GrossAmount"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GrossAmount"]),(Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]]).ToString();
           // grdItemLevelTCD.Rebind();
        }
        
        #region Update_Into_TCD_Detail_DataSet //Grid New Code



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet()
        {
            try
            {
                for (int i = 0; i < grdItemLevelTCD.Items.Count; i++)
                {
                    if (grdItemLevelTCD.Items[i].IsInEditMode == true)
                    {
                        if ((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows.Count > 0)
                        {
                            if (Convert.ToInt32((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_TCDID]) == Convert.ToInt32((grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_TCDID].Controls[0] as RadNumericTextBox).Text))
                            {
                                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_Percentage] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_Percentage].Controls[0] as RadNumericTextBox).Text;
                                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_Amount] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_Amount].Controls[0] as RadNumericTextBox).Text;
                                if (Convert.ToByte((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i]["Value"] = (grdItemLevelTCD.Items[i]["Percentage"].Controls[0] as RadNumericTextBox).Text;
                                }
                                else if (Convert.ToByte((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i]["Value"] = (grdItemLevelTCD.Items[i]["Amount"].Controls[0] as RadNumericTextBox).Text;
                                }
                                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_CommonGroupTCDDetailID] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text;
                                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_SupplierID] = Convert.ToInt32((grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_SupplierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_SupplierID].Controls[0] as RadNumericTextBox).Text);
                                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_SupplierCode] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox).Text;
                                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_Supplier] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox).Text;
                                //(Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_GeneralLedgerAccountID] = Convert.ToInt32((grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                                //(Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_GeneralLedgerAccountCode.Remove(pconst_grdItemLevelTCD_GeneralLedgerAccountCode.Length - 1)] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text;
                                //(Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].Rows[i][pconst_grdItemLevelTCD_GeneralLedgerAccount.Remove(pconst_grdItemLevelTCD_GeneralLedgerAccount.Length - 1)] = (grdItemLevelTCD.Items[i][pconst_grdItemLevelTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text;
                            }
                        }
                    }
                }
                (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]].AcceptChanges();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        private void Set_Invoice_TCD()
        {
            objWS_General = new WS_DentaSoft.WS_General();
            objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(ViewState["GrossAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GrossAmount"]), 0, (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]], (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
            Session["ItemLevelTCDAmount"] = objWS_General.Compute_Net_Amount((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]]).ToString();
            //Session["ItemLevelDiscountAmount"] = objWS_General.Compute_Discount_Amount((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]]).ToString();
           // Session["ItemLevelSuspenseAmount"] = objWS_General.Compute_Suspense_Amount((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Request["SSCID"]] as DataSet).Tables[Request["SerialNo"]]).ToString();
           // txtTCDAmount.Text = Session["ItemLevelTCDAmount"].ToString();
            grdItemLevelTCD.Rebind();
        }
        # endregion

        protected void btnCompute_Click(object sender, EventArgs e)
        {
            if (Update_Into_TCD_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {    
                }
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            if (Update_Into_TCD_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "CloseForm();", true);
                }
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session ,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                //    {
                                //        if (varSearchComponent_Grid[2] == grdItemLevelTCD.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemLevelTCD_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdItemLevelTCD_SupplierCode)
                                //            {
                                //                varControlArrayList.Add(grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add(grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add(grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                //                if ((grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                //                }
                                //                else
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                hdfSearchComponent.Value = "";
                                //            }
                                //            Session["grdItemLevelTCD_Row"] = null;
                                //        }

                                //    }
                                //    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                //    {
                                //        if (varSearchComponent_Grid[2] == grdItemLevelTCD.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemLevelTCD_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdItemLevelTCD_GeneralLedgerAccountCode)
                                //            {
                                //                varControlArrayList.Add(grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add(grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add(grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_GeneralLedgerAccount].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                if ((grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_Remark].Controls[0] as TextBox));
                                //                }
                                //                else
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemLevelTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                //                }
                                //                hdfSearchComponent.Value = "";
                                //            }
                                //            Session["grdItemLevelTCD_Row"] = null;
                                //        }

                                //    }
                                //    break;
                           
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (varGridSearchComponent[2] == grdItemLevelTCD.ID)
                {
                    //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                    //{

                    //    ViewState["SearchComponentButtonClicked"] = true;
                    //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemLevelTCD_Row"];
                    //    if (objLogin_Information.MultiLanguageSupported == true)
                    //    {
                    //        txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemLevelTCD_SupplierCode].Controls[0] as TextBox), e);
                    //    }
                    //    else
                    //    {
                    //        txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemLevelTCD_Supplier].Controls[0] as TextBox), e);
                    //    }
                    //}

                    //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                    //{

                    //    ViewState["SearchComponentButtonClicked"] = true;
                    //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemLevelTCD_Row"];
                    //    if (objLogin_Information.MultiLanguageSupported == true)
                    //    {
                    //        txtGeneralLedgerAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemLevelTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    //    }
                    //    else
                    //    {
                    //        txtGeneralLedgerAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemLevelTCD_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    //    }
                    //}

                }
            }
        }
    }
}