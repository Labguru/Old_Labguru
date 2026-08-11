using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;

namespace DentaSoft.Pages
{
    public partial class pg_pp_TJobDeliveryDetails : System.Web.UI.Page
    {
        ////*** Replace HR_MDepartment With the your table name
        ////*** Replace WS_HR With Your Module Name 
        ////*** Add Form related Message In Table.
        //#region Varibles_Declaration

        //const byte pconstDataSet_Table_Department = 0;

        ////*** Changes required if module is different
        //WS_DentaSoft.WS_HR objWS_HR;

        //int pvarDataSet_RowCounter;
        //bool pvarScreenInEditMode;
        //bool pvarAutomaticNumberingSystem;

        //#endregion

        //#region Set_Validator_Message

        //private void Set_Validator_Error_Message()
        //{
        //    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
        //    try
        //    {
        //        SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["HR_MDepartment_Screen_Initial_Information_Session"];

        //        //*** Screen wise changes
        //        rqfvCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
        //        rqfvDescription.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
        //        rqfvCostCenter.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();

        //        //$$$ If code generation setting is automatic.
        //        if ((bool)ViewState["AutomaticNumberingSystem"] == true)
        //        {
        //            rqfvCode.Enabled = false;
        //        }
        //        //*** Screen wise changes
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    finally
        //    {
        //        SQL_MyScreenInitialInformation_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Set_Navigate_Button

        //protected void Set_Navigate_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button((DataSet)Session["HR_MDepartment_DataSet"], (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Set_Operation_Button

        //private void Set_Operation_Button()
        //{
        //    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (DataSet)Session["HR_MDepartment_Screen_Initial_Information_Session"], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton);
        //        Set_Navigate_Button();
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Set_Control_Value_From_DataSet

        //private void Set_Control_Value_From_DataSet()
        //{
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["HR_MDepartment_DataSet"];
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //        //*** Screen wise changes
        //        txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Code"].ToString();
        //        txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Description"].ToString();
        //        //cmbCostCenter.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["CostCenterID"]).ToString();
        //        chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Deactivate"]);
        //        txtParticulars.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Particulars"]).ToString();
        //        //*** Screen wise changes

        //        lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
        //        lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
        //        lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
        //        lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

        //        txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
        //        lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count.ToString();
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }
        //}

        //#endregion

        //#region Update_Into_DataSet

        //protected bool Update_Into_DataSet()
        //{
        //    bool varReturnVal = true;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["HR_MDepartment_DataSet"];
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //        //*** Screen wise changes
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
        //        //Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToByte(cmbCostCenter.SelectedValue);
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text;
        //        //*** Screen wise changes

        //        Sql_MyDataSet.AcceptChanges();
        //        Session["HR_MDepartment_DataSet"] = Sql_MyDataSet;
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;

