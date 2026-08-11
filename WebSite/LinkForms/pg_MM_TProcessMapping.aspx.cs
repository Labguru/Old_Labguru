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

namespace DentaSoft.LinkForms
{
    public partial class pg_MM_TProcessMapping : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_grdProcessMapping = 0;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        //int pvarDataSet_RowCounter;
        const string pconst_grdProcessMapping_Edit = "Edit";
        const string pconst_grdProcessMapping_Delete = "Delete";
        const string pconst_grdProcessMapping_MappingID = "MappingID";
        const string pconst_grdProcessMapping_ProcessID = "ProcessID#";
        const string pconst_grdProcessMapping_ProcessCode = "ProcessCode";
        const string pconst_grdProcessMapping_Process = "Process";
        const string pconst_grdProcessMapping_Units = "Units#";
        const string pconst_grdProcessMapping_Remarks = "Remarks";
        const string pconst_grdProcessMapping_CreatedBy = "CreatedBy";
        const string pconst_grdProcessMapping_CreationDate = "CreationDate";

        ////*** Changes required grid column index constants
        const int pconst_grdProcessMapping_ColIndex_Edit = 0;
        const int pconst_grdProcessMapping_ColIndex_Delete = 1;
        const int pconst_grdProcessMapping_ColIndex_MappingID = 2;
        const int pconst_grdProcessMapping_ColIndex_ProcessID = 3;
        const int pconst_grdProcessMapping_ColIndex_ProcessCode = 4;
        const int pconst_grdProcessMapping_ColIndex_Process = 5;
        const int pconst_grdProcessMapping_ColIndex_Units = 6;
        const int pconst_grdProcessMapping_ColIndex_Remarks = 7;
        const int pconst_grdProcessMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdProcessMapping_ColIndex_CreationDate = 9;



        const string pconst_grdDepartmentMapping_Edit = "Edit";
        const string pconst_grdDepartmentMapping_Delete = "Delete";
        const string pconst_grdDepartmentMapping_MappingID = "MappingID";
        const string pconst_grdDepartmentMapping_DepartmentID = "DepartmentID#";
        const string pconst_grdDepartmentMapping_DepartmentCode = "DepartmentCode";
        const string pconst_grdDepartmentMapping_Department = "Department";
        const string pconst_grdDepartmentMapping_Units = "Units#";
        const string pconst_grdDepartmentMapping_Remarks = "Remarks";
        const string pconst_grdDepartmentMapping_CreatedBy = "CreatedBy";
        const string pconst_grdDepartmentMapping_CreationDate = "CreationDate";

