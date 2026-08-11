using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TExploreJobs : System.Web.UI.Page
    {

        #region Variable Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const byte pconstDataSet_Table_PP_TJobInquiry = 0;

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctor, txtDoctor.ID, imgbtndoctor.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtPatient, txtPatient.ID, imgbtnPatient.ID, "", 0, "");
        }

        #endregion


        #region Clear_Page_Control
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes               

                hdfImpressionNo.Value = "";
                hdfBranchID.Value = "";
                hdfDoctor.Value = "";

                hdfImpressinReferenceID.Value = "";
                hdfImpressionNo.Value = "";

                hdfBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";

                txtDoctor.Text = "";
                txtImpressionNo.Text = "";
                txtJobEntryRefJobNo.Text = ""; ;
                txtPatient.Text = "";
                SetLoginProprties();
                (Session["PP_TExploreCases_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdCaseDetail.DataSource = (Session["PP_TExploreCases_DataSet"] as DataSet);
                grdCaseDetail.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    Session["PP_TExploreJob_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                    ViewState["On_PreRender"] = true;

                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                    {
                        SetLoginProprties();
                    }
                    //// Set_Operation_Button();
                    // grdCaseDetail.Columns[0].Visible = false;
                    //  grdCaseDetail.Columns[1].Visible = false;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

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

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_TExploreJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PP_TExploreJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCaseDetail);
                Session["PP_TExploreCases_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["PP_TExploreCases_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobInquiryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCaseDetail.DataSource = (DataSet)Session["PP_TExploreCases_DataSet"];
                    grdCaseDetail.VirtualItemCount = (Session["PP_TExploreCases_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdCaseDetail.CurrentPageIndex = 0;
                    grdCaseDetail.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        private void SetLoginProprties()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login)
            {
                lblScreenInformation.Text = lblScreenInformation.Text + objLogin_Information.LoginCustomer.ToUpper();

            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
            {
                hdfBranchID.Value = objLogin_Information.LoginBranchID.ToString();
                txtBranchCode.Text = objLogin_Information.LoginBranchCode;
                txtBranch.Text = objLogin_Information.LoginBranch;
                txtBranchCode.ReadOnly = true;
                imgbtnBranchCode.Enabled = false;
                lblScreenInformation.Text = lblScreenInformation.Text + objLogin_Information.LoginCustomer.ToUpper() + " (" + objLogin_Information.LoginBranch + " Location)";
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
            {
                lblScreenInformation.Text = lblScreenInformation.Text + objLogin_Information.LoginCustomer.ToUpper() + " (" + objLogin_Information.LoginBranch + " Location)";

                hdfBranchID.Value = objLogin_Information.LoginBranchID.ToString();
                txtBranchCode.Text = objLogin_Information.LoginBranchCode;
                txtBranch.Text = objLogin_Information.LoginBranch;
                txtBranchCode.ReadOnly = true;
                imgbtnBranchCode.Enabled = false;

                hdfDoctor.Value = objLogin_Information.LoginDoctorID.ToString();
                txtDoctor.Text = objLogin_Information.LoginDoctor;
                txtDoctor.ReadOnly = true;
                imgbtndoctor.Enabled = false;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
        }

        #region Operation Buttons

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

                SearchResult = objWS_ProductionPlanning.PP_TJobInquiry_CustomerPortal_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID,
                (hdfImpressionNo.Value == "" ? 0 : Convert.ToInt32(hdfImpressionNo.Value)),
                (hdfImpressinReferenceID.Value == "" ? 0 : Convert.ToInt32(hdfImpressinReferenceID.Value)),
                txtJobEntryRefJobNo.Text.Trim(), txtPatient.Text.Trim(),
                objLogin_Information.LoginCustomerID,
                (hdfBranchID.Value == "" ? 0 : Convert.ToInt32(hdfBranchID.Value)),
                Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value),
                out Sql_MyDataSet, out SQL_MyDataAdapter);

                //Search_Component

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["On_PreRender"] = true;
                    Session["PP_TExploreCases_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobInquiry_DataAdapter"] = SQL_MyDataAdapter;
                    grdCaseDetail.VirtualItemCount = (Session["PP_TExploreCases_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdCaseDetail.CurrentPageIndex = 0;
                    grdCaseDetail.DataSource = Sql_MyDataSet;
                    grdCaseDetail.DataBind();
                    //grdCaseDetail.Rebind();
                      //SetSelectColumn();//Added by Vikash
                    // Set_Operation_Button();
                }
                //$$$ If in search system not found record
                else
                {
                    (Session["PP_TExploreCases_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdCaseDetail.DataSource = (Session["PP_TExploreCases_DataSet"] as DataSet);
                    grdCaseDetail.DataBind();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                //Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }
        #endregion


        #region Image Button Click // Component Search

        protected void imgbtnImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }

        protected void imgbtnBranchCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChanged(sender, e);
        }
        protected void imgbtnPatient_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatient_TextChanged(sender, e);
        }
        protected void imgbtndoctor_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctor_TextChanged(sender, e);
        }
        #endregion

        #region Text Change

        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow,
            objLogin_Information.LoginCustomerID, objLogin_Information.LoginUserID, 0, txtBranchCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;

            hdfBranchID.Value = My_DataRow["ID"].ToString();
            txtBranchCode.Text = My_DataRow["Code"].ToString();
            txtBranch.Text = My_DataRow["Description"].ToString();
            hdfDoctor.Value = "";
            txtDoctor.Text = "";
            if (hdfBranchID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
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
            if (hdfBranchID.Value != "")
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor, txtDoctor.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctor.ID, out My_DataRow,
                objLogin_Information.LoginCustomerID,
                objLogin_Information.LoginUserID,
                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                txtDoctor.Text.Trim());
                ViewState["ImageButtonClicked"] = false;

                hdfDoctor.Value = My_DataRow["ID"].ToString();
                txtDoctor.Text = My_DataRow["Description"].ToString();
                if (hdfDoctor.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                }
            }
            else
            {
                txtDoctor.Text = "";
                ajxmngr.Alert((Session["PP_TExploreJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }

        }

        protected void txtPatient_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient, txtPatient.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatient.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, "", txtPatient.Text, objLogin_Information.LoginCustomerID,
            objLogin_Information.LoginCustomerID, Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true, false, false);
            ViewState["ImageButtonClicked"] = false;
            txtPatient.Text = My_DataRow["Patient"].ToString();
            if (txtPatient.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient,
            txtImpressionNo.Text.Trim(),
            false,
            Convert.ToBoolean(ViewState["ImageButtonClicked"]),
            txtImpressionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
            objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID,
            objLogin_Information.LoginRoleTypeID,
            0,
            objLogin_Information.LoginUserID,
            objLogin_Information.LoginReferenceID, 0,
            txtImpressionNo.Text.Trim(),
            txtPatient.Text.Trim(),
            objLogin_Information.LoginCustomerID,
            objLogin_Information.LoginCustomerID,
            Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
            Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true, false, false);
            txtImpressionNo.Text = My_DataRow["Code"].ToString();
            hdfImpressionNo.Value = My_DataRow["ID"].ToString();
            hdfImpressinReferenceID.Value = My_DataRow["ReferenceID"].ToString();

            if (txtImpressionNo.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        #endregion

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (txtImpressionNo.Text != "")
                                            {
                                                //ViewState["Search_From_TextChange"] = true;
                                                // btnSearch_Click(sender, e);
                                                //  Fill_Combo(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value));
                                            }
                                            else
                                            {
                                                // Clear_Page_Control(true);
                                                // cmbRXID.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtImpressionNo.Text != "")
                                            {
                                                // ViewState["Search_From_TextChange"] = true;
                                                // btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                //  Clear_Page_Control(true);
                                                //  cmbRXID.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBranchID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPatient.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtPatient);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtPatient.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtImpressionNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }

        protected void grdCaseDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked == true)
                {
                    (item["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                }
            }
        }
        protected void grdCaseDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCaseDetail.DataSource = (Session["PP_TExploreCases_DataSet"] as DataSet);
            }
        }
        protected void grdCaseDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["On_PreRender"] = true;
            grdCaseDetail.Rebind();
        }
        protected void grdCaseDetail_PreRender(object source, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TExploreCases_DataSet"] as DataSet;

            if (Convert.ToBoolean(ViewState["On_PreRender"]) == true)
            {
                for (int i = 0; i < grdCaseDetail.Items.Count; i++)
                {
                    grdCaseDetail.Items[i].Edit = true;
                    //(grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAccepted"]);

                    //if ((grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked)
                    //{
                    //    (grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                    //}
                }
                ViewState["On_PreRender"] = false;
                grdCaseDetail.Rebind();
            }

        }
        protected void lnkbtnviewDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";
            varJobEntryID = Convert.ToInt32((item["JobEntryID"].Controls[0] as TextBox).Text);
            varImpressionNo = (item["ImpressionNo"].Controls[0] as TextBox).Text;
            varJobEntryReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as TextBox).Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RXImageWindow(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs) + ")", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RX(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer) + ",'" + varImpressionNo + "')", true);

        }

        protected void lnkbtnInvoiceDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varCustomerServiceInvoiceID, varCustomerServiceInvoiceReferenceID;
            int varJobEntryID, varJobEntryReferenceID, varBranchID;
            int varJobDeliveryReferenceID, varJobDeliveryID, varCompanyNatureID;

            varBranchID = Convert.ToInt32((item["BranchID"].Controls[0] as TextBox).Text);
            varJobEntryID = Convert.ToInt32((item["JobEntryID"].Controls[0] as TextBox).Text);
            varJobEntryReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as TextBox).Text);

            varCustomerServiceInvoiceID = Convert.ToInt32((item["CustomerServiceInvoiceID"].Controls[0] as TextBox).Text);
            varCustomerServiceInvoiceReferenceID = Convert.ToInt32((item["CustomerServiceInvoiceRefereceID"].Controls[0] as TextBox).Text);

            varJobDeliveryID = Convert.ToInt32((item["JobDeliveryID"].Controls[0] as TextBox).Text);
            varJobDeliveryReferenceID = Convert.ToInt32((item["JobDeliveryReferenceID"].Controls[0] as TextBox).Text);
            varCompanyNatureID = Convert.ToInt32((item["CompanyNatureID"].Controls[0] as TextBox).Text);



            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            ReportDocument myReportDocument = new ReportDocument();
            if (varCompanyNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Client_Service))
            {
                if (varCustomerServiceInvoiceID != 0)
                {
                    myReportDocument.Load(Server.MapPath(@"../Reports/rpt_pp_CustomerServiceInvoice_Portal.rpt"));

                    if (objWS_ProductionPlanning.Show_RPT_PP_CustomerServiceInvoice(Session, this, myReportDocument,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(0), objLogin_Information.LoginUserID,
                        varCustomerServiceInvoiceReferenceID,
                        varCustomerServiceInvoiceID,
                        varBranchID,
                        objLogin_Information.LoginCompanyID,
                        varBranchID,
                       "", "", (null as DataSet), Convert.ToByte(6),
                       varJobEntryID,
                       varJobEntryReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                        return;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["PP_TExploreJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                    return;
                }
            }
            else
            {
                if (varJobDeliveryID != 0)
                {
                    myReportDocument.Load(Server.MapPath(@"../Reports/rpt_pp_Delivery_Challan_Portal.rpt"));
                    if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Portal(Session, this, myReportDocument,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        objLogin_Information.LoginOrganizationUnitID,
                        objLogin_Information.LoginUserID,
                        varJobDeliveryID,
                        objLogin_Information.LoginCompanyID,
                        varJobDeliveryReferenceID,
                        "", "", true, varJobEntryID, varJobEntryReferenceID, (null as DataSet)
                        ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                        return;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["PP_TExploreJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                    return;
                }

            }


        }

        //checkbox
        protected void grdCaseDetail_ToggleRowSelection(object sender, EventArgs e)
        {

        }

        protected void grdCaseDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCaseDetail.MasterTableView.Items)
                {
                    
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCaseDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
                SetSelectColumn();

            }
                     
        }
        //checkbox
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_TExploreCases_DataSet"] != null))
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    objWS_ProductionPlanning.PP_TJobInquiry_CustomerPortal_Update((DataSet)Session["PP_TExploreCases_DataSet"]);
                    //PP_TJobInquiry_CustomerPortal_Update
                    btnSearch_Click(null, EventArgs.Empty);
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TExploreCases_DataSet"];

                for (int i = 0; i < grdCaseDetail.Items.Count; i++)
                {
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSMSEnabled"] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSMSEnabled") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAccepted"] = (grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["PP_TExploreCases_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        private void SetSelectColumn()
        {
            // for applicable to 
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TExploreCases_DataSet"] as DataSet;
            //Added by Vikash
            for (int i = 0; i < grdCaseDetail.MasterTableView.Items.Count; i++)
            {
                (grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAccepted"]);
                if ((grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked)
                {
                    (grdCaseDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                }

            }
        }
    }
}
