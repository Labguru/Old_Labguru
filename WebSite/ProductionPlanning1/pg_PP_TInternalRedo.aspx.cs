
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Drawing;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_PP_TInternalRedo : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdInternalRedo_Edit = "Edit";
        const string pconst_grdInternalRedo_Delete = "Delete";
        const string pconst_grdInternalRedo_InternalRedoID = "InternalRedoID";
        const string pconst_grdInternalRedo_In_Datetime = "In_Datetime#";
        const string pconst_grdInternalRedo_JobEntryID = "JobEntryID";
        const string pconst_grdInternalRedo_ReferenceID = "JobEntryReferenceID";
        const string pconst_grdInternalRedo_JobEntryNo = "JobEntryNo#";
        const string pconst_grdInternalRedo_ProductID = "ProductID";
        const string pconst_grdInternalRedo_Code = "Code";
        const string pconst_grdInternalRedo_Description = "Description";
        const string pconst_grdInternalRedo_Client = "Client";
        const string pconst_grdInternalRedo_Unit = "Unit";
        const string pconst_grdInternalRedo_TrayColor = "TrayColor";
        const string pconst_grdInternalRedo_FromProcessID = "FromProcessID#";
        const string pconst_grdInternalRedo_ToProcessID = "ToProcessID#";
        const string pconst_grdInternalRedo_FromTechnicianNameID = "FromTechnicianNameID";
        const string pconst_grdInternalRedo_FromTechnicianCode = "FromTechnicianCode#";
        const string pconst_grdInternalRedo_FromTechnicianName = "FromTechnicianName";
        const string pconst_grdInternalRedo_MistakeProcessID = "MistakeProcessID#";
        const string pconst_grdInternalRedo_MistakeTechnicianNameID = "MistakeTechnicianNameID";
        const string pconst_grdInternalRedo_MistakeTechnicianCode = "MistakeTechnicianCode#";
        const string pconst_grdInternalRedo_MistakeTechnicianName = "MistakeTechnicianName";
        const string pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeID = "MistakeReasonIDUserDefineTypeID";
        const string pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeCode = "MistakeReasonIDUserDefineTypeCode";
        const string pconst_grdInternalRedo_MistakeReasonIDUserDefineType = "MistakeReasonIDUserDefineType#";
        const string pconst_grdInternalRedo_TypeID = "TypeID#";
        // const string pconst_grdInternalRedo_Out_Datetime = "Out_Datetime#";
        const string pconst_grdInternalRedo_Out_Datetime = "Out_Datetime";
        const string pconst_grdInternalRedo_Ageing = "Ageing";
        const string pconst_grdInternalRedo_Remark = "Remark";
        const string pconst_grdInternalRedo_CreatedBy = "CreatedBy";
        const string pconst_grdInternalRedo_CreationDate = "CreationDate";
        const string pconst_grdInternalRedo_ModifyBy = "ModifyBy";
        const string pconst_grdInternalRedo_ModificationDate = "ModificationDate";
        const string pconst_grdInternalRedo_TrayColor1 = "TrayColor1";



        const int pconst_grdInternalRedo_ColIndex_Edit = 0;
        const int pconst_grdInternalRedo_ColIndex_Delete = 1;
        const int pconst_grdInternalRedo_ColIndex_InternalRedoID = 2;
        const int pconst_grdInternalRedo_ColIndex_In_Datetime = 3;
        const int pconst_grdInternalRedo_ColIndex_JobEntryID = 4;
        const int pconst_grdInternalRedo_ColIndex_ReferenceID = 5;
        const int pconst_grdInternalRedo_ColIndex_JobEntryNo = 6;
        const int pconst_grdInternalRedo_ColIndex_ProductID = 7;
        const int pconst_grdInternalRedo_ColIndex_Code = 8;
        const int pconst_grdInternalRedo_ColIndex_Description = 9;
        const int pconst_grdInternalRedo_ColIndex_Client = 10;
        const int pconst_grdInternalRedo_ColIndex_Unit = 11;
        const int pconst_grdInternalRedo_ColIndex_TrayColor = 12;
        const int pconst_grdInternalRedo_ColIndex_FromProcessID = 13;
        const int pconst_grdInternalRedo_ColIndex_ToProcessID = 14;
        const int pconst_grdInternalRedo_ColIndex_FromTechnicianNameID = 15;
        const int pconst_grdInternalRedo_ColIndex_FromTechnicianCode = 16;
        const int pconst_grdInternalRedo_ColIndex_FromTechnicianName = 17;
        const int pconst_grdInternalRedo_ColIndex_MistakeProcessID = 18;
        const int pconst_grdInternalRedo_ColIndex_MistakeTechnicianNameID = 19;
        const int pconst_grdInternalRedo_ColIndex_MistakeTechnicianCode = 20;
        const int pconst_grdInternalRedo_ColIndex_MistakeTechnicianName = 21;
        const int pconst_grdInternalRedo_ColIndex_MistakeReasonIDUserDefineTypeID = 22;
        const int pconst_grdInternalRedo_ColIndex_MistakeReasonIDUserDefineTypeCode = 23;
        const int pconst_grdInternalRedo_ColIndex_MistakeReasonIDUserDefineType = 24;
        const int pconst_grdInternalRedo_ColIndex_TypeID = 25;
        const int pconst_grdInternalRedo_ColIndex_Out_Datetime = 26;
        const int pconst_grdInternalRedo_ColIndex_Ageing = 27;
        const int pconst_grdInternalRedo_ColIndex_Remark = 28;
        const int pconst_grdInternalRedo_ColIndex_CreatedBy = 29;
        const int pconst_grdInternalRedo_ColIndex_CreationDate = 30;
        const int pconst_grdInternalRedo_ColIndex_ModifyBy = 31;
        const int pconst_grdInternalRedo_ColIndex_ModificationDate = 32;
        const int pconst_grdInternalRedo_ColIndex_TrayColor1 = 33;



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    ViewState["Edit_Delete_Column"] = true;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_PP_TInternalRedo_Screen_Initial_Information_ViewState"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    dtpFromDate.SelectedDate = objLogin_Information.ServerDate;
                    dtpToDate.SelectedDate = objLogin_Information.ServerDate;
                    SetGrid();
                    //Set_Control_Value_From_DataSet();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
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





        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (dtpFromDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide From Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                }
                else if (dtpToDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                }
                else
                {
                    SetGrid();
                    //Set_Control_Value_From_DataSet();
                }

            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }




        protected void btnExport_Click(object sender, EventArgs e)
        {
            grdInternalRedo.MasterTableView.GetColumn("Edit").Display = false;
            grdInternalRedo.MasterTableView.GetColumn("Delete").Display = false;
            //DataTable dt = new DataTable();


            //dt = (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0].Copy();

            //string FileName = "Internal Redo";

            //string attachment = "attachment; filename=" + FileName + ".xls";
            //HttpContext.Current.Response.Clear();
            //HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            //HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            //string sTab = "";
            //foreach (DataColumn dc in dt.Columns)
            //{
            //    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
            //    sTab = "\t";
            //}
            //HttpContext.Current.Response.Write("\n");
            //int i;
            //foreach (DataRow dr in dt.Rows)
            //{
            //    sTab = "";
            //    for (i = 0; i < dt.Columns.Count; i++)
            //    {
            //        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
            //        sTab = "\t";
            //    }
            //    HttpContext.Current.Response.Write("\n");
            //}
            //HttpContext.Current.Response.End();
        }


        protected void grdInternalRedo_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdInternalRedo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInternalRedo, (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0], pconst_grdInternalRedo_Edit, pconst_grdInternalRedo_Delete, i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdInternalRedo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInternalRedo.DataSource = (ViewState["InternalRedo_DataSet"] as DataSet);
            }
        }

        protected void grdInternalRedo_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInternalRedo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInternalRedo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdInternalRedo_Code].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_Code].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInternalRedo_Description].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_Description].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInternalRedo_Client].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_Client].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInternalRedo_Unit].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_Unit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInternalRedo_Ageing].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_Ageing].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInternalRedo_FromTechnicianName].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_FromTechnicianName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInternalRedo_MistakeTechnicianName].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInternalRedo_MistakeTechnicianName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm tt";

                if ((item[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                {
                    (item[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDateTimePicker).SelectedDate = System.DateTime.Now;
                }

                 (item[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm tt";

                //if ((item[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                //{
                //    (item[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker).SelectedDate = System.DateTime.Now;
                //}

                (item[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox).Width = 160;
                (item[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox).Width = 160;


                RadColorPicker colorLetraRadColorPicker = (RadColorPicker)item.FindControl("cpDaysColor");
                colorLetraRadColorPicker.SelectedColor = System.Drawing.ColorTranslator.FromHtml(DataBinder.Eval(e.Item.DataItem, pconst_grdInternalRedo_TrayColor).ToString());
                colorLetraRadColorPicker.Enabled = false;


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInternalRedo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdInternalRedo_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdInternalRedo_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdInternalRedo.Items[e.Item.ItemIndex][pconst_grdInternalRedo_InternalRedoID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdInternalRedo.Items[e.Item.ItemIndex][pconst_grdInternalRedo_InternalRedoID].Text != pconst_grdBlankSpace)
            //             && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("Edit/Delete Not Allowed.");
            //        return;
            //    }
            //}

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
                ViewState["InternalRedo_DataSet"] = null;
                ViewState["InternalRedo_DataSet"] = (ViewState["InternalRedo_DataSet"] as DataSet).Copy();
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
                        grdInternalRedo.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["InternalRedo_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdInternalRedo.EditItems.Count != 0 || grdInternalRedo.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdInternalRedo.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["InternalRedo_DataSet"];
                ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }



        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["InternalRedo_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdInternalRedo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdInternalRedo.ID)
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
                            GridEditableItem item = (GridEditableItem)e.Item;
                            RadColorPicker colorLetraRadColorPicker = (RadColorPicker)item.FindControl("cpDaysColor");
                            if (colorLetraRadColorPicker.SelectedColor != null)
                            {
                                //DataSet_Row["DaysColor"] = colorLetraRadColorPicker.SelectedColor;
                                //DataSet_Row["cpDaysColor"] = colorLetraRadColorPicker.SelectedColor;
                                DataSet_Row[pconst_grdInternalRedo_TrayColor] = ColorTranslator.ToHtml(colorLetraRadColorPicker.SelectedColor).ToString();
                                //DataSet_Row["cpDaysColor"] = ColorTranslator.ToHtml(colorLetraRadColorPicker.SelectedColor).ToString();
                            }
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdInternalRedo.ID)
                                {
                                    DataSet_Row[pconst_grdInternalRedo_Delete] = false;
                                    DataSet_Row[pconst_grdInternalRedo_Edit] = false;
                                    DataSet_Row[pconst_grdInternalRedo_InternalRedoID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                }
                                ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdInternalRedo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInternalRedo.Items.Count + " );", true);

                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdInternalRedo.ID)
                                {
                                    DataSet_Row[pconst_grdInternalRedo_Edit] = true;
                                }
                                ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["InternalRedo_DataSet"];
                    if (e.Item.OwnerGridID == grdInternalRedo.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                //if (varColumnUniqueName == pconst_grdInternalRedo_Out_Datetime)
                //{
                //    ajxmngr.Alert("Please Provide Out DateTime");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_Out_Datetime, false);

                //}
                if (varColumnUniqueName == pconst_grdInternalRedo_In_Datetime)
                {
                    ajxmngr.Alert("Please Provide In DateTime");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_In_Datetime, false);

                }

                if (varColumnUniqueName == pconst_grdInternalRedo_JobEntryNo)
                {
                    ajxmngr.Alert("Please Provide Imp. No");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_JobEntryNo, false);

                }
                if (varColumnUniqueName == pconst_grdInternalRedo_FromTechnicianCode)
                {
                    ajxmngr.Alert("Please Provide From Technician");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_FromTechnicianCode, false);

                }
                if (varColumnUniqueName == pconst_grdInternalRedo_MistakeReasonIDUserDefineType)
                {
                    ajxmngr.Alert("Please Provide Mistake Reason");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_MistakeReasonIDUserDefineType, false);
                }
                if (varColumnUniqueName == pconst_grdInternalRedo_MistakeTechnicianCode)
                {
                    ajxmngr.Alert("Please Provide Mistake Technician");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_MistakeTechnicianCode, false);

                }
                if (varColumnUniqueName == pconst_grdInternalRedo_FromProcessID)
                {
                    ajxmngr.Alert("Please Select From Process");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_FromProcessID, false);

                }
                if (varColumnUniqueName == pconst_grdInternalRedo_ToProcessID)
                {
                    ajxmngr.Alert("Please Select To Process");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_ToProcessID, false);

                }
                if (varColumnUniqueName == pconst_grdInternalRedo_MistakeProcessID)
                {
                    ajxmngr.Alert("Please Select Mistake Process");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_MistakeProcessID, false);

                }
                if (varColumnUniqueName == pconst_grdInternalRedo_TypeID)
                {
                    ajxmngr.Alert("Please Select Rework Type");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, varItemIndex, pconst_grdInternalRedo_TypeID, false);

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInternalRedo);
            }
        }

        protected void grdInternalRedo_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInternalRedo_Row"] = e;



                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtFromTechnicianCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInternalRedo_FromTechnicianCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInternalRedo.ID);

                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtMistakeTechnician_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInternalRedo_MistakeTechnicianCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInternalRedo.ID);


                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtMistakeReasonIDUserDefineType_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdFamilyDetail_RelationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdFamilyDetail.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInternalRedo_MistakeReasonIDUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInternalRedo.ID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_InternalRedoType));





                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdFamilyDetail_RelationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdFamilyDetail.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM, ((e.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInternalRedo_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInternalRedo.ID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM));


                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbFromProcess_SelectedIndexChanged);


                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_ToProcessID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_ToProcessID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_ToProcessID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_ToProcessID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbToProcess_SelectedIndexChanged);


                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(MistakeProcess_SelectedIndexChanged);


                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_TypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInternalRedo_TypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Type_SelectedIndexChanged);



                RadDateTimePicker dtpkr = ((e.Item as GridEditableItem)[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDateTimePicker);
                dtpkr.AutoPostBack = true;
                dtpkr.AutoPostBackControl = Telerik.Web.UI.Calendar.AutoPostBackControl.Both;
                dtpkr.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(In_Datetime_SelectedDateChanged);

                RadDateTimePicker dtpkrout = ((e.Item as GridEditableItem)[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker);
                dtpkrout.AutoPostBack = true;
                dtpkrout.AutoPostBackControl = Telerik.Web.UI.Calendar.AutoPostBackControl.Both;
                dtpkrout.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(Out_Datetime_SelectedDateChanged);

            }
            if (e.Item.ItemType == GridItemType.CommandItem)
            {

                try
                {
                    if (Convert.ToBoolean((ViewState["pg_PP_TInternalRedo_Screen_Initial_Information_ViewState"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInternalRedo);

                }

            }

        }
        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if ((sender as TextBox).Text.ToString() == "")
            {
                ajxmngr.Alert("Please Provide Job Entry No");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox));
                return;
            }

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo,
  (sender as TextBox).Text.ToString(),
   false,
   Convert.ToBoolean(ViewState["ImageButtonClicked"]),
     HttpUtility.UrlEncode(pconst_grdInternalRedo_JobEntryNo.ToString()),
    out My_DataRow);


            ViewState["ImageButtonClicked"] = false;

            (varGridEditableItem[pconst_grdInternalRedo_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_ReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_Unit].Controls[0] as TextBox).Text = My_DataRow["Unit"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_Client].Controls[0] as TextBox).Text = My_DataRow["Client"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_Description].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            RadColorPicker colorLetraRadColorPicker = (RadColorPicker)varGridEditableItem.FindControl("cpDaysColor");
            colorLetraRadColorPicker.SelectedColor = System.Drawing.ColorTranslator.FromHtml(My_DataRow["TrayColor"].ToString());
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox));


        }

        protected void txtMistakeReasonIDUserDefineType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo_Type_UDT, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (sender as TextBox).Text, 0, 1, 0);
            (varGridEditableItem[pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_TypeID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeCode].Controls[0] as TextBox));

            }
        }

        void txtFromTechnicianCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInternalRedo_FromTechnicianCode.ToString()), out My_DataRow,
             (byte)BL_Common.Common.Enum_SituationID.Forteen, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
             );  //---All Technician
            (varGridEditableItem[pconst_grdInternalRedo_FromTechnicianNameID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_FromTechnicianName].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdInternalRedo_FromTechnicianNameID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox));

            }
        }

        void txtMistakeTechnician_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInternalRedo_MistakeTechnicianCode.ToString()), out My_DataRow,
             (byte)BL_Common.Common.Enum_SituationID.Forteen, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
             );  //---All Technician
            (varGridEditableItem[pconst_grdInternalRedo_MistakeTechnicianNameID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInternalRedo_MistakeTechnicianName].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdInternalRedo_MistakeTechnicianNameID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox));

            }
        }

        private void SetGrid()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_pp_TnternalRedo(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));
            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdInternalRedo.DataSource = (DataSet)ViewState["InternalRedo_DataSet"];
                grdInternalRedo.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }

            else
            {
                ajxmngr.Alert("Record Not Found");
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInternalRedo);
                ViewState["InternalRedo_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdInternalRedo.DataSource = SQL_MyDataSet_Detail_Information;
                grdInternalRedo.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInternalRedo);
            }
        }

        private void Set_Control_Value_From_DataSet()
        {
            if (ViewState["InternalRedo_DataSet"] != null && (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                lblCreatedBy.Text = (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0].Rows[0]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0].Rows[0]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0].Rows[0]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0].Rows[0]["ModificationDate"].ToString();
            }
            else
            {
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        varID = objWS_ProductionPlanning.Save_Detail_Information_pp_TnternalRedo(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["InternalRedo_DataSet"] as DataSet));
                        if (varID == 0)
                        {

                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInternalRedo);
                            SetGrid();
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            }

            else
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
            }
        }


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["InternalRedo_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DateTime varOut_Datetime = objLogin_Information.NullDate;
                DateTime varIn_Datetime = objLogin_Information.NullDate;
                DateTime varServerDatetime = Convert.ToDateTime(objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate());
                
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)

                {

                    varIn_Datetime = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_In_Datetime.Remove(pconst_grdInternalRedo_In_Datetime.IndexOf("#"))]);
                    varOut_Datetime = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Out_Datetime] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Out_Datetime]);
                    
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_In_Datetime.Remove(pconst_grdInternalRedo_In_Datetime.IndexOf("#"))].ToString() != "")
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_InternalRedoID].ToString() == "0" && varIn_Datetime.Date > objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("In Date Cannot be Greater than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide In Date Time");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Out_Datetime].ToString() != "")
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_InternalRedoID].ToString() == "0" && varOut_Datetime.Date > objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("Out Date Cannot be Greater than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_Out_Datetime, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        

                        if (varIn_Datetime > varServerDatetime)
                        {
                            ajxmngr.Alert("In DateTime Cannot be greater than Server DateTime");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (varOut_Datetime > varServerDatetime)
                        {
                            ajxmngr.Alert("Out DateTime Cannot be greater than Server DateTime");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (varIn_Datetime > varOut_Datetime)
                        {
                            ajxmngr.Alert("In DateTime Cannot be greater than Out DateTime");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }




                    }





                    // if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Out_Datetime.Remove(pconst_grdInternalRedo_Out_Datetime.IndexOf("#"))].ToString() != "")
                    // {

                    //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_InternalRedoID].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Edit]) == true
                    //    && varOut_Datetime.Date < objLogin_Information.ServerDate.Date
                    //    && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Out_Datetime.Remove(pconst_grdInternalRedo_Out_Datetime.IndexOf("#"))].ToString()) == "")

                    //{
                    //    ajxmngr.Alert("Out Date Cannot be less than Server Date");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_Out_Datetime, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_InternalRedoID].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_Edit]) == true
                    //    && varIn_Datetime.Date < objLogin_Information.ServerDate.Date
                    //    && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_In_Datetime.Remove(pconst_grdInternalRedo_In_Datetime.IndexOf("#"))].ToString()) == "")

                    //{
                    //    ajxmngr.Alert("In Date Cannot be less than Server Date");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}


                    // }
                    //else
                    //{
                    //    ajxmngr.Alert("Please Provide Out Date Time");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_Out_Datetime, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}


                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_FromProcessID.Remove(pconst_grdInternalRedo_FromProcessID.IndexOf('#'))])) == (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_ToProcessID.Remove(pconst_grdInternalRedo_ToProcessID.IndexOf('#'))])))
                    //{
                    //    ajxmngr.Alert("From Process Can not Be Same As To Process.");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_FromProcessID, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_FromProcessID.Remove(pconst_grdInternalRedo_FromProcessID.IndexOf('#'))])) == (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_MistakeProcessID.Remove(pconst_grdInternalRedo_MistakeProcessID.IndexOf('#'))])))
                    //{
                    //    ajxmngr.Alert("From Process Can not Be Same As Mistake Process.");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_FromProcessID, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_FromTechnicianNameID]) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_MistakeTechnicianNameID]))
                    //{
                    //    ajxmngr.Alert("From Technician Can not Be Same As Mistake Technician.");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_FromTechnicianCode, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInternalRedo_In_Datetime.Remove(pconst_grdInternalRedo_In_Datetime.IndexOf("#"))].ToString() != "")
                    //{
                    //    if (varIn_Datetime > varOut_Datetime)
                    //    {
                    //        ajxmngr.Alert("In DateTime Cannot be less than Out DateTime");
                    //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }

                    //}
                    //else
                    //{
                    //    ajxmngr.Alert("Please Provide In DateTime");
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInternalRedo, i, pconst_grdInternalRedo_In_Datetime, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdInternalRedo, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["InternalRedo_DataSet"] as DataSet).Tables[0], pconst_grdInternalRedo_Remark, pconst_grdInternalRedo_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInternalRedo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdInternalRedo, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["InternalRedo_DataSet"] as DataSet).Tables[0], pconst_grdInternalRedo_ColIndex_InternalRedoID, pconst_grdInternalRedo_ColIndex_Delete, false, pconst_grdInternalRedo_ColIndex_JobEntryNo, pconst_grdInternalRedo_ColIndex_FromProcessID, pconst_grdInternalRedo_ColIndex_ToProcessID) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInternalRedo);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];
            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (e1 != null && varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdInternalRedo_FromTechnicianCode))
            {
                txtFromTechnicianCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox), e);
            }
            if (e1 != null && varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdInternalRedo_MistakeTechnicianCode))
            {
                txtMistakeTechnician_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox), e);
            }
            if (e1 != null && varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdInternalRedo_MistakeReasonIDUserDefineType))
            {
                txtMistakeReasonIDUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox), e);
            }
            if (e1 != null && varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdInternalRedo_JobEntryNo))
            {
                txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox), e);
            }

        }

        protected void dsType_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_InternalRedoType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_TypeID].Controls[0] as RadComboBox));
            }
        }

        protected void dsMistakeProcess_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMistakeProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox));
            }
        }
        protected void dsFromProcess_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFromProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as TextBox));
            }
        }
        protected void dsToProcess_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsToProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_ToProcessID].Controls[0] as TextBox));
            }
        }


        protected void cmbFromProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
            {
                (sender as RadComboBox).Text = "";
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert("Please Select Proper Process ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInternalRedo_ToProcessID].Controls[0] as RadComboBox));
            }

        }

        protected void cmbToProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
            {
                (sender as RadComboBox).Text = "";
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert("Please Select Proper Process ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox));
            }

        }
        protected void MistakeProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
            {
                (sender as RadComboBox).Text = "";
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert("Please Select Proper Process ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox));
            }

        }
        protected void Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker));
            }

        }

        protected void In_Datetime_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadDateTimePicker).NamingContainer as GridEditableItem;
            DateTime In_Datetime = Convert.ToDateTime((varGridEditableItem[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDateTimePicker).SelectedDate);
            if (In_Datetime == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_In_Datetime].Controls[0] as RadDateTimePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox));
            }
        }
        protected void Out_Datetime_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as RadDateTimePicker).NamingContainer as GridEditableItem;
          

            DateTime Out_Datetime = (varGridEditableItem[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (varGridEditableItem[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker).SelectedDate.ToString()));
            
            if (Out_Datetime != objLogin_Information.NullDate)
            {
                DateTime vardate = Convert.ToDateTime(Out_Datetime);
                DateTime varDatetime = Convert.ToDateTime(objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate());
                DateTime vartime = Convert.ToDateTime(varDatetime.ToString("hh:mm:ss tt"));
                DateTime myDate = new DateTime(vardate.Year, vardate.Month, vardate.Day, vartime.Hour, vartime.Minute, vartime.Second);
                (varGridEditableItem[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker).SelectedDate = myDate;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInternalRedo_Out_Datetime].Controls[0] as RadDateTimePicker));
            }
            
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdInternalRedo.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];


                                                    if (varSearchComponent[2].ToString() == pconst_grdInternalRedo_FromTechnicianCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianNameID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianName].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianNameID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromTechnicianCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeProcessID].Controls[0] as RadComboBox));
                                                        }
                                                    }
                                                    if (varSearchComponent[2].ToString() == pconst_grdInternalRedo_MistakeTechnicianCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianNameID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianName].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianNameID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeTechnicianCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }

                                            }
                                            Session["grdInternalRedo_Row"] = null;

                                            break;
                                        }
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (varSearchComponent_Grid[2] == grdInternalRedo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineTypeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_MistakeReasonIDUserDefineType].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_TypeID].Controls[0] as RadComboBox));
                                                    }


                                                }
                                            }
                                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                            hdfSoftwareSubComponentID.Value = "";
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo:
                                        {
                                            if (varSearchComponent_Grid[2] == grdInternalRedo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdInternalRedo_JobEntryNo)
                                                {
                                                    string traycolor = "";

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_ReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_Code].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_Description].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_Client].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_Unit].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInternalRedo_TrayColor1].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    traycolor = ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_TrayColor1].Controls[0] as TextBox).Text;

                                                    RadColorPicker colorLetraRadColorPicker = (RadColorPicker)(e1.Item as GridEditableItem).FindControl("cpDaysColor");
                                                    colorLetraRadColorPicker.SelectedColor = System.Drawing.ColorTranslator.FromHtml(traycolor);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_JobEntryNo].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as RadComboBox));
                                                    }


                                                }
                                            }
                                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                            hdfSoftwareSubComponentID.Value = "";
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
        }


    }
}






