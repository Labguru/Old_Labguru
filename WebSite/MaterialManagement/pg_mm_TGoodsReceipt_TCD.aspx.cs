using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using System.Net;
using System.IO;
using Ionic.Zip;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TGoodsReceipt_TCD : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_General objWS_General;

        //******
        const string pconst_grdGoodsReceipt_TCD_Delete = "Delete";
        const string pconst_grdGoodsReceipt_TCD_Edit = "Edit";
        const string pconst_grdGoodsReceipt_TCD_TCDID = "TCDID";
        const string pconst_grdGoodsReceipt_TCD_TCDCode = "TCDCode";
        const string pconst_grdGoodsReceipt_TCD_TCD = "TCD";
        const string pconst_grdGoodsReceipt_TCD_Percentage = "Percentage";
        const string pconst_grdGoodsReceipt_TCD_Amount = "Amount";
        const string pconst_grdGoodsReceipt_TCD_CommonTCDDetailID = "CommonTCDDetailID";
        const string pconst_grdGoodsReceipt_TCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdGoodsReceipt_TCD_ModuleID = "ModuleID";
        const string pconst_grdGoodsReceipt_TCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdGoodsReceipt_TCD_Fixed = "Fixed";
        const string pconst_grdGoodsReceipt_TCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdGoodsReceipt_TCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdGoodsReceipt_TCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdGoodsReceipt_TCD_Value = "Value";
        const string pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate = "HasEffectOnNetRate";
        const string pconst_grdGoodsReceipt_TCD_TCDType = "TCDType";
        const string pconst_grdGoodsReceipt_TCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdGoodsReceipt_TCD_TCDAppliedOnID = "TCDAppliedOnID";
        const string pconst_grdGoodsReceipt_TCD_TCDAccountRuleID = "TCDAccountRuleID";
        const string pconst_grdGoodsReceipt_TCD_Remark = "Remark";
        const string pconst_grdGoodsReceipt_TCD_SlabBased = "SlabBased";

        const int pconst_grdGoodsReceipt_TCD_ColIndex_Delete = 0;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_Edit = 1;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_TCDID = 1;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_TCDCode = 2;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_TCD = 3;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_TCDType = 5;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_HasEffectOnNetRate = 6;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_Percentage = 7;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_Amount = 8;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_CommonTCDDetailID = 15;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_ModuleSoftwareSubComponentID = 16;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_ModuleID = 17;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_ModuleReferenceID = 18;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_Fixed = 19;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_IsDocumentLevel = 22;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_IsItemWise = 23;
        const int pconst_grdGoodsReceipt_TCD_ColIndex_RoundTypeID = 24;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet ds = new DataSet();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGOODSRECEIPT_TCDDASHBOARD);
                    ViewState["MM_TGOODSRECEIPT_TCDDASHBOARD"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Operation_Button();

                    ds = objWS_MaterialManagement.Search_PendingGoodsReceipt_Information(5006, objLogin_Information.LoginOrganizationUnitID, 0);
                    grdPendingGoodsReceipt.DataSource = ds;
                    grdPendingGoodsReceipt.DataBind();
                    ViewState["GoodsReceiptTCD"] = ds;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPendingGoodsReceipt);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert("Error on Page Load");
                    throw ex;
                }
            }
        }

        protected void grdPendingGoodsReceipt_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPendingGoodsReceipt.DataSource = (ViewState["GoodsReceiptTCD"] as DataSet).Tables[0];
            }
        }
        protected void grdPendingGoodsReceipt_PreRender(object source, EventArgs e)
        {


        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varSearchComponent[1] == "5")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                if (e1 != null)
                {
                    ((e1.Item as GridEditableItem)["FileName"].Controls[0] as TextBox).Text = Convert.ToString(Session["FileName"]);
                    ((e1.Item as GridEditableItem)["FilePath"].Controls[0] as TextBox).Text = Convert.ToString(Session["FilePath"]);
                    ((e1.Item as GridEditableItem)["FileNames"].FindControl("btnViewFile") as LinkButton).Text = Convert.ToString(Session["FileName"]);

                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdGoodsReceipt_TCD.ID.ToString(), false);
                }
            }

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            if (varSearchComponent.Length > 2)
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                                    {
                                        if (varSearchComponent_Grid[2] == grdGoodsReceipt_TCD.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdGoodsReceipt_TCD_TCDCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_RoundTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_SlabBased].Controls[0] as CheckBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = "";
                                                    }
                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = "";

                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_Remark].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox));
                                                }


                                            }
                                            Session["grdGoodsReceipt_TCD_Row"] = null;
                                        }
                                        hdfSearchComponent.Value = "";
                                    }
                                    break;

                            }

                        }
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

        protected void grdPendingGoodsReceipt_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (grdGoodsReceipt_TCD.EditItems.Count != 0)
            {
                e.Canceled = true;
                return;
            }
            if (e.CommandName == "RowClick")
            {
                pnlTCDDetails.Visible = true;
                pnlBillOfEntryNumber.Visible = true;
                txtBillOfEntryNumber.Text = "";
                ViewState["GRNo"] = grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["Transactionnumber"].Text;
                ViewState["NetAmount"] = grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["Amount"].Text;
                ViewState["ModuleSoftwareSubComponentID"] = grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["ModuleSoftwareSubComponentID"].Text;
                ViewState["ModuleID"] = grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["ModuleID"].Text;
                ViewState["ModuleReferenceID"] = grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["ModuleReferenceID"].Text;
                Set_Grid_Value_From_DataSet_Invoice_TCD(
                    Convert.ToInt32(grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["ModuleSoftwareSubComponentID"].Text),
                    Convert.ToInt32(grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["ModuleID"].Text),
                    Convert.ToInt32(grdPendingGoodsReceipt.Items[e.Item.ItemIndex]["ModuleReferenceID"].Text)
                    );
                lblDiscountAmount.Text = "";
                lblTotalTaxAndChragesAmount.Text = "";
                lblTCDAmount.Text = "";
            }
        }

        protected void grdGoodsReceipt_TCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdGoodsReceipt_TCD_Delete]) == false)//Srinivas
                    {
                        if (Convert.ToByte(row[pconst_grdGoodsReceipt_TCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate]) == true)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdGoodsReceipt_TCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdGoodsReceipt_TCD_Amount].ToString());
                        }
                        if (Convert.ToByte(row[pconst_grdGoodsReceipt_TCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                        {
                            varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdGoodsReceipt_TCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdGoodsReceipt_TCD_Amount].ToString());
                        }
                        if (Convert.ToBoolean(row[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate]) == false)
                        {
                            varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdGoodsReceipt_TCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdGoodsReceipt_TCD_Amount].ToString());
                        }
                    }
                }
                if (e.Column.UniqueName == pconst_grdGoodsReceipt_TCD_Amount)
                {
                    e.Result = (varTotalAmount - varDiscountAmount).ToString();
                    lblTotalTaxAndChragesAmount.Text = (varTotalAmount).ToString();
                    lblDiscountAmount.Text = varDiscountAmount.ToString();
                    lblTCDAmount.Text = (varTotalAmount - varDiscountAmount).ToString();
                }
            }

        }

        protected void grdGoodsReceipt_TCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdTCDDetail_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdGoodsReceipt_TCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdGoodsReceipt_TCD.ID);
            }
        }

        protected void grdGoodsReceipt_TCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdGoodsReceipt_TCD.DataSource = (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdGoodsReceipt_TCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdGoodsReceipt_TCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToByte((item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if ((item[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdGoodsReceipt_TCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox), (item[pconst_grdGoodsReceipt_TCD_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdGoodsReceipt_TCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                for (int i = 0; i < grdGoodsReceipt_TCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdGoodsReceipt_TCD, (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0], pconst_grdGoodsReceipt_TCD_Edit, pconst_grdGoodsReceipt_TCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
            }
        }

        protected void txtTCD_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdGoodsReceipt_TCD_TCDCode.ToString()), out My_DataRow, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), 0, 0, "", (sender as TextBox).Text, 0, 0, false, 0, 0, 0, 0, "", false, true, 0);
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDType].Controls[0] as TextBox).Text = My_DataRow["Type"].ToString();

            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDTypeID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDBasisID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAppliedOnID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAccountRuleID"].ToString();
            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_RoundTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RoundTypeID"].ToString();

            (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDLevelID].Controls[0] as RadNumericTextBox).Text = Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL).ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdGoodsReceipt_TCD_HasEffectOnNetRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["HasEffectOnNetRate"]);
                (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["Fixed"]);
                (varGridEditableItem[pconst_grdGoodsReceipt_TCD_SlabBased].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["SlabBased"]);


                if (Convert.ToByte((varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = "";

                }
                if (Convert.ToByte((varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).Text = "";
                }

                if ((varGridEditableItem[pconst_grdGoodsReceipt_TCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdGoodsReceipt_TCD_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox));

            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                    txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdGoodsReceipt_TCD_TCD].Controls[0] as TextBox), e);
                }


            }
        }

        protected void grdGoodsReceipt_TCD_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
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
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdGoodsReceipt_TCD.EditItems.Count != 0) || (grdGoodsReceipt_TCD.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varColumnUniqueName == pconst_grdGoodsReceipt_TCD_TCDID)
                {
                    ajxmngr.Alert("Please Provide TCD");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdGoodsReceipt_TCD, varItemIndex, pconst_grdGoodsReceipt_TCD_TCD, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["GoodsReceipt_Invoice_TCD_DataSet"];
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_Delete] = false;
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_Edit] = false;
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_CommonTCDDetailID] = 0;

                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Percentage];
                                }
                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Amount];
                                }

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdGoodsReceipt_TCD.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Percentage];
                                }
                                if (Convert.ToByte(DataSet_Row[pconst_grdGoodsReceipt_TCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    DataSet_Row[pconst_grdGoodsReceipt_TCD_Value] = DataSet_Row[pconst_grdGoodsReceipt_TCD_Amount];
                                }
                                DataSet_Row[pconst_grdGoodsReceipt_TCD_Edit] = true;
                                ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdGoodsReceipt_TCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["GoodsReceipt_Invoice_TCD_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdGoodsReceipt_TCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdGoodsReceipt_TCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdGoodsReceipt_TCD_Delete].ToString()));
                    ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(int varModuleSoftwareSubComponentID, int varModuleID, int varModuleReferenceID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            try
            {
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.Search_GoodsReceipt_TCD_Information(varModuleSoftwareSubComponentID,
                varModuleID,
                varModuleReferenceID,
                Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["GoodsReceipt_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(int varModuleSoftwareSubComponentID, int varModuleID, int varModuleReferenceID)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varModuleSoftwareSubComponentID, varModuleID, varModuleReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdGoodsReceipt_TCD.DataSource = (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0];
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdGoodsReceipt_TCD.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (grdGoodsReceipt_TCD.Items.Count == 0)
                {
                    ajxmngr.Alert("For TCD Calculation Please Provide TCD Details in Grid");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGoodsReceipt_TCD);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    return;
                }
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();
                //if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet), grdGoodsReceipt_TCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                // ViewState["GoodsReceipt_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount(
                Convert.ToDecimal(ViewState["NetAmount"]), // total amount
                0, (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0], null, null, false);
                grdGoodsReceipt_TCD.Rebind();
                //}

            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["GoodsReceipt_Invoice_TCD_DataSet"];

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdGoodsReceipt_TCD, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0], pconst_grdGoodsReceipt_TCD_TCDCode, pconst_grdGoodsReceipt_TCD_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGoodsReceipt_TCD);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdGoodsReceipt_TCD, (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdGoodsReceipt_TCD_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], 2) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGoodsReceipt_TCD);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    for (int i = 0; i < (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                        {
                            if ((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["FileName"].ToString() == "" ||
                                (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["FilePath"].ToString() == "")
                            {
                                ajxmngr.Alert("Attachement is Mandatory for each TCD Types before Confirm");
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.Save_GoodsReceipt_TCD(0,
                Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                Convert.ToInt32(ViewState["ModuleID"]),
                Convert.ToInt32(ViewState["ModuleReferenceID"]),
                0, 0, (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet));


                if (varError_Number == 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(
                   Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]),
                   Convert.ToInt32(ViewState["ModuleID"]),
                   Convert.ToInt32(ViewState["ModuleReferenceID"])
                   );
                    ajxmngr.Alert("Record Saved Successfully");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    ajxmngr.Alert("Insert Fail");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    btnCalculate_Click(null, null);
                    if (Convert.ToDecimal(lblTCDAmount.Text == "" ? "0" : lblTCDAmount.Text) == 0)
                    {
                        ajxmngr.Alert("TCD Amount Must Be More than Zero");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        return;
                    }
                    Insert_Record(false);
                    txtBillOfEntryNumber.Text = "";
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }
        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    btnCalculate_Click(null, null);

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    if (Convert.ToDecimal(lblTCDAmount.Text == "" ? "0" : lblTCDAmount.Text) == 0)
                    {
                        ajxmngr.Alert("TCD Amount Must Be More than Zero");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                        return;
                    }
                    int varError_Number = 0;

                    varError_Number = objWS_MaterialManagement.Save_GoodsReceipt_TCD(0,
                    Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                    Convert.ToInt32(ViewState["ModuleID"]),
                    Convert.ToInt32(ViewState["ModuleReferenceID"]),
                    0, 0, (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet));

                    varError_Number = objWS_MaterialManagement.Update_GoodsReceipt_TCD_ItemWise(0,
                    Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                    Convert.ToInt32(ViewState["ModuleID"]),
                    Convert.ToInt32(ViewState["ModuleReferenceID"]),
                    Convert.ToDecimal(lblTCDAmount.Text == "" ? "0" : lblTCDAmount.Text),
                    Convert.ToDecimal(ViewState["NetAmount"]), 0,
                    txtBillOfEntryNumber.Text);

                    txtBillOfEntryNumber.Text = "";

                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        DataSet ds = new DataSet();
                        ds = objWS_MaterialManagement.Search_PendingGoodsReceipt_Information(5006, objLogin_Information.LoginOrganizationUnitID, 0);
                        grdPendingGoodsReceipt.DataSource = ds;
                        grdPendingGoodsReceipt.DataBind();
                        ViewState["GoodsReceiptTCD"] = ds;
                        ajxmngr.Alert("TCD Confirmed Successfully");
                        pnlTCDDetails.Visible = false;
                        pnlBillOfEntryNumber.Visible = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPendingGoodsReceipt);

                    }
                    else
                    {
                        ajxmngr.Alert("TCD Confirmed Failed");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                    }
                }
            }
        }

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TGOODSRECEIPT_TCDDASHBOARD"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TGOODSRECEIPT_TCDDASHBOARD"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, true, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).AcceptChanges();
                grdGoodsReceipt_TCD.DataSource = (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet);
                grdGoodsReceipt_TCD.DataBind();
                pnlTCDDetails.Visible = false;
                lblDiscountAmount.Text = "";
                lblTotalTaxAndChragesAmount.Text = "";
                lblTCDAmount.Text = "";

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void lnkbtnFile_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string FileName = imgbtnview.Text;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + Convert.ToString(ViewState["GRNo"]) + "','" + FileName + "',1);", true);
        }
        protected void btnViewFile_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                string varFileType = "";

                if (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] != null && (ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0 && item.ItemIndex != -1)
                {
                    //byte[] varImage = null;
                    string filepath = Convert.ToString((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FilePath"]);
                    string filename = Convert.ToString((ViewState["GoodsReceipt_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"]);
                    string ImageFile = filepath + filename;

                    //byte[] byteImage = GetBytesFromImage(ImageFile);

                    //varImage = byteImage;

                    varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                    viewPage(ImageFile, varFileType, filename);
                    //string varImageFile = ImageFile;
                    //if (varFileType.ToUpper() == "GIF" ||
                    //    varFileType.ToUpper() == "PNG" ||
                    //    varFileType.ToUpper() == "JPG" ||
                    //    varFileType.ToUpper() == "JPEG")
                    //{
                    //    if (varImage != null)
                    //    {
                    //        Session["QueryImage"] = varImage;
                    //        Page page = HttpContext.Current.CurrentHandler as Page;
                    //        ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFiles();", true);
                    //    }
                    //    else
                    //    {
                    //        ajxmngr.Alert("Preview Not Available");
                    //    }
                    //}
                    //else
                    //{


                    //    if (varFileType.ToUpper() == "PDF")
                    //    {
                    //        if (varImage != null)
                    //        {
                    //            Session["PDFContent"] = null;
                    //            Session["PDFContent"] = varImage;
                    //            Page page = HttpContext.Current.CurrentHandler as Page;
                    //            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                    //        }
                    //    }
                    //    if (varFileType.ToUpper() == "DOC" || varFileType.ToUpper() == "DOCX")
                    //    {
                    //        //ShowDocumentInBrowser(varImageFile);
                    //        if (varImage != null)
                    //        {
                    //            Session["WordContent"] = null;
                    //            Session["WordContent"] = varImageFile;
                    //            Page page = HttpContext.Current.CurrentHandler as Page;
                    //            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                    //        }
                    //    }
                    //    if (varFileType.ToUpper() == "XLS" || varFileType.ToUpper() == "XLSX")
                    //    {

                    //        if (varImage != null)
                    //        {
                    //            Session["ExcelContent"] = null;
                    //            Session["ExcelContent"] = varImageFile;
                    //            Page page = HttpContext.Current.CurrentHandler as Page;
                    //            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                    //        }
                    //    }
                    //}
                }
                else
                {
                    ajxmngr.Alert("File cannot be viewed at this stage, please save row first");
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        void viewPage(string FilePath, string filetype, string filename)
        {
            string AzurePath = "";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
            }
            if (!FilePath.Contains(AzurePath))
            {
                FileInfo myfile = new FileInfo(FilePath);
                if (myfile.Exists)
                {
                    Response.ClearContent();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
                    // Add the file size into the response header
                    Response.AddHeader("Content-Length", myfile.Length.ToString());
                    // Set the ContentType
                    Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
                    // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                    Response.TransmitFile(myfile.FullName);
                }
                else
                {
                    ajxmngr.Alert("File not available to download.");
                }
            }

            else if (new BL_Common.AzureStorage().downloadFile_New(FilePath))
            {
                using (ZipFile zip = new ZipFile())
                {

                    string file = System.IO.Path.GetFileName(FilePath);
                    string downloadImagepath = @"C:\MyImages";
                    string finalFileName = string.Empty;
                    finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                    zip.AddFile(finalFileName, "Files").FileName = filename;

                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                    zip.Save(Response.OutputStream);

                    DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                    FileInfo[] args = dinfo.GetFiles();

                    for (int j = 0; j < args.Length; j++)
                    {
                        args[j].Delete();
                    }

                    Response.End();
                }
            }
        }

        //private bool downloadFile(string url)
        //{
        //    bool downloadresult = false;
        //    try
        //    {
        //        string file = System.IO.Path.GetFileName(url);

        //        var webClient = new WebClient();
        //        byte[] imageBytes = webClient.DownloadData(url);

        //        string downloadImagepath = @"C:\MyImages";
        //        string finalFileName = string.Empty;
        //        string directoryTomake;
        //        finalFileName = System.IO.Path.Combine(downloadImagepath, file);
        //        directoryTomake = downloadImagepath;

        //        if (!(Directory.Exists(directoryTomake)))
        //            Directory.CreateDirectory(directoryTomake);

        //        if (file != null)
        //        {
        //            try
        //            {
        //                using (var fileStream = System.IO.File.Create(finalFileName))
        //                {
        //                    using (BinaryWriter bw = new BinaryWriter(fileStream))
        //                    {
        //                        bw.Write(imageBytes); bw.Close();
        //                        downloadresult = true;
        //                    }
        //                }
        //            }
        //            catch (Exception)
        //            {

        //                downloadresult = false;
        //            }
        //        }

        //        DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
        //        FileInfo[] args = dinfo.GetFiles();

        //        for (int j = 0; j < args.Length; j++)
        //        {
        //            args[j].Delete();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        downloadresult = false;
        //    }
        //    return downloadresult;
        //}


        private string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xls":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }
    }
}
