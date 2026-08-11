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
using System.Collections;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_UserDefinedType : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_Admin With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_UserDefinedTypeDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdTypeInformation_Edit = "Edit";
        const string pconst_grdTypeInformation_Delete = "Delete";
        const string pconst_grdTypeInformation_Code = "Code#";
        const string pconst_grdTypeInformation_Description = "Description#";
        const string pconst_grdTypeInformation_Description1 = "Description1#";
        const string pconst_grdTypeInformation_Language = "language";
        const string pconst_grdTypeInformation_IsDeactivate = "IsDeactivate";
        const string pconst_grdTypeInformation_IsDefault = "IsDefault";
        const string pconst_grdTypeInformation_CreatedBy = "CreatedBy";
        const string pconst_grdTypeInformation_CreationDate = "CreationDate";
        const string pconst_grdTypeInformation_ModifyBy = "ModifyBy";
        const string pconst_grdTypeInformation_ModificationDate = "ModificationDate";
        const string pconst_grdTypeInformation_UserDefineTypeID = "UserDefineTypeID";

        //*** Changes required grid column index constants
        const int pconst_grdTypeInformation_ColIndex_Edit = 0;
        const int pconst_grdTypeInformation_ColIndex_Delete = 1;
        const int pconst_grdTypeInformation_ColIndex_Code = 2;
        const int pconst_grdTypeInformation_ColIndex_Description = 3;
        const int pconst_grdTypeInformation_ColIndex_Description1 = 4;
        const int pconst_grdTypeInformation_ColIndex_IsDeactivate = 5;
        const int pconst_grdTypeInformation_ColIndex_IsDefault = 6;
        const int pconst_grdTypeInformation_ColIndex_CreatedBy = 7;
        const int pconst_grdTypeInformation_ColIndex_CreationDate = 8;
        const int pconst_grdTypeInformation_ColIndex_ModifyBy = 9;
        const int pconst_grdTypeInformation_ColIndex_ModificationDate = 10;
        const int pconst_grdTypeInformation_ColIndex_UserDefineTypeID = 11;
        const int pconst_grdTypeInformation_ColIndex_Language = 12;
        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvUserDefine.ErrorMessage = (Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdTypeInformation.EditItems.Count != 0) || (grdTypeInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Common_UserDefinedType"] as DataSet).Tables[0], pconst_grdTypeInformation_Description, pconst_grdTypeInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdTypeInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Common_UserDefinedType"] as DataSet).Tables[0], pconst_grdTypeInformation_ColIndex_UserDefineTypeID, pconst_grdTypeInformation_ColIndex_Delete, false, pconst_grdTypeInformation_ColIndex_Code) == false)
                    {
                        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTypeInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdTypeInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Common_UserDefinedType"] as DataSet).Tables[0], pconst_grdTypeInformation_ColIndex_UserDefineTypeID, pconst_grdTypeInformation_ColIndex_Delete, false, pconst_grdTypeInformation_ColIndex_Description) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdTypeInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Common_UserDefinedType"] as DataSet).Tables[0], pconst_grdTypeInformation_ColIndex_UserDefineTypeID, pconst_grdTypeInformation_ColIndex_Delete, false, pconst_grdTypeInformation_ColIndex_Description1) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTypeInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((Session["Common_UserDefinedType"] as DataSet).Tables[0].Select("" + pconst_grdTypeInformation_IsDefault + "= true and " + pconst_grdTypeInformation_Delete + "=false").Length > 1)
                {
                    ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataTable dtTable = (Session["Common_UserDefinedType"] as DataSet).Tables[pconstDataSet_Table_UserDefinedTypeDetail];
                for (int i = 0; i < dtTable.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(dtTable.Rows[i][pconst_grdTypeInformation_ColIndex_IsDeactivate]) == true)
                    {
                        if (Convert.ToBoolean(dtTable.Rows[i][pconst_grdTypeInformation_ColIndex_IsDefault]) == true)
                        {
                            ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTypeInformation, i, pconst_grdTypeInformation_IsDefault);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varUserDefineSoftwareSubComponentID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varUserDefineSoftwareSubComponentID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTypeInformation);
                    Session["Common_UserDefinedType"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_UserDefinedType_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varUserDefineSoftwareSubComponentID == 0 && varFromPageLoad == false)
                {
                    (Session["Common_UserDefinedType"] as DataSet).Tables[0].Rows.Clear();
                    Session["Common_UserDefinedType_Original"] = (Session["Common_UserDefinedType"] as DataSet).Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MUserDefinedType_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt16(varUserDefineSoftwareSubComponentID));
                    Session["Common_UserDefinedType"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_UserDefinedType_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(short varUserDefineSoftwareSubComponentID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdTypeInformation);

                if (Search_Detail_Information(varUserDefineSoftwareSubComponentID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdTypeInformation.DataSource = (DataSet)Session["Common_UserDefinedType"];
                    grdTypeInformation.VirtualItemCount = (Session["Common_UserDefinedType"] as DataSet).Tables[0].Rows.Count;
                    grdTypeInformation.CurrentPageIndex = 0;
                    grdTypeInformation.DataBind();
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                cmbSSC.SelectedItem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["UserDefineTypeSoftwareSubComponentID"] = 0;

               // RadTreeView treeViewBusinessProcess = (RadTreeView)cmbUserDefine.Items[0].FindControl("rdtrvwUserDefine");
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(cmbSSC.SelectedValue == "" ? 0.ToString() : cmbSSC.SelectedValue)] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]), false);

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }

        }

        #endregion

        #region Page_Load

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmUserDefinedType);
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, hlnkHelp);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    //Grid New Code
                    ViewState["UserDefineTypeSoftwareSubComponentID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTypeInformation, null);

                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    
                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Description1].Visible = true;
                        grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Description1].UniqueName = pconst_grdTypeInformation_Description1;
                        grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Language].Visible = true;
                    }
                    else
                    {
                        grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Description1].Visible = false;
                        grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Description1].UniqueName = pconst_grdTypeInformation_Description1.Remove(pconst_grdTypeInformation_Description1.Length - 1);
                        grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Language].Visible = false;
                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSSC, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_menuitem, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);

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

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //RadTreeView treeViewBusinessProcess = (RadTreeView)cmbSSC.Items[0].FindControl("rdtrvwUserDefine");
                        varError_Number = objWS_Admin.Admin_MUserDefinedType_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbSSC.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSSC.SelectedValue), (bool)ViewState["AutomaticNumberingSystem"], objLogin_Information.LoginUserID, (Session["Common_UserDefinedType"] as DataSet));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //change msg as save successful
                            Set_Grid_Value_From_DataSet(Convert.ToInt16(cmbSSC.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSSC.SelectedValue), false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            //Grid New Code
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                        }
                    }
                    catch (Exception ex)

                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                    }
                    finally
                    {
                        objWS_Admin = null;
                    }
                }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
        }

        protected void dsMainMenu_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMainMenu, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Auto_menuitem);
        }

        protected void cmbSSC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSSC.SelectedValue != "0" || cmbSSC.SelectedValue != "")
            {
                ViewState["UserDefineTypeSoftwareSubComponentID"] = cmbSSC.SelectedValue;
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]), false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"])] = null;
                //cmbUserDefine.SelectedItem.Text = cmbSSC.SelectedValue;
                byte varNumberingSystem = BL_Common.Form_Common_Method.Get_AutomaticNumberingSystem(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]));
                if (varNumberingSystem == 1)
                {
                    ViewState["AutomaticNumberingSystem"] = true;
                    ViewState["NumberingSystem_Applied"] = true;
                }
                else if (varNumberingSystem == 2)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["NumberingSystem_Applied"] = true;
                }
                else
                {
                    ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    ViewState["NumberingSystem_Applied"] = false;
                }
            }
            else
            {
                ViewState["UserDefineTypeSoftwareSubComponentID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]), false);
                lblMessage.Text = "";
            }

        }
        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            RadTreeNodeCollection nextNode = e.Node.Nodes;
            if (nextNode.Count == 0)
            {
                ViewState["UserDefineTypeSoftwareSubComponentID"] = e.Node.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]), false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"])] = null;
                cmbSSC.SelectedItem.Text = e.Node.Text;
                byte varNumberingSystem = BL_Common.Form_Common_Method.Get_AutomaticNumberingSystem(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]));
                if (varNumberingSystem == 1)
                {
                    ViewState["AutomaticNumberingSystem"] = true;
                    ViewState["NumberingSystem_Applied"] = true;
                }
                else if (varNumberingSystem == 2)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["NumberingSystem_Applied"] = true;
                }
                else
                {
                    ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    ViewState["NumberingSystem_Applied"] = false;
                }
            }
            else
            {
                ViewState["UserDefineTypeSoftwareSubComponentID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["UserDefineTypeSoftwareSubComponentID"]), false);
                lblMessage.Text = "";
                cmbSSC.SelectedItem.Text = "";
            }
        }

        #region Grid_Related_Code

        protected void IsDeactivate(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem;
            varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdTypeInformation_IsDeactivate].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Enabled = true;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox));


            //e = (GridItemEventArgs)Session["grdItemInformation_Row"];

            //IsDeactivate_CheckedChanged(sender, (GridCommandEventArgs)e);
            //((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Checked  = false;
        }

        protected void IsDeactivate_CheckedChanged(object sender, GridCommandEventArgs e)
        {
            //((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Checked = false;
        }

        protected void grdScanDocumentInformationDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDeactivate].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDeactivate].Controls[0] as CheckBox).CheckedChanged += new EventHandler(IsDeactivate);
            }
        }
        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdTypeInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdTypeInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTypeInformation, (Session["Common_UserDefinedType"] as DataSet).Tables[pconstDataSet_Table_UserDefinedTypeDetail], pconst_grdTypeInformation_Edit, pconst_grdTypeInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.
        protected void grdTypeInformation_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {

            if ((grdTypeInformation.EditItems.Count != 0) || (grdTypeInformation.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdTypeInformation.Rebind();
        }

        //Grid New Code
        protected void grdTypeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTypeInformation.DataSource = (DataSet)Session["Common_UserDefinedType"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdTypeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTypeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Code].UniqueName = pconst_grdTypeInformation_Code.Remove(pconst_grdTypeInformation_Code.Length - 1);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdTypeInformation_Description].Controls[0] as TextBox), (item[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox));
                }
                else
                {
                    grdTypeInformation.Columns[pconst_grdTypeInformation_ColIndex_Code].UniqueName = pconst_grdTypeInformation_Code;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdTypeInformation_Code].Controls[0] as TextBox), (item[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox));
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdTypeInformation_Code].Controls[0] as TextBox), (item[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdTypeInformation_Description].Controls[0] as TextBox), (item[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox));
                }

            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdTypeInformation_Code + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        //Grid New Code
        protected void grdTypeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            //RadTreeView treeViewBusinessProcess = (RadTreeView)cmbSSC.Items[0].FindControl("rdtrvwUserDefine");
            short varSoftwareSubComponentID = Convert.ToInt16(cmbSSC.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSSC.SelectedValue);
            Session["grdTypeInformation_Row"] = e;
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
                Session["Common_UserDefinedType"] = null;
                Session["Common_UserDefinedType"] = (Session["Common_UserDefinedType_Original"] as DataSet).Copy();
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
                    ViewState["UserDefineTypeID"] = (grdTypeInformation.Items[e.Item.ItemIndex][pconst_grdTypeInformation_UserDefineTypeID]).Text;
                    if (objWS_Admin.Admin_MUserDefinedType_Check_UserDefineType_Mapped(varSoftwareSubComponentID, Convert.ToInt32(ViewState["UserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["UserDefineTypeID"].ToString())) == true)
                    {
                        e.Canceled = true;
                    }

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    //if (((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDeactivate].Controls[0] as CheckBox).Checked == true)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Checked = false;
                    //    ((e.Item as GridEditableItem)[pconst_grdTypeInformation_IsDefault].Controls[0] as CheckBox).Enabled = false;
                    //}

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (cmbSSC.SelectedItem.Text == "")
                    {
                        ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        e.Canceled = true;
                    }
                    else if ((bool)ViewState["NumberingSystem_Applied"] == false)
                    {
                        ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        e.Canceled = true;
                    }
                    else if (grdTypeInformation.EditItems.Count != 0 || grdTypeInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Common_UserDefinedType"];
                Session["Common_UserDefinedType"] = SQL_MyDataSet_Detail_Information;
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdTypeInformation_Code)
                {
                    ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTypeInformation, varItemIndex, pconst_grdTypeInformation_Code);
                }

                if (varColumnUniqueName == pconst_grdTypeInformation_Description)
                {
                    ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTypeInformation, varItemIndex, pconst_grdTypeInformation_Description);
                }
                if (varColumnUniqueName == pconst_grdTypeInformation_Description1)
                {
                    ajxmngr.Alert((Session["Common_MUserDefinedType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTypeInformation, varItemIndex, pconst_grdTypeInformation_Description1);
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Common_UserDefinedType"];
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
                                DataSet_Row[pconst_grdTypeInformation_Delete] = false;
                                DataSet_Row[pconst_grdTypeInformation_UserDefineTypeID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Common_UserDefinedType"] = SQL_MyDataSet_Detail_Information;
                                grdTypeInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdTypeInformation_Edit] = true;
                                Session["Common_UserDefinedType"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTypeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    //RadTreeView treeViewBusinessProcess = (RadTreeView)cmbSSC.Items[0].FindControl("rdtrvwUserDefine");
                    short varSoftwareSubComponentID = Convert.ToInt16(cmbSSC.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSSC.SelectedValue);
                    ViewState["UserDefineTypeID"] = (grdTypeInformation.Items[e.Item.ItemIndex][pconst_grdTypeInformation_UserDefineTypeID]).Text;
                    if (objWS_Admin.Admin_MUserDefinedType_Check_UserDefineType_Mapped(varSoftwareSubComponentID, Convert.ToInt32(ViewState["UserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["UserDefineTypeID"].ToString())) == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        e.Canceled = false;
                    }
                    if (e.Canceled == false)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["Common_UserDefinedType"];
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdTypeInformation.CurrentPageIndex * grdTypeInformation.PageSize) + e.Item.ItemIndex][pconst_grdTypeInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdTypeInformation.CurrentPageIndex * grdTypeInformation.PageSize) + e.Item.ItemIndex][pconst_grdTypeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdTypeInformation.CurrentPageIndex * grdTypeInformation.PageSize) + e.Item.ItemIndex][pconst_grdTypeInformation_Delete].ToString()));
                        Session["Common_UserDefinedType"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
