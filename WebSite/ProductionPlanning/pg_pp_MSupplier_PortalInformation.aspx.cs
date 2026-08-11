using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MSupplier_PortalInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MSupplier_Identification_Lang = 0;
        const byte pconstDataSet_Table_PP_MSupplier_IdentificationDetail = 0;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        //grdUserDetailDetail
        const string pconst_grdUserDetail_Edit = "Edit";
        const string pconst_grdUserDetail_Delete = "Delete";
        const string pconst_grdUserDetail_SupplierPortalID = "SupplierPortalID";
        const string pconst_grdUserDetail_SupplierID = "SupplierID";
        const string pconst_grdUserDetail_Description = "Description#";
        const string pconst_grdUserDetail_Password = "Password#";
        const string pconst_grdUserDetail_ConfirmPassword = "ConfirmPassword#";
        const string pconst_grdUserDetail_RoleID = "RoleID#";
        const string pconst_grdUserDetail_RoleCode = "RoleCode@";
        const string pconst_grdUserDetail_Role = "Role$";
        const string pconst_grdUserDetail_EmailID = "EmailID#";
        const string pconst_grdUserDetail_Deactivate = "Deactivate";
        const string pconst_grdUserDetail_Createdby = "Createdby";
        const string pconst_grdUserDetail_CreationDate = "CreationDate";
        const string pconst_grdUserDetail_ModifyBy = "ModifyBy";
        const string pconst_grdUserDetail_ModificationDate = "ModificationDate";

        const int pconst_grdUserDetail_ColIndex_Edit = 0;
        const int pconst_grdUserDetail_ColIndex_Delete = 1;
        const int pconst_grdUserDetail_ColIndex_SupplierPortalID = 2;
        const int pconst_grdUserDetail_ColIndex_SupplierID = 3;
        const int pconst_grdUserDetail_ColIndex_Description = 4;
        const int pconst_grdUserDetail_ColIndex_Password = 5;
        const int pconst_grdUserDetail_ColIndex_ConfirmPassword = 6;
        const int pconst_grdUserDetail_ColIndex_RoleID = 7;
        const int pconst_grdUserDetail_ColIndex_RoleCode = 8;
        const int pconst_grdUserDetail_ColIndex_Role = 9;
        const int pconst_grdUserDetail_ColIndex_EmailID = 10;
        const int pconst_grdUserDetail_ColIndex_Deactivate = 11;
        const int pconst_grdUserDetail_ColIndex_Createdby = 12;
        const int pconst_grdUserDetail_ColIndex_CreationDate = 13;
        const int pconst_grdUserDetail_ColIndex_ModifyBy = 14;
        const int pconst_grdUserDetail_ColIndex_ModificationDate = 15;


        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvSupplierCode.ErrorMessage = (ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdUserDetail.EditItems.Count != 0) || (grdUserDetail.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdUserDetail_RoleCode, pconst_grdUserDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdUserDetail,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdUserDetail_ColIndex_SupplierPortalID, pconst_grdUserDetail_ColIndex_Delete, false, pconst_grdUserDetail_ColIndex_Description, pconst_grdUserDetail_ColIndex_RoleID) == false)
                {
                   // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //new code
                for (int i = 0; i < grdUserDetail.Items.Count; i++)
                {
                    if (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) != false)
                    {
                        // UserName Space Validation
                        if ((Convert.ToInt32((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["SupplierPortalID"]) == 0) && (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                        {
                            if ((Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Description"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Description);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["SupplierPortalID"]) != 0) && (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Edit"]) == true))
                        {
                            if ((Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Description"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Description);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        // Password Space Validation
                        if ((Convert.ToInt32((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["SupplierPortalID"]) == 0) && (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                        {
                            if ((Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["SupplierPortalID"]) != 0) && (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Edit"]) == true))
                        {
                            if ((Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        // Password & Confirm Password Validation
                        if ((Convert.ToInt32((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["SupplierPortalID"]) == 0) && (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                        {
                            if (Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"]) != Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ConfirmPassword"]))
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["SupplierPortalID"]) != 0) && (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Edit"]) == true))
                        {
                            if (Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"]) != Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ConfirmPassword"]))
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }


                    }
                }


                //for (int i = 0; i < grdUserDetail.Items.Count; i++)
                //{
                //    if (Convert.ToBoolean((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) != false)
                //    {
                //        if (Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"]) != Convert.ToString((Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ConfirmPassword"]))
                //        {
                //            ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierID)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MSupplier_PortalInformation_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Portal_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, 0, varSupplierID);
                Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["PP_MSupplier_PortalInformation_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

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

        private void Set_Grid_Value_From_DataSet(int varSupplierID)
        {
            try
            {
                if (Search_Detail_Information(varSupplierID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdUserDetail);
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdLanguagesKnown);

                    grdUserDetail.DataSource = (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail];
                    grdUserDetail.VirtualItemCount = (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows.Count;
                    grdUserDetail.CurrentPageIndex = 0;
                    grdUserDetail.DataBind();

                    if (grdUserDetail.VirtualItemCount != 0)
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        lblMessage.Text = "";
                    }
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Portal_Info, hlnkHelp);

        }

        #endregion

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSupplierCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfSupplierID.Value = My_DataRow["ID"].ToString();
                txtSupplierCode.Text = My_DataRow["Code"].ToString();
                txtSupplier.Text = My_DataRow["Description"].ToString();
                if (hdfSupplierID.Value != "")
                {
                    ViewState["SupplierID"] = hdfSupplierID.Value;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]));
                }
                else
                {
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplier.Text = "";

                    ViewState["SupplierID"] = 0;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]));
                }
            }
            else
            {
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";

                ViewState["SupplierID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]));

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }

        #region Page_PreLoad

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] = null;
                Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = null;
                Session["PP_MSupplier_PortalInformation_Detail_DataSet_Original"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
            }
        }

        #endregion

        #region Page_Load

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Portal_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["SupplierID"] = Request.QueryString["ModuleID"];
                        hdfSupplierID.Value = Request.QueryString["ModuleID"];
                        txtSupplierCode.Text = Request.QueryString["Code"];
                        txtSupplier.Text = Request.QueryString["Description"]; ;                    
                    }
                    else
                    {
                        ViewState["SupplierID"] = 0;
                    }

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUserDetail, null);
                                        
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #endregion

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_ProductionPlanning.PP_MSupplier_PortalInformation_Insert((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Portal_Info,
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        objLogin_Information.LoginUserID, (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet));

                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        //$$$ If insert into dataset is sucessful

                        //$$$ If update suceesful then search for detail information again.
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value));
                        //Grid New Code
                        ViewState["ScreenInEditMode"] = true;
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                        //Clear_Page_Control();
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }
                }
                //$$$ If update into database is not sucessful
                catch
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #endregion

        #region btnDelete_Click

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
                    Sql_MyDataSet = (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet);

                    varError_Number = objWS_ProductionPlanning.PP_MSupplier_PortalInformation_Delete(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = Sql_MyDataSet;
                        txtSupplierCode.Text = "";
                        txtSupplier.Text = "";
                        hdfSupplierID.Value = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));
                        //$$$ If only one record was present and that was deleted suceessfully.
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();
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
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        #endregion

        #region btnRefresh_Click

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));
                Set_Operation_Button();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        protected void grdUserDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdUserDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdUserDetail, (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail], pconst_grdUserDetail_Edit, pconst_grdUserDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
        }
        protected void grdUserDetail_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdUserDetail.EditItems.Count != 0) || (grdUserDetail.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["SetReadOnlyColumn"] = true;
            grdUserDetail.Rebind();
        }
        protected void grdUserDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUserDetail.DataSource = (Session["PP_MSupplier_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail];
            }
        }
        protected void grdUserDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUserDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUserDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                // grid js code
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdUserDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdUserDetail_Description].Controls[0] as TextBox), (item[pconst_grdUserDetail_Deactivate].Controls[0] as CheckBox));
                ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(90);
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdUserDetail_Description + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdUserDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdUserDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtRoleCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUserDetail_RoleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUserDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox).TextChanged += new EventHandler(txtRoleCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUserDetail_Role.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUserDetail.ID);
                }
                RegularExpressionValidator valid = new RegularExpressionValidator();
                ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls).Add(valid);
                valid.ValidationExpression = BL_Common.Common.Const_Email_Validation_Pattern;
                valid.SetFocusOnError = true;
                valid.ValidationGroup = "SavingValidation1";
                //valid.ErrorMessage = "*";
                TextBox txt = ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox);
                txt.ID = "txtEmailID" + (e.Item as GridEditableItem).ItemIndex;
                valid.ControlToValidate = txt.ID;

                ValidationSummary b = new ValidationSummary();
                b.ValidationGroup = "SavingValidation1";
                b.ShowMessageBox = true;
                b.ShowSummary = false;
            }
        }

        protected void grdUserDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                //EmailValidation
                Page.Validate();
                if (!Page.IsValid)
                {
                    e.Canceled = true;                    
                    ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                }
                else
                {
                    Update_Single_Row_In_Dataset(e);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = null;
                Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = (Session["PP_MSupplier_PortalInformation_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdUserDetail.EditItems.Count != 0) || (grdUserDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MSupplier_PortalInformation_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {

                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].NewRow();

                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows[e.Item.ItemIndex];

                    }
                    if ((((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0]) as TextBox).Text != (((e.Item as GridEditableItem)[pconst_grdUserDetail_ConfirmPassword].Controls[0]) as TextBox).Text)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                        if (varCompulsary_Column_UniqueName != "")
                        {
                            Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                            e.Canceled = true;
                        }
                        else
                        {
                            if (e.Canceled == false) ///New added @@@@@@@@
                            {
                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    DataSet_Row[pconst_grdUserDetail_Delete] = false;
                                    DataSet_Row[pconst_grdUserDetail_SupplierPortalID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows.Add(DataSet_Row);
                                    Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                    grdUserDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows.Count;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdUserDetail_Edit] = true;
                                    Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                }

                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdUserDetail.Items.Count + " );", true);
                            }
                        }
                    }

                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MSupplier_PortalInformation_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdUserDetail.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows[(grdUserDetail.CurrentPageIndex * grdUserDetail.PageSize) + e.Item.ItemIndex][pconst_grdUserDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows[(grdUserDetail.CurrentPageIndex * grdUserDetail.PageSize) + e.Item.ItemIndex][pconst_grdUserDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSupplier_IdentificationDetail].Rows[(grdUserDetail.CurrentPageIndex * grdUserDetail.PageSize) + e.Item.ItemIndex][pconst_grdUserDetail_Delete].ToString()));
                    }
                    Session["PP_MSupplier_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdUserDetail_Description)
                {
                    ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, 0, pconst_grdUserDetail_Description);
                }

                if (varColumnUniqueName == pconst_grdUserDetail_RoleID)
                {
                    ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, 0, pconst_grdUserDetail_RoleCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, 0, pconst_grdUserDetail_Role);
                    }
                }

                if (varColumnUniqueName == pconst_grdUserDetail_Password)
                {
                    ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, 0, pconst_grdUserDetail_Password);
                }
                if (varColumnUniqueName == pconst_grdUserDetail_ConfirmPassword)
                {
                    ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, 0, pconst_grdUserDetail_ConfirmPassword);
                }
                if (varColumnUniqueName == pconst_grdUserDetail_EmailID)
                {
                    ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, 0, pconst_grdUserDetail_EmailID);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void txtRoleCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdUserDetail_RoleCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdUserDetail_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdUserDetail_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Portal_Info);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                                    {
                                        if (varSearchComponent_Grid[2] == grdUserDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUserDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdUserDetail_RoleCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserDetail_RoleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdUserDetail_Row"] = null;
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



        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUserDetail_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtRoleCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtRoleCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
