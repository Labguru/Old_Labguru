using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
using System.Collections;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MAssignSO_To_DistrubutionChannel : System.Web.UI.Page
    {
        //*** Replace SD_MAssignSO_To_DistributionChannel With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name 
        //*** Add Form related Message In Table. 

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD = 0;
        const byte pconstDataSet_Table_DistributionChannel_Detail = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_AssignSOToDistributionchannel_Select = "Select";
        const string pconst_grd_AssignSOToDistributionchannel_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grd_AssignSOToDistributionchannel_DistributionChannelID = "DistributionChannelID";
        const string pconst_grd_AssignSOToDistributionchannel_DistributionChannelCode = "DistributionChannelCode@";
        const string pconst_grd_AssignSOToDistributionchannel_DistributionChannel = "DistributionChannel";
        const string pconst_grd_AssignSOToDistributionchannel_DistributionChannel1 = "DistributionChannel1";
        const string pconst_grd_AssignSOToDistributionchannel_IsDefault = "IsDefault";

        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_Select = 0;
        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_SalesOrganizationID = 1;
        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_DistributionChannelID = 2;
        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_DistributionChannelCode = 3;
        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_DistributionChannel = 4;
        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_DistributionChannel1 = 5;
        const int pconst_grd_AssignSOToDistributionchannel_ColIndex_IsDefault = 6;
        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["SD_MAssignSO_To_DistributionChannel_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MAssignSO_To_DistributionChannel_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MAssignSO_To_DistributionChannel_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varSalesOrganizationID)
        {
            try
            {
                if (Search_Detail_Information(varSalesOrganizationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAssignSOToDistributionchannel.DataSource = (DataSet)ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"];
                    grdAssignSOToDistributionchannel.DataBind();
                    ViewState["SalesOrganizationInfo_Edit_Row"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSalesOrganizationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MAssignSOToDistributionChannel_Search_Detail_Information(varSalesOrganizationID);
                ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet).Tables[0], pconst_grd_AssignSOToDistributionchannel_Select) == true)
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();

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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            DataTable Sql_MYDatatable = new DataTable();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            if (btn == BL_Common.Common.Enum_Operation_Button.Save)
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet).Tables[0], pconst_grd_AssignSOToDistributionchannel_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignSOToDistributionchannel);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_DefaultValue(ajxmngr, (ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet).Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grd_AssignSOToDistributionchannel_IsDefault, "", pconst_grd_AssignSOToDistributionchannel_Select, false, false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignSOToDistributionchannel);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objWS_SalesDistribution.Check_SD_MSalesOrganization_Deactivate(Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value)) == true)
                {
                    ajxmngr.Alert((ViewState["SD_MAssignSO_To_DistributionChannel_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                Sql_MYDatatable = (ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet).Tables[0];

                for (int i = 0; i < (ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (objWS_SalesDistribution.SD_MAssignSOToDistributionChannel_check_SD_msalesorganization_distributionchannel_IsMapped(Convert.ToInt32(hdfSalesOrganizationID.Value), Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_AssignSOToDistributionchannel_DistributionChannelID].ToString())) == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (objWS_SalesDistribution.Check_SD_MSalesOrganization_Deactivate(Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value)) == true)
                {
                    ajxmngr.Alert((ViewState["SD_MAssignSO_To_DistributionChannel_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"];

                for (int i = 0; i < grdAssignSOToDistributionchannel.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DistributionChannel_Detail].Rows[i][pconst_grd_AssignSOToDistributionchannel_IsDefault] = (grdAssignSOToDistributionchannel.Items[i][pconst_grd_AssignSOToDistributionchannel_IsDefault].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DistributionChannel_Detail].Rows[i][pconst_grd_AssignSOToDistributionchannel_Select] = (grdAssignSOToDistributionchannel.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] = SQL_MyDataSet_Detail_Information;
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
            SQL_MyDataSet_Detail_Information = ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet;
            for (int i = 0; i < grdAssignSOToDistributionchannel.MasterTableView.Items.Count; i++)
            {
                (grdAssignSOToDistributionchannel.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_AssignSOToDistributionchannel_Select]);
            }
            CheckChanged();
        }

        protected void CheckChanged()
        {
            DataTable Sql_MYDatatable = new DataTable();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            Sql_MYDatatable = (ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] as DataSet).Tables[pconstDataSet_Table_DistributionChannel_Detail];

            for (int i = 0; i < grdAssignSOToDistributionchannel.Items.Count; i++)
            {
                if (Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_AssignSOToDistributionchannel_SalesOrganizationID]) != 0)
                {
                    if (objWS_SalesDistribution.SD_MAssignSOToDistributionChannel_check_SD_msalesorganization_distributionchannel_IsMapped(Convert.ToInt32(hdfSalesOrganizationID.Value), Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_AssignSOToDistributionchannel_DistributionChannelID].ToString())) == true)
                    {
                        if (((bool)Sql_MYDatatable.Rows[i][pconst_grd_AssignSOToDistributionchannel_Select] == true))
                        {
                            (grdAssignSOToDistributionchannel.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                        }
                    }
                }
            }
        }

        protected void grdAssignSOToDistributionchannel_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }

        protected void grdAssignSOToDistributionchannel_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdAssignSOToDistributionchannel.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdAssignSOToDistributionchannel.MasterTableView.Items)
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

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode, txtSalesOrganizationCode.ID, imgbtnSearchCode.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MAssignSO_To_DistributionChannel, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MAssignSO_To_DistributionChannel_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMAssignSOToDistributionchannel);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                    {
                        hdfSalesOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                        txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                        txtSalesOrganizationDescription.Text = objLogin_Information.LoginSalesOrganization;

                        txtSalesOrganizationCode.ReadOnly = true;
                        imgbtnSearchCode.Enabled = false;
                    }
                    else
                    {
                        hdfSalesOrganizationID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        txtSalesOrganizationCode.Text = "";
                        txtSalesOrganizationDescription.Text = "";

                        txtSalesOrganizationCode.ReadOnly = false;
                        imgbtnSearchCode.Enabled = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                    }

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssignSOToDistributionchannel, null);

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdAssignSOToDistributionchannel.Columns[pconst_grd_AssignSOToDistributionchannel_ColIndex_DistributionChannel1].Visible = false;
                    }

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalesOrganizationID.Value));

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        try
                        {

                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_SalesDistribution.SD_MAssignSOToDistributionChannel_SaveDetailInformation(Convert.ToInt32(hdfSalesOrganizationID.Value),
                                                                                            (DataSet)ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"]);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalesOrganizationID.Value));
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                            }
                        }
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_SalesDistribution = null;
                        }
                    }
                }
            }
        }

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
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        Sql_MyDataSet = (DataSet)ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"];

                        int varDeleteSalesOrganizationID = Convert.ToInt32(hdfSalesOrganizationID.Value);

                        //*** Screen wise changes for parameter
                        varError_Number = objWS_SalesDistribution.SD_MAssignSOToDistributionChannel_Delete(varDeleteSalesOrganizationID, 0);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["SD_MAssignSO_To_DistributionChannel_DataSet"] = Sql_MyDataSet;

                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalesOrganizationID.Value));

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            Sql_MyDataSet.RejectChanges();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                        Sql_MyDataSet = null;
                    }
                }
            }
        }

        protected void grdAssignSOToDistributionchannel_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SalesOrganizationInfo_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdAssignSOToDistributionchannel.Items.Count; i++)
                {
                    grdAssignSOToDistributionchannel.Items[i].Edit = true;
                }
                grdAssignSOToDistributionchannel.Rebind();
                SetSelectColumn();
                ViewState["SalesOrganizationInfo_Edit_Row"] = false;
            }
        }

        protected void imgbtnSearchCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], 
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, 
                (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, 
                txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow
                //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtSalesOrganizationCode.Text.Trim(), false, (enumFilteration_Based_ON == BL_Common.Common.Enum_Filteration_Based_ON.Activated ? false : true), Convert.ToByte(enumSituationID)
                );

            hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
            txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
            txtSalesOrganizationDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value));

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MAssignSO_To_DistributionChannel);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesOrganizationCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesOrganizationID);
                                                varControlArrayList.Add(txtSalesOrganizationCode);
                                                varControlArrayList.Add(txtSalesOrganizationDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value));
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);

                                            }
                                        }
                                        break;
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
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
