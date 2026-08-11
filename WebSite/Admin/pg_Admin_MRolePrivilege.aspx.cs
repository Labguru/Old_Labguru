using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Telerik.Web.UI;
using System.Collections;
namespace DentaSoft.Admin
{
    public partial class pg_Admin_MRolePrivilege : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_RolePrivilege = 0;
        const string pconstDataSet_Table1 = "Table1";

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdRightsInformation_Interfacename = "Interfacename";

        const string pconst_grdRightsInformation_Select = "Select";
        const string pconst_grdRightsInformation_Save = "Save";
        const string pconst_grdRightsInformation_Update = "Update";
        const string pconst_grdRightsInformation_Delete = "Delete";
        const string pconst_grdRightsInformation_Search = "Search";
        const string pconst_grdRightsInformation_ViewScreen = "ViewScreen";
        const string pconst_grdRightsInformation_PreViewReport = "PreViewReport";
        const string pconst_grdRightsInformation_Print = "Print";
        const string pconst_grdRightsInformation_Export = "Export";
        const string pconst_grdRightsInformation_Authorize = "Authorize";
        const string pconst_grdRightsInformation_Activate = "Activate";
        //const string pconst_grdRightsInformation_Reverse = "Reverse";
        const string pconst_grdRightsInformation_Cancel = "Cancel";
        const string pconst_grdRightsInformation_Deactivate = "Deactivate";
        const string pconst_grdRightsInformation_Reverse = "Reverse";
        const string pconst_grdRightsInformation_ExportToExcel = "ExportToExcel";
        const string pconst_grdRightsInformation_HasSpecialPrivilege = "HasSpecialPrivilege";
        const string pconst_grdRightsInformation_Special = "Special";
        const string pconst_grdRightsInformation_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Save = "InterfaceprivilegeID_Save";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Update = "InterfaceprivilegeID_Update";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Delete = "InterfaceprivilegeID_Delete";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Search = "InterfaceprivilegeID_Search";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_ViewScreen = "InterfaceprivilegeID_ViewScreen";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_PreViewReport = "InterfaceprivilegeID_PreViewReport";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Print = "InterfaceprivilegeID_Print";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Export = "InterfaceprivilegeID_Export";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Authorize = "InterfaceprivilegeID_Authorize";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Reverse = "InterfaceprivilegeID_Reverse";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Cancel = "InterfaceprivilegeID_Cancel";
        const string pconst_grdRightsInformation_SpecialRightsUpdated = "SpecialRightsUpdated";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_Deactivate = "InterfaceprivilegeID_Deactivate";
        const string pconst_grdRightsInformation_InterfaceprivilegeID_ExporttoExcel = "InterfaceprivilegeID_ExporttoExcel";

