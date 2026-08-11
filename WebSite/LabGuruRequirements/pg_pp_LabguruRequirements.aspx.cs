using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;

namespace DentaSoft.LabGuruRequirements
{
    public partial class pg_pp_LabguruRequirements : System.Web.UI.Page
    {

        #region Varible_Declaration

        const string pconst_grdLabguruRequirement_Edit = "Edit";
        const string pconst_grdLabguruRequirement_Delete = "Delete";
        const string pconst_grdLabguruRequirement_Date = "Date#";
        const string pconst_grdLabguruRequirement_RequirementType = "RequirementType#";
        const string pconst_grdLabguruRequirement_RequirementID = "RequirementID";
        const string pconst_grdLabguruRequirement_Requirement = "Requirement#";
        const string pconst_grdLabguruRequirement_Module = "Module#";
        const string pconst_grdLabguruRequirement_Assignedby = "Assignedby#";
        const string pconst_grdLabguruRequirement_Status = "Status#";
        const string pconst_grdLabguruRequirement_Developer = "Developer";
        const string pconst_grdLabguruRequirement_WorkStartDate = "WorkStartDate";
        const string pconst_grdLabguruRequirement_WorkDoneDate = "WorkDoneDate";
        const string pconst_grdLabguruRequirement_TargetDate = "TargetDate";
        const string pconst_grdLabguruRequirement_IsTargetAchieved = "IsTargetAchieved";
        const string pconst_grdLabguruRequirement_ReleaseNo = "ReleaseNo";
        const string pconst_grdLabguruRequirement_ReleaseDate = "ReleaseDate";
        const string pconst_grdLabguruRequirement_TestingDoneByID = "TestingDoneByID";
        const string pconst_grdLabguruRequirement_TestingStatusID = "TestingStatusID";
        const string pconst_grdLabguruRequirement_TestingRemark = "TestingRemark";
        const string pconst_grdLabguruRequirement_TestingDate = "TestingDate";
        const string pconst_grdLabguruRequirement_Remark = "Remark";
        const string pconst_grdLabguruRequirement_Reason = "Reason";
        
        const string pconst_grdLabguruRequirement_Days = "Days";
        const string pconst_grdLabguruRequirement_Hours = "Hours";
        const string pconst_grdLabguruRequirement_CreatedBy = "CreatedBy";
        const string pconst_grdLabguruRequirement_CreationDate = "CreationDate";


        const byte pconstDataSet_Table_pp_TLabguruRequirements = 0;

        const int pconst_grdLabguruRequirement_ColIndex_Update = 0;
        const int pconst_grdLabguruRequirement_ColIndex_Delete = 1;
        const int pconst_grdLabguruRequirement_ColIndex_Date = 2;
        const int pconst_grdLabguruRequirement_ColIndex_RequirementType = 3;
        const int pconst_grdLabguruRequirement_ColIndex_RequirementID = 4;
        const int pconst_grdLabguruRequirement_ColIndex_Requirement = 5;
        const int pconst_grdLabguruRequirement_ColIndex_Module = 6;
        const int pconst_grdLabguruRequirement_ColIndex_Assignedby = 7;
        const int pconst_grdLabguruRequirement_ColIndex_Status = 8;
        const int pconst_grdLabguruRequirement_ColIndex_Developer = 9;
        const int pconst_grdLabguruRequirement_ColIndex_WorkStartDate = 10;
        const int pconst_grdLabguruRequirement_ColIndex__WorkDoneDate = 11;
        const int pconst_grdLabguruRequirement_ColIndex_TargetDate = 12;
        const int pconst_grdLabguruRequirement_ColIndex_IsTargetAchieved = 13;
        const int pconst_grdLabguruRequirement_ColIndex_ReleaseNo = 14;
        const int pconst_grdLabguruRequirement_ColIndex_ReleaseDate = 15;
        const int pconst_grdLabguruRequirement_ColIndex_TestingDoneByID = 16;
        const int pconst_grdLabguruRequirement_ColIndex_TestingStatusID = 17;
        const int pconst_grdLabguruRequirement_ColIndex_TestingRemark = 18;
        const int pconst_grdLabguruRequirement_ColIndex_TestingDate = 19;
        const int pconst_grdLabguruRequirement_ColIndex_Remark = 20;
        const int pconst_grdLabguruRequirement_ColIndex_Reason = 21;
        const int pconst_grdLabguruRequirement_ColIndex_Days = 22;
        const int pconst_grdLabguruRequirement_ColIndex_Hours = 23;
        const int pconst_grdLabguruRequirement_ColIndex_CreatedBy = 24;
        const int pconst_grdLabguruRequirement_ColIndex_CreationDate = 25;

