using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;

namespace DentaSoft.Dashboard
{
    public partial class pg_pp_Dashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_TCustomerEntry = 0;
        WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;
        #endregion
        const string pconst_LOCID = "LOCID";
        const string pconst_LOC = "LOC";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    Fill_Combo();

                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    HttpCookie LOC = Request.Cookies[pconst_LOC];

                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    lblScreenInformation.Text = "DIE-CUTTING LAB TECH UNITS -" + " LOCATION -" + (Convert.ToString(LOC[pconst_LOC]).ToUpper() == "" ? "NA" : LOC[pconst_LOC].ToString().ToUpper());
                    if (objLogin_Information.LoginOrganizationUnitID != 0)
                        ViewQueryOtherInstructions_Report(Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                }
                finally
                {
                    objWSProductionPlanning = null;
                }

            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
        }
        //protected void btnrdwinClose_Click(object sender, EventArgs e)
        //{
        // ArrayList varControlArrayList = new ArrayList();
        //string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        //}
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Fill_Combo();
            Set_Default_Value_In_Controls();
            Set_Atribute_For_Search_Component_And_Link_Window();
            hdfEmployeeID.Value = "";
            txtEmployee.Text = "";
            txtEmployeeDescription.Text = "";
            if (objLogin_Information.LoginOrganizationUnitID != 0)
                ViewQueryOtherInstructions_Report(Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
        }
        protected void lnkbtnFullArchImp_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboard);
                return;

            }
            string varFullArchImp = "";
            varFullArchImp = (item["FullArch"]).Text.ToString();
            int varEmployeeID = 0;
            int varProcessID = 0;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            varProcessID = Convert.ToInt32((item["ProcessID"]).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataTable MyDataset = new DataTable();
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varLocationID = 0;
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                varEmployeeID, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 1, varProcessID, "", "", "",0);


            ViewState["Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
            //lblRecordCount.Text = varFullArchImp;
            string varFullArch = "";
            varFullArch = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["FullArch"].ToString();

            if (varFullArch != "0")
            {
                grdDetails.Columns[3].Visible = true;
                grdDetails.Columns[4].Visible = false;
                grdDetails.Columns[5].Visible = false;
                grdDetails.Columns[6].Visible = false;
            }
            grdDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdDetails.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnHalfArchImp_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboard);
                return;

            }
            string varHalfArchImp = "";

            varHalfArchImp = (item["HalfArch"]).Text.ToString();
            int varEmployeeID = 0;
            int varProcessID = 0;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            varProcessID = Convert.ToInt32((item["ProcessID"]).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataTable MyDataset = new DataTable();
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varLocationID = 0;
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                varEmployeeID, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 1, varProcessID, "", "", "",0);

            ViewState["Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            string varHalfArch = "";
            varHalfArch = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["HalfArch"].ToString();

            if (varHalfArch != "0")
            {
                grdDetails.Columns[4].Visible = true;
                grdDetails.Columns[3].Visible = false;
                grdDetails.Columns[5].Visible = false;
                grdDetails.Columns[6].Visible = false;
            }

            //lblRecordCount.Text = varHalfArchImp;
            grdDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdDetails.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnTripleTrayFullArchImp_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboard);
                return;

            }
            string varTripleTrayFullArchImp = "";

            varTripleTrayFullArchImp = (item["TTFullArch"]).Text.ToString();
            int varEmployeeID = 0;
            int varProcessID = 0;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            varProcessID = Convert.ToInt32((item["ProcessID"]).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataTable MyDataset = new DataTable();
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varLocationID = 0;
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                varEmployeeID, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 1, varProcessID, "", "", "",0);


            ViewState["Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
            //lblRecordCount.Text = varTripleTrayFullArchImp;

            string varTTFullArch = "";
            varTTFullArch = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TTFullArch"].ToString();

            if (varTTFullArch != "0")
            {
                grdDetails.Columns[5].Visible = true;
                grdDetails.Columns[3].Visible = false;
                grdDetails.Columns[4].Visible = false;
                grdDetails.Columns[6].Visible = false;
            }

            grdDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdDetails.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnTripleTrayHalfArchImp_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboard);
                return;
            }
            string varTripleTrayHalfArchImp = "";

            varTripleTrayHalfArchImp = (item["TTFullArch"]).Text.ToString();
            int varEmployeeID = 0;
            int varProcessID = 0;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            varProcessID = Convert.ToInt32((item["ProcessID"]).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataTable MyDataset = new DataTable();
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varLocationID = 0;
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                varEmployeeID, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 1, varProcessID, "", "", "",0);

            ViewState["Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
            //lblRecordCount.Text = varTripleTrayHalfArchImp;

            string varTTHalfArch = "";
            varTTHalfArch = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TTHalfArch"].ToString();

            if (varTTHalfArch != "0")
            {
                grdDetails.Columns[6].Visible = true;
                grdDetails.Columns[3].Visible = false;
                grdDetails.Columns[4].Visible = false;
                grdDetails.Columns[5].Visible = false;
            }

            grdDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdDetails.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnTotal_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboard);
                return;

            }
            string varTotal = "";
            varTotal = (item["Total"]).Text.ToString();
            int varEmployeeID = 0;
            int varProcessID = 0;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            varProcessID = Convert.ToInt32((item["ProcessID"]).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataTable MyDataset = new DataTable();
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varLocationID = 0;
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                varEmployeeID, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 1, varProcessID, "", "", "",0);


            grdDetails.Columns[6].Visible = true;
            grdDetails.Columns[3].Visible = true;
            grdDetails.Columns[4].Visible = true;
            grdDetails.Columns[5].Visible = true;


            ViewState["Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
            //lblRecordCount.Text = varTotal;
            grdDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdDetails.DataBind();
            tltpQueryDetails.Show();
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployee);
                                                varControlArrayList.Add(txtEmployeeDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                //Set_Focus_To_Next_Control(txtSalesMan);
                                            }
                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesMan.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesMan.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow);
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ViewQueryOtherInstructions_Report(Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue));
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            cmbDepartment.SelectedValue = "18";
            dtpFromDate.SelectedDate = System.DateTime.Now;
            dtpToDate.SelectedDate = System.DateTime.Now;
        }

        protected void ViewQueryOtherInstructions_Report(DateTime varFromdate, DateTime varToDate, int varDepartment)
        {

            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Grid_Common_Function.Clear_Grid(grdDashboard);

            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            if (LOCID != null)
            {
                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            }

            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 0, 0, "", "", "",0);

            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;


            ViewState["Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            grdLabTechnician.DataSource = SQL_MyDataSet_Detail_Information;
            grdLabTechnician.DataBind();

        }
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        protected void grdLabTechnician_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLabTechnician.DataSource = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdLabTechnician_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridHeaderItem)
            {
                GridHeaderItem item = (GridHeaderItem)e.Item;
                Session["item"] = item;
                DataRow[] p1 = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Select("Full_Arch <>''");
                DataRow[] p2 = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Select("Half_Arch <>''");
                DataRow[] p3 = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Select("TT_Full_Arch <>''");
                DataRow[] p4 = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Select("TT_Half_Arch <>''");


                // P1
                (item["ATT"].FindControl("lblAttCMon_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCTue_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCWed_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCThu_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCFir_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCSat_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCSun_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCSun_1") as Label).Font.Bold = true;


                // P1
                (item["P1"].FindControl("lblCMon_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P1"].FindControl("lblCTue_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P1"].FindControl("lblCWed_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P1"].FindControl("lblCThu_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P1"].FindControl("lblCFir_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P1"].FindControl("lblCSat_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P1"].FindControl("lblCSun_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P1"].FindControl("lblCSun_1") as Label).Font.Bold = true;

                (item["P1"].FindControl("lblCMon_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCTue_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCWed_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCThu_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCFir_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCSat_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCSun_1") as Label).ForeColor = System.Drawing.Color.Red;

                // P2
                (item["P2"].FindControl("lblCMon_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P2"].FindControl("lblCTue_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P2"].FindControl("lblCWed_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P2"].FindControl("lblCThu_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P2"].FindControl("lblCFir_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P2"].FindControl("lblCSat_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P2"].FindControl("lblCSun_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P2"].FindControl("lblCSun_2") as Label).Font.Bold = true;

                (item["P2"].FindControl("lblCMon_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCTue_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCWed_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCThu_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCFir_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCSat_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCSun_2") as Label).ForeColor = System.Drawing.Color.Red;

                // P3
                (item["P3"].FindControl("lblCMon_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P3"].FindControl("lblCTue_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P3"].FindControl("lblCWed_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P3"].FindControl("lblCThu_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P3"].FindControl("lblCFir_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P3"].FindControl("lblCSat_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P3"].FindControl("lblCSun_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P3"].FindControl("lblCSun_3") as Label).Font.Bold = true;

                (item["P3"].FindControl("lblCMon_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCTue_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCWed_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCThu_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCFir_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCSat_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCSun_3") as Label).ForeColor = System.Drawing.Color.Red;

                // P4
                (item["P4"].FindControl("lblCMon_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P4"].FindControl("lblCTue_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P4"].FindControl("lblCWed_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P4"].FindControl("lblCThu_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P4"].FindControl("lblCFir_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P4"].FindControl("lblCSat_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P4"].FindControl("lblCSun_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P4"].FindControl("lblCSun_4") as Label).Font.Bold = true;

                (item["P4"].FindControl("lblCMon_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCTue_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCWed_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCThu_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCFir_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCSat_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCSun_4") as Label).ForeColor = System.Drawing.Color.Red;
            }

            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                // p1
                (item["P1"].FindControl("lblMon_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P1"].FindControl("lblTue_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P1"].FindControl("lblWed_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P1"].FindControl("lblThu_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P1"].FindControl("lblFri_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P1"].FindControl("lblSat_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P1"].FindControl("lblSun_1") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P1"].FindControl("lblMon_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][2].ToString();
                (item["P1"].FindControl("lblTue_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][3].ToString();
                (item["P1"].FindControl("lblWed_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][4].ToString();
                (item["P1"].FindControl("lblThu_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][5].ToString();
                (item["P1"].FindControl("lblFri_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][6].ToString();
                (item["P1"].FindControl("lblSat_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][7].ToString();
                (item["P1"].FindControl("lblSun_1") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][8].ToString();

                //p2
                (item["P2"].FindControl("lblMon_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P2"].FindControl("lblTue_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P2"].FindControl("lblWed_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P2"].FindControl("lblThu_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P2"].FindControl("lblFri_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P2"].FindControl("lblSat_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P2"].FindControl("lblSun_2") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P2"].FindControl("lblMon_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][12].ToString();
                (item["P2"].FindControl("lblTue_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][13].ToString();
                (item["P2"].FindControl("lblWed_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][14].ToString();
                (item["P2"].FindControl("lblThu_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][15].ToString();
                (item["P2"].FindControl("lblFri_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][16].ToString();
                (item["P2"].FindControl("lblSat_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][17].ToString();
                (item["P2"].FindControl("lblSun_2") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][18].ToString();

                //p3
                (item["P3"].FindControl("lblMon_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P3"].FindControl("lblTue_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P3"].FindControl("lblWed_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P3"].FindControl("lblThu_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P3"].FindControl("lblFri_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P3"].FindControl("lblSat_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P3"].FindControl("lblSun_3") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P3"].FindControl("lblMon_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][22].ToString();
                (item["P3"].FindControl("lblTue_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][23].ToString();
                (item["P3"].FindControl("lblWed_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][24].ToString();
                (item["P3"].FindControl("lblThu_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][25].ToString();
                (item["P3"].FindControl("lblFri_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][26].ToString();
                (item["P3"].FindControl("lblSat_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][27].ToString();
                (item["P3"].FindControl("lblSun_3") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][28].ToString();

                //p4
                (item["P4"].FindControl("lblMon_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P4"].FindControl("lblTue_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P4"].FindControl("lblWed_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P4"].FindControl("lblThu_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P4"].FindControl("lblFri_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P4"].FindControl("lblSat_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P4"].FindControl("lblSun_4") as LinkButton).ToolTip = (ViewState["Dashboard_DataSet"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P4"].FindControl("lblMon_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][32].ToString();
                (item["P4"].FindControl("lblTue_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][33].ToString();
                (item["P4"].FindControl("lblWed_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][34].ToString();
                (item["P4"].FindControl("lblThu_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][35].ToString();
                (item["P4"].FindControl("lblFri_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][36].ToString();
                (item["P4"].FindControl("lblSat_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][37].ToString();
                (item["P4"].FindControl("lblSun_4") as LinkButton).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex][38].ToString();

            }

            if (e.Item is GridFooterItem)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                GridFooterItem item = (GridFooterItem)e.Item;
                if (objLogin_Information.LoginUserID == 1)
                {
                    // P1
                    (item["P1"].FindControl("lblTMon_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Mon_1)", "").ToString();
                    (item["P1"].FindControl("lblTTue_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Tue_1)", "").ToString();
                    (item["P1"].FindControl("lblTWed_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Wed_1)", "").ToString();
                    (item["P1"].FindControl("lblTThu_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Thu_1)", "").ToString();
                    (item["P1"].FindControl("lblTFir_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Fri_1)", "").ToString();
                    (item["P1"].FindControl("lblTSat_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sat_1)", "").ToString();
                    (item["P1"].FindControl("lblTSun_1") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sun_1)", "").ToString();

                    (item["P1"].FindControl("lblTMon_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTTue_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTWed_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTThu_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTFir_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTSat_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTSun_1") as Label).Font.Bold = true;

                    (item["P1"].FindControl("lblTMon_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTTue_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTWed_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTThu_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTFir_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTSat_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTSun_1") as Label).ForeColor = System.Drawing.Color.Red;


                    // P2
                    (item["P2"].FindControl("lblTMon_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Mon_2)", "").ToString();
                    (item["P2"].FindControl("lblTTue_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Tue_2)", "").ToString();
                    (item["P2"].FindControl("lblTWed_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Wed_2)", "").ToString();
                    (item["P2"].FindControl("lblTThu_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Thu_2)", "").ToString();
                    (item["P2"].FindControl("lblTFir_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Fri_2)", "").ToString();
                    (item["P2"].FindControl("lblTSat_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sat_2)", "").ToString();
                    (item["P2"].FindControl("lblTSun_2") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sun_2)", "").ToString();

                    (item["P2"].FindControl("lblTMon_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTTue_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTWed_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTThu_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTFir_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTSat_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTSun_2") as Label).Font.Bold = true;

                    (item["P2"].FindControl("lblTMon_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTTue_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTWed_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTThu_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTFir_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTSat_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTSun_2") as Label).ForeColor = System.Drawing.Color.Red;

                    // P3
                    (item["P3"].FindControl("lblTMon_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Mon_3)", "").ToString();
                    (item["P3"].FindControl("lblTTue_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Tue_3)", "").ToString();
                    (item["P3"].FindControl("lblTWed_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Wed_3)", "").ToString();
                    (item["P3"].FindControl("lblTThu_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Thu_3)", "").ToString();
                    (item["P3"].FindControl("lblTFir_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Fri_3)", "").ToString();
                    (item["P3"].FindControl("lblTSat_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sat_3)", "").ToString();
                    (item["P3"].FindControl("lblTSun_3") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sun_3)", "").ToString();

                    (item["P3"].FindControl("lblTMon_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTTue_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTWed_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTThu_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTFir_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTSat_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTSun_3") as Label).Font.Bold = true;

                    (item["P3"].FindControl("lblTMon_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTTue_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTWed_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTThu_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTFir_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTSat_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTSun_3") as Label).ForeColor = System.Drawing.Color.Red;

                    // P4
                    (item["P4"].FindControl("lblTMon_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Mon_4)", "").ToString();
                    (item["P4"].FindControl("lblTTue_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Tue_4)", "").ToString();
                    (item["P4"].FindControl("lblTWed_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Wed_4)", "").ToString();
                    (item["P4"].FindControl("lblTThu_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Thu_4)", "").ToString();
                    (item["P4"].FindControl("lblTFir_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Fri_4)", "").ToString();
                    (item["P4"].FindControl("lblTSat_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sat_4)", "").ToString();
                    (item["P4"].FindControl("lblTSun_4") as Label).Text = (ViewState["Dashboard_DataSet"] as DataSet).Tables[0].Compute("Sum(Sun_4)", "").ToString();

                    (item["P4"].FindControl("lblTMon_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTTue_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTWed_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTThu_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTFir_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTSat_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTSun_4") as Label).Font.Bold = true;

                    (item["P4"].FindControl("lblTMon_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTTue_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTWed_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTThu_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTFir_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTSat_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTSun_4") as Label).ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    item.Visible = false;
                }
            }
        }
        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdLabTechnician.ExportSettings.ExportOnlyData = true;
            grdLabTechnician.ExportSettings.IgnorePaging = true;
            grdLabTechnician.ExportSettings.OpenInNewWindow = true;
            grdLabTechnician.DataSource = (ViewState["Dashboard_DataSet"] as DataTable);
            grdLabTechnician.DataBind();
            grdLabTechnician.MasterTableView.ExportToPdf();

        }
        protected void lnkbtnAtt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ajxmngr.Alert("Work in Progress");
            return;
        }
        protected void lblAll_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            GridHeaderItem itemH = null;
            if (Session["item"] != null)
            {
                itemH = (Session["item"] as GridHeaderItem);
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varflag = 0;
            varflag = Convert.ToInt32(imgbtnview.ID.ToString().Substring(7, 1));
            string varContact = "";
            if (imgbtnview.ID.ToString().Substring(7, 1) == "1")
            {
                varContact = (itemH["P1"].FindControl("lblP1") as Label).Text.Trim();
            }
            else if (imgbtnview.ID.ToString().Substring(7, 1) == "2")
            {
                varContact = (itemH["P2"].FindControl("lblP2") as Label).Text.Trim();
            }
            else if (imgbtnview.ID.ToString().Substring(7, 1) == "3")
            {
                varContact = (itemH["P3"].FindControl("lblP3") as Label).Text.Trim();
            }
            else if (imgbtnview.ID.ToString().Substring(7, 1) == "4")
            {
                varContact = (itemH["P4"].FindControl("lblP4") as Label).Text.Trim();
            }

            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            if (LOCID != null)
            {
                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            }

            if (imgbtnview.Text != "0")
            {
                string varEmplyee = (item["Employee"].FindControl("lblCode") as Label).Text.Trim();
                string varProcess = "";
                varProcess = (item["Process"].FindControl("lblCode1") as Label).Text.Trim();


                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();

                ds = new BL_Common.Form_Common_Method().Dashboard(Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, varLocationID, 1, 0, imgbtnview.ToolTip, varEmplyee, varProcess, varflag);

                lblContact.Text = varContact +" "+":-";
                lblEmp.Text = varEmplyee +" "+"Performance for Process";
                lblProcess.Text = varProcess +" "+"on Date";
                lblDate.Text = imgbtnview.ToolTip;

                grdDetails.DataSource = ds;
                grdDetails.DataBind();
                tltpQueryDetails.Show();

            }
            else
            {

                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }

        }
    }
}