using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_acc_AccountLedgerDetailStatement : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Account objWS_Account;

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
        }
        #endregion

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account_new);
                    Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    grdGLDetail.ShowFooter = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);

                    dtpFromDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpToDate.SelectedDate = DateTime.Now.Date;
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }


        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            if (txtGeneralLedgerAccountCode.Text == "")
            {
                ajxmngr.Alert("Please provide General Ledger Account.");
                return;
            }
            if (dtpFromDate == null || dtpFromDate.SelectedDate.ToString() == "")
            {
                ajxmngr.Alert("Please provide From Date.");
                return;
            }
            if (dtpToDate == null || dtpToDate.SelectedDate.ToString() == "")
            {
                ajxmngr.Alert("Please provide To Date.");
                return;
            }

            ViewState["FileName"] = txtGeneralLedgerAccount.Text + "_From_" + String.Format("{0:dd-MM-yyyy}", dtpFromDate.SelectedDate) + "_To_" + String.Format("{0:dd-MM-yyyy}", dtpToDate.SelectedDate);
            objWS_Account = new WS_DentaSoft.WS_Account();

            try
            {
                //*** Screen wise changes for parameter
                DataSet ds = new DataSet();
                ds = objWS_Account.Get_GLDetailStatement(txtGeneralLedgerAccountCode.Text, txtGeneralLedgerAccount.Text, 1, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate),
                    chkShowRemarkParticular.Checked);
                grdGLDetail.DataSource = ds;
                grdGLDetail.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdGLDetail.CurrentPageIndex = 0;

                Session["GLDetailStatement"] = ds;
                if ((Session["GLDetailStatement"] as DataSet) != null && (Session["GLDetailStatement"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    int count = Convert.ToInt32((Session["GLDetailStatement"] as DataSet).Tables[0].Rows[0]["TotalVarcharColumns"].ToString());

                    string[] list = new string[count];
                    for (int i = 0; i < count; i++)
                    {
                        list[i] = (Session["GLDetailStatement"] as DataSet).Tables[0].Columns[i].ColumnName;
                    }
                    ViewState["ExcludedColumnList"] = list;
                }
                grdGLDetail.Rebind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                //End
            }


        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCode.Text.ToString(), false,
            Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID.ToString(), out My_DataRow,
            BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtGeneralLedgerAccountCode.Text.ToString(),
            objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);

            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
            txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfGeneralLedgerAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
        }

        protected void imgbtnGeneralLedgerAccount_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                            varControlArrayList.Add(txtGeneralLedgerAccount);

                                            //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfGeneralLedgerAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                        }

                                    }
                                    break;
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
                        (e.Column as GridBoundColumn).FooterText = "";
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
                grdGLDetail.DataSource = (Session["GLDetailStatement"] as DataSet).Tables[0];
            }
        }

        protected void grdGLDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdGLDetail.Rebind();
        }

        protected void grdGLDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {


            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;

                for (int i = 0; i < item.Cells.Count; i++)
                {
                    item.Cells[i].Text = item.Cells[i].Text.Replace("Sum : ", "");
                }

            }

            //if ((Session["GLDetailStatement"] as DataSet) != null && (Session["GLDetailStatement"] as DataSet).Tables[0].Rows.Count > 0)
            //{
            //    int count = Convert.ToInt32((Session["GLDetailStatement"] as DataSet).Tables[0].Rows[0]["TotalVarcharColumns"].ToString());

            //    string[] list = new string[count];
            //    for (int i = count; i < (Session["GLDetailStatement"] as DataSet).Tables[0].Columns.Count; i++)
            //    {
            //        if (e.Item is GridFooterItem)
            //        {
            //            GridFooterItem item = (GridFooterItem)e.Item;
            //            item[(Session["GLDetailStatement"] as DataSet).Tables[0].Columns[i].ColumnName].Text.Replace("Sum : ", "");
            //        }
            //    }

            //}

        }

        protected void grdGLDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExportToExcelCommandName)
            {
                grdGLDetail.ExportSettings.FileName = Convert.ToString(Convert.ToString(ViewState["FileName"]) == "" ? "AccountLedgerDetailStatemet" : ViewState["FileName"]);
            }
        }

        protected void grdGLDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_RPT_ACC_Account_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                    //End
                }
            }
        }
    }
}
    


            
        
    
