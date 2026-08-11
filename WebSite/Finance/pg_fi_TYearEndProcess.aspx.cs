using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.Finance
{
    public partial class pg_fi_TYearEndProcess : System.Web.UI.Page
    {
        //*** Replace FI_tyearendprocess With the your table name
        //*** Replace WS_Finance With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_tyearendprocess = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const string pconst_grdCompanyInformation_Select = "Select";
        const string pconst_grdCompanyInformation_YearEndProcessID = "YearEndProcessID";
        const string pconst_grdCompanyInformation_ReferenceID = "ReferenceID";
        const string pconst_grdCompanyInformation_FinancialYearID = "FinancialYearID";
        const string pconst_grdCompanyInformation_FinancialYearCode = "FinancialYearCode";
        const string pconst_grdCompanyInformation_FinancialYear = "FinancialYear";
        const string pconst_grdCompanyInformation_CompanyID = "CompanyID";
        const string pconst_grdCompanyInformation_CompanyCode = "CompanyCode";
        const string pconst_grdCompanyInformation_Company = "Company";
        const string pconst_grdCompanyInformation_NatureOfBusinessID = "NatureOfBusinessID";
        const string pconst_grdCompanyInformation_NatureOfBusiness = "NatureOfBusiness";
        const string pconst_grdCompanyInformation_Yearend = "Yearend";
        const string pconst_grdCompanyInformation_Accountclose = "Accountclose";
        const string pconst_grdCompanyInformation_NewFinancialYearID = "NewFinancialYearID";
        const string pconst_grdCompanyInformation_NewFinancialYearCode = "NewFinancialYearCode";
        const string pconst_grdCompanyInformation_NewFinancialYear = "NewFinancialYear";

        const int pconst_grdCompanyInformation_ColIndex_Select = 0;
        const int pconst_grdCompanyInformation_ColIndex_YearEndProcessID = 1;
        const int pconst_grdCompanyInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdCompanyInformation_ColIndex_FinancialYearID = 3;
        const int pconst_grdCompanyInformation_ColIndex_FinancialYearCode = 4;
        const int pconst_grdCompanyInformation_ColIndex_FinancialYear = 5;
        const int pconst_grdCompanyInformation_ColIndex_CompanyID = 6;
        const int pconst_grdCompanyInformation_ColIndex_CompanyCode = 7;
        const int pconst_grdCompanyInformation_ColIndex_Company = 8;
        const int pconst_grdCompanyInformation_ColIndex_NatureOfBusinessID = 9;
        const int pconst_grdCompanyInformation_ColIndex_NatureOfBusiness = 10;
        const int pconst_grdCompanyInformation_ColIndex_Yearend = 11;
        const int pconst_grdCompanyInformation_ColIndex_Accountclose = 12;
        const int pconst_grdCompanyInformation_ColIndex_NewFinancialYearID = 13;
        const int pconst_grdCompanyInformation_ColIndex_NewFinancialYearCode = 14;
        const int pconst_grdCompanyInformation_ColIndex_NewFinancialYear = 15;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvClosingFinancialYear.ErrorMessage = (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStartingFinancialYear.ErrorMessage = (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNewPayrollCalendar.ErrorMessage = (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtClosingFinancialYearcode, txtClosingFinancialYearcode.ID, imgbtnClosingFinancialYear.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtStartingFinancialYearcode, txtStartingFinancialYearcode.ID, imgbtnStartingFinancialYear.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtNewPayrollCalendarCode, txtNewPayrollCalendarCode.ID, imgbtnNewPayrollCalendar.ID, "", 0, "");
        }

        #endregion


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["FI_TYearEndProcess_DataSet"] as DataSet);

            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdCompanyInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDateTime(dtpCFYEnddate.SelectedDate).AddDays(1).Date != Convert.ToDateTime(dtpSFYStartdate.SelectedDate).Date)
                {
                    ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSFYStartdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCompanyInformation_Select]) == true) &&
                        (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCompanyInformation_Yearend]) == false))
                    {
                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyInformation, i, pconst_grdCompanyInformation_Yearend, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    bool varValid = true;
                    byte varOutPutSituationID = 0;
                    string varReturnCurrencyISOCode = "";

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCompanyInformation_Select]) == true)
                    {
                        if (objWS_Finance.Check_FI_TYearEndProcess(Convert.ToInt32(hdfClosingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClosingFinancialYearID.Value),
                        Convert.ToInt32(hdfStartingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStartingFinancialYearID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCompanyInformation_CompanyID]),
                        out varValid, out varOutPutSituationID, out varReturnCurrencyISOCode) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            switch (varOutPutSituationID)
                            {
                                case (byte)BL_Common.Common.Enum_SituationID.One:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Two:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + " " + varReturnCurrencyISOCode);
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Three:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Four:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Five:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Six:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Common.Enum_SituationID.Nine:
                                    {
                                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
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
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varFinancialYearID, bool varClearGrid)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (varClearGrid == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCompanyInformation);
                    Session["FI_TYearEndProcess_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_TYearEndProcess_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = objWS_Finance.FI_TYearEndProcess_Search(varFinancialYearID, 0);
                    Session["FI_TYearEndProcess_DataSet"] = SQL_MyDataSet_Detail_Information;
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_TYearEndProcess_DataSet"] as DataSet).Tables[0], pconst_grdCompanyInformation_Select) == true)
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                    Set_Operation_Button();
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

        private void Set_Grid_Value_From_DataSet(int varSalesOrganizationID, bool varClearGrid)
        {
            try
            {
                if (Search_Detail_Information(varSalesOrganizationID, varClearGrid) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCompanyInformation.DataSource = (DataSet)Session["FI_TYearEndProcess_DataSet"];
                    grdCompanyInformation.DataBind();
                    ViewState["CompanyInfo_Edit_Row"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_tyearendprocess].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {



                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());



                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        protected void Set_Default_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfClosingFinancialYearID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            txtClosingFinancialYearcode.Text = objLogin_Information.LoginFinancialYearCode;
            txtClosingFinancialYear.Text = objLogin_Information.LoginFinancialYear;
            dtpCFYStartdate.SelectedDate = objLogin_Information.LoginFinYearStartingDate;
            dtpCFYEnddate.SelectedDate = objLogin_Information.LoginFinYearEndingDate;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess,objLogin_Information.LoginLanguageID,objLogin_Information.LoginUserID,objLogin_Information.LoginRoleTypeID);
                    Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmYearEndProcess);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess, hlnkHelp);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["UsageAccountDefinationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Default_Value();

                    Set_Grid_Value_From_DataSet(0, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCompanyInformation, null);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                int varError_Number = 0;

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_TYearEndProcess_DataSet"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        try
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_TYearEndProcess_Save_Detail_Information(Convert.ToInt32(hdfClosingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClosingFinancialYearID.Value), Convert.ToInt32(hdfStartingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStartingFinancialYearID.Value),
                                Convert.ToInt32(hdfNewPayrollCalendarID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNewPayrollCalendarID.Value), (Session["FI_TYearEndProcess_DataSet"] as DataSet));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                Set_Grid_Value_From_DataSet(Convert.ToByte(hdfClosingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClosingFinancialYearID.Value), true);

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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_Finance = null;

                        }
                    }
                }
            }
        }

        protected void imgbtnClosingFinancialYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtClosingFinancialYearcode_TextChanged(sender, e);
        }

        protected void txtClosingFinancialYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtClosingFinancialYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtClosingFinancialYearcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtClosingFinancialYearcode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_CalendarType.Finance), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfClosingFinancialYearID.Value = My_DataRow["ID"].ToString();
            txtClosingFinancialYearcode.Text = My_DataRow["Code"].ToString();
            txtClosingFinancialYear.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["EffectiveFrom"].ToString() == "")
            {
                dtpCFYStartdate.SelectedDate = null;
            }
            else
            {
                dtpCFYStartdate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveFrom"]);
            }

            if (My_DataRow["EffectiveTo"].ToString() == "")
            {
                dtpCFYEnddate.SelectedDate = null;
            }
            else
            {
                dtpCFYEnddate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveTo"]);
            }

            if (hdfClosingFinancialYearID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyInformation);
            }
            else
            {
                hdfClosingFinancialYearID.Value = "";
                txtClosingFinancialYearcode.Text = "";
                txtClosingFinancialYear.Text = "";
                dtpCFYStartdate.SelectedDate = null;
                dtpCFYEnddate.SelectedDate = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClosingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClosingFinancialYearID.Value), true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClosingFinancialYearcode);
            }
        }


        protected void imgbtnStartingFinancialYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStartingFinancialYearcode_TextChanged(sender, e);
        }

        protected void txtStartingFinancialYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtStartingFinancialYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStartingFinancialYearcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtStartingFinancialYearcode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_CalendarType.Finance), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfStartingFinancialYearID.Value = My_DataRow["ID"].ToString();
            txtStartingFinancialYearcode.Text = My_DataRow["Code"].ToString();
            txtStartingFinancialYear.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["EffectiveFrom"].ToString() == "")
            {
                dtpSFYStartdate.SelectedDate = null;
            }
            else
            {
                dtpSFYStartdate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveFrom"]);
            }

            if (My_DataRow["EffectiveTo"].ToString() == "")
            {
                dtpSFYEnddate.SelectedDate = null;
            }
            else
            {
                dtpSFYEnddate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveTo"]);
            }

            if (hdfStartingFinancialYearID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                hdfStartingFinancialYearID.Value = "";
                txtStartingFinancialYearcode.Text = "";
                txtStartingFinancialYear.Text = "";
                dtpSFYStartdate.SelectedDate = null;
                dtpSFYEnddate.SelectedDate = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingFinancialYearcode);
            }

        }

        protected void imgbtnNewPayrollCalendar_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtNewPayrollCalendarCode_TextChanged(sender, e);
        }

        protected void txtNewPayrollCalendarCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtNewPayrollCalendarCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtNewPayrollCalendarCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtNewPayrollCalendarCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_CalendarType.Payroll), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfNewPayrollCalendarID.Value = My_DataRow["ID"].ToString();
            txtNewPayrollCalendarCode.Text = My_DataRow["Code"].ToString();
            txtNewPayrollCalendar.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["EffectiveFrom"].ToString() == "")
            {
                dtpNewPayrollCalendarStartDate.SelectedDate = null;
            }
            else
            {
                dtpNewPayrollCalendarStartDate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveFrom"]);
            }

            if (My_DataRow["EffectiveTo"].ToString() == "")
            {
                dtpNewPayrollCalendarEndDate.SelectedDate = null;
            }
            else
            {
                dtpNewPayrollCalendarEndDate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveTo"]);
            }

            if (hdfNewPayrollCalendarID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                hdfNewPayrollCalendarID.Value = "";
                txtNewPayrollCalendarCode.Text = "";
                txtNewPayrollCalendar.Text = "";
                dtpNewPayrollCalendarStartDate.SelectedDate = null;
                dtpNewPayrollCalendarEndDate.SelectedDate = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewPayrollCalendarCode);
            }

        }

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_TYearEndProcess_DataSet"];

                for (int i = 0; i < grdCompanyInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_tyearendprocess].Rows[i][pconst_grdCompanyInformation_Yearend] = (grdCompanyInformation.Items[i][pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_tyearendprocess].Rows[i][pconst_grdCompanyInformation_Accountclose] = (grdCompanyInformation.Items[i][pconst_grdCompanyInformation_Accountclose].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_tyearendprocess].Rows[i][pconst_grdCompanyInformation_Select] = (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["FI_TYearEndProcess_DataSet"] = SQL_MyDataSet_Detail_Information;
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
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["FI_TYearEndProcess_DataSet"] as DataSet;
            for (int i = 0; i < grdCompanyInformation.MasterTableView.Items.Count; i++)
            {
                (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCompanyInformation_Select]);
            }
            CheckChanged();
        }

        protected void CheckChanged()
        {
            DataTable Sql_MYDatatable = new DataTable();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            Sql_MYDatatable = (Session["FI_TYearEndProcess_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_tyearendprocess];

            for (int i = 0; i < grdCompanyInformation.Items.Count; i++)
            {
                if (Convert.ToBoolean(Sql_MYDatatable.Rows[i][pconst_grdCompanyInformation_Yearend]) == true)
                {
                    if (((bool)Sql_MYDatatable.Rows[i][pconst_grdCompanyInformation_Select] == true))
                    {
                        (grdCompanyInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                    }
                }
            }
        }

        protected void grdCompanyInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }

        protected void grdCompanyInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCompanyInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCompanyInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }

        #endregion

        protected void grdCompanyInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CompanyInfo_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdCompanyInformation.Items.Count; i++)
                {
                    grdCompanyInformation.Items[i].Edit = true;
                }
                grdCompanyInformation.Rebind();
                SetSelectColumn();
                ViewState["CompanyInfo_Edit_Row"] = false;
            }
        }

        protected void grdCompanyInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCompanyInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_Accountclose].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_Accountclose].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkAccountclose_CheckChanged);

                ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkYearEnd_CheckChanged);


            }
        }

        protected void grdCompanyInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCompanyInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox).Enabled = true;
                }

                if ((item[pconst_grdCompanyInformation_Accountclose].Controls[0] as CheckBox).Checked)
                {
                    item.Enabled = false;
                }
                else
                {
                    item.Enabled = true;
                }
            }
        }

        protected void chkAccountclose_CheckChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            CheckBox chkYearEnd = varGridEditableItem[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox;
            CheckBox chkAccountClose = varGridEditableItem[pconst_grdCompanyInformation_Accountclose].Controls[0] as CheckBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (chkAccountClose.Checked == true)
            {
                chkYearEnd.Checked = true;
            }
            else
            {
                if (chkYearEnd.Enabled == true)
                {
                    chkYearEnd.Checked = false;
                }

            }

        }

        protected void dsNatureOfBusiness_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNatureOfBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_NatureOfBusiness);
        }

        protected void chkYearEnd_CheckChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            CheckBox chkYearEnd = varGridEditableItem[pconst_grdCompanyInformation_Yearend].Controls[0] as CheckBox;
            CheckBox chkAccountClose = varGridEditableItem[pconst_grdCompanyInformation_Accountclose].Controls[0] as CheckBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (chkYearEnd.Checked == false)
            {
                chkAccountClose.Checked = false;
            }
        }
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (hdfClosingFinancialYearID.Value != "")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClosingFinancialYearID.Value), false);
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClosingFinancialYearID.Value), true);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess);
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

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                        {
                                            if (varSearchComponent[2].ToString() == txtClosingFinancialYearcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfClosingFinancialYearID);
                                                varControlArrayList.Add(txtClosingFinancialYearcode);
                                                varControlArrayList.Add(txtClosingFinancialYear);
                                                varControlArrayList.Add(dtpCFYStartdate);
                                                varControlArrayList.Add(dtpCFYEnddate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfClosingFinancialYearID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyInformation);
                                                }
                                                else
                                                {
                                                    hdfClosingFinancialYearID.Value = "";
                                                    txtClosingFinancialYearcode.Text = "";
                                                    txtClosingFinancialYear.Text = "";
                                                    dtpCFYStartdate.SelectedDate = null;
                                                    dtpCFYEnddate.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClosingFinancialYearcode);
                                                }


                                            }

                                            if (varSearchComponent[2].ToString() == txtStartingFinancialYearcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfStartingFinancialYearID);
                                                varControlArrayList.Add(txtStartingFinancialYearcode);
                                                varControlArrayList.Add(txtStartingFinancialYear);
                                                varControlArrayList.Add(dtpSFYStartdate);
                                                varControlArrayList.Add(dtpSFYEnddate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfStartingFinancialYearID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    hdfStartingFinancialYearID.Value = "";
                                                    txtStartingFinancialYearcode.Text = "";
                                                    txtStartingFinancialYear.Text = "";
                                                    dtpSFYStartdate.SelectedDate = null;
                                                    dtpSFYEnddate.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingFinancialYearcode);
                                                }

                                            }

                                            if (varSearchComponent[2].ToString() == txtNewPayrollCalendarCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfNewPayrollCalendarID);
                                                varControlArrayList.Add(txtNewPayrollCalendarCode);
                                                varControlArrayList.Add(txtNewPayrollCalendar);
                                                varControlArrayList.Add(dtpNewPayrollCalendarStartDate);
                                                varControlArrayList.Add(dtpNewPayrollCalendarEndDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfNewPayrollCalendarID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    hdfNewPayrollCalendarID.Value = "";
                                                    txtNewPayrollCalendarCode.Text = "";
                                                    txtNewPayrollCalendar.Text = "";
                                                    dtpNewPayrollCalendarStartDate.SelectedDate = null;
                                                    dtpNewPayrollCalendarEndDate.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewPayrollCalendarCode);
                                                }

                                            }
                                        }
                                        break;



                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

    }
}