        const int pconst_grdRightsInformation_colIndex_Interfacename = 0;
        const int pconst_grdRightsInformation_colIndex_SelectAll = 1;
        const int pconst_grdRightsInformation_colIndex_ViewScreen = 2;
        const int pconst_grdRightsInformation_colIndex_Save = 3;
        const int pconst_grdRightsInformation_colIndex_Update = 4;
        const int pconst_grdRightsInformation_colIndex_Delete = 5;
        const int pconst_grdRightsInformation_colIndex_PreViewReport = 6;
        const int pconst_grdRightsInformation_colIndex_Search = 7;
        const int pconst_grdRightsInformation_colIndex_Cancel = 8;
        const int pconst_grdRightsInformation_colIndex_Authorize = 9;
        const int pconst_grdRightsInformation_colIndex_Print = 10;
        const int pconst_grdRightsInformation_colIndex_Activate = 11;
        const int pconst_grdRightsInformation_colIndex_Deactivate = 12;
        const int pconst_grdRightsInformation_colIndex_Reverse = 13;
        const int pconst_grdRightsInformation_colIndex_Export = 14;
        const int pconst_grdRightsInformation_colIndex_ExportToExcel = 15;
        const int pconst_grdRightsInformation_colIndex_Special = 16;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varMenuitemID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varMenuitemID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdRightsInformation.DataSource = (Session["Admin_RolePrivilege_Mapping"] as DataSet).Tables[varMenuitemID.ToString()];
                    grdRightsInformation.DataBind();
                    ViewState["Edit_GridRow"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varMenuitemID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdRightsInformation);
                    SQL_MyDataSet_Detail_Information.Tables[0].TableName = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    Session["Admin_RolePrivilege_Mapping"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["Admin_RolePrivilege_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    if ((Session["Admin_RolePrivilege_Mapping"] as DataSet).Tables.Contains(varMenuitemID.ToString()) == false)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MRolePrivilege_Search_Detail_Information(Convert.ToInt32(hdfRoleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleTypeID.Value), Convert.ToInt32(hdfRoleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleID.Value), varMenuitemID, Convert.ToByte(cmbInterfaceType.SelectedValue));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = varMenuitemID.ToString();
                        if ((Session["Admin_RolePrivilege_Mapping"] as DataSet).Tables.Contains(pconstDataSet_Table1) == false)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[1].TableName = pconstDataSet_Table1;
                            (Session["Admin_RolePrivilege_Mapping"] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[1].Copy());
                        }
                        (Session["Admin_RolePrivilege_Mapping"] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[0].Copy());
                    }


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

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet(string varSelectedInterface)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_RolePrivilege_Mapping"];

                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Save] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Save].FindControl(pconst_grdRightsInformation_Save) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Update] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Update].FindControl(pconst_grdRightsInformation_Update) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Delete] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Delete].FindControl(pconst_grdRightsInformation_Delete) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Search] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Search].FindControl(pconst_grdRightsInformation_Search) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_ViewScreen] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_PreViewReport] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Print] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Print].FindControl(pconst_grdRightsInformation_Print) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Export] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Export].FindControl(pconst_grdRightsInformation_Export) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Authorize] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Authorize].FindControl(pconst_grdRightsInformation_Authorize) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Activate] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Activate].FindControl(pconst_grdRightsInformation_Activate) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Cancel] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Cancel].FindControl(pconst_grdRightsInformation_Cancel) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Deactivate] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Deactivate].FindControl(pconst_grdRightsInformation_Deactivate) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_Reverse] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Reverse].FindControl(pconst_grdRightsInformation_Reverse) as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[varSelectedInterface].Rows[i][pconst_grdRightsInformation_ExportToExcel] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_ExportToExcel].FindControl(pconst_grdRightsInformation_ExportToExcel) as CheckBox).Checked;
                }

                Session["Admin_RolePrivilege_Mapping"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
            return returnVal;
        }

        #endregion

        protected void cmbRoleModuleInterfaceType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Privilege_Column();
            BL_Common.Form_Common_Method.Fill_TreeView(Session, rdtrvwModules, BL_Common.Common.Enum_SoftwareSubComponent.Auto_menuitem, objLogin_Information.LoginLanguageID, Convert.ToByte(hdfRoleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleTypeID.Value), Convert.ToByte(cmbInterfaceType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInterfaceType.SelectedValue));
            Set_Grid_Value_From_DataSet(0, true);
            Session["Admin_RoleSpecialPrivilege_Mapping"] = null;
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, txtRoleCode, txtRoleCode.ID, imgbtnRoleCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRolePrivilege, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRolePrivilege, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();

                    ViewState["CurrentNode"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    Fill_Combo();
                    Set_Grid_Value_From_DataSet(0, true);
                    Set_Privilege_Column();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Edit_GridRow"] = true;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRoleCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvRoleCode.ErrorMessage = (Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvInterfaceType.ErrorMessage = (Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvrdtrvwModules.ErrorMessage = (Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRolePrivilege);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRoleCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRoleID);
                                                varControlArrayList.Add(txtRoleCode);
                                                varControlArrayList.Add(txtRole);
                                                varControlArrayList.Add(hdfIsFixedUser);
                                                varControlArrayList.Add(hdfRoleTypeID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_12, varSearchComponent.Length);
                                                if (txtRoleCode.Text != "")
                                                {
                                                    if (Convert.ToBoolean(hdfIsFixedUser.Value) == true)
                                                    {
                                                        btnSave.Enabled = false;
                                                    }
                                                    else
                                                    {
                                                        btnSave.Enabled = true;
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInterfaceType);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRoleCode);
                                                }
                                                BL_Common.Form_Common_Method.Fill_TreeView(Session, rdtrvwModules, BL_Common.Common.Enum_SoftwareSubComponent.Auto_menuitem, objLogin_Information.LoginLanguageID, Convert.ToByte(hdfRoleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleTypeID.Value), Convert.ToByte(cmbInterfaceType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInterfaceType.SelectedValue));
                                                ViewState["CurrentNode"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                Set_Grid_Value_From_DataSet(0, true);
                                                Session["Admin_RoleSpecialPrivilege_Mapping"] = null;
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                    }
                    break;

            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet(rdtrvwModules.SelectedValue) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["Admin_RolePrivilege_Mapping"] != null))
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                int varError_Number = 0;

                try
                {
                    //$$$Screen will alwase be in insert/delete mode
                    varError_Number = objWS_Admin.Admin_MRolePrivilege_SavePrivilegesInformation(Convert.ToInt32(hdfRoleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleID.Value), (DataSet)Session["Admin_RolePrivilege_Mapping"]);
                    varError_Number = objWS_Admin.Admin_MRolePrivilege_SaveSpecialPrivilegesInformation(Convert.ToInt32(hdfRoleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleID.Value), (DataSet)Session["Admin_RoleSpecialPrivilege_Mapping"]);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Session["Admin_RoleSpecialPrivilege_Mapping"] = null;
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        //Session["Admin_RolePrivilege_Mapping"] = null;
                        Set_Grid_Value_From_DataSet(0, true);
                        RadTreeNodeEventArgs trnodeeargs = new RadTreeNodeEventArgs(rdtrvwModules.SelectedNode);
                        NodeClick_Click(rdtrvwModules, trnodeeargs);
                        grdRightsInformation.Rebind();
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(rdtrvwModules.SelectedValue), false);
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

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInterfaceType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_InterfaceType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
        }

        protected void grdRightsInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdRightsInformation.DataSource = (Session["Admin_RolePrivilege_Mapping"] as DataSet).Tables[ViewState["CurrentNode"].ToString()];
        }

        protected void SetViewScreen_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked = true;
            }
        }

        protected void SetPreViewReport_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = true;
            }
        }


        //protected void grdRightsInformation_ItemCreated(Object sender, GridItemEventArgs e)
        //{
        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        //((e.Item as GridEditableItem)[pconst_grdRightsInformation_ViewScreen].Controls[0] as CheckBox).AutoPostBack = true;
        //        //((e.Item as GridEditableItem)[pconst_grdRightsInformation_ViewScreen].Controls[0] as CheckBox).CheckedChanged += new EventHandler(ViewScreen_CheckedChanged);

        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_PreViewReport].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_PreViewReport].Controls[0] as CheckBox).CheckedChanged += new EventHandler(PreViewReport_CheckedChanged);

        //      //  //((e.Item as GridEditableItem)[pconst_grdRightsInformation_Save].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Update].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Delete].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Search].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_PreViewReport].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Authorize].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Reverse].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Cancel].Controls[0] as CheckBox).AutoPostBack = true;

        //      ////  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Save].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Update].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Delete].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Search].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_PreViewReport].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Authorize].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Reverse].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Cancel].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetViewScreen_CheckedChanged);


        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Print].Controls[0] as CheckBox).AutoPostBack = true;
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Export].Controls[0] as CheckBox).AutoPostBack = true;

        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Print].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetPreViewReport_CheckedChanged);
        //      //  ((e.Item as GridEditableItem)[pconst_grdRightsInformation_Export].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetPreViewReport_CheckedChanged);



        //        //((e.Item as GridEditableItem)[pconst_grdRightsInformation_Select].FindControl("ViewScreen") as CheckBox).AutoPostBack = true;
        //        //((e.Item as GridEditableItem)[pconst_grdRightsInformation_Select].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SelectAll_CheckedChanged);
        //    }
        //}

        protected void SelectAll_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if (Convert.ToByte(cmbInterfaceType.SelectedValue) == (byte)BL_Common.Common.Enum_InterfaceType.InterfaceType_Page)
            {
                if ((varGridEditableItem[pconst_grdRightsInformation_Select].FindControl(pconst_grdRightsInformation_Select) as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Save].FindControl(pconst_grdRightsInformation_Save) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Save].FindControl(pconst_grdRightsInformation_Save) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Update].FindControl(pconst_grdRightsInformation_Update) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Update].FindControl(pconst_grdRightsInformation_Update) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Search].FindControl(pconst_grdRightsInformation_Search) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Search].FindControl(pconst_grdRightsInformation_Search) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Authorize].FindControl(pconst_grdRightsInformation_Authorize) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Authorize].FindControl(pconst_grdRightsInformation_Authorize) as CheckBox).Enabled;
                    // (varGridEditableItem[pconst_grdRightsInformation_Reverse].FindControl(pconst_grdRightsInformation_Reverse) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Reverse].FindControl(pconst_grdRightsInformation_Reverse) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Cancel].FindControl(pconst_grdRightsInformation_Cancel) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Cancel].FindControl(pconst_grdRightsInformation_Cancel) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Delete].FindControl(pconst_grdRightsInformation_Delete) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Delete].FindControl(pconst_grdRightsInformation_Delete) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_ExportToExcel].FindControl(pconst_grdRightsInformation_ExportToExcel) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_ExportToExcel].FindControl(pconst_grdRightsInformation_ExportToExcel) as CheckBox).Enabled;
                }
                else
                {
                    (varGridEditableItem[pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Save].FindControl(pconst_grdRightsInformation_Save) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Update].FindControl(pconst_grdRightsInformation_Update) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Delete].FindControl(pconst_grdRightsInformation_Delete) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Search].FindControl(pconst_grdRightsInformation_Search) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Authorize].FindControl(pconst_grdRightsInformation_Authorize) as CheckBox).Checked = false;
                    //(varGridEditableItem[pconst_grdRightsInformation_Reverse].FindControl(pconst_grdRightsInformation_Reverse) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Cancel].FindControl(pconst_grdRightsInformation_Cancel) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_ExportToExcel].FindControl(pconst_grdRightsInformation_ExportToExcel) as CheckBox).Checked = false;

                }
            }
            else if (Convert.ToByte(cmbInterfaceType.SelectedValue) == (byte)BL_Common.Common.Enum_InterfaceType.InterfaceType_Report)
            {
                if ((varGridEditableItem[pconst_grdRightsInformation_Select].FindControl(pconst_grdRightsInformation_Select) as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Print].FindControl(pconst_grdRightsInformation_Print) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Print].FindControl(pconst_grdRightsInformation_Print) as CheckBox).Enabled;
                    (varGridEditableItem[pconst_grdRightsInformation_Export].FindControl(pconst_grdRightsInformation_Export) as CheckBox).Checked = (varGridEditableItem[pconst_grdRightsInformation_Export].FindControl(pconst_grdRightsInformation_Export) as CheckBox).Enabled;
                }
                else
                {
                    (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Print].FindControl(pconst_grdRightsInformation_Print) as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdRightsInformation_Export].FindControl(pconst_grdRightsInformation_Export) as CheckBox).Checked = false;

                }
            }
        }

        protected void ViewScreen_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdRightsInformation_ViewScreen].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdRightsInformation_Save].FindControl(pconst_grdRightsInformation_Save) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Update].FindControl(pconst_grdRightsInformation_Update) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Delete].FindControl(pconst_grdRightsInformation_Delete) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Search].FindControl(pconst_grdRightsInformation_Search) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Authorize].FindControl(pconst_grdRightsInformation_Authorize) as CheckBox).Checked = false;
                //   (varGridEditableItem[pconst_grdRightsInformation_Reverse].FindControl(pconst_grdRightsInformation_Reverse) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Cancel].FindControl(pconst_grdRightsInformation_Cancel) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_ExportToExcel].FindControl(pconst_grdRightsInformation_ExportToExcel) as CheckBox).Checked = false;
            }
        }


        protected void PreViewReport_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdRightsInformation_PreViewReport].FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdRightsInformation_Print].FindControl(pconst_grdRightsInformation_Print) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Export].FindControl(pconst_grdRightsInformation_Export) as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdRightsInformation_Export].FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked = false;
            }
        }
        //New Added Code
        protected void grdRightsInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_GridRow"] == true)
            {
                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    if ((grdRightsInformation.Items[i][pconst_grdRightsInformation_SoftwareSubComponentID].Text != "1") && (grdRightsInformation.Items[i][pconst_grdRightsInformation_SoftwareSubComponentID].Text != "0"))
                    {
                        grdRightsInformation.Items[i].Edit = true;
                    }
                }

                grdRightsInformation.Rebind();
                Set_Module_Privilege();
                ViewState["Edit_GridRow"] = false;
            }
        }
        protected void grdRightsInformation_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
        }

        private void Set_Module_Privilege()
        {
            try
            {
                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    foreach (GridColumn dtColumns in grdRightsInformation.Columns)
                    {
                        if (grdRightsInformation.Items[i][dtColumns.UniqueName].Controls[0] is TextBox)
                        {
                            if ((grdRightsInformation.Items[i][dtColumns.UniqueName].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                string str = dtColumns.UniqueName.Substring(dtColumns.UniqueName.IndexOf("_") + 1, ((dtColumns.UniqueName.Length) - (dtColumns.UniqueName.IndexOf("_") + 1)));
                                (grdRightsInformation.Items[i][str].FindControl(str) as CheckBox).Enabled = false;

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void grdRightsInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if ((item[pconst_grdRightsInformation_HasSpecialPrivilege].Controls[0] as CheckBox).Checked == true)
                {
                    ImageButton btnSpecialPrivilege = (ImageButton)item[pconst_grdRightsInformation_Special].FindControl("ImageButton1");

                    btnSpecialPrivilege.Attributes.Add("onclick", "Open_RoleSpecialPrivilegeWindow(" + hdfRoleID.Value + "," + (item[pconst_grdRightsInformation_SoftwareSubComponentID].Controls[0] as TextBox).Text + ")");
                }
                else
                {
                    ImageButton btnSpecialPrivilege = (ImageButton)item[pconst_grdRightsInformation_Special].FindControl("ImageButton1");
                    btnSpecialPrivilege.Visible = false;
                }
            }

        }

        protected void Set_Privilege_Column()
        {
            if (Convert.ToByte(cmbInterfaceType.SelectedValue) == (byte)BL_Common.Common.Enum_InterfaceType.InterfaceType_Page)
            {
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_PreViewReport].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Export].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Cancel].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Save].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Update].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Delete].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Search].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_ViewScreen].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Authorize].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Special].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Print].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Activate].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Deactivate].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Reverse].Visible = true;
                // grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_ExportToExcel].Visible = true;

            }
            if (Convert.ToByte(cmbInterfaceType.SelectedValue) == (byte)BL_Common.Common.Enum_InterfaceType.InterfaceType_Report)
            {
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Save].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Update].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Delete].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Search].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_ViewScreen].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Authorize].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Reverse].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Special].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_PreViewReport].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Export].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Cancel].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Print].Visible = true;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Activate].Visible = false;
                grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_Deactivate].Visible = false;
                //grdRightsInformation.Columns[pconst_grdRightsInformation_colIndex_ExportToExcel].Visible = false;
            }
        }

        protected void imgbtnRoleCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRoleCode_TextChanged(sender, e);
        }

        protected void txtRoleCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, txtRoleCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRoleCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToBoolean(My_DataRow["IsFixedUser"]) == true)
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }

            if (My_DataRow["Code"].ToString() != "")
            {
                txtRoleCode.Text = My_DataRow["Code"].ToString();
                txtRole.Text = My_DataRow["Description"].ToString();
                hdfRoleID.Value = My_DataRow["ID"].ToString();
                hdfRoleTypeID.Value = My_DataRow["RoleTypeID"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInterfaceType);
            }
            else
            {
                txtRoleCode.Text = "";
                txtRole.Text = "";
                hdfRoleID.Value = "";
                hdfRoleTypeID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRoleCode);
            }
            BL_Common.Form_Common_Method.Fill_TreeView(Session, rdtrvwModules, BL_Common.Common.Enum_SoftwareSubComponent.Auto_menuitem, objLogin_Information.LoginLanguageID, Convert.ToByte(hdfRoleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRoleTypeID.Value), Convert.ToByte(cmbInterfaceType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInterfaceType.SelectedValue));
            ViewState["CurrentNode"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            Set_Grid_Value_From_DataSet(0, true);
            Session["Admin_RoleSpecialPrivilege_Mapping"] = null;
        }

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            if (hdfRoleID.Value == "")
            {
                ajxmngr.Alert((Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRoleCode);
                return;
            }
            else if (cmbInterfaceType.SelectedValue == "" || cmbInterfaceType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInterfaceType);
                return;
            }

            if ((Update_Into_Detail_DataSet(ViewState["CurrentNode"].ToString()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                RadTreeNodeCollection nextNode = e.Node.Nodes;
                ViewState["CurrentNode"] = e.Node.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(e.Node.Value), false);
            }
        }


        protected void ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;

            if ((sender as CheckBox).ID == pconst_grdRightsInformation_ViewScreen)
            {
                ViewScreen_CheckedChanged(sender, e);

            }
            if ((sender as CheckBox).ID == pconst_grdRightsInformation_PreViewReport)
            {
                PreViewReport_CheckedChanged(sender, e);
            }

            if ((sender as CheckBox).Checked == true)
            {
                if ((sender as CheckBox).ID == pconst_grdRightsInformation_Save ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_Update ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_Delete ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_Search ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_PreViewReport ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_Cancel ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_Authorize ||
                (sender as CheckBox).ID == pconst_grdRightsInformation_Activate ||
                 (sender as CheckBox).ID == pconst_grdRightsInformation_Deactivate ||
                 (sender as CheckBox).ID == pconst_grdRightsInformation_ExportToExcel
                )
                {
                    SetViewScreen_CheckedChanged(sender, e);

                }
                if ((sender as CheckBox).ID == pconst_grdRightsInformation_Print && cmbInterfaceType.SelectedValue == "2"
                )
                {
                    SetPreViewReport_CheckedChanged(sender, e);

                }
            }



        }

        protected void ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdRightsInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Checked = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;
                    dataItem.Selected = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;

                    if (((sender as CheckBox).ID == pconst_grdRightsInformation_Save ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Update ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Delete ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Search ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_PreViewReport ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Cancel ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Authorize ||
                 (sender as CheckBox).ID == pconst_grdRightsInformation_ExportToExcel
                       &&
                        ((dataItem.FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked == false)
                       ))
                    {
                        (dataItem.FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;
                        dataItem.Selected = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;

                    }
                    if (((sender as CheckBox).ID == pconst_grdRightsInformation_Print
                        &&
                        ((dataItem.FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked == false)
                    ))
                    {
                        (dataItem.FindControl(pconst_grdRightsInformation_PreViewReport) as CheckBox).Checked = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;
                        dataItem.Selected = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled; ;

                    }

                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdRightsInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Checked = false;
                    dataItem.Selected = false;

                    if (((sender as CheckBox).ID == pconst_grdRightsInformation_Save ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Update ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Delete ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Search ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_PreViewReport ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Cancel ||
                       (sender as CheckBox).ID == pconst_grdRightsInformation_Authorize ||
                        (sender as CheckBox).ID == pconst_grdRightsInformation_ExportToExcel
                       &&
                        ((dataItem.FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked == true)
                       ))
                    {
                        (dataItem.FindControl(pconst_grdRightsInformation_ViewScreen) as CheckBox).Checked = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;
                        dataItem.Selected = (dataItem.FindControl((sender as CheckBox).ID) as CheckBox).Enabled;

                    }
                }

            }
        }

        protected void lnkbtnRoleMap_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_RoleMapping();", true);
        }

        //protected void Save_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //}

        //protected void Save_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdRightsInformation.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("Save") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdRightsInformation.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("Save") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}
    }


}
