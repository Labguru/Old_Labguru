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
using System.Collections;


namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItemType_NumberingSystem : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MItemType_NumberingSystem = 0;

        const string pconst_grd_Select = "Select";
        const string pconst_grd_ItemTypeID = "ItemTypeID";
        const string pconst_grd_ItemTypeCode = "ItemTypeCode@";
        const string pconst_grd_ItemType = "ItemType";
        const string pconst_grd_ItemType1 = "ItemType1";

        const string pconst_grd_NumberingSystemID = "NumberingSystemID#";
        const string pconst_grd_NumberingSystemCode = "NumberingSystemCode@";
        const string pconst_grd_NumberingSystem = "NumberingSystem$";
        const string pconst_grd_NumberingSystem1 = "NumberingSystem1";

        //  const string pconst_grd_ModuleID = "ModuleID";
        const string pconst_grd_Createdby = "Createdby";
        const string pconst_grd_CreationDate = "CreationDate";
        const string pconst_grd_ItemTypeMapped = "ItemTypeMapped";

        const int pconst_grd_grdSetNumberingSystem_ColIndex_Select = 0;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_ItemTypeID = 1;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_ItemTypeCode = 2;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_ItemType = 3;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_ItemType1 = 4;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_NumberingSystemID = 5;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_NumberingSystemCode = 6;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_NumberingSystem = 7;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_NumberingSystem1 = 8;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_Createdby = 9;
        const int pconst_grd_grdSetNumberingSystem_ColIndex_CreationDate = 10;


        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;



        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (Search_Detail_Information(0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSetNumberingSystem.DataSource = (DataSet)Session["SetNumberingSystem"];
                    grdSetNumberingSystem.DataBind();
                    ViewState["SetNumberingSystem_Edit_Row"] = true;

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["SetNumberingSystem"] as DataSet).Tables[pconstDataSet_Table_MItemType_NumberingSystem], pconst_grd_Select) == false)
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }

                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SetNumberingSystem"];

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    for (int i = 0; i < grdSetNumberingSystem.Items.Count; i++)
                    {
                        if (objWS_MaterialManagement.MM_MItemType_Check_ItemType_Mapping(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MItemType_NumberingSystem].Rows[i][pconst_grd_ItemTypeID].ToString())) == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["SetNumberingSystem"] as DataSet).Tables[0], pconst_grd_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSetNumberingSystem);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_grdSetNumberingSystem_ColIndex_Select]) == true)
                        {
                            if (Convert.ToDecimal((grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text) == 0)
                            {
                                ajxmngr.Alert((Session["NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSetNumberingSystem, i, pconst_grd_NumberingSystemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtntemType.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType_NumberingSystem);
                    Session["NumberingSystem_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType_NumberingSystem, hlnkHelp);
                //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSetNumberingSystem);

                    Session["SetNumberingSystem"] = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSetNumberingSystem);
                    ViewState["ScreenInEditMode"] = false;
                    // ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetNumberingSystem_Edit_Row"] = true;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSetNumberingSystem, null);
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdSetNumberingSystem.Columns[pconst_grd_grdSetNumberingSystem_ColIndex_ItemType1].Visible = true;
                        grdSetNumberingSystem.Columns[pconst_grd_grdSetNumberingSystem_ColIndex_NumberingSystem1].Visible = true;

                    }
                    else
                    {
                        grdSetNumberingSystem.Columns[pconst_grd_grdSetNumberingSystem_ColIndex_ItemType1].Visible = false;
                        grdSetNumberingSystem.Columns[pconst_grd_grdSetNumberingSystem_ColIndex_NumberingSystem1].Visible = false;
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            Set_Control_Value_From_DataSet();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["SetNumberingSystem"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();


                        //string varSalesOrganizationIDCode = "";
                        int varError_Number = 0;
                        try
                        {

                            varError_Number = objWS_MaterialManagement.ItemType_NumberingSystem_Insert((DataSet)Session["SetNumberingSystem"]);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();// +" " + varSalesOrganizationIDCode;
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        finally
                        {
                            objWS_MaterialManagement = null;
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
                DataSet Sql_MyDataSet = new DataSet();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                        int varError_Number = 0;


                        varError_Number = objWS_MaterialManagement.ItemType_NumberingSystem_Delete((DataSet)Session["SetNumberingSystem"]);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Control_Value_From_DataSet();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();// +" " + varSalesOrganizationIDCode;
                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            //   BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    //    }
                    //}

                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                    //else
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //}
                }
            }
        }

        #region Search_Detail_Information
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varItemTypeID, int varNumberingSystemID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.ItemType_NumberingSystem_Search(varItemTypeID, varNumberingSystemID, Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), chkPreexists.Checked);
                Session["SetNumberingSystem"] = SQL_MyDataSet_Detail_Information;

                ViewState["SetNumberingSystem_Edit_Row"] = true;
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

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["SetNumberingSystem"];

                for (int i = 0; i < grdSetNumberingSystem.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdSetNumberingSystem.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_ItemTypeID] = (grdSetNumberingSystem.Items[i][pconst_grd_ItemTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSetNumberingSystem.Items[i][pconst_grd_ItemTypeID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_ItemTypeCode.Remove(pconst_grd_ItemTypeCode.IndexOf("@"))] = (grdSetNumberingSystem.Items[i][pconst_grd_ItemTypeCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_ItemType] = (grdSetNumberingSystem.Items[i][pconst_grd_ItemType].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_NumberingSystemID.Remove(pconst_grd_NumberingSystemID.IndexOf("#"))] = Convert.ToInt32((grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_NumberingSystem.Remove(pconst_grd_NumberingSystem.IndexOf("$"))] = (grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystem].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_NumberingSystemCode.Remove(pconst_grd_NumberingSystemCode.IndexOf("@"))] = (grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystemCode].Controls[0] as TextBox).Text;
                }

                Session["SetNumberingSystem"] = SQL_MyDataSet_Detail_Information;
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
            SQL_MyDataSet_Detail_Information = Session["SetNumberingSystem"] as DataSet;
            for (int i = 0; i < grdSetNumberingSystem.MasterTableView.Items.Count; i++)
            {
                (grdSetNumberingSystem.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);
            }
            CheckChanged();
        }

        protected void CheckChanged()
        {
            DataTable Sql_MYDatatable = new DataTable();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            Sql_MYDatatable = (Session["SetNumberingSystem"] as DataSet).Tables[pconstDataSet_Table_MItemType_NumberingSystem];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            for (int i = 0; i < grdSetNumberingSystem.Items.Count; i++)
            {
                if (Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_NumberingSystemID.Remove(pconst_grd_NumberingSystemID.Length - 1)]) != 0)
                {
                    if (objWS_MaterialManagement.MM_MItemType_Check_ItemType_Mapping(Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grd_ItemTypeID].ToString())) == true)
                    {
                        if (((bool)Sql_MYDatatable.Rows[i][pconst_grd_Select] == true))
                        {
                            (grdSetNumberingSystem.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystemCode]).Enabled = false;
                            }
                            else
                            {
                                (grdSetNumberingSystem.Items[i][pconst_grd_NumberingSystem]).Enabled = false;
                            }
                        }
                    }
                }
            }
        }

        protected void grdSetNumberingSystem_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }

        protected void grdSetNumberingSystem_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSetNumberingSystem.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdSetNumberingSystem.MasterTableView.Items)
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

        protected void grdSetNumberingSystem_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetNumberingSystem_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdSetNumberingSystem.Items.Count; i++)
                {
                    grdSetNumberingSystem.Items[i].Edit = true;
                }
                grdSetNumberingSystem.Rebind();
                SetSelectColumn();
                ViewState["SetNumberingSystem_Edit_Row"] = false;
            }
        }

        protected void grdSetNumberingSystem_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSetNumberingSystem.DataSource = (Session["SetNumberingSystem"] as DataSet).Tables[pconstDataSet_Table_MItemType_NumberingSystem];
            }
        }


        protected void grdSetNumberingSystem_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["SetNumberingSystem_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grd_NumberingSystemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grd_NumberingSystemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtNumberingSystemCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, ((e.Item as GridEditableItem)[pconst_grd_NumberingSystemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_NumberingSystemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSetNumberingSystem.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grd_NumberingSystem].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grd_NumberingSystem].Controls[0] as TextBox).TextChanged += new EventHandler(txtNumberingSystemCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, ((e.Item as GridEditableItem)[pconst_grd_NumberingSystem].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_NumberingSystem.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSetNumberingSystem.ID);

                }
            }
        }

        protected void grdSetNumberingSystem_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSetNumberingSystem, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSetNumberingSystem, e);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem))
                {
                    if (varGridSearchComponent[2] == grdSetNumberingSystem.ID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["SetNumberingSystem_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtNumberingSystemCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grd_NumberingSystemCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtNumberingSystemCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grd_NumberingSystem].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void txtNumberingSystemCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, "", false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grd_NumberingSystemCode.ToString()), out My_DataRow,
                0, 0, 0, 0, 0, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, 0, 0, "", BL_Common.Common.Enum_SituationID.None);

            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            ViewState["hdfSearchComponent"] = hdfSearchComponent.Value;
            (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystem].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //(grdSetNumberingSystem.Items[0][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(grdSetNumberingSystem.Items[0][pconst_grd_NumberingSystemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(grdSetNumberingSystem.Items[0][pconst_grd_NumberingSystem].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            if (objLogin_Information.MultiLanguageSupported == true)
            {
               // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemCode].Controls[0] as TextBox));
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystem].Controls[0] as TextBox));
            }
           ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow, 0, txtItemTypeCode.Text, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();
            if (Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkPreexists);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (ViewState["hdfSearchComponent"] != null)
            {
                varSearchComponent_Grid = ViewState["hdfSearchComponent"].ToString().Split(new Char[] { ',' });
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType_NumberingSystem);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (varSearchComponent.Length > 1)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtItemTypeCode);
                                            varControlArrayList.Add(txtItemType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            if (hdfItemTypeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkPreexists);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem:
                                    {

                                        //if (varSearchComponent_Grid[2] == grdSetNumberingSystem.ID)
                                        //{
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["SetNumberingSystem_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grd_NumberingSystemCode)
                                            {
                                                varControlArrayList.Add(grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystem].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if ((grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystemCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSetNumberingSystem.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_NumberingSystem].Controls[0] as TextBox));
                                                    }
                                                }

                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["SetNumberingSystem_Row"] = null;
                                       // }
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
