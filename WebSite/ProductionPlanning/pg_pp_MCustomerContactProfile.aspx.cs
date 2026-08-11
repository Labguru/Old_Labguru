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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomerContactProfile : System.Web.UI.Page
    {
        //*** Replace PP_MCustomerContactProfile_Event With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerContactProfile = 0;
        const byte pconstDataSet_Table_PP_MCustomerContactProfile_Event = 0;
        const byte pconstDataSet_Table_PP_MCustomerContactProfile_Attribute = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdEventInformation_Select = "Select";
        const string pconst_grdEventInformation_ProfileEventID = "ProfileEventID";
        const string pconst_grdEventInformation_CustomerContactProfileID = "CustomerContactProfileID";
        const string pconst_grdEventInformation_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdEventInformation_SoftwareSubComponent = "SoftwareSubComponent";

        const int pconst_grdEventInformation_ColIndex_Select = 0;
        const int pconst_grdEventInformation_ColIndex_ProfileEventID = 1;
        const int pconst_grdEventInformation_ColIndex_CustomerContactProfileID = 2;
        const int pconst_grdEventInformation_ColIndex_SoftwareSubComponentID = 3;
        const int pconst_grdEventInformation_ColIndex_SoftwareSubComponent = 4;

        const string pconst_grdAttributeInformation_Select = "Select";
        const string pconst_grdAttributeInformation_ProfileAttributeID = "ProfileAttributeID";
        const string pconst_grdAttributeInformation_ProfileEventID = "ProfileEventID";
        const string pconst_grdAttributeInformation_AttributeID = "AttributeID";
        const string pconst_grdAttributeInformation_AttributeCode = "AttributeCode";
        const string pconst_grdAttributeInformation_Attribute = "Attribute";
        const string pconst_grdAttributeInformation_ForSMS = "ForSMS";
        const string pconst_grdAttributeInformation_ForEmail = "ForEmail";
        const string pconst_grdAttributeInformation_Createdby = "Createdby";
        const string pconst_grdAttributeInformation_CreationDate = "CreationDate";
        const string pconst_grdAttributeInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAttributeInformation_ModificationDate = "ModificationDate";

        const int pconst_grdAttributeInformation_ColIndex_Select = 0;
        const int pconst_grdAttributeInformation_ColIndex_ProfileAttributeID = 1;
        const int pconst_grdAttributeInformation_ColIndex_ProfileEventID = 2;
        const int pconst_grdAttributeInformation_ColIndex_AttributeID = 3;
        const int pconst_grdAttributeInformation_ColIndex_AttributeCode = 4;
        const int pconst_grdAttributeInformation_ColIndex_Attribute = 5;
        const int pconst_grdAttributeInformation_ColIndex_ForSMS = 6;
        const int pconst_grdAttributeInformation_ColIndex_ForEmail = 7;
        const int pconst_grdAttributeInformation_ColIndex_Createdby = 8;
        const int pconst_grdAttributeInformation_ColIndex_CreationDate = 9;
        const int pconst_grdAttributeInformation_ColIndex_ModifyBy = 10;
        const int pconst_grdAttributeInformation_ColIndex_ModificationDate = 11;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MCustomerContactProfile_DataSet"] == null ? null : (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile])), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MCustomerContactProfile_DataSet"] == null ? null : (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile])), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["CustomerContactProfileID"] = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CustomerContactProfileID"].ToString(); //Grid New Code
                txtCode.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Code"].ToString();
                txtDescription.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Description"].ToString();

                chkOnlyHeadOffice.Checked = Convert.ToBoolean((ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["UseOnlyHeadOffice"]);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerContactProfileID"]), false);
                ViewState["EventSelected"] = false;
                //*** Screen wise changes

                lblCreatedBy.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ModificationDate"].ToString();

                txtRecord.Text = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1).ToString();
                lblRecord.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count.ToString();
                txtRecord_Top.Text = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1).ToString();
                lblRecord_Top.Text = (ViewState["PP_MCustomerContactProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_Event()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet).Tables[0], pconst_grdEventInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < (ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Saving_Validation_Attribute(Convert.ToBoolean((ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet).Tables[0].Rows[i][pconst_grdEventInformation_Select]), Convert.ToInt16((ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet).Tables[0].Rows[i][pconst_grdEventInformation_SoftwareSubComponentID])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_Attribute(bool varSelected, short varSoftwareSubComponentID)
        {
            DataRow[] DataRowEventWise = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet).Tables[0].Select("SoftwareSubComponentID = " + varSoftwareSubComponentID);
            if (varSelected == true && DataRowEventWise.Length > 0)
            {
                for (int i = 0; i < DataRowEventWise.Length; i++)
                {
                    if (Convert.ToBoolean(DataRowEventWise[i][pconst_grdAttributeInformation_Select]) == true)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                }
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdAttributeInformation.DataSource = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet).Tables[0].Select("SoftwareSubComponentID = " + varSoftwareSubComponentID);
                ViewState["SoftwareSubComponentID"] = varSoftwareSubComponentID;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Update_Into_Detail_DataSet_Event //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Event()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                for (int i = 0; i < grdEventInformation.Items.Count; i++)
                {
                    (ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet).Tables[0].Rows[i][pconst_grdEventInformation_Select] = (grdEventInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["PP_MCustomerContactProfile_Event_Information"] = (ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet);
                returnVal = Update_Into_Detail_DataSet_Attribute();
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            return returnVal;
        }

        #endregion

        #region Update_Into_Detail_DataSet_Attribute //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Attribute()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                DataRow[] SQL_FilteredRow = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet).Tables[0].Select("SoftwareSubComponentID = " + Convert.ToInt16(ViewState["SoftwareSubComponentID"]));
                for (int i = 0; i < grdAttributeInformation.Items.Count; i++)
                {
                    SQL_FilteredRow[i][pconst_grdAttributeInformation_Select] = (grdAttributeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_FilteredRow[i][pconst_grdAttributeInformation_ForSMS] = (grdAttributeInformation.Items[i][pconst_grdAttributeInformation_ForSMS].Controls[0] as CheckBox).Checked;
                    SQL_FilteredRow[i][pconst_grdAttributeInformation_ForEmail] = (grdAttributeInformation.Items[i][pconst_grdAttributeInformation_ForEmail].Controls[0] as CheckBox).Checked;
                }
                ViewState["PP_MCustomerContactProfile_Attribute_Information"] = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            return returnVal;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_MCustomerContactProfile_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[pvarDataSet_RowCounter]["UseOnlyHeadOffice"] = chkOnlyHeadOffice.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MCustomerContactProfile_DataSet"] = Sql_MyDataSet;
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

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                chkOnlyHeadOffice.Checked = false;

                ViewState["EventSelected"] = false;

                //Grid New Code
                ViewState["CustomerContactProfileID"] = 0;
                ViewState["SoftwareSubComponentID"] = 0;

                ViewState["EventInformation_Edit_Row"] = true;
                ViewState["AttributeInformation_Edit_Row"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerContactProfileID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MCustomerContactProfile_DataAdapter"] = null;
                ViewState["PP_MCustomerContactProfile_DataSet"] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_Attribute //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Attribute(int varCustomerContactProfileID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttributeInformation);
                    ViewState["PP_MCustomerContactProfile_Attribute_Information"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MCustomerContactProfile_Attribute_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomerContactProfile_Search_Detail_Information_Attribute(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varCustomerContactProfileID);
                    ViewState["PP_MCustomerContactProfile_Attribute_Information"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MCustomerContactProfile_Attribute_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Search_Detail_Information_Event //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Event(int varCustomerContactProfileID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEventInformation);
                    ViewState["PP_MCustomerContactProfile_Event_Information"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MCustomerContactProfile_Event_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomerContactProfile_Search_Detail_Information_Event(0, varCustomerContactProfileID);
                    ViewState["PP_MCustomerContactProfile_Event_Information"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MCustomerContactProfile_Event_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varCustomerContactProfileID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Event(varCustomerContactProfileID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEventInformation.DataSource = (DataSet)ViewState["PP_MCustomerContactProfile_Event_Information"];
                    grdEventInformation.VirtualItemCount = (ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet).Tables[0].Rows.Count;
                    grdEventInformation.DataBind();
                    ViewState["EventInformation_Edit_Row"] = true;

                    if (grdEventInformation.MasterTableView.Items.Count > 0)
                    {
                        if (grdEventInformation.MasterTableView.Items[0].Edit == true)
                        {
                            ViewState["SoftwareSubComponentID"] = (grdEventInformation.Items[0][pconst_grdEventInformation_SoftwareSubComponentID].Controls[0] as TextBox).Text;
                        }
                        else
                        {
                            ViewState["SoftwareSubComponentID"] = grdEventInformation.MasterTableView.Items[0][pconst_grdEventInformation_SoftwareSubComponentID].Text;
                        }
                        ViewState["AttributeInformation_Edit_Row"] = true;
                    }
                    else
                    {
                        ViewState["SoftwareSubComponentID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    }
                    Set_Grid_Value_From_DataSet_Attribute(varCustomerContactProfileID, varFromPageLoad);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet_Attribute(int varCustomerContactProfileID, bool varFromClearScreen)
        {
            try
            {
                Search_Detail_Information_Attribute(varCustomerContactProfileID, varFromClearScreen);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomerContactProfile_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Validator_Error_Message();
                    ViewState["EventSelected"] = false;

                    //Grid New Code
                    ViewState["CustomerContactProfileID"] = 0;
                    ViewState["SoftwareSubComponentID"] = 0;

                    ViewState["EventInformation_Edit_Row"] = true;
                    ViewState["AttributeInformation_Edit_Row"] = true;


                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerContactProfileID"]), false);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingType"] = true;
                            rqfvCode.Enabled = false;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingType"] = false;
                        }
                    }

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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet_Event() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_MCustomerContactProfile_Event_Information"] != null)
                   && (Update_Into_Detail_DataSet_Attribute() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_MCustomerContactProfile_Attribute_Information"] != null)
                    )
                {
                    //if (Saving_Validation_ClassManagement() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varCustomerContactProfileCode = "";
                    int varCustomerContactProfileID = 0;
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["PP_MCustomerContactProfile_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MCustomerContactProfile_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[pvarDataSet_RowCounter]["CustomerContactProfileID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), chkOnlyHeadOffice.Checked, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingType"]), ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet, ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MCustomerContactProfile_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), chkOnlyHeadOffice.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingType"]), out varCustomerContactProfileCode, out varCustomerContactProfileID, ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet, ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCustomerContactProfileCode;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                    //}
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                }
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdEventInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["EventInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEventInformation.PageSize; i++)
                {
                    if (i < grdEventInformation.Items.Count)
                    {
                        grdEventInformation.Items[i].Edit = true;
                    }
                }
                grdEventInformation.Rebind();
                SetSelectColumnForEvents();
                ViewState["EventInformation_Edit_Row"] = false;
            }
        }

        protected void grdEventInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
            }
        }

        protected void grdAttributeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                CheckBox chkBoxForSMS = (CheckBox)dataItem["ForSMS"].Controls[0];
                chkBoxForSMS.Enabled = (dataItem["IsSMSType"].Controls[0] as CheckBox).Checked; // enable CheckBox
                CheckBox chkBoxForEmail = (CheckBox)dataItem["ForEmail"].Controls[0];
                if (chkBoxForSMS.Enabled == true)
                {
                    chkBoxForEmail.Enabled = false; // enable CheckBox
                }
                else
                {
                    chkBoxForEmail.Enabled = true; // enable CheckBox
                }
            }
        }


        protected void grdAttributeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["AttributeInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdAttributeInformation.Items.Count; i++)
                {
                    grdAttributeInformation.Items[i].Edit = true;
                }
                grdAttributeInformation.Rebind();
                SetSelectColumnForAttributes();
                ViewState["AttributeInformation_Edit_Row"] = false;
            }
        }



        //Grid New Code
        protected void grdAttributeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttributeInformation.DataSource = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet).Tables[0].Select("SoftwareSubComponentID = " + Convert.ToInt16(ViewState["SoftwareSubComponentID"].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SoftwareSubComponentID"].ToString().Trim()));
            }
        }

        private void SetSelectColumnForEvents()
        {
            //for  Events//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["PP_MCustomerContactProfile_Event_Information"] as DataSet;
            for (int i = 0; i < grdEventInformation.Items.Count; i++)
            {
                (grdEventInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEventInformation_Select]);
            }
        }

        private void SetSelectColumnForAttributes()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet;
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("SoftwareSubComponentID = " + Convert.ToInt16(ViewState["SoftwareSubComponentID"].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SoftwareSubComponentID"].ToString().Trim()));
            for (int i = 0; i < grdAttributeInformation.Items.Count; i++)
            {
                (grdAttributeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(dr[i][pconst_grdAttributeInformation_Select]);
            }
        }

        protected void grdEventInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "RowClick")
            {
                if ((grdEventInformation.Items[e.Item.ItemIndex][pconst_grdEventInformation_SoftwareSubComponentID].Controls[0] as TextBox).Text == Convert.ToString(ViewState["SoftwareSubComponentID"]))
                {
                    e.Canceled = true;
                }
                else
                {
                    if (Update_Into_Detail_DataSet_Attribute() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (grdEventInformation.MasterTableView.Items[e.Item.ItemIndex].Edit == true)
                        {
                            ViewState["SoftwareSubComponentID"] = (grdEventInformation.Items[e.Item.ItemIndex][pconst_grdEventInformation_SoftwareSubComponentID].Controls[0] as TextBox).Text;
                        }
                        else
                        {
                            ViewState["SoftwareSubComponentID"] = grdEventInformation.MasterTableView.Items[e.Item.ItemIndex][pconst_grdEventInformation_SoftwareSubComponentID].Text;
                        }
                        ViewState["AttributeInformation_Edit_Row"] = true;
                    }
                    else
                    {
                        e.Canceled = true;
                    }
                }
                ViewState["EventSelected"] = (grdEventInformation.Items[e.Item.ItemIndex]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                grdAttributeInformation.Rebind();
            }
            e.Item.Focus();
        }

        protected void grdEventInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdEventInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["SoftwareSubComponentID"] = (grdEventInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdEventInformation_SoftwareSubComponentID].Controls[0] as TextBox).Text;
            }
            else
            {
                ViewState["SoftwareSubComponentID"] = grdEventInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdEventInformation_SoftwareSubComponentID].Text;
            }
            ViewState["AttributeInformation_Edit_Row"] = true;

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["EventSelected"] = (sender as CheckBox).Checked;

            if ((sender as CheckBox).Checked == false)
            {
                DataRow[] SQL_FilteredRow = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet).Tables[0].Select("SoftwareSubComponentID = " + Convert.ToInt32(ViewState["SoftwareSubComponentID"]));
                for (int i = 0; i < SQL_FilteredRow.Length; i++)
                {
                    SQL_FilteredRow[i][pconst_grdAttributeInformation_Select] = false;
                    SQL_FilteredRow[i][pconst_grdAttributeInformation_ForSMS] = false;
                    SQL_FilteredRow[i][pconst_grdAttributeInformation_ForEmail] = false;
                }
                ViewState["PP_MCustomerContactProfile_Attribute_Information"] = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet);
            }
            grdAttributeInformation.Rebind();
        }

        protected void grdEventInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEventInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEventInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;

                    DataRow[] SQL_FilteredRow = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet).Tables[0].Select("SoftwareSubComponentID = " + Convert.ToInt32(ViewState["SoftwareSubComponentID"]));
                    for (int i = 0; i < SQL_FilteredRow.Length; i++)
                    {
                        SQL_FilteredRow[i][pconst_grdAttributeInformation_Select] = false;
                        SQL_FilteredRow[i][pconst_grdAttributeInformation_ForSMS] = false;
                        SQL_FilteredRow[i][pconst_grdAttributeInformation_ForEmail] = false;
                    }
                    ViewState["PP_MCustomerContactProfile_Attribute_Information"] = (ViewState["PP_MCustomerContactProfile_Attribute_Information"] as DataSet);
                    grdAttributeInformation.Rebind();
                }
            }
        }


        protected void grdAttributeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["EventSelected"]) == true)
            {
                ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            }
            else
            {
                if ((sender as CheckBox).Checked == true)
                {
                    ajxmngr.Alert("Please select event information.");
                    ((sender as CheckBox).Parent.Parent as GridItem).Selected = false;
                    (sender as CheckBox).Checked = false;
                }
                else
                {
                    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
                }
            }
        }

        protected void grdAttributeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked == true)
            {
                if (Convert.ToBoolean(ViewState["EventSelected"]) == true)
                {
                    foreach (GridDataItem dataItem in grdAttributeInformation.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    ajxmngr.Alert("Please select event information.");
                    (sender as CheckBox).Checked = false;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdAttributeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if ((bool)ViewState["Search_From_TextChange"] == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCustomerContactProfile_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCustomerContactProfile_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), chkOnlyHeadOffice.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MCustomerContactProfile_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCustomerContactProfile_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MCustomerContactProfile_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count;

                    int varDeletedCustomerContactProfileID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows[pvarDataSet_RowCounter]["CustomerContactProfileID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MCustomerContactProfile_Delete(varDeletedCustomerContactProfileID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MCustomerContactProfile_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            //$$$ If last record was deleted and that was deleted suceessfully.
                            else
                            {
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_MCustomerContactProfile_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCustomerContactProfile_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MCustomerContactProfile_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomerContactProfile].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCode.Text != "" && txtDescription.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

    }
}
