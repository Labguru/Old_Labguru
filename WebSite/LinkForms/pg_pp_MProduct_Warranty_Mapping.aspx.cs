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
    public partial class pg_pp_MProduct_Warranty_Mapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
      //rupedsd
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdWarrantyMapping_Edit = "Edit";
        const string pconst_grdWarrantyMapping_Delete = "Delete";
        const string pconst_grdWarrantyMapping_WarrantyMappingID = "WarrantyMappingID";
        const string pconst_grdWarrantyMapping_ProductID = "ProductID";
        const string pconst_grdWarrantyMapping_Warrranty = "WarrantyID";
        const string pconst_grdWarrantyMapping_WarrrantyID = "WarrantyID#";
        const string pconst_grdWarrantyMapping_Remark = "Remark";
        const string pconst_grdWarrantyMapping_Createdby = "Createdby";
        const string pconst_grdWarrantyMapping_CreationDate = "CreationDate";
        const string pconst_grdWarrantyMapping_ModifyBy = "ModifyBy";
        const string pconst_grdWarrantyMapping_ModificationDate = "ModificationDate";
        const string pconst_grdWarrantyMapping_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdWarrantyMapping_EffectiveTo = "EffectiveTo";
        const string pconst_grdWarrantyMapping_NewEffectiveFrom = "NewEffectiveFrom";



        const int pconst_grdWarrantyMapping_ColIndex_Edit = 0;
        const int pconst_grdWarrantyMapping_ColIndex_Delete = 1;
        const int pconst_grdWarrantyMapping_ColIndex_WarrantyMappingID = 2;
        const int pconst_grdWarrantyMapping_ColIndex_ProductID = 3;
        const int pconst_grdWarrantyMapping_ColIndex_WarrrantyID = 4;
        const int pconst_grdWarrantyMapping_ColIndex_Warrranty = 5;
        const int pconst_grdWarrantyMapping_ColIndex_Remark = 6;
        const int pconst_grdWarrantyMapping_ColIndex_CreatedBy = 7;
        const int pconst_grdWarrantyMapping_ColIndex_CreationDate = 8;
        const int pconst_grdWarrantyMapping_ColIndex_ModificationDate = 9;
        const int pconst_grdWarrantyMapping_ColIndex_ModifyBy = 10;
        const int pconst_grdWarrantyMapping_ColIndex_ModificationDate1 = 11;
        const int pconst_grdWarrantyMapping_ColIndex_EffectiveFrom = 12;
        const int pconst_grdWarrantyMapping_ColIndex_EffectiveTo = 13;
        const int pconst_grdWarrantyMapping_ColIndex_NewEffectiveFrom = 14;
       




       



        #endregion

        #region grdBDECustomerMapping_code

        //------------------------------------------------------------------grdWarrantyMapping_code----------------------------//
        protected void grdWarrantyMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdWarrantyMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdWarrantyMapping, (ViewState["grdWarrantyMapping"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdWarrantyMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWarrantyMapping.DataSource = (ViewState["grdWarrantyMapping"] as DataSet);
                
            }
        }

        protected void grdWarrantyMapping_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdWarrantyMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdWarrantyMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);




            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
               

                //(item[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = hdfEmployeeID.Value;
                //(item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).Text = txtEmployeeCode.Text;
                //(item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).Text = txtEmployee.Text;
              

                if ((item[pconst_grdWarrantyMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdWarrantyMapping_WarrantyMappingID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    

                    (item[pconst_grdWarrantyMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdWarrantyMapping_Remark].Controls[0] as TextBox).Enabled = false;

                }
                else
                {
                   

                    (item[pconst_grdWarrantyMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdWarrantyMapping_Remark].Controls[0] as TextBox).Enabled = true;
                }


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWarrantyMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdWarrantyMapping_WarrrantyID].Controls[0] as TextBox), (item[pconst_grdWarrantyMapping_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWarrantyMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdWarrantyMapping_WarrrantyID].Controls[0] as TextBox), (item[pconst_grdWarrantyMapping_Remark].Controls[0] as TextBox));
                }

            }
        }

        protected void grdWarrantyMapping_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdWarrantyMapping.Items[e.Item.ItemIndex][pconst_grdWarrantyMapping_WarrantyMappingID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdWarrantyMapping.Items[e.Item.ItemIndex][pconst_grdWarrantyMapping_WarrantyMappingID].Text != pconst_grdBlankSpace)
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
               ViewState["grdWarrantyMapping"] = null;
               ViewState["grdWarrantyMapping"] = (ViewState["grdWarrantyMapping"] as DataSet).Copy();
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
                        grdWarrantyMapping.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdWarrantyMapping"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdWarrantyMapping.EditItems.Count != 0 || grdWarrantyMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdWarrantyMapping.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdWarrantyMapping"];
               ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information;
            }
        }

     
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdWarrantyMapping"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdWarrantyMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdWarrantyMapping.ID)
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
                                if (e.Item.OwnerGridID == grdWarrantyMapping.ID)
                                {
                                    DataSet_Row["Delete"] = false;                                   
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                               ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information;
                                grdWarrantyMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdWarrantyMapping.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                               ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdWarrantyMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdWarrantyMapping"];
                    if (e.Item.OwnerGridID == grdWarrantyMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                   ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information;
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

                if (varColumnUniqueName == pconst_grdWarrantyMapping_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide EffectiveFrom Date.");                
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, varItemIndex, pconst_grdWarrantyMapping_EffectiveFrom, false);

                }
                if (varColumnUniqueName == pconst_grdWarrantyMapping_WarrrantyID)
                {
                    ajxmngr.Alert("Please Provide Warrranty.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, varItemIndex, pconst_grdWarrantyMapping_WarrrantyID, false);

                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyMapping);
            }
        }

        protected void grdWarrantyMapping_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //Session["grdBDECustomerMapping_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);               
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBDECustomerMapping_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWarrantyMapping.ID);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

       

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["grdWarrantyMapping"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdWarrantyMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["grdWarrantyMapping"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWarrantyMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdWarrantyMapping, (ViewState["grdWarrantyMapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Date, pconst_grdWarrantyMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdWarrantyMapping_ColIndex_EffectiveFrom) == false)               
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
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_WarrantyMappingID].ToString() == "0" && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_WarrantyMappingID].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                            && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date
                            && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_WarrantyMappingID]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_Delete].ToString()) == false)
                    {
                      
                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("WarrantyMappingID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                     
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_WarrantyMappingID]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdWarrantyMapping_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarrantyMapping, i, pconst_grdWarrantyMapping_EffectiveFrom, true);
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

        #endregion

        

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
              
                try
                {


                    ViewState["Edit_Delete_Column"] = true;
                    ViewState["Edit_Delete_Column_new"] = true;

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["ProductID"] = Request.QueryString["ModuleID"];
                        hdfProductID.Value = Request.QueryString["ModuleID"];
                        txtProductCode.Text = Request.QueryString["Code"];
                        txtProduct.Text = Request.QueryString["Description"];
                    }
                    else
                    {
                        ViewState["ProductID"] = 0;
                    }


                    ViewState["ProductID"] = Request.QueryString["ModuleID"];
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
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_PP_MProduct_Warranty_Mapping(Convert.ToInt32(ViewState["ProductID"]));

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information;
                ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information.Copy();
                grdWarrantyMapping.DataSource = (DataSet)ViewState["grdWarrantyMapping"];
                grdWarrantyMapping.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdWarrantyMapping);
                ViewState["grdWarrantyMapping"] = SQL_MyDataSet_Detail_Information.Copy();
                grdWarrantyMapping.DataSource = SQL_MyDataSet_Detail_Information;
                grdWarrantyMapping.DataBind();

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
               
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varID = objWS_ProductionPlanning.Save_Detail_Information_PP_MProduct_Warranty_Mapping(Session, Convert.ToInt32(ViewState["ProductID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["grdWarrantyMapping"] as DataSet));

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

        protected void dsWarranty_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomereChecks_Row"];
            try
            {
                // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMistakeProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsWarranty, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Warranty);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWarrantyMapping_WarrrantyID].Controls[0] as RadComboBox));
            }
        }


    }
}











