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

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_TUpdate_Alternate_Number : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_grdUpdatealternatenumber = 0;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_grdUpdatealternatenumber_Edit = "Edit";
        const string pconst_grdUpdatealternatenumber_Delete = "Delete";
        const string pconst_grdUpdatealternatenumber_JobEntryID = "JobEntryID";
        const string pconst_grdUpdatealternatenumber_ReferenceID = "ReferenceID";
        const string pconst_grdUpdatealternatenumber_JobEntryNo = "Transactionnumber#";
        const string pconst_grdUpdatealternatenumber_ReferenceEntryNo = "ReferenceEntryNo#";
        const string pconst_grdUpdatealternatenumber_CurrentAlternate = "CurrentAlternateEntryNo";
        const string pconst_grdUpdatealternatenumber_Patient = "Patient#";
        const string pconst_grdUpdatealternatenumber_Remarks = "Remarks";
        const string pconst_grdUpdatealternatenumber_ModifyBy = "ModifyBy";
        const string pconst_grdUpdatealternatenumber_ModificationDate = "ModificationDate";

        ////*** Changes required grid column index constants
        const int pconst_grdUpdatealternatenumber_ColIndex_Edit = 0;
        const int pconst_grdUpdatealternatenumber_ColIndex_Delete = 1;
        const int pconst_grdUpdatealternatenumber_ColIndex_JobEntryID = 2;
        const int pconst_grdUpdatealternatenumber_ColIndex_ReferenceID = 3;
        const int pconst_grdUpdatealternatenumber_ColIndex_JobEntryNo = 4;
        const int pconst_grdUpdatealternatenumber_ColIndex_ReferenceEntryNo = 5;
        const int pconst_grdUpdatealternatenumber_ColIndex_CurrentAlternate = 6;
        const int pconst_grdUpdatealternatenumber_ColIndex_Patient = 7;
        const int pconst_grdUpdatealternatenumber_ColIndex_Remarks = 8;
        const int pconst_grdUpdatealternatenumber_ColIndex_ModifyBy = 9;
        const int pconst_grdUpdatealternatenumber_ColIndex_ModificationDate = 10;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Update_Alternate_Number, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_PP_Update_Alternate_Number_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdUpdatealternatenumber);
                    ViewState["Update_Alternate_Number"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Update_Alternate_Number_Org"] = (ViewState["Update_Alternate_Number"] as DataSet).Copy();
                    grdUpdatealternatenumber.DataSource = ViewState["Update_Alternate_Number"];
                    grdUpdatealternatenumber.DataBind();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {
                        new BL_Common.Form_Common_Method().TUpdate_Alternate_Number((ViewState["Update_Alternate_Number"] as DataSet), objLogin_Information.LoginUserID);
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdUpdatealternatenumber.EditItems.Count != 0) || (grdUpdatealternatenumber.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUpdatealternatenumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdUpdatealternatenumber, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Update_Alternate_Number"] as DataSet).Tables[0], pconst_grdUpdatealternatenumber_ColIndex_ReferenceID, pconst_grdUpdatealternatenumber_ColIndex_Delete, false, pconst_grdUpdatealternatenumber_ColIndex_JobEntryNo) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUpdatealternatenumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Update_Alternate_Number"] as DataSet).Tables[0], pconst_grdUpdatealternatenumber_JobEntryNo, pconst_grdUpdatealternatenumber_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUpdatealternatenumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Grid AttemptsDetailInfo
        protected void grdUpdatealternatenumber_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUpdatealternatenumber.DataSource = (ViewState["Update_Alternate_Number"] as DataSet);
            }
        }

        protected void grdUpdatealternatenumber_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {

                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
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
                        grdUpdatealternatenumber.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdUpdatealternatenumber.EditItems.Count != 0 || grdUpdatealternatenumber.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Update_Alternate_Number"];
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Update_Alternate_Number"];
                ViewState["Update_Alternate_Number"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdUpdatealternatenumber_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUpdatealternatenumber, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUpdatealternatenumber, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdUpdatealternatenumber_ModifyBy].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdUpdatealternatenumber_ModifyBy].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdUpdatealternatenumber_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdUpdatealternatenumber_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdUpdatealternatenumber, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdUpdatealternatenumber_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdUpdatealternatenumber_Remarks].Controls[0] as TextBox));
            }
        }

        protected void grdUpdatealternatenumber_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdUpdatealternatenumber.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdUpdatealternatenumber, (ViewState["Update_Alternate_Number"] as DataSet).Tables[0], pconst_grdUpdatealternatenumber_Edit, pconst_grdUpdatealternatenumber_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdUpdatealternatenumber_JobEntryNo)
                {
                    ajxmngr.Alert("Please Provide Impression Number.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUpdatealternatenumber, varItemIndex, pconst_grdUpdatealternatenumber_JobEntryNo, false);
                }
                if (varColumnUniqueName == pconst_grdUpdatealternatenumber_ReferenceEntryNo)
                {
                    ajxmngr.Alert("Please Provide Alternate No.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUpdatealternatenumber, varItemIndex, pconst_grdUpdatealternatenumber_ReferenceEntryNo, false);
                }
                if (varColumnUniqueName == pconst_grdUpdatealternatenumber_Patient)
                {
                    ajxmngr.Alert("Please Provide Patient.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUpdatealternatenumber, varItemIndex, pconst_grdUpdatealternatenumber_Patient, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Update_Alternate_Number"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdUpdatealternatenumber.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdUpdatealternatenumber.ID)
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdUpdatealternatenumber.ID)
                                {
                                    DataSet_Row[pconst_grdUpdatealternatenumber_Delete] = false;
                                    DataSet_Row[pconst_grdUpdatealternatenumber_Edit] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["Update_Alternate_Number"] = SQL_MyDataSet_Detail_Information;
                                grdUpdatealternatenumber.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdUpdatealternatenumber.ID)
                                {
                                    DataSet_Row[pconst_grdUpdatealternatenumber_Edit] = true;
                                }
                                ViewState["Update_Alternate_Number"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdUpdatealternatenumber.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Update_Alternate_Number"];
                    if (e.Item.OwnerGridID == grdUpdatealternatenumber.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdUpdatealternatenumber_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdUpdatealternatenumber_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdUpdatealternatenumber_Delete].ToString()));
                    }
                    ViewState["Update_Alternate_Number"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion

        protected void grdUpdatealternatenumber_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdUpdatealternatenumber_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdUpdatealternatenumber_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdUpdatealternatenumber_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdUpdatealternatenumber_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUpdatealternatenumber_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUpdatealternatenumber.ID);// ""
            }
        }

        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_TUpdate_Alternate_Number(objLogin_Information.LoginOrganizationUnitID, (sender as TextBox).Text.Trim());

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ViewState["Transactionnumber"] = ds.Tables[0].Rows[0]["ImpNo"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_JobEntryNo].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["ImpNo"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ReferenceEntryNo].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["ReferenceEntryNo"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_JobEntryID].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ReferenceID].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ModifyBy].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["ModifyBy"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ModificationDate].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["ModificationDate"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_Remarks].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["Remark"].ToString();
                (varGridEditableItem[pconst_grdUpdatealternatenumber_Patient].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["Patient"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUpdatealternatenumber_ReferenceEntryNo].Controls[0] as TextBox));
            }
            else
            {
                ajxmngr.Alert("No Record(s) Found.");
                (varGridEditableItem[pconst_grdUpdatealternatenumber_JobEntryNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ReferenceEntryNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ModifyBy].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdUpdatealternatenumber_ModificationDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdUpdatealternatenumber_Remarks].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdUpdatealternatenumber_Patient].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUpdatealternatenumber_JobEntryNo].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
        }
    }
}
