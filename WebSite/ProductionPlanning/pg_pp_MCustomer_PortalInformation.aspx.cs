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
using System.Net.Mail;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer_PortalInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer_Identification_Lang = 0;
        const byte pconstDataSet_Table_PP_MCustomer_IdentificationDetail = 0;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        //grdUserDetailDetail
        const string pconst_grdUserDetail_Edit = "Edit";
        const string pconst_grdUserDetail_Delete = "Delete";
        const string pconst_grdUserDetail_CustomerPortalID = "CustomerPortalID";
        const string pconst_grdUserDetail_CustomerID = "CustomerID";
        const string pconst_grdUserDetail_Description = "Description#";
        const string pconst_grdUserDetail_Password = "Password#";
        const string pconst_grdUserDetail_ConfirmPassword = "ConfirmPassword#";
        const string pconst_grdUserDetail_DisplayName = "DisplayName#";
        const string pconst_grdUserDetail_MobileNo = "MobileNo";
        const string pconst_grdUserDetail_RoleID = "RoleID#";
        const string pconst_grdUserDetail_RoleCode = "RoleCode@";
        const string pconst_grdUserDetail_Role = "Role$";
        const string pconst_grdUserDetail_Correct = "Correct";
        const string pconst_grdUserDetail_EmailID = "EmailID#";
        const string pconst_grdUserDetail_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdUserDetail_Language = "Language#";
        const string pconst_grdUserDetail_Deactivate = "Deactivate";
        const string pconst_grdUserDetail_Createdby = "Createdby";
        const string pconst_grdUserDetail_CreationDate = "CreationDate";
        const string pconst_grdUserDetail_ModifyBy = "ModifyBy";
        const string pconst_grdUserDetail_ModificationDate = "ModificationDate";

        const int pconst_grdUserDetail_ColIndex_Edit = 0;
        const int pconst_grdUserDetail_ColIndex_Delete = 1;
        const int pconst_grdUserDetail_ColIndex_CustomerPortalID = 2;
        const int pconst_grdUserDetail_ColIndex_CustomerID = 3;
        const int pconst_grdUserDetail_ColIndex_Description = 4;
        const int pconst_grdUserDetail_ColIndex_Password = 5;
        const int pconst_grdUserDetail_ColIndex_Correct = 6;
        const int pconst_grdUserDetail_ColIndex_ConfirmPassword = 7;
        const int pconst_grdUserDetail_ColIndex_RoleID = 8;
        const int pconst_grdUserDetail_ColIndex_RoleCode = 9;
        const int pconst_grdUserDetail_ColIndex_Role = 10;
        const int pconst_grdUserDetail_ColIndex_EmailID = 11;
        const int pconst_grdUserDetail_ColIndex_OrganizationUnitID = 12;
        const int pconst_grdUserDetail_ColIndex_Language = 13;
        const int pconst_grdUserDetail_ColIndex_Deactivate = 14;
        const int pconst_grdUserDetail_ColIndex_Createdby = 15;
        const int pconst_grdUserDetail_ColIndex_CreationDate = 16;
        const int pconst_grdUserDetail_ColIndex_ModifyBy = 17;
        const int pconst_grdUserDetail_ColIndex_ModificationDate = 18;


        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCustomerCode.ErrorMessage = (ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdUserDetail_RoleCode, pconst_grdUserDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdUserDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdUserDetail_ColIndex_CustomerPortalID, pconst_grdUserDetail_ColIndex_Delete, false, pconst_grdUserDetail_ColIndex_Description, pconst_grdUserDetail_ColIndex_RoleID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                //new code
                for (int i = 0; i < grdUserDetail.Items.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) != false)
                    {
                        // UserName Space Validation
                        if ((Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                        {
                            if ((Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Description"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Description);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]) != 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Edit"]) == true))
                        {
                            if ((Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Description"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Description);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        // Password Space Validation
                        if ((Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                        {
                            if ((Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]) != 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Edit"]) == true))
                        {
                            if ((Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"])).Contains(" ") == true)
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        // Password & Confirm Password Validation
                        if ((Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                        {
                            if (Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"]) != Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ConfirmPassword"]))
                            {
                                ajxmngr.Alert((ViewState["PP_MSupplier_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]) != 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Edit"]) == true))
                        {
                            if (Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"]) != Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ConfirmPassword"]))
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
                //    if (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) != false)
                //    {
                //        if (Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Password"]) != Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ConfirmPassword"]))
                //        {
                //            ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Password);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_PortalInformation_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, 0, varCustomerID);
                ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["PP_MCustomer_PortalInformation_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varCustomerID)
        {
            try
            {
                if (Search_Detail_Information(varCustomerID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdUserDetail);

                    grdUserDetail.DataSource = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail];
                    grdUserDetail.VirtualItemCount = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].Rows.Count;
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
                    Session[BL_Common.Common.Const_CustomerPortal_Branch] = null;
                    Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] = null;
                }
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, hlnkHelp);
        }

        #endregion

        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                if (hdfCustomerID.Value != "")
                {
                    ViewState["CustomerID"] = hdfCustomerID.Value;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                }
                else
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";

                    ViewState["CustomerID"] = 0;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                }
            }
            else
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                ViewState["CustomerID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        hdfCustomerID.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Request.QueryString["Code"];
                        txtCustomer.Text = Request.QueryString["Description"];
                    }
                    else
                    {
                        ViewState["CustomerID"] = 0;
                    }

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUserDetail, null);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                catch (Exception ex)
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


        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SendNewUserCreationMailToUser
        (
           DataSet MyDataSet_PortalInformation_Detail
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            for (int i = 0; i < MyDataSet_PortalInformation_Detail.Tables[0].Rows.Count; i++)
            {
                if ((Convert.ToInt32(MyDataSet_PortalInformation_Detail.Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                {
                    //SmtpClient smtpClient = new SmtpClient();
                    //MailMessage message = new MailMessage();
                    string ToEmailID = MyDataSet_PortalInformation_Detail.Tables[0].Rows[i][pconst_grdUserDetail_EmailID.Remove(pconst_grdUserDetail_EmailID.Length - 1)].ToString();
                    //MailMessage mMailMessage = new MailMessage();
                    //mMailMessage.From = new MailAddress(objLogin_Information.LaxmiDentalEmailID);
                    //mMailMessage.To.Add(new MailAddress(ToEmailID));
                    //mMailMessage.IsBodyHtml = true;
                    string varBody = "";

                    //mMailMessage.Subject = (ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();

                    string varPortalURL = "", varRegards = "", varWelcomeMsg = "", varCSRNo = "";
                    varRegards = "<tr><td> Illusion Dental </td></tr></table>";

                    varWelcomeMsg = "<tr><td style='font-weight:bold;'>WELCOME to Illusion Dental App Program.</td></tr>";
                    if (objLogin_Information.LoginCompany == "Laxmi Dental Exports Pvt. Ltd.")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else if (objLogin_Information.LoginCompany == "Laxmi Dental Lab USA Inc")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else if (objLogin_Information.LoginCompany == "Illusion")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                    }
                    else if (objLogin_Information.LoginCompany == "Solitaire Smile Dental Studio LLC")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion Dental App from your app store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }

                    varBody = "<table><tr><td>Dear " + MyDataSet_PortalInformation_Detail.Tables[0].Rows[i][pconst_grdUserDetail_DisplayName.Remove(pconst_grdUserDetail_DisplayName.Length - 1)].ToString() + ", </td></tr>" +
                      "<tr><td><br/></td></tr>                 " +
                      //"<tr><td style='font-weight:bold;'>WELCOME to Laxmi Dental Online Program.</td></tr>" +
                      varWelcomeMsg +
                      "<tr><td>Tracking your or to access your account just got easier!</td></tr>" +
                      "<tr><td><br/></td></tr>                 " +
                      "<tr><td style='font-weight:bold;'>Below is the info for getting started with the new Illusion App:</td></tr>                 " +
                      //"<tr><td> <a href='http://customerportal.laxmidental.com' 'target=_blank' >1. Click at: customerportal.laxmidental.com</a></td></tr>" +
                      varPortalURL +                     

                      "<tr><td>2. Enter User Id: " + MyDataSet_PortalInformation_Detail.Tables[0].Rows[i][pconst_grdUserDetail_Description.Remove(pconst_grdUserDetail_Description.Length - 1)].ToString() + " and Password: " + MyDataSet_PortalInformation_Detail.Tables[0].Rows[i][pconst_grdUserDetail_Password.Remove(pconst_grdUserDetail_Password.Length - 1)].ToString() + "  and click on Login</td></tr>                 " +
                      "<tr><td>3. Once you get the access, please change the password. You are now ready to start.</td></tr>                 " +
                     
                      "<tr><td><br/></td></tr>                 " +
                        "<tr><td>If you have any other questions, please call customer service: " + varCSRNo + "</td></tr>                 " +
                          "<tr><td>We look forward to working for you.</td></tr>                 " +
                          "<tr><td><br/></td></tr>                 " +
                            "<tr><td>Sincerely,</td></tr>                 " +
                             //"<tr><td>Laxmi Dental</td></tr></table>";
                             varRegards;




                    //mMailMessage.Body = varBody;

                    //mMailMessage.Priority = MailPriority.Normal;
                    //SmtpClient mSmtpClient = new SmtpClient();
                    //mSmtpClient.Credentials = new System.Net.NetworkCredential(objLogin_Information.LaxmiDentalEmailID, objLogin_Information.Password);
                    //if (System.Configuration.ConfigurationManager.AppSettings["Port"] != null)
                    //{
                    //    mSmtpClient.Port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Port"]);
                    //}
                    //if (System.Configuration.ConfigurationManager.AppSettings["Host"] != null)
                    //{
                    //    mSmtpClient.Host = System.Configuration.ConfigurationManager.AppSettings["Host"];
                    //}
                    //mSmtpClient.EnableSsl = true;

                    //mSmtpClient.Timeout = 0;
                    //mSmtpClient.Send(mMailMessage);

                    //  code to enter email transactions



                    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                    objEmailTransactionDTO.EmailAttachmentsID = Guid.Empty;
                    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                    objEmailTransactionDTO.EmailCC = ToEmailID;
                    objEmailTransactionDTO.EmailBcc = "";
                    //objEmailTransactionDTO.EmailTo = ToEmailID;
                    objEmailTransactionDTO.Subject = (ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(); ;
                    objEmailTransactionDTO.MessageText = varBody;
                    objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
                    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                    objEmailTransactionDTO.EmailTypeID = 6; // Portal Login Mail
                    objEmailTransactionDTO.SituationCode = 3061; // customer portal info
                    objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                    objEmailTransactionDTO.SituationDescription = "Portal Login";
                    objEmailTransactionDTO.TransactionNumber = txtCustomerCode.Text.Trim();
                    objEmailTransactionDTO.CustomerID = Convert.ToInt32(hdfCustomerID.Value);
                    objEmailTransactionDTO.BranchID = 0;
                    objEmailTransactionDTO.JobEntryNo = Convert.ToString("");
                    objEmailTransactionDTO.DoctorID = Convert.ToInt32(0);

                    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }



        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    //Neha
                    for (int i = 0; i < (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        Sql_MyDataSet = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet);
                        int varTotalCount = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                        string varUserName = Convert.ToString((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Description"]);
                        int CustomerPortalID = Convert.ToInt32((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]);
                        int varOffice = 0;
                        int varDoctor = 0;
                        if ((Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet) != null && (Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet).Tables.Contains(i.ToString()))
                        {
                            varOffice = (Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet) == null ? 0 : (Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet).Tables[i.ToString()].Select("Select = true").Length;

                            if ((Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet) != null)
                            {
                                for (int j = 0; j < (Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet).Tables.Count; j++)
                                {
                                    if (varDoctor == 0)
                                    {
                                        varDoctor = (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet) == null ? 0 : (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables[j].Select("Select = true").Length;
                                    }
                                }
                            }
                        }
                        if (CustomerPortalID == 0)
                        {
                            if (varOffice == 0 || varDoctor == 0)
                            {
                                ajxmngr.Alert("Please select atleast one Office and/or one Doctor.");
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Description);
                                return;
                            }
                        }
                        //Check if UserName already exists or not
                        if (objWS_ProductionPlanning.PP_MCustomer_PortalInformation_Check_UserNameExist(varUserName, CustomerPortalID) == true)
                        {
                            ajxmngr.Alert("Provided User Name already exists.");
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, i, pconst_grdUserDetail_Description);
                            return;
                        }
                    }

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_ProductionPlanning.PP_MCustomer_PortalInformation_Insert((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info,
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        objLogin_Information.LoginUserID, (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet),
                        ((Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet) == null ? null : (Session[BL_Common.Common.Const_CustomerPortal_Branch] as DataSet).Copy()),
                        ((Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet) == null ? null : (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Copy()));


                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        //$$$ If insert into dataset is sucessful

                        //$$$ If update suceesful then search for detail information again.

                        SendNewUserCreationMailToUser((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet));


                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value));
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
                    Sql_MyDataSet = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet);

                    varError_Number = objWS_ProductionPlanning.PP_MCustomer_PortalInformation_Delete(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = Sql_MyDataSet;
                        txtCustomerCode.Text = "";
                        txtCustomer.Text = "";
                        hdfCustomerID.Value = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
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
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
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
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdUserDetail, (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail], pconst_grdUserDetail_Edit, pconst_grdUserDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
        }

        protected void grdUserDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUserDetail.DataSource = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail];
            }
        }
        protected void grdUserDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUserDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUserDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //emailvalidation
                ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(90);

                // grid js code
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdUserDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdUserDetail_Description].Controls[0] as TextBox), (item[pconst_grdUserDetail_Deactivate].Controls[0] as CheckBox));
                ViewState["RowIndex"] = grdUserDetail.Items.Count;


                //RadToolTip r= new RadToolTip();
                //r.Width = 350;
                //r.Height = 100;
                //r.ShowEvent = ToolTipShowEvent.OnMouseOver;
                //r.TargetControlID = ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("imgbtnPasswordHelp") as ImageButton).ID;
                //r.ManualClose = false;
                //r.ContentScrolling = ToolTipScrolling.None;
                //r.IsClientID = false;


                // (((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0]) as TextBox).TextMode = TextBoxMode.Password;
                // (((e.Item as GridEditableItem)[pconst_grdUserDetail_ConfirmPassword].Controls[0]) as TextBox).TextMode = TextBoxMode.Password;
                //if (Convert.ToInt32(((e.Item as GridEditableItem)[pconst_grdUserDetail_CustomerPortalID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e.Item as GridEditableItem)[pconst_grdUserDetail_CustomerPortalID].Controls[0] as RadNumericTextBox).Text) == 0)
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("imgbtnCorrect") as ImageButton).ImageUrl = "../Image/Wrong.JPG";
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("imgbtnCorrect") as ImageButton).ImageUrl = "../Image/Right.jpg";
                //}

                // System.Text.RegularExpressions.Regex regExPassword = new System.Text.RegularExpressions.Regex(BL_Common.Common.Const_Password_Validation_Pattern);
                if (((((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0]) as TextBox).Text.Length) < BL_Common.Common.Const_Password_length)
                {
                    ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("imgbtnCorrect") as ImageButton).ImageUrl = "../Image/Wrong.JPG";
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("imgbtnCorrect") as ImageButton).ImageUrl = "../Image/Right.jpg";
                }

                (item[pconst_grdUserDetail_MobileNo].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                (item[pconst_grdUserDetail_MobileNo].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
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
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUserDetail_RoleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUserDetail.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0] as TextBox).TextChanged += new EventHandler(txtPassword_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmailID_TextChanged);


                RegularExpressionValidator valid = ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("revEmail") as RegularExpressionValidator);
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

                //RegularExpressionValidator validPassword = ((e.Item as GridEditableItem)[pconst_grdUserDetail_Correct].FindControl("revPassword") as RegularExpressionValidator);
                //((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls).Add(validPassword);
                //validPassword.ValidationExpression = BL_Common.Common.Const_Password_Validation_Pattern;
                //validPassword.SetFocusOnError = true;
                //validPassword.ValidationGroup = "SavingValidation1";
                //TextBox txtPassword = ((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0] as TextBox);
                //txtPassword.ID = "txtPasswordID" + (e.Item as GridEditableItem).ItemIndex;
                //validPassword.ControlToValidate = txtPassword.ID;

                //ValidationSummary vSummary = new ValidationSummary();
                //vSummary.ValidationGroup = "SavingValidation1";
                //vSummary.ShowMessageBox = true;
                //vSummary.ShowSummary = false;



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
                //Page.Validate();
                //if (!Page.IsValid)
                //{
                //    e.Canceled = true;
                //    ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //}
                //else
                //{
                Update_Single_Row_In_Dataset(e);
                // }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = null;
                ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = (ViewState["PP_MCustomer_PortalInformation_Detail_DataSet_Original"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].NewRow();
                    }

                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex];
                    }

                    System.Text.RegularExpressions.Regex regExCode = new System.Text.RegularExpressions.Regex(BL_Common.Common.Const_BlockSpecialChar_Pattern);

                    if (regExCode.IsMatch((((e.Item as GridEditableItem)[pconst_grdUserDetail_Description].Controls[0]) as TextBox).Text) == false)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert("Special Characters not allowed");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdUserDetail_Description].Controls[0] as TextBox));
                        return;
                    }

                    if (((((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0]) as TextBox).Text.Length) < BL_Common.Common.Const_Password_length)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0] as TextBox));
                        return;
                    }



                    System.Text.RegularExpressions.Regex regExEmail = new System.Text.RegularExpressions.Regex(BL_Common.Common.Const_Email_Validation_Pattern);
                    if (regExEmail.IsMatch((((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0]) as TextBox).Text) == false)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox));
                        return;
                    }


                    if ((((e.Item as GridEditableItem)[pconst_grdUserDetail_Password].Controls[0]) as TextBox).Text != (((e.Item as GridEditableItem)[pconst_grdUserDetail_ConfirmPassword].Controls[0]) as TextBox).Text)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdUserDetail_ConfirmPassword].Controls[0] as TextBox));
                        return;
                    }
                    else
                    {

                        BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                        if (varCompulsary_Column_UniqueName != "")
                        {
                            Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            e.Canceled = true;
                        }
                        else
                        {
                            if (e.Canceled == false) ///New added @@@@@@@@
                            {
                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    DataSet_Row[pconst_grdUserDetail_Delete] = false;
                                    DataSet_Row[pconst_grdUserDetail_CustomerPortalID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].Rows.Add(DataSet_Row);
                                    ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdUserDetail_Edit] = true;
                                    ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                }
                                DataSet_Row["OrganizationUnit"] = ((e.Item as GridEditableItem)[pconst_grdUserDetail_OrganizationUnitID].Controls[0] as RadComboBox).SelectedItem.Text;

                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdUserDetail.Items.Count + " );", true);
                            }
                        }
                    }

                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdUserDetail.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdUserDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdUserDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdUserDetail_Delete].ToString()));
                    }
                    ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);

                
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdUserDetail_Description)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_Description);
                }

                if (varColumnUniqueName == pconst_grdUserDetail_RoleID)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_RoleCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_Role);
                    }
                }

                if (varColumnUniqueName == pconst_grdUserDetail_Password)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_Password);
                }
                if (varColumnUniqueName == pconst_grdUserDetail_ConfirmPassword)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_ConfirmPassword);
                }
                if (varColumnUniqueName == pconst_grdUserDetail_DisplayName)
                {
                    ajxmngr.Alert("Please Provide Display Name.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_DisplayName);
                }

                if (varColumnUniqueName == pconst_grdUserDetail_EmailID)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_PortalInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_EmailID);
                }
                if (varColumnUniqueName == pconst_grdUserDetail_OrganizationUnitID)
                {
                    ajxmngr.Alert("Please Select OrganizationUnit");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_OrganizationUnitID);
                }
                if (varColumnUniqueName == pconst_grdUserDetail_Language)
                {
                    ajxmngr.Alert("Please Select Language");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdUserDetail, varItemIndex, pconst_grdUserDetail_Language);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        protected void txtPassword_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((sender as TextBox).Text.Length >= BL_Common.Common.Const_Password_length)
            {
                (varGridEditableItem[pconst_grdUserDetail_Correct].FindControl("imgbtnCorrect") as ImageButton).ImageUrl = "../Image/Right.jpg";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_ConfirmPassword].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdUserDetail_Correct].FindControl("imgbtnCorrect") as ImageButton).ImageUrl = "../Image/Wrong.JPG";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
        }

        protected void txtRoleCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdUserDetail_RoleCode.ToString()), out My_DataRow,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole,
             objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "",
            (sender as TextBox).Text.ToString().Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Customer_User), true);
            (varGridEditableItem[pconst_grdUserDetail_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdUserDetail_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdUserDetail_RoleID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_EmailID].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_Role].Controls[0] as TextBox));
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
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

                                                if (((e1.Item as GridEditableItem)[pconst_grdUserDetail_RoleID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserDetail_EmailID].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserDetail_RoleCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserDetail_Role].Controls[0] as TextBox));
                                                    }
                                                }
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

        protected void lnkbtnAssignBranch_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varCustomerPortalID, varCustomerID;
            string varCustomerCode, varCustomer;
            varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
            varCustomerCode = txtCustomerCode.Text.Trim();
            varCustomer = txtCustomer.Text.Trim();
            varCustomerPortalID = Convert.ToInt32((item[pconst_grdUserDetail_CustomerPortalID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdUserDetail_CustomerPortalID].Controls[0] as RadNumericTextBox).Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CustomerBranchWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + varCustomerPortalID + "," + varCustomerID + ",'" + Server.UrlEncode(varCustomerCode).Replace("'", "\\'") + "','" + Server.UrlEncode(varCustomer).Replace("'", "\\'") + "')", true);

        }
        protected void dsOrganizationUnit_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.OrganizationLanguageID,
                 objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
        }


        protected void dsLanguage_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsLanguage, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, true);
        }

        protected void txtEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] values = (varGridEditableItem[pconst_grdUserDetail_EmailID].Controls[0] as TextBox).Text.Trim().Split(',');
            if (values == null || values.Length == 0 || values[0] == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_EmailID].Controls[0] as TextBox));
                ajxmngr.Alert("Please Enter Email ID ");
                return;
            }
            else
            {
                for (int i = 0; i < values.Length; i++)
                {
                    if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_EmailID].Controls[0] as TextBox));
                        ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                        (varGridEditableItem[pconst_grdUserDetail_EmailID].Controls[0] as TextBox).Text = "";
                        return;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserDetail_EmailID].Controls[0] as TextBox));
                    }
                }

            }
           
        }
    }
}
