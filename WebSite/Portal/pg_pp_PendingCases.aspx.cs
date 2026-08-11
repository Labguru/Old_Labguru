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
using System.Drawing;


namespace DentaSoft.Reports
{
    public partial class pg_pp_PendingCases : System.Web.UI.Page
    {
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RPT_PP_JobEntryRegister_Portal"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RPT_PP_JobEntryRegister_Portal"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";
                hdfCustomerOfficeID.Value = "";
                hdfDoctor.Value = "";
                txtDoctor.Text = "";

                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                {
                    SetLoginProprties();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                grdQueryDetail.DataSource = null;
                grdQueryDetail.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if ((cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //{
                //    ajxmngr.Alert((ViewState["RPT_PP_JobEntryRegister_Portal"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderBy);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
                     Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOfficeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctor, txtDoctor.ID, imgbtndoctor.ID, "", 0, "");
        }
        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            DateTime varStartDate, varEndDate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, (byte)BL_Common.Common.Enum_Auto_Common_Duration.Last_Week, out varStartDate, out varEndDate);
            dtpStartingDate.SelectedDate = varStartDate;
            dtpEndingDate.SelectedDate = varEndDate;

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_CasesCommunicationDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RPT_PP_JobEntryRegister_Portal"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Duration_Information(true);
                    ViewState["On_PreRender"] = true;
                    ViewState["On_PreRender_grdAttemptInfo"] = true;
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                    {
                        SetLoginProprties();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                    }
                    GetDetails();                    
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private void SetLoginProprties()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Set_Duration_Information(false);

            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login)
            {
                lblScreenInformation.Text = "CASES COMMUNICATION FOR " + objLogin_Information.LoginCustomer.ToUpper().ToUpper();
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
            {
                hdfCustomerOfficeID.Value = objLogin_Information.LoginBranchID.ToString();
                txtCustomerOfficeCode.Text = objLogin_Information.LoginBranchCode;
                txtCustomerOffice.Text = objLogin_Information.LoginBranch;
                pnlCustomerInvoiceRegister_Office.Visible = false;
                lblScreenInformation.Text = "CASES COMMUNICATION FOR " + objLogin_Information.LoginCustomer.ToUpper().ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION ";
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
            {
                hdfCustomerOfficeID.Value = objLogin_Information.LoginBranchID.ToString();
                txtCustomerOfficeCode.Text = objLogin_Information.LoginBranchCode;
                txtCustomerOffice.Text = objLogin_Information.LoginBranch;

                hdfDoctor.Value = objLogin_Information.LoginDoctorID.ToString();
                txtDoctor.Text = objLogin_Information.LoginDoctor;
                pnlCustomerInvoiceRegister_Office.Visible = false;
                //pnlCustomerInvoiceRegister_Doctor.Visible = false;
                lblScreenInformation.Text = "CASES COMMUNICATION FOR " + objLogin_Information.LoginCustomer.ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION  (" + objLogin_Information.LoginDoctor + ")";

            }
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            GetDetails();
        }
        private void GetDetails()
        {
            try
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.Show_CasesCommunication_Portal(Session, this.Page, 3036,
                objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginCustomerID,
                Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? "0" : hdfCustomerOfficeID.Value),
                Convert.ToInt32(hdfDoctor.Value == "" ? "0" : hdfDoctor.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), 0);
                grdQueryDetail.DataSource = ds;
                ViewState["PendingCases_DataSet"] = ds;
                grdQueryDetail.DataBind();
                ViewState["On_PreRender"] = true;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
        }

        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                    objLogin_Information.LoginCustomerID, 0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow,
             objLogin_Information.LoginCustomerID, objLogin_Information.LoginUserID, 0, txtCustomerOfficeCode.Text.Trim());
            }

            ViewState["ImageButtonClicked"] = false;
            hdfCustomerOfficeID.Value = My_DataRow["ID"].ToString();
            txtCustomerOfficeCode.Text = My_DataRow["Code"].ToString();
            txtCustomerOffice.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
            }
        }

        protected void txtDoctor_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (!string.IsNullOrEmpty(txtCustomerOfficeCode.Text.Trim()))
            {

                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctor.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctor.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0,
                        objLogin_Information.LoginCustomerID, Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctor.Text.Trim(), true);
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor, txtDoctor.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctor.ID, out My_DataRow,
                    objLogin_Information.LoginCustomerID,
                    objLogin_Information.LoginUserID,
                    Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                    txtDoctor.Text.Trim());
                }
                ViewState["ImageButtonClicked"] = false;
                hdfDoctor.Value = My_DataRow["ID"].ToString();
                txtDoctor.Text = My_DataRow["Description"].ToString();
                if (hdfDoctor.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            else
            {
                ajxmngr.Alert("Please Provide Office");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
        }

        protected void imgbtnCustomerOfficeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }
        protected void imgbtndoctor_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctor_TextChanged(sender, e);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerOfficeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerOfficeID);
                                            varControlArrayList.Add(txtCustomerOfficeCode);
                                            varControlArrayList.Add(txtCustomerOffice);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerOfficeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctor.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctor);
                                            varControlArrayList.Add(txtDoctor);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctor.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctor.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctor);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtDoctor);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDoctor.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                    }
                    break;
            }
        }
        protected void imgbtnQuery_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnQuery.NamingContainer;

            ViewState["TicketRegisterID"] = (item["TicketRegisterID"].Controls[0] as TextBox).Text;
            ViewState["ReferenceID"] = (item["ReferenceID"].Controls[0] as TextBox).Text;
            ViewState["TicketNo"] = (item["TicketNo"].Controls[0] as TextBox).Text;
            Search_Detail_Information_Attempts(false, Convert.ToInt32(ViewState["TicketRegisterID"]), Convert.ToInt32(ViewState["ReferenceID"]),
            Convert.ToString(ViewState["TicketNo"]));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReply);
            tltpQuery.Show();
        }

        protected void grdQueryDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["On_PreRender"]) == true)
            {
                for (int i = 0; i < grdQueryDetail.Items.Count; i++)
                {
                    grdQueryDetail.Items[i].Edit = true;

                }
                ViewState["On_PreRender"] = false;
                grdQueryDetail.Rebind();
            }

        }
        protected void grdQueryDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQueryDetail.DataSource = (ViewState["PendingCases_DataSet"] as DataSet);
            }
        }
        protected void grdAttemptInfo_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["On_PreRender_grdAttemptInfo"]) == true)
            {
                for (int i = 0; i < grdAttemptInfo.Items.Count; i++)
                {
                    grdAttemptInfo.Items[i].Edit = true;

                }
                ViewState["On_PreRender_grdAttemptInfo"] = false;
                grdAttemptInfo.Rebind();
            }

        }
        protected void grdAttemptInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridDataItem && e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridDataItem item = (GridDataItem)e.Item;
                GridEditableItem item1 = (GridEditableItem)e.Item;
                if ((item1["Attempt"].Controls[0] as TextBox).Text == "Reply")
                {
                    item.Cells[4].HorizontalAlign = HorizontalAlign.Right;
                    //item.Cells[0].BackColor = System.Drawing.Color.Gray;
                    //item.Cells[1].BackColor = System.Drawing.Color.Gray;
                    //item.Cells[2].BackColor = System.Drawing.Color.Gray;
                    //item.Cells[3].BackColor = System.Drawing.Color.Gray;
                    //item.Cells[4].BackColor = System.Drawing.Color.Gray;
                    //item.Cells[5].BackColor = System.Drawing.Color.Gray;
                    //item.Cells[6].BackColor = System.Drawing.Color.Gray;

                    item.Cells[0].CssClass = "RightAlign";
                    item.Cells[1].CssClass = "RightAlign";
                    item.Cells[2].CssClass = "RightAlign";
                    item.Cells[3].CssClass = "RightAlign";
                    item.Cells[4].CssClass = "RightAlign";
                    item.Cells[5].CssClass = "RightAlign";
                    item.Cells[6].CssClass = "RightAlign";
                }
                else
                {
                    item.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                    //item.Cells[0].BackColor = System.Drawing.Color.Olive;
                    //item.Cells[1].BackColor = System.Drawing.Color.Olive;
                    //item.Cells[2].BackColor = System.Drawing.Color.Olive;
                    //item.Cells[3].BackColor = System.Drawing.Color.Olive;
                    //item.Cells[4].BackColor = System.Drawing.Color.Khaki;
                    //item.Cells[5].BackColor = System.Drawing.Color.Red;
                    //item.Cells[6].BackColor = System.Drawing.Color.Olive;
                    item.Cells[0].CssClass = "LeftAlign";
                    item.Cells[1].CssClass = "LeftAlign";
                    item.Cells[2].CssClass = "LeftAlign";
                    item.Cells[3].CssClass = "LeftAlign";
                    item.Cells[4].CssClass = "LeftAlign";
                    item.Cells[5].CssClass = "LeftAlign";
                    item.Cells[6].CssClass = "LeftAlign";
                }
            }
            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;   
            //}

        }
        protected void grdAttemptInfo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttemptInfo.DataSource = (ViewState["Attempts"] as DataSet);
            }
        }

        #region Search_Detail_Information //Grid New Code

        private void Search_Detail_Information_Attempts(bool varFromPageLoad, int varTicketRegisterID, int varReferenceID, string varTicketNo)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Attempt_Information_Portal((short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                               varTicketRegisterID, varReferenceID, 0, varTicketNo);
                ViewState["On_PreRender_grdAttemptInfo"] = true;
                grdAttemptInfo.DataSource = SQL_MyDataSet_Detail_Information;
                ViewState["Attempts"] = SQL_MyDataSet_Detail_Information;
                grdAttemptInfo.DataBind();
                rptQuery.DataSource = SQL_MyDataSet_Detail_Information;
                rptQuery.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error" + ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
                objWS_TicketManagement = null;
            }

        }

        #endregion

        protected void btnSave_click(object sender, EventArgs e)
        {
            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_TicketManagement.Save_TicketRegister_Attempt_Information_Portal(
                                           (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                          Convert.ToInt32(ViewState["TicketRegisterID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                                          objLogin_Information.LoginUserID, Convert.ToString(ViewState["TicketNo"]),
                                          2, txtReply.Text.Trim());


                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    txtReply.Text = "";
                    GetDetails();
                    ajxmngr.Alert("Your reply has been sent successfully");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_TicketManagement = null;
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Detail_Information(
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, Convert.ToInt32(ViewState["TicketRegisterID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, ViewState["TicketNo"].ToString());
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    #region Convert to Byte Image Vikash
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                    if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                        {
                            string path = Convert.ToString(drow["ImageFile"]);
                            byte[] byteImage = new BL_Common.AzureStorage().GetBytesFromFilePath(path);
                            drow["FileContent"] = byteImage;

                        }
                        ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                    #endregion
                    lblCount.Text = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows.Count + " Record(s) Found";
                    grdAttachments.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet);
                    grdAttachments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }
        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        protected void imgbtnPhotos_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnQuery.NamingContainer;

            ViewState["TicketRegisterID"] = (item["TicketRegisterID"].Controls[0] as TextBox).Text;
            ViewState["ReferenceID"] = (item["ReferenceID"].Controls[0] as TextBox).Text;
            ViewState["TicketNo"] = (item["TicketNo"].Controls[0] as TextBox).Text;
            Set_Grid_Value_From_DataSet(false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
            tltpImages.Show();
        }
        protected void imgbtnDownload_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            var item = (RepeaterItem)imgbtnQuery.NamingContainer;
            Label lblFileType = (Label)grdAttachments.Items[item.ItemIndex].FindControl("lblFileType");
            Label lblPhysicalFilePath = (Label)grdAttachments.Items[item.ItemIndex].FindControl("lblPhysicalFilePath");

            Session["ImageContent"] = null;
            Session["ImageContent"] = lblPhysicalFilePath.Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
        }

        protected void grdAttemptInfo_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (e.CommandName == "RowClick")
            {
                e.Item.Cells[2].Height = 500;
            }

        }

    }

}