        #endregion

        protected void grdLabguruRequirement_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLabguruRequirement.DataSource = (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (ViewState["pp_TLabguruRequirements_DataSet"] != null)
                {
                    cmbStatus.SelectedValue = "0";
                    cmbTestingStatus.SelectedValue = "0";
                    cmbDeveloper.SelectedValue = "0";
                    (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdLabguruRequirement.Rebind();
                    lblRecordCount.Text = "";
                    cmbAssignedBy.SelectedValue = "0";
                    cmbModule.SelectedValue = "0";
                    cmbRequirementType.SelectedValue = "0";
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_LabguruRequirements, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Edit_Delete_Column"] = true;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdLabguruRequirement);
                    ViewState["pp_TLabguruRequirements_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //grdLabguruRequirement.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                    //grdLabguruRequirement.DataBind();
                    btnGetDetails_Click(null, null);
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


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = "1";
            dtpFromDate.SelectedDate = System.DateTime.Now.AddDays(-7);
            dtpToDate.SelectedDate = System.DateTime.Now;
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
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_JobStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeveloper, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Developers, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRequirementType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RequirementType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbModule, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwarecomponent, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAssignedBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_AssignedBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTestingStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_JobStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varRemark = "";
            Set_Grid_Value_From_DataSet_LabguruRequirements(objLogin_Information.LoginUserID, Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbStatus.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbDeveloper.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeveloper.SelectedValue),
                (txtReleaseNo.Text == "" ? "" : txtReleaseNo.Text), Convert.ToInt32(cmbRequirementType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRequirementType.SelectedValue), Convert.ToInt32(cmbModule.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbModule.SelectedValue), Convert.ToInt32(cmbAssignedBy.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignedBy.SelectedValue), Convert.ToInt32(cmbTestingStatus.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTestingStatus.SelectedValue), false, true, varRemark);

            if ((ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[pconstDataSet_Table_pp_TLabguruRequirements].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }

        }


        //===============================================================

        private void Set_Grid_Value_From_DataSet_LabguruRequirements(int varLoginUserID, DateTime varFromdate, DateTime varToDate, int varStatus, int varDeveloper, string varReleaseNo, int varRequirement, int varModule, int varAssignedBy, int vartestingStatus, bool varFromPageLoad, bool varGetDetail,string varRemark  )
        {
            try
            {
                if (Search_Detail_Information_LabguruDetail(varLoginUserID, varFromdate, varToDate, varStatus, varDeveloper, varReleaseNo, varRequirement, varModule, varAssignedBy, vartestingStatus, varFromPageLoad, varGetDetail, varRemark) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdLabguruRequirement.DataSource = (DataSet)ViewState["pp_TLabguruRequirements_DataSet"];
                    grdLabguruRequirement.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_LabguruDetail(int varLoginUserID, DateTime varFromDate, DateTime varToDate, int varStatus, int varDeveloper, string varReleaseNo, int varRequirement, int varModule, int varAssignedBy, int vartestingStatus, bool varFromPageLoad, bool varGetDetail, string varRemark)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdLabguruRequirement);
                if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_LabguruDetail(varLoginUserID, varFromDate, varToDate, varStatus, varDeveloper, varReleaseNo, varRequirement, varModule, varAssignedBy, vartestingStatus, varRemark);

                    ViewState["pp_TLabguruRequirements_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["hr_TEmployeeAdvance_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();
                    lblRecordCount.Visible = true;
                    lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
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


        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(1);
            (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(6);

            dt = (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Copy();
            //dt = grdLabguruRequirement.DataSource;
            string FileName = "LabGuru_Requirements";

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

        protected void grdLabguruRequirement_ItemCreated(object sender, GridItemEventArgs e)
        {


        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pp_TLabguruRequirements_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdLabguruRequirement.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TLabguruRequirements].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdLabguruRequirement.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TLabguruRequirements].Rows[e.Item.ItemIndex];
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
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdLabguruRequirement.ID)
                                {
                                    DataSet_Row[pconst_grdLabguruRequirement_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TLabguruRequirements].Rows.Add(DataSet_Row);
                                }

                                ViewState["pp_TLabguruRequirements_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdLabguruRequirement.ID)
                                {
                                    DataSet_Row[pconst_grdLabguruRequirement_Edit] = true;
                                }
                                ViewState["pp_TLabguruRequirements_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdLabguruRequirement.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pp_TLabguruRequirements_DataSet"];
                    if (e.Item.OwnerGridID == grdLabguruRequirement.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TLabguruRequirements].Rows[e.Item.ItemIndex][pconst_grdLabguruRequirement_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TLabguruRequirements].Rows[e.Item.ItemIndex][pconst_grdLabguruRequirement_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TLabguruRequirements].Rows[e.Item.ItemIndex][pconst_grdLabguruRequirement_Delete].ToString()));
                        ViewState["pp_TLabguruRequirements_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch  
            {
                e.Canceled = true;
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
                if (varColumnUniqueName == pconst_grdLabguruRequirement_Date)
                {
                    ajxmngr.Alert("Please Select Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_Date);
                }
                if (varColumnUniqueName == pconst_grdLabguruRequirement_Requirement)
                {
                    ajxmngr.Alert("Please Enter Requirement");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_Requirement);
                }
                if (varColumnUniqueName == pconst_grdLabguruRequirement_Module)
                {
                    ajxmngr.Alert("Please Select Module");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_Module);
                }
                if (varColumnUniqueName == pconst_grdLabguruRequirement_Status)
                {
                    ajxmngr.Alert("Please Select Status");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_Status);
                }
                if (varColumnUniqueName == pconst_grdLabguruRequirement_Developer)
                {
                    ajxmngr.Alert("Please Select Developer");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_Developer);
                }
                if (varColumnUniqueName == pconst_grdLabguruRequirement_Assignedby)
                {
                    ajxmngr.Alert("Please Select Assignedby");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_Assignedby);
                }
                if (varColumnUniqueName == pconst_grdLabguruRequirement_RequirementType)
                {
                    ajxmngr.Alert("Please Select Requirement Type");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, varItemIndex, pconst_grdLabguruRequirement_RequirementType);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {

        }

        protected void grdLabguruRequirement_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLabguruRequirement, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdLabguruRequirement);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdLabguruRequirement, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdLabguruRequirement_RequirementType].Controls[0] as RadComboBox), (item[pconst_grdLabguruRequirement_Developer].Controls[0] as RadComboBox));

