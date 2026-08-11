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
    public partial class pg_pp_MEmployee_ID_Lang : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MEmployee_Identification_Lang = 0;
        const byte pconstDataSet_Table_PP_MEmployee_IdentificationDetail = 0;
        const byte pconstDataSet_Table_PP_MEmployee_LanguageKnownDetail = 1;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        //grdIdentificationDetail
        const string pconst_grdIdentificationDetail_Edit = "Edit";
        const string pconst_grdIdentificationDetail_Delete = "Delete";
        const string pconst_grdIdentificationDetail_IdentificationDetailID = "IdentificationDetailID";
        const string pconst_grdIdentificationDetail_EmployeeID = "EmployeeID";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineTypeID = "IdentificationUserDefineTypeID#";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode = "IdentificationUserDefineTypeCode@";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineType = "IdentificationUserDefineType$";
        const string pconst_grdIdentificationDetail_DocumentNumber = "DocumentNumber#";
        const string pconst_grdIdentificationDetail_DocumentNumber1 = "DocumentNumber1";
        const string pconst_grdIdentificationDetail_PlaceOfIssue = "PlaceOfIssue";
        const string pconst_grdIdentificationDetail_PlaceOfIssue1 = "PlaceOfIssue1";
        const string pconst_grdIdentificationDetail_IssuingAuthority = "IssuingAuthority";
        const string pconst_grdIdentificationDetail_IssuingAuthority1 = "IssuingAuthority1";
        const string pconst_grdIdentificationDetail_DateOfIssue = "DateOfIssue";
        const string pconst_grdIdentificationDetail_ValidFrom = "ValidFrom";
        const string pconst_grdIdentificationDetail_ValidTill = "ValidTill";
        const string pconst_grdIdentificationDetail_Remark = "Remark";
        const string pconst_grdIdentificationDetail_Remark1 = "Remark1";
        const string pconst_grdIdentificationDetail_CreatedBy = "CreatedBy";
        const string pconst_grdIdentificationDetail_CreationDate = "CreationDate";
        const string pconst_grdIdentificationDetail_ModifyBy = "ModifyBy";
        const string pconst_grdIdentificationDetail_ModificationDate = "ModificationDate";

        const int pconst_grdIdentificationDetail_ColIndex_Edit = 0;
        const int pconst_grdIdentificationDetail_ColIndex_Delete = 1;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationDetailID = 2;
        const int pconst_grdIdentificationDetail_ColIndex_EmployeeID = 3;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID = 4;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeCode = 5;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineType = 6;
        const int pconst_grdIdentificationDetail_ColIndex_DocumentNumber = 7;
        const int pconst_grdIdentificationDetail_ColIndex_DocumentNumber1 = 8;
        const int pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue = 9;
        const int pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1 = 10;
        const int pconst_grdIdentificationDetail_ColIndex_IssuingAuthority = 11;
        const int pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1 = 12;
        const int pconst_grdIdentificationDetail_ColIndex_DateOfIssue = 13;
        const int pconst_grdIdentificationDetail_ColIndex_ValidFrom = 14;
        const int pconst_grdIdentificationDetail_ColIndex_ValidTill = 15;
        const int pconst_grdIdentificationDetail_ColIndex_Remark = 16;
        const int pconst_grdIdentificationDetail_ColIndex_Remark1 = 17;
        const int pconst_grdIdentificationDetail_ColIndex_Createdby = 18;
        const int pconst_grdIdentificationDetail_ColIndex_CreationDate = 19;
        const int pconst_grdIdentificationDetail_ColIndex_ModifyBy = 20;
        const int pconst_grdIdentificationDetail_ColIndex_ModificationDate = 21;

        //grdLanguage
        const string pconst_grdLanguagesKnown_Select = "Select";
        const string pconst_grdLanguagesKnown_EmployeeID = "EmployeeID";
        const string pconst_grdLanguagesKnown_LanguageID = "LanguageID";
        const string pconst_grdLanguagesKnown_Language = "Language";
        const string pconst_grdLanguagesKnown_CreatedBy = "CreatedBy";
        const string pconst_grdLanguagesKnown_CreationDate = "CreationDate";

        const int pconst_grdLanguagesKnown_ColIndex_Select = 0;
        const int pconst_grdLanguagesKnown_ColIndex_EmployeeID = 1;
        const int pconst_grdLanguagesKnown_ColIndex_LanguageID = 2;
        const int pconst_grdLanguagesKnown_ColIndex_Language = 3;
        const int pconst_grdLanguagesKnown_ColIndex_CreatedBy = 4;
        const int pconst_grdLanguagesKnown_ColIndex_CreationDate = 5;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvEmployeeCode.ErrorMessage = (ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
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
                if ((grdIdentification.EditItems.Count != 0) || (grdIdentification.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail], pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode, pconst_grdIdentificationDetail_Delete, false) == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_LanguageKnownDetail], pconst_grdLanguagesKnown_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdIdentification,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail], pconst_grdIdentificationDetail_ColIndex_IdentificationDetailID, pconst_grdIdentificationDetail_ColIndex_Delete, false, pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID, pconst_grdIdentificationDetail_ColIndex_DocumentNumber, pconst_grdIdentificationDetail_ColIndex_DocumentNumber1) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows.Count; i++)
                {
                    if (Convert.IsDBNull((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]) == false && Convert.IsDBNull((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]) == false)
                    {
                        DateTime varValidFromDate = Convert.ToDateTime((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]);
                        DateTime varValidTillDate = Convert.ToDateTime((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]);
                        if (varValidTillDate < varValidFromDate)
                        {
                            ajxmngr.Alert((ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_ValidFrom);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (Convert.IsDBNull((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]) == false && Convert.IsDBNull((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]) == false)
                    {
                        DateTime varValidFromDate = Convert.ToDateTime((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]);
                        DateTime varDateofIssue = Convert.ToDateTime((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]);
                        if (varValidFromDate < varDateofIssue)
                        {
                            ajxmngr.Alert((ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_DateOfIssue);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (Convert.IsDBNull((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]) == false && Convert.IsDBNull((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]) == false)
                    {
                        DateTime varValidTillDate = Convert.ToDateTime((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]);
                        DateTime varDateofIssue = Convert.ToDateTime((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]);
                        if (varValidTillDate < varDateofIssue)
                        {
                            ajxmngr.Alert((ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_DateOfIssue);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MEmployee_ID_Lang_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification_Lang, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, varEmployeeID);
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["HR_MEmployee_ID_Lang_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varEmployeeID)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdIdentification);
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdLanguagesKnown);

                    grdIdentification.DataSource = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail];
                    grdIdentification.VirtualItemCount = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows.Count;
                    grdIdentification.DataBind();

                    grdLanguagesKnown.DataSource = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_LanguageKnownDetail];
                    grdLanguagesKnown.VirtualItemCount = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_LanguageKnownDetail].Rows.Count;
                    grdLanguagesKnown.DataBind();

                    if (grdIdentification.VirtualItemCount != 0 || BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_LanguageKnownDetail], pconst_grdLanguagesKnown_Select) == true)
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification_Lang, hlnkHelp);
        }

        #endregion

        protected void imgbtnEmployeeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                txtEmployeeCode.Text = My_DataRow["Code"].ToString();
                txtEmployee.Text = My_DataRow["Description"].ToString();
                if (hdfEmployeeID.Value != "")
                {
                    ViewState["EmployeeID"] = hdfEmployeeID.Value;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                }
                else
                {
                    hdfEmployeeID.Value = "";
                    txtEmployeeCode.Text = "";
                    txtEmployee.Text = "";

                    ViewState["EmployeeID"] = 0;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                }
            }
            else
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";

                ViewState["EmployeeID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification_Lang, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;


                    ViewState["SetReadOnlyColumn_Identification"] = true;
                    ViewState["SetReadOnlyColumn_Language"] = true;


                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtEmployeeCode.Text = Request.QueryString["Code"];
                        txtEmployee.Text = Request.QueryString["Description"]; ;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                    }
                    else
                    {
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                    }

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdIdentification, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdLanguagesKnown, null);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_Remark1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_DocumentNumber1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1].Visible = true;
                    }
                    else
                    {
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_Remark1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_DocumentNumber1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1].Visible = false;
                    }


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_ID_Lang_Detail_DataSet"];

                for (int i = 0; i < grdLanguagesKnown.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_LanguageKnownDetail].Rows[i][pconst_grdLanguagesKnown_Select] = (grdLanguagesKnown.Items[i][pconst_grdLanguagesKnown_Select].Controls[0] as CheckBox).Checked;
                }
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] != null))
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
                        varError_Number = objWS_ProductionPlanning.PP_MEmployee_ID_Lang_Save(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification_Lang,
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                            objLogin_Information.LoginUserID, (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet));

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful

                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value));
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
                    Sql_MyDataSet = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet);


                    //$$$ If delete from dataset is successful
                    //*** Screen wise changes for parameter
                    varError_Number = objWS_ProductionPlanning.PP_MEmployee_ID_Lang_Delete(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = Sql_MyDataSet;
                        txtEmployeeCode.Text = "";
                        txtEmployee.Text = "";
                        hdfEmployeeID.Value = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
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
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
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

        protected void grdIdentification_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Identification"] == true)
            {
                for (int i = 0; i < grdIdentification.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdIdentification, (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail], pconst_grdIdentificationDetail_Edit, pconst_grdIdentificationDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Identification"] = false;
            }
        }

        protected void grdIdentification_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdIdentification.DataSource = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail];
            }
        }
        protected void grdIdentification_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdIdentification, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdIdentification, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    (item[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode.ToString() + "')");

                //    string varReason = "" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification) + "," + Convert.ToByte(objLogin_Information.OrganizationLanguageID) + "," + Convert.ToByte(objLogin_Information.LoginLanguageID) + ",0," + pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode + "," + pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode + "," + "false" + ",true";

                //    (item[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + pconst_grdIdentificationDetail_IdentificationUserDefineTypeID.ToString() + "','" + varReason + "')");
                //}
                //else
                //{
                //    (item[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode.ToString() + "')");
                //    //(item[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount) + ",'" + pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode.ToString() + "')");
                //}

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdIdentification, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox), (item[pconst_grdIdentificationDetail_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdIdentification, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox), (item[pconst_grdIdentificationDetail_Remark].Controls[0] as TextBox));
                }

            }
            //if (e.Item is GridCommandItem)
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        hdfItemCommandLabelName.Value = pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    }
            //    else
            //    {
            //        hdfItemCommandLabelName.Value = pconst_grdIdentificationDetail_IdentificationUserDefineType + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    }
            //}
        }

        protected void grdIdentification_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdIdentification_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtIdentificationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdIdentification.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtIdentificationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdIdentificationDetail_IdentificationUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdIdentification.ID);
                }
            }
        }

        protected void grdIdentification_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = null;
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = (Session["HR_MEmployee_ID_Lang_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_Identification"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdIdentification.EditItems.Count != 0) || (grdIdentification.MasterTableView.IsItemInserted == true))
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_ID_Lang_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdIdentification.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdIdentification.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex];
                        }
                    }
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
                                if (e.Item.OwnerGridID == grdIdentification.ID)
                                {
                                    DataSet_Row[pconst_grdIdentificationDetail_Delete] = false;
                                    DataSet_Row[pconst_grdIdentificationDetail_IdentificationDetailID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows.Add(DataSet_Row);
                                }
                                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdIdentification.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdIdentification.ID)
                                {
                                    DataSet_Row[pconst_grdIdentificationDetail_Edit] = true;
                                }
                                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_ID_Lang_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdIdentification.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete].ToString()));
                    }
                    Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void grdLanguagesKnown_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdLanguagesKnown.Items.Count; i++)
            {
                grdLanguagesKnown.Items[i].Edit = true;
            }
            grdLanguagesKnown.Rebind();
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdIdentificationDetail_IdentificationUserDefineTypeID)
                {
                    ajxmngr.Alert((ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, 0, pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, 0, pconst_grdIdentificationDetail_IdentificationUserDefineType);
                    }
                }

                if (varColumnUniqueName == pconst_grdIdentificationDetail_DocumentNumber)
                {
                    ajxmngr.Alert((ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, 0, pconst_grdIdentificationDetail_DocumentNumber);
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdIdentificationDetail_DocumentNumber1)
                    {
                        ajxmngr.Alert((ViewState["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdIdentification, 0, pconst_grdIdentificationDetail_DocumentNumber1);
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void txtIdentificationUserDefineTypeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", (sender as TextBox).Text, false, true);
            (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            if (varSearchComponent.Length > 1)
            {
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Identification_Lang);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (varSearchComponent_Grid[2] == grdIdentification.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdIdentification_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox));

                                                        }

                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_DocumentNumber].Controls[0] as TextBox));

                                                    }
                                                }
                                                Session["grdIdentification_Row"] = null;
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
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdIdentification_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtIdentificationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtIdentificationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox), e);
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
