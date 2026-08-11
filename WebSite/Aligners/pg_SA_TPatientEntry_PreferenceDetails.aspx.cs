using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Aligners
{
    public partial class pg_SA_TPatientEntry_PreferenceDetails : System.Web.UI.Page
    {




        WS_DentaSoft.WS_Aligners objWS_Aligners;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    ViewState["Doctor"] = "";
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry_PreferenceDetails, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SA_TPatientEntry_PreferenceDetails_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Aligners, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode, txtPatientEntryCode.ID, imgPatientEntry.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                    {
                        Contact.Attributes.Add("style", "display:none");
                    }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(ViewState["SSCID"]));
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPatientEntryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPatientEntryID);
                                                varControlArrayList.Add(hdfPatientReferenceID);
                                                varControlArrayList.Add(txtPatientEntryCode);
                                                varControlArrayList.Add(txtPatient);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfBranchID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfDoctor);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfPatientEntryID.Value != "")
                                                {
                                                    img1.Enabled = true;
                                                    SearchPatientEntryPreferenceDetails();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);

                                                }
                                                else
                                                {
                                                    btnClear_Click(null, null);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                    }
                    break;
            }
        }





        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Aligners = new WS_DentaSoft.WS_Aligners();

                if ((Update_StatePatientEntryPreferenceDetails_Dataset() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        int varID = 0;

                        DataSet Sql_MyDataSet = new DataSet();
                        try
                        {


                            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                            BL_Common.PatientEntry_PreferenceDetailsDTO objPreferenceDetails = new BL_Common.PatientEntry_PreferenceDetailsDTO();

                            objPreferenceDetails.PatientID = Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value);
                            objPreferenceDetails.ReferenceID = Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value);
                            objPreferenceDetails.ImpressionUL = chkImpressionUL.Checked;
                            objPreferenceDetails.FullArch = chkFullArch.Checked;
                            objPreferenceDetails.Bite = chkBite.Checked;
                            objPreferenceDetails.ModuleUL = chkModelsUL.Checked;
                            objPreferenceDetails.ImpressionLower = chkImpressionLower.Checked;
                            objPreferenceDetails.ModelsLower = chkModelsLower.Checked;
                            objPreferenceDetails.FullArch_Qty = (txtFullArch.Text == "" ? "0" : txtFullArch.Text);
                            objPreferenceDetails.FinalImpU = chkFinalImpU.Checked;
                            objPreferenceDetails.FinalImpL = chkFinalImpL.Checked;
                            objPreferenceDetails.FrontOcclusionView = chkFrontOcclusionView.Checked;
                            objPreferenceDetails.RightOcclusionView = chkRightOcclusionView.Checked;
                            objPreferenceDetails.LeftOcclusionView = chkLeftOcclusionView.Checked;
                            objPreferenceDetails.UpperOcclusalView = chkUpperOcclusalView.Checked;
                            objPreferenceDetails.LowerOcclusalView = chkLowerOcclusalView.Checked;
                            objPreferenceDetails.FrontFaceNotSmiling = chkFrontFaceNotSmiling.Checked;
                            objPreferenceDetails.FrontFaceSmiling = chkFrontFaceSmiling.Checked;
                            objPreferenceDetails.ProfileNotSmiling = chkProfileNotSmiling.Checked;
                            objPreferenceDetails.ProfileSmiling = chkProfileSmiling.Checked;
                            objPreferenceDetails.threeFourthFaceSmiling = chk34thFaceSmiling.Checked;
                            objPreferenceDetails.OPG = chkOPG.Checked;
                            objPreferenceDetails.LatCeph = chkLatCeph.Checked;
                            objPreferenceDetails.CBCT = chkCBCT.Checked;
                            objPreferenceDetails.Anterior = chkAnterior.Checked;
                            objPreferenceDetails.FullArchOther = chkFullArchother.Checked;
                            objPreferenceDetails.LocalOutstation = rblistLocalOutstation.SelectedValue;
                            objPreferenceDetails.OutstationPatientDate = Convert.ToDateTime(dtpOutstationPatient.SelectedDate == null ? objLogin_Information.NullDate : dtpOutstationPatient.SelectedDate);
                            objPreferenceDetails.TentativePlan = txtTentativePlan.Text;
                            objPreferenceDetails.finalmodelupper = chkfinalmodelupper.Checked;
                            objPreferenceDetails.finalmodellower = chkfinalmodellower.Checked;
                            objPreferenceDetails.CreatedbyID = objLogin_Information.LoginUserID;
                            objPreferenceDetails.ModifyByID = objLogin_Information.LoginUserID;
                            objPreferenceDetails.Age = Convert.ToInt32(txtAge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAge.Text);

                            varID = objWS_Aligners.Save_PatientEntry_PreferenceDetails(objPreferenceDetails, 1);
                            if (varID == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");

                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);

                        }
                        finally
                        {
                            objWS_Aligners = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                //txtPatient.Text = "";
                //txtPatientEntryCode.Text = "";
                Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value);
                Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value);
                chkImpressionUL.Checked = false;
                chkFullArch.Checked = false;

                chkBite.Checked = false;
                chkModelsUL.Checked = false;
                chkImpressionLower.Checked = false;
                chkModelsLower.Checked = false;
                txtFullArch.Text = "";
                chkFinalImpU.Checked = false;
                chkFinalImpL.Checked = false;
                chkFrontOcclusionView.Checked = false;
                chkRightOcclusionView.Checked = false;
                chkLeftOcclusionView.Checked = false;
                chkUpperOcclusalView.Checked = false;
                chkLowerOcclusalView.Checked = false;
                chkFrontFaceNotSmiling.Checked = false;
                chkFrontFaceSmiling.Checked = false;
                chkProfileNotSmiling.Checked = false;
                chkProfileSmiling.Checked = false;
                chk34thFaceSmiling.Checked = false;
                chkOPG.Checked = false;
                chkLatCeph.Checked = false;
                chkCBCT.Checked = false;
                chkAnterior.Checked = false;
                chkFullArchother.Checked = false;
                //rblistLocalOutstation.SelectedValue = false;
                dtpOutstationPatient.SelectedDate = null;
                txtTentativePlan.Text = "";
                chkfinalmodelupper.Checked = false;
                chkfinalmodellower.Checked = false;

                rblistLocalOutstation.ClearSelection();
                rblistLocalOutstation_SelectedIndexChanged1(null, null);
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                txtAge.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }







        protected void imgPatientEntry_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatientEntryCode_TextChanged(sender, e);
        }

        protected void txtPatientEntryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Aligners, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode.Text.Trim(),
                false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatientEntryCode.ID, out My_DataRow, 0, objLogin_Information.LoginReferenceID, txtPatientEntryCode.Text.Trim(),
                objLogin_Information.NullDate, 1, objLogin_Information.LoginOrganizationUnitID);


            hdfPatientEntryID.Value = My_DataRow["ID"].ToString();
            hdfPatientReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPatientEntryCode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPatient.Text = My_DataRow["Patient"].ToString();
            hdfBranchID.Value = My_DataRow["BranchID"].ToString();
            hdfDoctor.Value = My_DataRow["Doctor"].ToString();

            if (hdfPatientEntryID.Value != "")
            {
                SearchPatientEntryPreferenceDetails();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);

            }
            else
            {
                btnClear_Click(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }
        protected void chkFullArch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFullArch.Checked)
            {
                txtFullArch.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFullArch);
            }
            else
            {
                txtFullArch.Visible = false;
                txtFullArch.Text = "";
            }

        }
        protected void rblistLocalOutstation_SelectedIndexChanged1(object sender, EventArgs e)
        {
            if (rblistLocalOutstation.SelectedValue == "Outstation Patient")
            {
                dtpOutstationPatient.Visible = true;
            }
            else
            {
                dtpOutstationPatient.Visible = false;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_StatePatientEntryPreferenceDetails_Dataset()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.PatientEntry_PreferenceDetailsDTO objPreferenceDetails = new BL_Common.PatientEntry_PreferenceDetailsDTO();

                objPreferenceDetails.PatientID = Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value);
                objPreferenceDetails.ReferenceID = Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value);
                objPreferenceDetails.ImpressionUL = chkImpressionUL.Checked;
                objPreferenceDetails.FullArch = chkFullArch.Checked;
                objPreferenceDetails.Bite = chkBite.Checked;
                objPreferenceDetails.ModuleUL = chkModelsUL.Checked;
                objPreferenceDetails.ImpressionLower = chkImpressionLower.Checked;
                objPreferenceDetails.ModelsLower = chkModelsLower.Checked;
                objPreferenceDetails.FullArch_Qty = (txtFullArch.Text == "" ? "0" : txtFullArch.Text);
                objPreferenceDetails.FinalImpU = chkFinalImpU.Checked;
                objPreferenceDetails.FinalImpL = chkFinalImpL.Checked;
                objPreferenceDetails.FrontOcclusionView = chkFrontOcclusionView.Checked;
                objPreferenceDetails.RightOcclusionView = chkRightOcclusionView.Checked;
                objPreferenceDetails.LeftOcclusionView = chkLeftOcclusionView.Checked;
                objPreferenceDetails.UpperOcclusalView = chkUpperOcclusalView.Checked;
                objPreferenceDetails.LowerOcclusalView = chkLowerOcclusalView.Checked;
                objPreferenceDetails.FrontFaceNotSmiling = chkFrontFaceNotSmiling.Checked;
                objPreferenceDetails.FrontFaceSmiling = chkFrontFaceSmiling.Checked;
                objPreferenceDetails.ProfileNotSmiling = chkProfileNotSmiling.Checked;
                objPreferenceDetails.ProfileSmiling = chkProfileSmiling.Checked;
                objPreferenceDetails.threeFourthFaceSmiling = chk34thFaceSmiling.Checked;
                objPreferenceDetails.OPG = chkOPG.Checked;
                objPreferenceDetails.LatCeph = chkLatCeph.Checked;
                objPreferenceDetails.CBCT = chkCBCT.Checked;
                objPreferenceDetails.Anterior = chkAnterior.Checked;
                objPreferenceDetails.FullArchOther = chkFullArchother.Checked;
                if (rblistLocalOutstation.SelectedValue != "")
                {
                    objPreferenceDetails.LocalOutstation = rblistLocalOutstation.SelectedValue;
                }
                objPreferenceDetails.OutstationPatientDate = Convert.ToDateTime(dtpOutstationPatient.SelectedDate == null ? objLogin_Information.NullDate : dtpOutstationPatient.SelectedDate);
                objPreferenceDetails.TentativePlan = txtTentativePlan.Text;
                objPreferenceDetails.finalmodelupper = chkfinalmodelupper.Checked;
                objPreferenceDetails.finalmodellower = chkfinalmodellower.Checked;
                objPreferenceDetails.CreatedbyID = objLogin_Information.LoginUserID;
                objPreferenceDetails.ModifyByID = objLogin_Information.LoginUserID;
                objPreferenceDetails.Age = Convert.ToInt32(txtAge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAge.Text);


                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return returnVal;
        }



        private void SearchPatientEntryPreferenceDetails()
        {
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.PatientEntry_PreferenceDetailsDTO objPreferenceDetails = new BL_Common.PatientEntry_PreferenceDetailsDTO();

            objPreferenceDetails.PatientID = Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value);
            objPreferenceDetails.ReferenceID = Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value);
            objPreferenceDetails.ImpressionUL = chkImpressionUL.Checked;
            objPreferenceDetails.FullArch = chkFullArch.Checked;
            objPreferenceDetails.Bite = chkBite.Checked;
            objPreferenceDetails.ModuleUL = chkModelsUL.Checked;
            objPreferenceDetails.ImpressionLower = chkImpressionLower.Checked;
            objPreferenceDetails.ModelsLower = chkModelsLower.Checked;
            objPreferenceDetails.FullArch_Qty = (txtFullArch.Text == "" ? "0" : txtFullArch.Text);
            objPreferenceDetails.FinalImpU = chkFinalImpU.Checked;
            objPreferenceDetails.FinalImpL = chkFinalImpL.Checked;
            objPreferenceDetails.FrontOcclusionView = chkFrontOcclusionView.Checked;
            objPreferenceDetails.RightOcclusionView = chkRightOcclusionView.Checked;
            objPreferenceDetails.LeftOcclusionView = chkLeftOcclusionView.Checked;
            objPreferenceDetails.UpperOcclusalView = chkUpperOcclusalView.Checked;
            objPreferenceDetails.LowerOcclusalView = chkLowerOcclusalView.Checked;
            objPreferenceDetails.FrontFaceNotSmiling = chkFrontFaceNotSmiling.Checked;
            objPreferenceDetails.FrontFaceSmiling = chkFrontFaceSmiling.Checked;
            objPreferenceDetails.ProfileNotSmiling = chkProfileNotSmiling.Checked;
            objPreferenceDetails.ProfileSmiling = chkProfileSmiling.Checked;
            objPreferenceDetails.threeFourthFaceSmiling = chk34thFaceSmiling.Checked;
            objPreferenceDetails.OPG = chkOPG.Checked;
            objPreferenceDetails.LatCeph = chkLatCeph.Checked;
            objPreferenceDetails.CBCT = chkCBCT.Checked;
            objPreferenceDetails.Anterior = chkAnterior.Checked;

            objPreferenceDetails.FullArchOther = chkFullArchother.Checked;
            objPreferenceDetails.LocalOutstation = rblistLocalOutstation.SelectedValue;

            objPreferenceDetails.TentativePlan = txtTentativePlan.Text;
            objPreferenceDetails.finalmodelupper = chkfinalmodelupper.Checked;
            objPreferenceDetails.finalmodellower = chkfinalmodellower.Checked;
            objPreferenceDetails.OutstationPatientDate = Convert.ToDateTime(dtpOutstationPatient.SelectedDate == null ? objLogin_Information.NullDate : dtpOutstationPatient.SelectedDate);
            objPreferenceDetails.CreatedbyID = objLogin_Information.LoginUserID;
            objPreferenceDetails.ModifyByID = objLogin_Information.LoginUserID;
            objPreferenceDetails.Age = Convert.ToInt32(txtAge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAge.Text);


            rblistLocalOutstation_SelectedIndexChanged1(null, null);
            bool isExist = false;
            isExist = (chkModelsUL.Checked || chkModelsLower.Checked ||
                                                //chkHalfArch.Checked ||
                                                chkFullArch.Checked //|| 
                                                                    //chkTTHalfArch.Checked ||
                                                                    //chkTTFullArch.Checked
                                               );

            if (isExist)
            {
                ViewState["CheckValidation"] = true;
            }
            else
            {
                ViewState["CheckValidation"] = false;
            }
            try
            {
                SearchResult = objWS_Aligners.Search_PatientEntry_PreferenceDetails(objPreferenceDetails, 2, out Sql_MyDataSet,
                                     out SQL_MyDataAdapter);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["SA_TPatientEntry_PreferenceDetails"] = Sql_MyDataSet;

                    Set_Control_Value_From_DataSet();
                }

                else
                {
                    btnClear_Click(null, null);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }

            finally
            {
                objWS_Aligners = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        private void Set_Control_Value_From_DataSet()
        {

            objWS_Aligners = new WS_DentaSoft.WS_Aligners();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                hdfPatientEntryID.Value = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["PatientID"].ToString();
                hdfPatientReferenceID.Value = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ReferenceID"].ToString();
                chkImpressionUL.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ImpressionUL"];
                chkBite.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["Bite"];
                chkModelsUL.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ModuleUL"];
                chkImpressionLower.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ImpressionLower"];
                chkModelsLower.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ModelsLower"];
                chkFullArch.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FullArch"];
                txtFullArch.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FullArch_Qty"].ToString();
                chkFinalImpU.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FinalImpU"];
                chkFinalImpL.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FinalImpL"];
                chkFrontOcclusionView.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FrontOcclusionView"];
                chkRightOcclusionView.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["RightOcclusionView"];
                chkLeftOcclusionView.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["LeftOcclusionView"];
                chkUpperOcclusalView.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["UpperOcclusalView"];
                chkLowerOcclusalView.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["LowerOcclusalView"];
                chkFrontFaceNotSmiling.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FrontFaceNotSmiling"];
                chkFrontFaceSmiling.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FrontFaceSmiling"];
                chkProfileNotSmiling.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ProfileNotSmiling"];
                chkProfileSmiling.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ProfileSmiling"];
                chk34thFaceSmiling.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["threeFourthFaceSmiling"];
                chkOPG.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["OPG"];
                chkLatCeph.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["LatCeph"];
                chkCBCT.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["CBCT"];
                chkAnterior.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["Anterior"];
                chkFullArchother.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["FullArchOther"];
                rblistLocalOutstation.SelectedValue = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["LocalOutstation"].ToString();
                //if ((Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["OutstationPatientDate"] == DBNull.Value || Convert.ToDateTime((Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["OutstationPatientDate"] == objLogin_Information.NullDate))
                if ((Convert.ToDateTime((Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["OutstationPatientDate"]) == objLogin_Information.NullDate))
                {
                    dtpOutstationPatient.SelectedDate = null;
                }
                else
                {

                    dtpOutstationPatient.SelectedDate = Convert.ToDateTime((Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["OutstationPatientDate"]);
                }
                //dtpOutstationPatient.SelectedDate = Convert.ToDateTime((Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["OutstationPatient"].ToString());
                txtTentativePlan.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["TentativePlan"].ToString();
                chkfinalmodelupper.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["finalmodelupper"];
                chkfinalmodellower.Checked = (bool)(Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["finalmodellower"];
                lblCreatedBy.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["Createdby"].ToString();
                lblCreationDate.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["ModificationDate"].ToString();
                txtAge.Text = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet).Tables[0].Rows[0]["Age"].ToString();

                rblistLocalOutstation_SelectedIndexChanged1(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);


            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objWS_Aligners = null;
            }
        }




        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["SA_TPatientEntry_PreferenceDetails"] as DataSet);
                Sql_MyDataSet.Tables[0].Rows[0]["PatientID"] = hdfPatientEntryID.Value;
                Sql_MyDataSet.Tables[0].Rows[0]["ReferenceID"] = hdfPatientReferenceID.Value;
                Sql_MyDataSet.Tables[0].Rows[0]["FullArch_Qty"] = txtFullArch.Text.Trim();

                Sql_MyDataSet.Tables[0].Rows[0]["ImpressionUL"] = chkImpressionUL.Checked;

                if (dtpOutstationPatient.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[0].Rows[0]["OutstationPatientDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[0].Rows[0]["OutstationPatientDate"] = dtpOutstationPatient.SelectedDate;
                }
                Sql_MyDataSet.Tables[0].Rows[0]["ImpressionUL"] = chkImpressionUL.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FullArch"] = chkFullArch.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FullArch_Qty"] = txtFullArch;
                Sql_MyDataSet.Tables[0].Rows[0]["Bite"] = chkBite.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["ModuleUL"] = chkModelsUL.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["ImpressionLower"] = chkImpressionLower.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["ModelsLower"] = chkModelsLower.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FinalImpU"] = chkFinalImpU.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FinalImpL"] = chkFinalImpL.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FrontOcclusionView"] = chkFrontOcclusionView.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["RightOcclusionView"] = chkRightOcclusionView.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["LeftOcclusionView"] = chkLeftOcclusionView.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["UpperOcclusalView"] = chkUpperOcclusalView.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["LowerOcclusalView"] = chkLowerOcclusalView.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FrontFaceNotSmiling"] = chkFrontFaceNotSmiling.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FrontFaceSmiling"] = chkFrontFaceSmiling.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["ProfileNotSmiling"] = chkProfileNotSmiling.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["ProfileSmiling"] = chkProfileSmiling.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["threeFourthFaceSmiling"] = chk34thFaceSmiling.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["OPG"] = chkOPG.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["LatCeph"] = chkLatCeph.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["CBCT"] = chkCBCT.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["Anterior"] = chkAnterior.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["FullArchOther"] = chkFullArchother.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["LocalOutstation"] = rblistLocalOutstation.SelectedValue;
                Sql_MyDataSet.Tables[0].Rows[0]["TentativePlan"] = txtTentativePlan.Text;
                Sql_MyDataSet.Tables[0].Rows[0]["finalmodelupper"] = chkfinalmodelupper.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["finalmodellower"] = chkfinalmodellower.Checked;
                Sql_MyDataSet.Tables[0].Rows[0]["Age"] = txtAge.Text;


                Sql_MyDataSet.AcceptChanges();
                Session["SA_TPatientEntry_PreferenceDetails"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                if (hdfPatientEntryID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Patient ID.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (rblistLocalOutstation.SelectedValue == "")
                {
                    ajxmngr.Alert("Please select Patient Locality.");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rblistLocalOutstation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (rblistLocalOutstation.SelectedValue == "Outstation Patient" && dtpOutstationPatient.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select Patient Availability Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOutstationPatient);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtPatientEntryCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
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


        protected void img1_Click(object sender, EventArgs e)
        {
            if (txtPatientEntryCode.Text == "")
            {
                ajxmngr.Alert("Please provide Patient ID .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }

            lblDoctorOffice.Text = "Doctor : " + hdfDoctor.Value;

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                   BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                   BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                   1, Convert.ToInt32(hdfBranchID.Value), 0, false, true, false, true);
            ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                   BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                   BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                   1, Convert.ToInt32(hdfBranchID.Value), 0, false, true, false, true);
            ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
            Search_Detail_Information_For_ClassInformation();
            tltpDataOffice.Show();
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                Convert.ToInt32(hdfBranchID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.DataBind();

                grdAddressInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.DataBind();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "display", "DisplayPrintButtons();", true);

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
    }
}