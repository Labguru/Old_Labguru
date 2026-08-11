using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.HR
{
    public partial class pg_hr_MSalaryHead_CalculationValues : System.Web.UI.Page
    {
        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdSalaryHeadCalculationValues_Edit = "Edit";
        const string pconst_grdSalaryHeadCalculationValues_Delete = "Delete";
        const string pconst_grdSalaryHeadCalculationValues_CalculationValueID = "CalculationValueID";
        const string pconst_grdSalaryHeadCalculationValues_CalculationFieldNameID = "CalculationFieldNameID#";
        const string pconst_grdSalaryHeadCalculationValues_CalculationFieldName = "CalculationFieldName$";
        const string pconst_grdSalaryHeadCalculationValues_CalculationValue = "CalculationValue";
        const string pconst_grdSalaryHeadCalculationValues_CalculationValueInPer = "CalculationValueInPer";
        const string pconst_grdSalaryHeadCalculationValues_Remark = "Remark";
        const string pconst_grdBlankSpace = "&nbsp;";
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR(); ;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    ViewState["SetReadOnlyColumn_SalaryHeadCalculation"] = true;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead_CalculationValues, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_MSalaryHead_CalculationValues_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["SalaryHeadID"] = Request.QueryString["SalaryHeadID"];
                    ViewState["CalculationValueID"] = 0;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    SetGrid(Convert.ToInt32(ViewState["CalculationValueID"]), true);
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    
                    ViewState["AutomaticNumberingSystem"] = true;
                        
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        private void SetGrid(int varCalculationValueID, bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_HR =  new WS_MetaCube.WS_HR();

            //if (varFromPageLoad == true && varCalculationValueID == 0)
            //{
            //    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalaryHeadCalculationValues);
            //    Session["HR_SalaryHead_CalculationValues_DataSet"] = SQL_MyDataSet_Detail_Information;
            //    Session["HR_SalaryHead_CalculationValues_DataSet_Original"] = (Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet).Copy();

            //    grdSalaryHeadCalculationValues.DataSource = (DataSet)Session["HR_SalaryHead_CalculationValues_DataSet"];
            //    grdSalaryHeadCalculationValues.VirtualItemCount = (Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet).Tables[0].Rows.Count;
            //    grdSalaryHeadCalculationValues.Rebind();
            //}
            //else
            //{
                SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead_CalculationValues, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["SalaryHeadID"]));

                Session["HR_SalaryHead_CalculationValues_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["HR_SalaryHead_CalculationValues_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();


                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                grdSalaryHeadCalculationValues.DataSource = (DataSet)Session["HR_SalaryHead_CalculationValues_DataSet"];
                grdSalaryHeadCalculationValues.DataBind();
            //}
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead_CalculationValues);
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

                    }
                    break;
            }
        }

        protected void grdSalaryHeadCalculationValues_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_SalaryHeadCalculation"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_SalaryHead_CalculationValues_DataSet"];
                for (int i = 0; i < grdSalaryHeadCalculationValues.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalaryHeadCalculationValues, (Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet).Tables[0], pconst_grdSalaryHeadCalculationValues_Edit, pconst_grdSalaryHeadCalculationValues_Delete, i);
                }
                ViewState["SetReadOnlyColumn_SalaryHeadCalculation"] = false;
            }
        }

        protected void grdSalaryHeadCalculationValues_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryHeadCalculationValues.DataSource = (Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet);
            }
        }

        protected void grdSalaryHeadCalculationValues_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalaryHeadCalculationValues, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalaryHeadCalculationValues, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item["CalculationFieldName#"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                //(item["CalculationFieldName#"].Controls[0] as TextBox).Rows = 5;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdSalaryHeadCalculationValues_CalculationFieldName].Controls[0] as TextBox));
            }
        }

        protected void grdSalaryHeadCalculationValues_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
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
                Session["HR_SalaryHead_CalculationValues_DataSet"] = null;
                Session["HR_SalaryHead_CalculationValues_DataSet"] = (Session["HR_SalaryHead_CalculationValues_DataSet_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_SalaryHeadCalculation"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdSalaryHeadCalculationValues.EditItems.Count != 0 || grdSalaryHeadCalculationValues.MasterTableView.IsItemInserted == true)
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_SalaryHead_CalculationValues_DataSet"];
                Session["HR_SalaryHead_CalculationValues_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void dsCalculationFields_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ViewState["SalaryHeadID"] = Request.QueryString["SalaryHeadID"];
            if (Convert.ToInt32(ViewState["SalaryHeadID"]) != 0)
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCalculationFields, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead_CalculationValues, objLogin_Information.LoginLanguageID, true, Convert.ToInt32(ViewState["SalaryHeadID"]));
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_SalaryHead_CalculationValues_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdSalaryHeadCalculationValues.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdSalaryHeadCalculationValues.ID)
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
                                if (e.Item.OwnerGridID == grdSalaryHeadCalculationValues.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["CalculationValueID"] = 0;
                                    DataSet_Row["Edit"] = false;
                                    decimal CalculationValue = Convert.ToDecimal(DataSet_Row["CalculationValue"]);
                                    decimal CalculationValueInPer =  Convert.ToDecimal(DataSet_Row["CalculationValueInPer"]);
                                    if (CalculationValue != 0 && CalculationValueInPer != 0)
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Either of Value or Value(%) can be selected.");
                                        return;
                                    }

                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                }
                                Session["HR_SalaryHead_CalculationValues_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdSalaryHeadCalculationValues.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdSalaryHeadCalculationValues.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                Session["HR_SalaryHead_CalculationValues_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSalaryHeadCalculationValues.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_SalaryHead_CalculationValues_DataSet"];
                    if (e.Item.OwnerGridID == grdSalaryHeadCalculationValues.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    Session["HR_SalaryHead_CalculationValues_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                if (varColumnUniqueName == pconst_grdSalaryHeadCalculationValues_CalculationFieldNameID)
                {
                    ajxmngr.Alert("Please Provide Field Name.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSalaryHeadCalculationValues, varItemIndex, pconst_grdSalaryHeadCalculationValues_CalculationFieldNameID);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadCalculationValues);
            }
        }

        protected void grdSalaryHeadCalculationValues_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

        }

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdSalaryHeadCalculationValues.EditItems.Count != 0) || (grdSalaryHeadCalculationValues.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadCalculationValues);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet).Tables[0], "Name#", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadCalculationValues);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdSalaryHeadCalculationValues, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet).Tables[0], 2, 1, false, 3) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalaryHeadCalculationValues);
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
                    objWS_HR = new WS_MetaCube.WS_HR();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    int varError_Number = 0;
                    int varCalculationValueID = 0;
                    try
                    {
                        ViewState["SalaryHeadID"] = Request.QueryString["SalaryHeadID"];
                        varError_Number = objWS_HR.Save_Detail_Information(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead_CalculationValues), (bool)ViewState["AutomaticNumberingSystem"],
                        Convert.ToInt32(ViewState["SalaryHeadID"]), objLogin_Information.LoginUserID, (Session["HR_SalaryHead_CalculationValues_DataSet"] as DataSet), out varCalculationValueID);

                        if (varError_Number == 0)
                        {
                            ViewState["CalculationValueID"] = varCalculationValueID;
                            SetGrid(Convert.ToInt32(ViewState["CalculationValueID"]), false);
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
                    catch(Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }


    }
}