                if ((item[pconst_grdLabguruRequirement_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdLabguruRequirement_Date].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                }
                if ((item[pconst_grdLabguruRequirement_Status].Controls[0] as RadComboBox).SelectedValue == "3")
                {
                    //(item[pconst_grdLabguruRequirement_Date].Controls[0] as RadDatePicker).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_RequirementType].Controls[0] as RadComboBox).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_Requirement].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdLabguruRequirement_Module].Controls[0] as RadComboBox).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_Assignedby].Controls[0] as RadComboBox).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_Status].Controls[0] as RadComboBox).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_Developer].Controls[0] as RadComboBox).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_WorkStartDate].Controls[0] as RadDatePicker).Enabled = false;
                    //(item[pconst_grdLabguruRequirement_WorkDoneDate].Controls[0] as RadDatePicker).Enabled = false;
                }
            }
            if (e.Item is GridDataItem)
            {
                int rowCounter = new int();
                Label lbl = e.Item.FindControl("lblSerialNo") as Label;
                rowCounter = grdLabguruRequirement.MasterTableView.PageSize * grdLabguruRequirement.MasterTableView.CurrentPageIndex;
                lbl.Text = (e.Item.ItemIndex + 1 + rowCounter).ToString();
            }
        }


        protected void grdLabguruRequirement_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                        grdLabguruRequirement.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pp_TLabguruRequirements_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdLabguruRequirement.EditItems.Count != 0) || (grdLabguruRequirement.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdLabguruRequirement.Rebind();
                    }
                }
            }
        }

        protected void grdLabguruRequirement_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdLabguruRequirement.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdLabguruRequirement, (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[pconstDataSet_Table_pp_TLabguruRequirements], pconst_grdLabguruRequirement_Edit, pconst_grdLabguruRequirement_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;

            }
        }


        protected void dsModule_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsModule, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwarecomponent);
        }

        protected void dsStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_JobStatus);
        }

        protected void dsDeveloper_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDeveloper, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Developers);
        }

        protected void dsAssignedby_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAssignedby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_AssignedBy);
        }
        protected void dsRequirementType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRequirementType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RequirementType);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varRemark = "";
                        varID = objWS_ProductionPlanning.PP_LabguruRequirements_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet));
                        
                        if (varID == 0)
                        {
                            Set_Grid_Value_From_DataSet_LabguruRequirements(objLogin_Information.LoginUserID, Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbStatus.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbDeveloper.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeveloper.SelectedValue), txtReleaseNo.Text == "" ? "" : txtReleaseNo.Text,
                                Convert.ToInt32(cmbRequirementType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRequirementType.SelectedValue), Convert.ToInt32(cmbModule.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbModule.SelectedValue), Convert.ToInt32(cmbAssignedBy.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignedBy.SelectedValue), Convert.ToInt32(cmbTestingStatus.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTestingStatus.SelectedValue), false, true,varRemark);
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
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdLabguruRequirement.EditItems.Count != 0) || (grdLabguruRequirement.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabguruRequirement);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[pconstDataSet_Table_pp_TLabguruRequirements], pconst_grdLabguruRequirement_RequirementID, pconst_grdLabguruRequirement_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabguruRequirement);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdLabguruRequirement, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0], 0, 1, false, 4, 6) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabguruRequirement);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                for (int i = 0; i < (ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToString((ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdLabguruRequirement_WorkDoneDate]) != "" && (Convert.ToDateTime((ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdLabguruRequirement_WorkDoneDate]) < Convert.ToDateTime((ViewState["pp_TLabguruRequirements_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdLabguruRequirement_WorkStartDate])))
                    {
                        ajxmngr.Alert("Work Done Date must be greater than the Work Start Date");
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLabguruRequirement, i, pconst_grdLabguruRequirement_WorkDoneDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabguruRequirement);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void lnkbtnCaseDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varRequirementID;
            if ((item["RequirementID"]).Text.ToString() != "&nbsp;")
            {
                varRequirementID = Convert.ToInt32((item["RequirementID"]).Text.ToString() == "" ? BL_Common.Common.Const_Zero_Value : Convert.ToInt32((item["RequirementID"]).Text.ToString()));
                if (varRequirementID != 0)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + varRequirementID + "');", true);
                }
            }
            else
            {
                ajxmngr.Alert("Please Fill Requirement Details First");
            }
        }

    }
}
