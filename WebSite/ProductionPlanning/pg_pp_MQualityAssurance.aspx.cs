using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Configuration;
using Telerik.Web.UI;
using System.Net.Mail;
namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MQualityAssurance : System.Web.UI.Page
    {
        //*** Replace PP_MAlloy With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MQualityAssurance = 0;
        const byte pconstDataSet_Table_PP_MQualityAssuranceDetail = 0;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_CheckBox = "chk";
        const string pconst_Lable = "lbl";
        const string pconst_grdQualityAssurance_Select = "Select";
        const string pconst_grdQualityAssurance_QualityAssuranceID = "QualityAssuranceID";
        const string pconst_grdQualityAssurance_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdQualityAssurance_FeedBackDetailID = "FeedBackDetailID";
        const string pconst_grdQualityAssurance_Compulsory = "Compulsory";
        const string pconst_grdQualityAssurance_QuestionTypeID = "QuestionTypeID";
        const string pconst_grdQualityAssurance_Questions = "Questions";
        const string pconst_grdQualityAssurance_QuestionChoicesID = "QuestionChoicesID";
        const string pconst_grdQualityAssurance_QuestionChoices = "QuestionChoices";
        const string pconst_grdQualityAssurance_DescriptiveAnswer = "DescriptiveAnswer";
        const string pconst_grdQualityAssurance_DescriptiveAnswer1 = "DescriptiveAnswer1";
        const string pconst_grdQualityAssurance_Createdby = "Createdby";
        const string pconst_grdQualityAssurance_CreationDate = "CreationDate";
        const string pconst_grdQualityAssurance_ModifyBy = "ModifyBy";
        const string pconst_grdQualityAssurance_ModificationDate = "ModificationDate";

        const int pconst_grdQualityAssurance_ColIndex_Select = 0;
        const int pconst_grdQualityAssurance_ColIndex_JobEntryReferenceID = 1;
        const int pconst_grdQualityAssurance_ColIndex_QualityAssuranceID = 2;
        const int pconst_grdQualityAssurance_ColIndex_FeedBackDetailID = 3;
        const int pconst_grdQualityAssurance_ColIndex_QuestionTypeID = 4;
        const int pconst_grdQualityAssurance_ColIndex_Questions = 5;
        const int pconst_grdQualityAssurance_ColIndex_Compulsory = 6;
        const int pconst_grdQualityAssurance_ColIndex_DescriptiveAnswer = 7;
        const int pconst_grdQualityAssurance_ColIndex_DescriptiveAnswer1 = 8;
        const int pconst_grdQualityAssurance_ColIndex_Createdby = 9;
        const int pconst_grdQualityAssurance_ColIndex_CreationDate = 10;
        const int pconst_grdQualityAssurance_ColIndex_ModifyBy = 11;
        const int pconst_grdQualityAssurance_ColIndex_ModificationDate = 12;


        //const int pconst_grdQualityAssurance_ColIndex_Select = 0;
        //const int pconst_grdQualityAssurance_ColIndex_QualityAssuranceID = 1;
        //const int pconst_grdQualityAssurance_ColIndex_JobEntryReferenceID = 2;
        //const int pconst_grdQualityAssurance_ColIndex_FeedBackDetailID = 3;
        //const int pconst_grdQualityAssurance_ColIndex_Compulsory = 4;
        //const int pconst_grdQualityAssurance_ColIndex_QuestionTypeID = 5;
        //const int pconst_grdQualityAssurance_ColIndex_Questions = 6;
        //const int pconst_grdQualityAssurance_ColIndex_QuestionChoicesID = 7;
        //const int pconst_grdQualityAssurance_ColIndex_QuestionChoices = 8;
        //const int pconst_grdQualityAssurance_ColIndex_DescriptiveAnswer = 9;
        //const int pconst_grdQualityAssurance_ColIndex_DescriptiveAnswer1 = 10;
        //const int pconst_grdQualityAssurance_ColIndex_Createdby = 11;
        //const int pconst_grdQualityAssurance_ColIndex_CreationDate = 12;
        //const int pconst_grdQualityAssurance_ColIndex_ModifyBy = 13;
        //const int pconst_grdQualityAssurance_ColIndex_ModificationDate = 14;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvImpressionNo.ErrorMessage = (ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvCode.ErrorMessage = (ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDescription.ErrorMessage = (ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                throw ex;
            }
        }

        #endregion

        private void SetControl_EnableDisable(bool flag)
        {
            if (flag == true)
            {
                txtCustomercode.Enabled = false;
                txtProductcode.Enabled = false;
                txtImpressionno.Enabled = false;
            }
            else
            {
                txtCustomercode.Enabled = true;
                txtProductcode.Enabled = true;
                txtImpressionno.Enabled = true;
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //*** Screen wise changes
                SetControl_EnableDisable(false);
                hdfcustomerid.Value = "";
                txtCustomercode.Text = "";
                txtCustomer.Text = "";


                hdfProductID.Value = "";
                txtProductcode.Text = "";
                txtProductDescription.Text = "";

                //txtDoctorCode.Text = "";
                txtDoctorDescription.Text = "";

                ViewState["QualityAssuranceID"] = 0;


                hdfImpressionID.Value = "";
                hdfJobEntryReferenceID.Value = "";
                txtImpressionno.Text = "";

                //txtPatient.Text = "";
                txtPatientDescription.Text = "";
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    if (objLogin_Information.LoginApplicationID != (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal)
                    {
                        dtpFeedbackdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                        //dtpJobEntrydate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                }
                else
                {
                    dtpFeedbackdate.SelectedDate = null;
                    //dtpJobEntrydate.SelectedDate = null;
                }
                dtpJobEntrydate.SelectedDate = null;
                txtComments.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                if (objLogin_Information.LoginApplicationID == (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal)
                {
                    if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login || objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
                    {
                        txtCustomercode.Text = objLogin_Information.LoginCustomerCode;
                        txtCustomer.Text = objLogin_Information.LoginCustomer;
                        hdfcustomerid.Value = objLogin_Information.LoginCustomerID.ToString();
                        txtCustomercode.ReadOnly = true;
                        imgbtncustomer.Enabled = false;
                    }
                    if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
                    {
                        txtCustomercode.Text = objLogin_Information.LoginCustomerCode;
                        txtCustomer.Text = objLogin_Information.LoginCustomer;
                        hdfcustomerid.Value = objLogin_Information.LoginCustomerID.ToString();
                        txtCustomercode.ReadOnly = true;
                        imgbtncustomer.Enabled = false;
                        txtDoctorDescription.Text = objLogin_Information.LoginDoctor;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MQualityAssurance_DataSet"] = null;
                Session["PP_MQualityAssurance_DataAdapter"] = null;

                (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows.Clear();
                (Session["PP_MQualityAssurance_Detail_DataSet_Original"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows.Clear();

                grdQualityAssurance.DataSource = (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet);
                grdQualityAssurance.DataBind();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductcode, txtProductcode.ID, imgbtnProduct.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode, txtCustomercode.ID, imgbtncustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionno, txtImpressionno.ID, imgbtnImpressionno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, hlnkHelp);
        }

        #endregion

        #region Fill_Combo
        private void Fill_Combo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", true);
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                //pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ////*** Screen wise changes
                ViewState["QualityAssuranceID"] = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["QualityAssuranceID"].ToString();
                ViewState["JobEntryReferenceID"] = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryReferenceID"].ToString();
                hdfJobEntryReferenceID.Value = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryReferenceID"].ToString();

                if ((Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"].ToString() != "")
                {
                    if (Convert.ToDateTime((Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"]) == objLogin_Information.NullDate)
                    {
                        dtpFeedbackdate.SelectedDate = null;
                    }
                    else
                    {
                        dtpFeedbackdate.SelectedDate = Convert.ToDateTime((Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"]);
                    }
                }
                else if ((Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"] == DBNull.Value)
                {
                    dtpFeedbackdate.SelectedDate = null;
                }
                else
                {
                    dtpFeedbackdate.SelectedDate = Convert.ToDateTime((Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"]);
                }

                //hdfProductID.Value = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["ProductID"].ToString();
                //txtProductcode.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["ProductCode"].ToString();
                //txtProduct.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["Product"].ToString();
                //hdfJobDesign.Value = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobDesignID"].ToString();
                //txtDesignCode.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobDesignCode"].ToString();
                //txtDesign.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobDesign"].ToString();

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);

                //*** Screen wise changes

                lblCreatedBy.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_MQualityAssurance_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();



            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (varFromClearScreen == true)
                //{
                //    (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                //    Session["PP_MQualityAssurance_Detail_DataSet_Original"] = (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet).Copy();
                //}

                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdQualityAssurance);
                    Session["PP_MQualityAssurance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MQualityAssurance_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter 
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TQualityAssurance_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["QualityAssuranceID"]), Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value), Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfcustomerid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerid.Value));

                    Session["PP_MQualityAssurance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MQualityAssurance_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        SetControl_EnableDisable(true);
                    }
                    else
                    {
                        SetControl_EnableDisable(false);
                    }
                }
                ViewState["QualityAssurance_Flag"] = true;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdQualityAssurance.DataSource = (DataSet)Session["PP_MQualityAssurance_Detail_DataSet_Original"];
                    grdQualityAssurance.VirtualItemCount = (Session["PP_MQualityAssurance_Detail_DataSet_Original"] as DataSet).Tables[0].Rows.Count;

                    grdQualityAssurance.CurrentPageIndex = 0;
                    grdQualityAssurance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["PP_MQualityAssurance_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["QualityAssuranceID"] = Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryReferenceID"] = Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryID"] = Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryNo"] = txtImpressionno.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryDate"] = Convert.ToDateTime(dtpJobEntrydate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobEntrydate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["ProductID"] = Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["ProductCode"] = txtProductcode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["Product"] = txtProductDescription.Text;

                if (dtpFeedbackdate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["FeedbackDate"] = dtpFeedbackdate.SelectedDate;
                }

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["Patient"] = txtPatient.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["DoctorCode"] = txtDoctorCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["Doctor"] = txtDoctorDescription.Text;
                Sql_MyDataSet.AcceptChanges();
                Session["PP_MQualityAssurance_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet);
                for (int i = 0; i < grdQualityAssurance.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[i][pconst_grdQualityAssurance_Select] = (grdQualityAssurance.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[i][pconst_grdQualityAssurance_Questions] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_Questions].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_Select] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_Select].Controls[0] as CheckBox).Checked;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_Questions] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_Questions].Controls[0] as TextBox).Text;


                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[i][pconst_grdQualityAssurance_DescriptiveAnswer] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("DescriptiveAnswer") as RadTextBox).Text;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_DescriptiveAnswer] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("DescriptiveAnswer") as RadTextBox).Text;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[i][pconst_grdQualityAssurance_QuestionChoicesID] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue;
                    }

                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[i][pconst_grdQualityAssurance_Select] = (grdQualityAssurance.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    // SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[i][pconst_grdQualityAssurance_QuestionChoicesID] = (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue;                                       
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["PP_MQualityAssurance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet).Tables[0], pconst_grdQualityAssurance_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                grdQualityAssurance.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }


            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet);
            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            ViewState["QualityAssurance_Flag"] = true;
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_Compulsory]) == true &&
                      Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_Select]) == false &&
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_QuestionChoicesID]) == 0
                    )
                {
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Choices))
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdQualityAssurance, i, pconst_grdQualityAssurance_Select);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdQualityAssurance, i, pconst_grdQualityAssurance_Select);
                    }
                    ajxmngr.Alert((ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_Select]) == true &&
                    (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_DescriptiveAnswer].ToString() == "" &&
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_QuestionChoicesID]) == 0
                    )
                    )
                {
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdQualityAssurance_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Choices))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("QuestionChoicesID") as RadComboBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("DescriptiveAnswer") as RadTextBox));
                    }
                    ajxmngr.Alert((ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Search_Record()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_ProductionPlanning.PP_TQualityAssurance_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["QualityAssuranceID"]), Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value), Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfcustomerid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerid.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance), txtImpressionno.Text, txtProductcode.Text, out Sql_MyDataSet, out SQL_MyDataAdapter);


                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MQualityAssurance_DataSet"] = Sql_MyDataSet;
                    Session["PP_MQualityAssurance_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                }
                //$$$ If in search system not found record
                else
                {
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    ViewState["JobEntryReferenceID"] = 0;
                    ViewState["QualityAssuranceID"] = 0;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["QualityAssuranceID"] = 0;
                    ViewState["JobEntryReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["QualityAssurance_Flag"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();


                    Set_Grid_Value_From_DataSet(true);

                    if (objLogin_Information.LoginApplicationID == (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal)
                    {
                        txtCustomercode.Visible = false;
                        imgbtncustomer.Visible = false;
                        lblCustomer.Visible = false;
                        txtCustomer.Visible = false;
                        lblDoctorcode.Visible = false;
                        txtDoctorDescription.Visible = false;
                        txtPatientDescription.Visible = false;
                        lblPatient.Visible = false;
                        if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login || objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
                        {
                            txtCustomercode.Text = objLogin_Information.LoginCustomerCode;
                            txtCustomer.Text = objLogin_Information.LoginCustomer;
                            hdfcustomerid.Value = objLogin_Information.LoginCustomerID.ToString();
                            txtCustomercode.ReadOnly = true;
                            imgbtncustomer.Enabled = false;

                        }
                        if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
                        {
                            txtCustomercode.Text = objLogin_Information.LoginCustomerCode;
                            txtCustomer.Text = objLogin_Information.LoginCustomer;
                            hdfcustomerid.Value = objLogin_Information.LoginCustomerID.ToString();
                            txtCustomercode.ReadOnly = true;
                            imgbtncustomer.Enabled = false;
                            txtDoctorDescription.Text = objLogin_Information.LoginDoctor;
                        }

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                        dtpFeedbackdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

                    }


                    Set_Operation_Button();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SendEvaluationMailToAdmin
         (
             string FromEmailID, string Password, string ToEmailID, string bcc, string cc, string Subject,
             string Body
         )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            // System.Web.Mail.SmtpMail.SmtpServer is obsolete in 2.0
            // System.Net.Mail.SmtpClient is the alternate class for this in 2.0
            SmtpClient smtpClient = new SmtpClient();
            MailMessage message = new MailMessage();

            //try
            //{
            // Instantiate a new instance of MailMessage
            MailMessage mMailMessage = new MailMessage();
            // Set the sender address of the mail message
            mMailMessage.From = new MailAddress(FromEmailID);
            // Set the recepient address of the mail message
            mMailMessage.To.Add(new MailAddress(ToEmailID));

            // Check if the bcc value is null or an empty string
            string[] arrCCToList;
            string[] arrBCCToList;
            arrCCToList = cc.Split(',');
            arrBCCToList = bcc.Split(',');
            if (cc != "")
            {
                for (int i = 0; i < arrCCToList.Length; i++)
                {
                    mMailMessage.CC.Add(new MailAddress(arrCCToList[i].ToString()));
                }
            }
            if (bcc != "")
            {
                for (int i = 0; i < arrBCCToList.Length; i++)
                {
                    mMailMessage.Bcc.Add(arrBCCToList[i].ToString());
                    mMailMessage.Bcc.Add(new MailAddress(arrBCCToList[i].ToString()));
                }
            }
            mMailMessage.Subject = Subject;


            string varMSgBody = "";
            varMSgBody = "<table><tr><td>Hello,</td></tr>" +
                    "<tr><td><br/></td></tr>                 " +
                    "<tr><td>You have received Feedback From Customer: " + objLogin_Information.LoginCustomer + " for Case no.: " + txtImpressionno.Text.Trim() + " </td></tr>" +
                    "<tr><td><br/></td></tr>                 " +
                    "<tr><td> This is an automated email.  Please do not respond directly to this email. as we are unable to receive replies at this address.</td></tr>" +
                    "<tr><td><br/></td></tr>                 " +
                    "</table>";

            Body = varMSgBody;
            mMailMessage.Body = Body;
            mMailMessage.IsBodyHtml = true;
            mMailMessage.Priority = MailPriority.Normal;
            SmtpClient mSmtpClient = new SmtpClient();
            mSmtpClient.Credentials = new System.Net.NetworkCredential(FromEmailID, Password);
            if (System.Configuration.ConfigurationManager.AppSettings["Port"] != null)
            {
                mSmtpClient.Port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Port"]);
            }
            if (System.Configuration.ConfigurationManager.AppSettings["Host"] != null)
            {
                mSmtpClient.Host = System.Configuration.ConfigurationManager.AppSettings["Host"];
            }
            mSmtpClient.EnableSsl = true;

            mSmtpClient.Timeout = 0;
            mSmtpClient.Send(mMailMessage);
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_MQualityAssurance_Detail_DataSet"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        int varQualityAssuranceID;
                        int varError_Number = 0;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                                //*** Screen wise changes for parameters                        
                                varError_Number = objWS_ProductionPlanning.PP_TQualityAssurance_Update(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance), Convert.ToInt32((Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[pvarDataSet_RowCounter][pconst_grdQualityAssurance_QualityAssuranceID]), Convert.ToInt32((Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MQualityAssuranceDetail].Rows[pvarDataSet_RowCounter][pconst_grdQualityAssurance_JobEntryReferenceID]), Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value), Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), objLogin_Information.LoginUserID, Convert.ToDateTime(dtpFeedbackdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFeedbackdate.SelectedDate), (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet));

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Control_Value_From_DataSet();
                                        Set_Grid_Value_From_DataSet(false);
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                }
                                //$$$ If update into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                }
                            }
                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                //varError_Number = objWS_ProductionPlanning.PP_MAlloy_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, objLogin_Information.LoginLanguageID, txtCustomercode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varAlloyCode);
                                varError_Number = objWS_ProductionPlanning.PP_TQualityAssurance_Insert(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance), Convert.ToDateTime(dtpFeedbackdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFeedbackdate.SelectedDate), Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value), Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet), out varQualityAssuranceID);
                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    if (objLogin_Information.LoginApplicationID == (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal && objLogin_Information.LaxmiDentalEmailID != "" && objLogin_Information.EmailIDForQualityFeedBack != "")
                                    {
                                        SendEvaluationMailToAdmin(objLogin_Information.LaxmiDentalEmailID, objLogin_Information.Password, objLogin_Information.EmailIDForQualityFeedBack, "", "", "Quality Evaluation Done by " + objLogin_Information.LoginCustomerCode + "", objLogin_Information.FeedbackEmailContent + txtComments.Text.Trim());
                                    }

                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();// +" " + varQualityAssuranceID;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                }
                                //$$$ If insert into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                            ajxmngr.Alert(ex.Message);
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter                
                SearchResult = objWS_ProductionPlanning.PP_TQualityAssurance_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value), Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value), Convert.ToInt32(hdfcustomerid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerid.Value), 0, txtImpressionno.Text, txtProductcode.Text, out Sql_MyDataSet, out SQL_MyDataAdapter);
                //SearchResult = objWS_ProductionPlanning.

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MQualityAssurance_DataSet"] = Sql_MyDataSet;
                    Session["PP_MQualityAssurance_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MQualityAssurance_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MQualityAssurance_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_MQualityAssurance_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows.Count;

                    int varDeletedQualityAssuranceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["QualityAssuranceID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MQualityAssurance].Rows[pvarDataSet_RowCounter]["JobEntryReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter                    
                        varError_Number = objWS_ProductionPlanning.PP_TQualityAssurance_Delete(varDeletedQualityAssuranceID, varReferenceID);
                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MQualityAssurance_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                //Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());

                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercode.ID, out My_DataRow);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomercode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "", false, false, false, 0, 0); //customer_quicksearch
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode.Text, false, true, txtCustomercode.ID, out My_DataRow); //customer search
            hdfcustomerid.Value = My_DataRow["ID"].ToString();
            txtCustomercode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfcustomerid.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
        }

        protected void txtImpressionno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfcustomerid.Value != "")
            {
                DataRow My_DataRow;


                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient,
                    txtImpressionno.Text.Trim(),
                    false,
                    Convert.ToBoolean(ViewState["ImageButtonClicked"]),
                    txtImpressionno.ID, out My_DataRow,
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    0,
                    objLogin_Information.LoginUserID,
                    objLogin_Information.LoginReferenceID, 0,
                    txtImpressionno.Text.Trim(),
                    "",
                    Convert.ToInt32(hdfcustomerid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerid.Value),
                    0,
                   objLogin_Information.LoginBranchID,
                   objLogin_Information.LoginDoctorID,
                   true, true, false);
                    txtImpressionno.Text = My_DataRow["Code"].ToString();
                    hdfImpressionID.Value = My_DataRow["ID"].ToString();
                    hdfJobEntryReferenceID.Value = My_DataRow["ReferenceID"].ToString();

                    if (My_DataRow["ID"].ToString() == "")
                    {
                        dtpJobEntrydate.SelectedDate = null;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                    }
                    else
                    {
                        dtpJobEntrydate.SelectedDate = Convert.ToDateTime(My_DataRow["Description"]);

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                    }

                    hdfProductID.Value = "";
                    txtProductcode.Text = "";
                    txtProductDescription.Text = "";
                    ViewState["QualityAssuranceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, txtImpressionno.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtImpressionno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["QualityAssuranceID"]), 0, Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value), 0, Convert.ToInt32(hdfcustomerid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerid.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), txtImpressionno.Text, "");//added by me

                    txtImpressionno.Text = My_DataRow["JobEntryNo"].ToString();
                    hdfImpressionID.Value = My_DataRow["JobEntryID"].ToString();
                    hdfJobEntryReferenceID.Value = My_DataRow["JobEntryReferenceID"].ToString();
                    hdfProductID.Value = My_DataRow["ProductID"].ToString();
                    txtProductcode.Text = My_DataRow["ProductCode"].ToString();
                    txtProductDescription.Text = My_DataRow["Product"].ToString();
                    txtDoctorDescription.Text = My_DataRow["Doctor"].ToString();
                    txtPatientDescription.Text = My_DataRow["Patient"].ToString();
                    ViewState["QualityAssuranceID"] = My_DataRow["QualityAssuranceID"].ToString();
                    ViewState["ImageButtonClicked"] = false;
                    if (Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                    }
                    if (hdfProductID.Value != "")
                    {
                        Search_Record();
                        Set_Grid_Value_From_DataSet(false);
                    }
                }

            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
        }
        protected void txtProductcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfImpressionID.Value != "")
            {
                DataSet SQL_MyDataSet = new DataSet();
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance, txtImpressionno.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductcode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance,
                Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                objLogin_Information.LoginLanguageID,
                Convert.ToInt32(ViewState["QualityAssuranceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["QualityAssuranceID"]),
                Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value),
                Convert.ToInt32(hdfImpressionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionID.Value),
                0,
                Convert.ToInt32(hdfcustomerid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerid.Value),
                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), "",
                txtProductcode.Text);
                hdfProductID.Value = My_DataRow["ProductID"].ToString();
                txtProductcode.Text = My_DataRow["ProductCode"].ToString();
                txtProductDescription.Text = My_DataRow["Product"].ToString();
                ViewState["QualityAssuranceID"] = My_DataRow["QualityAssuranceID"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) != 0)
                {
                    Search_Record();
                    Set_Grid_Value_From_DataSet(false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                }
            }
            else
            {
                txtProductcode.Text = "";
                ajxmngr.Alert((ViewState["PP_TQualityAssurance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
            }
        }

        protected void imgbtnImpression_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionno_TextChanged(sender, e);
        }
        protected void imgbtncustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnProduct_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductcode_TextChanged(sender, e);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy);
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                                        {

                                            if (varSearchComponent[2].ToString() == txtImpressionno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfImpressionID);
                                                varControlArrayList.Add(hdfJobEntryReferenceID);
                                                varControlArrayList.Add(txtImpressionno);
                                                varControlArrayList.Add(dtpJobEntrydate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtImpressionno.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                                }
                                                if (hdfProductID.Value != "")
                                                {
                                                    Search_Record();
                                                    Set_Grid_Value_From_DataSet(false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                                        {
                                            if (varSearchComponent[2].ToString() == txtImpressionno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfImpressionID);
                                                varControlArrayList.Add(hdfJobEntryReferenceID);
                                                varControlArrayList.Add(txtImpressionno);
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductcode);
                                                varControlArrayList.Add(txtProductDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfImpressionID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                                }
                                                if (hdfProductID.Value != "")
                                                {
                                                    Search_Record();
                                                    Set_Grid_Value_From_DataSet(false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtProductcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductcode);
                                                varControlArrayList.Add(txtProductDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) != 0)
                                                {
                                                    Search_Record();
                                                    Set_Grid_Value_From_DataSet(false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProductcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductcode);
                                                varControlArrayList.Add(txtProductDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfProductID.Value != "")
                                                {
                                                    Set_Grid_Value_From_DataSet(false);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance:
                                        {
                                            if (varSearchComponent[2].ToString() == txtImpressionno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfJobEntryReferenceID);
                                                varControlArrayList.Add(hdfImpressionID);
                                                varControlArrayList.Add(txtImpressionno);
                                                varControlArrayList.Add(dtpJobEntrydate);
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductcode);
                                                varControlArrayList.Add(txtProductDescription);
                                                varControlArrayList.Add(txtPatientDescription);
                                                varControlArrayList.Add(txtDoctorDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfImpressionID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                                    if (hdfProductID.Value != "")
                                                    {
                                                        Search_Record();
                                                        Set_Grid_Value_From_DataSet(false);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComments);
                                                    }
                                                }

                                            }
                                            if (varSearchComponent[2].ToString() == txtProductcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductcode);
                                                varControlArrayList.Add(txtProductDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfProductID.Value != "")
                                                {
                                                    Search_Record();
                                                    Set_Grid_Value_From_DataSet(false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComments);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomercode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfcustomerid);
                                                varControlArrayList.Add(txtCustomercode);
                                                varControlArrayList.Add(txtCustomer);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfcustomerid.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomercode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfcustomerid);
                                                varControlArrayList.Add(txtCustomercode);
                                                varControlArrayList.Add(txtCustomer);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);


                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                                        {
                                            if (varSearchComponent[2].ToString() == txtImpressionno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfImpressionID);
                                                varControlArrayList.Add(hdfJobEntryReferenceID);
                                                varControlArrayList.Add(txtImpressionno);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                                if (txtImpressionno.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                                }

                                            }
                                        }
                                        break;
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }

                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
            }
        }
        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }


        #region Grid_Events

        protected void grdQualityAssurance_PreRender(object source, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((bool)ViewState["QualityAssurance_Flag"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet;

                for (int i = 0; i < grdQualityAssurance.Items.Count; i++)
                {
                    grdQualityAssurance.Items[i].Edit = true;

                }
                grdQualityAssurance.Rebind();

                for (int i = 0; i < grdQualityAssurance.Items.Count; i++)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, grdQualityAssurance.Items[i][pconst_grdQualityAssurance_QuestionTypeID].FindControl("QuestionChoicesID") as RadComboBox, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedBackDetail_QuestionChoices, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_FeedBackDetailID].Controls[0] as RadNumericTextBox).Text, true);
                    (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_QuestionTypeID].FindControl("QuestionChoicesID") as RadComboBox).SelectedIndex = 0;
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                    {
                        (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("DescriptiveAnswer") as RadTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_DescriptiveAnswer].ToString();
                    }
                    else
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_QualityAssuranceID]) != 0)
                        {
                            (grdQualityAssurance.Items[i][pconst_grdQualityAssurance_DescriptiveAnswer].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdQualityAssurance.CurrentPageIndex * grdQualityAssurance.PageSize) + i][pconst_grdQualityAssurance_QuestionChoicesID].ToString();
                        }
                    }

                    //BL_Common.Form_Common_Method.Combo_Fill(grdQualityAssurance.Items[i][pconst_grdQualityAssurance_QuestionTypeID].FindControl("QuestionChoicesID") as RadComboBox, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedBackDetail_QuestionChoices, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                }
                ViewState["QualityAssurance_Flag"] = false;
            }
        }

        protected void grdQualityAssurance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQualityAssurance.DataSource = Session["PP_MQualityAssurance_Detail_DataSet"] as DataSet;
            }
        }

        protected void grdQualityAssurance_OnItemDataBound(object source, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdQualityAssurance, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdQualityAssurance, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdQualityAssurance);

            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                byte varQuestionTypeID = Convert.ToByte((item[pconst_grdQualityAssurance_QuestionTypeID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdQualityAssurance_QuestionTypeID].Controls[0] as TextBox).Text);

                if (varQuestionTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                {
                    (e.Item.FindControl("DescriptiveAnswer") as RadTextBox).Visible = true;
                    (e.Item.FindControl("DescriptiveAnswer") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                }
                else
                {
                    (e.Item.FindControl("QuestionChoicesID") as RadComboBox).Visible = true;
                    (e.Item.FindControl("QuestionChoicesID") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                }
            }
        }

        protected void grdQualityAssurance_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdQualityAssurance_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdQualityAssurance.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    //(dataItem[pconst_grdQualityAssurance_Select].Controls[0] as CheckBox).Enabled = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdQualityAssurance.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        #endregion
    }
}
