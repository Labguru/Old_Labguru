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

namespace DentaSoft.Dashboard
{
    public partial class pg_Cad_Cam_Dashboard_Local : System.Web.UI.Page
    {

        protected void grdQuery_Open_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQuery_Open.DataSource = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (ViewState["PP_Live_Query_Detail_DataSet1"] != null)
                {
                    (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Rows.Clear();
                    grdQuery_Open.Rebind();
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Live_Query_DashBoard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_Live_Query_DashBoard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_Cad_Cam_Dashboard_Local(objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID);


                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_Live_Query_Detail_DataSet1"] = ds;


                grdQuery_Open.DataSource = ds.Tables[0];
                grdQuery_Open.DataBind();
                if (ds.Tables[0].Rows.Count > 0)
                    grdQuery_Open.MasterTableView.Items[ds.Tables[0].Rows.Count - 1].Selected = true;
                 


                grdQuery_Pending.DataSource = ds.Tables[1];
                grdQuery_Pending.DataBind();
                if (ds.Tables[1].Rows.Count > 0)
                    grdQuery_Pending.MasterTableView.Items[ds.Tables[1].Rows.Count - 1].Selected = true;

                grdQuery_Closed.DataSource = ds.Tables[2];
                grdQuery_Closed.DataBind();
                if (ds.Tables[2].Rows.Count > 0)
                    grdQuery_Closed.MasterTableView.Items[ds.Tables[2].Rows.Count - 1].Selected = true;

                grdQuery_ReOpen.DataSource = ds.Tables[3];
                grdQuery_ReOpen.DataBind();
                if (ds.Tables[3].Rows.Count > 0)
                    grdQuery_ReOpen.MasterTableView.Items[ds.Tables[3].Rows.Count - 1].Selected = true;


                grdQuery_OpenAndClose.DataSource = ds.Tables[4];
                grdQuery_OpenAndClose.DataBind();
                if (ds.Tables[4].Rows.Count > 0)
                    grdQuery_OpenAndClose.MasterTableView.Items[ds.Tables[4].Rows.Count - 1].Selected = true;

                RadSubmitted.DataSource = ds.Tables[5];
                RadSubmitted.DataBind();
                if (ds.Tables[5].Rows.Count > 0)
                    RadSubmitted.MasterTableView.Items[ds.Tables[5].Rows.Count - 1].Selected = true;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdQuery_Open_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdQuery_Open.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        //New Added Code
        protected void grdQuery_Open_PreRender(object source, EventArgs e)
        {
            //for (int i = 0; i < grdQuery_Open.Items.Count; i++)
            //{
            //    grdQuery_Open.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;

            //    if (grdQuery_Open.Items[i]["Priority"].Text == "High")
            //    {
            //        grdQuery_Open.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;

            //    }
            //    if (grdQuery_Open.Items[i]["Priority"].Text == "Low")
            //    {
            //        grdQuery_Open.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
            //    }
            //    if (grdQuery_Open.Items[i]["Priority"].Text == "Medium")
            //    {
            //        grdQuery_Open.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
            //    }
            //    if (grdQuery_Open.Items[i]["Priority"].Text == "Hold")
            //    {
            //        grdQuery_Open.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
            //    }
            //}
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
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

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {


                                        }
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
        protected void grdQuery_Open_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Open (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Rows.Count + ")";

                //((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                //((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                //((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                //((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
            }
        }

        protected void grdQuery_ReOpen_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQuery_Open.DataSource = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet);
            }
        }

        protected void grdQuery_ReOpen_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdQuery_Open.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        protected void grdQuery_ReOpen_PreRender(object source, EventArgs e)
        {
            //for (int i = 0; i < grdQuery_ReOpen.Items.Count; i++)
            //{
            //    grdQuery_ReOpen.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
            //    if (grdQuery_ReOpen.Items[i]["Priority"].Text == "High")
            //    {
            //        grdQuery_ReOpen.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
            //    }
            //    if (grdQuery_ReOpen.Items[i]["Priority"].Text == "Low")
            //    {
            //        grdQuery_ReOpen.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
            //    }
            //    if (grdQuery_ReOpen.Items[i]["Priority"].Text == "Medium")
            //    {
            //        grdQuery_ReOpen.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
            //    }
            //    if (grdQuery_ReOpen.Items[i]["Priority"].Text == "Hold")
            //    {
            //        grdQuery_ReOpen.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
            //    }
            //}
        }

