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
    public partial class pg_pp_MCustomer_BDE_DeliveryBoy_Mapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
      //rupedsd
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdBDECustomerMapping_Edit = "Edit";
        const string pconst_grdBDECustomerMapping_Delete = "Delete";
        const string pconst_grdBDECustomerMapping_MappingID = "MappingID";
        const string pconst_grdBDECustomerMapping_EmployeeID = "EmployeeID";
        const string pconst_grdBDECustomerMapping_EmployeeCode = "EmployeeCode#";
        const string pconst_grdBDECustomerMapping_Employee = "Employee";
        const string pconst_grdBDECustomerMapping_Remark = "Remark";
        const string pconst_grdBDECustomerMapping_Createdby = "Createdby";
        const string pconst_grdBDECustomerMapping_CreationDate = "CreationDate";
        const string pconst_grdBDECustomerMapping_ModifyBy = "ModifyBy";
        const string pconst_grdBDECustomerMapping_ModificationDate = "ModificationDate";
        const string pconst_grdBDECustomerMapping_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdBDECustomerMapping_EffectiveTo = "EffectiveTo";
        const string pconst_grdBDECustomerMapping_NewEffectiveFrom = "NewEffectiveFrom";



        const int pconst_grdBDECustomerMapping_ColIndex_Edit = 0;
        const int pconst_grdBDECustomerMapping_ColIndex_Delete = 1;
        const int pconst_grdBDECustomerMapping_ColIndex_MappingID = 2;
        const int pconst_grdBDECustomerMapping_ColIndex_EmployeeID = 3;
        const int pconst_grdBDECustomerMapping_ColIndex_CustomerID = 4;
        const int pconst_grdBDECustomerMapping_ColIndex_EmployeeCode = 5;
        const int pconst_grdBDECustomerMapping_ColIndex_Employee = 6;
        const int pconst_grdBDECustomerMapping_ColIndex_Remark = 7;
        const int pconst_grdBDECustomerMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdBDECustomerMapping_ColIndex_CreationDate = 9;
        const int pconst_grdBDECustomerMapping_ColIndex_ModificationDate = 10;
        const int pconst_grdBDECustomerMapping_ColIndex_ModifyBy = 11;
        const int pconst_grdBDECustomerMapping_ColIndex_ModificationDate1 = 12;
        const int pconst_grdBDECustomerMapping_ColIndex_EffectiveFrom = 13;
        const int pconst_grdBDECustomerMapping_ColIndex_EffectiveTo = 14;
        const int pconst_grdBDECustomerMapping_ColIndex_NewEffectiveFrom = 15;
        const int pconst_grdBDECustomerMapping_ColIndex_TypeID = 16;




        const string pconst_grdDeliveryBoyMapping_Edit = "Edit";
        const string pconst_grdDeliveryBoyMapping_Delete = "Delete";
        const string pconst_grdDeliveryBoyMapping_MappingID = "MappingID";
        const string pconst_grdDeliveryBoyMapping_EmployeeID = "EmployeeID";
        const string pconst_grdDeliveryBoyMapping_EmployeeCode = "EmployeeCode#";
        const string pconst_grdDeliveryBoyMapping_Employee = "Employee";
        const string pconst_grdDeliveryBoyMapping_Remark = "Remark";
        const string pconst_grdDeliveryBoyMapping_Createdby = "Createdby";
        const string pconst_grdDeliveryBoyMapping_CreationDate = "CreationDate";
        const string pconst_grdDeliveryBoyMapping_ModifyBy = "ModifyBy";
        const string pconst_grdDeliveryBoyMapping_ModificationDate = "ModificationDate";
        const string pconst_grdDeliveryBoyMapping_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdDeliveryBoyMapping_EffectiveTo = "EffectiveTo";
        const string pconst_grdDeliveryBoyMapping_NewEffectiveFrom = "NewEffectiveFrom";

        const int pconst_grdDeliveryBoyMapping_ColIndex_Edit = 0;
        const int pconst_grdDeliveryBoyMapping_ColIndex_Delete = 1;
        const int pconst_grdDeliveryBoyMapping_ColIndex_MappingID = 2;
        const int pconst_grdDeliveryBoyMapping_ColIndex_EmployeeID = 3;
        const int pconst_grdDeliveryBoyMapping_ColIndex_CustomerID = 4;
        const int pconst_grdDeliveryBoyMapping_ColIndex_EmployeeCode = 5;
        const int pconst_grdDeliveryBoyMapping_ColIndex_Employee = 6;
        const int pconst_grdDeliveryBoyMapping_ColIndex_Remark = 7;
        const int pconst_grdDeliveryBoyMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdDeliveryBoyMapping_ColIndex_CreationDate = 9;
        const int pconst_grdDeliveryBoyMapping_ColIndex_ModificationDate = 10;
        const int pconst_grdDeliveryBoyMapping_ColIndex_ModifyBy = 11;
        const int pconst_grdDeliveryBoyMapping_ColIndex_ModificationDate1 = 12;
        const int pconst_grdDeliveryBoyMapping_ColIndex_EffectiveFrom = 13;
        const int pconst_grdDeliveryBoyMapping_ColIndex_EffectiveTo = 14;
        const int pconst_grdDeliveryBoyMapping_ColIndex_NewEffectiveFrom = 15;
        const int pconst_grdDeliveryBoyMapping_ColIndex_TypeID = 16;



        #endregion

        #region grdBDECustomerMapping_code

        //------------------------------------------------------------------grdBDECustomerMapping_code----------------------------//
        protected void grdBDECustomerMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdBDECustomerMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdBDECustomerMapping, (ViewState["BDECustomerMapping_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdBDECustomerMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBDECustomerMapping.DataSource = (ViewState["BDECustomerMapping_DataSet"] as DataSet);
            }
        }

        protected void grdBDECustomerMapping_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBDECustomerMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBDECustomerMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);




            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = hdfEmployeeID.Value;
                //(item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).Text = txtEmployeeCode.Text;
                //(item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).Text = txtEmployee.Text;
                if ((item[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox));
                }

                if ((item[pconst_grdBDECustomerMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdBDECustomerMapping_MappingID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox).Enabled = false;

                    (item[pconst_grdBDECustomerMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdBDECustomerMapping_Remark].Controls[0] as TextBox).Enabled = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox).Enabled = true;

                    (item[pconst_grdBDECustomerMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdBDECustomerMapping_Remark].Controls[0] as TextBox).Enabled = true;
                }


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBDECustomerMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdBDECustomerMapping_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBDECustomerMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdBDECustomerMapping_Remark].Controls[0] as TextBox));
                }

            }
        }

        protected void grdBDECustomerMapping_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdBDECustomerMapping.Items[e.Item.ItemIndex][pconst_grdBDECustomerMapping_MappingID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdBDECustomerMapping.Items[e.Item.ItemIndex][pconst_grdBDECustomerMapping_MappingID].Text != pconst_grdBlankSpace)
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
                ViewState["BDECustomerMapping_DataSet"] = null;
                ViewState["BDECustomerMapping_DataSet"] = (ViewState["BDECustomerMapping_DataSet"] as DataSet).Copy();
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
                        grdBDECustomerMapping.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["BDECustomerMapping_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdBDECustomerMapping.EditItems.Count != 0 || grdBDECustomerMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdBDECustomerMapping.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["BDECustomerMapping_DataSet"];
                ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;          
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdBDECustomerMapping_EmployeeCode.ToString()), out My_DataRow,
             (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
             );  //---For Sales Person
            (varGridEditableItem[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBDECustomerMapping_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox));

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["BDECustomerMapping_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdBDECustomerMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdBDECustomerMapping.ID)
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
                                if (e.Item.OwnerGridID == grdBDECustomerMapping.ID)
                                {
                                    DataSet_Row["Delete"] = false;                                   
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdBDECustomerMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdBDECustomerMapping.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                           // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdBDECustomerMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["BDECustomerMapping_DataSet"];
                    if (e.Item.OwnerGridID == grdBDECustomerMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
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

                if (varColumnUniqueName == pconst_grdBDECustomerMapping_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide EffectiveFrom Date.");                
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, varItemIndex, pconst_grdBDECustomerMapping_EffectiveFrom, false);

                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBDECustomerMapping);
            }
        }

        protected void grdBDECustomerMapping_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdBDECustomerMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);               
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBDECustomerMapping_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdBDECustomerMapping.ID);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

       

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["BDECustomerMapping_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBDECustomerMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["BDECustomerMapping_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBDECustomerMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBDECustomerMapping, (ViewState["BDECustomerMapping_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Date, pconst_grdBDECustomerMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],  pconst_grdBDECustomerMapping_ColIndex_EffectiveFrom) == false)               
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
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() == "0" && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                            && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date
                            && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBDECustomerMapping_Delete].ToString()) == false)
                    {
                      
                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("MappingID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                     
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBDECustomerMapping_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBDECustomerMapping_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBDECustomerMapping, i, pconst_grdBDECustomerMapping_EffectiveFrom, true);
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

        #region grdDeliveryBoyMapping_code
        //------------------------------------------------------------------grdDeliveryBoyMapping----------------------------//

        protected void grdDeliveryBoyMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column_new"] == true)
            {
                for (int i = 0; i < grdDeliveryBoyMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDeliveryBoyMapping, (ViewState["DeliveryBoyMapping_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column_new"] = false;
            }
        }

        protected void grdDeliveryBoyMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDeliveryBoyMapping.DataSource = (ViewState["DeliveryBoyMapping_DataSet"] as DataSet);
            }
        }

        protected void grdDeliveryBoyMapping_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDeliveryBoyMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDeliveryBoyMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox));
                }

                if ((item[pconst_grdDeliveryBoyMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdDeliveryBoyMapping_MappingID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox).Enabled = false;

                    (item[pconst_grdDeliveryBoyMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdDeliveryBoyMapping_Remark].Controls[0] as TextBox).Enabled = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox).Enabled = true;

                    (item[pconst_grdDeliveryBoyMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdDeliveryBoyMapping_Remark].Controls[0] as TextBox).Enabled = true;
                }


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDeliveryBoyMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdDeliveryBoyMapping_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDeliveryBoyMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdDeliveryBoyMapping_Remark].Controls[0] as TextBox));
                }

            }


        }

        protected void grdDeliveryBoyMapping_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdDeliveryBoyMapping.Items[e.Item.ItemIndex][pconst_grdDeliveryBoyMapping_MappingID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdDeliveryBoyMapping.Items[e.Item.ItemIndex][pconst_grdDeliveryBoyMapping_MappingID].Text != pconst_grdBlankSpace)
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
                Update_Single_Row_In_Dataset1(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["DeliveryBoyMapping_DataSet"] = null;
                ViewState["DeliveryBoyMapping_DataSet"] = (ViewState["DeliveryBoyMapping_DataSet"] as DataSet).Copy();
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
                ViewState["Edit_Delete_Column_new"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdDeliveryBoyMapping.EditItems.Count != 0 || grdDeliveryBoyMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdDeliveryBoyMapping.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DeliveryBoyMapping_DataSet"];
                ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset1(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DeliveryBoyMapping_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdDeliveryBoyMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdDeliveryBoyMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_DelivaryBoy(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdDeliveryBoyMapping.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    //DataSet_Row["RemarkID"] = 0;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdDeliveryBoyMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdDeliveryBoyMapping.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                           // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdBDECustomerMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DeliveryBoyMapping_DataSet"];
                    if (e.Item.OwnerGridID == grdDeliveryBoyMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void grdDeliveryBoyMapping_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdDeliveryBoyMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_DelivaryBoy_TextChanged);              
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDeliveryBoyMapping_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDeliveryBoyMapping.ID);
            }
        }

        void txtgrdEmployeeCode_DelivaryBoy_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;         
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDeliveryBoyMapping_EmployeeCode.ToString()), out My_DataRow
               , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);//--Dilivary Boy

            (varGridEditableItem[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDeliveryBoyMapping_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox));

            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBDECustomerMapping_Row"];
            GridItemEventArgs e2 = (GridItemEventArgs)Session["grdDeliveryBoyMapping_Row"];
            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (e1 != null && varGridSearchComponent[2] == "grdBDECustomerMapping")
            {                
                txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox), e);
            }
            if (e2 != null && varGridSearchComponent[2] == "grdDeliveryBoyMapping")
            {                
                txtgrdEmployeeCode_DelivaryBoy_TextChanged(((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox), e);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_DeliveryBoy()

        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DeliveryBoyMapping_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDeliveryBoyMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["DeliveryBoyMapping_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDeliveryBoyMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdDeliveryBoyMapping, (ViewState["DeliveryBoyMapping_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Date, pconst_grdDeliveryBoyMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],  pconst_grdDeliveryBoyMapping_ColIndex_EffectiveFrom) == false)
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
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() == "0" && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                            && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date
                            && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDeliveryBoyMapping_Delete].ToString()) == false)
                    {
                        // DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("MappingID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDeliveryBoyMapping_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDeliveryBoyMapping_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, i, pconst_grdDeliveryBoyMapping_EffectiveFrom, true);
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

        private void Display_Message_For_Compulsary_Column_DelivaryBoy(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

              
                if (varColumnUniqueName == pconst_grdDeliveryBoyMapping_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide EffectiveFrom Date.");
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDeliveryBoyMapping);
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeliveryBoyMapping, varItemIndex, pconst_grdDeliveryBoyMapping_EffectiveFrom, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDeliveryBoyMapping);
            }
        }

        #endregion grdDeliveryBoyMapping_code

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

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        hdfCustomerID.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Request.QueryString["Code"];
                        txtCustomer.Text = Request.QueryString["Description"];
                    }
                    else
                    {
                        ViewState["CustomerID"] = 0;
                    }


                    ViewState["CustomerID"] = Request.QueryString["ModuleID"];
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
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_MCustomer_BDE_DeliveryBoy_Mapping(Convert.ToInt32(ViewState["CustomerID"]), 1);

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdBDECustomerMapping.DataSource = (DataSet)ViewState["BDECustomerMapping_DataSet"];
                grdBDECustomerMapping.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBDECustomerMapping);
                ViewState["BDECustomerMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdBDECustomerMapping.DataSource = SQL_MyDataSet_Detail_Information;
                grdBDECustomerMapping.DataBind();

            }

            SQL_MyDataSet_Detail_Information1 = objWS_ProductionPlanning.Search_Detail_Information_MCustomer_BDE_DeliveryBoy_Mapping(Convert.ToInt32(ViewState["CustomerID"]), 2);
            if (SQL_MyDataSet_Detail_Information1 != null && SQL_MyDataSet_Detail_Information1.Tables.Count > 0)
            {
                ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information1;
                ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information1.Copy();

                grdDeliveryBoyMapping.DataSource = (DataSet)ViewState["DeliveryBoyMapping_DataSet"];
                grdDeliveryBoyMapping.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information1 = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDeliveryBoyMapping);
                ViewState["DeliveryBoyMapping_DataSet"] = SQL_MyDataSet_Detail_Information1.Copy();
                grdDeliveryBoyMapping.DataSource = SQL_MyDataSet_Detail_Information1;
                grdDeliveryBoyMapping.DataBind();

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
                                                if (varSearchComponent_Grid[2] == grdBDECustomerMapping.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBDECustomerMapping_Row"];


                                                    if (varSearchComponent[2].ToString() == pconst_grdBDECustomerMapping_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBDECustomerMapping_EffectiveFrom].Controls[0] as RadDatePicker));
                                                        }
                                                    }

                                                }

                                                if (varSearchComponent_Grid[2] == grdDeliveryBoyMapping.ID)
                                                {
                                                    GridItemEventArgs e2 = (GridItemEventArgs)Session["grdDeliveryBoyMapping_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdDeliveryBoyMapping_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1
                                                        hdfSearchComponent.Value = "";
                                                        Session["grdDeliveryBoyMapping_Row"] = null;
                                                        if (((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e2.Item as GridEditableItem)[pconst_grdDeliveryBoyMapping_EffectiveFrom].Controls[0] as RadDatePicker));
                                                        }
                                                    }

                                                }
                                            }

                                        }
                                        Session["grdBDECustomerMapping_Row"] = null;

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
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    
                    int TypeID = 1;
                    string Type = "Sales Person";
                    try
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varID = objWS_ProductionPlanning.Save_Detail_Information_MCustomer_BDE_DeliveryBoy_Mapping(Session, Convert.ToInt32(ViewState["CustomerID"]), TypeID, Type, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["BDECustomerMapping_DataSet"] as DataSet));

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
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }

        protected void btnSave_DelivaryBoy_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation_DeliveryBoy() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int TypeID = 2;
                    string Type = "Delivery Boy";
                    int varError_Number = 0;
                    try
                    {

                        if (Saving_Validation_DeliveryBoy() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varID = objWS_ProductionPlanning.Save_Detail_Information_MCustomer_BDE_DeliveryBoy_Mapping(Session, Convert.ToInt32(ViewState["CustomerID"]), TypeID, Type, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["DeliveryBoyMapping_DataSet"] as DataSet));

                            if (varID == 0)
                            {

                                SetGrid();
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnsaveDelivaryBoy);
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











