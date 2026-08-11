using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MClassManagement : System.Web.UI.Page
    {
        //*** Replace Admin_MClassManagement With the your table name
        //*** Replace WS_Admin With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_ClassManagement = 0;

        //*** Changes required if module is different
        int pvarDataSet_RowCounter;
        WS_DentaSoft.WS_Admin objWS_Admin;

        const string pconst_grdModuleInformation_Select = "Select";
        const string pconst_grdModuleInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdModuleInformation_SoftwareComponent = "SoftwareComponent";
        const string pconst_grdModuleInformation_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdModuleInformation_SoftwareSubComponent = "SoftwareSubComponent";
        const string pconst_grdModuleInformation_IsDefault = "IsDefault";
        const string pconst_grdModuleInformation_Createdby = "CreatedBy";
        const string pconst_grdModuleInformation_CreationDate = "CreationDate";
        const string pconst_grdModuleInformation_ModifyBy = "ModifyBy";
        const string pconst_grdModuleInformation_ModificationDate = "ModificationDate";

        const int pconst_grdModuleInformation_ColIndex_Select = 0;
        const int pconst_grdModuleInformation_ColIndex_ClassManagementID = 1;
        const int pconst_grdModuleInformation_ColIndex_SoftwareComponent = 2;
        const int pconst_grdModuleInformation_ColIndex_SoftwareSubComponentID = 3;
        const int pconst_grdModuleInformation_ColIndex_SoftwareSubComponent = 4;
        const int pconst_grdModuleInformation_ColIndex_IsDefault = 4;
        const int pconst_grdModuleInformation_ColIndex_Createdby = 5;
        const int pconst_grdModuleInformation_ColIndex_CreationDate = 6;
        const int pconst_grdModuleInformation_ColIndex_ModifyBy = 7;
        const int pconst_grdModuleInformation_ColIndex_ModificationDate = 8;
        
        const string pconst_grdAttributeInformation_Select = "Select";
        const string pconst_grdAttributeInformation_SequenceNo = "SequenceNo";
        const string pconst_grdAttributeInformation_Description1 = "Description1";
        const string pconst_grdAttributeInformation_Compulsory = "Compulsory";
        const string pconst_grdAttributeInformation_MultiSite = "MultiSite";
        const string pconst_grdAttributeInformation_Multipage = "Multipage";
        const string pconst_grdAttributeInformation_ConsiderRecordInfo = "ConsiderRecordInfo";
        const string pconst_grdAttributeInformation_FormatType = "FormatType";
        const string pconst_grdAttributeInformation_ValidRange = "ValidRange";
        const string pconst_grdAttributeInformation_AttributeID = "AttributeID";
        const string pconst_grdAttributeInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdAttributeInformation_ClassAttributeID = "ClassAttributeID";

        const int pconst_grdAttributeInformation_ColIndex_select = 0;
        const int pconst_grdAttributeInformation_ColIndex_SequenceNo = 1;
        const int pconst_grdAttributeInformation_ColIndex_ClassAttributeID = 2;
        const int pconst_grdAttributeInformation_ColIndex_SerialNo = 3;
        const int pconst_grdAttributeInformation_ColIndex_Code = 4;
        const int pconst_grdAttributeInformation_ColIndex_Description = 5;
        const int pconst_grdAttributeInformation_ColIndex_Description1 = 6;
        const int pconst_grdAttributeInformation_ColIndex_Compulsory = 7;
        const int pconst_grdAttributeInformation_ColIndex_MultiSite = 8;
        const int pconst_grdAttributeInformation_ColIndex_Multipage = 9;
        const int pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo = 10;
        const int pconst_grdAttributeInformation_ColIndex_FormatType = 11;
        const int pconst_grdAttributeInformation_ColIndex_Validrange = 12;
        const int pconst_grdAttributeInformation_ColIndex_Createdby = 13;
        const int pconst_grdAttributeInformation_ColIndex_CreationDate = 14;
        const int pconst_grdAttributeInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdAttributeInformation_ColIndex_ModificationDate = 16;
        const int pconst_grdAttributeInformation_ColIndex_AttributeID = 17;
        const int pconst_grdAttributeInformation_ColIndex_ClassManagementID = 18;

        const string pconst_grdValidRangeInformation_Select = "Select";
        const string pconst_grdValidRangeInformation_Value = "Value";
        const string pconst_grdValidRangeInformation_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grdValidRangeInformation_ClassValidRangeID = "ClassValidRangeID";
        const string pconst_grdValidRangeInformation_IsDefault = "IsDefault";
        // const int pconst_grdAttributeInformation_ColIndex_Description1 = 5;
        const int pconst_grdValidRangeInformation_ColIndex_value1 = 2;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvDescription.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvClassType.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCopyFromCode.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvClassType1.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCode.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvSubType.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvSubType1.ErrorMessage = (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvSubType.Enabled = false;
                rqfvSubType1.Enabled = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Admin_MClassManagement_DataSet"] == null ? null : (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement])), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Admin_MClassManagement_DataSet"] == null ? null : (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement])), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                ViewState["ClassManagementID"] = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ClassManagementID"].ToString(); //Grid New Code
                cmbClassType.SelectedValue = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["InfoTypeID"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassSubtype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_InfoSubtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbClassType.SelectedValue), true);
                cmbClassSubtype.SelectedValue = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["InfoSubTypeID"].ToString();
                txtDescription.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Description"].ToString();
                txtCode.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Code"].ToString();
                chkDeactivate.Checked = Convert.ToBoolean((Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["IsDeactivate"]);

                if (cmbClassType.SelectedValue != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address).ToString())
                {
                    rqfvSubType.Enabled = false;
                    rqfvSubType1.Enabled = false;
                }
                else
                {
                    rqfvSubType.Enabled = true;
                    rqfvSubType1.Enabled = true;
                }

                if (cmbClassType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document).ToString())
                {
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = true;

                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_FormatType]).Visible = false;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Validrange]).Visible = false;
                }
                else
                {
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_FormatType]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Validrange]).Visible = true;

                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = false;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = false;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = false;
                }

                rdTabClassAttributeInformation.SelectedIndex = 0;
                rdMulPageClassAttributeInformation.SelectedIndex = 0;

                cmbClassSubtype.Enabled = false;
                cmbClassType.Enabled = false;
                btnCopyFrom.Enabled = false;
                imgbtnCopyFromCode.Enabled = false;
                txtCopyFrom.Attributes.Remove("onclick");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);

                Set_Grid_Value_From_DataSet_Module(Convert.ToInt32(ViewState["ClassManagementID"]), false, false);
                Set_Grid_Value_From_DataSet_Attribute(Convert.ToInt32(ViewState["ClassManagementID"]), false, false);
                ViewState["AttributeSelected"] = false;
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Createdby"].ToString();
                lblModifyBy.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ModificationDate"].ToString();

                txtRecord.Text = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1).ToString();
                lblRecord.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows.Count.ToString();
                txtRecord_Top.Text = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1).ToString();
                lblRecord_Top.Text = (Session["Admin_MClassManagement_DataSet"] as DataSet).Tables[pconstDataSet_Table_ClassManagement].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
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
                Sql_MyDataSet = (DataSet)Session["Admin_MClassManagement_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkDeactivate.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Admin_MClassManagement_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])].Delete();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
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
                cmbClassType.Enabled = true;
                cmbClassType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbClassSubtype.Enabled = true;
                cmbClassSubtype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtCode.Text = "";
                txtDescription.Text = "";
                chkDeactivate.Checked = false;
                txtCopyFromCode.Text = "";
                txtCopyFrom.Text = "";

                btnCopyFrom.Enabled = true;
                imgbtnCopyFromCode.Enabled = true;
                Set_Atribute_For_Search_Component_And_Link_Window();

                Clear_Grid_Information();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                rqfvSubType.Enabled = false;
                rqfvSubType1.Enabled = false;

                rdTabClassAttributeInformation.SelectedIndex = 0;
                rdMulPageClassAttributeInformation.SelectedIndex = 0;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["Admin_MClassManagement_DataAdapter"] = null;
                Session["Admin_MClassManagement_DataSet"] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_Attribute_ValidRange //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Attribute_ValidRange(int varClassManagementID, bool varCopyFrom, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_ValidRange_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdValidRangeInformation);
                    Session["Admin_MClassManagement_Attribute_ValidRange_Information"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MClassManagement_Attribute_ValidRange_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MClassManagement_Search_Detail_Information_Attribute_ValidRange(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbClassType.SelectedValue.Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassType.SelectedValue), varClassManagementID, varCopyFrom);
                    Session["Admin_MClassManagement_Attribute_ValidRange_Information"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MClassManagement_Attribute_ValidRange_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Search_Detail_Information_Attribute //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Attribute(int varClassManagementID, bool varCopyFrom, bool varFromPageLoad)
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
                    Session["Admin_MClassManagement_Attribute_Information"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MClassManagement_Attribute_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MClassManagement_Search_Detail_Information_Attribute(varClassManagementID, Convert.ToByte(cmbClassType.SelectedValue.Equals("") ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassType.SelectedValue), objLogin_Information.LoginLanguageID, varCopyFrom);
                    Session["Admin_MClassManagement_Attribute_Information"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MClassManagement_Attribute_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Search_Detail_Information_Module //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Module(int varClassManagementID, bool varCopyFrom, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdModuleInformation);
                    Session["Admin_MClassManagement_Module_Information"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MClassManagement_Module_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    byte varUsageID = 0;
                    switch (Convert.ToByte(cmbClassType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassType.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address:
                            switch (Convert.ToByte(cmbClassSubtype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassSubtype.SelectedValue))
                            {
                                case (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address:
                                    varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Biling_Address;
                                    break;
                                case (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Order_Address:
                                    varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Order_Address;
                                    break;
                                case (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address:
                                    varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Shipping_Address;
                                    break;
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_admin_infotype.Batch:
                            varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Batch;
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_admin_infotype.Contact:
                            varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Contact;
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_admin_infotype.Document:
                            varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Document;
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_admin_infotype.Item:
                            varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Item;
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_admin_infotype.Tax:
                            varUsageID = (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Class_Management_Tax;
                            break;
                    }
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MClassManagement_Search_Detail_Information_Module(varClassManagementID, objLogin_Information.LoginLanguageID, varUsageID, varCopyFrom);
                    Session["Admin_MClassManagement_Module_Information"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MClassManagement_Module_Information_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_Module//Grid New Code

        private void Set_Grid_Value_From_DataSet_Module(int varClassManagementID, bool varCopyFrom, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Module(varClassManagementID, varCopyFrom, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdModuleInformation.DataSource = (DataSet)Session["Admin_MClassManagement_Module_Information"];
                    grdModuleInformation.VirtualItemCount = (Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows.Count;
                    grdModuleInformation.DataBind();
                    ViewState["ModuleInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Attribute//Grid New Code

        private void Set_Grid_Value_From_DataSet_Attribute(int varClassManagementID, bool varCopyFrom, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information_Attribute(varClassManagementID, varCopyFrom, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAttributeInformation.DataSource = (DataSet)Session["Admin_MClassManagement_Attribute_Information"];
                    grdAttributeInformation.VirtualItemCount = (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows.Count;
                    grdAttributeInformation.DataBind();
                    ViewState["AttributeInformation_Edit_Row"] = true;

                    if (grdAttributeInformation.MasterTableView.Items.Count > 0)
                    {
                        if (grdAttributeInformation.MasterTableView.Items[0].Edit == true)
                        {
                            ViewState["AttributeID"] = (grdAttributeInformation.Items[0][pconst_grdAttributeInformation_AttributeID].Controls[0] as TextBox).Text;
                        }
                        else
                        {
                            ViewState["AttributeID"] = grdAttributeInformation.MasterTableView.Items[0][pconst_grdAttributeInformation_AttributeID].Text;
                        }
                        ViewState["ValidRangeInformation_Edit_Row"] = true;
                    }
                    else
                    {
                        ViewState["AttributeID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    }
                    Set_Grid_Value_From_DataSet_Attribute_ValidRange(varClassManagementID, varCopyFrom, varFromClearScreen);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet_Attribute_ValidRange(int varClassManagementID, bool varCopyFrom, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information_Attribute_ValidRange(varClassManagementID, varCopyFrom, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdValidRangeInformation.DataSource = ((DataSet)Session["Admin_MClassManagement_Attribute_ValidRange_Information"]).Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"]));
                    grdValidRangeInformation.VirtualItemCount = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"])).Length;
                    grdValidRangeInformation.DataBind();
                    ViewState["ValidRangeInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet_Module //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Module()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                for (int i = 0; i < grdModuleInformation.Items.Count; i++)
                {
                    (Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_Select] = (grdModuleInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    (Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_IsDefault] = (grdModuleInformation.Items[i][pconst_grdModuleInformation_IsDefault].Controls[0] as CheckBox).Checked;
                }
                Session["Admin_MClassManagement_Module_Information"] = (Session["Admin_MClassManagement_Module_Information"] as DataSet);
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

        #region Update_Into_Detail_DataSet_Attribute //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Attribute()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                for (int i = 0; i < grdAttributeInformation.Items.Count; i++)
                {
                    (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select] = (grdAttributeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_SequenceNo] = (grdAttributeInformation.Items[i][pconst_grdAttributeInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text;
                    (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Compulsory] = (grdAttributeInformation.Items[i][pconst_grdAttributeInformation_Compulsory].Controls[0] as CheckBox).Checked;
                }
                Session["Admin_MClassManagement_Attribute_Information"] = (Session["Admin_MClassManagement_Attribute_Information"] as DataSet);
                returnVal = Update_Into_Detail_DataSet_Attribute_ValidRange();
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            return returnVal;
        }

        #endregion

        #region Update_Into_Detail_DataSet_Attribute_ValidRange

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Attribute_ValidRange()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                DataRow[] SQL_FilteredRow = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"]));
                for (int i = 0; i < grdValidRangeInformation.Items.Count; i++)
                {
                    SQL_FilteredRow[i][pconst_grdValidRangeInformation_Select] = (grdValidRangeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_FilteredRow[i][pconst_grdValidRangeInformation_IsDefault] = (grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_IsDefault].Controls[0] as CheckBox).Checked;
                }
                Session["Admin_MClassManagement_Attribute_ValidRange_Information"] = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet);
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_ClassManagement()
        {
            try
            {
                byte varInfotype;
                if ((Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false) && chkDeactivate.Checked == true)
                {
                    ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0], pconst_grdAttributeInformation_Select) == false)
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    varInfotype = Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item);

                    if (Convert.ToInt32(ViewState["ClassManagementID"]) != 0)
                    {
                        if (
                                    Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select]) != Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select + "_Old"])
                            )
                        {
                            objWS_Admin = new WS_DentaSoft.WS_Admin();
                            if (objWS_Admin.Check_For_ClassManagement_Mapping(Convert.ToInt32(ViewState["ClassManagementID"]), 0) == true)
                            {
                                ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        ////////if (BL_Common.Form_Common_Method.Is_ClassAttributeMapped(Convert.ToInt32(ViewState["ClassManagementID"]), 0, Convert.ToByte(varInfotype == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item) ? Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item) : 0)))
                        ////////{
                        ////////    int varAttributeID = Convert.ToInt32((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_AttributeID]);

                        ////////    if (Convert.ToInt32((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_ClassAttributeID]) != 0 && Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select]) == false)
                        ////////    {
                        ////////        ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        ////////        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        ////////    }

                        ////////    DataRow[] drCount = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID =" + varAttributeID);
                        ////////    for (int k = 0; k < drCount.Length; k++)
                        ////////    {
                        ////////        if (Convert.ToInt32((Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows[i][pconst_grdValidRangeInformation_ClassValidRangeID]) != 0 && Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows[i][pconst_grdValidRangeInformation_Select]) == false)
                        ////////        {
                        ////////            ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        ////////            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        ////////        }

                        ////////    }
                        ////////}
                        //}
                    }

                    if (Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select]) == true)
                    {
                        if (Convert.ToByte((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_SequenceNo].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_SequenceNo].ToString().Trim()) == 0)
                        {
                            ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            rdTabClassAttributeInformation.SelectedIndex = 0;
                            rdMulPageClassAttributeInformation.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                    if (Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select]) == true)
                    {
                        for (int j = i + 1; j < (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows.Count; j++)
                        {
                            if ((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_SequenceNo].ToString().Trim() == (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[j][pconst_grdAttributeInformation_SequenceNo].ToString().Trim() && Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[j][pconst_grdAttributeInformation_Select]) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    if (Saving_Validation_Attribute_ValidRange(Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_Select]) == true && Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_ValidRange]) == true, Convert.ToInt32((Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows[i][pconst_grdAttributeInformation_AttributeID])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToByte(cmbClassType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_DefaultValue(ajxmngr, (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdValidRangeInformation_IsDefault, "", pconst_grdValidRangeInformation_Select, false, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_DefaultValue(ajxmngr, (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdValidRangeInformation_IsDefault, "", pconst_grdValidRangeInformation_Select, false, false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                for (int i = 0; i < (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(ViewState["ClassManagementID"]) != 0)
                    {
                        if (
                                Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows[i][pconst_grdValidRangeInformation_Select]) != Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows[i][pconst_grdValidRangeInformation_Select + "_Old"])
                            || Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows[i][pconst_grdValidRangeInformation_IsDefault]) != Convert.ToBoolean((Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows[i][pconst_grdValidRangeInformation_IsDefault + "_Old"])
                            )
                        {
                            objWS_Admin = new WS_DentaSoft.WS_Admin();
                            if (objWS_Admin.Check_For_ClassManagement_Mapping(Convert.ToInt32(ViewState["ClassManagementID"]), 0) == true)
                            {
                                ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0], pconst_grdAttributeInformation_Select) == false)
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    rdTabClassAttributeInformation.SelectedIndex = 1;
                    rdMulPageClassAttributeInformation.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdModuleInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < (Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(ViewState["ClassManagementID"]) != 0)
                    {
                        if (
                                Convert.ToBoolean((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_Select]) != Convert.ToBoolean((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_Select + "_Old"])
                            )
                        {
                            objWS_Admin = new WS_DentaSoft.WS_Admin();
                            if (objWS_Admin.Check_For_ClassManagement_Mapping(Convert.ToInt32(ViewState["ClassManagementID"]), Convert.ToInt16((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_SoftwareSubComponentID])) == true)
                            {
                                rdTabClassAttributeInformation.SelectedIndex = 1;
                                rdMulPageClassAttributeInformation.SelectedIndex = 1;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdModuleInformation);
                                ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    if (Convert.ToBoolean((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_Select]) == true && Convert.ToBoolean((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_IsDefault]) == true)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        if (objWS_Admin.Check_For_Default_ApplicableTo_Exists(Convert.ToByte(cmbClassType.SelectedValue), Convert.ToInt16((Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_SoftwareSubComponentID]), Convert.ToInt32(ViewState["ClassManagementID"])) == true)
                        {
                            rdTabClassAttributeInformation.SelectedIndex = 1;
                            rdMulPageClassAttributeInformation.SelectedIndex = 1;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdModuleInformation);
                            ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString() + (Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows[i][pconst_grdModuleInformation_SoftwareSubComponent]);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_Attribute_ValidRange(bool varValidRangeChecked, int varAttributeID)
        {
            DataRow[] DataRowAttributeWise = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + varAttributeID);
            if (varValidRangeChecked == true && DataRowAttributeWise.Length > 0)
            {
                for (int i = 0; i < DataRowAttributeWise.Length; i++)
                {
                    if (Convert.ToBoolean(DataRowAttributeWise[i][pconst_grdAttributeInformation_Select]) == true)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                }
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdValidRangeInformation.DataSource = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + varAttributeID);
                ViewState["AttributeID"] = varAttributeID;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private void Clear_Grid_Information()
        {
            //Grid New Code
            ViewState["ClassManagementID"] = 0;
            ViewState["ClassAttributeID"] = 0;
            ViewState["AttributeID"] = 0;
            ViewState["AttributeSelected"] = false;

            (Session["Admin_MClassManagement_Attribute_Information"] as DataSet).Tables[0].Rows.Clear();
            (Session["Admin_MClassManagement_Attribute_Information_Original"] as DataSet).Tables[0].Rows.Clear();
            Session["Admin_MClassManagement_Attribute_Information"] = (Session["Admin_MClassManagement_Attribute_Information"] as DataSet);
            grdAttributeInformation.DataSource = (Session["Admin_MClassManagement_Attribute_Information"] as DataSet);
            grdAttributeInformation.DataBind();

            (Session["Admin_MClassManagement_Module_Information"] as DataSet).Tables[0].Rows.Clear();
            (Session["Admin_MClassManagement_Module_Information_Original"] as DataSet).Tables[0].Rows.Clear();
            Session["Admin_MClassManagement_Module_Information"] = (Session["Admin_MClassManagement_Module_Information"] as DataSet);
            grdModuleInformation.DataSource = (Session["Admin_MClassManagement_Module_Information"] as DataSet);
            grdModuleInformation.DataBind();

            (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Rows.Clear();
            (Session["Admin_MClassManagement_Attribute_ValidRange_Information_Original"] as DataSet).Tables[0].Rows.Clear();
            Session["Admin_MClassManagement_Attribute_ValidRange_Information"] = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet);
            grdValidRangeInformation.DataSource = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet);
            grdValidRangeInformation.DataBind();

            if (cmbClassType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document).ToString())
            {
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = true;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = true;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = true;

                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_FormatType]).Visible = false;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Validrange]).Visible = false;
            }
            else
            {
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_FormatType]).Visible = true;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Validrange]).Visible = true;

                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = false;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = false;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = false;
            }
            //Grid New Code
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtCopyFromCode, txtCopyFromCode.ID, imgbtnCopyFromCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MClassManagement_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Validator_Error_Message();
                    ViewState["AttributeSelected"] = false;

                    Fill_Combo();

                    //Grid New Code
                    ViewState["ClassManagementID"] = 0;
                    ViewState["ClassAttributeID"] = 0;
                    ViewState["AttributeID"] = 0;

                    ViewState["ModuleInformation_Edit_Row"] = true;
                    ViewState["AttributeInformation_Edit_Row"] = true;
                    ViewState["ValidRangeInformation_Edit_Row"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet_Module(Convert.ToInt32(ViewState["ClassManagementID"]), false, true);
                    Set_Grid_Value_From_DataSet_Attribute(Convert.ToInt32(ViewState["ClassManagementID"]), false, true);


                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Description1].Visible = false;
                        grdValidRangeInformation.Columns[pconst_grdValidRangeInformation_ColIndex_value1].Visible = false;
                    }
                    else
                    {
                        grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Description1].Visible = true;
                        grdValidRangeInformation.Columns[pconst_grdValidRangeInformation_ColIndex_value1].Visible = true;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);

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
                catch (Exception ex)

                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet_Module() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["Admin_MClassManagement_Module_Information"] != null)
                   && (Update_Into_Detail_DataSet_Attribute() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["Admin_MClassManagement_Attribute_Information"] != null)
                    )
                {
                    if (Saving_Validation_ClassManagement() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        string varClassManagementCode = "";
                        int varError_Number = 0;
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["Admin_MClassManagement_DataSet"];

                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Admin.Admin_MClassManagement_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows[pvarDataSet_RowCounter]["ClassManagementID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingType"]), Session["Admin_MClassManagement_Module_Information"] as DataSet, Session["Admin_MClassManagement_Attribute_Information"] as DataSet, Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet);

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                                }
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Admin.Admin_MClassManagement_Insert(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbClassType.SelectedValue), Convert.ToByte(cmbClassSubtype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassSubtype.SelectedValue), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingType"]), Session["Admin_MClassManagement_Module_Information"] as DataSet, Session["Admin_MClassManagement_Attribute_Information"] as DataSet, Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet, out varClassManagementCode);

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varClassManagementCode;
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                                }
                            }
                        }
                        catch (Exception ex)

                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == false)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                        }
                        finally
                        {
                            objWS_Admin = null;
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                }
            }
        }

        protected void btnCopyFrom_Click(object sender, EventArgs e)
        {
            if (hdfCopyFromClassManagementID.Value != "")
            {
                Set_Grid_Value_From_DataSet_Attribute(Convert.ToInt32(hdfCopyFromClassManagementID.Value), true, false);
                Set_Grid_Value_From_DataSet_Module(Convert.ToInt32(hdfCopyFromClassManagementID.Value), true, false);
            }
            else
            {
                ajxmngr.Alert(((DataSet)Session["Admin_MClassManagement_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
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
                    SearchResult = objWS_Admin.Admin_MClassManagement_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Admin.Admin_MClassManagement_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbClassType.SelectedValue), Convert.ToByte(cmbClassSubtype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassSubtype.SelectedValue), txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_MClassManagement_DataSet"] = Sql_MyDataSet;
                    Session["Admin_MClassManagement_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
            }
            finally
            {
                objWS_Admin = null;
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
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["Admin_MClassManagement_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows.Count;

                    int varDeletedClassManagementID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows[pvarDataSet_RowCounter]["ClassManagementID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Admin.Admin_MClassManagement_Delete(varDeletedClassManagementID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["Admin_MClassManagement_DataSet"] = Sql_MyDataSet;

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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                    }
                }
                catch (Exception ex)

                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
                }
                finally
                {
                    objWS_Admin = null;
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
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["Admin_MClassManagement_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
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
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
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

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Admin_MClassManagement_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Admin_MClassManagement_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_ClassManagement].Rows.Count)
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
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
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

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Infotype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void cmbClasssubType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbClassSubtype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Clear_Grid_Information();
            }
            else
            {
                Set_Grid_Value_From_DataSet_Attribute(Convert.ToInt32(ViewState["ClassManagementID"]), false, false);
                Set_Grid_Value_From_DataSet_Module(Convert.ToInt32(ViewState["ClassManagementID"]), false, false);
            }

            txtCopyFromCode.Text = "";
            txtCopyFrom.Text = "";
            hdfCopyFromClassManagementID.Value = "";
        }

        protected void cmbClassType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassSubtype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_InfoSubtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbClassType.SelectedValue), true);

            if (cmbClassSubtype.Items.Count > 0 )
            {                
                rqfvSubType.Enabled = true;
                rqfvSubType1.Enabled = true;
                Set_Grid_Value_From_DataSet_Attribute(Convert.ToInt32(ViewState["ClassManagementID"]), false, true);
                Set_Grid_Value_From_DataSet_Module(Convert.ToInt32(ViewState["ClassManagementID"]), false, true);
            }
            else
            {
                rqfvSubType.Enabled = false;
                rqfvSubType1.Enabled = false;
                Set_Grid_Value_From_DataSet_Attribute(Convert.ToInt32(ViewState["ClassManagementID"]), false, false);
                Set_Grid_Value_From_DataSet_Module(Convert.ToInt32(ViewState["ClassManagementID"]), false, false);
            }

            if (cmbClassType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document).ToString())
            {
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = true;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = true;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = true;

                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_FormatType]).Visible = false;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Validrange]).Visible = false;
            }
            else
            {
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_FormatType]).Visible = true;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Validrange]).Visible = true;

                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = false;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = false;
                (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = false;
            }

            txtCopyFromCode.Text = "";
            txtCopyFrom.Text = "";
            hdfCopyFromClassManagementID.Value = "";

        }

        protected void grdAttributeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "RowClick")
            {
                if ((grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeID].Controls[0] as TextBox).Text == Convert.ToString(ViewState["AttributeID"]))
                {
                    e.Canceled = true;
                }
                else
                {
                    if (Update_Into_Detail_DataSet_Attribute_ValidRange() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (grdAttributeInformation.MasterTableView.Items[e.Item.ItemIndex].Edit == true)
                        {
                            ViewState["AttributeID"] = (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeID].Controls[0] as TextBox).Text;
                        }
                        else
                        {
                            ViewState["AttributeID"] = grdAttributeInformation.MasterTableView.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeID].Text;
                        }
                        ViewState["ValidRangeInformation_Edit_Row"] = true;
                    }
                    else
                    {
                        e.Canceled = true;
                    }
                }
                ViewState["AttributeSelected"] = (grdAttributeInformation.Items[e.Item.ItemIndex]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                grdValidRangeInformation.Rebind();
            }
            e.Item.Focus();
        }

        protected void grdModuleInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ModuleInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdModuleInformation.Items.Count; i++)
                {
                    if (i < grdModuleInformation.Items.Count)
                    {
                        grdModuleInformation.Items[i].Edit = true;
                    }
                }

                grdModuleInformation.Rebind();
                SetSelectColumnForApplicableTo();
                ViewState["ModuleInformation_Edit_Row"] = false;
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
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdValidRangeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ValidRangeInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdValidRangeInformation.PageSize; i++)
                {
                    if (i < grdValidRangeInformation.Items.Count)
                    {
                        grdValidRangeInformation.Items[i].Edit = true;
                    }
                }
                grdValidRangeInformation.Rebind();
                SetSelectColumnForValidRanges();
                ViewState["ValidRangeInformation_Edit_Row"] = false;
            }
        }

        //Grid New Code
        protected void grdValidRangeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdValidRangeInformation.DataSource = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString().Trim()));
            }
        }


        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.
        protected void grdModuleInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {

            }
        }

        protected void grdValidRangeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
            }
        }

        protected void grdAttributeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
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
                                        else if (varSearchComponent[2].ToString() == txtCopyFromCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCopyFromClassManagementID);
                                            varControlArrayList.Add(txtCopyFromCode);
                                            varControlArrayList.Add(txtCopyFrom);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCopyFromClassManagementID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCopyFromCode);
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

        protected void grdAttributeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdAttributeInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["AttributeID"] = (grdAttributeInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAttributeInformation_AttributeID].Controls[0] as TextBox).Text;
            }
            else
            {
                ViewState["AttributeID"] = grdAttributeInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAttributeInformation_AttributeID].Text;
            }
            ViewState["ValidRangeInformation_Edit_Row"] = true;

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["AttributeSelected"] = (sender as CheckBox).Checked;

            if ((sender as CheckBox).Checked == false)
            {
                DataRow[] SQL_FilteredRow = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"]));
                for (int i = 0; i < SQL_FilteredRow.Length; i++)
                {
                    SQL_FilteredRow[i][pconst_grdValidRangeInformation_Select] = false;
                    SQL_FilteredRow[i][pconst_grdValidRangeInformation_IsDefault] = false;
                }
                Session["Admin_MClassManagement_Attribute_ValidRange_Information"] = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet);
            }
            grdValidRangeInformation.Rebind();
        }

        protected void grdAttributeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdAttributeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdAttributeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;

                    DataRow[] SQL_FilteredRow = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet).Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"]));
                    for (int i = 0; i < grdValidRangeInformation.Items.Count; i++)
                    {
                        SQL_FilteredRow[i][pconst_grdValidRangeInformation_Select] = false;
                        SQL_FilteredRow[i][pconst_grdValidRangeInformation_IsDefault] = false;
                    }
                    Session["Admin_MClassManagement_Attribute_ValidRange_Information"] = (Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet);
                    grdValidRangeInformation.Rebind();
                }
            }
        }

        protected void grdModuleInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdModuleInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdModuleInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    (dataItem[pconst_grdModuleInformation_IsDefault].Controls[0] as CheckBox).Enabled = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdModuleInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    // (dataItem[pconst_grdModuleInformation_IsDefault].Controls[0] as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdValidRangeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["AttributeSelected"]) == true)
            {
                ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            }
            else
            {
                if ((sender as CheckBox).Checked == true)
                {
                    ajxmngr.Alert("Please select attribute information.");
                    ((sender as CheckBox).Parent.Parent as GridItem).Selected = false;
                    (sender as CheckBox).Checked = false;
                }
                else
                {
                    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
                }
            }
        }

        protected void grdValidRangeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked == true)
            {
                if (Convert.ToBoolean(ViewState["AttributeSelected"]) == true)
                {
                    foreach (GridDataItem dataItem in grdValidRangeInformation.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    ajxmngr.Alert("Please select attribute information.");
                    (sender as CheckBox).Checked = false;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdValidRangeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Admin_MClassManagement_Attribute_Information"] as DataSet;
            for (int i = 0; i < grdAttributeInformation.Items.Count; i++)
            {
                // (grdAttributeInformation.MasterTableView.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttributeInformation_Select]);
                (grdAttributeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttributeInformation_Select]);


                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttributeInformation_Compulsory]) == false && (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true) && (grdAttributeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked == true)
                {
                    (grdAttributeInformation.Items[i][pconst_grdAttributeInformation_Compulsory].Controls[0] as CheckBox).Enabled = false;
                }
                else
                {
                    (grdAttributeInformation.Items[i][pconst_grdAttributeInformation_Compulsory].Controls[0] as CheckBox).Enabled = true;
                }
            }
        }

        private void SetSelectColumnForApplicableTo()
        {
            // for applicable to 
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Admin_MClassManagement_Module_Information"] as DataSet;
            for (int i = 0; i < grdModuleInformation.MasterTableView.Items.Count; i++)
            {
                (grdModuleInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttributeInformation_Select]);

            }
        }

        private void SetSelectColumnForValidRanges()
        {
            // for  valid ranges//

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Admin_MClassManagement_Attribute_ValidRange_Information"] as DataSet;
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("AttributeID = " + Convert.ToInt32(ViewState["AttributeID"].ToString().Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString().Trim()));
            for (int i = 0; i < grdValidRangeInformation.Items.Count; i++)
            {
                (grdValidRangeInformation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(dr[i][pconst_grdAttributeInformation_Select]);
            }
        }

        protected void imgbtnCopyFromCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCopyFromCode_TextChanged(sender, e);
        }

        protected void txtCopyFromCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbClassType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassType.SelectedValue) != 0)
            {
                if ((cmbClassType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address).ToString() && Convert.ToByte(cmbClassSubtype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassSubtype.SelectedValue) != 0) || (cmbClassType.SelectedValue != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address).ToString()))
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtCopyFromCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCopyFromCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbClassType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassType.SelectedValue), Convert.ToByte(cmbClassSubtype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassSubtype.SelectedValue), "", txtCopyFromCode.Text, 0, true);
                    ViewState["ImageButtonClicked"] = false;
                    hdfCopyFromClassManagementID.Value = My_DataRow["ID"].ToString();
                    txtCopyFromCode.Text = My_DataRow["Code"].ToString();
                    txtCopyFrom.Text = My_DataRow["Description"].ToString();
                    if (hdfCopyFromClassManagementID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCopyFromCode);
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassSubtype);
                }
            }
            else
            {
                ajxmngr.Alert((Session["Admin_MClassManagement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbClassType);
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}