        ////*** Changes required grid column index constants
        const int pconst_grdDepartmentMapping_ColIndex_Edit = 0;
        const int pconst_grdDepartmentMapping_ColIndex_Delete = 1;
        const int pconst_grdDepartmentMapping_ColIndex_MappingID = 2;
        const int pconst_grdDepartmentMapping_ColIndex_DepartmentID = 3;
        const int pconst_grdDepartmentMapping_ColIndex_DepartmentCode = 4;
        const int pconst_grdDepartmentMapping_ColIndex_Department = 5;
        const int pconst_grdDepartmentMapping_ColIndex_Units = 6;
        const int pconst_grdDepartmentMapping_ColIndex_Remarks = 7;
        const int pconst_grdDepartmentMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdDepartmentMapping_ColIndex_CreationDate = 9;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varError = 0;
                try
                {
                    ViewState["ProcessID"] = Request.QueryString["ProcessID"].ToString();
                    ViewState["ItemID"] = Request.QueryString["ItemID"].ToString();
                    ViewState["ProDepart"] = Request.QueryString["ProDepart"].ToString();

                    txtItemCode.Text = Request.QueryString["Code"].ToString();
                    txtItemDescription.Text = Request.QueryString["Description"].ToString();

                    if (ViewState["ProDepart"].ToString() == "2")
                    {
                        lblScreenInformation.Text = "ITEM PROCESS MAPPING";
                        grdProcessMapping.Visible = true;
                        grdDepartmentMapping.Visible = false;
                    }
                    else if (ViewState["ProDepart"].ToString() == "1")
                    {
                        lblScreenInformation.Text = "ITEM DEPARTMENT MAPPING";
                        grdDepartmentMapping.Visible = true;
                        grdProcessMapping.Visible = false;
                    }

                    if (objWS_MaterialManagement.MM_TDepartmentMapping_SavingValidations(Convert.ToInt32(ViewState["ItemID"])) == 1 && ViewState["ProDepart"].ToString() == "2")
                    {
                        varError = objWS_MaterialManagement.Department_Details_Delete(Convert.ToInt32(ViewState["ItemID"]));
                    }
                    if (objWS_MaterialManagement.MM_TProcessMapping_SavingValidations(Convert.ToInt32(ViewState["ItemID"])) == 1 && ViewState["ProDepart"].ToString() == "1")
                    {
                        varError = objWS_MaterialManagement.Process_Details_Delete(Convert.ToInt32(ViewState["ItemID"]));
                    }
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProcessMapping);
                    ViewState["PP_Process_Details"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ItemID"]));

                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Grid(int varItemID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                if (ViewState["ProDepart"].ToString() == "2")
                {
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.Process_Details_SearchDetail(varItemID);
                    grdProcessMapping.DataSource = SQL_MyDataSet_Detail_Information;
                    grdProcessMapping.DataBind();
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.Department_Details_SearchDetail(varItemID);
                    grdDepartmentMapping.DataSource = SQL_MyDataSet_Detail_Information;
                    grdDepartmentMapping.DataBind();
                }
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;

                ViewState["Set_Edit_Delete_Column"] = true;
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProcessMapping.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessMapping_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessMapping_ProcessCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessMapping_Process].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessMapping_Units].Controls[0] as RadNumericTextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdProcessDetail_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProcessMapping.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessMapping_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessMapping_ProcessCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessMapping_Process].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessMapping_Units].Controls[0] as RadNumericTextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdProcessMapping_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                    {
                                        if (varSearchComponent_Grid[2] == grdDepartmentMapping.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessMapping_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdDepartmentMapping_DepartmentCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_Department].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_Units].Controls[0] as RadNumericTextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdProcessMapping_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:

                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    int varItemID = 0;
                    varItemID = Convert.ToInt32(ViewState["ItemID"]);
                    try
                    {
                          varError_Number = objWS_MaterialManagement.Process_Details_Save(varItemID, objLogin_Information.LoginUserID, (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet));

                            if (varError_Number == 0)
                            {
                                Search_Detail_Information_Grid(varItemID);
                                ajxmngr.Alert("Recode Save Successfully...");
                            }
                        
                        
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdProcessMapping.EditItems.Count != 0) || (grdProcessMapping.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (ViewState["ProDepart"].ToString() == "2")
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProcessMapping, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProcessMapping_ColIndex_ProcessID, pconst_grdProcessMapping_ColIndex_Delete, false, pconst_grdProcessMapping_ColIndex_ProcessCode) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessMapping);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdDepartmentMapping, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdDepartmentMapping_ColIndex_DepartmentID, pconst_grdDepartmentMapping_ColIndex_Delete, false, pconst_grdDepartmentMapping_ColIndex_DepartmentCode) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentMapping);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (ViewState["ProDepart"].ToString() == "2")
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProcessMapping_ProcessID, pconst_grdProcessMapping_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessMapping);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else 
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdDepartmentMapping_DepartmentID, pconst_grdProcessMapping_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentMapping);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Grid ProcessMapping

        protected void grdProcessMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProcessMapping.DataSource = (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet);
            }
        }

        protected void grdProcessMapping_ItemCommand(object source, GridCommandEventArgs e)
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
                        grdProcessMapping.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdProcessMapping.EditItems.Count != 0 || grdProcessMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdProcessMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProcessMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessMapping, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdProcessMapping_Process].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdProcessMapping_Process].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox), (item[pconst_grdProcessMapping_Remarks].Controls[0] as TextBox));

            }
        }
        protected void grdProcessMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProcessMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProcessMapping, (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProcessMapping_Edit, pconst_grdProcessMapping_Delete, i);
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
                if (ViewState["ProDepart"].ToString() == "2")
                {

                    if (varColumnUniqueName == pconst_grdProcessMapping_ProcessID)
                    {
                        ajxmngr.Alert("Please Provide Process.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProcessMapping, varItemIndex, pconst_grdProcessMapping_ProcessCode, false);
                    }
                    if (varColumnUniqueName == pconst_grdProcessMapping_Units)
                    {
                        ajxmngr.Alert("Please Provide Units.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProcessMapping, varItemIndex, pconst_grdProcessMapping_Units, false);
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdDepartmentMapping_DepartmentID)
                    {
                        ajxmngr.Alert("Please Provide Department.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDepartmentMapping, varItemIndex, pconst_grdDepartmentMapping_DepartmentCode, false);
                    }
                    if (varColumnUniqueName == pconst_grdDepartmentMapping_Units)
                    {
                        ajxmngr.Alert("Please Provide Units.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDepartmentMapping, varItemIndex, pconst_grdDepartmentMapping_Units, false);
                    }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdProcessMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdProcessMapping.ID)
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
                                if (e.Item.OwnerGridID == grdProcessMapping.ID)
                                {
                                    DataSet_Row[pconst_grdProcessMapping_Delete] = false;
                                    DataSet_Row[pconst_grdProcessMapping_MappingID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                                grdProcessMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdProcessMapping.ID)
                                {
                                    DataSet_Row[pconst_grdProcessMapping_Edit] = true;
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProcessMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    if (e.Item.OwnerGridID == grdProcessMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessMapping_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessMapping_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessMapping_Delete].ToString()));
                    }
                    Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdProcessMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdProcessMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcess_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, ((e.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessMapping_ProcessCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessMapping.ID);
            }
        }
        #endregion

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessMapping);
            }
        }
        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session["SQL_MyDataSet_Detail_Information_Grid"] != null)
                {
                    (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Clear();
                    grdProcessMapping.DataSource = (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0];
                    grdProcessMapping.DataBind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessMapping);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (ViewState["ProDepart"].ToString() == "2")
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessMapping_Row"];
                        txtProcess_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessMapping_Row"];
                        txtDepartmentCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        #region Grid DepartmentMapping

        protected void grdDepartmentMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDepartmentMapping.DataSource = (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet);
            }
        }

        protected void grdDepartmentMapping_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset1(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {

                Update_Single_Row_In_Dataset1(e);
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
                        grdProcessMapping.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdDepartmentMapping.EditItems.Count != 0 || grdDepartmentMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdDepartmentMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDepartmentMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDepartmentMapping, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdDepartmentMapping_Department].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdDepartmentMapping_Department].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDepartmentMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox), (item[pconst_grdDepartmentMapping_Remarks].Controls[0] as TextBox));

            }
        }
        protected void grdDepartmentMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdDepartmentMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDepartmentMapping, (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdDepartmentMapping_Edit, pconst_grdDepartmentMapping_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdDepartmentMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdProcessMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepartmentCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, ((e.Item as GridEditableItem)[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDepartmentMapping_DepartmentCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDepartmentMapping.ID);
            }
        }

        protected void Update_Single_Row_In_Dataset1(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdDepartmentMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdDepartmentMapping.ID)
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
                                if (e.Item.OwnerGridID == grdDepartmentMapping.ID)
                                {
                                    DataSet_Row[pconst_grdDepartmentMapping_Delete] = false;
                                    DataSet_Row[pconst_grdDepartmentMapping_MappingID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                                grdDepartmentMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdDepartmentMapping.ID)
                                {
                                    DataSet_Row[pconst_grdDepartmentMapping_Edit] = true;
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDepartmentMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    if (e.Item.OwnerGridID == grdDepartmentMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDepartmentMapping_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDepartmentMapping_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDepartmentMapping_Delete].ToString()));
                    }
                    Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion
        protected void txtProcess_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProcessMapping_ProcessCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdProcessMapping_ProcessID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProcessMapping_Process].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdProcessMapping_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessMapping_Units].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessMapping_ProcessCode].Controls[0] as TextBox));
            }
        }

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDepartmentMapping_DepartmentCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdDepartmentMapping_DepartmentID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDepartmentMapping_Department].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdDepartmentMapping_DepartmentID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDepartmentMapping_Units].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDepartmentMapping_DepartmentCode].Controls[0] as TextBox));
            }
        }
    }
}
