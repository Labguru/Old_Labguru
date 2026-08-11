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
    public partial class pg_Live_Query_Dashboard : System.Web.UI.Page
    {
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        const string pconst_JobTypeID = "JobTypeID";
        const string pconst_CaseTypeID = "CaseTypeID";
        const string pconst_JobEntryCaseTypeID = "JobEntryCaseTypeID";
        const string pconst_JobEntryLOCCode = "JobEntryLOCCode";
        const string pconst_JobEntryLOC = "JobEntryLOC";
        const string pconst_UnitID= "UnitID";
        const string pconst_grdBlankSpace = "&nbsp;";
        //const string pconst_JobEntry_Source = BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS;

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
                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }


                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Live_Query_DashBoard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_Live_Query_DashBoard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobTypeSoftwareSubComponent, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.JobEntry_Type, false, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseTypeJobEntry, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmdUnitsIDs, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Units, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbCaseTypeJobEntry.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbCaseTypeJobEntry.SelectedValue = "0";
                    Set_Cookies();
                    Get_Cookies();
                   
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
                string varSelectedUnit = "";
                string varSelectedUnitText = "";
                int varSelectedUnitCount = 0;

                for (int i = 0; i < cmdUnitsIDs.Items.Count; i++)
                {
                    if ((cmdUnitsIDs.Items[i].FindControl("chkcmdUnitIDs") as CheckBox).Checked == true)
                    {
                        varSelectedUnit = varSelectedUnit + "," + (cmdUnitsIDs.Items[i].FindControl("lblcmdUnitIDs") as Label).Text;
                        varSelectedUnitText = (cmdUnitsIDs.Items[i].FindControl("lblcmdUnitIDs") as Label).Text;
                        varSelectedUnitCount++;
                    }
                }

                ViewState["unit"] = varSelectedUnit;
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_Live_Query_Dashboard(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID, 0,
                    Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                    Convert.ToInt32(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue),
                    Convert.ToInt32(cmbCaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseType.SelectedValue),
                   Convert.ToInt32(cmbCaseTypeJobEntry.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseTypeJobEntry.SelectedValue),
                   varSelectedUnit); //varSelectedUnit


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
            for (int i = 0; i < grdQuery_Open.Items.Count; i++)
            {
                grdQuery_Open.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;

                if (grdQuery_Open.Items[i]["Priority"].Text == "High")
                {
                    grdQuery_Open.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;

                }
                if (grdQuery_Open.Items[i]["Priority"].Text == "Low")
                {
                    grdQuery_Open.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
                }
                if (grdQuery_Open.Items[i]["Priority"].Text == "Medium")
                {
                    grdQuery_Open.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
                }
                if (grdQuery_Open.Items[i]["Priority"].Text == "Hold")
                {
                    grdQuery_Open.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
                }

                if (grdQuery_Open.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3038") // color change for Redo job
                {
                    grdQuery_Open.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                    grdQuery_Open.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_Open.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3040") // color change for Correction job
                {
                    grdQuery_Open.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.Black;
                    grdQuery_Open.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Yellow;
                }
            }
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
                
                ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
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
            for (int i = 0; i < grdQuery_ReOpen.Items.Count; i++)
            {
                grdQuery_ReOpen.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
                if (grdQuery_ReOpen.Items[i]["Priority"].Text == "High")
                {
                    grdQuery_ReOpen.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_ReOpen.Items[i]["Priority"].Text == "Low")
                {
                    grdQuery_ReOpen.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
                }
                if (grdQuery_ReOpen.Items[i]["Priority"].Text == "Medium")
                {
                    grdQuery_ReOpen.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
                }
                if (grdQuery_ReOpen.Items[i]["Priority"].Text == "Hold")
                {
                    grdQuery_ReOpen.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
                }
                
                if (grdQuery_ReOpen.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3038")// color change for Redo job
                {
                    grdQuery_ReOpen.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                    grdQuery_ReOpen.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_ReOpen.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3040")// color change for Correction job
                {
                    grdQuery_ReOpen.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.Black;
                    grdQuery_ReOpen.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Yellow;
                }
            }
        }

        protected void grdQuery_ReOpen_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Re-Open (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Rows.Count + ")";


                ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[3].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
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
            for (int i = 0; i < grdQuery_OpenAndClose.Items.Count; i++)
            {
                grdQuery_OpenAndClose.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
                if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "High")
                {
                    grdQuery_OpenAndClose.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "Low")
                {
                    grdQuery_OpenAndClose.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
                }
                if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "Medium")
                {
                    grdQuery_OpenAndClose.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
                }
                if (grdQuery_OpenAndClose.Items[i]["Priority"].Text == "Hold")
                {
                    grdQuery_OpenAndClose.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
                }
              
                if (grdQuery_OpenAndClose.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3038")// color change for Redo job
                {
                    grdQuery_OpenAndClose.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                    grdQuery_OpenAndClose.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_OpenAndClose.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3040")// color change for Correction job
                {
                    grdQuery_OpenAndClose.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.Black;
                    grdQuery_OpenAndClose.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Yellow;
                }
            }
        }

        protected void grdQuery_OpenAndClose_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Close and Hold (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Rows.Count + ")";


                ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[4].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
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
            for (int i = 0; i < grdQuery_Pending.Items.Count; i++)
            {
                grdQuery_Pending.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
                if (grdQuery_Pending.Items[i]["Priority"].Text == "High")
                {
                    grdQuery_Pending.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_Pending.Items[i]["Priority"].Text == "Low")
                {
                    grdQuery_Pending.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
                }
                if (grdQuery_Pending.Items[i]["Priority"].Text == "Medium")
                {
                    grdQuery_Pending.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
                }
                if (grdQuery_Pending.Items[i]["Priority"].Text == "Hold")
                {
                    grdQuery_Pending.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
                }
               
                if (grdQuery_Pending.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3038")// color change for Redo job
                {
                    grdQuery_Pending.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                    grdQuery_Pending.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_Pending.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3040")// color change for Correction job
                {
                    grdQuery_Pending.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.Black;
                    grdQuery_Pending.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Yellow;
                }
            }
        }

        protected void grdQuery_Pending_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Pending (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Rows.Count + ")";
                ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[1].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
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
            for (int i = 0; i < grdQuery_Closed.Items.Count; i++)
            {
                grdQuery_Closed.Items[i]["Priority"].ForeColor = System.Drawing.Color.White;
                if (grdQuery_Closed.Items[i]["Priority"].Text == "High")
                {
                    grdQuery_Closed.Items[i]["Priority"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_Closed.Items[i]["Priority"].Text == "Low")
                {
                    grdQuery_Closed.Items[i]["Priority"].BackColor = System.Drawing.Color.Green;
                }
                if (grdQuery_Closed.Items[i]["Priority"].Text == "Medium")
                {
                    grdQuery_Closed.Items[i]["Priority"].BackColor = System.Drawing.Color.Yellow;
                }
                if (grdQuery_Closed.Items[i]["Priority"].Text == "Hold")
                {
                    grdQuery_Closed.Items[i]["Priority"].ForeColor = System.Drawing.Color.Black;
                }
               
                if (grdQuery_Closed.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3038") // color change for Redo job
                {
                    grdQuery_Closed.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                    grdQuery_Closed.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                }
                if (grdQuery_Closed.Items[i]["JobTypeSoftwareSubComponentID"].Text == "3040") // color change for Correction job
                {
                    grdQuery_Closed.Items[i]["TransactionNumber"].ForeColor = System.Drawing.Color.Black;
                    grdQuery_Closed.Items[i]["TransactionNumber"].BackColor = System.Drawing.Color.Yellow;
                }

            }
        }

        protected void grdQuery_Closed_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                if (ViewState["PP_Live_Query_Detail_DataSet1"] != null)
                    ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "Closed (" + (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Rows.Count + ")";

                ((e.Item as GridCommandItem).FindControl("lblHigh") as Label).Text = "High : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "High").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblMedium") as Label).Text = "Medium : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Medium").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblLow") as Label).Text = "Low : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Low").Count()) + " ,";
                ((e.Item as GridCommandItem).FindControl("lblHold") as Label).Text = "Hold : " + Convert.ToString((ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[2].Select().Where(s => s["Priority"].ToString() == "Hold").Count());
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

                HttpCookie JobTypeID = new HttpCookie(pconst_JobTypeID);
                JobTypeID[pconst_JobTypeID] = Convert.ToString(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue);
                JobTypeID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobTypeID);

                HttpCookie CaseTypeID = new HttpCookie(pconst_CaseTypeID);
                CaseTypeID[pconst_CaseTypeID] = Convert.ToString(cmbCaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseType.SelectedValue);
                CaseTypeID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(CaseTypeID);

                HttpCookie JobEntryCaseTypeID = new HttpCookie(pconst_JobEntryCaseTypeID);
                JobEntryCaseTypeID[pconst_JobEntryCaseTypeID] = Convert.ToString(cmbCaseTypeJobEntry.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseTypeJobEntry.SelectedValue);
                JobEntryCaseTypeID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(JobEntryCaseTypeID);

                string varSelectedUnit = "";
                string varSelectedUnitText = "";
                int varSelectedUnitCount = 0;

                for (int i = 0; i < cmdUnitsIDs.Items.Count; i++)
                {
                    if ((cmdUnitsIDs.Items[i].FindControl("chkcmdUnitIDs") as CheckBox).Checked == true)
                    {
                        varSelectedUnit = varSelectedUnit + "," + (cmdUnitsIDs.Items[i].FindControl("lblcmdUnitIDs") as Label).Text;
                        varSelectedUnitText = (cmdUnitsIDs.Items[i].FindControl("lblcmdUnitIDs") as Label).Text;
                        varSelectedUnitCount++;
                    }
                }

                HttpCookie UnitID = new HttpCookie(pconst_UnitID);
                UnitID[pconst_UnitID] = Convert.ToString(varSelectedUnit == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSelectedUnit);
                UnitID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(UnitID);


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
                HttpCookie JobTypeID = Request.Cookies[pconst_JobTypeID];
                cmbJobTypeSoftwareSubComponent.SelectedValue = (JobTypeID == null ? "" : JobTypeID[pconst_JobTypeID].ToString());
                HttpCookie CaseTypeID = Request.Cookies[pconst_CaseTypeID];
                cmbCaseType.SelectedValue = (CaseTypeID == null ? "" : CaseTypeID[pconst_CaseTypeID].ToString());
                HttpCookie JobEntryCaseTypeID = Request.Cookies[pconst_JobEntryCaseTypeID];
                cmbCaseTypeJobEntry.SelectedValue = (JobEntryCaseTypeID == null ? "" : JobEntryCaseTypeID[pconst_JobEntryCaseTypeID].ToString());




                cmdUnitsIDs.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmdUnitsIDs, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Units, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                //cmdUnitsIDs.Items.Remove(0);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                HttpCookie UnitsID = Request.Cookies[pconst_UnitID];
                cmdUnitsIDs.SelectedValue = (UnitsID == null ? "" : UnitsID[pconst_UnitID].ToString());
                PAgeFillUnits(UnitsID == null ? "" : UnitsID[pconst_UnitID].ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void cmbJobEntryLocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
           
            btnGetDetails_Click(null, null);
        }

        protected void cmbJobTypeSoftwareSubComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnGetDetails_Click(null, null);
        }

        protected void cmbCaseType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }

        protected void btnFix_Click(object sender, EventArgs e)
        {
            Set_Cookies();
        }

        protected void cmbCaseTypeJobEntry_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }

        public void PAgeFillUnits(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmdUnitsIDs.Items.Count; j++)
                {
                    if ((cmdUnitsIDs.Items[j].FindControl("lblcmdUnitIDs") as Label).Text == arrays[i].ToString())
                    {
                        (cmdUnitsIDs.Items[j].FindControl("chkcmdUnitIDs") as CheckBox).Checked = true;
                    }
                }
            }
        }

        protected void cmdUnitsIDs_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }
    }
}
