using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MCustomer_BlockingCustomerInformation : System.Web.UI.Page
    {
        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        //int pvarDataSet_RowCounter;
        int pconstDataSet_Table_SD_MCustomer_BlockingCustomerInformation = 0;
        // SD_MCustomer_BlockingCustomerInformation
        //AvailiblityRule.aspx?ModuleID=" + varModuleID.value + "&Name=" + varCode.value + "

        BL_Common.Login_Information objLogin_Information;

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
               // BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr1,(ViewState["SD_MCustomer_BlockingCustomerInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MCustomer_BlockingCustomerInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["SD_MCustomer_BlockingCustomerInformation"] == null ? null : (ViewState["SD_MCustomer_BlockingCustomerInformation"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer_BlockingCustomerInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                Set_Control_Value_From_DataSet();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["Customer_BlockingCustomerID"] = 0;
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["SoftwareSubComponentID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                cmbCompany.SelectedIndex = 0;
                lblCustomerCode.Text = "";
                lblCustomerName.Text = "";
                chkAllCompanyCode.Checked = false;
                chkSelectedComanyCode.Checked = false;
                chkOrderBlock.Checked = false;
                chkDeliveryBlock.Checked = false;
                chkBillingBlock.Checked = false;
                chkBlockSalesSupport.Checked = false;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCompany, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, BL_Common.Login_Information.LoginLanguageID, BL_Common.Login_Information.LoginCompanyID, 0, BL_Common.Login_Information.LoginUserID, "", false, true);
        }

        #endregion        
        
        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            //DataSet ds = new DataSet();

            //cmbCompany.SelectedValue = ds.Tables[0].Rows[0]["CompanyID"].ToString();
            //lblCustomerCode.Text = ds.Tables[0].Rows[0]["CustomerCode"].ToString();
            //lblCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        }
        #endregion


        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ViewState["SD_MCustomer_BlockingCustomerInformation_Screen_Initial_Information_Session"] = null;
                Session["SD_MCustomer_BlockingCustomerInformation_DataAdapter"] = null;
                ViewState["SD_MCustomer_BlockingCustomerInformation_DataSet"] = null;
                ViewState["SD_MCustomer_BlockingCustomerInformation"] = null;
                
                //Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                //Session[BL_Common.Common.Const_Search_Component_Session] = null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_BlockingCustomerInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MCustomer_BlockingCustomerInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Customer_BlockingCustomerID"] = 0;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["SoftwareSubComponentID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    lblCustomerCode.Text = Request.QueryString["Code"].ToString();
                    lblCustomerName.Text = Request.QueryString["ModuleID"].ToString();

                    //Grid New Code
                    Set_Operation_Button();
                    lblMessage.Text = ""; // (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }

        }
        
        
        protected void btnSave_Click(object sender, EventArgs e)
        {
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
        }
        
        protected void btnDelete_Click(object sender, EventArgs e)
        {
        }
        
        protected void btnExit_Click(object sender, EventArgs e)
        {
        }
        
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
        }
        
        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
        }
    }
}
