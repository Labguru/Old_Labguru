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
    public partial class pg_rpt_pp_SalesAnalysis : System.Web.UI.Page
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
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                //for (int i = 0; i < cmbMonthCompare.Items.Count; i++)
                //{
                //    (cmbMonthCompare.Items[i].FindControl("chkSelectMonthCompare") as CheckBox).Checked = false;

                //}

                //for (int i = 0; i < cmbMonthWith.Items.Count; i++)
                //{
                //    (cmbMonthWith.Items[i].FindControl("chkSelectMonthWith") as CheckBox).Checked = false;

                //}
                cmbRowLabel.SelectedValue = "0";
                cmbColumnLabel.SelectedValue = "0";
                cmbCriteria.SelectedValue = "0";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                cmbState.SelectedValue = "0";
                cmbCustomerArea.SelectedValue = "0";
                cmbCity.SelectedValue = "0";
                cmbStation.SelectedValue = "0";
                cmbCompareWith.SelectedValue = "0";

                //cmbCompareWithMonth.ClearSelection();
                //cmbCompareMonth.ClearSelection();

                grdSalesAnalysis.DataSource = null;
                grdSalesAnalysis.DataBind();
                //if (ViewState["Sales_Analysis_Report_Dataset"] != null)
                //{
                //    (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows.Clear();
                //    grdSalesDetails.DataSource = (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0];
                //    grdSalesDetails.DataBind();
                //}

                //    lblRecordCount.Text = "";
                //  lblRecordCount.Visible = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_SalesAnalysis, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                    }
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompareYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginCompanyID, false);
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompareWith, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginCompanyID, false);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompareYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, false);
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompareWith, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, false);

                    }
                    if (objLogin_Information.LoginCompanyID == 2 || objLogin_Information.LoginCompanyID == 4)
                    {
                        cmbCompareMonth.Items.Insert(0, new RadListBoxItem("Jan", "1"));
                        cmbCompareMonth.Items.Insert(1, new RadListBoxItem("Feb", "2"));
                        cmbCompareMonth.Items.Insert(2, new RadListBoxItem("Mar", "3"));
                        cmbCompareMonth.Items.Insert(3, new RadListBoxItem("Apr", "4"));
                        cmbCompareMonth.Items.Insert(4, new RadListBoxItem("May", "5"));
                        cmbCompareMonth.Items.Insert(5, new RadListBoxItem("Jun", "6"));
                        cmbCompareMonth.Items.Insert(6, new RadListBoxItem("Jul", "7"));
                        cmbCompareMonth.Items.Insert(7, new RadListBoxItem("Aug", "8"));
                        cmbCompareMonth.Items.Insert(8, new RadListBoxItem("Sep", "9"));
                        cmbCompareMonth.Items.Insert(9, new RadListBoxItem("Oct", "10"));
                        cmbCompareMonth.Items.Insert(10, new RadListBoxItem("Nov", "11"));
                        cmbCompareMonth.Items.Insert(11, new RadListBoxItem("Dec", "12"));


                        cmbCompareWithMonth.Items.Insert(0, new RadListBoxItem("Jan", "1"));
                        cmbCompareWithMonth.Items.Insert(1, new RadListBoxItem("Feb", "2"));
                        cmbCompareWithMonth.Items.Insert(2, new RadListBoxItem("Mar", "3"));
                        cmbCompareWithMonth.Items.Insert(3, new RadListBoxItem("Apr", "4"));
                        cmbCompareWithMonth.Items.Insert(4, new RadListBoxItem("May", "5"));
                        cmbCompareWithMonth.Items.Insert(5, new RadListBoxItem("Jun", "6"));
                        cmbCompareWithMonth.Items.Insert(6, new RadListBoxItem("Jul", "7"));
                        cmbCompareWithMonth.Items.Insert(7, new RadListBoxItem("Aug", "8"));
                        cmbCompareWithMonth.Items.Insert(8, new RadListBoxItem("Sep", "9"));
                        cmbCompareWithMonth.Items.Insert(9, new RadListBoxItem("Oct", "10"));
                        cmbCompareWithMonth.Items.Insert(10, new RadListBoxItem("Nov", "11"));
                        cmbCompareWithMonth.Items.Insert(11, new RadListBoxItem("Dec", "12"));
                    }
                    else
                    {
                        cmbCompareMonth.Items.Insert(0, new RadListBoxItem("Apr", "4"));
                        cmbCompareMonth.Items.Insert(1, new RadListBoxItem("May", "5"));
                        cmbCompareMonth.Items.Insert(2, new RadListBoxItem("Jun", "6"));
                        cmbCompareMonth.Items.Insert(3, new RadListBoxItem("Jul", "7"));
                        cmbCompareMonth.Items.Insert(4, new RadListBoxItem("Aug", "8"));
                        cmbCompareMonth.Items.Insert(5, new RadListBoxItem("Sep", "9"));
                        cmbCompareMonth.Items.Insert(6, new RadListBoxItem("Oct", "10"));
                        cmbCompareMonth.Items.Insert(7, new RadListBoxItem("Nov", "11"));
                        cmbCompareMonth.Items.Insert(8, new RadListBoxItem("Dec", "12"));
                        cmbCompareMonth.Items.Insert(9, new RadListBoxItem("Jan", "1"));
                        cmbCompareMonth.Items.Insert(10, new RadListBoxItem("Feb", "2"));
                        cmbCompareMonth.Items.Insert(11, new RadListBoxItem("Mar", "3"));


                        cmbCompareWithMonth.Items.Insert(0, new RadListBoxItem("Apr", "4"));
                        cmbCompareWithMonth.Items.Insert(1, new RadListBoxItem("May", "5"));
                        cmbCompareWithMonth.Items.Insert(2, new RadListBoxItem("Jun", "6"));
                        cmbCompareWithMonth.Items.Insert(3, new RadListBoxItem("Jul", "7"));
                        cmbCompareWithMonth.Items.Insert(4, new RadListBoxItem("Aug", "8"));
                        cmbCompareWithMonth.Items.Insert(5, new RadListBoxItem("Sep", "9"));
                        cmbCompareWithMonth.Items.Insert(6, new RadListBoxItem("Oct", "10"));
                        cmbCompareWithMonth.Items.Insert(7, new RadListBoxItem("Nov", "11"));
                        cmbCompareWithMonth.Items.Insert(8, new RadListBoxItem("Dec", "12"));
                        cmbCompareWithMonth.Items.Insert(9, new RadListBoxItem("Jan", "1"));
                        cmbCompareWithMonth.Items.Insert(10, new RadListBoxItem("Feb", "2"));
                        cmbCompareWithMonth.Items.Insert(11, new RadListBoxItem("Mar", "3"));

                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            List<string> compareMonth = new List<string>();
            List<string> compareWithMonth = new List<string>();

            //compareMonth.Add(cmbCompareMonthNew.Text);
            //compareWithMonth.Add(cmbCompareWithMonthNew.Text);
            //cmbCompareMonthNew.SelectedValue = "0";
            //cmbCompareWithMonthNew.SelectedValue = "0";
        }



        protected void grdSalesAnalysis_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {
            //string CompareMonths
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                    ajxmngr.Alert("Please Select OU");
                    return;
                }

                if ((cmbRowLabel.SelectedValue == "3" && cmbColumnLabel.SelectedValue == "1")
                    || (cmbRowLabel.SelectedValue == "3" && cmbColumnLabel.SelectedValue == "1"))
                {
                    ajxmngr.Alert("Row Label and Column Label Cannot be Same.");
                    return;
                }
                string cmbCompareMonths = string.Empty;
                string monthTxt = string.Empty, CmonthTxt = string.Empty;
                int addedValue = 0;
                string cmbCompareWithMontsWith = string.Empty;
                List<int> months = new List<int>();
                List<int> Cmonths = new List<int>();
                for (int i = 0; i < cmbCompareMonthandtrnsfrto.Items.Distinct().Count(); i++)
                {
                    addedValue = Convert.ToInt32(cmbCompareMonthandtrnsfrto.Items[i].Value);
                    if (months.IndexOf(addedValue) == -1)
                    {
                        months.Add(Convert.ToInt32(addedValue));
                    }

                }
                cmbCompareMonths = string.Join(",", months.Select(n => n.ToString()).ToArray());

                for (int i = 0; i < cmbCompareWithMonthandtrnsfrto.Items.Distinct().Count(); i++)
                {
                    addedValue = Convert.ToInt32(cmbCompareWithMonthandtrnsfrto.Items[i].Value);
                    if (Cmonths.IndexOf(addedValue) == -1)
                    {
                        Cmonths.Add(Convert.ToInt32(addedValue));
                    }

                }
                cmbCompareWithMontsWith = string.Join(",", Cmonths.Select(n => n.ToString()).ToArray());

                if (cmbRowLabel.SelectedValue != "7" &&
                   cmbRowLabel.SelectedValue != "8" &&
                   cmbRowLabel.SelectedValue != "9"
                   )
                {
                    if (cmbCompareMonths == "")
                    {
                        ajxmngr.Alert("Please Select Filter Months");
                        return;
                    }
                    if (cmbCompareWithMontsWith == "")
                    {
                        ajxmngr.Alert("Please Select Compare with Months");
                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmb);
                        return;
                    }
                    if (months.Count != Cmonths.Count)
                    {
                        ajxmngr.Alert("No. of Filter Months and Compare with Months should be Same");
                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmb);
                        return;
                    }
                }

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().GetSaleDetails_Report(
                   Convert.ToInt32(cmbOU.SelectedValue),
                   Convert.ToInt32(cmbCriteria.SelectedValue),
                   cmbCompareYear.Text,
                   cmbCompareMonths,
                   cmbCompareWith.Text,
                   cmbCompareWithMontsWith,
                   Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                   Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? "0" : cmbCustomerArea.SelectedValue),
                   Convert.ToInt32(cmbState.SelectedValue == "" ? "0" : cmbState.SelectedValue),
                   Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                   objLogin_Information.LoginReferenceID,
                   objLogin_Information.LoginRoleTypeID,
                   objLogin_Information.LoginUserID,
                   objLogin_Information.NatureOfBusinessID, varSelectedOU.Substring(1),
                   objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                   Convert.ToInt32(cmbRowLabel.SelectedValue),
                   Convert.ToInt32(cmbColumnLabel.SelectedValue));
                // lblRecordCount.Visible = true;
                // lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;

                if (cmbRowLabel.SelectedValue != "7" &&
                    cmbRowLabel.SelectedValue != "8" &&
                    cmbRowLabel.SelectedValue != "9"
                    )
                {
                    for (int i = 1; i <= 12; i++)
                    {
                        grdSalesAnalysis.Columns[i].Visible = false;
                    }

                    for (int i = 0; i < cmbCompareMonthandtrnsfrto.Items.Count; i++)
                    {
                        grdSalesAnalysis.Columns[i + 1].Visible = true;
                    }


                    grdSalesAnalysis.Columns[0].HeaderText = cmbRowLabel.Text;

                    ViewState["Sales_Analysis_Report_Dataset"] = SQL_MyDataSet_Detail_Information;

                    grdSalesAnalysis.DataSource = SQL_MyDataSet_Detail_Information;
                    grdSalesAnalysis.DataBind();
                    grdSA_Others.Visible = false;
                    grdSalesAnalysis.Visible = true;
                }
                else
                {
                    ViewState["Sales_Analysis_Report_Dataset"] = SQL_MyDataSet_Detail_Information;

                    grdSA_Others.DataSource = SQL_MyDataSet_Detail_Information;
                    grdSA_Others.DataBind();
                    grdSalesAnalysis.Visible = false;
                    grdSA_Others.Visible = true;
                }

                if ((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Records Found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }

            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_StateWise, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_StateWise, Convert.ToInt32(cmbOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOU.SelectedValue), txtCustomerCode.Text.Trim(), Convert.ToInt32(cmbState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue), Convert.ToInt32(cmbCity.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCity.SelectedValue), Convert.ToInt32(cmbStation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStation.SelectedValue), 0);

            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
            }
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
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
                   // break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_StateWise:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }

                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void grdSalesDetails_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (e.Column.UniqueName == "Imp. Date" ||
                e.Column.UniqueName == "Entry Date" ||
                e.Column.UniqueName == "Delivery Date" ||
                e.Column.UniqueName == "Resolve Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }
        }

        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue);
            }
            else
            {
                cmbCustomerArea.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCustomerArea_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCustomerArea.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
            }
            else
            {
                cmbCity.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbStation.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 2);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCriteria_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnExpandAll_Click(object sender, EventArgs e)
        {
            if ((sender as Button).Text == "Expand All")
            {
                (sender as Button).Text = "Collapse All";
                grdSalesAnalysis.MasterTableView.GroupsDefaultExpanded = true;
                grdSalesAnalysis.MasterTableView.HierarchyDefaultExpanded = true;
                foreach (GridDataItem item in grdSalesAnalysis.MasterTableView.Items)
                {
                    item.Expanded = true;
                }

            }
            else if ((sender as Button).Text == "Collapse All")
            {
                (sender as Button).Text = "Expand All";
                grdSalesAnalysis.MasterTableView.GroupsDefaultExpanded = false;
                grdSalesAnalysis.MasterTableView.HierarchyDefaultExpanded = false;
                foreach (GridDataItem item in grdSalesAnalysis.MasterTableView.Items)
                {
                    item.Expanded = false;
                }

            }
            if (ViewState["Sales_Analysis_Report_Dataset"] != null)
                grdSalesAnalysis.Rebind();
        }

        protected void grdSalesAnalysis_PreRender(object sender, EventArgs e)
        {
            //cmbCompareWithMonth.SelectedValue
        }

        protected void grdSalesAnalysis_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalesAnalysis.DataSource = (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0];
            }
        }

        protected void grdSalesAnalysis_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (ViewState["Sales_Analysis_Report_Dataset"] != null && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                if (e.Item is GridHeaderItem)
                {
                    try
                    {
                        GridHeaderItem item = (GridHeaderItem)e.Item;
                        (item["Code"].FindControl("lblHeaderID1") as Label).Text = cmbRowLabel.SelectedItem.Text;
                        int i = 0;
                        for (int j = 1; j <= 12; j++)
                        {
                            if (grdSalesAnalysis.Columns[j].Visible == true)
                            {
                                (item[j.ToString()].FindControl("lblHeader_" + j.ToString()) as Label).Text = cmbCompareWith.SelectedItem.Text + " - " + cmbCompareYear.SelectedItem.Text;
                                (item[j.ToString()].FindControl("lblCY_" + j.ToString()) as Label).Text = cmbCompareMonthandtrnsfrto.Items[i].Text + " - " + cmbCompareYear.SelectedItem.Text;
                                (item[j.ToString()].FindControl("lblCW_" + j.ToString()) as Label).Text = cmbCompareWithMonthandtrnsfrto.Items[i].Text + " - " + cmbCompareWith.SelectedItem.Text;
                                i++;
                            }
                        }

                        (item["Sum"].FindControl("lblSum_CY") as Label).Text = cmbCompareWith.SelectedItem.Text;
                        (item["Sum"].FindControl("lblSum_CW") as Label).Text = cmbCompareYear.SelectedItem.Text;
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                }

                if (ViewState["Sales_Analysis_Report_Dataset"] != null && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    grdSalesAnalysis.Columns[0].HeaderText = cmbRowLabel.Text;
                    if (e.Item is GridEditableItem)
                    {
                        try
                        {
                            GridEditableItem item = (GridEditableItem)e.Item;

                            for (int i = 1; i < (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns.Count; i++)
                            {
                                for (int j = 1; j <= 12; j++)
                                {
                                    if ((item[j.ToString()].FindControl((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label) != null)
                                    {
                                        if ((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Amount"))
                                        {
                                            (item[j.ToString()].FindControl((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =
                                          Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2).ToString();
                                        }
                                        else
                                        {
                                            (item[j.ToString()].FindControl((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =
                                    Convert.ToInt32(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName])).ToString();

                                        }
                                        // variants
                                        if ((item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label) != null)
                                        {
                                            (item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =
                                          Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2).ToString();
                                        }

                                    }

                                    if (grdSalesAnalysis.Columns[j].Visible == true)
                                    {
                                        System.Web.UI.WebControls.Image img = (item[j.ToString()].FindControl("img_CW_Units_" + j.ToString()) as System.Web.UI.WebControls.Image);

                                        if ((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Var")
                                            && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Amount")
                                            && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains(j.ToString())
                                            && !(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Sum"))
                                        {
                                            if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) > 10)
                                            {
                                                img.ImageUrl = "~/Image/Profit_10.png";
                                            }
                                            else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) < -10)
                                            {
                                                img.ImageUrl = "~/Image/Loss_10.png";
                                            }
                                            else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) > 0 &&
                                                Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) < 10)
                                            {
                                                img.ImageUrl = "~/Image/Profit.png";
                                            }
                                            else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) < 0 &&
                                                Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) > -10)
                                            {
                                                img.ImageUrl = "~/Image/Loss.png";
                                            }
                                            else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) == 0)
                                            {
                                                img.ImageUrl = "";
                                            }
                                        }
                                    }


                                    if ((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Var")
                                       && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Amount")
                                       && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.Contains("Sum"))
                                    {
                                        System.Web.UI.WebControls.Image img1 = (item["Sum"].FindControl("img_CW_Units_111") as System.Web.UI.WebControls.Image);
                                        if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) > 10)
                                        {
                                            img1.ImageUrl = "~/Image/Profit_10.png";
                                        }
                                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) < -10)
                                        {
                                            img1.ImageUrl = "~/Image/Loss_10.png";
                                        }
                                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) > 0 &&
                                            Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) < 10)
                                        {
                                            img1.ImageUrl = "~/Image/Profit.png";
                                        }
                                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) < 0 &&
                                            Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) > -10)
                                        {
                                            img1.ImageUrl = "~/Image/Loss.png";
                                        }
                                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex][(ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName]), 2) == 0)
                                        {
                                            img1.ImageUrl = "";
                                        }
                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                    }
                    if (e.Item is GridFooterItem)
                    {
                        try
                        {
                            GridFooterItem item = (GridFooterItem)e.Item;
                            for (int i = 1; i < (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns.Count; i++)
                            {
                                for (int j = 1; j <= 12; j++)
                                {

                                    if ((item[j.ToString()].FindControl((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label) != null)
                                    {
                                        string varCloumnName = (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName.ToString();
                                        if (varCloumnName.Contains("Amount"))
                                        {
                                            (item[j.ToString()].FindControl((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =
                                            Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(" + varCloumnName + ")", "")), 2).ToString();
                                        }
                                        else
                                        {
                                            (item[j.ToString()].FindControl((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =
                                             Convert.ToInt32(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(" + varCloumnName + ")", ""))).ToString();
                                        }

                                        decimal varSum_CY_U = 0, varSum_CW_U = 0, varSum_CY_A = 0, varSum_CW_A = 0;

                                        varSum_CW_U = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(" + varCloumnName + ")", "")), 2);
                                        varSum_CY_U = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(" + varCloumnName + ")", "")), 2);
                                        varSum_CW_A = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(" + varCloumnName + ")", "")), 2);
                                        varSum_CY_A = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(" + varCloumnName + ")", "")), 2);

                                        //// variants
                                        //if ((item[j.ToString()].FindControl("var_" + varCloumnName + "") as Label) != null)
                                        //{
                                        //    if (varSum_CW_U != 0 && varSum_CY_U != 0)
                                        //    {
                                        //        (item[j.ToString()].FindControl("var_" + varCloumnName + "") as Label).Text =
                                        //        (((varSum_CY_U - varSum_CW_U) / varSum_CW_U) * 100).ToString();
                                        //    }
                                        //}
                                        //if ((item[j.ToString()].FindControl("var_" + varCloumnName + "") as Label) != null)
                                        //{
                                        //    if (varSum_CW_A != 0 && varSum_CY_A != 0)
                                        //    {
                                        //        (item[j.ToString()].FindControl("var_" + varCloumnName + "") as Label).Text =
                                        //        (((varSum_CY_A - varSum_CW_A) / varSum_CW_A) * 100).ToString();
                                        //    }
                                        //}
                                        // variants
                                        if ((item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label) != null)
                                        {
                                            if ((item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).ID.Contains("Units"))
                                            {
                                                if (varSum_CW_U != 0 && varSum_CY_U != 0)
                                                {
                                                    (item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =

                                                    (((varSum_CY_U - varSum_CW_U) / varSum_CW_U) * 100).ToString();
                                                }
                                                else
                                                {
                                                    (item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text = "0";
                                                }
                                            }
                                            else
                                            {
                                                if (varSum_CW_A != 0 && varSum_CY_A != 0)
                                                {
                                                    (item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text =

                                                    (((varSum_CY_A - varSum_CW_A) / varSum_CW_U) * 100).ToString();
                                                }
                                                else
                                                {
                                                    (item[j.ToString()].FindControl("var_" + (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Columns[i].ColumnName) as Label).Text = "0";
                                                }

                                            }
                                            // Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(var_" + varCloumnName + ")", "")), 2).ToString();

                                        }
                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }

                    }
                }
            }
        }


        protected void grdSA_Others_PreRender(object sender, EventArgs e)
        {
            //cmbCompareWithMonth.SelectedValue
        }

        protected void grdSA_Others_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSA_Others.DataSource = (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0];
            }
        }

        protected void grdSA_Others_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (ViewState["Sales_Analysis_Report_Dataset"] != null && (ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                if (e.Item is GridHeaderItem)
                {
                    try
                    {
                        GridHeaderItem item = (GridHeaderItem)e.Item;
                        (item["Code"].FindControl("lblHeaderID1") as Label).Text = cmbRowLabel.SelectedItem.Text;
                        int i = 0;
                        for (int j = 1; j <= 1; j++)
                        {
                            if (grdSalesAnalysis.Columns[j].Visible == true)
                            {
                                (item[j.ToString()].FindControl("lblHeader_" + j.ToString()) as Label).Text = cmbOU.SelectedItem.Text;
                                (item[j.ToString()].FindControl("lblCY_" + j.ToString()) as Label).Text = cmbCompareYear.SelectedItem.Text;
                                (item[j.ToString()].FindControl("lblCW_" + j.ToString()) as Label).Text = cmbCompareWith.SelectedItem.Text;
                                i++;
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                }

                if (e.Item is GridEditableItem)
                {
                    try
                    {
                        GridEditableItem item = (GridEditableItem)e.Item;
                        System.Web.UI.WebControls.Image img = (item["1"].FindControl("img_CW_Units_1") as System.Web.UI.WebControls.Image);

                        if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) > 10)
                        {
                            img.ImageUrl = "~/Image/Profit_10.png";
                        }
                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) < -10)
                        {
                            img.ImageUrl = "~/Image/Loss_10.png";
                        }
                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) > 0 &&
                            Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) < 10)
                        {
                            img.ImageUrl = "~/Image/Profit.png";
                        }
                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) < 0 &&
                            Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) > -10)
                        {
                            img.ImageUrl = "~/Image/Loss.png";
                        }
                        else if (Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Rows[item.ItemIndex]["Var_Amount_1"]), 2) == 0)
                        {
                            img.ImageUrl = "";
                        }

                    }
                    catch 
                    {
                    }
                }

                if (e.Item is GridFooterItem)
                {
                    try
                    {
                        GridFooterItem item = (GridFooterItem)e.Item;
                        (item["1"].FindControl("CW_Units_1") as Label).Text = Convert.ToInt32((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CW_Units_1)", "")).ToString();
                        (item["1"].FindControl("CW_Amount_1") as Label).Text = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CW_Amount_1)", "")), 2).ToString();
                        (item["1"].FindControl("CY_Units_1") as Label).Text = Convert.ToInt32((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CY_Units_1)", "")).ToString();
                        (item["1"].FindControl("CY_Amount_1") as Label).Text = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CY_Amount_1)", "")), 2).ToString();

                        decimal varSum_CY_U = 0, varSum_CW_U = 0, varSum_CY_A = 0, varSum_CW_A = 0;

                        varSum_CW_U = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CW_Units_1)", "")), 2);
                        varSum_CY_U = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CY_Units_1)", "")), 2);
                        varSum_CW_A = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CW_Amount_1)", "")), 2);
                        varSum_CY_A = Math.Round(Convert.ToDecimal((ViewState["Sales_Analysis_Report_Dataset"] as DataSet).Tables[0].Compute("Sum(CY_Amount_1)", "")), 2);


                        if (varSum_CW_U != 0 && varSum_CY_U != 0)
                        {
                            (item["1"].FindControl("Var_CY_Units_1") as Label).Text =  Math.Round((((varSum_CY_U - varSum_CW_U) / varSum_CW_U) * 100),2).ToString();
                        }
                        else
                        {
                            (item["1"].FindControl("Var_CY_Units_1") as Label).Text = "0";
                        }
                        if (varSum_CW_A != 0 && varSum_CY_A != 0)
                        {
                            (item["1"].FindControl("Var_CY_Amount_1") as Label).Text =  Math.Round((((varSum_CY_A - varSum_CW_A) / varSum_CW_U) * 100),2).ToString();
                        }
                        else
                        {
                            (item["1"].FindControl("Var_CY_Amount_1") as Label).Text = "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }

                }
            }
        }

        protected void grdSalesAnalysis_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalesAnalysis);

                }

            }
            //End
        }

        protected void grdSA_Others_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSA_Others);

                }

            }
            //End
        }
    }
}
