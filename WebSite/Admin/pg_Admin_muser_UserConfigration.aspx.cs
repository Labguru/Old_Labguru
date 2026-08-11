
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_muser_UserConfigration : System.Web.UI.Page
    {

        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_UserConfigration = 0;

        protected void SearchDetailInformation()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                SearchResult = new BL_Common.Form_Common_Method().Search_UserConfigration(
                    Convert.ToInt32(hdfUserID.Value),
                    2, out Sql_MyDataSet,
                    out SQL_MyDataAdapter);
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_UserConfigration_DataSet"] = Sql_MyDataSet;
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                   // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                //objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                var table = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[0];
                if (table.Rows.Count > 0)
                {
                    hdfUserID.Value = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["UserID"].ToString();
                    txtUserCode.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    txtUser.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    chkAllowChargeRedoCase.Checked = Convert.ToBoolean((ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AllowChargeRedoCase"]);
                    chkAllowChangePurchaseRate.Checked = Convert.ToBoolean((ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AllowChangePurchaseRate"]);
                    cmbAccessType.SelectedValue = Convert.ToString((ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AccessTypeID"]);
                    lblModifyBy.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblModificationDate.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                    txtGrossSalary.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["GrossSalaryAmount"].ToString();
                    chkmapalldoctors.Checked = Convert.ToBoolean((ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["MapAllDoctors"]);
                    cmbLocation.SelectedValue = Convert.ToString((ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["LocationID"]);
                    txtOpenID.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["OpenID"].ToString();
                    chkAllowDiscountChange.Checked= Convert.ToBoolean((ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AllowDiscountChange"]);
                    txtViewID.Text = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["ViewID"].ToString();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        
        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_UserConfigration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                var table = (ViewState["PP_UserConfigration_DataSet"] as DataSet).Tables[0];
                if (table.Rows.Count > 0)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AllowChargeRedoCase"] = chkAllowChargeRedoCase.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AllowChangePurchaseRate"] = chkAllowChangePurchaseRate.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AccessTypeID"] = Convert.ToInt32(cmbAccessType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccessType.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["GrossSalaryAmount"] = Convert.ToDecimal(txtGrossSalary.Text);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["LocationID"] = Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["OpenID"] = Convert.ToString(txtOpenID.Text);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["AllowDiscountChange"] = chkAllowDiscountChange.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows[pvarDataSet_RowCounter]["ViewID"] = Convert.ToString(txtViewID.Text);
                    Sql_MyDataSet.AcceptChanges();
                }
                   
                ViewState["PP_UserConfigration_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                hdfUserID.Value = Request.QueryString["UserID"];
                txtUserCode.Text = Request.QueryString["UserCode"].ToString();
                txtUser.Text = Request.QueryString["UserDescription"].ToString();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
               
                try
                {
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccessType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Mobile_AccessType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    if (Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value) != 0)
                    {
                        SearchDetailInformation();
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);

                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    // objWS_ProductionPlanning = null;
                }
            
          }
      }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid == true)
            {
               
                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["PP_UserConfigration_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        //*** Screen wise changes for parameters
                        varError_Number = new BL_Common.Form_Common_Method().Insert_UserConfigration(
                            Convert.ToInt32(hdfUserID.Value),
                            chkAllowChargeRedoCase.Checked,
                            chkAllowChangePurchaseRate.Checked,
                            objLogin_Information.LoginUserID,
                            1, Convert.ToInt32(cmbAccessType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccessType.SelectedValue)
                            ,Convert.ToDecimal(txtGrossSalary.Text), chkmapalldoctors.Checked, Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue), txtOpenID.Text.Trim(),chkAllowDiscountChange.Checked,
                            txtViewID.Text.Trim());

                        Sql_MyDataSet = null;

                        if (varError_Number == 0)
                        {
                            if (Update_Into_DataSet())
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            else
                            {
                               
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If Screen is in insert mode then inseert record
                    else
                    {
                        //*** Screen wise changes for parameters

                        varError_Number = new BL_Common.Form_Common_Method().Insert_UserConfigration(
                            Convert.ToInt32(hdfUserID.Value),
                            chkAllowChargeRedoCase.Checked,
                            chkAllowChangePurchaseRate.Checked,
                            objLogin_Information.LoginUserID,
                            1, Convert.ToInt32(cmbAccessType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccessType.SelectedValue)
                            ,Convert.ToDecimal(txtGrossSalary.Text),chkmapalldoctors.Checked, Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue), txtOpenID.Text.Trim(),chkAllowDiscountChange.Checked, 
                            txtViewID.Text.Trim());

                        if (varError_Number == 0)
                        {
                           
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " ";
                        }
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
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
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
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                }
                finally
                {
                    //objWS_ProductionPlanning = null;

                }
            }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //MIlind
    }
}


