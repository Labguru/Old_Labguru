using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;
namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobEntry_MultipleShades : System.Web.UI.Page
    {
        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const byte pconstDataSet_Table_ShadeDetail = 0;

        const string pconst_grdShadeInformation_Edit = "Edit";
        const string pconst_grdShadeInformation_Delete = "Delete";
        const string pconst_grdShadeInformation_ModuleID = "ModuleID";
        const string pconst_grdShadeInformation_ToothShadeDetailID = "ToothShadeDetailID";
        const string pconst_grdShadeInformation_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdShadeInformation_ShadeID = "ShadeID#";
        const string pconst_grdShadeInformation_ShadeCode = "ShadeCode@";
        const string pconst_grdShadeInformation_Shade = "Shade$";
        const string pconst_grdShadeInformation_ToothNumberSequenceID = "ToothNumberSequenceID";
        const string pconst_grdShadeInformation_JobEntryID = "JobEntryID";
        const string pconst_grdShadeInformation_ProductID = "ProductID";
        const string pconst_grdShadeInformation_JobDesignID = "JobDesignID";
        const string pconst_grdShadeInformation_CreatedBy = "CreatedBy";

        const int pconst_grdShadeInformation_ColIndex_Edit = 0;
        const int pconst_grdShadeInformation_ColIndex_Delete = 1;
        const int pconst_grdShadeInformation_ColIndex_ModuleID = 2;
        const int pconst_grdShadeInformation_ColIndex_ToothShadeDetailID = 3;
        const int pconst_grdShadeInformation_ColIndex_ModuleReferenceID = 4;
        const int pconst_grdShadeInformation_ColIndex_ShadeID = 5;
        const int pconst_grdShadeInformation_ColIndex_ShadeCode = 6;
        const int pconst_grdShadeInformation_ColIndex_Shade = 7;
        const int pconst_grdShadeInformation_ColIndex_ToothNumberSequenceID = 8;
        const int pconst_grdShadeInformation_ColIndex_ToothDetailID = 9;
        const int pconst_grdShadeInformation_ColIndex_CreatedBy = 10;
        const int pconst_grdShadeInformation_ColIndex_CreationDate = 11;
        const int pconst_grdShadeInformation_ColIndex_ModifyBy = 12;
        const int pconst_grdShadeInformation_ColIndex_ModificationDate = 13;
        const int pconst_grdShadeInformation_ColIndex_JobEntryID = 14;
        const int pconst_grdShadeInformation_ColIndex_ProductID = 15;
        const int pconst_grdShadeInformation_ColIndex_JobDesignID = 16;

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    ViewState["PP_TJobEntry_MultipleShade_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ShadeGuideID"] = Request.QueryString["ShadeGuideID"];
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];
                    ViewState["ToothNumberSequenceID"] = Request.QueryString["ToothNumberSequenceID"];
                    ViewState["JobDesignID"] = Request.QueryString["JobDesignID"];
                    ViewState["ProductID"] = Request.QueryString["ProductID"];

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ShadeGuideID"]), ViewState["ToothNumberSequenceID"].ToString(), Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["JobDesignID"]));
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShadeInformation);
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


        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] == null)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_JobEntry_MultipleShadeDetail_Dataset"];
                    Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = SQL_MyDataSet_Detail_Information;
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_JobEntry_MultipleShadeDetail_Dataset"];
                    (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0], false);
                }
                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "MS", "CloseForm();", true);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
            }

        }
        //<<<<<  grid part codingg
        //>>>>
        protected void grdShadeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShadeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShadeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdShadeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox), (item[pconst_grdShadeInformation_CreatedBy].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdShadeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdShadeInformation_Shade].Controls[0] as TextBox), (item[pconst_grdShadeInformation_CreatedBy].Controls[0] as TextBox));
                }
            }

            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfItemCommandLabelName.Value = pconst_grdShadeInformation_ShadeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdShadeInformation_Shade + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.

        protected void grdShadeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdShade_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtShadeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, ((e.Item as GridEditableItem)[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdShadeInformation_ShadeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdShadeInformation_Shade].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdShadeInformation_Shade].Controls[0] as TextBox).TextChanged += new EventHandler(txtShadeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, ((e.Item as GridEditableItem)[pconst_grdShadeInformation_Shade].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdShadeInformation_ShadeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdShadeInformation.ID);

                }
            }
        }

        //Grid New Code
        protected void grdShadeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
                //grdShadeInformation.Rebind();

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = null;
                //     Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = (Session["PP_JobEntry_MultipleShadeDetail_Dataset_Original"] as DataSet).Copy();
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
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdShadeInformation.EditItems.Count != 0) || (grdShadeInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

            }
        }



        protected void grdShadeInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet);
                DataRow[] MyDataRow_FilteredRows;
                DataRow[] dr_MultipleShade;
                MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);

                if (MyDataRow_FilteredRows.Length > 0)
                {
                    DataTable dt_MultipleShade = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Copy();
                    dt_MultipleShade.TableName = "MultipleShade";
                    dt_MultipleShade.Rows.Clear();
                    dr_MultipleShade = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);

                    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                    {
                        dr_MultipleShade[i] = dt_MultipleShade.NewRow();
                        for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                        {
                            dr_MultipleShade[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                        }
                        dt_MultipleShade.Rows.Add(dr_MultipleShade[i]);
                    }

                    for (int i = 0; i < grdShadeInformation.Items.Count; i++)
                    {
                        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdShadeInformation, dt_MultipleShade, pconst_grdShadeInformation_Edit, pconst_grdShadeInformation_Delete, i);

                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.


        //Grid New Code
        protected void grdShadeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShadeInformation.DataSource = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);
            }
        }


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdShadeInformation_ShadeID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_MultipleShade_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        //private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        //{
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            SQL_MyDataSet_Detail_Information =  (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Copy();
        //            DataRow[] dr = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] +" and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);
        //            DataRow DataSet_Row = null;
        //            string varCompulsary_Column_UniqueName;

        //            if (e.Item.OwnerTableView.IsItemInserted)
        //            {
        //                DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].NewRow();
        //            }
        //            else
        //            {
        //                DataSet_Row = dr[e.Item.ItemIndex];
        //            }

        //            BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

        //            if (varCompulsary_Column_UniqueName != "")
        //            {
        //                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
        //                e.Canceled = true;
        //            }
        //            else
        //            {
        //                if (e.Canceled == false)
        //                {
        //                    DataSet_Row[pconst_grdShadeInformation_ToothNumberSequenceID] = Convert.ToByte(ViewState["ToothNumberSequenceID"]);
        //                    DataSet_Row[pconst_grdShadeInformation_JobEntryID] = Convert.ToInt32(ViewState["ModuleID"]);
        //                    DataSet_Row[pconst_grdShadeInformation_ModuleReferenceID] = Convert.ToInt32(ViewState["ModuleReferenceID"]);
        //                    DataSet_Row[pconst_grdShadeInformation_ProductID] = Convert.ToInt32(ViewState["ProductID"]);
        //                    DataSet_Row[pconst_grdShadeInformation_JobDesignID] = Convert.ToInt32(ViewState["JobDesignID"]);
        //                    if (e.Item.OwnerTableView.IsItemInserted)
        //                    {
        //                        DataSet_Row[pconst_grdShadeInformation_Delete] = false;
        //                        DataSet_Row[pconstDataSet_Table_ShadeDetail] = 0;

        //                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Rows.Add(DataSet_Row);

        //                        Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
        //                        grdShadeInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]).Length;
        //                    }
        //                    else
        //                    {
        //                        DataSet_Row[pconst_grdShadeInformation_Edit] = true;
        //                        Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
        //                    }
        //                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdShadeInformation.Items.Count + " );", true);
        //                }
        //            }
        //        }
        //        else if (e.CommandName == RadGrid.DeleteCommandName)
        //        {                  

        //            DataRow[] dr;
        //            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_JobEntry_MultipleShadeDetail_Dataset"];
        //            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);
        //            dr[e.Item.ItemIndex][pconst_grdShadeInformation_Delete] = !Convert.ToBoolean((dr[e.Item.ItemIndex][pconst_grdShadeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(dr[e.Item.ItemIndex][pconst_grdShadeInformation_Delete].ToString()));
        //            Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information = null;
        //    }
        //}

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet);
                    DataRow[] dr = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = dr[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            DataSet_Row[pconst_grdShadeInformation_ToothNumberSequenceID] = Convert.ToByte(ViewState["ToothNumberSequenceID"]);
                            DataSet_Row[pconst_grdShadeInformation_JobEntryID] = Convert.ToInt32(ViewState["ModuleID"]);
                            DataSet_Row[pconst_grdShadeInformation_ModuleReferenceID] = Convert.ToInt32(ViewState["ModuleReferenceID"]);
                            DataSet_Row[pconst_grdShadeInformation_ProductID] = Convert.ToInt32(ViewState["ProductID"]);
                            DataSet_Row[pconst_grdShadeInformation_JobDesignID] = Convert.ToInt32(ViewState["JobDesignID"]);
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdShadeInformation_Delete] = false;
                                DataSet_Row[pconstDataSet_Table_ShadeDetail] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Rows.Add(DataSet_Row);

                                Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                grdShadeInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]).Length;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdShadeInformation_Edit] = true;
                                Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdShadeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    DataRow[] dr;
                    SQL_MyDataSet_Detail_Information = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet);
                    dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);
                    dr[e.Item.ItemIndex][pconst_grdShadeInformation_Delete] = !Convert.ToBoolean((dr[e.Item.ItemIndex][pconst_grdShadeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(dr[e.Item.ItemIndex][pconst_grdShadeInformation_Delete].ToString()));
                    Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobEntryID, int varReferenceID, int varShadeGuideID, string varToothNumberSequenceID, int varProductID, int varJobDesignID, bool varOldJobEntry)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] == null && varJobEntryID == 0 && Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] == null)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdShadeInformation);
                    Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobEntryProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }

                if (varJobEntryID != 0 && varReferenceID != 0)
                {
                    if (CheckForExistingTeethSequence(varToothNumberSequenceID, varProductID, varJobDesignID) == false && Session["PP_JobEntry_MultipleShadeDetail_Dataset"] == null)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ShadeDetail(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varReferenceID, varJobEntryID, varShadeGuideID, varOldJobEntry);
                        Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobEntryProductDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    //else
                    //{
                    //    Session["PP_JobEntry_MultipleShadeDetail_Dataset"] = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Copy();
                    //}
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

        #endregion

        private bool CheckForExistingTeethSequence(string varToothNumberSequenceID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] == null)
            {
                return false;
            }
            //else if (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] != null)
            //{
            //    SQL_MyDataSet_Detail_Information = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Copy();
            //    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ToothNumberSequenceID= " + varToothNumberSequenceID + " and ProductID = " + varProductID + " and JobDesignID =" + varJobDesignID);

            //    if (dr.Length > 0)
            //    {
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}
            else
            {
                SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] as DataSet).Copy();
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ToothNumberSequenceID= " + varToothNumberSequenceID + " and ProductID = " + varProductID + " and JobDesignID =" + varJobDesignID);

                if (dr.Length > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobEntryID, int varReferenceID, int varShadeGuideID, string varToothNumberSequenceID, int varProductID, int varJobDesignID)
        {
            try
            {
                if (Search_Detail_Information(varJobEntryID, varReferenceID, varShadeGuideID, varToothNumberSequenceID, varProductID, varJobDesignID, false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdShadeInformation.DataSource = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + varProductID + " and JobDesignID =" + varJobDesignID);
                    grdShadeInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        protected void txtShadeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdShadeInformation_ShadeCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (sender as TextBox).Text.Trim(), "", Convert.ToInt32(ViewState["ShadeGuideID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ShadeGuideID"]), false);
            (varGridEditableItem[pconst_grdShadeInformation_ShadeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdShadeInformation_Shade].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdShadeInformation_ShadeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;

        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdShadeInformation.EditItems.Count != 0) || (grdShadeInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdShadeInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0], pconst_grdShadeInformation_ShadeCode, pconst_grdShadeInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    grdShadeInformation.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Copy();
                DataRow[] MyDataRow_FilteredRows;
                DataRow[] dr_MultipleShade;
                MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);

                if (MyDataRow_FilteredRows.Length > 0)
                {
                    DataTable dt_MultipleShade = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Copy();
                    dt_MultipleShade.TableName = "MultipleShade";
                    dt_MultipleShade.Rows.Clear();
                    dr_MultipleShade = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ShadeDetail].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"]);

                    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                    {
                        dr_MultipleShade[i] = dt_MultipleShade.NewRow();
                        for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                        {
                            dr_MultipleShade[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                        }
                        dt_MultipleShade.Rows.Add(dr_MultipleShade[i]);
                    }
                    Session["dt_MultipleShade"] = dt_MultipleShade;
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdShadeInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], dt_MultipleShade, pconst_grdShadeInformation_ColIndex_ToothShadeDetailID, pconst_grdShadeInformation_ColIndex_Delete, false, pconst_grdShadeInformation_ColIndex_ShadeID, pconst_grdShadeInformation_ColIndex_ToothNumberSequenceID, pconst_grdShadeInformation_ColIndex_ProductID, pconst_grdShadeInformation_ColIndex_JobDesignID) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        grdShadeInformation.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                if ((Session["PP_JobEntry_MultipleShadeDetail_Dataset"] as DataSet).Tables[0].Select("JobEntryID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleReferenceID=" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + " and ToothNumberSequenceID = " + ViewState["ToothNumberSequenceID"] + " and ProductID = " + ViewState["ProductID"] + " and JobDesignID =" + ViewState["JobDesignID"] + " and Delete= " + false).Length == 1)
                {
                    ajxmngr.Alert((ViewState["PP_TJobEntry_MultipleShade_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                    grdShadeInformation.Focus();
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

        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[1]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade:
                    {
                        if (hdfSearchComponent.Value != "")
                        {
                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                            if (varSearchComponent_Grid[2] == grdShadeInformation.ID)
                            {
                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShade_Row"];
                                if (varSearchComponent[2].ToString() == pconst_grdShadeInformation_ShadeCode)
                                {
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdShadeInformation_ShadeID].Controls[0] as RadNumericTextBox);
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox);
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdShadeInformation_Shade].Controls[0] as TextBox);
                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    Session["grdShade_Row"] = null;
                                    hdfSearchComponent.Value = "";
                                }
                                Session["grdShade_Row"] = null;
                            }
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdShade_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtShadeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdShadeInformation_ShadeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtShadeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdShadeInformation_Shade].Controls[0] as TextBox), e);
                    }
                }

            }
        }

    }
}
