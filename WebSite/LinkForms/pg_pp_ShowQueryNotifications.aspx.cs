using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_ShowQueryNotifications : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer = 0;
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["ShowQueryNotifications_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    GetQueriesToNotify();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                   // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        public void GetQueriesToNotify()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (HttpContext.Current.Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new BL_Common.Form_Common_Method().GetQueriesToNotify(objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, 0);

            ViewState["QueriesToNotify"] = ds;
            grdQueriesDetails.DataSource = ds;
            grdQueriesDetails.DataBind();
        }

        protected void grdQueriesDetails_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            string varTransactionnumber, varStatus;

            if (e.CommandName == "RowClick")
            {
                if (e.Item.IsInEditMode == false)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varIndex = 0;
                    varIndex = Convert.ToInt32(e.CommandArgument);
                    varTransactionnumber = grdQueriesDetails.Items[varIndex]["QueryNo"].Text;
                    varStatus = grdQueriesDetails.Items[varIndex]["Status"].Text;

                    if (objLogin_Information.LoginUserID != 1)
                    {
                        if (//Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[varIndex]["ReadyByID"]) > 0 
                            //&& Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[varIndex]["ReadyByID"]) == objLogin_Information.LoginUserID
                            //&& 
                            grdQueriesDetails.Items[varIndex].BackColor != System.Drawing.Color.White)
                        {
                            new BL_Common.Form_Common_Method().InsertReadStatus(objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID,
                                objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, varTransactionnumber, varStatus,objLogin_Information.LoginUserID);
                        }
                    }
                  //  ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow1", "SetCount();", true);
                    GetQueriesToNotify();

                    //Open VIEW AGENT ATTEMPTS
                    int varTicketRegisterID, varReferenceID;
                    string varTicketNo, varImpNo;
                    varTicketRegisterID = Convert.ToInt32(grdQueriesDetails.Items[varIndex]["TicketRegisterID"].Text.ToString());
                    varReferenceID = Convert.ToInt32(grdQueriesDetails.Items[varIndex]["ReferenceID"].Text.ToString());
                    varTicketNo = grdQueriesDetails.Items[varIndex]["QueryNo"].Text; 
                    varImpNo = grdQueriesDetails.Items[varIndex]["JobEntryNo"].Text; 

                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_TicketAttachments(" + varTicketRegisterID + "," + varReferenceID + ",2,'" + varTicketNo + "','" + varImpNo + "')", true);
                }
            }
        }

        protected void grdQueriesDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }

        protected void grdQueriesDetails_PreRender(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            for (int i = 0; i < (ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[i]["ReadyByID"]) > 0 && Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[i]["ReadyByID"]) == objLogin_Information.LoginUserID)
                {
                    grdQueriesDetails.Items[i].BackColor = System.Drawing.Color.White;
                }
                else
                {
                    grdQueriesDetails.Items[i].BackColor = System.Drawing.Color.LightSteelBlue;
                }
                //else if (Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[i]["ReadyByID"]) > 0 && Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[i]["ReadyByID"]) != objLogin_Information.LoginUserID)
                //{

                //}
                //else if (Convert.ToInt32((ViewState["QueriesToNotify"] as DataSet).Tables[0].Rows[i]["ReadyByID"]) == 0)
                //{

                //}
            }
        }

        protected void grdQueriesDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQueriesDetails.DataSource = (ViewState["QueriesToNotify"] as DataSet).Tables[0];
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            GetQueriesToNotify();
        }
    }
}