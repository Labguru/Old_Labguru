using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
namespace DentaSoft.Dashboard
{
    public partial class pg_pp_PendingNotDispatchCaseDashboard : System.Web.UI.Page
    {
        #region Set_Operation_Button
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PendingNotDispatchCaseDashboard"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PendingNotDispatchCaseDashboard"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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

            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_PendingNot_Dispatch_Cases, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PendingNotDispatchCaseDashboard"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    Set_Cookies();
                    Get_Cookies();
                    cmbFilterOn_SelectedIndexChanged(null, null);
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmReceivedCasesDashboard);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmReceivedCasesDashboard, 3216, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }
        protected void cmbFilterOn_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbFilterOn.SelectedValue == "1")
            {
                cmbFilterOn.SelectedValue = "1";
                GrdFill_DueToday_Two();
            }
            else if (cmbFilterOn.SelectedValue == "2")
            {
                cmbFilterOn.SelectedValue = "2";
                GrdFill_DueToday_Two();
            }
            else if (cmbFilterOn.SelectedValue == "3")
            {
                cmbFilterOn.SelectedValue = "3";
                GrdFill_DueToday_Two();
            }
            else
            {
                cmbFilterOn.SelectedValue = "4";
                GrdFill_DueToday_Two();
            }
        }
        private void GrdFill_DueToday_Two()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string CaseNotAvailable = "";
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDispatchProcessCompleted(objLogin_Information.LoginUserID,
            objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID,
            "", 0, 0, "", 0, "", 1, objLogin_Information.LoginCompanyID,
            Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilterOn.SelectedValue), 0,
            Convert.ToInt16(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
            out CaseNotAvailable);
            ViewState["Set_Edit_Delete_Column"] = true;
            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;

            ViewState["grdDueToday_Two"] = ds;

            if (cmbFilterOn.SelectedValue == "1")
            {
                grdDueToday_Two.Columns[1].HeaderText = "Area";
            }
            else if (cmbFilterOn.SelectedValue == "2")
            {
                grdDueToday_Two.Columns[1].HeaderText = "City";
            }
            else if (cmbFilterOn.SelectedValue == "3")
            {
                grdDueToday_Two.Columns[1].HeaderText = "Station";
            }
            else
            {
                grdDueToday_Two.Columns[1].HeaderText = "State";
            }

            grdDueToday_Two.DataSource = ds;
            grdDueToday_Two.DataBind();

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            cmbFilterOn.SelectedValue = "2";
            cmbJobEntryLocation.SelectedValue = "0";
            grdDueToday_Two.DataSource = null;
            grdDueToday_Two.DataBind();
            //DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDueToday_Two);
            (ViewState["grdDueToday_Two"] as DataSet).Tables[0].Rows.Clear();
            grdDueToday_Two.DataSource = (ViewState["grdDueToday_Two"] as DataSet).Tables[0];
            grdDueToday_Two.DataBind();

            lblRecordCount.Text = "No of Record(s) : " + 0;
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
        }

        protected void grdDueToday_Two_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdDueToday_Two.Items.Count; i++)
                {
                    grdDueToday_Two.Items[i].Edit = true;
                }
                grdDueToday_Two.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void cmbJobEntryLocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbFilterOn.SelectedValue == "1")
            {
                cmbFilterOn.SelectedValue = "1";
                GrdFill_DueToday_Two();
            }
            else if (cmbFilterOn.SelectedValue == "2")
            {
                cmbFilterOn.SelectedValue = "2";
                GrdFill_DueToday_Two();
            }
            else if (cmbFilterOn.SelectedValue == "3")
            {
                cmbFilterOn.SelectedValue = "3";
                GrdFill_DueToday_Two();
            }
            else
            {
                cmbFilterOn.SelectedValue = "4";
                GrdFill_DueToday_Two();
            }

        }


        private void Set_Cookies()
        {
            try
            {
                #region Job Entry Location

                HttpCookie LocationID = new HttpCookie(pconst_JobEntryLOCID);
                LocationID[pconst_JobEntryLOCID] = Convert.ToString(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue);
                LocationID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(LocationID);

               

                #endregion
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        private void Get_Cookies()
        {
            try
            {
                HttpCookie LocationID = Request.Cookies[pconst_JobEntryLOCID];
                cmbJobEntryLocation.SelectedValue = (LocationID == null ? "" : LocationID[pconst_JobEntryLOCID].ToString());
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
