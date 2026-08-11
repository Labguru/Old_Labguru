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

namespace DentaSoft.Finance
{
    public partial class pg_Fi_acc_TPageLockingSystem : System.Web.UI.Page
    {
        //*** Replace PP_MProductBrand With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PageLockSystem = 0;

        const string pconst_grdPageLockSystem_Select = "Select";
        const string pconst_grdPageLockSystem_PageLockSystemID = "PageLockSystemID#";
        const string pconst_grdPageLockSystem_SoftwareSubcomponentID = "SoftwareSubcomponentID";
        const string pconst_grdPageLockSystem_Description = "Description";
        const string pconst_grdPageLockSystem_Description_Display = "Description_Display";
        const string pconst_grdPageLockSystem_FromDate = "FromDate";
        const string pconst_grdPageLockSystem_ToDate = "ToDate";
        const string pconst_grdPageLockSystem_Createdby = "Createdby";
        const string pconst_grdPageLockSystem_CreationDate = "CreationDate";

        const int pconst_grdPageLockSystem_ColIndex_Select = 0;
        const int pconst_grdPageLockSystem_ColIndex_PageLockSystemID = 1;
        const int pconst_grdPageLockSystem_ColIndex_SoftwareSubcomponentID = 2;
        const int pconst_grdPageLockSystem_ColIndex_Description = 3;
        const int pconst_grdPageLockSystem_ColIndex_Description_Display = 4;
        const int pconst_grdPageLockSystem_ColIndex_FromDate = 6;
        const int pconst_grdPageLockSystem_ColIndex_ToDate = 7;
        const int pconst_grdPageLockSystem_ColIndex_Createdby = 8;
        const int pconst_grdPageLockSystem_ColIndex_CreationDate = 9;


        int pvarDataSet_RowCounter;
        const string pconst_grdPageLockSystem_User_Edit = "Edit";
        const string pconst_grdPageLockSystem_User_Delete = "Delete";
        const string pconst_grdPageLockSystem_User_UserID = "UserID#";
        const string pconst_grdPageLockSystem_User_UserCode = "UserCode";
        const string pconst_grdPageLockSystem_User_User = "user";
        const string pconst_grdPageLockSystem_User_Remark = "Remark";
        const string pconst_grdPageLockSystem_User_Createdby = "Createdby";
        const string pconst_grdPageLockSystem_User_CreationDate = "CreationDate";
        const string pconst_grdPageLockSystem_User_ModifyBy = "ModifyBy";
        const string pconst_grdPageLockSystem_User_ModificationDate = "ModificationDate";

        const int pconst_grdPageLockSystem_User_ColIndex_Edit = 0;
        const int pconst_grdPageLockSystem_User_ColIndex_Delete = 1;
        const int pconst_grdPageLockSystem_User_ColIndex_LoginuserID = 4;
        const int pconst_grdPageLockSystem_User_ColIndex_LoginuserCode = 5;
        const int pconst_grdPageLockSystem_User_ColIndex_Loginuser = 6;
        const int pconst_grdPageLockSystem_User_ColIndex_Remark = 8;
        const int pconst_grdPageLockSystem_User_ColIndex_Createdby = 9;
        const int pconst_grdPageLockSystem_User_ColIndex_CreationDate = 10;
        const int pconst_grdPageLockSystem_User_ColIndex_ModifyBy = 11;
        const int pconst_grdPageLockSystem_User_ColIndex_ModificationDate = 12;


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        WS_DentaSoft.WS_Finance objWS_Finance;


