using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
 
namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TOpeningBalanceDocument : System.Web.UI.Page
    {
        //*** Replace PP_TOpeningBalanceDocument  With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration


        const string pconst_grdOpeningBalanceDocumentInformation_Edit = "Edit";
        const string pconst_grdOpeningBalanceDocumentInformation_Delete = "Delete";
        const string pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID = "OpeningBalanceDocumentID";
        const string pconst_grdOpeningBalanceDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdOpeningBalanceDocumentInformation_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdOpeningBalanceDocumentInformation_ModuleID = "ModuleID";
        const string pconst_grdOpeningBalanceDocumentInformation_CompanyID = "CompanyID#";
        const string pconst_grdOpeningBalanceDocumentInformation_CompanyCode = "CompanyCode@";
        const string pconst_grdOpeningBalanceDocumentInformation_Company = "Company$";
        const string pconst_grdOpeningBalanceDocumentInformation_PartyTransactiontypeID = "PartyTransactiontypeID#";
        const string pconst_grdOpeningBalanceDocumentInformation_CurrencyID = "CurrencyID";
        const string pconst_grdOpeningBalanceDocumentInformation_Currency = "Currency";
        const string pconst_grdOpeningBalanceDocumentInformation_CreditDebitID = "CreditDebitID#";
        const string pconst_grdOpeningBalanceDocumentInformation_CreditDebit = "CreditDebit";
        const string pconst_grdOpeningBalanceDocumentInformation_BalanceAmount = "BalanceAmount#";
        const string pconst_grdOpeningBalanceDocumentInformation_BalanceAmountLocal = "BalanceAmountLocal";
        const string pconst_grdOpeningBalanceDocumentInformation_Remark = "Remark";
        const string pconst_grdOpeningBalanceDocumentInformation_Createdby = "Createdby";
        const string pconst_grdOpeningBalanceDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdOpeningBalanceDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdOpeningBalanceDocumentInformation_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Edit = 0;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Delete = 1;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_OpeningBalanceDocumentID = 2;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModuleSoftwareSubComponentID = 4;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModuleID = 5;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyID = 6;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyCode = 7;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company = 8;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_PartyTransactiontypeID = 9;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Currency = 11;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreditDebitID = 12;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreditDebit = 13;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_BalanceAmount = 14;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_BalanceAmountLocal = 15;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark = 16;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Createdby = 17;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreationDate = 18;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModificationDate = 20;

        const byte pconstDataSet_Table_OpeningBalanceDocument = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message(int varSupcust)
        {
            try
            {
                //*** Screen wise changes
                if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
                {
                    rqfvModule.ErrorMessage = (ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                }
                if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    rqfvModule.ErrorMessage = (ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                }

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
                if ((grdOpeningBalanceDocumentInformation.EditItems.Count != 0) || (grdOpeningBalanceDocumentInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdOpeningBalanceDocumentInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TOpeningBalanceDocument"] as DataSet).Tables[0], pconst_grdOpeningBalanceDocumentInformation_CreditDebitID, pconst_grdOpeningBalanceDocumentInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdOpeningBalanceDocumentInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdOpeningBalanceDocumentInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TOpeningBalanceDocument"] as DataSet).Tables[0], pconst_grdOpeningBalanceDocumentInformation_ColIndex_OpeningBalanceDocumentID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_Delete, false, pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_PartyTransactiontypeID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_OpeningBalanceDocumentID) == false)
                {
                   // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdOpeningBalanceDocumentInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (Session["PP_TOpeningBalanceDocument"] as DataSet);                              
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varModuleSOftwareSubComponentID, int varModuleID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdOpeningBalanceDocumentInformation);
                if (varModuleID== 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOpeningBalanceDocumentInformation);
                    Session["PP_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_TOpeningBalanceDocument_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varModuleID == 0 && varFromClearScreen == true)
                {
                    (Session["PP_TOpeningBalanceDocument"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_TOpeningBalanceDocument_Original"] = (Session["PP_TOpeningBalanceDocument"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                        
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TOpeningBalanceDocument_Search_Detail_Information(objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, varModuleSOftwareSubComponentID, varModuleID);
                    Session["PP_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TOpeningBalanceDocument_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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

        private void Set_Grid_Value_From_DataSet(short varModuelSoftwareSubcomponentID, int varModuleID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varModuelSoftwareSubcomponentID, varModuleID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOpeningBalanceDocumentInformation.DataSource = (DataSet)Session["PP_TOpeningBalanceDocument"];
                    grdOpeningBalanceDocumentInformation.VirtualItemCount = (Session["PP_TOpeningBalanceDocument"] as DataSet).Tables[0].Rows.Count;

                    grdOpeningBalanceDocumentInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                //*** Screen wise changes
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["BankDetailID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                grdOpeningBalanceDocumentInformation.Focus();
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
        }

        #endregion       

        protected void Set_Atribute_For_Search_Component_And_Link_Window(int varSupcust)
        {
            if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtModuleCode, txtModuleCode.ID, imgbtnCode.ID, "", 0, "");
            }
            if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtModuleCode, txtModuleCode.ID, imgbtnCode.ID, "", 0, "");
            }
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] = null;
            }
        }
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TOpeningBalanceDocument, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TOpeningBalanceDocument, hlnkHelp);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["ModuleID"] = 0;
                    int supcust = Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]);
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["SSCID"];
                    ViewState["ModuleID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);
                    hdfModuleID.Value = Request.QueryString["ModuleID"];
                    int varModuleSoftwaresubComponentID = 0;
                    varModuleSoftwaresubComponentID  = (int) BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer;
                    ViewState["SetReadOnlyColumn"] = true;

                    txtModuleCode.Text = Request.QueryString["Code"].ToString();
                    txtModuleDescription.Text = Request.QueryString["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (varModuleSoftwaresubComponentID == Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]))
                    {
                        supcust = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        ViewState["ModuleSoftwareSubComponentID"] = BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer;
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                    }
                    else
                    {
                        supcust = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier);
                        ViewState["ModuleSoftwareSubComponentID"] = BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier;
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                    }

                    if (supcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
                    {
                        lblCode.Text = "Supplier";
                    }
                    else
                    {
                        lblCode.Text = "Customer";
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);

                    Set_Atribute_For_Search_Component_And_Link_Window(supcust);
                    Set_Validator_Error_Message(supcust);

                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyCode].Visible = false;
                        //grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnitCode].Visible = false;

                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company].HeaderStyle.Font.Bold = true;
                    }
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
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
                        varError_Number = objWS_ProductionPlanning.PP_TOpeningBalanceDocument_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TOpeningBalanceDocument,
                        objLogin_Information.LoginReferenceID,
                        Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                        Convert.ToInt32(hdfModuleID.Value ==""?BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value),
                        (Session["PP_TOpeningBalanceDocument"] as DataSet));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            ViewState["ModuleID"] = 0;
                            Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), true);
                            txtModuleCode.Text = "";
                            txtModuleDescription.Text = "";
                            txtModuleCode.Focus();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " ";
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), true);
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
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
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TOpeningBalanceDocument);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningBalanceDocumentInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningBalanceDocumentInformation_CompanyCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PartyTransactiontypeID].Controls[0] as RadComboBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox));
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdOpeningBalanceDocumentInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtModuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfModuleID);
                                            varControlArrayList.Add(txtModuleCode);
                                            varControlArrayList.Add(txtModuleDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtModuleCode.Text != "") && (txtModuleDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(hdfModuleID.Value), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtModuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfModuleID);
                                            varControlArrayList.Add(txtModuleCode);
                                            varControlArrayList.Add(txtModuleDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((txtModuleCode.Text != "") && (txtModuleDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(hdfModuleID.Value), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void grdOpeningBalanceDocumentInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn"]) == true)
            {
                for (int i = 0; i < grdOpeningBalanceDocumentInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOpeningBalanceDocumentInformation, (Session["PP_TOpeningBalanceDocument"] as DataSet).Tables[pconstDataSet_Table_OpeningBalanceDocument], pconst_grdOpeningBalanceDocumentInformation_Edit, pconst_grdOpeningBalanceDocumentInformation_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
        }

        protected void grdOpeningBalanceDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOpeningBalanceDocumentInformation.DataSource = (DataSet)Session["PP_TOpeningBalanceDocument"];
            }
        }

        protected void grdOpeningBalanceDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningBalanceDocumentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //if (e.Item is GridDataItem && !(e.Item is GridDataInsertItem))
            //{
                
            //    //(item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].FindControl("lblCurrency") as Label).Text = ViewState["CurrencyID"].ToString();
            //}
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyCode].HeaderStyle.Width;
                    (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company].HeaderStyle.Width;
                    (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).ReadOnly = true;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).Visible = false;
                    (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company].HeaderStyle.Width;
                    //(item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).Font.Bold = true;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                }
                (item[pconst_grdOpeningBalanceDocumentInformation_PartyTransactiontypeID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_PartyTransactiontypeID].HeaderStyle.Width;
                (item[pconst_grdOpeningBalanceDocumentInformation_CreditDebitID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreditDebitID].HeaderStyle.Width;
                (item[pconst_grdOpeningBalanceDocumentInformation_BalanceAmountLocal].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_BalanceAmountLocal].HeaderStyle.Width;
                (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark].HeaderStyle.Width;

                //(item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                }
            }
            
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    hdfItemCommandLabelName.Value = pconst_grdOpeningBalanceDocumentInformation_CompanyCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdOpeningBalanceDocumentInformation_Company + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        protected void grdOpeningBalanceDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOpeningBalanceDocumentInformation_Row"] = e;                
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);
                }
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_BalanceAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_BalanceAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_BalanceAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_BalanceAmountLocal].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_BalanceAmountLocal].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_BalanceAmountLocal].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
            }
        }

        protected void grdOpeningBalanceDocumentInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["PP_TOpeningBalanceDocument"] = null;
                Session["PP_TOpeningBalanceDocument"] = (Session["PP_TOpeningBalanceDocument_Original"] as DataSet).Copy();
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
                    if (grdOpeningBalanceDocumentInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }        

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CompanyCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            //if ((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).Text == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox));
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Currency].Controls[0] as RadComboBox));
            //}

            if ((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PartyTransactiontypeID].Controls[0] as RadComboBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox));
                }
            }
            
        }
        //protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    GridDataItem item = (GridDataItem)(sender as RadComboBox).NamingContainer;
        //    ViewState["CurrencyID"] = e.Value;
        //    ViewState["Currency"] = e.Text;
        //    item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Text = ViewState["CurrencyID"].ToString();

        //    //(item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as Label).Text = e.Text;
        //    //grdOpeningBalanceDocumentInformation.Items[item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Currency].Text = e.Text;
        //}

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_CompanyID)
                {
                    ajxmngr.Alert((ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_CompanyCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_Company);
                    }
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_PartyTransactiontypeID)
                {
                    ajxmngr.Alert((ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_PartyTransactiontypeID);
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_CreditDebitID)
                {
                    ajxmngr.Alert((ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_CreditDebitID);
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_BalanceAmount)
                {
                    ajxmngr.Alert((ViewState["PP_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_BalanceAmount);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TOpeningBalanceDocument"];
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
                    //GridEditableItem item = (GridEditableItem)e.Item;                         
                    //item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Text = ViewState["CurrencyID"].ToString();
                    //DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_CurrencyID] = ViewState["CurrencyID"].ToString();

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
                                DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_Delete] = false;
                                DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["PP_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                                grdOpeningBalanceDocumentInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_Edit] = true;
                                Session["PP_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdOpeningBalanceDocumentInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TOpeningBalanceDocument"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Delete].ToString()));
                    Session["PP_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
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

        protected void dtsCreditDebit_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCreditDebit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }

        protected void dtsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void dtsPartyTransactiontypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsPartyTransactiontypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PartyTransactionType, objLogin_Information.LoginLanguageID, true);
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtModuleCode_TextChanged(sender, e);
        }

        protected void txtModuleCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow=null; //DataSet My_DataSet = new DataSet(); 
            
            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtModuleCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtModuleCode.ID, out My_DataRow);
                    ViewState["ImageButtonClicked"] = false;
                    hdfModuleID.Value = My_DataRow["ID"].ToString();
                    txtModuleCode.Text = My_DataRow["Code"].ToString();
                    txtModuleDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    if (My_DataRow["Description"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                    }                    
                }
                if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtModuleCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtModuleCode.ID, out My_DataRow);
                    ViewState["ImageButtonClicked"] = false;
                    hdfModuleID.Value = My_DataRow["ID"].ToString();
                    txtModuleCode.Text = My_DataRow["Code"].ToString();
                    txtModuleDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    if (My_DataRow["Description"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                    }                    
                }
                if (hdfModuleID.Value != "")
                {
                    ViewState["ModuleID"] = hdfModuleID.Value;
                    Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet(0, 0, false);
                }
                ViewState["ImageButtonClicked"] = false;
       }            
        
        protected void grdOpeningBalanceDocumentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalBalAmt = 0;
            //double varTotalDocAmt = 0;
            double varTotalBalAmtLocal = 0;
            if ((Session["PP_TOpeningBalanceDocument"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["PP_TOpeningBalanceDocument"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdOpeningBalanceDocumentInformation_Delete]) == false)
                    {
                        //varTotalDocAmt = varTotalDocAmt + Convert.ToDouble(row[pconst_grdOpeningBalanceDocumentInformation_ColIndex_OriginalDocumentAmount]);
                        //varTotalBalAmt = varTotalBalAmt + Convert.ToDouble(row[pconst_grdOpeningBalanceDocumentInformation_ColIndex_BalanceAmount]);
                        //varTotalBalAmtLocal = varTotalBalAmtLocal + Convert.ToDouble(row[pconst_grdOpeningBalanceDocumentInformation_ColIndex_BalanceAmountLocal]);
                    }
                }
            }

            if (e.Column.UniqueName == pconst_grdOpeningBalanceDocumentInformation_BalanceAmount)
            {
                e.Result = varTotalBalAmt;
            }
            if (e.Column.UniqueName == pconst_grdOpeningBalanceDocumentInformation_BalanceAmountLocal)
            {
                e.Result = varTotalBalAmtLocal;
            }
            //if (e.Column.UniqueName == pconst_grdOpeningBalanceDocumentInformation_OriginalDocumentAmount)
            //{
            //    e.Result = varTotalDocAmt;
            //}
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
