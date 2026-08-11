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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MPurchaseTypeDetail : System.Web.UI.Page
    {
        //*** Replace PP_MPurchaseTypeDetail With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MPurchaseTypeDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_label_Code_PurchaseType = "Purchase type";
        const string pconst_label_Code_VoucherSetting = "Voucher type";
        const string pconst_grdSetNumberingSystem_Edit = "Edit";
        const string pconst_grdSetNumberingSystem_Delete = "Delete";
        const string pconst_grdSetNumberingSystem_ModuleNumberingSystemID = "ModuleNumberingSystemID";
        const string pconst_grdSetNumberingSystem_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdSetNumberingSystem_ModuleID = "ModuleID";
        const string pconst_grdSetNumberingSystem_CompanyID = "CompanyID#";
        const string pconst_grdSetNumberingSystem_CompanyCode = "CompanyCode@";
        const string pconst_grdSetNumberingSystem_Company = "Company$";
        const string pconst_grdSetNumberingSystem_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdSetNumberingSystem_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdSetNumberingSystem_OrganizationUnit = "OrganizationUnit$";
        const string pconst_grdSetNumberingSystem_NumberingSystemDetailID = "NumberingSystemDetailID#";
        const string pconst_grdSetNumberingSystem_NumberingSystemDetailCode = "NumberingSystemDetailCode";
        const string pconst_grdSetNumberingSystem_NumberingSystemDetail = "NumberingSystemDetail";
        const string pconst_grdSetNumberingSystem_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdSetNumberingSystem_EffectiveTo = "EffectiveTo";
        const string pconst_grdSetNumberingSystem_Remark = "Remark";
        const string pconst_grdSetNumberingSystem_Remark1 = "Remark1";
        const string pconst_grdSetNumberingSystem_Createdby = "Createdby";
        const string pconst_grdSetNumberingSystem_CreationDate = "CreationDate";
        const string pconst_grdSetNumberingSystem_ModifyBy = "ModifyBy";
        const string pconst_grdSetNumberingSystem_ModificationDate = "ModificationDate";

        const int pconst_grdSetNumberingSystem_ColIndex_Edit = 0;
        const int pconst_grdSetNumberingSystem_ColIndex_Delete = 1;
        const int pconst_grdSetNumberingSystem_ColIndex_ModuleNumberingSystemID = 2;
        const int pconst_grdSetNumberingSystem_ColIndex_ModuleSoftwareSubComponentID = 3;
        const int pconst_grdSetNumberingSystem_ColIndex_ModuleID = 4;
        const int pconst_grdSetNumberingSystem_ColIndex_CompanyID = 5;
        const int pconst_grdSetNumberingSystem_ColIndex_CompanyCode = 6;
        const int pconst_grdSetNumberingSystem_ColIndex_Company = 7;
        const int pconst_grdSetNumberingSystem_ColIndex_OrganizationUnitID = 8;
        const int pconst_grdSetNumberingSystem_ColIndex_OrganizationUnitCode = 9;
        const int pconst_grdSetNumberingSystem_ColIndex_OrganizationUnit = 10;
        const int pconst_grdSetNumberingSystem_ColIndex_NumberingSystemDetailID = 11;
        const int pconst_grdSetNumberingSystem_ColIndex_NumberingSystemDetailCode = 12;
        const int pconst_grdSetNumberingSystem_ColIndex_NumberingSystemDetail = 13;
        const int pconst_grdSetNumberingSystem_ColIndex_EffectiveFrom = 14;
        const int pconst_grdSetNumberingSystem_ColIndex_EffectiveTo = 15;
        const int pconst_grdSetNumberingSystem_ColIndex_Remark = 16;
        const int pconst_grdSetNumberingSystem_ColIndex_Remark1 = 17;
        const int pconst_grdSetNumberingSystem_ColIndex_Createdby = 18;
        const int pconst_grdSetNumberingSystem_ColIndex_CreationDate = 19;
        const int pconst_grdSetNumberingSystem_ColIndex_ModifyBy = 20;
        const int pconst_grdSetNumberingSystem_ColIndex_ModificationDate = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();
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
                ViewState["PurchaseTypeDetailID"] = 0;
                ViewState["ModuleID"] = 0;
                ViewState["ModuleSoftwareSubComponentID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";

                txtCode.Focus();
                //*** Screen wise changes

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Set_Edit_Delete_Column"] = true;

                //Session["PP_MPurchaseTypeDetail_DataAdapter"] = null;
                //Session["PP_MPurchaseTypeDetail_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), true);
                BL_Common.Grid_Common_Function.Clear_Grid(grdSetNumberingSystem);

            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varModuleSoftwareSubComponentID, int varModuleID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_MPurchaseTypeDetail_DataSet_Original"] = (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TSetNumberingSystem_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varModuleSoftwareSubComponentID, varModuleID);
                    Session["PP_MPurchaseTypeDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MPurchaseTypeDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(short varModuleSoftwareSubComponentID, int varModuleID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varModuleSoftwareSubComponentID, varModuleID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSetNumberingSystem.DataSource = (DataSet)Session["PP_MPurchaseTypeDetail_DataSet"];
                    grdSetNumberingSystem.VirtualItemCount = (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Tables[0].Rows.Count;

                    grdSetNumberingSystem.CurrentPageIndex = 0;
                    grdSetNumberingSystem.DataBind();


                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MPurchaseTypeDetail_DataSet"];

            try
            {
                if ((grdSetNumberingSystem.EditItems.Count != 0) || (grdSetNumberingSystem.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdSetNumberingSystem.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Tables[0], pconst_grdSetNumberingSystem_CompanyID, pconst_grdSetNumberingSystem_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdSetNumberingSystem.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdSetNumberingSystem,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Tables[0], pconst_grdSetNumberingSystem_ColIndex_ModuleNumberingSystemID, pconst_grdSetNumberingSystem_ColIndex_Delete, false, pconst_grdSetNumberingSystem_ColIndex_CompanyID, pconst_grdSetNumberingSystem_ColIndex_OrganizationUnitID, pconst_grdSetNumberingSystem_ColIndex_EffectiveFrom, pconst_grdSetNumberingSystem_ColIndex_EffectiveTo) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdSetNumberingSystem.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdSetNumberingSystem, (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail], pconst_grdSetNumberingSystem_ColIndex_EffectiveFrom, pconst_grdSetNumberingSystem_EffectiveFrom, pconst_grdSetNumberingSystem_ColIndex_EffectiveTo, pconst_grdSetNumberingSystem_EffectiveTo, pconst_grdSetNumberingSystem_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSetNumberingSystem_ColIndex_CompanyID, pconst_grdSetNumberingSystem_ColIndex_OrganizationUnitID, pconst_grdSetNumberingSystem_ColIndex_NumberingSystemDetailID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"] != System.DBNull.Value)
                    {
                        if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) < Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]))
                        {
                            ajxmngr.Alert((Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSetNumberingSystem, pconst_grdSetNumberingSystem_ColIndex_EffectiveTo, pconst_grdSetNumberingSystem_EffectiveTo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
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

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseTypeDetail);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfModuleID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }

                                        if (hdfModuleID.Value != "")
                                        {
                                            Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]),
                                                Convert.ToInt32(hdfModuleID.Value), false);
                                            ViewState["ModuleID"] = hdfModuleID.Value;
                                        }
                                        else
                                        {
                                            ViewState["ModuleID"] = "";
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdSetNumberingSystem.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSetNumberingSystem_CompanyCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdAttributeInformation_Row"] = null;
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdSetNumberingSystem.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSetNumberingSystem_OrganizationUnitCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnitCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnit].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdAttributeInformation_Row"] = null;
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


        //protected void Set_Component_Search_Attribute()
        //{
        //    imgbtnSearchCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType) + ",'" + txtCode.ID.ToString() + "')");
        //    txtCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType) + ",'" + txtCode.ID.ToString() + "')");
        //}
        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] = null;
                Session["PP_MPurchaseTypeDetail_DataAdapter"] = null;
                Session["PP_MPurchaseTypeDetail_DataSet"] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
            }
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVoucherType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Voucher_Type, false, true);
        }

        #endregion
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseTypeDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseTypeDetail, hlnkHelp);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["PurchaseTypeDetailID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["ModuleSoftwareSubComponentID"];
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    hdfModuleID.Value = Request.QueryString["ModuleID"];


                    Set_Validator_Error_Message();
                    Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                    Set_Operation_Button();
                    txtCode.Focus();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType))
                    {
                        lblCode.Text = pconst_label_Code_PurchaseType;
                        txtCode.Text = Convert.ToString(Request.QueryString["Code"]);
                        txtDescription.Text = Convert.ToString(Request.QueryString["Description"]);
                        rqfvVoucherType.Enabled = false;
                        rqfvCode.Enabled = true;
                        pnlPurchaseType.Visible = true;
                        pnlVoucherSetting.Visible = false;

                    }
                    else
                    {
                        lblVoucherType.Text = pconst_label_Code_VoucherSetting;
                        cmbVoucherType.SelectedValue = hdfModuleID.Value;
                        rqfvCode.Enabled = false;
                        rqfvVoucherType.Enabled = true;
                        pnlPurchaseType.Visible = false;
                        pnlVoucherSetting.Visible = true;
                        Fill_Combo();

                    }

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdSetNumberingSystem.Columns[pconst_grdSetNumberingSystem_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdSetNumberingSystem.Columns[pconst_grdSetNumberingSystem_ColIndex_Remark1].Visible = false;
                    }


                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful && Page.IsValid == true)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    varError_Number = objWS_ProductionPlanning.PP_TSetNumberingSystem_Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseTypeDetail,
                        Convert.ToInt32(ViewState["ModuleID"]),
                        Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                        objLogin_Information.LoginUserID,
                        (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet));
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }
        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

                hdfModuleID.Value = My_DataRow["ID"].ToString();
                ViewState["ModuleID"] = My_DataRow["ID"].ToString();
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value), false);
            }
            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

                hdfModuleID.Value = My_DataRow["ID"].ToString();
                ViewState["ModuleID"] = My_DataRow["ID"].ToString();
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value), false);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void dsNumberingSystem_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType))
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, true);
            }
            else
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, true);
            }
        }

        //protected void Set_Combo()
        //{
        //    byte varOUID;
        //    byte varCompanyID;
        //    for (int i = 0; i < grdSetNumberingSystem.Items.Count; i++)
        //    {
        //        if (grdSetNumberingSystem.Items[i].IsInEditMode)
        //        {
        //            varOUID = Convert.ToByte((grdSetNumberingSystem.Items[i][pconst_grdSetNumberingSystem_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text);
        //            varCompanyID = Convert.ToByte((grdSetNumberingSystem.Items[i][pconst_grdSetNumberingSystem_CompanyID].Controls[0] as RadNumericTextBox).Text);

        //            if (Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType))
        //            {
        //                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, true);
        //            }
        //            else
        //            {
        //                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, true);
        //            }
        //        }
        //        else
        //        {
        //            varOUID = Convert.ToByte((grdSetNumberingSystem.Items[i][pconst_grdSetNumberingSystem_OrganizationUnitID].Text));
        //            varCompanyID = Convert.ToByte((grdSetNumberingSystem.Items[i][pconst_grdSetNumberingSystem_CompanyID].Text));

        //            if (Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType))
        //            {
        //                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, true);
        //            }
        //            else
        //            {
        //                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, true);
        //            }
        //        }

        //    }


        //}
        // GRID RELATED CODING -----------------------------------

        protected void grdSetNumberingSystem_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSetNumberingSystem.DataSource = (DataSet)Session["PP_MPurchaseTypeDetail_DataSet"];
            }
        }

        protected void grdSetNumberingSystem_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSetNumberingSystem, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSetNumberingSystem, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdSetNumberingSystem);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSetNumberingSystem, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as RadNumericTextBox), (item[pconst_grdSetNumberingSystem_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSetNumberingSystem, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as RadNumericTextBox), (item[pconst_grdSetNumberingSystem_Remark1].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            //    hdfItemCommandLabelName.Value = pconst_grdSetNumberingSystem_CompanyCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void grdSetNumberingSystem_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdSetNumberingSystem.EditItems.Count != 0) || (grdSetNumberingSystem.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdSetNumberingSystem.Rebind();
        }

        protected void grdSetNumberingSystem_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSetNumberingSystem.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSetNumberingSystem, (Session["PP_MPurchaseTypeDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail], pconst_grdSetNumberingSystem_Edit, pconst_grdSetNumberingSystem_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }

        }

        protected void grdSetNumberingSystem_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAttributeInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdSetNumberingSystem.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSetNumberingSystem_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSetNumberingSystem.ID);


                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdSetNumberingSystem.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSetNumberingSystem_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSetNumberingSystem.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdSetNumberingSystem.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSetNumberingSystem_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSetNumberingSystem.ID);


                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdSetNumberingSystem.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSetNumberingSystem_OrganizationUnit.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSetNumberingSystem.ID);

                }
            }
        }


        protected void grdSetNumberingSystem_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["PP_MPurchaseTypeDetail_DataSet"] = null;
                Session["PP_MPurchaseTypeDetail_DataSet"] = (Session["PP_MPurchaseTypeDetail_DataSet_Original"] as DataSet).Copy();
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
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdSetNumberingSystem.EditItems.Count != 0) || (grdSetNumberingSystem.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdSetNumberingSystem_CompanyID)
                {
                    ajxmngr.Alert((Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdSetNumberingSystem_NumberingSystemDetailID)
                {
                    ajxmngr.Alert((Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdSetNumberingSystem_EffectiveFrom)
                {
                    ajxmngr.Alert((Session["PP_MPurchaseTypeDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MPurchaseTypeDetail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdSetNumberingSystem_Delete] = false;
                                DataSet_Row[pconst_grdSetNumberingSystem_ColIndex_ModuleNumberingSystemID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].Rows.Add(DataSet_Row);

                                Session["PP_MPurchaseTypeDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdSetNumberingSystem.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdSetNumberingSystem_Edit] = true;
                                Session["PP_MPurchaseTypeDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSetNumberingSystem.Items.Count + " );", true);
                    }
                }

                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MPurchaseTypeDetail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].Rows[(grdSetNumberingSystem.CurrentPageIndex * grdSetNumberingSystem.PageSize) + e.Item.ItemIndex][pconst_grdSetNumberingSystem_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].Rows[(grdSetNumberingSystem.CurrentPageIndex * grdSetNumberingSystem.PageSize) + e.Item.ItemIndex][pconst_grdSetNumberingSystem_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MPurchaseTypeDetail].Rows[(grdSetNumberingSystem.CurrentPageIndex * grdSetNumberingSystem.PageSize) + e.Item.ItemIndex][pconst_grdSetNumberingSystem_Delete].ToString()));
                    Session["PP_MPurchaseTypeDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet(); //SqlDataAdapter My_SqlDataAdapter;


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSetNumberingSystem_CompanyCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdSetNumberingSystem_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet(); //SqlDataAdapter My_SqlDataAdapter;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSetNumberingSystem_OrganizationUnitCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdSetNumberingSystem_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSetNumberingSystem_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSetNumberingSystem_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_Company].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSetNumberingSystem_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }
            }
        }

    }
}
