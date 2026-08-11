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

namespace DentaSoft.Admin
{

    public partial class pg_TProductCorrection : System.Web.UI.Page
    {
        #region Varible_Declaration

        const byte pconstDataSet_Table_ProductCorrection = 0;

        WS_DentaSoft.WS_Admin objWS_Admin;

        const string pconst_grdProductCorrection_Select = "Select";
        const string pconst_grdProductCorrection_JobEntryID = "JobEntryID";
        const string pconst_grdProductCorrection_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdProductCorrection_JobEntryNo = "JobEntryNo";
        const string pconst_grdProductCorrection_JobEntryDate = "JobEntryDate";
        const string pconst_grdProductCorrection_JobEntryReferenceEntryNo = "JobEntryReferenceEntryNo";
        const string pconst_grdProductCorrection_Patient = "Patient";
        const string pconst_grdProductCorrection_CustomerID = "ReferenceCustomerID";
        const string pconst_grdProductCorrection_CustomerCode = "ReferenceCustomerCode@";
        const string pconst_grdProductCorrection_Customer = "ReferenceCustomer";
        const string pconst_grdProductCorrection_ProductID = "ProductID";
        const string pconst_grdProductCorrection_ProductCode = "ProductCode";
        const string pconst_grdProductCorrection_Product = "Product";
        const string pconst_grdProductCorrection_Tooth = "Tooth";
        const string pconst_grdProductCorrection_Unit = "Unit";
        const string pconst_grdProductCorrection_UnitRate = "UnitRate";
        const string pconst_grdProductCorrection_NewProductID = "NewProductID";
        const string pconst_grdProductCorrection_NewProductCode = "NewProductCode";
        const string pconst_grdProductCorrection_NewProduct = "NewProduct";
        const string pconst_grdProductCorrection_ProductGroupID = "ProductGroupID";
        const string pconst_grdProductCorrection_ProductCategoryID = "ProductCategoryID";

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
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
                //hdfCustomerOfficeID.Value = "";
                //txtCustomerOfficeCode.Text = "";
                //txtCustomerOffice.Text = "";

                //hdfCustomerID.Value = "";
                //txtCustomerCode.Text = "";
                //txtCustomerDescription.Text = "";


                //txtDoctorCode.Text = "";

                //txtFromImpressionNo.Text = "";
                //txtToImpressionNo.Text = "";