        protected void grdQuery_ReOpen_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Reject and Query (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Rows.Count + ")";


                //((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                //((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                //((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                //((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
            }
        }

        //rupesh start
        protected void grdQuery_OpenAndClose_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQuery_Open.DataSource = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet);
            }
        }

        protected void grdQuery_OpenAndClose_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdQuery_Open.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        protected void grdQuery_OpenAndClose_PreRender(object source, EventArgs e)
        {
            //for (int i = 0; i < grdQuery_OpenAndClose.Items.Count; i++)
            //{
            //    grdQuery_OpenAndClose.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
            //    if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "High")
            //    {
            //        grdQuery_OpenAndClose.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
            //    }
            //    if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "Low")
            //    {
            //        grdQuery_OpenAndClose.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
            //    }
            //    if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "Medium")
            //    {
            //        grdQuery_OpenAndClose.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
            //    }
            //    if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "Hold")
            //    {
            //        grdQuery_OpenAndClose.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
            //    }
            //}
        }

        protected void grdQuery_OpenAndClose_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Approve and FPT upload (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Rows.Count + ")";


                //    ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
            }
        }

        //end

        protected void grdQuery_Pending_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQuery_Open.DataSource = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet);
            }
        }

        protected void grdQuery_Pending_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdQuery_Open.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        protected void grdQuery_Pending_PreRender(object source, EventArgs e)
        {
            //for (int i = 0; i < grdQuery_Pending.Items.Count; i++)
            //{
            //    grdQuery_Pending.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
            //    if (grdQuery_Pending.Items[i]["Priority"].Text == "High")
            //    {
            //        grdQuery_Pending.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
            //    }
            //    if (grdQuery_Pending.Items[i]["Priority"].Text == "Low")
            //    {
            //        grdQuery_Pending.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
            //    }
            //    if (grdQuery_Pending.Items[i]["Priority"].Text == "Medium")
            //    {
            //        grdQuery_Pending.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
            //    }
            //    if (grdQuery_Pending.Items[i]["Priority"].Text == "Hold")
            //    {
            //        grdQuery_Pending.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
            //    }
            //}
        }

        protected void grdQuery_Pending_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Job Entry Pending (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Rows.Count + ")";
                //    ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
            }
        }

        protected void grdQuery_Closed_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQuery_Open.DataSource = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet);
            }
        }

        protected void grdQuery_Closed_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdQuery_Open.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        protected void grdQuery_Closed_PreRender(object source, EventArgs e)
        {
            //for (int i = 0; i < grdQuery_Closed.Items.Count; i++)
            //{
            //    grdQuery_Closed.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
            //    if (grdQuery_Closed.Items[i]["Priority"].Text == "High")
            //    {
            //        grdQuery_Closed.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
            //    }
            //    if (grdQuery_Closed.Items[i]["Priority"].Text == "Low")
            //    {
            //        grdQuery_Closed.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
            //    }
            //    if (grdQuery_Closed.Items[i]["Priority"].Text == "Medium")
            //    {
            //        grdQuery_Closed.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
            //    }
            //    if (grdQuery_Closed.Items[i]["Priority"].Text == "Hold")
            //    {
            //        grdQuery_Closed.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
            //    }

            //}
        }

        protected void grdQuery_Closed_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                if (ViewState["PP_Live_Query_Detail_DataSet1"] != null)
                    ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Job Entry Done But FTP Pending (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Rows.Count + ")";

                //    ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
            }
        }

        protected void RadSubmitted_PreRender(object sender, EventArgs e)
        {

        }

        protected void RadSubmitted_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                RadSubmitted.DataSource = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet);
            }
        }

        protected void RadSubmitted_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadSubmitted.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;

        }

        protected void RadSubmitted_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                if (ViewState["PP_Live_Query_Detail_DataSet1"] != null)
                    ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Re - Open / Re - Submitted (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[5].Rows.Count + ")";

                //    ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                //    ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
            }
            
        }
    }
}