        #endregion



        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PP_MProductBrand_DataSet"] == null ? null : (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MProductBrand_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MProductBrand_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                if ((ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
                {
                    //cmbFinancialYear.SelectedValue = (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter]["FinancialYear"].ToString() == "" ? "0" : (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter]["FinancialYear"].ToString();
                    cmbFinancialYear.SelectedValue = (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter]["FinancialYear"].ToString();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    if (cmbFinancialYear.SelectedValue != "0")
                    {
                        chkLockEntireLabguru.Checked = true;
                        cmbFinancialYear.Enabled = true;
                        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginCompanyID, false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, false);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
                    }
                    else
                    {
                        chkLockEntireLabguru.Checked = false;
                        cmbFinancialYear.Enabled = false;
                        cmbFinancialYear.Items.Clear();
                    }
                    cmbFinancialYear.SelectedValue = (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter]["FinancialYear"].ToString();
                    lblModifyBy.Text = (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblModificationDate.Text = (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                }
                else
                {
                    lblModifyBy.Text = "";
                    lblModificationDate.Text = "";
                }
                ViewState["DepartmentSelected"] = false;
              
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TPageLockingSystem)] = null;
                Set_MultiLanguage_Attribute();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion



        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PageLockSystem].Rows[pvarDataSet_RowCounter].Delete();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes




                //*** Screen wise changes
                //lblCreatedBy.Text = "";
                //lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["PageLockSystemID"] = 0;
                ViewState["SoftwareSubcomponentID"] = 0;

                Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MProductBrand_DataAdapter"] = null;
                ViewState["PP_MProductBrand_DataSet"] = null;
                ViewState["Set_Edit_Delete_Column"] = true;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TPageLockingSystem)] = null;
                Set_MultiLanguage_Attribute();

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["Fi_acc_tPageLockingSystem"] as DataSet).Tables[0], pconst_grdPageLockSystem_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Exceptionalusermapping"] as DataSet).Tables[0], pconst_grdPageLockSystem_User_User, pconst_grdPageLockSystem_User_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem_User);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                DataSet Sql_MyDataSet_Select;
                Sql_MyDataSet_Select = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];
                DataSet Sql_MyDataSet_Exceptionaluser;
                Sql_MyDataSet_Exceptionaluser = (DataSet)ViewState["Exceptionalusermapping"];
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdPageLockSystem_User, (ViewState["Exceptionalusermapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdPageLockSystem_User_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPageLockSystem_User_ColIndex_LoginuserID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem_User);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkLockEntireLabguru.Checked == true && cmbFinancialYear.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Financial Year.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < Sql_MyDataSet_Select.Tables[0].Rows.Count; i++)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {
                        if (Convert.ToBoolean(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_Select]) == true)
                        {
                            if (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]) == objLogin_Information.NullDate) // == System.DBNull.Value
                            {
                                {
                                    ajxmngr.Alert("Please Provide From Date");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            //if (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_ToDate]) == objLogin_Information.NullDate)
                            //{
                            //    {
                            //        ajxmngr.Alert("Please Provide ToDate");
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                            //        //BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPageLockSystem, i, pconst_grdPageLockSystem_ToDate);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}
                            if ((Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]) > objLogin_Information.ServerDate.Date))
                            {
                                ajxmngr.Alert("From date can not be Greater than server date");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                                //BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPageLockSystem, i, pconst_grdPageLockSystem_FromDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_ToDate]) != objLogin_Information.NullDate)
                            {
                                if ((Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_ToDate]) < (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]))))
                                {
                                    ajxmngr.Alert("To Date can not be Less than From Date.");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                                    //BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPageLockSystem, i, pconst_grdPageLockSystem_ToDate);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        if (Convert.ToBoolean(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_Select]) == false)
                        {
                            if (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]) != objLogin_Information.NullDate)
                            {
                                Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate] = objLogin_Information.NullDate;
                            }
                            if (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_ToDate]) != objLogin_Information.NullDate)
                            {
                                Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_ToDate] = objLogin_Information.NullDate;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

        #endregion

        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TPageLockingSystem) + ",'" + ViewState["PageLockSystemID"].ToString() + "',0,0,true)");
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TPageLockingSystem, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TPageLockingSystem, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MProductBrand_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmProductType);
                    }

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["PageLockSystemID"] = 0;
                    ViewState["SoftwareSubcomponentID"] = 0;
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    ViewState["DepartmentSelected"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPageLockSystem_User);
                    ViewState["Exceptionalusermapping"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Exceptionalusermapping_Org"] = (ViewState["Exceptionalusermapping"] as DataSet).Copy();
                    grdPageLockSystem_User.DataSource = ViewState["Exceptionalusermapping"];
                    grdPageLockSystem_User.DataBind();

                    if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                    {
                        LockTR.Attributes.Add("style", "display:none");
                      
                    }
                    Set_MultiLanguage_Attribute();
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID);
                    btnSearch_Click(null, null);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(byte varOrganizationLanguageID, byte varLoginLanguageID)
        {
            try
            {
                if (Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPageLockSystem.DataSource = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];
                    grdPageLockSystem.VirtualItemCount = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet).Tables[0].Rows.Count;
                    grdPageLockSystem.DataBind();
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                }

                if (Search_Detail_Information_UserMapping() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPageLockSystem_User.DataSource = (DataSet)ViewState["Exceptionalusermapping"];
                    grdPageLockSystem_User.VirtualItemCount = (ViewState["Exceptionalusermapping"] as DataSet).Tables[0].Rows.Count;
                    grdPageLockSystem_User.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }


        #endregion
        #region Search_Detail_Information_UserMapping  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_UserMapping()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Finance.Fi_acc_TPageLockingSystem_USer_Search();
                ViewState["Exceptionalusermapping"] = SQL_MyDataSet_Detail_Information;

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
        #region Search_Detail_Information  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(byte varOrganizationLanguageID, byte varLoginLanguageID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Finance.Fi_acc_TPageLockingSystem_Search(varOrganizationLanguageID, varLoginLanguageID);
                ViewState["Fi_acc_tPageLockingSystem"] = SQL_MyDataSet_Detail_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < grdPageLockSystem.Items.Count; i++)
                {
                    (ViewState["Fi_acc_tPageLockingSystem"] as DataSet).Tables[0].Rows[i][pconst_grdPageLockSystem_Select] = (grdPageLockSystem.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;

                    (ViewState["Fi_acc_tPageLockingSystem"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[(grdPageLockSystem.PageSize * grdPageLockSystem.CurrentPageIndex) + i][pconst_grdPageLockSystem_FromDate] = (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_FromDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_FromDate].Controls[0] as RadDatePicker).SelectedDate.ToString()));
                    (ViewState["Fi_acc_tPageLockingSystem"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem].Rows[(grdPageLockSystem.PageSize * grdPageLockSystem.CurrentPageIndex) + i][pconst_grdPageLockSystem_ToDate] = (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_ToDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_ToDate].Controls[0] as RadDatePicker).SelectedDate.ToString()));

                }
                ViewState["Fi_acc_tPageLockingSystem"] = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet);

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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["Fi_acc_tPageLockingSystem"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        int varError_Number = 0;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet_Select = new DataSet();
                                DataSet Sql_MyDataSet_Exceptionaluser = new DataSet();
                                Sql_MyDataSet_Select = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];
                                Sql_MyDataSet_Exceptionaluser = (DataSet)ViewState["Exceptionalusermapping"];
                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                                //*** Screen wise changes for parameters

                                varError_Number = objWS_Finance.Update_financialyear(Convert.ToInt32(cmbFinancialYear.SelectedValue == "" ? "0" : cmbFinancialYear.SelectedValue),
                                    chkLockEntireLabguru.Checked, objLogin_Information.LoginUserID);

                                varError_Number = objWS_Finance.Save_Exceptionaluser_Information(Sql_MyDataSet_Exceptionaluser, objLogin_Information.LoginUserID);
                                varError_Number = objWS_Finance.Save_Detail_Information_Select(Sql_MyDataSet_Select, objLogin_Information.LoginUserID);
                                if (varError_Number == 0)
                                {
                                    Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID);
                                    btnSearch_Click(null, null);
                                    ajxmngr.Alert("Information Update Successfully.");
                                }
                                Sql_MyDataSet_Select = null;
                                Sql_MyDataSet_Exceptionaluser = null;
                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                                }
                            }
                            //$$$ If Screen is in insert mode then inseert record
                            else
                            {
                                DataSet Sql_MyDataSet_Select = new DataSet();
                                DataSet Sql_MyDataSet_Exceptionaluser = new DataSet();
                                Sql_MyDataSet_Select = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];
                                Sql_MyDataSet_Exceptionaluser = (DataSet)ViewState["Exceptionalusermapping"];

                                varError_Number = objWS_Finance.Update_financialyear(Convert.ToInt32(cmbFinancialYear.SelectedValue == "" ? "0" : cmbFinancialYear.SelectedValue), chkLockEntireLabguru.Checked, objLogin_Information.LoginUserID);

                                varError_Number = objWS_Finance.Save_Exceptionaluser_Information(Sql_MyDataSet_Exceptionaluser, objLogin_Information.LoginUserID);
                                varError_Number = objWS_Finance.Save_Detail_Information_Select(Sql_MyDataSet_Select, objLogin_Information.LoginUserID);

                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                    Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID);
                                }
                                btnSearch_Click(null, null);
                                ajxmngr.Alert("Information Update Successfully.");
                            }

                        }
                        catch (Exception ex)

                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;

                        }
                    }
                }
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = objWS_Finance.FinancialYear_Search(Convert.ToInt32(cmbFinancialYear.SelectedValue == "" ? "0" : cmbFinancialYear.SelectedValue)
                    , chkLockEntireLabguru.Checked, objLogin_Information.LoginUserID);

                ViewState["PP_MProductBrand_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["PP_MProductBrand_DataAdapter"] = SQL_MyDataAdapter;
                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                ViewState["ScreenInEditMode"] = true;
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();
                lblMessage.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                SQL_MyDataSet_Detail_Information = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void grdPageLockSystem_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPageLockSystem.DataSource = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet);
            }
        }

        protected void grdPageLockSystem_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DepartmentDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdPageLockSystem.Items.Count; i++)
                {
                    grdPageLockSystem.Items[i].Edit = true;
                }
                grdPageLockSystem.Rebind();
                SetSelectColumnForAttributes();
                ViewState["DepartmentDetail_Edit_Row"] = false;
            }
        }
        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["Fi_acc_tPageLockingSystem"] as DataSet;
            for (int i = 0; i < grdPageLockSystem.Items.Count; i++)
            {
                (grdPageLockSystem.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPageLockSystem_Select]);
            }
        }
        protected void grdPageLockSystem_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPageLockSystem, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdPageLockSystem);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPageLockSystem, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);


        }
        protected void grdPageLockSystem_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdPageLockSystem.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdPageLockSystem.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }
        protected void grdPageLockSystem_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (grdPageLockSystem.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["SoftwareSubcomponentID"] = (grdPageLockSystem.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdPageLockSystem_SoftwareSubcomponentID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["SoftwareSubcomponentID"] = grdPageLockSystem.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdPageLockSystem_SoftwareSubcomponentID].Text;
            }
             ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["DepartmentSelected"] = (sender as CheckBox).Checked;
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TPageLockingSystem);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                                    {
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPageLockSystem_User_Row"];
                                        if (varSearchComponent[2].ToString() == pconst_grdPageLockSystem_User_UserCode)
                                        {

                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_User].Controls[0] as TextBox);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserID].Controls[0] as RadNumericTextBox).Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_Remark].Controls[0] as TextBox));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox));
                                            }

                                        }
                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdPageLockSystem_User_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPageLockSystem_User.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPageLockSystem_User, (ViewState["Exceptionalusermapping"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem], pconst_grdPageLockSystem_User_Edit, pconst_grdPageLockSystem_User_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdPageLockSystem_User_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPageLockSystem_User.DataSource = ((DataSet)ViewState["Exceptionalusermapping"]);
            }
        }
        protected void grdPageLockSystem_User_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPageLockSystem_User_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtLoginuser_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdPageLockSystem_User.Columns[pconst_grdPageLockSystem_User_ColIndex_Loginuser].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, ((e.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPageLockSystem_User_UserCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPageLockSystem_User.ID);

            }
        }
        protected void grdPageLockSystem_User_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPageLockSystem_User, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPageLockSystem_User, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                (item[pconst_grdPageLockSystem_User_User].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPageLockSystem_User_User].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPageLockSystem_User, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox), (item[pconst_grdPageLockSystem_User_Remark].Controls[0] as TextBox));
            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            }
        }


        protected void grdPageLockSystem_User_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                ViewState["Exceptionalusermapping"] = null;
                ViewState["Exceptionalusermapping"] = (ViewState["Exceptionalusermapping_Original"] as DataSet).Copy();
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
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_FI_ACC_MTCDAccountDefination"] = true;
                        grdPageLockSystem_User.Rebind();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdPageLockSystem_User.EditItems.Count != 0) || (grdPageLockSystem_User.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdPageLockSystem_User.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Exceptionalusermapping"];
                ViewState["Exceptionalusermapping"] = SQL_MyDataSet_Detail_Information;
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Exceptionalusermapping"];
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
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdPageLockSystem_User_Delete] = false;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["Exceptionalusermapping"] = SQL_MyDataSet_Detail_Information;
                            grdPageLockSystem_User.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdPageLockSystem_User_Edit] = true;
                            ViewState["Exceptionalusermapping"] = SQL_MyDataSet_Detail_Information;
                        }

                        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPageLockSystem_User.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Exceptionalusermapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPageLockSystem_User_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPageLockSystem_User_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPageLockSystem_User_Delete].ToString()));
                    ViewState["Exceptionalusermapping"] = SQL_MyDataSet_Detail_Information;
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
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdPageLockSystem_User_UserID)
                {
                    ajxmngr.Alert("Please Provide User Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPageLockSystem_User, varItemIndex, pconst_grdPageLockSystem_User_UserCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPageLockSystem_User_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtLoginuser_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtLoginuser_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPageLockSystem_User_User].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPageLockSystem_User_Row"];
                }
            }
        }

        protected void txtLoginuser_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, (sender as TextBox).Text.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPageLockSystem_User_UserCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdPageLockSystem_User_UserID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPageLockSystem_User_User].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdPageLockSystem_User_UserID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPageLockSystem_User_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPageLockSystem_User_UserCode].Controls[0] as TextBox));
                }
            }
        }

        protected void chkLockEntireLabguru_CheckedChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (chkLockEntireLabguru.Checked)
            {
                cmbFinancialYear.Enabled = true;
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginCompanyID, false);
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, false);
                }

                cmbFinancialYear.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
            }
            else
            {
                cmbFinancialYear.Enabled = false;
                cmbFinancialYear.SelectedValue = "0";
                cmbFinancialYear.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
            }
            
        }
    }
}
