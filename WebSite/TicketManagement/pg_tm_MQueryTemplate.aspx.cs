using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.TicketManagement
{
    public partial class pg_tm_MQueryTemplate : System.Web.UI.Page
    {
        //*** Replace PP_MProcessPlan With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        const byte pconstDataSet_Table_PP_MProcessPlanDetail = 0;
        //*** Changes required if module is different
       
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;

        int pvarDataSet_RowCounter;

        const string pconst_grdMQueryTemplateDetail_Edit = "Edit";
        const string pconst_grdMQueryTemplateDetail_Delete = "Delete";
        const string pconst_grdMQueryTemplateDetail_TemplateDetailID = "TemplateDetailID";
        const string pconst_grdMQueryTemplateDetail_TemplateID = "TemplateID";
        const string pconst_grdMQueryTemplateDetail_PreferenceID = "PreferenceID#";
        const string pconst_grdMQueryTemplateDetail_QueryPreference = "QueryPreference";
        const string pconst_grdMQueryTemplateDetail_SequenceNo = "SequenceNo#";
        const string pconst_grdMQueryTemplateDetail_Remarks = "Remarks";
        const string pconst_grdMQueryTemplateDetail_Createdby = "Createdby";
        const string pconst_grdMQueryTemplateDetail_CreationDate = "CreationDate";
        const string pconst_grdMQueryTemplateDetail_ModifyBy = "ModifyBy";
        const string pconst_grdMQueryTemplateDetail_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdMQueryTemplateDetail_ColIndex_Edit = 0;
        const int pconst_grdMQueryTemplateDetail_ColIndex_Delete = 1;
        const int pconst_grdMQueryTemplateDetail_ColIndex_TemplateDetailID = 2;
        const int pconst_grdMQueryTemplateDetail_ColIndex_TemplateID = 3;
        const int pconst_grdMQueryTemplateDetail_ColIndex_PreferenceID = 4;
        const int pconst_grdMQueryTemplateDetail_ColIndex_QueryPreference = 5;
        const int pconst_grdMQueryTemplateDetail_ColIndex_SequenceNo = 6;
        const int pconst_grdMQueryTemplateDetail_ColIndex_Remarks = 7;
        const int pconst_grdMQueryTemplateDetail_ColIndex_Createdby = 8;
        const int pconst_grdMQueryTemplateDetail_ColIndex_CreationDate = 9;
        const int pconst_grdMQueryTemplateDetail_ColIndex_ModifyBy = 10;
        const int pconst_grdMQueryTemplateDetail_ColIndex_ModificationDate = 11;

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];
           
            try
            {
                if ((grdMQueryTemplateDetail.EditItems.Count != 0) || (grdMQueryTemplateDetail.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMQueryTemplateDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0], pconst_grdMQueryTemplateDetail_PreferenceID, pconst_grdMQueryTemplateDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMQueryTemplateDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

             
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdMQueryTemplateDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0], pconst_grdMQueryTemplateDetail_ColIndex_TemplateDetailID, pconst_grdMQueryTemplateDetail_ColIndex_Delete, false,pconst_grdMQueryTemplateDetail_ColIndex_SequenceNo) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMQueryTemplateDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdMQueryTemplateDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0], pconst_grdMQueryTemplateDetail_ColIndex_TemplateDetailID, pconst_grdMQueryTemplateDetail_ColIndex_Delete, false, pconst_grdMQueryTemplateDetail_ColIndex_PreferenceID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMQueryTemplateDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Delete = true");
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]) > (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - dr.Length)) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        ajxmngr.Alert("Please Enter Valid Sequence Number Depends On  Rows");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMQueryTemplateDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["TM_MQueryTemplate_Dataset"] == null ? null : (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["TemplateID"] = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["TemplateID"].ToString();
                txtCode.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                chkDeactivate.Checked=Convert.ToBoolean((Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Deactivate"].ToString());
                cmbRestorationType.SelectedValue= (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["RxTypeID"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TemplateID"]), false, false);

                //*** Screen wise changes
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                lblCreatedBy.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["TM_MQueryTemplate_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["RxTypeID"] = cmbRestorationType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["TM_MQueryTemplate_Dataset"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                chkDeactivate.Checked = false;
                cmbRestorationType.SelectedValue = "4"; 
                    
                //*** Screen wise changes
                ViewState["TemplateID"] = 0;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TemplateID"]), true, false);

                Session["TM_MQueryTemplate_DataAdapter"] = null;
                Session["TM_MQueryTemplate_Dataset"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTemplateID, bool varFromPageLoad, bool varReferenceWise)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdMQueryTemplateDetail);
                if (varTemplateID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMQueryTemplateDetail);
                    Session["TM_MQueryTemplateDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["TM_MQueryTemplateDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varTemplateID == 0 && varFromPageLoad == false)
                {
                    (Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["TM_MQueryTemplateDetail_Original"] = (Session["TM_MQueryTemplateDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_TicketManagement.usp_select_MQueryTemplateDetail_Search_Detail_Information(
                         0, varTemplateID);
                    Session["TM_MQueryTemplateDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["TM_MQueryTemplateDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varTemplateID, bool varFromPageLoad, bool varReferenceWise)
        {
            try
            {
                if (Search_Detail_Information(varTemplateID, varFromPageLoad, varReferenceWise) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdMQueryTemplateDetail.DataSource = (DataSet)Session["TM_MQueryTemplateDetail"];
                    grdMQueryTemplateDetail.VirtualItemCount = (Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0].Rows.Count;
                    grdMQueryTemplateDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template, hlnkHelp);
 
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_TicketManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["TemplateID"] = 0;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRestorationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_TRestorationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbRestorationType.SelectedValue = "4";

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TemplateID"]), true, false);
                    Set_Operation_Button();


                

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {

                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

      
        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
               
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

  

   
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                   
                    objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                    string varProcessPlanCode;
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


                            varError_Number = objWS_TicketManagement.Update_MQueryTemplate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template),
                                Convert.ToInt32((Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["TemplateID"].ToString()),
                                 txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                Convert.ToInt32(cmbRestorationType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRestorationType.SelectedValue), 
                                chkDeactivate.Checked,
                                objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (Session["TM_MQueryTemplateDetail"]) as DataSet);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                          
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_TicketManagement.Insert_MQueryTemplate(
                               ( short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template,
                                txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                 Convert.ToInt32(cmbRestorationType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRestorationType.SelectedValue), 
                                 chkDeactivate.Checked,
                                objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], 
                                (Session["TM_MQueryTemplateDetail"]) as DataSet, out varProcessPlanCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varProcessPlanCode;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_TicketManagement = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_TicketManagement.Search_MQueryTemplate(BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template,
                        
                        objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                         Convert.ToInt32(cmbRestorationType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRestorationType.SelectedValue),
                         chkDeactivate.Checked,
                        false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_TicketManagement.Search_MQueryTemplate(
                        BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template,
                        objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), 
                        txtDescription.Text.Trim(), Convert.ToInt32(cmbRestorationType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRestorationType.SelectedValue),
                       chkDeactivate.Checked,
                        false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["TM_MQueryTemplate_Dataset"] = Sql_MyDataSet;
                    Session["TM_MQueryTemplate_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_TicketManagement = null;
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
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    Sql_MyDataSet = (DataSet)Session["TM_MQueryTemplate_Dataset"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count;
                    int varDeletedTemplateID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[(int)ViewState["DataSet_RowCounter"]]["TemplateID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                      //  varError_Number = objWS_TicketManagement.PP_MProcessPlan_Delete(varDeletedTemplateID, objLogin_Information.LoginReferenceID);

                        varError_Number = objWS_TicketManagement.TM_MQueryTemplateDelete(varDeletedTemplateID);
                        //$$$ If delete from databaseLH is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["TM_MQueryTemplate_Dataset"] = Sql_MyDataSet;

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
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_TicketManagement = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["TM_MQueryTemplate_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["TM_MQueryTemplate_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["TM_MQueryTemplate_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Grid Related code

        protected void grdMQueryTemplateDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];

                for (int i = 0; i < grdMQueryTemplateDetail.Items.Count; i++)
                {
                    BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdMQueryTemplateDetail, (Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0], pconst_grdMQueryTemplateDetail_Edit, pconst_grdMQueryTemplateDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdMQueryTemplateDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMQueryTemplateDetail.DataSource = (DataSet)Session["TM_MQueryTemplateDetail"];
            }
        }

        protected void grdMQueryTemplateDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMQueryTemplateDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMQueryTemplateDetail, e, BL_Common.Common.Enum_SoftwareComponent.Ticket_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToBoolean(ViewState["IsInitInsertMode"]) == true)
                {
                    if (grdMQueryTemplateDetail.Items.Count == 0)
                    {
                        (item[pconst_grdMQueryTemplateDetail_SequenceNo].Controls[0] as RadNumericTextBox).Text = ((item[pconst_grdMQueryTemplateDetail_SequenceNo].Controls[0] as RadNumericTextBox).Text) + 1.ToString();
                    }
                    else
                    {
                        (item[pconst_grdMQueryTemplateDetail_SequenceNo].Controls[0] as RadNumericTextBox).Text = (grdMQueryTemplateDetail.Items.Count + 1).ToString();
                    }
                    ViewState["IsInitInsertMode"] = false;
                }
               
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdMQueryTemplateDetail, e, BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (item[pconst_grdMQueryTemplateDetail_SequenceNo].Controls[0] as RadNumericTextBox), (item[pconst_grdMQueryTemplateDetail_Remarks].Controls[0] as TextBox));
              
            }
           
        }
        protected void grdMQueryTemplateDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdMQueryTemplateDetail_Row"] = e;

                

                ((e.Item as GridEditableItem)[pconst_grdMQueryTemplateDetail_PreferenceID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdMQueryTemplateDetail_PreferenceID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Preference_SelectedIndexChanged);

               


            }
            //Below code has been added by rupesh on 05-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }

        protected void grdMQueryTemplateDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["TM_MQueryTemplateDetail"] = null;
                Session["TM_MQueryTemplateDetail"] = (Session["TM_MQueryTemplateDetail_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    ViewState["TemplateID"] = (grdMQueryTemplateDetail.Items[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_TemplateID]).Text;

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];

                    //if ((objWS_TicketManagement.PP_MProcessPlan_Check_Process_Plan(Convert.ToInt32(ViewState["TemplateID"])) == true) && (Convert.ToInt32(ViewState["TemplateID"]) != 0))
                    //{
                    //    e.Canceled = true;
                    //    ajxmngr.Alert((ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //}
                    //else
                    //{
                    //    e.Canceled = false;
                    //}
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdMQueryTemplateDetail.EditItems.Count != 0) || (grdMQueryTemplateDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];

                    //if ((objWS_TicketManagement.PP_MProcessPlan_Check_Process_Plan(Convert.ToInt32(ViewState["TemplateID"])) == true) && (Convert.ToInt32(ViewState["TemplateID"]) != 0))
                    //{
                    //    e.Canceled = true;
                    //    ajxmngr.Alert((ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //}
                    //else
                    //{
                    //    e.Canceled = false;
                    //}
                    ViewState["IsInitInsertMode"] = true;
                }

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["TM_MQueryTemplateDetail"] as DataSet).Tables[0], pconst_grdMQueryTemplateDetail_Edit, pconst_grdMQueryTemplateDetail_Delete, "SequenceNo");
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdMQueryTemplateDetail_SequenceNo)
                {
                    ajxmngr.Alert((ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdMQueryTemplateDetail, varItemIndex, pconst_grdMQueryTemplateDetail_SequenceNo);
                }
              

                if (varColumnUniqueName == pconst_grdMQueryTemplateDetail_PreferenceID)
                {
                    ajxmngr.Alert("Please Select Rework Type");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMQueryTemplateDetail, varItemIndex, pconst_grdMQueryTemplateDetail_PreferenceID, false);

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {

                                DataSet_Row[pconst_grdMQueryTemplateDetail_Delete] = false;
                                DataSet_Row[pconst_grdMQueryTemplateDetail_TemplateDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Add(DataSet_Row);
                                Session["TM_MQueryTemplateDetail"] = SQL_MyDataSet_Detail_Information;
                                grdMQueryTemplateDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdMQueryTemplateDetail_Edit] = true;
                                Session["TM_MQueryTemplateDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdMQueryTemplateDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];
                    if (e.Item.OwnerGridID == grdMQueryTemplateDetail.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_Delete].ToString()));
                    }
                    Session["TM_MQueryTemplateDetail"] = SQL_MyDataSet_Detail_Information;

                    //if ((objWS_TicketManagement.PP_MProcessPlan_Check_Process_Plan(Convert.ToInt32(ViewState["TemplateID"])) == true) && (Convert.ToInt32(ViewState["TemplateID"]) != 0))
                    //{
                    //    e.Canceled = true;
                    //    ajxmngr.Alert((ViewState["PP_MQueryTemplateDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //}
                    //else
                    //{
                    //    SQL_MyDataSet_Detail_Information = (DataSet)Session["TM_MQueryTemplateDetail"];
                    //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdMQueryTemplateDetail_Delete].ToString()));
                    //    Session["TM_MQueryTemplateDetail"] = SQL_MyDataSet_Detail_Information;
                    //}
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
              

               
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_30, varSearchComponent.Length);
                                            if (txtCode.Text != "" && txtDescription.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                     
                                    }
                                    break;
                         
                               
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetail_SearchCriteria_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["GetDetail_SearchCriteria"] = true;
               // Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferenceTemplateID.Value), false, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
               // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceProcessPlanCode);
            }
        }
       
        protected void dsPreference_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdMQueryTemplateDetail"];

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPreference, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MQueryPreference);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_TypeID].Controls[0] as RadComboBox));
            }
        }
        protected void Preference_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdMQueryTemplateDetail_SequenceNo].Controls[0] as RadNumericTextBox));
            }

        }

    }
}
