using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_RedoJobsRegister_Portal : System.Web.UI.Page
    {

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RPT_PP_RedoJobEntryRegister_Portal"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RPT_PP_RedoJobEntryRegister_Portal"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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
                hdfRedoReason.Value = "";
                txtRedoReasonCode.Text = "";
                txtRedoReasonDescription.Text = "";

                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                {
                    SetLoginProprties();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                grdJobEntryDetail.DataSource = null;
                grdJobEntryDetail.DataBind();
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
                //    ajxmngr.Alert((ViewState["RPT_PP_RedoJobEntryRegister_Portal"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtRedoReasonCode, txtRedoReasonCode.ID, imgbtnRedoReasonCode.ID, "", 0, "");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_RedoJobsRegister, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RPT_PP_RedoJobEntryRegister_Portal"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Duration_Information(true);

                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                    {
                        SetLoginProprties();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                    }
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
                lblScreenInformation.Text = "REDO JOB REGISTER FOR " + objLogin_Information.LoginCustomer.ToUpper().ToUpper();
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
            {
                hdfCustomerOfficeID.Value = objLogin_Information.LoginBranchID.ToString();
                txtCustomerOfficeCode.Text = objLogin_Information.LoginBranchCode;
                txtCustomerOffice.Text = objLogin_Information.LoginBranch;
                pnlCustomerInvoiceRegister_Office.Visible = false;
                lblScreenInformation.Text = "RED JOB REGISTER FOR " + objLogin_Information.LoginCustomer.ToUpper().ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION ";
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
            {
                hdfCustomerOfficeID.Value = objLogin_Information.LoginBranchID.ToString();
                txtCustomerOfficeCode.Text = objLogin_Information.LoginBranchCode;
                txtCustomerOffice.Text = objLogin_Information.LoginBranch;

                hdfDoctor.Value = objLogin_Information.LoginDoctorID.ToString();
                txtDoctor.Text = objLogin_Information.LoginDoctor;
                pnlCustomerInvoiceRegister_Office.Visible = false;
                pnlCustomerInvoiceRegister_Doctor.Visible = false;
                lblScreenInformation.Text = "REDO JOB REGISTER FOR " + objLogin_Information.LoginCustomer.ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION  (" + objLogin_Information.LoginDoctor + ")";

            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdJobEntryDetail.AutoGenerateColumns = true;
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.Show_RPT_PP_RedoJobRegister_Portal(Session, this.Page, 3036,
                 objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginCustomerID,
                 Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? "0" : hdfCustomerOfficeID.Value),
                 Convert.ToInt32(hdfDoctor.Value == "" ? "0" : hdfDoctor.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate),
                 Convert.ToDateTime(dtpEndingDate.SelectedDate), 0, Convert.ToInt32(hdfRedoReason.Value == "" ? "0" : hdfRedoReason.Value));
                grdJobEntryDetail.DataSource = ds.Tables[0];
                grdJobEntryDetail.DataBind();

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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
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
        protected void imgbtnRedoReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRedoReasonCode_TextChanged(sender, e);
        }
        protected void txtRedoReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtRedoReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRedoReasonCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtRedoReasonCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.Redo));
            hdfRedoReason.Value = My_DataRow["ID"].ToString();
            txtRedoReasonCode.Text = My_DataRow["Code"].ToString();
            txtRedoReasonDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRedoReasonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRedoReason);
                                            varControlArrayList.Add(txtRedoReasonCode);
                                            varControlArrayList.Add(txtRedoReasonDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfRedoReason.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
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

    }
}
