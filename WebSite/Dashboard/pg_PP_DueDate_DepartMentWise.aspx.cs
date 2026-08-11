

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Dashboard
{
    public partial class pg_PP_DueDate_DepartMentWise : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    ViewState["DueDate_Edit_Row_Warehouse"] = true;
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDueDate_DepartmentWise, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Dashboard_duedate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    // int varSelectedOUCount = 0;
                    // string varSelectedOU = "";

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);


                    const string pconst_LOC = "JobEntryLOC";
                    HttpCookie LOC = Request.Cookies[pconst_LOC];
                    string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                    const string pconst_JobEntryLocationID = "JobEntryLocationID";
                    HttpCookie JobEntryLocationID = Request.Cookies[pconst_JobEntryLocationID];
                    int varJobEntryLocationID = 0;
                    if (JobEntryLocationID != null)
                    {
                        varJobEntryLocationID = Convert.ToInt32(JobEntryLocationID[pconst_JobEntryLocationID] == "" ? "0" : JobEntryLocationID[pconst_JobEntryLocationID]);
                        cmbJobEntryLocation.SelectedValue = varJobEntryLocationID.ToString();
                    }

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbCaseType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbCaseType.SelectedValue = "0";


                    Set_Default_OU_Value();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepartmentWise);
                    ViewState["DepartmentWise"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdDepartmentWise.DataSource = SQL_MyDataSet_Detail_Information;
                    grdDepartmentWise.DataBind();
                    RefreshGrid();    
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmRescheduledCasesDashboard);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmRescheduledCasesDashboard, 3156, 4, "", "labguru", "Common_I18N_New", 0);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttention, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Attention, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                }
                catch(Exception ex)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        private void Clear_Page_Control()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {              
                lblRecordCount.Text = "No of Record(s) : " + 0;
                //if (ViewState["DepartmentWise"] != null)
                //{
                //    (ViewState["DepartmentWise"] as DataTable).Rows.Clear();
                //    grdDepartmentWise.DataSource = (ViewState["DepartmentWise"] as DataTable).Rows;
                //    grdDepartmentWise.DataBind();
                //}
                Clear_Grid();
                cmbAttention.SelectedValue = "";
                cmbCaseType.SelectedValue = "0";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDueDate_DepartmentWise)] = null;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }

                hdFCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDiscription.Text = "";
                cmbDigitalOrImportant.SelectedValue = "0";
                cmbJobEntryLocation.SelectedValue = "0";


                 ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void RefreshGrid()
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataTable MyDataset = new DataTable();
            MyDataset = objWS_ProductionPlanning.PP_DueDateDepartmetWise_Dashboard(
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                 Convert.ToInt32(hdFCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdFCustomerID.Value),
               Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
               0,0,0,Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue), objLogin_Information.LoginUserID,
               Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue),
               Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue));
           
            ViewState["DepartmentWise"] = MyDataset;
            ViewState["DueDate_Edit_Row_Warehouse"] = true;
            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + MyDataset.Rows.Count;
            grdDepartmentWise.DataSource = MyDataset;
            grdDepartmentWise.DataBind();
            if (MyDataset != null && MyDataset.Rows.Count == 0)
            {
                ajxmngr.Alert("Record Not Found ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentWise);
            }

        }

    

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            // string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdFCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDiscription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdFCustomerID.Value != "")
                                            {
                                               
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }

                                        }
                                    }
                                    break;

                            }
                        }
                    }
                    break;

            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void grdDepartmentWise_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["DueDate_Edit_Row_Warehouse"] == true)
            {
                for (int i = 0; i < grdDepartmentWise.Items.Count; i++)
                {
                    grdDepartmentWise.Items[i].Edit = true;
                }
                grdDepartmentWise.Rebind();
            }
            ViewState["DueDate_Edit_Row_Warehouse"] = false;
        }
        protected void grdDepartmentWise_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDepartmentWise.DataSource = (ViewState["DepartmentWise"] as DataTable);
            }
        }

        protected void grdDepartmentWise_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdDepartmentWise.Rebind();
        }

        protected void grdDepartmentWise_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDepartmentWise, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

            }

        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            dt = (ViewState["DepartmentWiseDetails"] as DataTable).Copy();
            string FileName =Convert.ToString( ViewState["FileName"]);

           // dt.Columns.Remove("CustomerID");
            //dt.Columns.Remove("ReferenceID");
            //dt.Columns.Remove("OldExpectedDeliveryDate");
            //dt.Columns.Remove("NewExpectedDeliveryDate");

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

       
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            RefreshGrid();
           
        }
   
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");//rupesh
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnFromCustomerCode.ID, "", 0, "");
        }

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                ViewState["NumberingType"] = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        protected void imbbtnFromCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    objLogin_Information.LoginOrganizationID,
                    objLogin_Information.LoginUserID,
                    txtCustomerCode.Text.Trim(), false, true, true, 0,
                    467);
            }
            hdFCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDiscription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                //RefreshGrid();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDigitalOrImportant);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

        }

        protected void lnkbtnStatus_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataTable MyDataset = new DataTable();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentDetails);
                return;

            }

            int varDepartmentID = 0;
            string varDepartment = "";
            string varDayStatus = "";
            string Days = string.Empty;
            byte DueFlag = 0;
            Days = Convert.ToString((sender as LinkButton).Text);
            DueFlag = Convert.ToByte((sender as LinkButton).ID.Substring(4));
            if(DueFlag==1)
            {
                varDayStatus = "Due Today";
            }
            else if (DueFlag == 3)
            {
                varDayStatus = "Past Due";
            }
            else if (DueFlag == 4)
            {
                varDayStatus = "Due in two days";
            }
            else if (DueFlag == 5)
            {
                varDayStatus = "Due in three days";
            }
            else if (DueFlag == 6)
            {
                varDayStatus = "Due in four Days";
            }
            else
            {
                varDayStatus = "Due Tomorrow";
            }
           
            varDepartmentID = Convert.ToInt32((ViewState["DepartmentWise"] as DataTable).Rows[item.ItemIndex]["DepartmentID"]);
            varDepartment = Convert.ToString((ViewState["DepartmentWise"] as DataTable).Rows[item.ItemIndex]["Department"]);

            MyDataset = objWS_ProductionPlanning.PP_DueDateDepartmetWise_Dashboard(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdFCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdFCustomerID.Value),
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                        1, varDepartmentID, DueFlag, 
                        Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue),
                        objLogin_Information.LoginUserID, Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue), Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue));

            int ResultCount = MyDataset.DefaultView.ToTable(true, "Imp. No.").Rows.Count;
            ViewState["DepartmentWiseDetails"] = MyDataset;
            grdDepartmentDetails.DataSource = MyDataset;
            grdDepartmentDetails.DataBind();
            //lblCount.Text = ResultCount.ToString();
            lblContact.Text = "  Department - "  +  varDepartment+ " " + varDayStatus +" - "+ Days+"  ";
            ViewState["FileName"] = lblContact.Text;
            tltpDepartmentDetails.Show();

        }




        private void Clear_Grid()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepartmentWise);
            ViewState["DepartmentWise"] = SQL_MyDataSet_Detail_Information.Copy();
            grdDepartmentWise.DataSource = SQL_MyDataSet_Detail_Information;
            grdDepartmentWise.DataBind();
        }

        protected void grdDepartmentDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentDetails);

                }

            }

        }
    }
  }

