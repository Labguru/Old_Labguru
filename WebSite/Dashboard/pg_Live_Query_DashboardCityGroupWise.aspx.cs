using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Dashboard
{
    public partial class pg_Live_Query_DashboardCityGroupWise : System.Web.UI.Page
    {
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        const string pconst_JobEntryLOCCode = "JobEntryLOCCode";
        const string pconst_JobEntryLOC = "JobEntryLOC";
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_JobTypeID = "JobTypeID";
        const string pconst_CaseTypeID = "CaseTypeID";
        const string pconst_UnitID = "UnitID";
        const string pconst_JobEntryCaseTypeID = "JobEntryCaseTypeID";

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
                     btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }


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
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmLiveQueryDashboardCityGroupWise);

                 //   BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmLiveQueryDashboardCityGroupWise, 3211, 4, "", "labguru", "Common_I18N_New", 0);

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
                ds = new BL_Common.Form_Common_Method().Get_Live_Query_DashboardCityGroupWise(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID, 0,
                    Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                    Convert.ToInt32(cmbJobTypeSoftwareSubComponent.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobTypeSoftwareSubComponent.SelectedValue),
                    Convert.ToInt32(cmbCaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseType.SelectedValue),
                   Convert.ToInt32(cmbCaseTypeJobEntry.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseTypeJobEntry.SelectedValue),
                   varSelectedUnit);// 

                lblScreenInformation.Font.Name = "Cambria";
                lblScreenInformation.Font.Size = FontUnit.Parse("25px");
                int varNumOfTables = ds.Tables.Count;              
                if (varNumOfTables != 0)
                {
                    for (int i = 0; i < varNumOfTables; i++)
                    {
                        if (ds.Tables[i] != null || ds.Tables[i].Rows.Count > 0)
                        {
                            Label lbl = new Label();
                            lbl.ID = "lbl1" + i.ToString();
                            lbl.Text = ds.Tables[i].Rows[0]["CityGroup"].ToString() + "(" + ds.Tables[i].Rows.Count.ToString() + ")";
                            lbl.Font.Bold = true;
                            lbl.SkinID = "No_Skin";
                            lbl.Font.Size = FontUnit.XLarge;                          
                            //lbl.Style.Value = "text-align:center;";
                         
                            lbl.ForeColor = System.Drawing.ColorTranslator.FromHtml("#2919fb");

                            Label lbl1 = new Label();
                            lbl1.ID = "lbl5" + i.ToString();
                            lbl1.Text = "";
                            lbl1.Width = Unit.Percentage(100);
                            lbl1.Font.Bold = true;
                            lbl1.SkinID = "No_Skin";


                            ds.Tables[i].Columns.Remove("CityGroup");
                            RadGrid gv = new RadGrid();
                            gv.ID = "GridView" + i.ToString();
                            gv.SkinID = "Pages_Grid_Without_Height_ForLiveQuery";
                            gv.Height = Unit.Pixel(190);
                            gv.Width = Unit.Percentage(100);                                                                                    
                            gv.DataSource = ds.Tables[i];
                            gv.DataBind();
                            gv.HeaderStyle.Font.Size = FontUnit.XXLarge;
                            for (int j = 0; j < gv.Items.Count; j++)
                            {

                                gv.Items[j]["Priority"].ForeColor = System.Drawing.Color.White;
                                if (gv.Items[j]["Priority"].Text == "High")
                                {
                                    gv.Items[j]["Priority"].BackColor = System.Drawing.Color.Red;
                                }
                                if (gv.Items[j]["Priority"].Text == "Low")
                                {
                                    gv.Items[j]["Priority"].BackColor = System.Drawing.Color.Green;
                                }
                                if (gv.Items[j]["Priority"].Text == "Medium")
                                {
                                    gv.Items[j]["Priority"].BackColor = System.Drawing.Color.Yellow;
                                }

                                if (gv.Items[j]["JobTypeSoftwareSubComponentID"].Text == "3040")
                                {
                                    gv.Items[j]["Imp. No."].ForeColor = System.Drawing.Color.Black;
                                    gv.Items[j]["Imp. No."].BackColor = System.Drawing.Color.Yellow;
                                }
                                if (gv.Items[j]["JobTypeSoftwareSubComponentID"].Text == "3038")
                                {
                                    gv.Items[j]["Imp. No."].ForeColor = System.Drawing.Color.White;
                                    gv.Items[j]["Imp. No."].BackColor = System.Drawing.Color.Red;
                                }



                                string varAgeing = gv.Items[j]["Ageing"].Text;


                                string[] varAgeingSplitted = varAgeing.Split(',');

                                string[] varNoOfDays = varAgeingSplitted[1].Split(' ');
                                string[] varNoOfHrs = varAgeingSplitted[2].Split(' ');
                                

                                if (Convert.ToInt32(varNoOfDays[0].ToString()) > 0 || Convert.ToInt32(varNoOfHrs[0].ToString()) > 1)
                                {
                                    gv.Items[j]["Ageing"].BackColor = System.Drawing.Color.Red;
                                }
                                else
                                {
                                    gv.Items[j]["Priority"].ForeColor = System.Drawing.Color.White;
                                }

                              
                            }

                            gv.MasterTableView.GetColumn("JobTypeSoftwareSubComponentID").Visible = false;
                            
                            Table tbl = new Table();
                            tbl.ID = "tbl" + i.ToString();
                            TableRow tRow = new TableRow();
                            TableCell tCell = new TableCell();
                            tCell.Style.Value = "font-size:15px";
                            tCell.Controls.Add(lbl);
                            tCell.Controls.Add(gv);
                            tCell.Controls.Add(lbl1);
                            tCell.HorizontalAlign = HorizontalAlign.Center;

                            tRow.Cells.Add(tCell);
                           
                            tbl.Rows.Add(tRow);

                            pnlGridViewCityGroupWise.Controls.Add(tbl);


                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "GridCount", "GridCount('" + ds.Tables.Count.ToString() + "');", true);
                }
                else
                {
                    ajxmngr.Alert("No Records Found");
                }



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
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                
           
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

        protected void cmdUnitsIDs_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }


        //protected void cmdUnitsIDs_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    btnGetDetails_Click(null, null);
        //}
        //protected void checkHelpRequest(object sender, EventArgs e)
        //{
        //    helprequest.Checked = true;
        //}
    }
}