using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MSupplier_BranchInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MSupplier_Branch_Info = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Attribute1 = "Attribute1";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_OtherLanguage = "Language";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_ClassAttributeID = "ClassAttributeID";

        const int pconst_grd_ColIndex_Code = 0;
        const int pconst_grd_ColIndex_Attribute = 1;
        const int pconst_grd_ColIndex_Attribute1 = 2;
        const int pconst_grd_ColIndex_Description = 3;
        const int pconst_grd_ColIndex_OtherLanguage = 4;
        const int pconst_grd_ColIndex_Description1 = 5;
        const int pconst_grd_ColIndex_AttributeID = 6;
        const int pconst_grd_ColIndex_ValidRange = 7;
        const int pconst_grd_ColIndex_AttributeFormatTypeID = 8;
        const int pconst_grd_ColIndex_InfoTypeID = 9;
        const int pconst_grd_ColIndex_Compulsory = 10;
        const int pconst_grd_ColIndex_AttributeValidRangeID = 11;
        const int pconst_grd_ColIndex_ClassManagementID = 12;
        const int pconst_grd_ColIndex_ClassAttributeID = 13;
        //*** Address Contact Grid

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                ////*** Screen wise changes
                rqfvSupplierCode.ErrorMessage = ((DataSet)ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvBranchCode.ErrorMessage = ((DataSet)ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvBranchDescription.ErrorMessage = ((DataSet)ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PP_MSupplier_Branch_Info_DataSet"] == null ? null : (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PP_MSupplier_Branch_Info_DataSet"] == null ? null : (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["BranchID"] = 0;
                hdfBranchID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtContactperson.Text = "";
                txtBranchDescription.Text.Trim();
                txtParticular.Text = "";
                txtCode.Text = "";
                txtBranchDescription.Text = "";
                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                
                //*** Screen wise changes
                Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info] = null;
                Session["PP_MSupplier_Branch_Info_DataAdapter"] = null;
                Session["PP_MSupplier_Branch_Info_DataSet"] = null;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Fill_Combo();
               
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
               
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString()); throw ex;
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
                Sql_MyDataSet = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierID"] = hdfSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Description"] = txtBranchDescription.Text.Trim();                
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactperson.Text.Trim();                
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticular.Text.Trim();
                
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["BranchID"] = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierBranchID"];
                hdfBranchID.Value = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                hdfSupplierID.Value = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();                
                txtCode.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtBranchDescription.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Description"].ToString();                
                txtContactperson.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();                
                txtParticular.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

                Fill_Combo();

                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] = null;


                lblCreatedBy.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();                
                             
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count.ToString();

                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, txtCode, txtCode.ID, imgbtnBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, hlnkHelp);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);


                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtBranchDescription);


                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCode.Text != "" && txtBranchDescription.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        }
                                    }
                                    break;
                                

                            }
                            if (hdfAddressClassID.Value != "")
                            {
                                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
                            }

                            if (hdfContactClassID.Value != "")
                            {
                                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, hdfSupplierID.Value, 0, "", txtCode.Text, true);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtBranchDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
             if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["SupplierID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);
                    hdfSupplierID.Value = ViewState["SupplierID"].ToString();
                    txtSupplierCode.Text = Request.QueryString["Code"].ToString();
                    txtSupplier.Text = Request.QueryString["Description"].ToString();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MSupplier_Branch_Info_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["BranchID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //*** Address Contact Grid
                   
                    Set_Grid_Value_From_DataSet_For_ClassInformation();

                    if (
                        objLogin_Information.MultiLanguageSupported == false
                        ||
                        (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        )
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                       
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                       

                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                       

                            grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                       
                        }
                    }

                    Fill_Combo();

                    btnSearch_Click(sender, e);

                    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    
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

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
            }
        }

        #endregion

        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }
        protected void imgbtnBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    string varBranchCode ="";
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_Msupplier_Branch_Info_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info,
                            objLogin_Information.LoginLanguageID,
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), 
                            txtCode.Text.Trim(),
                            txtBranchDescription.Text.Trim(),
                            txtContactperson.Text.Trim(), txtParticular.Text.Trim(), objLogin_Information.LoginUserID, (DataSet)Session["PP_MSupplierBranchInformation_Infotype_DataSet"]);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfSupplierID.Value), 0, false, true, false, true);
                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfSupplierID.Value), 0, false, true, false, true);
              
                                    ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                                    ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                                    hdfAddressClassID.Value = cmbAddress.SelectedValue;
                                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                    ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                                    ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                                    hdfContactClassID.Value = cmbAddress.SelectedValue;
                                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;


                                    Set_Control_Value_From_DataSet();
                                    //Set_Grid_Value_From_DataSet_For_ClassInformation();                                          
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
                            }
                        }

                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_Msupplier_Branch_Info_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info,
                            objLogin_Information.LoginLanguageID,
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            txtCode.Text.Trim(),
                            txtBranchDescription.Text.Trim(),
                            txtContactperson.Text.Trim(), 
                            txtParticular.Text.Trim(),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginUserID, out varBranchCode, (DataSet)Session["PP_MSupplierBranchInformation_Infotype_DataSet"]);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varBranchCode;
                            }
                            //$$$ If insert into database is not sucessfull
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
                            }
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
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet);
                    int varTotalCount = (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count;
                    int varDeletedSupplierID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows[(int)ViewState["DataSet_RowCounter"]]["SupplierID"]);
                    byte varBranchID = Convert.ToByte(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_Msupplier_Branch_Info_Delete(varDeletedSupplierID, varBranchID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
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
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }
               
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MSupplier_Branch_Info_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        txtSupplierCode.ReadOnly = true;
                        imgbtnSupplierCode.Enabled = false; 

                        lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }

            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_Msupplier_Branch_Info_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                         objLogin_Information.OrganizationLanguageID,
                         objLogin_Information.LoginLanguageID, 0, 0,
                         txtCode.Text.Trim(), txtBranchDescription.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                     ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_Msupplier_Branch_Info_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToByte(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                    txtCode.Text.Trim(), txtBranchDescription.Text.Trim(), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MSupplier_Branch_Info_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSupplier_Branch_Info_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    ViewState["CheckForUpdate_Address"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    txtSupplierCode.ReadOnly = true;
                    imgbtnSupplierCode.Enabled = false; 

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_MSupplier_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_Branch_Info].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();

            ViewState["CustomerID"] = My_DataRow["ID"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplier);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        //*** Address Contact 
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdAddressInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.Rebind();
            }
            else
            {
                txtAddressClassDescription.Text = "";

                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = 0;
                grdAddressInformation.Rebind();
            }
        }

        protected void imgbtnAddressClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
            }
        }

        protected void grdAddressInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Address_GridRow"]) == true)
            {
                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    grdAddressInformation.Items[i].Edit = true;
                }
                grdAddressInformation.Rebind();
                ViewState["Edit_Address_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Address_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["PP_MSupplierBranchInformation_Infotype_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdContactInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.Rebind();
            }
            else
            {
                txtContactClassDescription.Text = "";

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = 0;
                grdContactInformation.Rebind();
            }
        }

        protected void imgbtnContactClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]), false);
                grdContactInformation.Rebind();
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);
            }
        }

        protected void grdContactInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Contact_GridRow"]) == true)
            {
                for (int i = 0; i < grdContactInformation.Items.Count; i++)
                {
                    grdContactInformation.Items[i].Edit = true;
                }
                grdContactInformation.Rebind();
                ViewState["Edit_Contact_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["PP_MSupplierBranchInformation_Infotype_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));//txtContactClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactClassCode.Text));
            }
        }

        #endregion

        #region Tax_Grid_Related_Code

        protected void cmbTax_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                ViewState["Tax_SelectedIndex_IsDeactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdTaxInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                grdTaxInformation.Rebind();
            }
            else
            {
                txtTaxClassDescription.Text = "";

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = 0;
                grdTaxInformation.Rebind();
            }
        }

        protected void imgbtnTaxClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]), false);
                grdTaxInformation.Rebind();
                (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnTaxClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Tax);
            }
        }

        protected void grdTaxInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Tax_GridRow"]) == true)
            {
                for (int i = 0; i < grdTaxInformation.Items.Count; i++)
                {
                    grdTaxInformation.Items[i].Edit = true;
                }
                grdTaxInformation.Rebind();
                ViewState["Edit_Tax_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Tax_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["PP_MSupplierBranchInformation_Infotype_DataSet"], grdTaxInformation, Convert.ToInt32(cmbTax.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTax.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Tax_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdTaxInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdTaxInformation, cmbTax, imgbtnTaxClassCancel, imgbtnTaxClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Tax) + ")");
            }
        }

        protected void grdTaxInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTaxInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]));//txtTaxClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTaxClassCode.Text));
            }
        }

        #endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype)
        {
            try
            {
                if (enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All)
                {
                    if ((Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]) != 0) && (hdfAddressClassID.Value != ""))
                    {
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"])))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                hdfAddressClassID.Value = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = ViewState["Address_Class_Description"].ToString();
                                hdfAddressClass_IsDeactivate.Value = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                                hdfInfosubtypeID.Value = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfInfosubtypeID") as HiddenField).Value;

                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 0;
                                rdmulpageDetailInformation.SelectedIndex = 0;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                        }
                        else
                        {
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = hdfAddressClassID.Value;
                        ViewState["Address_Class_Description"] = txtAddressClassDescription.Text;
                        ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        Session["PP_MSupplierBranchInformation_Infotype_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));
                        grdAddressInformation.Rebind();
                    }
                    else if ((Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]) == 0) && (hdfAddressClassID.Value != ""))
                    {
                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = hdfAddressClassID.Value;
                        ViewState["Address_Class_Description"] = txtAddressClassDescription.Text;
                        ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        grdAddressInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));
                        grdAddressInformation.Rebind();
                    }
                }

                if (enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All)
                {
                    if ((Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]) != 0) && (hdfContactClassID.Value != ""))
                    {
                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"])))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                hdfContactClassID.Value = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = ViewState["Contact_Class_Description"].ToString();
                                hdfContactClass_IsDeactivate.Value = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = hdfContactClassID.Value;
                        ViewState["Contact_Class_Description"] = txtContactClassDescription.Text;
                        ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        Session["PP_MSupplierBranchInformation_Infotype_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));
                        grdContactInformation.Rebind();
                    }
                    else if ((Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]) == 0) && (hdfContactClassID.Value != ""))
                    {
                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        ViewState["Contact_Class_ID"] = hdfContactClassID.Value;
                        ViewState["Contact_Class_Description"] = txtContactClassDescription.Text;

                        grdContactInformation.Rebind();
                    }
                }

                if (enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Tax || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All)
                {
                    if (Convert.ToBoolean((cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Tax_Information = new DataSet();
                        SQL_MyDataSet_Tax_Information = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet);

                        ViewState["Edit_Tax_GridRow"] = true;
                        ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Tax_Information, grdTaxInformation, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbTax.SelectedValue = ViewState["Tax_Class_ID"].ToString();
                                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                        ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                        ViewState["Tax_SelectedIndex_IsDeactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        Session["PP_MSupplierBranchInformation_Infotype_DataSet"] = SQL_MyDataSet_Tax_Information;
                        grdTaxInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        grdTaxInformation.Rebind();
                    }
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Search_Detail_Information_For_InfoType //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_InfoType()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["BranchID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info));
                Session["PP_MSupplierBranchInformation_Infotype_DataSet"] = SQL_MyDataSet_Info_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_For_ClassInformation//Grid New Code

        private void Set_Grid_Value_From_DataSet_For_ClassInformation()
        {
            try
            {
                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                if (cmbAddress.SelectedIndex != -1)
                {
                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtAddressClassDescription.Text = "";
                }

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                if (cmbContact.SelectedIndex != -1)
                {
                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtContactClassDescription.Text = "";
                }

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                if (cmbTax.SelectedIndex != -1)
                {
                    txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtTaxClassDescription.Text = "";
                }


                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                if (Search_Detail_Information_For_InfoType() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString () == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.CurrentPageIndex = 0;
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString() ));
                    grdContactInformation.CurrentPageIndex = 0;
                    grdContactInformation.DataBind();

                    grdTaxInformation.DataSource = (Session["PP_MSupplierBranchInformation_Infotype_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                    grdTaxInformation.CurrentPageIndex = 0;
                    grdTaxInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion
        //*** Address Contact Tax Document Grid
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    
    }
}
