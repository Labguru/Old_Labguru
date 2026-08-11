using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_Update_FormDetail : System.Web.UI.Page
    {

        #region Varible_Declaration

        const byte pconstDataSet_Table_UpdateForm = 0;
        const byte pconstDataSet_Table_UpdateForm_Detail = 0;


        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdUpdateFormDetail_Select = "Select";
        const int pconst_grdUpdateFormDetail_ColIndex_Select = 0;
        const string pconst_grdItemInformation_FormSerialNo = "FormSerialNo";
        const string pconst_grdItemInformation_FormIssueDate = "FormIssueDate";

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session["FI_ACC_Update_Detail_DataSet"] != null)
                {
                    (Session["FI_ACC_Update_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdUpdateFormDetail.DataSource = (Session["FI_ACC_Update_Detail_DataSet"] as DataSet).Tables[0];
                    grdUpdateFormDetail.DataBind();

                    //grdUpdateFormDetail.DataSource = "";
                    //grdUpdateFormDetail.DataBind();
                }
                cmbPage.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-7).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;
                    ViewState["SetReadOnlyColumn_JobDispatch"] = true;

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_Update_FormDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdUpdateFormDetail);
                    Session["FI_ACC_Update_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdUpdateFormDetail.DataSource = SQL_MyDataSet_Detail_Information;
                    grdUpdateFormDetail.DataBind();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            try
            {
                if (cmbPage.SelectedValue == "")
                {
                    ajxmngr.Alert("Please Provide Page");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPage);
                    return;
                }
                else
                {
                    DataSet ds = new DataSet();
                    ds = objWS_Account.Update_FormDetail(Convert.ToInt32(cmbPage.SelectedValue == "" ? "0" : cmbPage.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginCompanyID);
                    if (ds != null)
                    {
                        Session["FI_ACC_Update_Detail_DataSet"] = ds;
                        grdUpdateFormDetail.DataSource = Session["FI_ACC_Update_Detail_DataSet"];
                        grdUpdateFormDetail.DataBind();
                        ViewState["SetReadOnlyColumn_JobDispatch"] = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }
        protected void cmbPage_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void grdUpdateFormDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUpdateFormDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUpdateFormDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdUpdateFormDetail_MobileNumber].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                //(item[pconst_grdUpdateFormDetail_MobileNumber].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;             
            }
        }
        protected void grdUpdateFormDetail_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_JobDispatch"] == true)
            {

                for (int i = 0; i < grdUpdateFormDetail.Items.Count; i++)
                {
                    grdUpdateFormDetail.Items[i].Edit = true;
                }
                grdUpdateFormDetail.Rebind();
                ViewState["SetReadOnlyColumn_JobDispatch"] = false;
            }
        }

        protected void grdUpdateFormDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUpdateFormDetail.DataSource = (Session["FI_ACC_Update_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdUpdateFormDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)Session["FI_ACC_Update_Detail_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        }

        protected void lnkbtnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_ACC_Update_Detail_DataSet"] != null))
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int varItemIndex = 0;
                varItemIndex = item.ItemIndex;
                if (((item["FormSerialNo"].Controls[0] as TextBox).Text) != "")
                {
                    if (((item["FormIssueDate"].Controls[0] as RadDatePicker).SelectedDate) != null)
                    {
                        string varTransactionNumber = "";
                        varTransactionNumber = ((item["TransactionNumber"].Controls[0] as TextBox).Text).ToString();
                        int varReferenceID = 0;
                        varReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as TextBox).Text);

                        DateTime varFormIssueDate;
                        varFormIssueDate = Convert.ToDateTime((item["FormIssueDate"].Controls[0] as RadDatePicker).SelectedDate);
                        string varFormSerialNo = "";
                        varFormSerialNo = ((item["FormSerialNo"].Controls[0] as TextBox).Text).ToString();

                        DataSet ds = new DataSet();
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        objWS_Account = new WS_DentaSoft.WS_Account();
                        ds = objWS_Account.Update_Form_Row(Convert.ToInt32(cmbPage.SelectedValue == "" ? "0" : cmbPage.SelectedValue), varTransactionNumber, varReferenceID, varFormIssueDate, varFormSerialNo);
                        btnGetDetails_Click(sender, e);
                    }
                    else
                    {
                        ajxmngr.Alert("Please Privide Form Issue Date.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUpdateFormDetail, varItemIndex, pconst_grdItemInformation_FormIssueDate, false);
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Privide Form Serial No.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUpdateFormDetail, varItemIndex, pconst_grdItemInformation_FormSerialNo, false);
                }
            }

        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataSet_Detail_Information = (Session["FI_ACC_Update_Detail_DataSet"] as DataSet);
                for (int i = 0; i < grdUpdateFormDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdUpdateFormDetail.PageSize * grdUpdateFormDetail.CurrentPageIndex) + i][pconst_grdItemInformation_FormSerialNo] = (grdUpdateFormDetail.Items[i][pconst_grdItemInformation_FormSerialNo].Controls[0] as TextBox).Text;
                    if ((grdUpdateFormDetail.Items[i][pconst_grdItemInformation_FormIssueDate].Controls[0] as RadDatePicker).SelectedDate != null)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdUpdateFormDetail.PageSize * grdUpdateFormDetail.CurrentPageIndex) + i][pconst_grdItemInformation_FormIssueDate] = Convert.ToDateTime((grdUpdateFormDetail.Items[i][pconst_grdItemInformation_FormIssueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.ServerDate : (grdUpdateFormDetail.Items[i][pconst_grdItemInformation_FormIssueDate].Controls[0] as RadDatePicker).SelectedDate);         
                    }
                    
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["FI_ACC_Update_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                grdUpdateFormDetail.DataSource = Session["FI_ACC_Update_Detail_DataSet"];
                grdUpdateFormDetail.DataBind();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
