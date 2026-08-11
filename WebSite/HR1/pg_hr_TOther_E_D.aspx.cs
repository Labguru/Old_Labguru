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
    public partial class pg_hr_TOther_E_D : System.Web.UI.Page
    {
        #region Varible_Declaration
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdOther_E_D_Edit = "Edit";
        const string pconst_grdOther_E_D_Delete = "Delete";
        const string pconst_grdOther_E_D_Other_E_DID = "Other_E_DID";
        const string pconst_grdOther_E_D_SalaryHead = "SalaryHead#";
        const string pconst_grdOther_E_D_EmployeeID = "EmployeeID";
        const string pconst_grdOther_E_D_EmployeeCode = "EmployeeCode#";
        const string pconst_grdOther_E_D_Employee = "Employee";
        const string pconst_grdOther_E_D_Month = "Month#";
        const string pconst_grdOther_E_D_Year = "Year#";
        const string pconst_grdOther_E_D_Other_E_DAmount = "Other_E_DAmount#";
        const string pconst_grdOther_E_D_IsOther_E_DProcessed = "IsOther_E_DProcessed";
        const string pconst_grdOther_E_D_Document = "Document";
        const string pconst_grdOther_E_D_Reason = "Reason";
        const string pconst_grdOther_E_D_Createdby = "Createdby";
        const string pconst_grdOther_E_D_CreationDate = "CreationDate";
        const string pconst_grdOther_E_D_ModifyBy = "ModifyBy";
        const string pconst_grdOther_E_D_ModificationDate = "ModificationDate";


        const byte pconstDataSet_Table_hr_Other_E_D = 0;
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdOther_E_D);
                if (ViewState["hr_Other_E_D_DataSet"] != null)
                {
                    txtEmployeeCode.Text = "";
                    txtEmployeeDescription.Text = "";
                    hdfEmployeeID.Value = "";
                    lnkbtnViewErrorDetails.Visible = false;
                    (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    lblRecordCount.Text = "No of Record(s) : " + 0;
                    grdOther_E_D.Rebind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                Set_Default_Value_In_Controls();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region grid events

        protected void grdOther_E_D_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOther_E_D.DataSource = (ViewState["hr_Other_E_D_DataSet"] as DataSet);
            }
        }

        protected void grdOther_E_D_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOther_E_D_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOther_E_D_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOther_E_D.ID);// ""

                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbMonth_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbYear_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_SalaryHead].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOther_E_D_SalaryHead].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbSalaryHead_SelectedIndexChanged);
                //((e.Item as GridEditableItem)[pconst_grdOther_E_D_SalaryHeadCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdOther_E_D_SalaryHeadCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdSalaryHeadCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdOther_E_D_SalaryHeadCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOther_E_D_SalaryHeadCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOther_E_D.ID);// ""

            }

            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["Page_hr_Other_E_D_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                    throw;
                }
            }
        }

        protected void grdOther_E_D_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOther_E_D, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdOther_E_D);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdOther_E_D_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdOther_E_D_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "0" || (item[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (item[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.ServerDate.Month);
                    (item[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.ServerDate.Year);
                }

                (item[pconst_grdOther_E_D_SalaryHead].Controls[0] as RadComboBox).DropDownWidth = System.Web.UI.WebControls.Unit.Pixel(250);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOther_E_D, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdOther_E_D_Reason].Controls[0] as TextBox));

                if (Convert.ToBoolean((item[pconst_grdOther_E_D_IsOther_E_DProcessed].Controls[0] as TextBox).Text.ToString()) == true)
                {

                    (item[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdOther_E_D_Reason].Controls[0] as TextBox).ReadOnly = true;
                }

                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
            }
        }


        protected void grdOther_E_D_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdOther_E_D.Items[e.Item.ItemIndex][pconst_grdOther_E_D_Other_E_DID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdOther_E_D.Items[e.Item.ItemIndex][pconst_grdOther_E_D_Other_E_DID].Text != pconst_grdBlankSpace)
                     && (Convert.ToBoolean(grdOther_E_D.Items[e.Item.ItemIndex][pconst_grdOther_E_D_IsOther_E_DProcessed].Text) == true)
                     && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    return;
                }
            }

            hdfSoftwareSubComponentID.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                        grdOther_E_D.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_Other_E_D_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdOther_E_D.EditItems.Count != 0) || (grdOther_E_D.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdOther_E_D.Rebind();
                    }
                }
            }
        }

        protected void grdOther_E_D_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdOther_E_D.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOther_E_D, (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_Other_E_D], pconst_grdOther_E_D_Edit, pconst_grdOther_E_D_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;

            }
        }
        #endregion

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_Other_E_D_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdOther_E_D.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_Other_E_D].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdOther_E_D.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_Other_E_D].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (DataSet_Row[pconst_grdOther_E_D_Other_E_DID].ToString() == "0")
                    {
                        DataSet_Row[pconst_grdOther_E_D_IsOther_E_DProcessed] = "False";
                    }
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
                                if (e.Item.OwnerGridID == grdOther_E_D.ID)
                                {
                                    DataSet_Row[pconst_grdOther_E_D_Delete] = false;
                                    if (BL_Common.Form_Common_Method.Check_TIncentive_Other_E_D(Convert.ToInt32(DataSet_Row.ItemArray[4])
                                        , Convert.ToInt32(DataSet_Row.ItemArray[7]), Convert.ToInt32(DataSet_Row.ItemArray[8]), 1, Convert.ToInt32(DataSet_Row.ItemArray[3])))
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Record Already Exist For Selected SalaryHead,Employee, Month & Year kindly Search The Record");
                                        ViewState["hr_Other_E_D_DataSet"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_Other_E_D].Rows.Add(DataSet_Row);
                                    }
                                }
                                ViewState["hr_Other_E_D_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdOther_E_D.ID)
                                {
                                    DataSet_Row[pconst_grdOther_E_D_Edit] = true;
                                }
                                ViewState["hr_Other_E_D_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdOther_E_D.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_Other_E_D_DataSet"];
                    if (e.Item.OwnerGridID == grdOther_E_D.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_Other_E_D].Rows[e.Item.ItemIndex][pconst_grdOther_E_D_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_Other_E_D].Rows[e.Item.ItemIndex][pconst_grdOther_E_D_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_Other_E_D].Rows[e.Item.ItemIndex][pconst_grdOther_E_D_Delete].ToString()));
                        ViewState["hr_Other_E_D_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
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

                if (varColumnUniqueName == pconst_grdOther_E_D_EmployeeCode)
                {
                    ajxmngr.Alert("Please provide Employee Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, varItemIndex, pconst_grdOther_E_D_EmployeeCode);
                }

                if (varColumnUniqueName == pconst_grdOther_E_D_Month)
                {
                    ajxmngr.Alert("Please select Month.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, varItemIndex, pconst_grdOther_E_D_Month);
                }

                if (varColumnUniqueName == pconst_grdOther_E_D_Year)
                {
                    ajxmngr.Alert("Please select Year.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, varItemIndex, pconst_grdOther_E_D_Year);
                }

                if (varColumnUniqueName == pconst_grdOther_E_D_Other_E_DAmount)
                {
                    ajxmngr.Alert("Please provide TDS Amount.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, varItemIndex, pconst_grdOther_E_D_Other_E_DAmount);
                }

                if (varColumnUniqueName == pconst_grdOther_E_D_SalaryHead)
                {
                    ajxmngr.Alert("Please provide Salary Head.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, varItemIndex, pconst_grdOther_E_D_SalaryHead);
                }

                if (varColumnUniqueName == pconst_grdOther_E_D_Reason)
                {
                    ajxmngr.Alert("Please provide Reason.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, varItemIndex, pconst_grdOther_E_D_Reason);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!Page.IsPostBack)
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_Other_E_D_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["Edit_Delete_Column"] = true;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOther_E_D);
                    ViewState["hr_Other_E_D_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdOther_E_D.DataSource = SQL_MyDataSet_Detail_Information;
                    grdOther_E_D.DataBind();
                    lnkbtnViewErrorDetails.Visible = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSalaryHead);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalaryHead, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_tOther_E_D_SalaryHead, BL_Common.Common.Enum_ComboListType.Clt_Boundid); 
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSalaryHead);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Grid_Value_From_DataSet_Other_E_D(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false, true);

            if ((ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_Other_E_D].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }

        }

        private void Set_Grid_Value_From_DataSet_Other_E_D(int varEmployeeID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {

                if (Search_Detail_Information_EmployeeDetail(varEmployeeID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOther_E_D.DataSource = (DataSet)ViewState["hr_Other_E_D_DataSet"];
                    grdOther_E_D.DataBind();
                }
            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeDetail(int varEmployeeID, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdOther_E_D);
                if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();


                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_Other_E_D(varEmployeeID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                         Convert.ToInt32(cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue),
                        Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                        Convert.ToInt32(cmbSalaryHead.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryHead.SelectedValue)
                        , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                        );

                    ViewState["hr_Other_E_D_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["hr_Other_E_D_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
            (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
            );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }

        protected void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOther_E_D_EmployeeCode.ToString()), out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOther_E_D_EmployeeCode.ToString()), out My_DataRow,
          (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
          );


            (varGridEditableItem[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOther_E_D_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox));
            }
            else
            {

                int varEmpID = Convert.ToInt32((varGridEditableItem[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                int varMonth = Convert.ToInt32((varGridEditableItem[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox).SelectedValue);
                int varYear = Convert.ToInt32((varGridEditableItem[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).SelectedValue);

                bool varIsExist;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                objWS_HR.HR_tOther_E_D_IsCodeExist(varEmpID, varMonth, varYear, out varIsExist);

                if (varIsExist == true)
                {
                    string varEmpCode = (varGridEditableItem[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).Text;
                    ajxmngr.Alert("Cannot be add more than once for same month and year for '" + varEmpCode + "'");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    int varSalaryHeadId = 0;
                    string varSalaryHeadCode = "";
                    bool varIsTransactionExist = false;

                    BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);
                    if (varIsTransactionExist == false)
                    {
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox));
                        //ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'TDS' form.");
                    }
                    else
                    {
                        if ((varGridEditableItem[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "0" || (varGridEditableItem[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "")
                        {
                            (varGridEditableItem[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.ServerDate.Month);
                            (varGridEditableItem[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.ServerDate.Year);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox));
                    }

                }


            }

        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void dsMonthID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMonthID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current);
        }
        protected void dsYearID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsYearID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Year);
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
                                                if (varSearchComponent_Grid[2] == grdOther_E_D.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOther_E_D_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdOther_E_D_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOther_E_D_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox));
                                                        }
                                                    }

                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                            }
                                        }
                                        Session["grdOther_E_D_Row"] = null;
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdOther_E_D.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOther_E_D_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdOther_E_D_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOther_E_D_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOther_E_D_Month].Controls[0] as RadComboBox));
                                                        }
                                                    }

                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                            }
                                        }
                                        Session["grdOther_E_D_Row"] = null;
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOther_E_D_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdOther_E_D_EmployeeCode.Remove(pconst_grdOther_E_D_EmployeeCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox), e);
                }

                //if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdOther_E_D_SalaryHeadCode.Remove(pconst_grdOther_E_D_SalaryHeadCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead))
                //{
                //    txtgrdSalaryHeadCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOther_E_D_SalaryHeadCode].Controls[0] as TextBox), e);
                //}
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        varID = objWS_HR.HR_tOther_E_D_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["hr_Other_E_D_DataSet"] as DataSet));
                        lnkbtnViewErrorDetails.Visible = false;
                        if (varID == 0)
                        {

                            Set_Grid_Value_From_DataSet_Other_E_D(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false, true);

                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_Other_E_D_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {            
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOther_E_D_Delete]) == false)
                    {
                         if((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHead"]) == 14))  // for Advance
                        {
                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,                                
                                    Convert.ToDateTime(objLogin_Information.ServerDate == null ? objLogin_Information.NullDate : objLogin_Information.ServerDate),
                                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)

                                    ) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, i, pconst_grdOther_E_D_EmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHead"]) == 15)) // for Loan
                        {
                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                                Convert.ToDateTime(objLogin_Information.ServerDate == null ? objLogin_Information.NullDate : objLogin_Information.ServerDate),
                              Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Loan), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                              Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOther_E_D, i, pconst_grdOther_E_D_EmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                if ((grdOther_E_D.EditItems.Count != 0) || (grdOther_E_D.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOther_E_D);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_Other_E_D], pconst_grdOther_E_D_Other_E_DID, pconst_grdOther_E_D_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOther_E_D);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdOther_E_D, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0], 0, 1, false, 3, 5, 7, 8) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOther_E_D);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOther_E_D);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void lbl_ViewDocument_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varOther_E_DID;
            string varEmpCode, varEmpDesc;
            varOther_E_DID = Convert.ToInt32((item[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text);
            if (varOther_E_DID == 0)
            {
                ajxmngr.Alert("Please save record first.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdOther_E_D_Reason].Controls[0] as TextBox));
                return;
            }
            varEmpCode = Convert.ToString((item[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdOther_E_D_EmployeeCode].Controls[0] as TextBox).Text);
            varEmpDesc = Convert.ToString((item[pconst_grdOther_E_D_Employee].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdOther_E_D_Employee].Controls[0] as TextBox).Text);

            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D);

            Page page = HttpContext.Current.CurrentHandler as Page;
            //"Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')"
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_PP_TDocuments(" + Convert.ToInt32(varOther_E_DID) + " ,'" + varEmpCode.Trim().Replace("'", "\\'") + "','" + varEmpDesc.Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString("pg_hr_TOther_E_D") + "','" + Convert.ToString(Guid.NewGuid()) + "')", true);

        }
        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(1);
            (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(2);

            dt = (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Other_E_D";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }

        protected void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                if ((item[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "0" || (item[pconst_grdOther_E_D_Other_E_DID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (item[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.ServerDate.Year);
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdOther_E_D_Year].Controls[0] as RadComboBox));
            }

        }
        protected void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox));
            }
        }
        protected void dsSalaryHeadID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsSalaryHeadID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_tOther_E_D_SalaryHead, BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D, 1, true);
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if ((ViewState["hr_Other_E_D_DataSet"] as DataSet) != null && (ViewState["hr_Other_E_D_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                return;
            }

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "EmployeeOther_E_DDetails")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "EmployeeOther_E_DDetails")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }



                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    ds_result = objWS_HR.Other_E_D_Import_Information(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                 0,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID,
                                 Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                               );


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["hr_Other_E_D_DataSet"] = ds_result;
                            ViewState["hr_Other_E_D_DataSet_new"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdOther_E_D);
                            grdOther_E_D.DataSource = (DataSet)ViewState["hr_Other_E_D_DataSet"];
                            grdOther_E_D.DataBind();

                            ViewState["HR_TEmployeeOther_E_D_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["hr_Other_E_D_DataSet"] = ds_result;
                            ViewState["hr_Other_E_D_DataSet_new"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdOther_E_D);
                            grdOther_E_D.DataSource = (DataSet)ViewState["hr_Other_E_D_DataSet"];
                            grdOther_E_D.DataBind();

                            ViewState["HR_TEmployeeOther_E_D_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["hr_Other_E_D_DataSet"] = ds_result;
                        ViewState["hr_Other_E_D_DataSet_new"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdOther_E_D);
                        grdOther_E_D.DataSource = (DataSet)ViewState["hr_Other_E_D_DataSet"];
                        grdOther_E_D.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["HR_TEmployeeOther_E_D_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["HR_TEmployeeOther_E_D_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }


                    }

                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["HR_TEmployeeOther_E_D_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void cmbSalaryHead_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((sender as RadComboBox).Text == "Excess Paid / Shortfall Paid / Travelling Allowance")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.ExcessPaidShortfallPaidTravellingAllowance).ToString();
            }
            else if ((sender as RadComboBox).Text == "Contribution to LDEWS")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.ContributiontoLDEWS).ToString();
            }
            else if ((sender as RadComboBox).Text == "Deduction Adjustment")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.DeductionAdjustment).ToString();
            }
            else if ((sender as RadComboBox).Text == "Earning Adjustment")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.EarningAdjustment).ToString();
            }
            else if ((sender as RadComboBox).Text == "Maharashtra Labour Welfare Fund")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.MaharashtraLabourWelfareFund).ToString();
            }
            else if ((sender as RadComboBox).Text == "Society Contribution")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.SocietyContribution).ToString();
            }
            else if ((sender as RadComboBox).Text == "Society Loan")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.SocietyLoan).ToString();
            }
            else if ((sender as RadComboBox).Text == "Staff Mediclaim Premium Travelling Allowance")
            {
                (item[pconst_grdOther_E_D_Other_E_DAmount].Controls[0] as RadNumericTextBox).Text = ((int)BL_Common.Common.Enum_HR_MSalaryHead_Max_Value.StaffMediclaimPremiumTravellingAllowance).ToString();
            }
        }
    }
}