        //        varReturnVal = false;
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }

        //    return varReturnVal;
        //}

        //#endregion

        //#region Delete_From_DataSet

        //protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        //{
        //    bool varReturnVal = true;
        //    try
        //    {
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter].Delete();
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;

        //        varReturnVal = false;
        //    }
        //    return varReturnVal;
        //}

        //#endregion

        //#region Clear_Page_Control

        //private void Clear_Page_Control()
        //{
        //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //    try
        //    {
        //        //*** Screen wise changes
        //        txtCode.Text = "";
        //        txtDescription.Text = "";
        //        this.cmbCostCenter.Text = "";
        //        chkDeactivate.Checked = false;
        //        txtParticulars.Text = "";
        //        //*** Screen wise changes

        //        lblCreatedBy.Text = "";
        //        lblCreationDate.Text = "";
        //        lblModificationDate.Text = "";
        //        lblModifyBy.Text = "";

        //        lblRecord.Text = "";
        //        txtRecord.Text = "";

        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

        //        pvarScreenInEditMode = false;
        //        ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

        //        pvarDataSet_RowCounter = -1;
        //        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

        //        Session["HR_MDepartment_DataAdapter"] = null;
        //        Session["HR_MDepartment_DataSet"] = null;

        //        //*** Screen wise changes set focus on first control of page.
        //        //$$$ If code generation setting is automatic.
        //        if ((bool)ViewState["AutomaticNumberingSystem"] == true)
        //        {
        //            txtCode.ReadOnly = true;
        //            txtDescription.Focus();
        //        }
        //        else
        //        {
        //            txtCode.Focus();
        //        }
        //    }
        //    catch
        //    {
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
        //    }
        //    finally
        //    {
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!Page.IsPostBack)
            //{
            //    FillCombo();

            //    //objWS_HR = new DentaSoft.WebRef_Admin.WS_HR();
            //    objWS_HR = new WS_DentaSoft.WS_HR();
            //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    try
            //    {
            //        DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            //        //*** Screen wise changes for softwaresubcomponent
            //        SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID);
            //        Session["HR_MDepartment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

            //        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutoCodeIncrement].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutoCodeIncrement].Rows[0]["ManualNumberingtypeIsDefault"] == false))
            //        {
            //            pvarAutomaticNumberingSystem = true;
            //        }
            //        ViewState["AutomaticNumberingSystem"] = pvarAutomaticNumberingSystem;

            //        Set_Validator_Error_Message();

            //        pvarScreenInEditMode = false;
            //        ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

            //        pvarDataSet_RowCounter = -1;
            //        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

            //        Set_Operation_Button();

            //        //*** Screen wise changes set focus on first control of page.
            //        //$$$ If code generation setting is automatic.
            //        if (pvarAutomaticNumberingSystem == true)
            //        {
            //            txtCode.ReadOnly = true;
            //            txtDescription.Focus();
            //        }
            //        else
            //        {
            //            txtCode.Focus();
            //        }

            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            //    }
            //    catch
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_HR = null;
            //        Sql_MyCommonErrorMessage_DataSet = null;
            //    }
            //}
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Page.Validate();
            //if (Page.IsValid)
            //{
            //    //objWS_HR = new DentaSoft.WebRef_Admin.WS_HR();
            //    objWS_HR = new WS_DentaSoft.WS_HR();
            //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //    string varDepartmentCode;
            //    int varError_Number = 0;

            //    try
            //    {
            //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //        byte varCostCenter;
            //        if ((cmbCostCenter.SelectedValue) == "")
            //            varCostCenter = 0;
            //        else
            //            varCostCenter = Convert.ToByte(cmbCostCenter.SelectedValue);
            //        //$$$ If Screen is in insert mode then inseert record
            //        if ((bool)ViewState["ScreenInEditMode"] == false)
            //        {
            //            //*** Screen wise changes for parameters
            //            varError_Number = objWS_HR.HR_MDepartment_Insert(BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, objLogin_Information.ReferenceID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, varCostCenter, txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varDepartmentCode);

            //            //$$$ If insert into database is sucessful
            //            if (varError_Number == 0)
            //            {
            //                Clear_Page_Control();
            //                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varDepartmentCode;
            //            }
            //            //$$$ If insert into database is not sucessful
            //            else
            //            {
            //                //$$$ If Unique Key Violation 
            //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
            //                }
            //                //$$$ If Other than Unique Key Violation 
            //                else
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If Screen is in edit mode then update record
            //        else
            //        {
            //            DataSet Sql_MyDataSet = new DataSet();
            //            Sql_MyDataSet = (DataSet)Session["HR_MDepartment_DataSet"];

            //            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            //            //*** Screen wise changes for parameters
            //            varError_Number = objWS_HR.HR_MDepartment_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["DepartmentID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, varCostCenter, txtParticulars.Text.Trim(), objLogin_Information.LoginUserID);

            //            Sql_MyDataSet = null;

            //            //$$$ If update into database is sucessful
            //            if (varError_Number == 0)
            //            {
            //                //$$$ If insert into dataset is sucessful
            //                if (Update_Into_DataSet())
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
            //                }
            //                //$$$ If update into dataset is not sucessful
            //                else
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();

            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If update into database is not sucessful
            //            else
            //            {
            //                //$$$ If Unique Key Violation 
            //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
            //                }
            //                //$$$ If Other than Unique Key Violation 
            //                else
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        //$$$ If Screen is in insert mode
            //        if ((bool)ViewState["ScreenInEditMode"] == false)
            //        {
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
            //        }
            //        //$$$ If Screen is in edit mode
            //        else
            //        {
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //        }
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_HR = null;
            //        Sql_MyCommonErrorMessage_DataSet = null;
            //    }
            //}
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //objWS_HR = new WS_DentaSoft.WS_HR();
            //SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //DataSet Sql_MyDataSet = new DataSet();
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //try
            //{
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    // temp for the cost center
            //    int varCostCenter = 0;

            //    //*** Screen wise changes for parameter
            //    Sql_MyDataSet = objWS_HR.HR_MDepartment_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, objLogin_Information.ReferenceID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, varCostCenter, true, out SQL_MyDataAdapter);

            //    //$$$ If in search system found records
            //    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
            //    {
            //        Session["HR_MDepartment_DataSet"] = Sql_MyDataSet;
            //        Session["HR_MDepartment_DataAdapter"] = SQL_MyDataAdapter;

            //        pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
            //        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

            //        pvarScreenInEditMode = true;
            //        ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

            //        Set_Control_Value_From_DataSet();
            //        Set_Operation_Button();

            //        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count.ToString() + " " + Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            //    }
            //    //$$$ If in search system not found record
            //    else
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
            //    }
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            //}
            //finally
            //{
            //    objWS_HR = null;
            //    Sql_MyDataSet = null;
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //    SQL_MyDataAdapter = null;
            //}
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //objWS_HR = new DentaSoft.WebRef_Admin.WS_HR();
            //objWS_HR = new WS_DentaSoft.WS_HR();

            //int varError_Number = 0;

            //DataSet Sql_MyDataSet = new DataSet();
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //try
            //{
            //    Sql_MyDataSet = (DataSet)Session["HR_MDepartment_DataSet"];
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count;

            //    int varDeletedDepartmentID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows[pvarDataSet_RowCounter]["DepartmentID"]; ;

            //    //$$$ If delete from dataset is successful
            //    if (Delete_From_DataSet(Sql_MyDataSet))
            //    {
            //        //*** Screen wise changes for parameter
            //        varError_Number = objWS_HR.HR_MDepartment_Delete(varDeletedDepartmentID);

            //        //$$$ If delete from database is successful
            //        if (varError_Number == 0)
            //        {
            //            Sql_MyDataSet.AcceptChanges();
            //            Session["HR_MDepartment_DataSet"] = Sql_MyDataSet;

            //            //$$$ If only one record was present and that was deleted suceessfully.
            //            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //            {
            //                Clear_Page_Control();
            //                Set_Operation_Button();
            //            }
            //            //$$$ If last record was deleted and that was deleted suceessfully.
            //            else if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //            {
            //                ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //            }

            //            Set_Control_Value_From_DataSet();
            //            Set_Navigate_Button();

            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //        }
            //        //$$$ If delete from database is not successful
            //        else
            //        {
            //            Sql_MyDataSet.RejectChanges();
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //        }
            //    }
            //    //$$$ If delete from dataset is not successful
            //    else
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //    }
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //}
            //finally
            //{
            //    objWS_HR = null;
            //    Sql_MyDataSet = null;
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //try
            //{
            //    ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

            //    Set_Control_Value_From_DataSet();
            //    Set_Navigate_Button();

            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            //}
            //finally
            //{
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //try
            //{
            //    ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
            //    Set_Control_Value_From_DataSet();
            //    Set_Navigate_Button();

            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            //}
            //finally
            //{
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            //int varMoveToRecordCounter;
            //DataSet Sql_MyDataSet = new DataSet();
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //try
            //{
            //    Sql_MyDataSet = (DataSet)Session["HR_MDepartment_DataSet"];
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

            //    //$$$ If provided record count information valid.
            //    if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count) && ((varMoveToRecordCounter) >= 0))
            //    {
            //        ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
            //        Set_Control_Value_From_DataSet();
            //        Set_Navigate_Button();

            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
            //    }
            //    //$$$ If provided record count information is not valid.
            //    else
            //    {
            //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
            //    }
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            //}
            //finally
            //{
            //    Sql_MyDataSet = null;
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
        //    Clear_Page_Control();
        //    Set_Operation_Button();
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            ////$$$ If Screen in edit mode
            //if ((bool)ViewState["ScreenInEditMode"] == true)
            //{

            //    DataSet Sql_MyDataSet = new DataSet();
            //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            //    try
            //    {
            //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //        SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MDepartment_DataAdapter"];

            //        SQL_MyDataAdapter.Fill(Sql_MyDataSet);

            //        //$$$ If in search system found records
            //        if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
            //        {
            //            Session["HR_MDepartment_DataSet"] = Sql_MyDataSet;

            //            if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count)
            //            {
            //                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
            //                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
            //            }
            //            Set_Control_Value_From_DataSet();
            //            Set_Operation_Button();

            //            lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Department].Rows.Count.ToString() + " " + Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            //        }
            //        //$$$ If in search system not found records
            //        else
            //        {
            //            Clear_Page_Control();
            //            Set_Operation_Button();
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        Sql_MyDataSet = null;
            //        Sql_MyCommonErrorMessage_DataSet = null;
            //        SQL_MyDataAdapter = null;
            //    }
            //}
            ////$$$ If Screen in insert mode
            //else
            //{
            //    Clear_Page_Control();
            //    Set_Operation_Button();
            //}
        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            //string sSearchText = string.Empty;
            //string windowsize = string.Empty;
            ////if (this.ddlHospitals.SelectedValue != GeneralConstants.SELECT)
            ////{
            ////    sSearchText = this.ddlHospitals.SelectedItem.Text;
            ////}

            //windowsize = "width=632,height=386";
            //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        }

        protected void FillCombo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCostCenter, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCostCenter, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }


        protected void grdTeethNumberInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdTeethNumberInformation.DataSource = GetDataTable("SELECT top 10 Discontinued AS [ImpressionCode], Discontinued AS [EmployeeName], ProductName AS [Unit], ProductName AS [Color], productname AS [GT], Productname As [RT], productname as [R1GT], productname as [R1RT], productname as [R2GT], productname as [R2RT]FROM Table_1");
        }

        protected void grdTeethNumberInformation_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem item in grdTeethNumberInformation.Items)
                for (int i = 0; i <= 0; i++)
                {
                    item.Edit = true;
                }
            grdTeethNumberInformation.Rebind();
        }

        protected void grdChargesInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdChargesInformation.DataSource = GetDataTable("SELECT top 10 Discontinued AS [ImpressionCode], Discontinued AS [EmployeeName], ProductName AS [Unit], ProductName AS [Color], productname AS [GT], Productname As [RT], productname as [R1GT], productname as [R1RT], productname as [R2GT], productname as [R2RT]FROM Table_1");
        }

        protected void grdChargesInformation_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem item in grdChargesInformation.Items)
                for (int i = 0; i <= 0; i++)
                {
                    item.Edit = true;
                }
            grdChargesInformation.Rebind();
        }
        //protected void btnToothSelection_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("pg_pp_MToothSelection.aspx");
        //}
       
    }
}
