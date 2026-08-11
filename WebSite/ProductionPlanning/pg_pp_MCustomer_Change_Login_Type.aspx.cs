using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer_Change_Login : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerChangeLogin = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                
                rqfvCompanyCustomer.ErrorMessage = (ViewState["PP_MCustomer_Change_Login_Type_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvFinancialYear.ErrorMessage = (ViewState["PP_MCustomer_Change_Login_Type_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompanyCustomer, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_Customer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginCustomerID, false, true);            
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerChangeLoginType, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_Change_Login_Type_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerChangeLoginType, hlnkHelp);
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    
                    
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCompanyCustomer);

                    //if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //{
                    //    //rqfvCuCode.Enabled = false;
                    //    ViewState["AutomaticNumberingSystem"] = true;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    //}
                    //else
                    //{
                    //    ViewState["AutomaticNumberingSystem"] = false;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    //}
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

        protected void cmbCompanyCustomer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCompanyCustomer.SelectedValue != "0")
            {                
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User), Convert.ToInt32(cmbCompanyCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompanyCustomer.SelectedValue), true);                
                //Search_CompanyDetail();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCompanyCustomer);                
            }
            else
            {
                cmbFinancialYear.Items.Clear();             
            }

        }
        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                Set_Login_Property();
                ajxmngr.Alert((ViewState["PP_MCustomer_Change_Login_Type_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            }
        }
        private void Set_Login_Property()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {             
                objLogin_Information.LoginFinancialYearID = Convert.ToInt32(cmbFinancialYear.SelectedValue);
                objLogin_Information.LoginFinancialYear = cmbFinancialYear.SelectedItem.Text;
                objLogin_Information.LoginCompanyID = Convert.ToInt32(cmbCompanyCustomer.SelectedValue);
                objLogin_Information.LoginCompany = cmbCompanyCustomer.SelectedItem.Text;
                
                Set_Advance_Login_Property();
                objLogin_Information.LoginReferenceID = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);
                objLogin_Information.NullDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["NullDate"]);
                objLogin_Information.ServerDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ServerDate"]);
                objLogin_Information.MultiLanguageSupported = Convert.ToBoolean((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["MultiLanguageSupported"]);
                objLogin_Information.AmendmentIsCompulsory = Convert.ToBoolean((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AmendmentIsCompulsary"]);
                               
                objLogin_Information.CompanyFinYearStartingDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFYStartingDate"]);
                objLogin_Information.CompanyFinYearEndingDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFYEndingDate"]);
                objLogin_Information.LoginFinYearStartingDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYStartingDate"]);
                objLogin_Information.LoginFinYearEndingDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYEndingDate"]);
                objLogin_Information.FinancialYearClose = Convert.ToBoolean((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["YearEnd"]);
                //objLogin_Information.LoginCompanyFinYearReferenceID = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);
                objLogin_Information.LoginCompanyCode = (Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginCompanyCode"].ToString();
                objLogin_Information.LoginOrganizationUnitCode = (Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginOrganizationUnitCode"].ToString();
                         
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Set_Advance_Login_Property()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_MyDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_set_login_property";
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", Convert.ToInt32(cmbCompanyCustomer.SelectedValue == "" ? "0" : cmbCompanyCustomer.SelectedValue));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCalendarID", Convert.ToInt32(cmbFinancialYear.SelectedValue == "" ? "0" : cmbFinancialYear.SelectedValue));

                SQL_MyDataAdapter.Fill(SQL_MyDataSet);
                Session["Set_Advance_Login_Property"] = SQL_MyDataSet;
            }
            catch (Exception ex)
            {
                SQL_MyDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataSet = null;
            }
        }
    }
}
