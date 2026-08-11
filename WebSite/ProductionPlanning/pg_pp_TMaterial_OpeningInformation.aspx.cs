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
    public partial class pg_pp_TMaterial_OpeningInformation : System.Web.UI.Page
    {
        //*** Replace Common_Material_Info With the your table name
        //*** Replace WS_General With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_pp_TMaterial_OpeningInformation = 0;
        const byte pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial = 0;
        const byte pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedCustomerMaterial = 1;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdRecievedMaterialInfo_Edit = "Edit";
        const string pconst_grdRecievedMaterialInfo_Delete = "Delete";
        const string pconst_grdRecievedMaterialInfo_MaterialOpeingInformationID = "MaterialOpeingInformationID";
        const string pconst_grdRecievedMaterialInfo_ReferenceID = "ReferenceID";
        const string pconst_grdRecievedMaterialInfo_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdRecievedMaterialInfo_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdRecievedMaterialInfo_OrganizationUnit = "OrganizationUnit$";
        const string pconst_grdRecievedMaterialInfo_MaterialTypeID = "MaterialTypeID";
        const string pconst_grdRecievedMaterialInfo_MaterialID = "MaterialID#";
        const string pconst_grdRecievedMaterialInfo_MaterialCode = "MaterialCode@";
        const string pconst_grdRecievedMaterialInfo_Material = "Material$";
        const string pconst_grdRecievedMaterialInfo_CustomerID = "CustomerID#";
        const string pconst_grdRecievedMaterialInfo_CustomerCode = "CustomerCode@";
        const string pconst_grdRecievedMaterialInfo_Customer = "Customer$";
        const string pconst_grdRecievedMaterialInfo_OpeningQuantity = "OpeningQuantity#";
        const string pconst_grdRecievedMaterialInfo_Createdby = "Createdby";
        const string pconst_grdRecievedMaterialInfo_CreationDate = "CreationDate";
        const string pconst_grdRecievedMaterialInfo_ModifyBy = "ModifyBy";
        const string pconst_grdRecievedMaterialInfo_ModificationDate = "ModificationDate";

        const int pconst_grdRecievedMaterialInfo_ColIndex_Edit = 0;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Delete = 1;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialOpeingInformationID = 2;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ReferenceID = 3;
        const int pconst_grdRecievedMaterialInfo_ColIndex_OrganizationUnitID = 4;
        const int pconst_grdRecievedMaterialInfo_ColIndex_OrganizationUnitCode = 5;
        const int pconst_grdRecievedMaterialInfo_ColIndex_OrganizationUnit = 6;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialTypeID = 7;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialID = 8;
        const int pconst_grdRecievedMaterialInfo_ColIndex_MaterialCode = 9;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Material = 10;
        const int pconst_grdRecievedMaterialInfo_ColIndex_CustomerID = 11;
        const int pconst_grdRecievedMaterialInfo_ColIndex_CustomerCode = 12;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Customer = 13;
        const int pconst_grdRecievedMaterialInfo_ColIndex_OpeningQuantity = 14;
        const int pconst_grdRecievedMaterialInfo_ColIndex_Createdby = 15;
        const int pconst_grdRecievedMaterialInfo_ColIndex_CreationDate = 16;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModifyBy = 17;
        const int pconst_grdRecievedMaterialInfo_ColIndex_ModificationDate = 18;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString()); ;
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varMaterialOpeingInformationID, int varOrganizationUnitID, int varCustomerID, int varMaterialID, bool varFromPageLoad)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdRecievedMaterialInfo);
                    Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TMaterial_OpeningInformation_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMaterialOpeningInformation, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(hdfMaterialID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMaterialID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), true);
                    Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TMaterial_OpeningInformation_Detail_DataSet_Origional"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varMaterialOpeingInformationID, int varOrganizationUnitID, int varCustomerID, int varMaterialID, bool varFromPageLoad)
        {

            try
            {
                if (Search_Detail_Information(varMaterialOpeingInformationID, varOrganizationUnitID, varCustomerID, varMaterialID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdRecievedMaterialInfo);
                    grdRecievedMaterialInfo.DataSource = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    grdRecievedMaterialInfo.VirtualItemCount = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length;
                    grdRecievedMaterialInfo.CurrentPageIndex = 0;
                    grdRecievedMaterialInfo.DataBind();
                    rdTabMaterialOpeningInformation.SelectedIndex = 0;
                    rdMulPageMaterialOpeningInformation.SelectedIndex = 0;
                    Set_Operation_Button();
                }

            }

            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(Session["PP_TMaterial_OpeningInformation_Detail_DataSet"]);

            try
            {
                if ((grdRecievedMaterialInfo.EditItems.Count != 0) || (grdRecievedMaterialInfo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdRecievedMaterialInfo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdRecievedMaterialInfo_MaterialID, pconst_grdRecievedMaterialInfo_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdRecievedMaterialInfo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdRecievedMaterialInfo,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0], pconst_grdRecievedMaterialInfo_ColIndex_OrganizationUnitID, pconst_grdRecievedMaterialInfo_ColIndex_Delete, false, pconst_grdRecievedMaterialInfo_ColIndex_MaterialTypeID, pconst_grdRecievedMaterialInfo_ColIndex_MaterialID, pconst_grdRecievedMaterialInfo_ColIndex_CustomerID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdRecievedMaterialInfo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes
                ViewState["MaterialInformationID"] = 0;
                ViewState["ReferenceID"] = 0;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    //txtOrganizationUnitCode.ReadOnly = false;
                    txtOrganizationUnitCode.ReadOnly = false;

                }
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfMaterialID.Value = "";
                txtMaterialCode.Text = "";
                txtMaterial.Text = "";
                //*** Screen wise changes

                //lblCreatedby.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialOpeingInformationID"]), 0, 0, 0, true);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {

                    Set_Default_Value_In_Controls();

                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_TMaterial_OpeningInformation_Info_Detail_DataSet"] = null;


            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, txtMaterialCode, txtMaterialCode.ID, imgbtnMaterial.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMaterialOpeningInformation, hlnkHelp);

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMaterialOpeningInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["MaterialOpeingInformationID"] = 0;
                    ViewState["RefernceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialOpeingInformationID"]), 0, 0, 0, true);
                    Set_Operation_Button();
                    rdTabMaterialOpeningInformation.SelectedIndex = 0;
                    rdMulPageMaterialOpeningInformation.SelectedIndex = 0;
                    //Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdRecievedMaterialInfo, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //$$$ If Screen is in edit mode then update record
                    //if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["PP_TMaterial_OpeningInformation_Detail_DataSet"];



                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_TMaterial_OpeningInformation_Save(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMaterialOpeningInformation, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet);
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialInformationID"]), Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfMaterialID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMaterialID.Value), false);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        //else
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        //}
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());

                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                            }

                        }
                        //$$$ If update into database is not sucessful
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["MaterialInformationID"]), Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfMaterialID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMaterialID.Value), false);
                Set_Operation_Button();
                if (grdRecievedMaterialInfo.VirtualItemCount == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(true);
                Set_Operation_Button();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }

        protected void txtOrganizationUnitCode1_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            txtCustomerCode.Text = "";
            txtCustomer.Text = "";
            hdfCustomerID.Value = "";
        }

        protected void txtCustomerCode1_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text, false, false);
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtMaterialCode1_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, txtMaterialCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtMaterialCode.ID, out My_DataRow);
            hdfMaterialID.Value = My_DataRow["ID"].ToString();
            txtMaterialCode.Text = My_DataRow["Code"].ToString();
            txtMaterial.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                //cmbNumberingType.SelectedValue = My_DataRow["ID"].ToString();
                //txtNumberingTypeDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
            }

        }

        // GRID RELATED CODING -----------------------------------

        protected void grdRecievedMaterialInfo_PreRender(object source, EventArgs e)
        {

            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TMaterial_OpeningInformation_Detail_DataSet"];
                DataRow[] dr = null;
                DataRow[] drRecievedMaterial = null;
                if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
                {
                    dr = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                }
                else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
                {
                    dr = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                }
                if (dr != null)
                {
                    if (dr.Length > 0)
                    {
                        DataTable dtRecievedMaterial = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].Copy();
                        dtRecievedMaterial.TableName = "RecievedMaterial";
                        dtRecievedMaterial.Rows.Clear();
                        if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
                        {
                            drRecievedMaterial = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                        }
                        else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
                        {
                            drRecievedMaterial = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                        }

                        for (int i = 0; i < dr.Length; i++)
                        {
                            drRecievedMaterial[i] = dtRecievedMaterial.NewRow();
                            for (int j = 0; j < dr[i].ItemArray.Length; j++)
                            {
                                drRecievedMaterial[i][j] = dr[i].ItemArray[j];
                            }
                            dtRecievedMaterial.Rows.Add(drRecievedMaterial[i]);
                        }
                        for (int i = 0; i < grdRecievedMaterialInfo.Items.Count; i++)
                        {
                            BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdRecievedMaterialInfo, dtRecievedMaterial, pconst_grdRecievedMaterialInfo_Edit, pconst_grdRecievedMaterialInfo_Delete, i);
                        }
                        ViewState["Set_Edit_Delete_Column"] = false;
                    }
                }
            }
        }

        protected void grdRecievedMaterialInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
                {
                    grdRecievedMaterialInfo.DataSource = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                }
                else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
                {
                    grdRecievedMaterialInfo.DataSource = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                }
            }
        }

        protected void grdRecievedMaterialInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdRecievedMaterialInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdRecievedMaterialInfo, e);
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    (item[pconst_grdRecievedMaterialInfo_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginOrganizationUnitID.ToString();
                    (item[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnitCode.ToString();
                    (item[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnit.ToString();
                    (item[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdRecievedMaterialInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox), (item[pconst_grdRecievedMaterialInfo_OpeningQuantity].Controls[0] as RadNumericTextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdRecievedMaterialInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox), (item[pconst_grdRecievedMaterialInfo_OpeningQuantity].Controls[0] as RadNumericTextBox));
                }

            }
            if (e.Item is GridCommandItem)
            {
                //((e.Item as GridCommandItem).FindControl("lblFixedColumnText") as Label).Text = "Selected File Name:";
                //Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                //hdfItemCommandLabelName.Value = pconst_grdReceiveJobForProcessing_FileName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;             
            }
        }

        protected void grdRecievedMaterialInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdRecievedMaterialInfo_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).AutoCompleteType = AutoCompleteType.Disabled;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtMaterialCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_MaterialCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);


                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).AutoCompleteType = AutoCompleteType.Disabled;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnitCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);

                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox).AutoCompleteType = AutoCompleteType.Disabled;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).TextChanged += new EventHandler(txtMaterialCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_MaterialCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);

                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnitCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);

                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdRecievedMaterialInfo.ID + ")");

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdRecievedMaterialInfo.ID);

                }
            }
        }

        protected void grdRecievedMaterialInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = null;
                Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = (Session["General_Material_Info_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if ((grdRecievedMaterialInfo.EditItems.Count != 0) || (grdRecievedMaterialInfo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TMaterial_OpeningInformation_Detail_DataSet"];
                    DataRow[] MS_DataRow = null;
                    if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    }
                    else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    }

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                        {
                            DataSet_Row = MS_DataRow[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                                {
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_Delete] = false;
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_MaterialOpeingInformationID] = 0;
                                    if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
                                    {
                                        DataSet_Row[pconst_grdRecievedMaterialInfo_MaterialTypeID] = Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material);
                                    }
                                    else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
                                    {
                                        DataSet_Row[pconst_grdRecievedMaterialInfo_MaterialTypeID] = Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material);
                                    }

                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].Rows.Add(DataSet_Row);
                                }
                                Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                //grdRecievedMaterialInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_Material_Info_RecievedLabMaterial].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                                {
                                    DataSet_Row[pconst_grdRecievedMaterialInfo_Edit] = true;
                                }
                                Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdRecievedMaterialInfo.Items.Count + " );", true);
                        }
                    }
                }

                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TMaterial_OpeningInformation_Detail_DataSet"];
                    DataRow[] MS_DataRow = null;
                    if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    }
                    else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
                    {
                        MS_DataRow = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_TMaterial_OpeningInformation_RecievedLabMaterial].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    }


                    if (e.Item.OwnerGridID == grdRecievedMaterialInfo.ID)
                    {
                        MS_DataRow[(grdRecievedMaterialInfo.CurrentPageIndex * grdRecievedMaterialInfo.PageSize) + e.Item.ItemIndex][pconst_grdRecievedMaterialInfo_Delete] = !Convert.ToBoolean(MS_DataRow[(grdRecievedMaterialInfo.CurrentPageIndex * grdRecievedMaterialInfo.PageSize) + e.Item.ItemIndex][pconst_grdRecievedMaterialInfo_Delete]);
                    }

                    Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtMaterialCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet(); 
            //SqlDataAdapter My_SqlDataAdapter;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_MaterialCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text.ToString(), Convert.ToByte(rdTabMaterialOpeningInformation.SelectedIndex == 0 ? BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material : BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material), true);

            (varGridEditableItem[pconst_grdRecievedMaterialInfo_MaterialID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_OrganizationUnitCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdRecievedMaterialInfo_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdRecievedMaterialInfo_CustomerID].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox).Text = "";

            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((varGridEditableItem[pconst_grdRecievedMaterialInfo_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch), (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdRecievedMaterialInfo_CustomerCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32((varGridEditableItem[pconst_grdRecievedMaterialInfo_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginUserID, (sender as TextBox).Text, false, false);

                (varGridEditableItem[pconst_grdRecievedMaterialInfo_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdRecievedMaterialInfo);
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdRecievedMaterialInfo_OrganizationUnitID)
                {
                    ajxmngr.Alert((ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_OrganizationUnitCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_OrganizationUnit);

                    }
                }
                if (varColumnUniqueName == pconst_grdRecievedMaterialInfo_CustomerID)
                {
                    ajxmngr.Alert((ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_CustomerCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_Customer);

                    }
                }
                if (varColumnUniqueName == pconst_grdRecievedMaterialInfo_MaterialID)
                {
                    ajxmngr.Alert((ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_MaterialCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_Material);

                    }
                }
                if (varColumnUniqueName == pconst_grdRecievedMaterialInfo_OpeningQuantity)
                {
                    ajxmngr.Alert((ViewState["PP_TMaterial_OpeningInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdRecievedMaterialInfo, varItemIndex, pconst_grdRecievedMaterialInfo_OpeningQuantity);

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void rdTabMaterialOpeningInformation_TabClick(object sender, EventArgs e)
        {

            if (rdTabMaterialOpeningInformation.SelectedIndex == 0)
            {
                grdRecievedMaterialInfo.DataSource = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                grdRecievedMaterialInfo.VirtualItemCount = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length;
                grdRecievedMaterialInfo.CurrentPageIndex = 0;
                grdRecievedMaterialInfo.DataBind();
            }
            else if (rdTabMaterialOpeningInformation.SelectedIndex == 1)
            {
                grdRecievedMaterialInfo.DataSource = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                grdRecievedMaterialInfo.VirtualItemCount = (Session["PP_TMaterial_OpeningInformation_Detail_DataSet"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material)).Length;
                grdRecievedMaterialInfo.CurrentPageIndex = 0;
                grdRecievedMaterialInfo.DataBind();
            }
            ViewState["Set_Edit_Delete_Column"] = true;
        }
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode1_TextChanged(sender, e);
        }
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode1_TextChanged(sender, e);
        }
        protected void imgbtnMaterial_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtMaterialCode1_TextChanged(sender, e);
        }
        //Search_Component
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            if (varSearchComponent.Length > 1)
            {
                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            //BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                if (varSearchComponent_Grid[2] == grdRecievedMaterialInfo.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdRecievedMaterialInfo_OrganizationUnitCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["grdRecievedMaterialInfo_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }

                                                    Session["grdRecievedMaterialInfo_Row"] = null;
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value == "")
                                                {
                                                    txtOrganizationUnitCode.Focus();
                                                }
                                                else
                                                {
                                                    txtMaterialCode.Focus();
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                if (varSearchComponent_Grid[2] == grdRecievedMaterialInfo.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdRecievedMaterialInfo_MaterialCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["grdRecievedMaterialInfo_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }

                                                    Session["grdRecievedMaterialInfo_Row"] = null;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtMaterialCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfMaterialID);
                                                varControlArrayList.Add(txtMaterialCode);
                                                varControlArrayList.Add(txtMaterial);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfMaterialID.Value == "")
                                                {
                                                    txtMaterialCode.Focus();
                                                }
                                                else
                                                {
                                                    txtCustomerCode.Focus();
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                if (varSearchComponent_Grid[2] == grdRecievedMaterialInfo.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdRecievedMaterialInfo_CustomerCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                        Session["grdRecievedMaterialInfo_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdRecievedMaterialInfo_Row"] = null;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (hdfCustomerID.Value == "")
                                                {
                                                    grdRecievedMaterialInfo.Focus();
                                                    txtCustomerCode.Focus();
                                                }
                                                else
                                                {
                                                    grdRecievedMaterialInfo.Focus();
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

        //Search_Component

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnitCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnitCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtMaterialCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_MaterialCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtMaterialCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Material].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecievedMaterialInfo_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_CustomerCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdRecievedMaterialInfo_Customer].Controls[0] as TextBox), e);
                    }
                }

            }
        }
    }
}