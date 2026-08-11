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


namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_TurnAroundDays_New : System.Web.UI.Page
    {
        #region Varible_Declaration
        //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                txtUnits.Text = "";
                txtDays.Text = "";
                cmbCustomer.SelectedValue = "0";

                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                grdTurnAroundDaysDetails.DataSource = null;
                grdTurnAroundDaysDetails.DataBind();

                lblRecordCount.Text = "No of Record(s) : " + 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_TurnAroundDays_New, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_rpt_pp_TurnAroundDays_New_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, "",0, objLogin_Information.LoginUserID, 0, 0, 1);
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                        btnGetDetails_Click(null,null);
                    }
                    else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        if (cmbOU.Items.Count == 2)
                        {
                            cmbOU.Enabled = false;
                            (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                            btnGetDetails_Click(null, null);
                        }
                        else
                        {
                            cmbOU.Enabled = true;
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                finally
                {
                    //objWS_ProductionPlanning = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string varSelectedOU = "";
                int varSelectedOUCount = 0;

                for (int i = 0; i < cmbOU.Items.Count; i++)
                {
                    if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                    {
                        varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                        varSelectedOUCount++;
                    }
                }

                if (varSelectedOU == "")
                {
                    ajxmngr.Alert("Please Select OU.");
                    return;
                }

                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.GetTurnAroundDaysDetails(
                     objLogin_Information.LoginOrganizationUnitID,
                     varSelectedOU.Substring(1),
                     objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                     objLogin_Information.NatureOfBusinessID,
                     Convert.ToInt32(txtUnits.Text == "" ? "0" : txtUnits.Text),
                      Convert.ToInt32(txtDays.Text == "" ? "0" : txtDays.Text),
                     Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                     Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                     Convert.ToInt32(cmbCustomer.SelectedValue == "" ? "0" : cmbCustomer.SelectedValue));

                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                grdTurnAroundDaysDetails.Columns.Clear();
                foreach (DataColumn col in SQL_MyDataSet_Detail_Information.Tables[0].Columns)
                {
                    GridBoundColumn boundColumn = new GridBoundColumn();
                    grdTurnAroundDaysDetails.MasterTableView.Columns.Add(boundColumn);
                    boundColumn.HeaderText = col.ColumnName;
                    boundColumn.UniqueName = col.ColumnName;
                    boundColumn.DataField = col.ColumnName;
                    boundColumn.HeaderStyle.Font.Bold = true;
                    boundColumn.ItemStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                    boundColumn.HeaderStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;

                    boundColumn.FooterStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn.FooterStyle.HorizontalAlign = HorizontalAlign.Center;
                    boundColumn.FooterStyle.Font.Bold = true;

                    if (col.ColumnName != "Days")
                    {
                        boundColumn.Aggregate = GridAggregateFunction.Sum;
                        boundColumn.FooterText = " ";
                    }
                    else
                    {
                        boundColumn.FooterText = "Total";
                    }
                    boundColumn.DataType = col.DataType;
                    if (col.DataType != typeof(System.Int32))
                    {
                        boundColumn.DataFormatString = "{0:f2}";
                    }
                    if (boundColumn.HeaderText.Contains("%"))
                        boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(67);
                    else
                        boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(53);
                }

                grdTurnAroundDaysDetails.DataSource = SQL_MyDataSet_Detail_Information;
                grdTurnAroundDaysDetails.DataBind();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert(ex.Message);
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
                //case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                //    {
                //        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                //        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                //        {

                //            switch (Convert.ToInt16(varSearchComponent[1]))
                //            {
                               
                //            }
                //        }
                //        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                //        hdfSoftwareSubComponentID.Value = "";
                //    }
                //    break;
            }
        }

        protected void grdTurnAroundDaysDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pg_rpt_pp_TurnAroundDays_New_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTurnAroundDaysDetails);

                }

            }
            //End
        }
    }
}