                //dtpStartingDate.SelectedDate = null;
                //dtpEndingDate.SelectedDate = null;


                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    //hdfOrganizationUnit.Value = "";
                    //txtOrganizationUnitCode.Text = "";
                    //txtOrganizationUnit.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdProductCorrection.DataSource = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0];
                grdProductCorrection.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                DataSet My_DataSet_ProductCorrection = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet);
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductCorrection], pconst_grdProductCorrection_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductCorrection);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (My_DataSet_ProductCorrection.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < My_DataSet_ProductCorrection.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(My_DataSet_ProductCorrection.Tables[0].Rows[i][pconst_grdProductCorrection_Select]) == true && Convert.ToInt32(My_DataSet_ProductCorrection.Tables[0].Rows[i][pconst_grdProductCorrection_NewProductID]) == 0)
                        {
                            ajxmngr.Alert((Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString() + (i+1).ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductCorrection);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToBoolean(My_DataSet_ProductCorrection.Tables[0].Rows[i][pconst_grdProductCorrection_Select]) == true &&
                            Convert.ToInt32(My_DataSet_ProductCorrection.Tables[0].Rows[i][pconst_grdProductCorrection_ProductID]) == Convert.ToInt32(My_DataSet_ProductCorrection.Tables[0].Rows[i][pconst_grdProductCorrection_NewProductID]))
                        {
                            ajxmngr.Alert((Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductCorrection);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOffice.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctorCode, txtDoctorCode.ID, imgbtnDoctorCode.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_ProductCorrection, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(true);
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["Admin_TProductCorrection_Detail_DataSet"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        try
                        {
                            objWS_Admin = new WS_DentaSoft.WS_Admin();
                            varError_Number = objWS_Admin.Admin_ProductCorrection_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_ProductCorrection, objLogin_Information.LoginUserID, (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet));
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                        }
                        finally
                        {
                            objWS_Admin = null;
                        }
                    }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(false);
                //   BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProductCorrection, 0, pconst_grdProductCorrection_Select);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }



        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
        }

        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerOfficeID.Value = My_DataRow["ID"].ToString();
            txtCustomerOfficeCode.Text = My_DataRow["Code"].ToString();
            txtCustomerOffice.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
            }

        }


        protected void txtDoctorCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctorCode.Text.Trim(), true);

                hdfDoctorID.Value = My_DataRow["ID"].ToString();
                //txtDoctorCode.Text = My_DataRow["Code"].ToString();
                txtDoctorCode.Text = My_DataRow["Description"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
            }
            else
            {
                txtDoctorCode.Text = "";
                ajxmngr.Alert((Session["Admin_ProductCorrection_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void imgbtnDoctorCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorCode_TextChanged(sender, e);
        }





        protected void imgbtnCustomerOffice_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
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
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnit);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnit.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctorCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctorID);
                                            varControlArrayList.Add(txtDoctorCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctorID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                        }
                                    }
                                    break;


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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProductCorrection.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductCorrection_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProductCorrection_NewProductCode)
                                            {

                                                varControlArrayList.Add(grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_NewProductID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_NewProduct].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductCorrection_ProductCode].Controls[0] as TextBox));
                                            }
                                            Session["grdProductCorrection_Row"] = null;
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




        protected void imgbtnOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }


        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProductCorrection);
                    Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_TProductCorrection_Detail_DataSet_Original"] = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    //*** Screen wise changes for parameter                    
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_ProductCorrection_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_ProductCorrection, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID,
                    objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                    Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                    txtFromImpressionNo.Text,
                    txtToImpressionNo.Text, "");
                    Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_TProductCorrection_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdProductCorrection.VirtualItemCount = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductCorrection].Rows.Count;

                    if ((Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdProductCorrection.DataSource = (DataSet)Session["Admin_TProductCorrection_Detail_DataSet"];
                    grdProductCorrection.VirtualItemCount = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdProductCorrection.Rebind();
                    ViewState["ProductCorrection_Edit_Row"] = true;
                    
                }
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        protected void grdProductCorrection_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductCorrection.DataSource = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductCorrection];
            }
        }

        protected void grdProductCorrection_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["ProductCorrection_Edit_Row"] == true)
            {
                for (int i = 0; i < grdProductCorrection.Items.Count; i++)
                {
                    grdProductCorrection.Items[i].Edit = true;
                }
                grdProductCorrection.Rebind();
                ViewState["ProductCorrection_Edit_Row"] = false;
            }
        }

        protected void grdProductCorrection_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProductCorrection, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductCorrection, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ////(item[pconst_grdProductCorrection_AlloyWeight].Controls[0] as RadNumericTextBox).Text = "";
                //(item[pconst_grdProductCorrection_TotalPrice].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdProductCorrection_Unit].Controls[0] as RadNumericTextBox).Enabled = false;

                (item[pconst_grdProductCorrection_NewProduct].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdProductCorrection_NewProduct].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdProductCorrection_Unit].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                //if ((Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count != 0)
                //{
                //    if ((Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count > e.Item.ItemIndex)
                //    {
                //        if (Convert.ToBoolean((Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[e.Item.ItemIndex]["FixedRate"]) == true)
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdProductCorrection_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //        }
                //        else
                //        {
                //            ((e.Item as GridEditableItem)[pconst_grdProductCorrection_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //        }
                //    }
                //    else
                //    {
                //        ((e.Item as GridEditableItem)[pconst_grdProductCorrection_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //    }
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdProductCorrection_UnitRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //}

                //if (Convert.ToDecimal((Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductCorrection].Rows[(grdProductCorrection.PageSize * grdProductCorrection.CurrentPageIndex) + item.ItemIndex]["AlloyRate"]) == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdProductCorrection_AlloyWeight].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdProductCorrection_AlloyWeight].Controls[0] as RadNumericTextBox).ReadOnly = false;
                //}
            }


        }

        protected void grdProductCorrection_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProductCorrection_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProductCorrection_NewProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProductCorrection.ID);

            }
        }
        protected void grdProductCorrection_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdProductCorrection.Rebind();
            ViewState["ProductCorrection_Edit_Row"] = true;
        }


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet);
                for (int i = 0; i < grdProductCorrection.Items.Count; i++)
                {
                   // if ((grdProductCorrection.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked)
                  // {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductCorrection].Rows[(grdProductCorrection.PageSize * grdProductCorrection.CurrentPageIndex) + i][pconst_grdProductCorrection_Select] = (grdProductCorrection.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ProductCorrection].Rows[(grdProductCorrection.PageSize * grdProductCorrection.CurrentPageIndex) + i][pconst_grdProductCorrection_NewProductID] = (grdProductCorrection.Items[i][pconst_grdProductCorrection_NewProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdProductCorrection.Items[i][pconst_grdProductCorrection_NewProductID].Controls[0] as RadNumericTextBox).Text;
                   // }
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdProductCorrection_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }

        protected void grdProductCorrection_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["Admin_TProductCorrection_Detail_DataSet"] != null)
                {
                    foreach (DataRow row in (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdProductCorrection_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdProductCorrection.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (Session["Admin_TProductCorrection_Detail_DataSet"] != null)
                {
                    foreach (DataRow row in (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdProductCorrection_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdProductCorrection.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }


        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductCorrection_Row"];
                    txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProductCorrection_NewProductCode.ToString()), out My_DataRow,
             BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, 
             objLogin_Information.OrganizationLanguageID,
             objLogin_Information.LoginLanguageID, 0,"", (sender as TextBox).Text,
             Convert.ToInt32((grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_ProductGroupID].Controls[0] as RadNumericTextBox).Text),
             Convert.ToInt32((grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_ProductCategoryID].Controls[0] as RadNumericTextBox).Text), false, 0, true);

            ViewState["SearchComponentButtonClicked"] = false;
          
            (grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_NewProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdProductCorrection.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdProductCorrection_NewProduct].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductCorrection_NewProductCode].Controls[0] as TextBox));
        }
    }
}
