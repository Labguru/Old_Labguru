using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_TPrintWarrantyCard : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;


        const string pconst_grd_Select = "Select";
        const string pconst_grd_Imp_No = "Imp. No.";
        const string pconst_grd_Imp_Date = "Imp. Date";
        const string pconst_grd_Patient = "Patient";
        const string pconst_grd_Dentist = "Dentist";
        const string pconst_grd_Expiry = "Expiry Date";
        const string pconst_grd_UID = "UID";
        const string pconst_grd_CreationDate = "CreationDate";


        const int pconst_grd_grdPrintwarranty_ColIndex_Imp_No = 1;
        const int pconst_grd_grdPrintwarranty_ColIndex_Imp_Date = 2;
        const int pconst_grd_grdPrintwarranty_ColIndex_Patient = 3;
        const int pconst_grd_grdPrintwarranty_ColIndex_Dentist = 4; 
        const int pconst_grd_grdPrintwarranty_ColIndex_Expiry = 5;
        const int pconst_grd_grdPrintwarranty_ColIndex_UID = 6;
        const int pconst_grd_grdPrintwarranty_ColIndex_CreationDate = 7;



        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TWarrantyCard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PP_TPrintWarranty_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    ViewState["OrganizationMapping_Edit_Row"] = true;

                    //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPrintwarranty);
                    //ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
                    //grdPrintwarranty.DataSource = SQL_MyDataSet_Detail_Information;
                    //grdPrintwarranty.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void grdPrintwarranty_ItemDataBound(object sender, GridItemEventArgs e)
        {
            
        }

        protected void grdPrintwarranty_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
            {
                for (int i = 0; i < grdPrintwarranty.Items.Count; i++)
                {
                    grdPrintwarranty.Items[i].Edit = true;
                }
                grdPrintwarranty.Rebind();

                ViewState["OrganizationMapping_Edit_Row"] = false;
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string CaseNotAvailable = "";
            DataSet ds = new DataSet();
            DataSet ds_New = new DataSet();

            ds = new BL_Common.Form_Common_Method().Get_MM_Common_WarrantyCard(txtCode.Text, objLogin_Information.LoginOrganizationUnitID,
                  "", "", (null as DataSet),false, out CaseNotAvailable);

            if(ds.Tables.Count == 0)
            {
                btnClear_Click(null, null);
            }

            if (CaseNotAvailable != "")
            {
                txtCode.Text = "";
                ajxmngr.Alert(CaseNotAvailable);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return;
            }

            if (ViewState["PP_TWarrantyCard"] == null)
            {
                ds_New = ds;
                ViewState["PP_TWarrantyCard"] = ds_New;
            }
            else
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if ((ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].Select("[Imp. No.] ='" + txtCode.Text.Trim() + "'").Length == 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            (ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].ImportRow(ds.Tables[0].Rows[i]);
                        }
                       
                    }
                }

            }
            if (CaseNotAvailable != "")
            {
                ajxmngr.Alert(CaseNotAvailable);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return;
            }
            else
            {

                grdPrintwarranty.VirtualItemCount = (ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].Rows.Count;
                grdPrintwarranty.DataSource = (DataSet)ViewState["PP_TWarrantyCard"];
                grdPrintwarranty.DataBind();
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            txtCode.Text = "";

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Text = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            //if (ViewState["PP_TWarrantyCard"] != null)
            //{
                ViewState["PP_TWarrantyCard"] = null;
                //(ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].Rows.Clear();
                BL_Common.Grid_Common_Function.Clear_Grid(grdPrintwarranty);
                grdPrintwarranty.DataSource = (DataSet)ViewState["PP_TWarrantyCard"];
                grdPrintwarranty.DataBind();

           // }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            ReportDocument myReportDocument = new ReportDocument();
            (ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].TableName = "Show_RPT_PP_PrintWarrantyCard";
            myReportDocument.Load(Server.MapPath(@"~/WarrantyCards/WarrantyCard_Print.rpt")); 

            if (objWS_ProductionPlanning.Show_RPT_PP_PrintWarrantyCard(Session, this, myReportDocument, (ViewState["PP_TWarrantyCard"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return;
            }
        }

        protected void lnkbtnPrint_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileName = item["FileName"].Text;
            ReportDocument myReportDocument = new ReportDocument();
            (ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].TableName = "Show_RPT_PP_PrintWarrantyCard";
            myReportDocument.Load(Server.MapPath(@"~/WarrantyCards/WarrantyCard.rpt"));
           // myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + varFileName + "\"";
            DataSet ds_new = (ViewState["PP_TWarrantyCard"] as DataSet).Copy();
            ds_new.Tables[0].Rows.Clear();
            ds_new.AcceptChanges();
            ds_new.Tables[0].ImportRow((ViewState["PP_TWarrantyCard"] as DataSet).Tables[0].Rows[item.ItemIndex]);
            if (objWS_ProductionPlanning.Show_RPT_PP_PrintWarrantyCard(Session, this, myReportDocument, ds_new) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return;
            }
        }
        byte varSendEmailFlag = 0;
        protected void lnkbtnSendMail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varImpNo = item["Imp. No."].Text;
            ReportDocument myReportDocument = new ReportDocument();

            try
            {
                myReportDocument.Load(Server.MapPath(@"~/WarrantyCards/WarrantyCard.rpt"));
                //myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + varImpNo + "\"";

                new BL_Common.Form_Common_Method().Common_WarrantyCard(objLogin_Information.LoginOrganizationUnitID, myReportDocument, varImpNo);
                ajxmngr.Alert("Warranty Cards mail Sent successfully");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                ajxmngr.Alert(ex.Message);
            }

        }
    }
}
