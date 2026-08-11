using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Net;
using Newtonsoft.Json;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;

namespace DentaSoft.TicketManagement
{
    public partial class pg_tm_ViewAttachments : System.Web.UI.Page
    {
        //*** Replace TM_MTicketType With the your table name
        //*** Replace WS_TicketManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_TM_MTicketType = 0;
        const int pconst_grdAttemptInfo_ColIndex_AttemptID = 10;
        const int pconst_grdAttemptInfo_ColIndex_ReasonID = 9;
        const string pconst_grdAttemptInfo_ReasonID = "ReasonID#";
        const string pconst_grdAttemptInfo_ReasonID_new = "ReasonID";
        //*** Changes required if module is different
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        #endregion



        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["TM_TTicketRegister_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["TM_TTicketRegister_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                throw ex;
            }
        }

        #endregion



        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Clear();
            DownloadButtonpostback();
            if (!Page.IsPostBack)
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_TicketManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["TM_TTicketRegister_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;

                    //Call SP to assign the values here usp_get_TM_TTicketRegister
                    string ImpressionNo = Request.QueryString["ImpNo"];
                    string statusID = Request.QueryString["StatusID"];
                    ViewState["ImpressionNo"] = Request.QueryString["ImpNo"];
                    ViewState["statusID"] = Request.QueryString["StatusID"];


                    Get_TicketRegisterInfo(ImpressionNo);
                    if (ddlTicketNos.DataSource == null)
                    {
                        //btnAdd.Visible = false;
                        btnSave.Visible = false;
                        btnSaveAttempt.Visible = false;
                        lblScreenInformation.Text = "VIEW AGENT ATTEMPTS";
                        return;
                    }
                    //ViewState["TicketRegisterID"] = Request.QueryString["ID"];
                    //ViewState["ReferenceID"] = Request.QueryString["ReferenceID"];
                    ViewState["TicketNo"] = Request.QueryString["TicketNo"];

                    if (Request.QueryString["Flag"] == "0")
                    {
                        Set_Grid_Value_From_DataSet(false);
                        //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
                        //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
                        pnlAttachement.Visible = true;
                        //  btnAdd.Visible = true;
                        btnSave.Visible = true;
                        btnSaveAttempt.Visible = false;
                        lblScreenInformation.Text = "VIEW QUERY ATTACHMENTS";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        DownloadButtonpostback();
                    }
                    else if (Request.QueryString["Flag"] == "1")
                    {
                        Search_Detail_Information_Attempts(true);
                        Set_Grid_Value_From_DataSet_Checklist(0, false);
                        pnlAttempt.Visible = true;
                        pnlChecklist.Visible = true;
                        //btnAdd.Visible = false;
                        btnSave.Visible = false;
                        btnSaveAttempt.Visible = true;
                        lblScreenInformation.Text = "VIEW AGENT ATTEMPTS";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttemptInfo);
                        GetOtherInformation();
                    }
                    else
                    {
                        Search_Detail_Information_Attempts(true);
                        Set_Grid_Value_From_DataSet_Checklist(0, false);
                        pnlAttempt.Visible = true;
                        pnlChecklist.Visible = true;
                        //btnAdd.Visible = false;
                        btnSave.Visible = false;
                        btnSaveAttempt.Visible = false;
                        lblScreenInformation.Text = "VIEW AGENT ATTEMPTS";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttemptInfo);
                        GetOtherInformation();
                    }
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Session["PageNameForUploadFiles"] = "pg_tm_ViewAttachments";
                    Session["PageID"] = (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration;
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_TicketManagement = null;
                    if (ddlTicketNos.DataSource == null)
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Close", "alert('No ticket registeration found');var oWindow = GetRadWindow();oWindow.get_windowManager().getActiveWindow().Close();", true);
                }
            }
        }

        protected void ddlTicketNos_SelectedIndexChanged(object sender, EventArgs e)
        {
            Search_Detail_Information_Attempts(true);
            Set_Grid_Value_From_DataSet_Checklist(0, false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttemptInfo);
            GetOtherInformation();
        }

        private void Get_TicketRegisterInfo(string ImpressionNo)
        {
            //Call storeprocedure
            DataSet dsTicketRegInfo = new BL_Common.Form_Common_Method().Get_TicketRegisterInfo(ImpressionNo);
            if (dsTicketRegInfo != null && dsTicketRegInfo.Tables[0].Rows.Count > 0)
            {
                ddlTicketNos.DataSource = dsTicketRegInfo.Tables[0];
                ddlTicketNos.DataTextField = "TicketNo";
                ddlTicketNos.DataValueField = "TicketRegisterID";
                ddlTicketNos.DataBind();
                ViewState["ReferenceID"] = dsTicketRegInfo.Tables[0].Rows[0]["ReferenceID"];
                ddlTicketNos.Visible = true;
                txtTicketNo.Visible = false;
            }
        }

        private void GetOtherInformation()
        {
            try
            {

                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                List<BL_Common.TM_TTicketRegister_OtherInfoDTO> tm_TTicketRegister_OtherInfoDTOList = new List<BL_Common.TM_TTicketRegister_OtherInfoDTO>();
                DataSet dsOtherInfo = objWS_TicketManagement.TM_TTicketRegister_Search_Other_Information((ddlTicketNos.SelectedItem != null) ? Convert.ToString(ddlTicketNos.SelectedItem.Text) : string.Empty);
                //DataSet dsOtherInfo = objWS_TicketManagement.TM_TTicketRegister_Search_Other_Information(Convert.ToString(Request.QueryString["TicketNo"]));
                tm_TTicketRegister_OtherInfoDTOList = BL_Common.Helper.DataTableToList<BL_Common.TM_TTicketRegister_OtherInfoDTO>(dsOtherInfo.Tables[0]);
                if (tm_TTicketRegister_OtherInfoDTOList != null && tm_TTicketRegister_OtherInfoDTOList.Count > 0)
                {
                    BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO = tm_TTicketRegister_OtherInfoDTOList[0];
                    chkVoid.Checked = tm_TTicketRegister_OtherInfoDTO.Void;
                    chkRepeatImpression.Checked = tm_TTicketRegister_OtherInfoDTO.RepeatImpression;
                    chkMesial.Checked = tm_TTicketRegister_OtherInfoDTO.Mesial;
                    chkDistal.Checked = tm_TTicketRegister_OtherInfoDTO.Distal;
                    chkBuccal.Checked = tm_TTicketRegister_OtherInfoDTO.Buccal;
                    chkLingual.Checked = tm_TTicketRegister_OtherInfoDTO.Lingual;
                    chkPrepAdjustment.Checked = tm_TTicketRegister_OtherInfoDTO.PrepAdjustment;
                    chkAdjustOpposing.Checked = tm_TTicketRegister_OtherInfoDTO.AdjustOpposing;
                    chkMetalSpot.Checked = tm_TTicketRegister_OtherInfoDTO.MetalSpot;
                    chkMetalOcclusionOnly.Checked = tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly;
                    chkFacing.Checked = tm_TTicketRegister_OtherInfoDTO.Facing;
                    chkMetalTryIn.Checked = tm_TTicketRegister_OtherInfoDTO.MetalTryIn;
                    chkReductionCoping.Checked = tm_TTicketRegister_OtherInfoDTO.ReductionCoping;
                    chkAdjPrepMarkRed.Checked = tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed;
                    chkUcRepeatImpression.Checked = tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression;
                    chkAbutment.Checked = tm_TTicketRegister_OtherInfoDTO.Abutment;
                    chkAnalog.Checked = tm_TTicketRegister_OtherInfoDTO.Analog;
                    chkShade.Checked = tm_TTicketRegister_OtherInfoDTO.Shade;
                    chkStumpShade.Checked = tm_TTicketRegister_OtherInfoDTO.StumpShade;
                    chkRedoReason.Checked = tm_TTicketRegister_OtherInfoDTO.RedoReason;
                    chkPhotosRequired.Checked = tm_TTicketRegister_OtherInfoDTO.PhotosRequired;
                    chkConfirmPreperation.Checked = tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation;
                    chkConfirmBiteRegistration.Checked = tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration;
                    chkBiteRegistrationNeeded.Checked = tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded;
                    chkNA.Checked = tm_TTicketRegister_OtherInfoDTO.NA;
                    ////<<<<<<<<<<<<<<<<<<------------ViVeK-------->>>>>>>>>>>>>>>>>>>>>
                    chkLabial.Checked = tm_TTicketRegister_OtherInfoDTO.Labial;
                    ChkLingual1.Checked = tm_TTicketRegister_OtherInfoDTO.Lingual1;
                    ChkLineangles.Checked = tm_TTicketRegister_OtherInfoDTO.Lineangles;
                    ChkAllwalls.Checked = tm_TTicketRegister_OtherInfoDTO.Allwalls;
                    ChkBlockthecavity.Checked = tm_TTicketRegister_OtherInfoDTO.Blockthecavity;
                    ChkUseasretention.Checked = tm_TTicketRegister_OtherInfoDTO.Useasretention;
                    ChkMesial1.Checked = tm_TTicketRegister_OtherInfoDTO.Mesial1;
                    ChkDistal1.Checked = tm_TTicketRegister_OtherInfoDTO.Distal1;
                    ChkReduceaspermarking.Checked = tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking;
                }
                foreach (Control ctrl in (pnlDetails as Panel).Controls)
                {
                    if (ctrl is CheckBox)
                    {
                        (ctrl as CheckBox).Enabled = false;
                    }
                }
            }
            catch { }
        }

        #region Search_Detail_Information //Grid New Code

        private void Search_Detail_Information_Attempts(bool varFromPageLoad)
        {
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Attempt_Information_Try_Click((short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                               //Convert.ToInt32(ViewState["TicketRegisterID"]),
                               Convert.ToInt32((!String.IsNullOrEmpty(ddlTicketNos.SelectedValue)) ? ddlTicketNos.SelectedValue : "0"),
                               Convert.ToInt32(ViewState["ReferenceID"]), 0,
                               //Convert.ToString(Request.QueryString["TicketNo"]));
                               (ddlTicketNos.SelectedItem != null) ? Convert.ToString(ddlTicketNos.SelectedItem.Text) : string.Empty, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID);
                //foreach (DataRow dr in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                //{
                //    dr["ChecklistRemark"] = HttpUtility.UrlDecode(dr["ChecklistRemark"].ToString());
                //    dr["ChecklistRemark1"] = HttpUtility.UrlDecode(dr["ChecklistRemark"].ToString());
                //    dr["ChecklistRemark2"] = HttpUtility.UrlDecode(dr["ChecklistRemark"].ToString());
                //}
                grdAttemptInfo.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttemptInfo.DataBind();
                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;

                if (SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count > 0)
                {
                    txtImpressionNo.Text = Request.QueryString["ImpNo"];
                    txtTicketNo.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["Transactionnumber"].ToString();
                    txtChecklistRemarks.Content = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["ChecklistRemark"].ToString();
                    txtOffice.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["BranchCode"].ToString();
                    ViewState["BranchID"] = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["branchid"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                        BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                        BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                        objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                    ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                    Search_Detail_Information_For_ClassInformation();
                }


                ViewState["Set_Edit_Delete_Column"] = true;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error" + ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                Convert.ToInt32(ViewState["BranchID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.DataBind();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //*** Screen wise changes for parameters
                    SaveFilesToServer((DataSet)ViewState["PP_TicketAttachments_DataSet"]);

                    varError_Number = objWS_TicketManagement.Save_Attachments_Information(
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                       //Convert.ToInt32(ViewState["TicketRegisterID"])
                       Convert.ToInt32((!String.IsNullOrEmpty(ddlTicketNos.SelectedValue)) ? ddlTicketNos.SelectedValue : "0")
                       , Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginUserID,
                       //Convert.ToString(ViewState["TicketNo"])
                       (ddlTicketNos.SelectedItem != null) ? Convert.ToString(ddlTicketNos.SelectedItem.Text) : string.Empty
                       , (DataSet)ViewState["PP_TicketAttachments_DataSet"]);


                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        Set_Grid_Value_From_DataSet(false);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                catch
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }
        protected void btnSaveAttempt_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //*** Screen wise changes for parameters


                    varError_Number = objWS_TicketManagement.Save_TicketRegister_Attempt_Information(
                                               (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                              //Convert.ToInt32(ViewState["TicketRegisterID"])
                                              Convert.ToInt32((!String.IsNullOrEmpty(ddlTicketNos.SelectedValue)) ? ddlTicketNos.SelectedValue : "0")
                                              , Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginUserID,
                                              //Convert.ToString(ViewState["TicketNo"])
                                              (ddlTicketNos.SelectedItem != null) ? Convert.ToString(ddlTicketNos.SelectedItem.Text) : string.Empty
                                              , (DataSet)ViewState["SQL_MyDataSet_Detail_Information"], txtImpressionNo.Text, Convert.ToInt32(ViewState["BranchID"].ToString() == "" ? "0" : ViewState["BranchID"].ToString()));


                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                        {
                            try
                            {
                                FireBaseActivity((ViewState["SQL_MyDataSet_Detail_Information"] as DataSet), "ChatPage", ddlTicketNos.SelectedItem.Text, 9006);
                            }
                            catch
                            {

                                throw;
                            }
                        }

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        Search_Detail_Information_Attempts(false);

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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                catch
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }
        public void FireBaseActivity(DataSet DS, string varRoute, string varTransactionNo, int SSCID)
        {
            DataSet NewQueryrRegistration_Mobile = new BL_Common.Form_Common_Method().NewQueryrRegistration_Mobile(Convert.ToString(varTransactionNo), 0, null);

            string varImpressionNo = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ImpressionNo"].ToString();
            for (int s = 0; s < NewQueryrRegistration_Mobile.Tables[0].Rows.Count; s++)
            {
                for (int j = 0; j < DS.Tables[0].Rows.Count; j++)
                {
                    if ((Convert.ToInt32(DS.Tables[0].Rows[j]["ResponseID"]) == 0) &&
                            Convert.ToBoolean(DS.Tables[0].Rows[j]["Delete"]) == false &&
                            DS.Tables[0].Rows[j]["AttemptID"].ToString() == "1")
                    {

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        string varQuerybyID = objLogin_Information.LoginUserID + "-0";
                        string varUrl1 = "";
                        string ResponseDate = DS.Tables[0].Rows[j]["ResponseDate"].ToString().ToString();
                        ResponseDate = System.DateTime.Now.ToString();
                        DateTimeOffset dateOffsetValue = DateTimeOffset.Parse(ResponseDate.ToString());
                        long milliseconds = dateOffsetValue.ToUnixTimeMilliseconds();
                        DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(varImpressionNo), SSCID, 0, "", null, "");

                        if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                        {
                            string Languages = PendingNotification_Mobile.Tables[0].Rows[0]["AllLanguage"].ToString();
                            var French_T = "";
                            var Spenish_T = "";
                            var Message = DS.Tables[0].Rows[j]["ChecklistRemark"].ToString();
                            Message = Message.Replace("\n", String.Empty);
                            Message = Message.Replace("\r", String.Empty);
                            Message = Message.Replace("\t", String.Empty);

                            if (Languages.Contains("fr"))
                            {
                                string French = new BL_Common.Form_Common_Method().Transalate_API("en", "fr", Message);
                                French_T = JsonConvert.DeserializeXmlNode(French).InnerText;
                                French_T = French_T.Replace("\n", String.Empty);
                                French_T = French_T.Replace("\r", String.Empty);
                                French_T = French_T.Replace("\t", String.Empty);
                            }
                            else if (Languages.Contains("es"))
                            {
                                string Spenish = new BL_Common.Form_Common_Method().Transalate_API("en", "es", Message);
                                Spenish_T = JsonConvert.DeserializeXmlNode(Spenish).InnerText;
                                Spenish_T = Spenish_T.Replace("\n", String.Empty);
                                Spenish_T = Spenish_T.Replace("\r", String.Empty);
                                Spenish_T = Spenish_T.Replace("\t", String.Empty);
                            }
                            ScriptManager.RegisterStartupScript(this, this.GetType(), j.ToString(), "Set_Query_Firebase('" + French_T + "','" + Spenish_T + "', '" + varImpressionNo + "','" + Message + "'," + milliseconds + ",'Text' , 'false','" + objLogin_Information.LoginUserDescription + "','" + varQuerybyID + "','" + varUrl1 + "');", true);


                            //Activity 2

                            for (int i = 0; i < PendingNotification_Mobile.Tables[0].Rows.Count; i++)
                            {
                                try
                                {
                                    BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                                    Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ServerKey"]);
                                    Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["PlayersID"]);
                                    Message_DTP_new.Page = varRoute;
                                    Message_DTP_new.Params = Convert.ToString(varTransactionNo);
                                    Message_DTP_new.Params1 = Convert.ToString(varImpressionNo);
                                    if (PendingNotification_Mobile.Tables[0].Rows[i]["MyLanguage"].ToString() == "fr")
                                    {
                                        string French = new BL_Common.Form_Common_Method().Transalate_API("en", "fr", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]));
                                        French_T = JsonConvert.DeserializeXmlNode(French).InnerText;
                                        Message_DTP_new.Text = French_T;
                                    }
                                    else if (PendingNotification_Mobile.Tables[0].Rows[i]["MyLanguage"].ToString() == "es")
                                    {
                                        string Spenish = new BL_Common.Form_Common_Method().Transalate_API("en", "es", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]));
                                        Spenish_T = JsonConvert.DeserializeXmlNode(Spenish).InnerText;
                                        Message_DTP_new.Text = Spenish_T;
                                    }
                                    else
                                    {
                                        Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]);

                                    }
                                    Message_DTP_new.Badge = 0;
                                    Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                                    Message_DTP_new.OnlyData = false;
                                    Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);
                                    Message_DTP_new.DeviceOS = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["DeviceOS"]);
                                    Message_DTP_new.URL = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["URL"]);
                                    Message_DTP_new.OneSignalAppID = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["OneSignalAppID"]);
                                    Message_DTP_new.RESTAPIKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["RESTAPIKey"]);

                                    int varLoginTypeID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["LoginTypeID"]);
                                    string varParent = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Parent"]);
                                    string varChild = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]);
                                    int varBranchID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["BranchID"]);
                                    string varDoctor = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Doctor"]);
                                    int varQuery = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Query"]);
                                    int varPickup = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Pickup"]);
                                    int varCase = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Case"]);
                                    int varTotal = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Total"]);
                                    int varUserID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["UserID"]);
                                    int NewChatEvent = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["NewChatEvent"]);
                                    //string varReferenceEntryNo = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ReferenceEntryNo"]);
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "FireBase", "SSSS('" + varChild + "');", true);
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Badge" + i.ToString(), "Set_Badge_Count('Query','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);
                                    if (varLoginTypeID != 1)
                                    {
                                        DataSet DS12 = new BL_Common.Form_Common_Method().GET_DASHBOARDNOTIFICATIONCOUNT(varUserID, 0, 0, varLoginTypeID, 1, varBranchID, null);
                                        if (DS12 != null && DS12.Tables[0].Rows.Count != 0)
                                        {
                                            for (int k = 0; k < DS12.Tables[0].Rows.Count; k++)
                                            {
                                                int varCaseSearch_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["CaseSearch_BranchCount"]);
                                                int varCommunication_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["Communication_BranchCount"]);
                                                int varCustomerID = Convert.ToInt32(DS12.Tables[0].Rows[k]["CustomerID"]);
                                                string varCustomerName = Convert.ToString(DS12.Tables[0].Rows[k]["CustomerName"]);

                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Office" + (i + k).ToString(), "Set_OfficeList_Count('" + varChild + "'," + varBranchID + "," + varCaseSearch_BranchCount + "," + varCommunication_BranchCount + "," + varCustomerID + ",'" + varCustomerName + "');", true);
                                            }
                                        }
                                    }

                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "NewChatEvent_Event" + (i).ToString(), "NewChatEvent('" + varChild + "','" + varImpressionNo + "'," + NewChatEvent + ");", true);
                                    Message_DTP_new.Badge = varTotal;

                                    if (Message_DTP_new.To != "" && Convert.ToBoolean(PendingNotification_Mobile.Tables[0].Rows[i]["Alert_Communication"].ToString()) == true)
                                    {
                                        //<<<<<< one signal
                                        try
                                        {
                                            string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                                        }
                                        catch (Exception)
                                        {
                                        }
                                    }
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "FireBase", "Set_OfficeList_Count('Query','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);
                                    //if (Message_DTP_new.To != "")
                                    //{
                                    //    if (Message_DTP_new.DeviceOS.ToUpper() == "ANDROID")
                                    //    {
                                    //        Message_DTP_new.Badge = varTotal;
                                    //        try
                                    //        {
                                    //            Message_DTP_new.OnlyData = true;
                                    //            new BL_Common.MobileApp().SendNotification_badge(Message_DTP_new);
                                    //        }
                                    //        catch (Exception)
                                    //        {
                                    //        }

                                    //        try
                                    //        {
                                    //            Message_DTP_new.OnlyData = false;
                                    //            new BL_Common.MobileApp().SendNotification_Message(Message_DTP_new);
                                    //        }
                                    //        catch (Exception)
                                    //        {
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        try
                                    //        {
                                    //            Message_DTP_new.Badge = varTotal;
                                    //            Message_DTP_new.OnlyData = false;
                                    //            new BL_Common.MobileApp().SendNotification_Message_IOS(Message_DTP_new);
                                    //        }
                                    //        catch (Exception)
                                    //        {
                                    //        }
                                    //    }
                                    //}
                                    //Activity


                                    // new BL_Common.Form_Common_Method().ChatEvent_OnFirebase("Query_Plus", "NewChatEvent_Event", varTransactionNo,
                                    //               Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "CommunicationCount", NewChatEvent);
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }
                    }
                }
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                    // break;
            }

        }
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Detail_Information(
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                    //Convert.ToInt32(ViewState["TicketRegisterID"])
                    Convert.ToInt32((!String.IsNullOrEmpty(ddlTicketNos.SelectedValue)) ? ddlTicketNos.SelectedValue : "0")
                    , Convert.ToInt32(ViewState["ReferenceID"]), 0,
                    ViewState["TicketNo"].ToString());
                //(ddlTicketNos.SelectedItem != null) ? Convert.ToString(ddlTicketNos.SelectedItem.Text) : string.Empty);
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["PP_TicketAttachments_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                ViewState["SetReadOnlyColumn_Attachment"] = true;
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
                    grdAttachments.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet);
                    grdAttachments.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        protected void grdAttachments_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdAttachments.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet);

            }
        }

        protected void grdAttachments_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttachments, (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;

            }
        }

        //protected void LinkButton1_Click(object sender, EventArgs e)
        //{
        //    SetImageAvailableNew();
        //}

        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            string ImpNo = Request.QueryString["ImpNo"].ToString();
            string FileName = ImpNo + "_" + System.DateTime.Now.ToString("hhmmss");

            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query_F"), "", "", (int)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, FileName);
            if (varResult == "")
            {
                SetImageAvailableNew();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                ajxmngr.Alert(varResult);
            }


        }
        private void SetImageAvailableNew()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query_F"));
            FileInfo[] args = dinfo.GetFiles();

            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Cases_Communication);
            int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }

            if (SQL_MyDataSet_Detail_Information != null)
            {
                string varFileName, varFileType;
                string varFileNameWithoutExtension;
                long varFileLength;
                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);

                    DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    byte[] varImageArray = new byte[varFileLength];
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query_F");
                        BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                        int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                        dr_NewRow["FileContent"] = varImageArray;
                        binReader.Close();
                    }
                    dr_NewRow["FileName"] = varFileNameWithoutExtension.ToUpper();
                    dr_NewRow["FileType"] = varFileType.ToUpper();
                    dr_NewRow["FileSize"] = varFileLength;
                    dr_NewRow["Edit"] = false;
                    dr_NewRow["Delete"] = false;
                    dr_NewRow["TicketFileID"] = 0;

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                }

                if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                {
                    for (int j = 0; j < args.Length; j++)
                    {
                        args[j].Delete();
                    }
                }
            }

            ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataBind();
            DownloadButtonpostback();
        }
        protected void imgbtnRemove_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];

            try
            {
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.RemoveAt(item.ItemIndex);
                    SQL_MyDataSet_Detail_Information.AcceptChanges();
                    ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAttachments.DataBind();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                    if (e.Item.OwnerGridID == grdAttachments.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdAttachments_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdAttachments.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAttachments.EditItems.Count != 0 || grdAttachments.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }


        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            int varID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Checklist_Information(
                    0, 0, Convert.ToInt32(ViewState["ReferenceID"]), 0,
                    //Convert.ToString(ViewState["TicketNo"]));
                    (ddlTicketNos.SelectedItem != null) ? Convert.ToString(ddlTicketNos.SelectedItem.Text) : string.Empty);
                ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;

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

        protected void grdChecklist_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdChecklist.DataSource = (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0];
            }
        }
        protected void grdChecklist_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdChecklist, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdChecklist);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //GridEditableItem item = (GridEditableItem)e.Item;
                //(item["ReasonID#"].Controls[0] as RadComboBox).Visible=false;
            }

        }

        #region Grid Events


        protected void grdChecklist_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            //Update_Into_Detail_DataSet();
            grdChecklist.Rebind();
            ViewState["Checklist_Detail_DataSet_Edit_Row"] = true;
        }

        protected void grdChecklist_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as System.Web.UI.WebControls.CheckBox).Parent.Parent as GridItem).Selected = (sender as System.Web.UI.WebControls.CheckBox).Checked;
        }

        protected void grdChecklist_ToggleSelectedState(object sender, EventArgs e)
        {

        }

        //New Added Code
        protected void grdChecklist_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Checklist_Detail_DataSet_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdChecklist.Items.Count; i++)
                {
                    grdChecklist.Items[i].Edit = true;
                }
                grdChecklist.Rebind();
                ViewState["Checklist_Detail_DataSet_Edit_Row"] = false;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_Checklist(int varID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdChecklist.DataSource = (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0];
                    grdChecklist.VirtualItemCount = (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdChecklist.DataBind();
                    ViewState["Checklist_Detail_DataSet_Edit_Row"] = true;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        #endregion

        #region Grid AttemptsDetailInfo

        protected void grdAttemptInfo_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAttemptInfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttemptInfo, (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdAttemptInfo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttemptInfo.DataSource = (ViewState["SQL_MyDataSet_Detail_Information"] as DataSet);
            }
        }

        protected void grdAttemptInfo_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Attempts(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {
                if ((grdAttemptInfo.Items[e.Item.ItemIndex]["ResponseID"].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                   && (e.CommandName == RadGrid.EditCommandName || e.CommandName == RadGrid.DeleteCommandName))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("You can not Edit or Delete Information once saved.");
                }
                else
                {
                    Update_Single_Row_In_Dataset_Attempts(e);
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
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
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdAttemptInfo.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAttemptInfo.EditItems.Count != 0 || grdAttemptInfo.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdAttemptInfo_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        protected void grdAttemptInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAttemptInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item["ChecklistRemark#"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item["ChecklistRemark#"].Controls[0] as TextBox).Rows = 3;

                if ((item["ResponseDate#"].Controls[0] as RadDatePicker).SelectedDate == null)
                {

                    (item["ResponseDate#"].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;

                }
                int statusID = Convert.ToInt32(ViewState["statusID"]);  //for status Close and Hold
                if (statusID == 7)
                {
                    (item[pconst_grdAttemptInfo_ReasonID].Controls[0] as RadComboBox).Enabled = true;
                   
                    grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName = pconst_grdAttemptInfo_ReasonID;
                }
                else
                {
                        ////if (grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName.Contains("#"))
                    //{

                        // grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName = [pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName.Remove(UniqueName.IndexOf("#"));
                        //grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName = grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName.Remove(grdAttemptInfo.MasterTableView.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName.IndexOf("#"));
                        grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_ReasonID].UniqueName = pconst_grdAttemptInfo_ReasonID_new;
                        (item["ReasonID"].Controls[0] as RadComboBox).Enabled = true;
                   // }
                }


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["ChecklistRemark#"].Controls[0] as TextBox), (item["AttemptID#"].Controls[0] as RadComboBox));

                for (int i = 0; i < (item[grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_AttemptID].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                {
                    if (i == 1 || i == 4)
                    {
                        (item[grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_AttemptID].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = true;

                    }
                    else
                    {
                        (item[grdAttemptInfo.Columns[pconst_grdAttemptInfo_ColIndex_AttemptID].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                    }

                }  //current
            }

        }

        protected void dsAttempt_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAttempt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Attempt, 1, true);
        }
        protected void dsReason_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReason, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_SoftwareSubComponent.PP_TQueryAnalyzer_CaseONHoldReason_Type_UDT,true);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReason, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Attempt, 1, true);
            // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReason, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.TM_QueryAnalyzer_CaseOnHoldReason);
        }
        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == "ResponseDate#")
                {
                    ajxmngr.Alert("Please Provide Query/Response Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "ResponseDate#");
                }
                if (varColumnUniqueName == "ChecklistRemark#")
                {
                    ajxmngr.Alert("Please Provide Query/Response");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "ChecklistRemark#");
                }
                if (varColumnUniqueName == "AttemptID#")
                {
                    ajxmngr.Alert("Please Select Communication Type");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "AttemptID#");
                }

                //int statusID = Convert.ToInt32(ViewState["statusID"]); //for status Close and Hold
                //if (statusID == 7)
                int statusID = Convert.ToInt32(ViewState["statusID"]); //for status Close and Hold
                if (statusID == 7)
                {
                    if (varColumnUniqueName == pconst_grdAttemptInfo_ReasonID)
                    {
                        ajxmngr.Alert("Please Select Reason Type");
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttemptInfo, varItemIndex, "ReasonID#");
                    }

                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void Update_Single_Row_In_Dataset_Attempts(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }
                   

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row["Delete"] = false;
                                DataSet_Row["ResponseID"] = 0;
                                DataSet_Row["Edit"] = false;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                                grdAttemptInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAttemptInfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttemptInfo.CurrentPageIndex * grdAttemptInfo.PageSize) + e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttemptInfo.CurrentPageIndex * grdAttemptInfo.PageSize) + e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttemptInfo.CurrentPageIndex * grdAttemptInfo.PageSize) + e.Item.ItemIndex]["Delete"].ToString()));
                    ViewState["SQL_MyDataSet_Detail_Information"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            pnlAddAttachement.Visible = !pnlAddAttachement.Visible;
        }

        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileType = "", strLength, strName;

            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Cases_Communication);

            int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
            if (ViewState["PP_TicketAttachments_DataSet"] != null)
            {
                byte[] varImage = null;
                varImage = ((ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent"] as byte[]);

                varFileType = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                strLength = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
                strName = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString();

                string varImageFile = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString();
                if (varFileType.ToUpper() == "GIF" ||
                    varFileType.ToUpper() == "PNG" ||
                    varFileType.ToUpper() == "JPG" ||
                    varFileType.ToUpper() == "JPEG")
                {
                    if (varImage != null)
                    {
                        Session["QueryImage"] = varImage;
                        Page page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFiles()", true);
                    }
                    else
                    {
                        ajxmngr.Alert("Preview Not Available");
                    }
                }
                else
                {
                    //ajxmngr.Alert("Preview Work in Progress");
                    //strName = strName + "." + varFileType;
                    //byte[] Buffer = null;
                    //Buffer = varImage;
                    //Response.Clear(); 
                    //Response.ClearHeaders();
                    //Response.ContentType = "application/octet-stream";
                    //Response.AddHeader("content-length", Convert.ToString(strLength));
                    //Response.AddHeader("content-disposition", "attachment; filename=" + Convert.ToString(strName));
                    //Response.BinaryWrite(Buffer);
                    //Response.Flush();
                    //Response.End();

                    if (varFileType.ToUpper() == "PDF")
                    {
                        if (varImage != null)
                        {
                            Session["PDFContent"] = null;
                            Session["PDFContent"] = varImage;
                            Page page = HttpContext.Current.CurrentHandler as Page;
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
                        }
                    }
                    if (varFileType.ToUpper() == "DOC" || varFileType.ToUpper() == "DOCX")
                    {
                        //ShowDocumentInBrowser(varImageFile);
                        if (varImage != null)
                        {
                            Session["WordContent"] = null;
                            Session["WordContent"] = varImageFile;
                            Page page = HttpContext.Current.CurrentHandler as Page;
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
                        }
                    }
                    if (varFileType.ToUpper() == "XLS" || varFileType.ToUpper() == "XLSX")
                    {
                        //ShowDocumentInBrowser(varImageFile);
                        if (varImage != null)
                        {
                            Session["ExcelContent"] = null;
                            Session["ExcelContent"] = varImageFile;
                            Page page = HttpContext.Current.CurrentHandler as Page;
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
                        }
                    }
                }
            }


        }

        //private void ShowDocumentInBrowser(string FileName)
        //{
        //    try
        //    {
        //        object missingType = Type.Missing;
        //        object readOnly = true;
        //        object isVisible = false;
        //        object documentFormat = 8;
        //        string randomName = DateTime.Now.Ticks.ToString();
        //        object htmlFilePath = Server.MapPath("~/Temp/") + randomName + ".htm";
        //        string directoryPath = Server.MapPath("~/Temp/") + randomName + "_files";
        //        object fileName = FileName.ToString();
        //        //Open the word document in background
        //        ApplicationClass applicationclass = new ApplicationClass();
        //        applicationclass.Documents.Open(ref fileName, ref missingType,
        //                                        ref readOnly,
        //                                        ref missingType, ref missingType, ref missingType,
        //                                        ref missingType, ref missingType, ref missingType,
        //                                        ref missingType, ref missingType, ref isVisible,
        //                                        ref missingType, ref missingType, ref missingType);
        //        applicationclass.Visible = false;
        //        Document document = applicationclass.ActiveDocument;

        //        //Save the word document as HTML file
        //        document.SaveAs(ref htmlFilePath, ref documentFormat, ref missingType,
        //                        ref missingType, ref missingType, ref missingType,
        //                        ref missingType, ref missingType, ref missingType,
        //                        ref missingType, ref missingType, ref missingType,
        //                        ref missingType, ref missingType, ref missingType,
        //                        ref missingType);

        //        //Close the word document
        //        document.Close(ref missingType, ref missingType, ref missingType);

        //        ////Delete the Uploaded Word File
        //        //File.Delete(Server.MapPath("~/Temp/") + Path.GetFileName(FileUpload1.PostedFile.FileName));

        //        //Read the Html File as Byte Array and Display it on browser
        //        byte[] bytes;
        //        using (FileStream fs = new FileStream(htmlFilePath.ToString(), FileMode.Open, FileAccess.Read))
        //        {
        //            BinaryReader reader = new BinaryReader(fs);
        //            bytes = reader.ReadBytes((int)fs.Length);
        //            fs.Close();
        //        }
        //        Response.BinaryWrite(bytes);
        //        Response.Flush();

        //        //Delete the Html File
        //        File.Delete(htmlFilePath.ToString());
        //        foreach (string file in Directory.GetFiles(directoryPath))
        //        {
        //            File.Delete(file);
        //        }
        //        Directory.Delete(directoryPath);
        //        Response.End();
        //    }
        //    catch (Exception ex) { }
        //}

        private void DownloadButtonpostback()
        {
            RadScriptManager scrpt = this.FindControl("RadScriptManager1") as RadScriptManager;
            for (int i = 0; i < grdAttachments.Items.Count; i++)
            {
                //scrpt.RegisterPostBackControl((LinkButton)grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview"));
            }

        }

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}
        private void SaveFilesToServer(DataSet AttachmentsDataSet)
        {
            //Get the Folder path
            string FolderPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Cases_Communication);

            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");

                string IMPNo = Request.QueryString["ImpNo"].ToString();

                FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/" + IMPNo + "/";
                if (!System.IO.Directory.Exists(FolderPath))
                {
                    System.IO.Directory.CreateDirectory(FolderPath);
                }

                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth, IMPNo);

                string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);

                AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("PhysicalFilePath", FolderPath));
                ViewState["PP_TicketAttachments_DataSet"] = AttachmentsDataSet;
                //Save files to server
                foreach (DataRow drow in AttachmentsDataSet.Tables[0].Rows)
                {
                    if (Convert.ToBoolean(drow["delete"]) == false && Convert.ToInt32(drow["TicketFileID"]) == 0)
                    {
                        string FileType = Convert.ToString(drow["FileType"]).ToUpper();
                        string FileName = Convert.ToString(drow["FileName"]).ToUpper();

                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            byte[] imageBytes = (byte[])drow["FileContent"];
                            if (imageBytes != null)
                            {
                                System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                                using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                                {
                                    if (FileType.ToUpper() == "GIF" ||
                                        FileType.ToUpper() == "PNG" ||
                                        FileType.ToUpper() == "JPG" ||
                                        FileType.ToUpper() == "JPEG")
                                    {
                                        if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                            format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                        if (FileType.ToUpper().Equals("PNG"))
                                            format = System.Drawing.Imaging.ImageFormat.Png;
                                        if (FileType.ToUpper().Equals("GIF"))
                                            format = System.Drawing.Imaging.ImageFormat.Gif;

                                        System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            img.Save(FolderPath + FileName + "." + FileType, format);
                                    }
                                    else
                                    {
                                        if (FileType.ToUpper().Equals("PDF"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            {
                                                byte[] wordContent = imageBytes;

                                                var tmpFile = FolderPath + FileName + "." + FileType;
                                                var tmpFileStream = File.OpenWrite(tmpFile);
                                                tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                                tmpFileStream.Close();
                                            }
                                        }
                                        if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("MP3") || FileType.ToUpper().Equals("WAV") || FileType.ToUpper().Equals("OGG") || FileType.ToUpper().Equals("3GPP") || FileType.ToUpper().Equals("3GP"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                    }
                                }

                            }
                        }
                        else
                        {
                            try
                            {
                                #region Cloud storage code...
                                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                //container.CreateIfNotExists();

                                string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query_F/" + FileName + "." + FileType);
                                string key = Path.GetFileName(fullpath);
                                new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);
                                //Delte temp file 
                                if (File.Exists(fullpath))
                                    File.Delete(fullpath);
                                #endregion
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                                lblMessage.Text = ex.Message;
                            }
                        }
                    }
                }

                DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query_F"));
                FileInfo[] args = dinfo.GetFiles();

                for (int j = 0; j < args.Length; j++)
                {
                    args[j].Delete();
                }
            }
        }
    }
}
