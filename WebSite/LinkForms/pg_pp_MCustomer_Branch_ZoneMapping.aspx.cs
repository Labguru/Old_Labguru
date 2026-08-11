
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_MCustomer_Branch_ZoneMapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdBranch_ZoneMapping_Edit = "Edit";
        const string pconst_grdBranch_ZoneMapping_Delete = "Delete";
        const string pconst_grdBranch_ZoneMapping_MappingID = "MappingID";
        const string pconst_grdBranch_ZoneMapping_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdBranch_ZoneMapping_SalesZoneID = "SalesZoneID";
        const string pconst_grdBranch_ZoneMapping_SalesZoneCode = "SalesZoneCode#";
        const string pconst_grdBranch_ZoneMapping_SalesZone = "SalesZone";
        const string pconst_grdBranch_ZoneMapping_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdBranch_ZoneMapping_EffectiveTo = "EffectiveTo";
        const string pconst_grdBranch_ZoneMapping_NewEffectiveFrom = "NewEffectiveFrom";
        const string pconst_grdBranch_ZoneMapping_Remark = "Remark";
        const string pconst_grdBranch_ZoneMapping_Createdby = "Createdby";
        const string pconst_grdBranch_ZoneMapping_CreationDate = "CreationDate";
        const string pconst_grdBranch_ZoneMapping_ModifyBy = "ModifyBy";
        const string pconst_grdBranch_ZoneMapping_ModificationDate = "ModificationDate";
     


        const int pconst_grdBranch_ZoneMapping_ColIndex_Edit = 0;
        const int pconst_grdBranch_ZoneMapping_ColIndex_Delete = 1;
        const int pconst_grdBranch_ZoneMapping_ColIndex_MappingID = 2;
        const int pconst_grdBranch_ZoneMapping_ColIndex_CustomerBranchID = 3;
        const int pconst_grdBranch_ZoneMapping_ColIndex_SalesZoneID = 3;
        const int pconst_grdBranch_ZoneMapping_ColIndex_SalesZoneCode = 5;
        const int pconst_grdBranch_ZoneMapping_ColIndex_SalesZone = 6;
        const int pconst_grdBranch_ZoneMapping_ColIndex_EffectiveFrom = 13;
        const int pconst_grdBranch_ZoneMapping_ColIndex_EffectiveTo = 14;
        const int pconst_grdBranch_ZoneMapping_ColIndex_NewEffectiveFrom = 15;
        const int pconst_grdBranch_ZoneMapping_ColIndex_Remark = 7;
        const int pconst_grdBranch_ZoneMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdBranch_ZoneMapping_ColIndex_CreationDate = 9;
        const int pconst_grdBranch_ZoneMapping_ColIndex_ModifyBy = 11;
        const int pconst_grdBranch_ZoneMapping_ColIndex_ModificationDate = 10;
    
  
      

        #endregion

        #region grdBranch_ZoneMapping_code

        //------------------------------------------------------------------grdBranch_ZoneMapping_code----------------------------//
        protected void grdBranch_ZoneMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdBranch_ZoneMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdBranch_ZoneMapping, (ViewState["grdBranch_ZoneMapping_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdBranch_ZoneMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBranch_ZoneMapping.DataSource = (ViewState["grdBranch_ZoneMapping_DataSet"] as DataSet);
            }
        }

        protected void grdBranch_ZoneMapping_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBranch_ZoneMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBranch_ZoneMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);




            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

             
                if ((item[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox));
                }

                if ((item[pconst_grdBranch_ZoneMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdBranch_ZoneMapping_MappingID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox).Enabled = false;

                    (item[pconst_grdBranch_ZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdBranch_ZoneMapping_Remark].Controls[0] as TextBox).Enabled = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox).Enabled = true;

                    (item[pconst_grdBranch_ZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdBranch_ZoneMapping_Remark].Controls[0] as TextBox).Enabled = true;
                }


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBranch_ZoneMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox), (item[pconst_grdBranch_ZoneMapping_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBranch_ZoneMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox), (item[pconst_grdBranch_ZoneMapping_Remark].Controls[0] as TextBox));
                }

            }
        }

        protected void grdBranch_ZoneMapping_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdBranch_ZoneMapping.Items[e.Item.ItemIndex][pconst_grdBranch_ZoneMapping_MappingID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdBranch_ZoneMapping.Items[e.Item.ItemIndex][pconst_grdBranch_ZoneMapping_MappingID].Text != pconst_grdBlankSpace)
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
                ViewState["grdBranch_ZoneMapping_DataSet"] = null;
                ViewState["grdBranch_ZoneMapping_DataSet"] = (ViewState["grdBranch_ZoneMapping_DataSet"] as DataSet).Copy();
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
                        grdBranch_ZoneMapping.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdBranch_ZoneMapping_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdBranch_ZoneMapping.EditItems.Count != 0 || grdBranch_ZoneMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdBranch_ZoneMapping.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdBranch_ZoneMapping_DataSet"];
                ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        void txtgrdSalesZoneCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdBranch_ZoneMapping_SalesZoneCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBranch_ZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox));

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdBranch_ZoneMapping_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdBranch_ZoneMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdBranch_ZoneMapping.ID)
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
                                if (e.Item.OwnerGridID == grdBranch_ZoneMapping.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdBranch_ZoneMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdBranch_ZoneMapping.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdBranch_ZoneMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdBranch_ZoneMapping_DataSet"];
                    if (e.Item.OwnerGridID == grdBranch_ZoneMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                if (varColumnUniqueName == pconst_grdBranch_ZoneMapping_SalesZoneCode)
                {
                    ajxmngr.Alert("Please Provide Sales Zone.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, varItemIndex, pconst_grdBranch_ZoneMapping_SalesZoneCode, false);

                }

                if (varColumnUniqueName == pconst_grdBranch_ZoneMapping_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide EffectiveFrom Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, varItemIndex, pconst_grdBranch_ZoneMapping_EffectiveFrom, false);

                }
             


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBranch_ZoneMapping);
            }
        }

        protected void grdBranch_ZoneMapping_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdBranch_ZoneMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdSalesZoneCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, ((e.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBranch_ZoneMapping_SalesZoneCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdBranch_ZoneMapping.ID);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdBranch_ZoneMapping_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBranch_ZoneMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["grdBranch_ZoneMapping_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBranch_ZoneMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBranch_ZoneMapping, (ViewState["grdBranch_ZoneMapping_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Date, pconst_grdBranch_ZoneMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBranch_ZoneMapping_ColIndex_EffectiveFrom) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //

                DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                DateTime varEffectiveFrom = objLogin_Information.NullDate; ;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {


                    varOldEffectiveFrom = varEffectiveFrom;
                    varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() != "")
                    {
                        //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() == "0" && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date)
                        //{
                        //    ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                        //    && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date
                        //    && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        //{
                        //    ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBranch_ZoneMapping_Delete].ToString()) == false)
                    {

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("MappingID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");

                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBranch_ZoneMapping_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdZoneAdvance, i, pconst_grdZoneAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBranch_ZoneMapping_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBranch_ZoneMapping, i, pconst_grdBranch_ZoneMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                     
                  
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBranch_ZoneMapping_Row"];
          
            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (e1 != null && varGridSearchComponent[2] == "grdBranch_ZoneMapping")
            {
                txtgrdSalesZoneCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox), e);
            }
           
        }

        #endregion



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                try
                {

                  

                    ViewState["Edit_Delete_Column"] = true;
                    ViewState["Edit_Delete_Column_new"] = true;

                    if (Request.QueryString["CustomerBranchID"] != null)
                    {
                        ViewState["CustomerBranchID"] = Request.QueryString["CustomerBranchID"].ToString();
                        hdfCustomerBranchID.Value = Request.QueryString["CustomerBranchID"];
                        txtCustomerBranchCode.Text = Request.QueryString["Code"];
                        txtCustomerBranch.Text = Request.QueryString["Description"];
                    }
                    else
                    {
                        ViewState["CustomerBranchID"] = 0;
                    }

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
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_MCustomer_Branch_ZoneMapping(Convert.ToInt32(ViewState["CustomerBranchID"]));

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdBranch_ZoneMapping.DataSource = (DataSet)ViewState["grdBranch_ZoneMapping_DataSet"];
                grdBranch_ZoneMapping.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBranch_ZoneMapping);
                ViewState["grdBranch_ZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdBranch_ZoneMapping.DataSource = SQL_MyDataSet_Detail_Information;
                grdBranch_ZoneMapping.DataBind();

            }

          
            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdBranch_ZoneMapping.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBranch_ZoneMapping_Row"];


                                                    if (varSearchComponent[2].ToString() == pconst_grdBranch_ZoneMapping_SalesZoneCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZone].Controls[0] as TextBox);
                                                        // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_SalesZoneCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBranch_ZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker));
                                                        }
                                                    }

                                                }

                                              
                                            }

                                        }
                                        Session["grdBranch_ZoneMapping_Row"] = null;

                                        break;
                                }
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
                    int varError = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varError = objWS_ProductionPlanning.Save_Detail_Information_MCustomer_Branch_ZoneMapping(Session, Convert.ToInt32(ViewState["CustomerBranchID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["grdBranch_ZoneMapping_DataSet"] as DataSet));

                            if (varError == 0)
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
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }

       


    }
}











