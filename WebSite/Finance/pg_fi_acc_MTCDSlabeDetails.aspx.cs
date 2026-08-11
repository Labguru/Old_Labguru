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

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_MTCDSlabeDetails : System.Web.UI.Page
    {

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSlabBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdslabbasis, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Fi_Acc_MTCDSlab = 0;
        const byte pconstDataSet_Table_Fi_Acc_MTCDSlabDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const string pconst_TCDSlabID = "TCDSlabID";
        const string pconst_LanguageID = "LanguageID";
        const string pconst_TCDID = "TCDID";
        const string pconst_TCDSlabBasisID = "TCDSlabBasisID";
        const string pconst_TCDSlabBasis = "TCDSlabBasis";
        const string pconst_Createdby = "Createdby";
        const string pconst_CreationDate = "CreationDate";
        const string pconst_ModifyBy = "ModifyBy";
        const string pconst_ModificationDate = "ModificationDate";
            
        //Grid New MinimumQuantity
        //*** Changes required grid column uniquename constants
        const string pconst_grdTCDSlabDetail_Edit = "Edit";
        const string pconst_grdTCDSlabDetail_Delete = "Delete";
        const string pconst_grdTCDSlabDetail_TCDSlabDetailID = "TCDSlabDetailID";
        const string pconst_grdTCDSlabDetail_TCDSlabID = "TCDSlabID";
        const string pconst_grdTCDSlabDetail_MinimumQuantity = "MinimumQuantity";
        const string pconst_grdTCDSlabDetail_MaximumQuantity = "MaximumQuantity";
        const string pconst_grdTCDSlabDetail_MinimumValue = "MinimumValue";
        const string pconst_grdTCDSlabDetail_MaximumValue = "MaximumValue";
        const string pconst_grdTCDSlabDetail_TCDValue = "TCDValue#";

        //*** Changes required grid column index constants
        const int pconst_grdTCDSlabDetail_ColIndex_Edit = 0;
        const int pconst_grdTCDSlabDetail_ColIndex_Delete = 1;
        const int pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity = 2;
        const int pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity = 3;
        const int pconst_grdTCDSlabDetail_ColIndex_MinimumValue = 4;
        const int pconst_grdTCDSlabDetail_ColIndex_MaximumValue = 5;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDValue = 6;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDSlabDetailID = 7;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDSlabID = 8;
        //Grid New MinimumQuantity

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvSlabBasis.ErrorMessage = (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            try
            {
                if ((grdTCDSlabDetail.EditItems.Count != 0) || (grdTCDSlabDetail.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDSlabDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_TCDValue, pconst_grdTCDSlabDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTCDSlabDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Number_Slab_Information_With_Repeated_Column(ajxmngr, grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity, pconst_grdTCDSlabDetail_MinimumQuantity, pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity, pconst_grdTCDSlabDetail_MaximumQuantity, pconst_grdTCDSlabDetail_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Number_Slab_Information_With_Repeated_Column(ajxmngr, grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_ColIndex_MinimumValue, pconst_grdTCDSlabDetail_MinimumValue, pconst_grdTCDSlabDetail_ColIndex_MaximumValue, pconst_grdTCDSlabDetail_MaximumValue, pconst_grdTCDSlabDetail_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["SlabScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_TCDDetail_From_DataSet

        private void Set_Control_TCDdetail_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDReadonly_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                txtTCDCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtTCDDescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
                txtType.Text = Sql_MyDataSet.Tables[0].Rows[0]["TCDType"].ToString();
                txtBasis.Text = Sql_MyDataSet.Tables[0].Rows[0]["TCDBasis"].ToString();
                txtAppliedOn.Text = Sql_MyDataSet.Tables[0].Rows[0]["TCDAppliedOn"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region CreateNewEmptyDataSet

        private void CreateNewEmptyDataSet()
        {
            DataSet SQL_MyDataSet = new DataSet();
            DataTable SQL_MyDataTable = new DataTable();
            SQL_MyDataTable.Columns.Add(pconst_TCDSlabID);
            SQL_MyDataTable.Columns.Add(pconst_LanguageID);
            SQL_MyDataTable.Columns.Add(pconst_TCDID);
            SQL_MyDataTable.Columns.Add(pconst_TCDSlabBasisID);
            SQL_MyDataTable.Columns.Add(pconst_TCDSlabBasis);
            SQL_MyDataTable.Columns.Add(pconst_Createdby);
            SQL_MyDataTable.Columns.Add(pconst_CreationDate);
            SQL_MyDataTable.Columns.Add(pconst_ModifyBy);
            SQL_MyDataTable.Columns.Add(pconst_ModificationDate);

            SQL_MyDataSet.Tables.Add(SQL_MyDataTable);

            Session["Fi_Acc_MTCDSlab_Dataset"] = SQL_MyDataSet;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                //Grid New MinimumQuantity
                ViewState["TCDSlabID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["TCDSlabID"];
                cmbSlabBasis.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["TCDSlabBasisID"].ToString();


                //Grid New MinimumQuantity
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDSlabID"]));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTCDSlabID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_Finance = new WS_DentaSoft.WS_Finance();

                //Grid New MinimumQuantity
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_MTCDSlabDetail_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varTCDSlabID);

                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                Session["Fi_Acc_TCDSlab_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Set_Grid_Value_From_DataSet//Grid New MinimumQuantity

        private void Set_Grid_Value_From_DataSet(int varTCDSlabID)
        {
            try
            {
                if (Search_Detail_Information(varTCDSlabID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdTCDSlabDetail.DataSource = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                    grdTCDSlabDetail.VirtualItemCount = (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdTCDSlabDetail.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                DataRow dr = null;

                //*** Screen wise changes
                if ((bool)ViewState["SlabScreenInEditMode"] == true)
                {
                    dr = Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter];
                    dr["TCDSlabBasisID"] = cmbSlabBasis.SelectedValue;
                }
                else
                {
                    dr = Sql_MyDataSet.Tables[0].NewRow();
                    dr["TCDSlabBasisID"] = cmbSlabBasis.SelectedValue;
                }

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Update Record

        private int Update_Record()
        {
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Finance = new WS_DentaSoft.WS_Finance();
            int varError_Number = 0;
            //*** Screen wise changes for parameters

            Sql_MyDataSet = null;

            //$$$ If update into database is sucessful
            if (varError_Number == 0)
            {
                //$$$ If insert into dataset is sucessful
                if (Update_Into_DataSet() == true)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                }
                //$$$ If update into dataset is not sucessful
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                }
            }
            //$$$ If update into database is not sucessful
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
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                }
            }
            return varError_Number;
        }
        #endregion

        #region Insert Record

        private int Insert_Record()
        {
            int varreturnVal = 0;

            if (Update_Into_DataSet() == true)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
            }
            else
            {
                varreturnVal = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
            }
            return varreturnVal;
        }
        #endregion

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["Fi_Acc_MTCDSlab_Dataset"] = null;
                Session["Fi_Acc_TCDSlab_Detail"] = null;

            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Fill_Combo();
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, hlnkHelp);
                    Set_Validator_Error_Message();
                    ViewState["SlabScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    //Grid New MinimumQuantity
                    ViewState["TCDID"] = Request.QueryString["TCDID"];
                    txtStatus.Text = Request.QueryString["Status"];
                    hdfStatusID.Value = Request.QueryString["StatusID"];
                    txtAmendmentNo.Text = Request.QueryString["Amendmentno"];

                    ViewState["TCDSlabID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["Amendmentno"] = 0;

                    SearchTCDDetail(Convert.ToInt32(ViewState["TCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TCDID"]));
                    SearchTCDSlabDetail(Convert.ToInt32(ViewState["TCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TCDID"]));
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDSlabID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TCDSlabID"]));

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Convert.ToByte(hdfStatusID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStatusID.Value) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                    {
                        cmbSlabBasis.Enabled = false;
                    }
                    //Grid New MinimumQuantity



                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If MinimumQuantity generation setting is automatic.

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                int varError_Number = 0;

                if ((bool)ViewState["SlabScreenInEditMode"] == true)
                {
                    varError_Number = Update_Record();
                    if (varError_Number == 0)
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
                    varError_Number = Insert_Record();
                }
            }

        }

        private void SearchTCDDetail(int varTCDID)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Finance.FI_ACC_MTCD_Search(
                        varTCDID, Convert.ToByte(ViewState["StatusID"]), 0, 0, txtTCDCode.Text.Trim(), "", 0, Convert.ToByte(txtAmendmentNo.Text), true, 0,
                        0, 0,0, "", false,false,0,out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Fi_Acc_MTCDReadonly_Dataset"] = Sql_MyDataSet;
                    Session["Fi_Acc_MTCD_Dataset_DataAdapter"] = SQL_MyDataAdapter;
                    Set_Control_TCDdetail_From_DataSet();
                    lblMessage.Text = Sql_MyDataSet.Tables[0].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Finance = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }

        }
        private void SearchTCDSlabDetail(int varTCDID)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Finance.FI_ACC_MTCDSlabDetail_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varTCDID, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records

                Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;
                Session["Fi_Acc_MTCDSlab_Dataset_DataAdapter"] = SQL_MyDataAdapter;

                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["SlabScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                }
                //$$$ If in search system not found record
                else
                {
                    CreateNewEmptyDataSet();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Finance = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        //Grid New MinimumQuantity
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdTCDSlabDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdTCDSlabDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail], pconst_grdTCDSlabDetail_Edit, pconst_grdTCDSlabDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New MinimumQuantity
        protected void grdTCDSlabDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTCDSlabDetail.DataSource = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
            }
        }

        //Grid New MinimumQuantity
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdTCDSlabDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTCDSlabDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity)
                {
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as RadNumericTextBox).ReadOnly = true;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTCDSlabDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as RadNumericTextBox), (item[pconst_grdTCDSlabDetail_TCDValue].Controls[0] as RadNumericTextBox));
                }
                else if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue)
                {
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as RadNumericTextBox).ReadOnly = false;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTCDSlabDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as RadNumericTextBox), (item[pconst_grdTCDSlabDetail_TCDValue].Controls[0] as RadNumericTextBox));
                }
            }
        }

        //Grid New MinimumQuantity
        //$$$ binds dropdown columns combo with event.
        protected void grdTCDSlabDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

            }
        }

        protected void grdTCDSlabDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            // to check whether value in slab basis combo is selected or not-----

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (cmbSlabBasis.SelectedValue == "")
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                }
            }

            //$$$ If New row or exiting row information confirmed by user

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
                Session["Fi_Acc_TCDSlab_Detail"] = null;
                Session["Fi_Acc_TCDSlab_Detail"] = (Session["Fi_Acc_TCDSlab_Detail_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (Convert.ToByte(hdfStatusID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStatusID.Value) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                    {
                        e.Canceled = true;
                    }
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (Convert.ToByte(hdfStatusID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStatusID.Value) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                    {
                        e.Canceled = true;
                    }

                    if (grdTCDSlabDetail.EditItems.Count != 0 || grdTCDSlabDetail.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New MinimumQuantity
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdTCDSlabDetail_TCDValue)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTCDSlabDetail, varItemIndex, pconst_grdTCDSlabDetail_TCDValue);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New MinimumQuantity
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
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
                                DataSet_Row[pconst_grdTCDSlabDetail_Delete] = false;
                                DataSet_Row[pconst_grdTCDSlabDetail_TCDSlabDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdTCDSlabDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdTCDSlabDetail_Edit] = true;
                                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTCDSlabDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    if (Convert.ToByte(hdfStatusID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStatusID.Value) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                    {
                        e.Canceled = true;
                    }
                    if (e.Canceled == false)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete].ToString()));
                        Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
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
                //case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                //    {
                //        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab);
                //        hdfSoftwareSubComponentID.Value = "";
                //        return;
                //    }
            }
        }
    }
}

