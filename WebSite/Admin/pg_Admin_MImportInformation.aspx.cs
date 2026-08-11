using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.IO;
using System.Collections;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MImportInformation : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MImportInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], ((DataSet)Session["Admin_MCalendar_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MImportInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MImportInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_DownLoad_File_Url();
                    Fill_Combo();
                    Set_Enable_Disable_Buttons();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBusinessProcess, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MImportInformation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true);
        }

                
        protected void Set_Enable_Disable_Buttons()
        {
            if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == 0)
            {
                hplDownLoad.Enabled = false;
                fuBtnUpload.Enabled = false;
                btnSave.Enabled = false;
            }
            else
            {
                hplDownLoad.Enabled = true;
                fuBtnUpload.Enabled = true;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        private void Set_DownLoad_File_Url()
        {
            if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Attendance)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Employee_Attendance.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Customer.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Customer_Office.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Contact_Info)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Customer_Office_Contact.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Prospect.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect_Branch_Info)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Prospect_Office.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect_Branch_Contact_Info)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Prospect_Office_Contact.xls";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Supplier_OpeningBalanceDocument.xlsx";
            }
            else if (Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument)
            {
                hplDownLoad.NavigateUrl = "~/Import File/Customer_OpeningBalanceDocument.xlsx";
            }
            else
            {
                hplDownLoad.NavigateUrl = "~/Import File/Customer_Credit_Outstanding.xls";
            }
        }

        private void Clear_Page_Control()
        {
            grdUploadError.Visible = false;
            btnShowError.Visible = true;
            btnHideError.Visible = false;
            btnShowError.Enabled = false;
            btnSave.Enabled = false;
            cmbBusinessProcess.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            Set_Enable_Disable_Buttons();

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
        }

        protected void cmbBusinessProcess_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            grdUploadError.Visible = false;
            btnShowError.Visible = true;
            btnHideError.Visible = false;
            Set_Enable_Disable_Buttons();
            Set_DownLoad_File_Url();
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MImportInformation));
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }

        protected void fuBtnpath_DataBinding(object sender, EventArgs e)
        {
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Session["Grid_Result"] = null;
            grdUploadError.Visible = false;
            btnShowError.Visible = true;
            btnHideError.Visible = false;

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;
                  
                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }

                    btnSave.Enabled = true;
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;
                    btnSave.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MImportInformation, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert);
                }
                else
                {
                    ajxmngr.Alert((Session["Admin_MImportInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session["Admin_MImportInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
            }
        }
        protected void btnShowError_Click(object sender, EventArgs e)
        {
            grdUploadError.Visible = true;
            grdUploadError.Rebind();
            btnShowError.Visible = false;
            btnHideError.Visible = true;
        }
        protected void btnHideError_Click(object sender, EventArgs e)
        {
            grdUploadError.Visible = false;
            btnShowError.Visible = true;
            btnHideError.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                DataSet ds_result = new DataSet();
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                ds_result = objWS_Admin.Admin_Import_Information(Convert.ToInt16(cmbBusinessProcess.SelectedValue), ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(), objLogin_Information.LoginUserID);
                if (ds_result.Tables[0].Rows.Count != 0)
                {
                    ajxmngr.Alert((Session["Admin_MImportInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    Session["Grid_Result"] = ds_result;
                    btnShowError.Enabled = true;
                    btnSave.Enabled = false;
                }
                else
                {
                    lblMessage.Text = (Session["Admin_MImportInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                    Clear_Page_Control();
                }
            }
            catch (Exception ex) 
            {
                ajxmngr.Alert((Session["Admin_MImportInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString() +" error: " + ex.Message);
                Clear_Page_Control();
            }
        }
        protected void grdUploadError_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind || (e.RebindReason == GridRebindReason.PostBackEvent))
            {
                grdUploadError.MasterTableView.DataSource = (Session["Grid_Result"] as DataSet);
            }
        }
        protected void grdUploadError_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

        }

        protected void grdUploadError_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridCommandItem)
            {
                e.Item.PrepareItemStyle(); //needed to span the image over the CommandItem cells
            }

        }

    }
}
