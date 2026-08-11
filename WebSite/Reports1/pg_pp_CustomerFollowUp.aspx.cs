using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.Reports
{
    public partial class pg_pp_CustomerFollowUp : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Clear();
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerFollowUp, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_CustomerFollowUp_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["TypeOfReportID"] = 0;
                    ViewState["HeaderTypeID"] = 0;
                    ViewState["CustomerCode"] = 0;
                    ViewState["Month"] = 0;
                    ViewState["Year"] = 0;
                    dtpFromDate.SelectedDate = System.DateTime.Now.AddDays(-7);
                    dtpToDate.SelectedDate = System.DateTime.Now;

                    Search_Detail_Information_Attempts(true);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomer, txtCustomer.ID, imgbtnCustomer.ID, "", 0, "");
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #region Search_Detail_Information //Grid New Code

        private void Search_Detail_Information_Attempts(bool varFromPageLoad)
        {
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_CustomerFollowUp_Detail_Information(Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

                grdAttemptInfo.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttemptInfo.DataBind();
                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;

                ViewState["Set_Edit_Delete_Column"] = true;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error" + ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                    //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtCustomer.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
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

        

        #region Grid AttemptsDetailInfo

        protected void grdAttemptInfo_PreRender(object sender, EventArgs e)
        {
            
        }

        protected void grdAttemptInfo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttemptInfo.DataSource = (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet);
            }
        }

        protected void grdAttemptInfo_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Attempts(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {
                if ((grdAttemptInfo.Items[e.Item.ItemIndex]["AttemptID"].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                   && (e.CommandName == RadGrid.EditCommandName || e.CommandName == RadGrid.DeleteCommandName))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("You can not Edit or Delete Information once saved.");
                }
                else
                {
                    Update_Single_Row_In_Dataset_Attempts(e);
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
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
                        grdAttemptInfo.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAttemptInfo.EditItems.Count != 0 || grdAttemptInfo.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdAttemptInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAttemptInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item["Remark#"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item["Remark#"].Controls[0] as TextBox).Rows = 5;

                if ((item["Date#"].Controls[0] as RadDatePicker).SelectedDate == null)
                {

                    (item["Date#"].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;

                }

                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["Remarks#"].Controls[0] as TextBox), (item["AttemptID#"].Controls[0] as RadComboBox));

            }

        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == "ResponseDate#")
                {
                    ajxmngr.Alert("Please Provide Query/Response Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "ResponseDate#");
                }
                if (varColumnUniqueName == "ChecklistRemark#")
                {
                    ajxmngr.Alert("Please Provide Query/Response");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "ChecklistRemark#");
                }
                if (varColumnUniqueName == "AttemptID#")
                {
                    ajxmngr.Alert("Please Select Communication Type");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "AttemptID#");
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttemptInfo);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void Update_Single_Row_In_Dataset_Attempts(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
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
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                //DataSet_Row["AttemptID"] = 0;
                                DataSet_Row["CustomerCode"] = ViewState["CustomerCode"];
                                DataSet_Row["Delete"] = false;
                                DataSet_Row["Edit"] = false;
                                if (Convert.ToDateTime(DataSet_Row[2]) > objLogin_Information.ServerDate)
                                {
                                    ajxmngr.Alert("Date can not be greater than current date.");
                                    e.Canceled = true;
                                    return;
                                }
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                                grdAttemptInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAttemptInfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttemptInfo.CurrentPageIndex * grdAttemptInfo.PageSize) + e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttemptInfo.CurrentPageIndex * grdAttemptInfo.PageSize) + e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttemptInfo.CurrentPageIndex * grdAttemptInfo.PageSize) + e.Item.ItemIndex]["Delete"].ToString()));
                    ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAttempt);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomer_TextChanged(sender, e);
        }
        protected void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomer.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomer.ID, out My_DataRow,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomer.Text.Trim(), false, false, true, 0, 0);

            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomer.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomer.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    objLogin_Information.LoginOrganizationID,
                    objLogin_Information.LoginUserID,
                    txtCustomer.Text.Trim(), false, true, true, 0,
                    467);
            }
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomer.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
            }
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                Search_Detail_Information_Attempts(true);
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
        }
    }
}
