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
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TItem_Locking : System.Web.UI.Page
    {
        //*** Replace MM_TItemLocking_Detail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_MM_MItem_Locking_Detail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        //*** Changes required grid column uniquename constants
        const string pconst_grdItemsList_CheckBoxTemplateColumn = "CheckBoxTemplateColumn";

        const string pconst_grdItemsList_Select = "Select";
        const string pconst_grdItemsList_ItemID = "ItemID";
        const string pconst_grdItemsList_Code = "Code";
        const string pconst_grdItemsList_Description = "Description";
        const string pconst_grdItemsList_LockDate = "LockDate"; 
       
        //*** Changes required grid column index constants

        const int pconst_grd_ColIndex_Select = 0;
        const int pconst_grd_ColIndex_ItemID = 1;
        const int pconst_grd_ColIndex_ItemCode = 2;
        const int pconst_grd_ColIndex_Item = 3;
        const int pconst_grd_ColIndex_Item1 = 4;        
        const int pconst_grd_ColIndex_LockBy = 5;


        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TItemLocking_Detail"];

                for (int i = 0; i < grdItemsList.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MItem_Locking_Detail].Rows[i][pconst_grdItemsList_Select] = (grdItemsList.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                Session["MM_TItemLocking_Detail"] = SQL_MyDataSet_Detail_Information;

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

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["MM_TItemLocking_Detail"] as DataSet;
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                (grdItemsList.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemsList_Select]);
            }
        }

        protected void grdItemsList_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemsList_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemsList.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemsList.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCompanycode.ErrorMessage = (Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvWarehouse.ErrorMessage = (Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvOrganizationUnitcode.ErrorMessage = (Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemsList.DataSource = (DataSet)Session["MM_TItemLocking_Detail"];
                    grdItemsList.VirtualItemCount = (Session["MM_TItemLocking_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdItemsList.DataBind();

                    ViewState["Item_Edit_Row"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemsList);
                    Session["MM_TItemLocking_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["MM_TItemLocking_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TItem_Locking_Search_Detail_Information(
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value),
                        Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                        Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value),
                        Convert.ToByte(cmbLockStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLockStatus.SelectedValue),
                        Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value),
                        out SQL_MyDataAdapter);
                    Session["MM_TItemLocking_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TItemLocking_Detail_DataAdapter"] = SQL_MyDataAdapter;
                    Session["MM_TItemLocking_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                hdfCompanyID.Value = "";
                txtCompany.Text = "";
                txtCompanycode.Text = "";

                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitcode.Text = "";
                txtOrganizationUnit.Text = "";

                hdfWarehouseID.Value = "";
                txtWarehouseCode.Text = "";
                txtWarehouse.Text = "";

                optOrganizationUnit.Checked = true;
                optWareHouse.Checked = false;

                txtOrganizationUnitcode.ReadOnly = false;
                txtWarehouseCode.ReadOnly = true;

                lblOrganizationUnit.Font.Bold = true;
                lblWarehouse.Font.Bold = false;

                rqfvOrganizationUnitcode.Enabled = true;
                rqfvWarehouse.Enabled = false;

                hdfItemTypeID.Value = "";
                txtItemTypeCode.Text = "";
                txtItemTypeDescription.Text = "";

                hdfItemGroupID.Value = "";
                txtItemgroupcode.Text = "";
                txtItemGroup.Text = "";

                ViewState["ConfirmationPostBack_OPT"] = false;
                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_WH"] = false;

                ViewState["Remember_OU"] = "";
                ViewState["Remember_WH"] = "";

                hdfItemCategoryID.Value = "";
                txtItemCategoryCode.Text = "";
                txtItemCategoryDescription.Text = "";

                hdfItemID.Value = "";
                txtItemCode.Text = "";
                txtItem.Text = "";

                cmbLockStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //SetControlDefaultValue();    
                Set_Grid_Value_From_DataSet(true);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitcode, txtOrganizationUnitcode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemgroupcode, txtItemgroupcode.ID, imgbtnItemgroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtntemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtntemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItemCode.ID, "", 0, "");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemLocking);
                    Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemLocking, hlnkHelp);
                    {
                    //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmItemlocking);
                    }
                    ViewState["ConfirmationPostBack_OPT"] = false;
                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_WH"] = false;
                    ViewState["Remember_OU"] = "";
                    ViewState["Remember_WH"] = "";

                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    SetControlDefaultValue();
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemsList.Columns[pconst_grd_ColIndex_Item1].Visible = true;
                    }
                    else
                    {
                        grdItemsList.Columns[pconst_grd_ColIndex_Item1].Visible = false;
                    }
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(true);
                    optOption_CheckedChanged(sender, e);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        private void SetControlDefaultValue()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                //txtCompanycode.ReadOnly = true;
                //imgbtnCompany.Enabled = false;
                txtOrganizationUnitcode.ReadOnly = false;
                optOrganizationUnit.Checked = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                hdfOrganizationUnitID.Value = (objLogin_Information.LoginOrganizationUnitID).ToString();
                txtOrganizationUnitcode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                //txtCompanycode.ReadOnly = true;
                //imgbtnCompany.Enabled = false;
                //txtOrganizationUnitcode.ReadOnly = true;
                //imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnitcode.ReadOnly = false;
                optOrganizationUnit.Checked = true;
                //optOrganizationUnit.Enabled = false;
                //optWareHouse.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            //{
            //    hdfWarehouseID.Value = (objLogin_Information.LoginWarehouseID).ToString();
            //    txtWarehouseCode.Text = objLogin_Information.LoginWarehouseCode;
            //    txtWarehouse.Text = objLogin_Information.LoginWarehouse;
            //    //txtWarehouseCode.ReadOnly = true;
            //    //imgbtnWarehouse.Enabled = false;
            //    txtWarehouseCode.ReadOnly = false;
            //    optWareHouse.Checked = true;
            //    //optOrganizationUnit.Enabled = false;
            //    //optWareHouse.Enabled = false;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            //}
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_lockstatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode            

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TItemLocking_Detail_DataAdapter"];
                SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItem_Locking_Detail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["MM_TItemLocking_Detail"] = Sql_MyDataSet;
                    Set_Operation_Button();
                    grdItemsList.DataSource = (DataSet)Session["MM_TItemLocking_Detail"];
                    grdItemsList.VirtualItemCount = (Session["MM_TItemLocking_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdItemsList.DataBind();
                }
                //$$$ If in search system not found records
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["MM_TItemLocking_Detail"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                        int varError_Number = 0;
                        try
                        {
                            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TItemLocking_Detail"];
                            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                            SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TItemLocking_Detail_DataAdapter"];

                            varError_Number = objWS_MaterialManagement.MM_TItem_Locking_Update(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, SQL_MyDataSet_Detail_Information);

                            if (varError_Number == 0)
                            {

                                Set_Grid_Value_From_DataSet(false);
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();

                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        finally
                        {
                            objWS_MaterialManagement = null;

                        }
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TItemLocking_Detail"];

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_TItemLocking_Detail"] as DataSet).Tables[0], pconst_grdItemsList_Select) == false)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemsList);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //{
            //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemsList_FromPIInventory]))
            //    {
            //        ajxmngr.Alert((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemsList, i, pconst_grdItemsList_CheckBoxTemplateColumn, true);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitcode_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnItemgroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemgroupcode_TextChanged(sender, e);
        }

        protected void imgbtntemType_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtntemCategory_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnItemCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void optOption_CheckedChanged(object sender, EventArgs e)
        {
            //if (grdItemsList.Items.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OPT"] = true;
            //    return;
            //}
            if (optWareHouse.Checked)
            {
                SetWareHouseControl();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
            if (optOrganizationUnit.Checked)
            {
                SetOrganizationUnitControl();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
            }
        }

        private void SetWareHouseControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                txtWarehouseCode.ReadOnly = false;
                imgbtnWarehouse.Enabled = true;
                rqfvWarehouse.Enabled = true;
            }
            else
            {
                txtWarehouseCode.ReadOnly = true;
                imgbtnWarehouse.Enabled = false;
                rqfvWarehouse.Enabled = false;
            }
            lblWarehouse.Font.Bold = true;
            txtOrganizationUnitcode.ReadOnly = true;
            imgbtnOrganizationUnit.Enabled = false;
            rqfvOrganizationUnitcode.Enabled = false;
            txtOrganizationUnitcode.Text = "";
            txtOrganizationUnit.Text = "";
            hdfOrganizationUnitID.Value = "";
            lblOrganizationUnit.Font.Bold = false;
        }

        private void SetOrganizationUnitControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitcode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                rqfvOrganizationUnitcode.Enabled = true;
            }
            else
            {
                txtOrganizationUnitcode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                rqfvOrganizationUnitcode.Enabled = false;
            }
            txtWarehouseCode.ReadOnly = true;
            imgbtnWarehouse.Enabled = false;
            rqfvWarehouse.Enabled = false;
            txtWarehouseCode.Text = "";
            txtWarehouse.Text = "";
            hdfWarehouseID.Value = "";
            lblWarehouse.Font.Bold = false;
            lblOrganizationUnit.Font.Bold = true;
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanycode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
            }
        }

        protected void txtOrganizationUnitcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //if (grdItemsList.Items.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OU"] = true;
            //    return;
            //}
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitcode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtOrganizationUnitcode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitcode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitcode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitcode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            ViewState["Remember_OU"] = txtOrganizationUnitcode.Text;
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            //if (grdItemsList.Items.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_WH"] = true;
            //    return;
            //}
            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWarehouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtWarehouseCode.Text.Trim(), 0, false, true, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                ViewState["ImageButtonClicked"] = false;
                hdfWarehouseID.Value = My_DataRow["ID"].ToString();
                txtWarehouseCode.Text = My_DataRow["Code"].ToString();
                txtWarehouse.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                }
                ViewState["Remember_WH"] = txtWarehouseCode.Text;
            }
            else
            {
                ajxmngr.Alert((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
        }


        protected void txtItemgroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemgroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemgroupcode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemgroupcode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemTypeDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }


        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategoryDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,0,0,0, txtItemCode.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), 0, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLockStatus);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void grdItemsList_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Item_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdItemsList.Items.Count; i++)
                {
                    if (i < grdItemsList.Items.Count)
                    {
                        grdItemsList.Items[i].Edit = true;
                    }
                }
                grdItemsList.Rebind();
                SetSelectColumn();
                ViewState["Item_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemsList, pconst_grdItemsList_LockDate);
       
        }
        protected void grdItemsList_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdItemsList_LockDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdItemsList_LockDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemsList, pconst_grdItemsList_LockDate);
       
            }
        }


        private void CheckForRepeatedItemsContstituent()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["MM_TItemLocking_Detail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = i + 1; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemsList_ItemID].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemsList_ItemID].ToString())
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemsList_Select] = true;
                            }
                        }
                    }
                    Session["MM_TItemLocking_Detail"] = SQL_MyDataSet_Detail_Information;
                    DataSet SQL_MyDataSet_Detail_Information_updated = new DataSet();
                    SQL_MyDataSet_Detail_Information_updated = (Session["MM_TItemLocking_Detail"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows[i][pconst_grdItemsList_Select]) == true)
                        {
                            (Session["MM_TItemLocking_Detail"] as DataSet).Tables[0].Rows[i].Delete();
                        }
                    }
                    (Session["MM_TItemLocking_Detail"] as DataSet).AcceptChanges();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                {
                    ajxmngr.Alert((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
                else if ((optOrganizationUnit.Checked) && (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0))
                {
                    ajxmngr.Alert((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
                }
                else if ((optWareHouse.Checked) && (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0))
                {
                    ajxmngr.Alert((Session["MM_TItemLocking_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                }
                else
                {
                    Set_Grid_Value_From_DataSet(false);
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemLocking);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OPT"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                Set_Grid_Value_From_DataSet(true);
                                optOption_CheckedChanged(sender, e);
                            }
                            else
                            {
                                if (optOrganizationUnit.Checked == true)
                                {
                                    optOrganizationUnit.Checked = false;
                                    optWareHouse.Checked = true;
                                }
                                else
                                {
                                    optOrganizationUnit.Checked = true;
                                    optWareHouse.Checked = false;
                                }
                            }
                            ViewState["ConfirmationPostBack_OPT"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                Set_Grid_Value_From_DataSet(true);
                                txtOrganizationUnitcode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitcode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                Set_Grid_Value_From_DataSet(true);
                                txtWarehouseCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtWarehouseCode.Text = ViewState["Remember_WH"].ToString();
                            }
                            ViewState["ConfirmationPostBack_WH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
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

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(txtCompanycode);
                                                varControlArrayList.Add(txtCompany);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["Search_From_TextChange"] = true;
                                                if (hdfCompanyID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
                                                }
                                                else
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitcode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                              //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["Search_From_TextChange"] = true;

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitcode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtItemgroupcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemGroupID);
                                                varControlArrayList.Add(txtItemgroupcode);
                                                varControlArrayList.Add(txtItemGroup);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["Search_From_TextChange"] = true;

                                                if (hdfItemGroupID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {
                                            if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemID);
                                                varControlArrayList.Add(txtItemCode);
                                                varControlArrayList.Add(txtItem);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                ViewState["Search_From_TextChange"] = true;

                                                if (hdfItemID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLockStatus);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfWarehouseID);
                                                varControlArrayList.Add(txtWarehouseCode);
                                                varControlArrayList.Add(txtWarehouse);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["Search_From_TextChange"] = true;

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                        {
                                            if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemTypeID);
                                                varControlArrayList.Add(txtItemTypeCode);
                                                varControlArrayList.Add(txtItemTypeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfItemTypeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                        {
                                            if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemCategoryID);
                                                varControlArrayList.Add(txtItemCategoryCode);
                                                varControlArrayList.Add(txtItemCategoryDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfItemCategoryID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                                }
                                            }
                                        }
                                        break;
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
    }
}
