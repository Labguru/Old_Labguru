using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MUser_MapOffice : System.Web.UI.Page
    {
        const byte pconstDataSet_Table_User_OrganizationUnitMapping = 0;
        #region Varibles_Declaration
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_grdAddAdditionalInformation_Edit = "Edit";
        const string pconst_grdAddAdditionalInformation_Delete = "Delete";
        const string pconst_grdAddAdditionalInformation_BranchMappingID = "BranchMappingID";

        const string pconst_grdAddAdditionalInformation_BranchID = "BranchID#";
        const string pconst_grdAddAdditionalInformation_BranchCode = "BranchCode@";
        const string pconst_grdAddAdditionalInformation_Branch = "Branch$$";

        const string pconst_grdAddAdditionalInformation_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdAddAdditionalInformation_IsDefault = "IsDefault";
        const string pconst_grdAddAdditionalInformation_PageGroupPortalID = "PageGroupPortalID#";
        const string pconst_grdAddAdditionalInformation_PageGroupMobileID = "PageGroupMobileID#";

        const string pconst_grdAddAdditionalInformation_Remark = "Remark";
        const string pconst_grdAddAdditionalInformation_CreatedBy = "CreatedBy";
        const string pconst_grdAddAdditionalInformation_CreationDate = "CreationDate";
        const string pconst_grdAddAdditionalInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAddAdditionalInformation_ModificationDate = "ModificationDate";
        const string pconst_grdBlankSpace = "&nbsp;";
        #endregion



        const string pconst_grdCustomerMappingInfo_Select = "Select";
        const string pconst_grdCustomerMappingInfo_OrganizationUnit = "OrganizationUnit";
        const string pconst_grdCustomerMappingInfo_Company = "Company";
        const string pconst_grdCustomerMappingInfo_RoleCode = "RoleCode";
        const string pconst_grdCustomerMappingInfo_Role = "Role";
        const string pconst_grdCustomerMappingInfo_UserID = "UserID";
        const string pconst_grdCustomerMappingInfo_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdCustomerMappingInfo_RoleID = "RoleID#";
        const string pconst_grdCustomerMappingInfo_RoleTypeID = "RoleTypeID";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = true;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MUser_AddAdditionalInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MUser_AddAdditionalInfo_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["UserID"] = Request.QueryString["ModuleID"];
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    SetGrid();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["UserID"]), objLogin_Information.LoginLanguageID, 0, 0, 0, 0, true);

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

        private void SetGrid()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.View_AdditionalInformationUser_Branch_Mapping(BL_Common.Common.Enum_SoftwareSubComponent.PP_MUser_AddAdditionalInformation, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["UserID"]));

            ViewState["Admin_MUser_BranchMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Admin_MUser_BranchMapping_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

            grdAddAdditionalInformation.DataSource = (DataSet)ViewState["Admin_MUser_BranchMapping_DataSet"];
            grdAddAdditionalInformation.DataBind();
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MUser_AddAdditionalInformation);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent_Grid[2] == grdAddAdditionalInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAddAdditionalInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAddAdditionalInformation_Branch)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_BranchID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_BranchCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_BranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                {

                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_BranchCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdAddAdditionalInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                                    {
                                        if (varSearchComponent_Grid[2] == grdCustomerMappingInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOURole_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerMappingInfo_RoleCode)
                                            {
                                                varControlArrayList.Add(grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_RoleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_RoleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdOURole_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                    break;
            }
        }

        protected void grdAddAdditionalInformation_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdAddAdditionalInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAddAdditionalInformation, (ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdAddAdditionalInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddAdditionalInformation.DataSource = (ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet);
            }
        }

        protected void grdAddAdditionalInformation_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAddAdditionalInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAddAdditionalInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAddAdditionalInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox), (item[pconst_grdAddAdditionalInformation_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdAddAdditionalInformation_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdAddAdditionalInformation.Items[e.Item.ItemIndex][pconst_grdAddAdditionalInformation_BranchMappingID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdAddAdditionalInformation.Items[e.Item.ItemIndex][pconst_grdAddAdditionalInformation_BranchMappingID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    return;
                }
            }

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
                ViewState["Admin_MUser_BranchMapping_DataSet"] = null;
                ViewState["Admin_MUser_BranchMapping_DataSet"] = (ViewState["Admin_MUser_BranchMapping_DataSet_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdAddAdditionalInformation.EditItems.Count != 0 || grdAddAdditionalInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MUser_BranchMapping_DataSet"];
                ViewState["Admin_MUser_BranchMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MUser_BranchMapping_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdAddAdditionalInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAddAdditionalInformation.ID)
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
                                if (e.Item.OwnerGridID == grdAddAdditionalInformation.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["BranchMappingID"] = 0;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["Admin_MUser_BranchMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdAddAdditionalInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAddAdditionalInformation.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["Admin_MUser_BranchMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAddAdditionalInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MUser_BranchMapping_DataSet"];
                    if (e.Item.OwnerGridID == grdAddAdditionalInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["Admin_MUser_BranchMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                if (varColumnUniqueName == pconst_grdAddAdditionalInformation_BranchID)
                {
                    ajxmngr.Alert("Please Provide Branch.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAddAdditionalInformation, varItemIndex, pconst_grdAddAdditionalInformation_Branch);
                }
                if (varColumnUniqueName == pconst_grdAddAdditionalInformation_OrganizationUnitID)
                {
                    ajxmngr.Alert("Please Provide Organization Unit.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAddAdditionalInformation, varItemIndex, pconst_grdAddAdditionalInformation_OrganizationUnitID);
                }
                if (varColumnUniqueName == pconst_grdAddAdditionalInformation_PageGroupPortalID)
                {
                    ajxmngr.Alert("Please Provide Page Group Portal.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAddAdditionalInformation, varItemIndex, pconst_grdAddAdditionalInformation_PageGroupPortalID);
                }
                //if (varColumnUniqueName == pconst_grdAddAdditionalInformation_PageGroupMobileID)
                //{
                //    ajxmngr.Alert("Please Provide Page Group Mobile.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAddAdditionalInformation, varItemIndex, pconst_grdAddAdditionalInformation_PageGroupMobileID);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddAdditionalInformation);
            }
        }

        protected void grdAddAdditionalInformation_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAddAdditionalInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox).TextChanged += new EventHandler(txtBranch_TextChanged);
              //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAddAdditionalInformation_Branch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAddAdditionalInformation.ID);
             //   BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAddAdditionalInformation_Branch.ToString()), btnSearchComponent.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAddAdditionalInformation_Branch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAddAdditionalInformation.ID);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdAddAdditionalInformation.EditItems.Count != 0) || (grdAddAdditionalInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddAdditionalInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet).Tables[0], "Remark#", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddAdditionalInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAddAdditionalInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet).Tables[0], 2, 1, false, 3) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddAdditionalInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet).Tables[0].Select("IsDefault= true").Count() == 0)
                {
                    ajxmngr.Alert("Please Select Atleast one IsDefault");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddAdditionalInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet).Tables[0].Select("IsDefault= true").Count() > 1)
                {
                    ajxmngr.Alert("Only One IsDefault is allow.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddAdditionalInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    int varError_Number = 0;
                    try
                    {
                        if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            varError_Number = objWS_ProductionPlanning.Save_Detail_InformationUser_BranchMapp(Convert.ToInt32(ViewState["UserID"]), objLogin_Information.LoginUserID, (ViewState["Admin_MUser_BranchMapping_DataSet"] as DataSet), (Session["Admin_MUser_Role_Mapping"] as DataSet));

                            if (varError_Number == 0)
                            {
                                SetGrid();
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["UserID"]), objLogin_Information.LoginLanguageID, 0, 0, 0, 0, true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //}
            }
        }

        protected void dsPortal_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPortal, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Portal);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAddAdditionalInformation_Row"];
                    txtBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole))
                {
                    if (varGridSearchComponent[2] == grdCustomerMappingInfo.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOURole_Row"];

                        {
                            txtOURole_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void txtBranch_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;



            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAddAdditionalInformation_Branch.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, (sender as TextBox).Text.ToString(), (sender as TextBox).Text.ToString(), 0, false, 0, true);

            (varGridEditableItem[pconst_grdAddAdditionalInformation_BranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAddAdditionalInformation_BranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString(); hdfSearchComponent.Value = "";

            //Set_Issueing_Locations(varGridEditableItem, varConstOrganizationUnit);
            if ((varGridEditableItem[pconst_grdAddAdditionalInformation_BranchID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAddAdditionalInformation_BranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAddAdditionalInformation_Branch].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void grdCustomerMappingInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOURole_Row"] = e;

                {
                    ((e.Item as GridEditableItem)[pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox).TextChanged += new EventHandler(txtOURole_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerMappingInfo_Role.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerMappingInfo.ID);
                }
            }
        }

        protected void grdCustomerMappingInfo_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_OrganizationUnitUser"]) == true)
            {
                for (int i = 0; i < grdCustomerMappingInfo.Items.Count; i++)
                {
                    grdCustomerMappingInfo.Items[i].Edit = true;
                }
                grdCustomerMappingInfo.Rebind();
                ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = false;
            }
        }

        protected void grdCustomerMappingInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerMappingInfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerMappingInfo, e);

                {
                    {
                        (item[pconst_grdCustomerMappingInfo_Select].Controls[0] as CheckBox).Enabled = true;

                        (item[pconst_grdCustomerMappingInfo_RoleCode].Controls[0] as TextBox).ReadOnly = true;
                    }
                }
            }
        }

        protected void grdCustomerMappingInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerMappingInfo.DataSource = (Session["Admin_MUser_Role_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping];
            }
        }


        protected void txtOURole_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerMappingInfo_RoleCode.ToString()), out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text, (grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_RoleTypeID].Controls[0] as RadNumericTextBox).Text, true);


            (grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdCustomerMappingInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            ViewState["SearchComponentButtonClicked"] = false;
        }

        private void Set_Grid_Value_From_DataSet(int varUserID, byte varLoginLanguageID, int varState, int varCity, int varStation, int varArea, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varUserID, varLoginLanguageID, varState, varCity, varStation, varArea, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCustomerMappingInfo.DataSource = (Session["Admin_MUser_Role_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping];
                    grdCustomerMappingInfo.VirtualItemCount = (Session["Admin_MUser_Role_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows.Count;
                    grdCustomerMappingInfo.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varUserID, byte varLoginLanguageID, int varState, int varCity, int varStation, int varArea, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //*** Screen wise changes for parameter               
                {
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MUser_Customer_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, varLoginLanguageID, varUserID);
                    Session["Admin_MUser_Role_Mapping"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MUser_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["Admin_MUser_Role_Mapping"] as DataSet);

                for (int i = 0; i < grdCustomerMappingInfo.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdCustomerMappingInfo_Select] = (grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_Select].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdCustomerMappingInfo_Role] = (grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_Role].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdCustomerMappingInfo_RoleCode] = (grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_RoleCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdCustomerMappingInfo_RoleID.Remove(pconst_grdCustomerMappingInfo_RoleID.IndexOf("#"))] = Convert.ToInt32((grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_RoleID].Controls[0] as RadNumericTextBox).Text);


                    if ((grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_Select].Controls[0] as CheckBox).Checked == true && Convert.ToInt32((grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCustomerMappingInfo.Items[i][pconst_grdCustomerMappingInfo_RoleID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        ajxmngr.Alert("Please Provide Role ..!");
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerMappingInfo, i, pconst_grdCustomerMappingInfo_RoleCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                Session["Admin_MUser_Role_Mapping"] = SQL_MyDataSet_Detail_Information;
                (Session["Admin_MUser_Role_Mapping"] as DataSet).AcceptChanges();


                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        protected void dsMobile_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMobile, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Portal, 1);
        }

        protected void dsOrganizationUnit_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.OrganizationLanguageID,
                 objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
        }

        protected void lnkbtnDoctorsMap_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varBranchID = 0;
            int varBranchMappingID = 0;
            if (item["BranchID#"].Text == "&nbsp;")
            {
                ajxmngr.Alert("Please Save The Record First.");
                return;
            }
            else if (item["BranchMappingID"].Text == "&nbsp;")
            {
                ajxmngr.Alert("Please Save The Record First.");
                return;
            }
            varBranchID = Convert.ToInt32(item["BranchID#"].Text);
            varBranchMappingID = Convert.ToInt32(item["BranchMappingID"].Text);
            ViewState["BranchID"] = varBranchID;
            ViewState["BranchMappingID"] = varBranchMappingID;
            cmbBranchDoctors.Items.Clear();
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBranchDoctors, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MBranchDoctor, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varBranchID);
            //cmbBranchDoctors.Items.Remove(0);
            //cmbBranchDoctors.SelectedValue = "";
            //this.cmbBranchDoctors.SelectedIndex = -1;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            DataSet ds = (DataSet)ViewState["Admin_MUser_BranchMapping_DataSet"];
            DataTable Table_MappingOffice = ds.Tables[0];
            var IDs = Table_MappingOffice.AsEnumerable().Where(x => x.Field<int>("BranchID") == varBranchID && x.Field<int>("BranchMappingID") == varBranchMappingID).ToArray();
            string DoctorsIDS = Convert.ToString(IDs[0].ItemArray[15]==null?"": IDs[0].ItemArray[15]);
            PAgeFill(DoctorsIDS);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "clearcmbtext();", true);
            cmbBranchDoctors.SelectedValue = "";
            this.cmbBranchDoctors.SelectedIndex = -1;
            this.cmbBranchDoctors.Text = "";
            tltpBranchDoctors.Show();
        }


        public void PAgeFill(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbBranchDoctors.Items.Count; j++)
                {
                    if ((cmbBranchDoctors.Items[j].FindControl("lblDoctorID") as Label).Text == arrays[i].ToString())
                    {
                        (cmbBranchDoctors.Items[j].FindControl("chkDoctor") as CheckBox).Checked = true;
                    }
                }
            }
        }

        protected void btnSaveDoctor_Click(object sender, EventArgs e)
        {
            string varSelectedDoctor = "";
            string varSelectedDoctorText = "";
            int varSelectedDoctorsCount = 0;

            for (int i = 0; i < cmbBranchDoctors.Items.Count; i++)
            {
                if ((cmbBranchDoctors.Items[i].FindControl("chkDoctor") as CheckBox).Checked == true)
                {
                    varSelectedDoctor = varSelectedDoctor + "," + (cmbBranchDoctors.Items[i].FindControl("lblDoctorID") as Label).Text;
                    varSelectedDoctorText = (cmbBranchDoctors.Items[i].FindControl("lblDoctorID") as Label).Text;
                    varSelectedDoctorsCount++;
                }
            }
            ViewState["BranchDoctors"] = varSelectedDoctor;

            if (varSelectedDoctorsCount == 0)
            {
                ajxmngr.Alert("Please Select Doctor ..!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBranchDoctors);
                tltpBranchDoctors.Show();
                return;
            }
            if (varSelectedDoctorText == "0")
            {
                ajxmngr.Alert("Please Select Doctor ..!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBranchDoctors);
                tltpBranchDoctors.Show();
                return;
            }
            try
            {
                int varError_Number = 0;
                objWS_Admin = new WS_DentaSoft.WS_Admin();         
                {
                    varError_Number = objWS_Admin.MUser_BranchDoctor_Mapping(
                        Convert.ToInt32(ViewState["BranchMappingID"]==null?0: ViewState["BranchMappingID"]),
                        Convert.ToInt32(ViewState["BranchID"] == null ? 0 : ViewState["BranchID"]), varSelectedDoctor, Convert.ToInt32(ViewState["UserID"]));
                }
                if(varError_Number==0)
                {
                    SetGrid();
                    ajxmngr.Alert("Record Save Successfully..");
                }
                else
                {
                    ajxmngr.Alert("Record Update Failed...");
                }
            }
            catch(Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                
            }
            finally
            {
                objWS_Admin = null;
            }
            

        }
    }
}