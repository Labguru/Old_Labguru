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
    public partial class pg_pp_TWarrantyCard_Configuration : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdWarrantyCardConfg_Edit = "Edit";
        const string pconst_grdWarrantyCardConfg_Delete = "Delete";
        const string pconst_grdWarrantyCardConfg_WarrantyCardDetailID = "WarrantyCardDetailID";
        const string pconst_grdWarrantyCardConfg_Template = "Template#";
        const string pconst_grdWarrantyCardConfg_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdWarrantyCardConfg_Description = "Description";
        const string pconst_grdWarrantyCardConfg_CustomerID = "CustomerID";
        const string pconst_grdWarrantyCardConfg_CustomerCode = "CustomerCode";
        const string pconst_grdWarrantyCardConfg_Customer = "Customer";
        const string pconst_grdWarrantyCardConfg_IsLifeTimeWarranty = "IsLifeTimeWarranty";
        
        const string pconst_grdWarrantyCardConfg_Warranty = "Warranty";
        const string pconst_grdWarrantyCardConfg_FileName = "FileName#";
        const string pconst_grdWarrantyCardConfg_EFileName = "EFileName#";

        ////*** Changes required grid column index constants
        const int pconst_grdWarrantyCardConfg_ColIndex_Edit = 0;
        const int pconst_grdWarrantyCardConfg_ColIndex_Delete = 1;
        const int pconst_grdWarrantyCardConfg_ColIndex_WarrantyCardDetailID = 2;
        const int pconst_grdWarrantyCardConfg_ColIndex_Template = 3;
        const int pconst_grdWarrantyCardConfg_ColIndex_OrganizationUnitID = 4;
        const int pconst_grdWarrantyCardConfg_ColIndex_Description = 5;
        const int pconst_grdWarrantyCardConfg_ColIndex_CustomerID = 6;
        const int pconst_grdWarrantyCardConfg_ColIndex_CustomerCode = 7;
        const int pconst_grdWarrantyCardConfg_ColIndex_Customer= 8;
        const int pconst_grdWarrantyCardConfg_ColIndex_IsLifeTimeWarranty = 7;
        const int pconst_grdWarrantyCardConfg_ColIndex_Warranty = 9;
        const int pconst_grdWarrantyCardConfg_ColIndex_FileName = 11;
        const int pconst_grdWarrantyCardConfg_ColIndex_EFileName = 12;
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TWarrantyCard_Configuration_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;

                    Search_Detail_Information(true);

                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAttempt);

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
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
           {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.WarrantyCard_Configuration_Update(
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID);

                grdWarrantyCardConfg.DataSource = SQL_MyDataSet_Detail_Information;
                grdWarrantyCardConfg.DataBind();
                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;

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
        #endregion


        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_JobDelivery(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdWarrantyCardConfg.DataSource = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                    grdWarrantyCardConfg.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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

                // break;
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdWarrantyCardConfg.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdWarrantyCardConfg_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdWarrantyCardConfg_CustomerCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox);
                                                }
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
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
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {

                        //*** Screen wise changes for parameters                             
                        varError_Number = objWS_ProductionPlanning.WarrantyCard_Configuration_Insert(objLogin_Information.LoginUserID, (DataSet)ViewState["SQL_MyDataSet_Detail_Information"]);
                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = "Record saved successfully.";
                            Search_Detail_Information(false);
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdWarrantyCardConfg, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0], pconst_grdWarrantyCardConfg_ColIndex_WarrantyCardDetailID, pconst_grdWarrantyCardConfg_ColIndex_Delete, false, pconst_grdWarrantyCardConfg_ColIndex_Template, pconst_grdWarrantyCardConfg_ColIndex_OrganizationUnitID, pconst_grdWarrantyCardConfg_ColIndex_CustomerCode) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyCardConfg);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

             
                if ((ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows.Count != 0)
                {
                    
                    for (int i = 0; i < (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if ((ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows[i]["IsLifeTimeWarranty"].ToString() == "True"
                            && (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows[i]["Warranty"].ToString() !="0")
                        {
                            ajxmngr.Alert("LifeTimeWarranty Checked  than Warranty Should  Be Zero");
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, i, pconst_grdWarrantyCardConfg_Warranty);
                           // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyCardConfg);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        else if ((ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows[i]["IsLifeTimeWarranty"].ToString() == "False"
                          && (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows[i]["Warranty"].ToString() == "0")
                        {
                            ajxmngr.Alert("LifeTimeWarranty Not checked  than Warranty Should not Be Zero");
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, i, pconst_grdWarrantyCardConfg_Warranty);
                           // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyCardConfg);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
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

        #region Grid AttemptsDetailInfo

        protected void grdWarrantyCardConfg_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdWarrantyCardConfg.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdWarrantyCardConfg, (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdWarrantyCardConfg_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWarrantyCardConfg.DataSource = (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet);
            }
        }

        protected void grdWarrantyCardConfg_ItemCommand(object source, GridCommandEventArgs e)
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

                Update_Single_Row_In_Dataset_Attempts(e);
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
                        grdWarrantyCardConfg.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdWarrantyCardConfg.EditItems.Count != 0 || grdWarrantyCardConfg.MasterTableView.IsItemInserted == true)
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

        protected void grdWarrantyCardConfg_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdWarrantyCardConfg, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdWarrantyCardConfg, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).MaxValue = 25;
                //((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).

                (item[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_IsLifeTimeWarranty].Controls[0] as CheckBox).Checked)
                {
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).Text = "0";
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).Enabled = false; ;
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).Enabled = true;
                }
            }

        }

        protected void grdWarrantyCardConfg_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdWarrantyCardConfg_Row"] = e;
                GridEditableItem item = e.Item as GridEditableItem;
                GridNumericColumnEditor editor = item.EditManager.GetColumnEditor(pconst_grdWarrantyCardConfg_Warranty) as GridNumericColumnEditor;
                editor.NumericTextBox.NumberFormat.AllowRounding = true;
                editor.NumericTextBox.NumberFormat.DecimalDigits = 0;

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(OneTimeRegular);


                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWarrantyCardConfg_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWarrantyCardConfg.ID);

                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_IsLifeTimeWarranty].Controls[0] as CheckBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_IsLifeTimeWarranty].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetLifetimeWarrenty);
                }
            }
        }


        protected void SetLifetimeWarrenty(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            CheckBox cmb = varGridEditableItem[pconst_grdWarrantyCardConfg_IsLifeTimeWarranty].Controls[0] as CheckBox;

            if((varGridEditableItem[pconst_grdWarrantyCardConfg_IsLifeTimeWarranty].Controls[0] as CheckBox).Checked)
            {
                (varGridEditableItem[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).Enabled = false; ;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdWarrantyCardConfg_FileName].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdWarrantyCardConfg_Warranty].Controls[0] as RadNumericTextBox).Enabled = true;
            }
           
        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == "Template#")
                {
                    ajxmngr.Alert("Please Select Template.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, varItemIndex, "Template#");
                }
                if (varColumnUniqueName == pconst_grdWarrantyCardConfg_OrganizationUnitID)
                {
                    ajxmngr.Alert("Please Select OU.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyCardConfg, varItemIndex, pconst_grdWarrantyCardConfg_OrganizationUnitID, false);
                }
                //if (varColumnUniqueName == "Warranty#")
                //{
                //    ajxmngr.Alert("Please Select Warranty.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, varItemIndex, "Warranty#");
                //}
                if (varColumnUniqueName == "FileName#")
                {
                    ajxmngr.Alert("Please Provide File Name.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, varItemIndex, "FileName#");
                }
                if (varColumnUniqueName == "EFileName#")
                {
                    ajxmngr.Alert("Please Provide E File Name (Digital).");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, varItemIndex, "FileName#");
                }
                //if (varColumnUniqueName == pconst_grdWarrantyCardConfg_CustomerCode)
                //{
                //    ajxmngr.Alert("Please Provide Customer Code.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWarrantyCardConfg, varItemIndex, pconst_grdWarrantyCardConfg_CustomerCode);
                //}
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyCardConfg);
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
                                if (e.Item.OwnerGridID == grdWarrantyCardConfg.ID)
                                {
                                    DataSet_Row[pconst_grdWarrantyCardConfg_Delete] = false;
                                    DataSet_Row[pconst_grdWarrantyCardConfg_WarrantyCardDetailID] = 0;
                                }
                                if (!(DataSet_Row[pconst_grdWarrantyCardConfg_ColIndex_FileName]).ToString().Contains(".jpg") && !(DataSet_Row[pconst_grdWarrantyCardConfg_ColIndex_FileName]).ToString().Contains(".JPG"))
                                {
                                    ajxmngr.Alert("File should be in jpg format.");
                                    e.Canceled = true;
                                    return;
                                }
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                                grdWarrantyCardConfg.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdWarrantyCardConfg.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdWarrantyCardConfg.CurrentPageIndex * grdWarrantyCardConfg.PageSize) + e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdWarrantyCardConfg.CurrentPageIndex * grdWarrantyCardConfg.PageSize) + e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdWarrantyCardConfg.CurrentPageIndex * grdWarrantyCardConfg.PageSize) + e.Item.ItemIndex]["Delete"].ToString()));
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            if ((ViewState["SQL_MyDataSet_Detail_Information"] as DataSet) != null && (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0].Rows.Count > 0)
            {

            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            Search_Detail_Information(true);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdWarrantyCardConfg_Row"];
            ViewState["SearchComponentButtonClicked"] = true;
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {

                    if (Convert.ToString(varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdWarrantyCardConfg.Columns[pconst_grdWarrantyCardConfg_ColIndex_CustomerCode].UniqueName.ToString()))
                    {
                        txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void dsTemplate_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsTemplate, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_WarrantyCardTemplate);
        }

        protected void dsOU_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOU, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MOrganizationUnit, objLogin_Information.LoginCompanyID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox cmbOrganizationUnit = varGridEditableItem[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox;
            if ((cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue) != "0")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerDebitCreditNoteWOInvDetailInformation_CustomerCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, (sender as TextBox).Text.ToString(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdWarrantyCardConfg_CustomerCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue), objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                ViewState["SearchComponentButtonClicked"] = false;

                (varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox).Text = "";
                ajxmngr.Alert("Please Select Organization Unit..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox));
            }
        }
        protected void OneTimeRegular(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbOrganizationUnit = varGridEditableItem[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox;

            SetCustomerControl(sender, e);
            ViewState["CustomerType"] = cmbOrganizationUnit.SelectedValue;
        }
        private void SetCustomerControl(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            RadComboBox cmbOrganizationUnit = varGridEditableItem[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox;
            //RadNumericTextBox txtCustomerID = varGridEditableItem[grdWarrantyCardConfg.Columns[pconst_grdWarrantyCardConfg_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox;              
            RadNumericTextBox txtCustomerID = varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox;
            TextBox txtCustomerCode = varGridEditableItem[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox;
            TextBox txtCustomer = varGridEditableItem[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtCustomerID.Text = "";
            txtCustomerCode.Text = "";
            txtCustomer.Text = "";

            Set_Customer(varGridEditableItem);
        }
        private void Set_Customer(GridEditableItem varGridItem)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadComboBox cmbOrganizationUnit = varGridItem[pconst_grdWarrantyCardConfg_OrganizationUnitID].Controls[0] as RadComboBox;
            RadNumericTextBox txtCustomerID = varGridItem[pconst_grdWarrantyCardConfg_CustomerID].Controls[0] as RadNumericTextBox;//varGridItem[grdWarrantyCardConfg.Columns[pconst_grdWarrantyCardConfg_ColIndex_CustomerID].UniqueName].Controls[0] as RadNumericTextBox;
            TextBox txtCustomerCode = varGridItem[pconst_grdWarrantyCardConfg_CustomerCode].Controls[0] as TextBox;
            TextBox txtCustomer = varGridItem[pconst_grdWarrantyCardConfg_Customer].Controls[0] as TextBox;

            if ((txtCustomerID.Text == "" ? "0" : txtCustomerID.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtCustomerID.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
            }
            else
            {
                txtCustomerID.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
            }
        }


        protected void lnkbtnADDRemark_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int  varWarrantyCardDetailID;
                if (item["WarrantyCardDetailID"].Text == "&nbsp;") { item["WarrantyCardDetailID"].Text = ""; }

                varWarrantyCardDetailID = Convert.ToInt32(String.IsNullOrEmpty(item["WarrantyCardDetailID"].Text) ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["WarrantyCardDetailID"].Text);
                ViewState["WarrantyCardDetailID"] = varWarrantyCardDetailID;

                string varOU = "";
                string varTemplate = "";
                varOU = Convert.ToString(item["LegacyCode"].Text);
                varTemplate = Convert.ToString(item["TemplateText"].Text);

                tltpAddRemrk.Text = "OU : " + varOU + "      " + " | " + " Template : " + Convert.ToString(varTemplate); 

                if (varWarrantyCardDetailID > 0)
                {
                    DataSet ds = new DataSet();
                    ds = new BL_Common.Form_Common_Method().Get_WarrantyCardConfigurationRemrk(varWarrantyCardDetailID, "", 0,0);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        grdWarrantyCardConfgRemark.DataSource = ds;
                        grdWarrantyCardConfgRemark.DataBind(); 
                    }
                    else
                    {
                        grdWarrantyCardConfgRemark.DataSource = ds;
                        grdWarrantyCardConfgRemark.DataBind();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdWarrantyCardConfgRemark);
                    }
                    txtRemark.Text = "";
                    tltpADDRemark.Show();
                    //Page page = HttpContext.Current.CurrentHandler as Page;
                    //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Entry_Preference(" + varAlignerPref + "," + varCustomerID + "," + varCustomerBranchID + "," + varDoctorID + ")", true);
                }
                else
                {
                    ajxmngr.Alert("Cannot be add remark in edit mode.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }



        protected void btnSaveRemark_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varError_Number = 0;
            varError_Number = new BL_Common.Form_Common_Method().Insert_WarrantyCardConfigurationRemrk(
           Convert.ToInt32(ViewState["WarrantyCardDetailID"] == null ? 0 : ViewState["WarrantyCardDetailID"]),
            txtRemark.Text,
            Convert.ToInt32(objLogin_Information.LoginUserID),
             1);
            if (varError_Number == 0)
            {
                ajxmngr.Alert("Record saved Successfully .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyCardConfgRemark);
               
            }
            else
            {
                ajxmngr.Alert("Record saved Failed.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyCardConfgRemark);
            }
            //tltpADDRemark.HideDelay();
            txtRemark.Text = "";
           
             Search_Detail_Information(true);
        }
    }
}
