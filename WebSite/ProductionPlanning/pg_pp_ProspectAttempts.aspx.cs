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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_ProspectAttempts : System.Web.UI.Page
    {
        #region Varibles_Declaration
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion



        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_ProspectAttempts_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_ProspectAttempts_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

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
                    ViewState["PP_ProspectAttempts_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ProspectID"] = Request.QueryString["ID"];

                    Search_Detail_Information_Attempts(true);

                    lblScreenInformation.Text = "VIEW PROSPECT ATTEMPTS";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAttempt);

                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                }
                catch(Exception ex)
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
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MProspect_Search_Attempt_Information(
                               Convert.ToInt32(ViewState["ProspectID"]),
                               Convert.ToInt32(ViewState["AttemptID"]));

                grdAttemptInfo.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttemptInfo.DataBind();
                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;

                //if (SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count > 0)
                //{
                //    ViewState["BranchID"] = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["branchid"].ToString();
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                //        BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                //        BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                //        objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                //    ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                //    Search_Detail_Information_For_ClassInformation();
                //}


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

        protected void btnSaveAttempt_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_ProductionPlanning.Save_Prospect_Attempt_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect,
                                              Convert.ToInt32(ViewState["ProspectID"]), objLogin_Information.LoginUserID,
                                              (DataSet)ViewState["SQL_MyDataSet_Detail_Information"]);


                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        Search_Detail_Information_Attempts(false);
                    }
                    //$$$ If insert into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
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

                   // break;
            } 

        }

        #region Grid AttemptsDetailInfo

        protected void grdAttemptInfo_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAttemptInfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttemptInfo, (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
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

        protected void grdAttemptInfo_ItemCreated(object sender, GridItemEventArgs e)
        {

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
                (item["Remarks#"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item["Remarks#"].Controls[0] as TextBox).Rows = 3;

                if ((item["AttemptedDate#"].Controls[0] as RadDatePicker).SelectedDate == null)
                {

                    (item["AttemptedDate#"].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;

                }

                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["Remarks#"].Controls[0] as TextBox), (item["AttemptID#"].Controls[0] as RadComboBox));

            }

        }

        protected void dsAttempt_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAttempt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Attempt, 1, true);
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
                                DataSet_Row["AttemptID"] = 0;
                                DataSet_Row["ProspectID"] = ViewState["ProspectID"];
                                DataSet_Row["Delete"] = false;
                                DataSet_Row["Edit"] = false;
                                if (Convert.ToDateTime(DataSet_Row[4]) > objLogin_Information.ServerDate)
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAttempt);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

    }
}
