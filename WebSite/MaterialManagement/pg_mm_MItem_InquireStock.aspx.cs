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
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_InquireStock : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_MItem_InquireStock = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        const int pconst_grdStockInformation_ColIndex_OrganizationUnitCode = 0;
        const int pconst_grdStockInformation_ColIndex_OrganizationUnit = 1;
        const int pconst_grdStockInformation_ColIndex_OrganizationUnit1 = 2;

        const int pconst_grdStockInformation_ColIndex_WarehouseCode = 3;
        const int pconst_grdStockInformation_ColIndex_Warehouse = 4;
        const int pconst_grdStockInformation_ColIndex_Warehouse1 = 5;
        const int pconst_grdStockInformation_ColIndex_CurrentStock = 6;
        const int pconst_grdStockInformation_ColIndex_ActualStock = 7;
        const int pconst_grdStockInformation_ColIndex_Cost = 8;
        const int pconst_grdStockInformation_ColIndex_StockValue = 9;
        const int pconst_grdStockInformation_ColIndex_CompanyCode = 10;
        const int pconst_grdStockInformation_ColIndex_Company = 11;
        const int pconst_grdStockInformation_ColIndex_Company1 = 12;
        const int pconst_grdStockInformation_ColIndex_StockType = 13;
        const int pconst_grdStockInformation_ColIndex_StockSubType = 14;
        const int pconst_grdStockInformation_ColIndex_StockStatus = 15;
        const int pconst_grdStockInformation_ColIndex_ItemCode = 16;
        const int pconst_grdStockInformation_ColIndex_Item = 17;
        const int pconst_grdStockInformation_ColIndex_Item1 = 18;

        const string pconst_grdItemInformation_StockValue = "StockValue";
        const string pconst_grdItemInformation_CurrentStock = "CurrentStock";
        const string pconst_grdItemInformation_ActualStock = "ActualCurrentStock";
        const string pconst_grdItemInformation_Cost = "Cost";


        #endregion


        #region Search_ItemDetail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ItemDetail_Information(int varItemID, int varCompanyID, int varWareHouseID, int varStorageSectionID, int varStorageLocationID, int varStorageBinID, int varOrganizationUnitID, byte varStockTypeID, byte varStockSubTypeID, byte varStockStatusID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdStockInformation);
                    Session["MM_MItem_InquireStock_ItemStockDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_MItem_InquireStock_ItemStockDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MItem_InquireStock_SearchDetail(varItemID, varCompanyID, varWareHouseID, varStorageSectionID, varStorageLocationID, varStorageBinID, varOrganizationUnitID, varStockTypeID, varStockSubTypeID, varStockStatusID, out SQL_MyDataAdapter);

                    Session["MM_MItem_InquireStock_ItemStockDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_MItem_InquireStock_ItemStockDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_ItemGrid_Value_From_DataSet//Grid New Code

        private void Set_ItemGrid_Value_From_DataSet(int varItemID, int varCompanyID, int varWareHouseID, int varStorageSectionID, int varStorageLocationID, int varStorageBinID, int varOrganizationUnitID, byte varStockTypeID, byte varStockSubTypeID, byte varStockStatusID, bool varFromPageLoad)
        {
            try
            {
                if (Search_ItemDetail_Information(varItemID, varCompanyID, varWareHouseID, varStorageSectionID, varStorageLocationID, varStorageBinID, varOrganizationUnitID, varStockTypeID, varStockSubTypeID, varStockStatusID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdStockInformation.DataSource = (DataSet)Session["MM_MItem_InquireStock_ItemStockDetail"];
                    grdStockInformation.VirtualItemCount = (Session["MM_MItem_InquireStock_ItemStockDetail"] as DataSet).Tables[pconstDataSet_Table_MM_MItem_InquireStock].Rows.Count;
                    grdStockInformation.DataBind();

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_InquireStock);
                    Session["MM_MItem_InquireStock_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   
                    SetControlDefaultValue();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_ItemGrid_Value_From_DataSet(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdStockInformation, null);
                   
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Cost].Visible = true;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_StockValue].Visible = true;

                    }
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Company1].Visible = true;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Warehouse1].Visible = true;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_OrganizationUnit1].Visible = true;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Item1].Visible = true;

                    }
                    else
                    {
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Company1].Visible = false;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Warehouse1].Visible = false;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_OrganizationUnit1].Visible = false;
                        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Item1].Visible = false;
                    }
                    //else
                    //{
                    //    grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_CompanyCode].Visible = false;
                    //    grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_WarehouseCode].Visible = false;
                    //    grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_OrganizationUnitCode].Visible = false;
                    //    grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_ItemCode].Visible = false;

                    //    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    //    {
                    //        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Company1].Visible = false;
                    //        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Warehouse1].Visible = false;
                    //        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_OrganizationUnit1].Visible = false;
                    //        grdStockInformation.Columns[pconst_grdStockInformation_ColIndex_Item1].Visible = false;
                    //    }
                    //}

                   // btnPriceList.Attributes.Add("OnClick", "Open_PriceListInputForm(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Price_List + ")");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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
        private void SetControlDefaultValue()
        {
            hdfItemID.Value = Request["ItemID"] == null ? "" : Request["ItemID"].ToString();
            txtItemCode.Text = Request["Code"] == null ? "" : Request["Code"].ToString();
            txtItemDescription.Text = Request["Description"] == null ? "" : Request["Description"].ToString();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfCompanyID.Value = (objLogin_Information.LoginCompanyID).ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompanyDescription.Text = objLogin_Information.LoginCompany;
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);

            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                hdfCompanyID.Value = (objLogin_Information.LoginCompanyID).ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompanyDescription.Text = objLogin_Information.LoginCompany;
                hdfOUID.Value = (objLogin_Information.LoginOrganizationUnitID).ToString();
                txtOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOUDescription.Text = objLogin_Information.LoginOrganizationUnit;
                txtwarehouseCode.ReadOnly = true;
                imgbtnWarehouse.Enabled = false;
                //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtwarehouseCode);
            }
            //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            //{
            //    hdfWarehouseID.Value = (objLogin_Information.LoginWarehouseID).ToString();
            //    //txtwarehouseCode.Text = objLogin_Information.LoginWarehouseCode;
            //    //txtwarehouseDescription.Text = objLogin_Information.LoginWarehouse;
            //    txtOUCode.ReadOnly = true;
            //    imgbtnOU.Enabled = false;
            //    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStockType);

            //}
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtntemCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOUCode, txtOUCode.ID, imgbtnOU.ID, "", 0, "");
           // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtwarehouseCode, txtwarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode, txtStoragelocationcode.ID, imgbtnStoragelocation.ID, "", 0, "");
          //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStorageSectioncode, txtStorageSectioncode.ID, imgbtnStorageSection.ID, "", 0, "");
          //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, txtStoragebincode, txtStoragebincode.ID, imgbtnStoragebin.ID, "", 0, "");
        }

        protected void imgbtntemCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }
        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }
        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtwarehouseCode_TextChanged(sender, e);
        }
        protected void imgbtnOU_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOUCode_TextChanged(sender, e);
        }

        protected void grdStockInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalStockValue = 0,varCurrentStock=0,varActualStock=0;//,varAvgCost=0;

            if ((Session["MM_MItem_InquireStock_ItemStockDetail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["MM_MItem_InquireStock_ItemStockDetail"] as DataSet).Tables[0].Rows)
                {
                    varTotalStockValue = varTotalStockValue + Convert.ToDecimal(row[pconst_grdItemInformation_StockValue]);
                    varCurrentStock = varCurrentStock + Convert.ToDecimal(row[pconst_grdItemInformation_CurrentStock]);
                    varActualStock = varActualStock + Convert.ToDecimal(row[pconst_grdItemInformation_ActualStock]);
                   // varAvgCost = varAvgCost + Convert.ToDecimal(row[pconst_grdItemInformation_Cost]);
                   
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_StockValue)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varTotalStockValue.ToString());                    
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_CurrentStock)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varCurrentStock.ToString());
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_ActualStock)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varActualStock.ToString());
                }
                //if (e.Column.UniqueName == pconst_grdItemInformation_Cost)
                //{
                //    e.Result = Math.Round(varTotalStockValue / varCurrentStock, 4);
                //}
            }


        }

        protected void grdStockInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdStockInformation, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                (item[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Cost].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CurrentStock].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_StockValue].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Cost].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_CurrentStock].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_StockValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdStockInformation,
                   pconst_grdItemInformation_ActualStock,
                   pconst_grdItemInformation_Cost,
                   pconst_grdItemInformation_CurrentStock,
                   pconst_grdItemInformation_StockValue);
            }
           
        }


        protected void grdAccountingInformation_PreRender(object source, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdStockInformation,
                    pconst_grdItemInformation_ActualStock,
                    pconst_grdItemInformation_Cost,
                    pconst_grdItemInformation_CurrentStock,
                    pconst_grdItemInformation_StockValue);
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItemDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        protected void txtOUCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOUCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID,
                0,
                txtOUCode.Text.Trim(),
                false,
                true,Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                hdfOUID.Value = My_DataRow["ID"].ToString();
                txtOUCode.Text = My_DataRow["Code"].ToString();
                txtOUDescription.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfWarehouseID.Value = "";
                    txtwarehouseCode.Text = "";
                    txtwarehouseDescription.Text = "";
                    txtwarehouseCode.ReadOnly = true;
                    imgbtnWarehouse.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);   

                }
                else
                {
                    txtwarehouseCode.ReadOnly = false;
                    imgbtnWarehouse.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_InquireStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

            }
        }

        protected void imgbtnStorageSectionCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageSectionCode_TextChanged(sender, e);
        }

        protected void txtStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow = null;
               // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStorageSectioncode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStorageSectioncode.ID, out My_DataRow, 0, txtStorageSectioncode.Text.Trim(), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);


                hdfStorageSectionID.Value = My_DataRow["ID"].ToString();
                txtStorageSectioncode.Text = My_DataRow["Code"].ToString();
                txtStorageSection.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfStorageSectionID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragebincode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_InquireStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtwarehouseCode);
            }

        }

        protected void imgbtnStorageLocationCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageLocationCode_TextChanged(sender, e);
        }

        protected void txtStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value) != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow = null;

              //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStoragelocationcode.ID, out My_DataRow,
              //      0, txtStoragelocationcode.Text, Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

                hdfStoragelcoationID.Value = My_DataRow["ID"].ToString();
                txtStoragelocationcode.Text = My_DataRow["Code"].ToString();
                txtStoragelocation.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfStoragelcoationID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_InquireStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
            }

        }


        protected void imgbtnStoragebin_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStoragebincode_TextChanged(sender, e);
        }

        protected void txtStoragebincode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value) != 0)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow = null;

               // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, txtStoragebincode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStoragebincode.ID, out My_DataRow,
              //      0, txtStoragebincode.Text, Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

                hdfStorageBinID.Value = My_DataRow["ID"].ToString();
                txtStoragebincode.Text = My_DataRow["Code"].ToString();
                txtStoragebin.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfStorageBinID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStockType);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragebincode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_InquireStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
            }
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompanyDescription.Text = My_DataRow["Description"].ToString();

            hdfOUID.Value = "";
            txtOUCode.Text = "";
            txtOUDescription.Text = "";
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtwarehouseCode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtwarehouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtwarehouseCode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            //txtwarehouseCode.Text = My_DataRow["Code"].ToString();
            //txtwarehouseDescription.Text = My_DataRow["Description"].ToString();
            //if (My_DataRow["Code"].ToString() != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSection);
            //    hdfOUID.Value = "";
            //    txtOUCode.Text = "";
            //    txtOUDescription.Text = "";
            //    txtOUCode.ReadOnly = true;
            //    imgbtnOU.Enabled = false;
            //}
            //else
            //{
            //    txtOUCode.ReadOnly = false;
            //    imgbtnOU.Enabled=true;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtwarehouseCode);
            //}
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbStockType.SelectedValue != "" && cmbStockType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, Convert.ToByte(cmbStockType.SelectedValue), false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStockSubType);
            }
            else
            {
                cmbStockSubType.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStockType);
            }

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            // if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0 || Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value) != 0)
            if (Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value) != 0)
            {
                Set_ItemGrid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value),
                Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value),
                Convert.ToInt32(hdfStorageBinID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageBinID.Value),
                Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), Convert.ToByte(cmbStockType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStockType.SelectedValue), Convert.ToByte(cmbStockSubType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStockSubType.SelectedValue), Convert.ToByte(cmbStockStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStockStatus.SelectedValue), false);

                if ((Session["MM_MItem_InquireStock_ItemStockDetail"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_InquireStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);

            }
        }
        //protected void btnRefresh_Click(object sender, EventArgs e)
        //{
        //}
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
        }
        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                hdfItemID.Value = "";
                txtItemCode.Text = "";
                txtItemDescription.Text = "";
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompanyDescription.Text = "";
                hdfOUID.Value = "";
                txtOUCode.Text = "";
                txtOUDescription.Text = "";
                hdfWarehouseID.Value = "";
                txtwarehouseCode.Text = "";
                txtwarehouseDescription.Text = "";
                txtOUCode.ReadOnly = false;
                imgbtnOU.Enabled = true;

                txtwarehouseCode.ReadOnly = false;
                imgbtnWarehouse.Enabled = true;

                hdfStorageSectionID.Value = "";
                txtStorageSectioncode.Text = "";
                txtStorageSection.Text = "";

                hdfStoragelcoationID.Value = "";
                txtStoragelocationcode.Text = "";
                txtStoragelocation.Text = "";

                hdfStorageBinID.Value = "";
                txtStoragebincode.Text = "";
                txtStoragebin.Text = "";

                cmbStockType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStockSubType.Items.Clear();
                cmbStockStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                SetControlDefaultValue();
                if ((Session["MM_MItem_InquireStock_ItemStockDetail"] as DataSet) != null)
                {
                    (Session["MM_MItem_InquireStock_ItemStockDetail"] as DataSet).Tables[pconstDataSet_Table_MM_MItem_InquireStock].Rows.Clear();
                }
                if ((Session["MM_MItem_InquireStock_ItemStockDetail_Original"] as DataSet) != null)
                {
                    (Session["MM_MItem_InquireStock_ItemStockDetail_Original"] as DataSet).Tables[pconstDataSet_Table_MM_MItem_InquireStock].Rows.Clear();
                }
                grdStockInformation.DataSource = (Session["MM_MItem_InquireStock_ItemStockDetail_Original"] as DataSet);
                grdStockInformation.DataBind();


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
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
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_InquireStock);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItemDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtItemCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompanyDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCompanyCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }

                                            hdfOUID.Value = "";
                                            txtOUCode.Text = "";
                                            txtOUDescription.Text = "";
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (varSearchComponent[2].ToString() == txtStoragelocationcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStoragelcoationID);
                                            varControlArrayList.Add(txtStoragelocationcode);
                                            varControlArrayList.Add(txtStoragelocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfStoragelcoationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                                            }
                                        }

                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                //    {

                                //        if (varSearchComponent[2].ToString() == txtStoragebincode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfStorageBinID);
                                //            varControlArrayList.Add(txtStoragebincode);
                                //            varControlArrayList.Add(txtStoragebin);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfStorageBinID.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStockType);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragebincode);
                                //            }
                                //        }


                                //    }
                                //    break;


                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                //    {

                                //        if (varSearchComponent[2].ToString() == txtStorageSectioncode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfStorageSectionID);
                                //            varControlArrayList.Add(txtStorageSectioncode);
                                //            varControlArrayList.Add(txtStorageSection);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfStorageSectionID.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragebincode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                                //            }
                                //        }


                                //    }
                                //    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtwarehouseCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfWarehouseID);
                                //            varControlArrayList.Add(txtwarehouseCode);
                                //            varControlArrayList.Add(txtwarehouseDescription);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (txtwarehouseCode.Text != "")
                                //            {
                                //                hdfOUID.Value = "";
                                //                txtOUCode.Text = "";
                                //                txtOUDescription.Text = "";
                                //                txtOUCode.ReadOnly = true;
                                //                imgbtnOU.Enabled = false;
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                                //            }
                                //            else
                                //            {
                                //                txtOUCode.ReadOnly = false;
                                //                imgbtnOU.Enabled = true;
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtwarehouseCode);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOUID);
                                            varControlArrayList.Add(txtOUCode);
                                            varControlArrayList.Add(txtOUDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtOUCode.Text != "")
                                            {
                                                hdfWarehouseID.Value = "";
                                                txtwarehouseCode.Text = "";
                                                txtwarehouseDescription.Text = "";
                                                txtwarehouseCode.ReadOnly = true;
                                                imgbtnWarehouse.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                                            }
                                            else
                                            {
                                                txtwarehouseCode.ReadOnly = false;
                                                imgbtnWarehouse.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
                                            }
                                        }
                                    }
                                    break;


                            }
                        }
                        break;

                    }
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }
       //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


    }
}
