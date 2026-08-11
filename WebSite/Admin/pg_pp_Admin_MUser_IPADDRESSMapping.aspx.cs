using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Admin
{
    public partial class pg_pp_Admin_MUser_IPADDRESSMapping : System.Web.UI.Page
    {
        #region Varibles_Declaration


        WS_DentaSoft.WS_Admin objWS_Admin;

        
        const string pconst_grdIPADDRESSMapping_Edit = "Edit";
        const string pconst_grdIPADDRESSMapping_Delete = "Delete";
        const string pconst_grdIPADDRESSMapping_MappingID = "MappingID";
        const string pconst_grdIPADDRESSMapping_UserID = "UserID";
        const string pconst_grdIPADDRESSMapping_IPADDRESS = "IPADDRESS#";
        const string pconst_grdIPADDRESSMapping_Remark = "Remark";
        const string pconst_grdIPADDRESSMapping_Createdby = "Createdby";
        const string pconst_grdIPADDRESSMapping_CreationDate = "CreationDate";
        const string pconst_grdIPADDRESSMapping_ModifyBy = "ModifyBy";
        const string pconst_grdIPADDRESSMapping_ModificationDate = "ModificationDate";

        const int pconst_grdIPADDRESSMapping_ColIndex_Edit = 0;
        const int pconst_grdIPADDRESSMapping_ColIndex_Delete = 1;
        const int pconst_grdIPADDRESSMapping_ColIndex_MappingID = 2;
        const int pconst_grdIPADDRESSMapping_ColIndex_UserID = 3;
        const int pconst_grdIPADDRESSMapping_ColIndex_IPADDRESS = 4;
        const int pconst_grdIPADDRESSMapping_ColIndex_Remark = 5;
        const int pconst_grdIPADDRESSMapping_ColIndex_CreatedBy = 6;
        const int pconst_grdIPADDRESSMapping_ColIndex_CreationDate = 7;
        const int pconst_grdIPADDRESSMapping_ColIndex_ModificationDate = 8;
        const int pconst_grdIPADDRESSMapping_ColIndex_ModifyBy = 9;


        #endregion

        #region grdIPADDRESSMapping_code


        protected void grdIPADDRESSMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdIPADDRESSMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdIPADDRESSMapping, (ViewState["IPADDRESSMapping_DataSet"] as DataSet).Tables[0], pconst_grdIPADDRESSMapping_Edit, pconst_grdIPADDRESSMapping_Delete, i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdIPADDRESSMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdIPADDRESSMapping.DataSource = (ViewState["IPADDRESSMapping_DataSet"] as DataSet);
            }
        }

        protected void grdIPADDRESSMapping_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdIPADDRESSMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdIPADDRESSMapping, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdIPADDRESSMapping_IPADDRESS].Controls[0] as TextBox));
            }
                

        }

        protected void grdIPADDRESSMapping_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["IPADDRESSMapping_DataSet"] = null;
                ViewState["IPADDRESSMapping_DataSet"] = (ViewState["IPADDRESSMapping_DataSet"] as DataSet).Copy();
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
                ViewState["Edit_Delete_Column"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdIPADDRESSMapping.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["IPADDRESSMapping_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdIPADDRESSMapping.EditItems.Count != 0 || grdIPADDRESSMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdIPADDRESSMapping.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["IPADDRESSMapping_DataSet"];
                ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }



        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["IPADDRESSMapping_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdIPADDRESSMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdIPADDRESSMapping.ID)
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
                                if (e.Item.OwnerGridID == grdIPADDRESSMapping.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdIPADDRESSMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdIPADDRESSMapping.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdIPADDRESSMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["IPADDRESSMapping_DataSet"];
                    if (e.Item.OwnerGridID == grdIPADDRESSMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdIPADDRESSMapping_IPADDRESS)
                {
                    ajxmngr.Alert("Please Provide IP Address.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdIPADDRESSMapping, varItemIndex, pconst_grdIPADDRESSMapping_IPADDRESS, false);

                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIPADDRESSMapping);
            }
        }

        

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["IPADDRESSMapping_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdIPADDRESSMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["IPADDRESSMapping_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIPADDRESSMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdIPADDRESSMapping, (ViewState["IPADDRESSMapping_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdIPADDRESSMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdIPADDRESSMapping_ColIndex_IPADDRESS) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                try
                {

                    ViewState["Edit_Delete_Column"] = true;
                    ViewState["UserID"] = Request.QueryString["ModuleID"];
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    SetGrid();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                }
                finally
                {
                    objWS_Admin = null;
                }
            }

        }

        private void SetGrid()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SQL_MyDataSet_Detail_Information = objWS_Admin.Search_Detail_Information_pg_pp_Admin_MUser_IPADDRESSMapping(Convert.ToInt32(ViewState["UserID"]));

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdIPADDRESSMapping.DataSource = (DataSet)ViewState["IPADDRESSMapping_DataSet"];
                grdIPADDRESSMapping.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdIPADDRESSMapping);
                ViewState["IPADDRESSMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdIPADDRESSMapping.DataSource = SQL_MyDataSet_Detail_Information;
                grdIPADDRESSMapping.DataBind();

            }
            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



                    try
                    {
                        varID = objWS_Admin.Save_Detail_Information_Admin_MUser_IPADDRESSMapping(Convert.ToInt32(ViewState["UserID"]), Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["IPADDRESSMapping_DataSet"] as DataSet));

                        if (varID == 0)
                        {

                            SetGrid();
                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_Admin = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }
    }
}












