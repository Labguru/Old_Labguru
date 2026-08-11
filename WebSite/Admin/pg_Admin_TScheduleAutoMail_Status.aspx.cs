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

namespace DentaSoft.Admin
{
    public partial class pg_Admin_TScheduleAutoMail_Status : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    btnGetDetails_Click(null, null);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                }
            }
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet dt = new DataSet();
                dt = new BL_Common.Form_Common_Method().Get_ScheduleAutoMail_Status(cmbStatus.Text, cmbFrequency.Text);
                ViewState["ScheduledJob_Edit_Row"] = true;
                ViewState["ScheduledJob_Detail_DataSet1"] = dt;
                grdJobCaseformation.DataSource = (ViewState["ScheduledJob_Detail_DataSet1"]);
                grdJobCaseformation.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }
        protected void lnkbtnManualSendMail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet ds = new DataSet();
            //DataSet dt = new DataSet();
            bool varSucessesFull = false;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                bool vatIsActive = Convert.ToBoolean((item["IsActive"].Controls[0] as TextBox).Text);
                string varProcedureName = (item["ProcedureName"].Controls[0] as TextBox).Text;
                string varFolderPath = (item["FolderPath"].Controls[0] as TextBox).Text;
                string varActualFileName = (item["FileName"].Controls[0] as TextBox).Text;
                string varDescription = (item["Description"].Controls[0] as TextBox).Text; 
                if (vatIsActive)
                {
                    ds = new BL_Common.Form_Common_Method().Get_EMAILS(1, varProcedureName);
                    if (ds.Tables.Count > 0)
                    {
                        string varFileName = ds.Tables[1].Rows[0]["FileName"].ToString();
                        new BL_Common.Form_Common_Method().CreateFile_Active_Flag(ds, varFolderPath, varFileName, varActualFileName);
                        varSucessesFull = true;
                    }
                    else
                    {
                        ajxmngr.Alert("No Recode For Mail..");
                    }
                }
                else
                {
                    if (varProcedureName == "usp_Select_MM_MItem_Moving_NotMoving_for_Mail")
                    {
                        new BL_Common.Form_Common_Method().SendEmail_Moving_NotMoving_for_Mail();
                        varSucessesFull = true;
                    }
                    else if (varProcedureName == "USP_SELECT_Stock_Report_JOBS_EMAIL_DAILY")
                    {
                        new BL_Common.Form_Common_Method().Stock_Report_JOBS_EMAIL_DAILY_Main();
                        varSucessesFull = true;
                    }
                    else if (varProcedureName == "USP_RPT_SELECT_AUTO_PP_TURNAROUNDDAYS_USA_Mail" && objLogin_Information.LoginCompanyID != 1)
                    {
                        new BL_Common.Form_Common_Method().AUTO_PP_TURNAROUNDDAYS_USA_Mail_Main();
                        varSucessesFull = true;
                    }
                    else if (varProcedureName == "USP_RPT_SELECT_AUTO_PP_TURNAROUNDDAYS_Local_Mail")
                    {
                        new BL_Common.Form_Common_Method().AUTO_PP_TURNAROUNDDAYS_Local_Mail_Main();
                        varSucessesFull = true;                       
                    }
                    else if (varProcedureName == "USP_SELECT_CITYGROUP_FOR_MAIL")
                    {
                        new BL_Common.Form_Common_Method().SendEmail_Pending_Jobs_CityGroupWise();
                        varSucessesFull = true;

                        new BL_Common.Form_Common_Method().SendEmail_Pending_Jobs_CityGroupWise_Solitaire();
                        varSucessesFull = true;
                    }
                    else if (varProcedureName == "USP_SELECT_VERIFY_BARCODES_STOCK")
                    {
                        if (varDescription == "Verify Barcodes Stock")
                        {
                            new BL_Common.Form_Common_Method().SendEmail_Verify_Barcodes_Stock();
                            varSucessesFull = true;
                        }
                        else
                        {
                            new BL_Common.Form_Common_Method().SendEmail_Verify_Stock();
                            varSucessesFull = true;
                        }
                    }
                    else if (varProcedureName == "MISSEDELIVERY_City_Group_Wise")
                    {
                        new BL_Common.Form_Common_Method().SendEmail_MissedDelivery_Dailly();
                        varSucessesFull = true;
                    }
                    else if (varProcedureName == "usp_Select_Mismatch_PriceInJobEntry_for_Mail")
                    {
                        new BL_Common.Form_Common_Method().SendEmail_EMAILS_PP_TJobEntry_Changed_Price_for_Mail();
                        varSucessesFull = true;
                    }
                    else if (varProcedureName == "USP_SELECT_REORDERPOINT_EMAIL_DAILY")
                    {
                        new BL_Common.Form_Common_Method().SendEmail_For_ReorderPoint_Dailly();
                        varSucessesFull = true;
                    }
                }
                if (varSucessesFull)
                {
                    ajxmngr.Alert("Send Mail Successfully..");
                }
                btnGetDetails_Click(null, null);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void grdJobCaseformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobCaseformation.DataSource = (ViewState["ScheduledJob_Detail_DataSet1"] as DataSet);
            }
        }
        protected void grdJobCaseformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScheduledJob_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdJobCaseformation.Items.Count; i++)
                {
                    grdJobCaseformation.Items[i].Edit = true;

                }
                ViewState["ScheduledJob_Edit_Row"] = false;
                grdJobCaseformation.Rebind();
            }
        }
        protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }
        protected void cmbFrequency_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }
    }
}