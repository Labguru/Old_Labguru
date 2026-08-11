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

namespace DentaSoft.ProductionPlanning1
{
    public partial class PP_MCustomer_ProductMapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const byte pconstDataSet_Table_PP_MCustomer_Discount_Mapping = 0;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCustomer_ProductMapping_Edit = "Edit";
        const string pconst_grdCustomer_ProductMapping_Delete = "Delete";
        const string pconst_grdCustomer_ProductMapping_ProductMappingID = "ProductMappingID";
        const string pconst_grdCustomer_ProductMapping_ProductID = "ProductID#";
        const string pconst_grdCustomer_ProductMapping_ProductCode = "ProductCode";
        const string pconst_grdCustomer_ProductMapping_Product = "Product";
        const string pconst_grdCustomer_ProductMapping_CustomerProductCode = "CustomerProductCode#";
        const string pconst_grdCustomer_ProductMapping_CustomerProductName = "CustomerProductName#";
        const string pconst_grdCustomer_ProductMapping_Remark = "Remark";
        const string pconst_grdCustomer_ProductMapping_Createdby = "Createdby";
        const string pconst_grdCustomer_ProductMapping_CreationDate = "CreationDate";
        const string pconst_grdCustomer_ProductMapping_Modificationby = "Modificationby";
        const string pconst_grdCustomer_ProductMapping_ModificationDate = "ModificationDate";

        const int pconst_grdCustomer_ProductMapping_ColIndex_Edit = 0;
        const int pconst_grdCustomer_ProductMapping_ColIndex_Delete = 1;
        const int pconst_grdCustomer_ProductMapping_ColIndex_ProductMapping = 2;
        const int pconst_grdCustomer_ProductMapping_ColIndex_ProductID = 3;
        const int pconst_grdCustomer_ProductMapping_ColIndex_ProductCode = 4;
        const int pconst_grdCustomer_ProductMapping_ColIndex_Product = 5;
        const int pconst_grdCustomer_ProductMapping_ColIndex_CustomerProductCode = 6;
        const int pconst_grdCustomer_ProductMapping_ColIndex_CustomerProductName = 7;
        const int pconst_grdCustomer_ProductMapping_ColIndex_Remark = 8;
        const int pconst_grdCustomer_ProductMapping_ColIndex_Createdby = 9;
        const int pconst_grdCustomer_ProductMapping_ColIndex_CreationDate = 10;
        const int pconst_grdCustomer_ProductMapping_ColIndex_Modificationby = 11;
        const int pconst_grdCustomer_ProductMapping_ColIndex_ModificationDate = 12;





        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
           

         
                try
                {
                    DataSet SQL_MyDataSet_Detail_Information;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerProductMappingDetail"];

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomer_ProductMapping, (ViewState["CustomerProductMappingDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdCustomer_ProductMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomer_ProductMapping_ColIndex_ProductID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    string ProductCode = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductCode"].ToString();
                    string CustomerProductCode = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductCode"].ToString();

                    string ProductDesc = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product"].ToString();
                    string CustomerProductDesc = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductName"].ToString();

                    if (ProductCode == CustomerProductCode)
                    {
                        
                        ajxmngr.Alert("Customer Product Code Should not be same as Product Code ");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, i, pconst_grdCustomer_ProductMapping_CustomerProductCode, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (ProductDesc == CustomerProductDesc)
                        {
                           
                            ajxmngr.Alert("Customer Product Name Should not be same as Product Name");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, i, pconst_grdCustomer_ProductMapping_CustomerProductName, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                }

                
            }

            catch (Exception es)
                {
                    ajxmngr.Alert(es.Message);
                }
                finally
                {
                    objLogin_Information = null;
                }

            
                
           





            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion  
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                
                
                    if (varFromPageLoad == true)
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomer_ProductMapping);
                        ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["CustomerWiseProductDetailDetail_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else if (varFromClearScreen == true)
                    {
                        (ViewState["CustomerProductMappingDetail"] as DataSet).Tables[0].Rows.Clear();
                        Session["CustomerWiseProductDetailDetail_Orignal"] = (ViewState["CustomerProductMappingDetail"] as DataSet).Copy();
                    }
                    else
                    {
                    
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_WiseProductName_Information(Convert.ToInt32(ViewState["CustomerID"]),
                                                        Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                        {
                            ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                            Session["CustomerWiseProductDetailDetail_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                        }
                        else
                        {
                            ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                            Session["CustomerWiseProductDetailDetail_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                            ajxmngr.Alert("No Record Found.");
                        }
                    }
                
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {



                    BL_Common.Grid_Common_Function.Clear_Grid(grdCustomer_ProductMapping);
                    grdCustomer_ProductMapping.DataSource = (DataSet)ViewState["CustomerProductMappingDetail"];
                    grdCustomer_ProductMapping.DataBind();
                    Sql_MyDataSet = (DataSet)ViewState["CustomerProductMappingDetail"];
                    if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                    {
                        lblCreatedBy.Text = "";
                        lblModifyBy.Text = "";
                        lblCreationDate.Text = "";
                        lblModificationDate.Text = "";
                    }
                    else
                    {

                        lblCreatedBy.Text = Sql_MyDataSet.Tables[0].Rows[0]["Createdby"].ToString();
                        lblModifyBy.Text = Sql_MyDataSet.Tables[0].Rows[0]["ModifyBy"].ToString();
                        lblCreationDate.Text = Sql_MyDataSet.Tables[0].Rows[0]["CreationDate"].ToString();
                        lblModificationDate.Text = Sql_MyDataSet.Tables[0].Rows[0]["ModificationDate"].ToString();

                    }
                    if (((DataSet)ViewState["CustomerProductMappingDetail"] != null) && ((ViewState["CustomerProductMappingDetail"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["CustomerProductMappingDetail"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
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
                txtProductCode.Text = "";
                hdfProductID.Value = "";
                txtProduct.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdCustomer_ProductMapping);
                Set_Grid_Value_From_DataSet(false, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }
        #endregion 
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["CustomerID"] = 0;
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        hdfCustomerID.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Request.QueryString["Code"];
                        txtCustomer.Text = Request.QueryString["Description"];
                        Set_Grid_Value_From_DataSet(false, false);
                        
                    }
                    else
                    {
                         Set_Grid_Value_From_DataSet(true, false);
                      
                    }
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomer_ProductMapping, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception d)
                {
                    ajxmngr.Alert(d.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                try
                {
                   
                
                        varError_Number = objWS_ProductionPlanning.Save_PP_MCustomer_WiseProductName((ViewState["CustomerProductMappingDetail"] as DataSet), Convert.ToInt32(ViewState["CustomerID"]));
                    
                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        ajxmngr.Alert("Record saved successfully");
                        Set_Grid_Value_From_DataSet(false, false);
                    }
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }



       

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

      
        protected void grdCustomer_ProductMapping_PreRender(object source, EventArgs e)
        {
          
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCustomer_ProductMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomer_ProductMapping, (ViewState["CustomerProductMappingDetail"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Discount_Mapping], pconst_grdCustomer_ProductMapping_Edit, pconst_grdCustomer_ProductMapping_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdCustomer_ProductMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomer_ProductMapping.DataSource = (DataSet)ViewState["CustomerProductMappingDetail"];
            }
        }
        protected void grdCustomer_ProductMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomer_ProductMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomer_ProductMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomer_ProductMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox), (item[pconst_grdCustomer_ProductMapping_Remark].Controls[0] as TextBox));
            }
           
        }

        protected void grdCustomer_ProductMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                Session["CustomerWiseProductInformation"] = e;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdProductCode_TextChanged);

               

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomer_ProductMapping_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomer_ProductMapping.ID);

                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomer_ProductMapping_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomer_ProductMapping.ID);
            }
        }

        protected void grdCustomer_ProductMapping_ItemCommand(object source, GridCommandEventArgs e)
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
                        ViewState["CustomerProductMappingDetail"] = null;
                        ViewState["CustomerProductMappingDetail"] = (Session["CustomerWiseProductDetailDetail_Orignal"] as DataSet).Copy();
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
                            if (grdCustomer_ProductMapping.EditItems.Count != 0 || grdCustomer_ProductMapping.MasterTableView.IsItemInserted == true)
                            {
                                e.Canceled = true;
                            }
                        }
                    }

                    if (e.CommandName == RadGrid.CancelCommandName)
                    {
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerProductMappingDetail"];
                        ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                    }
            
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdCustomer_ProductMapping_ProductID)
                {
                    ajxmngr.Alert("Please Provide Product");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, varItemIndex, pconst_grdCustomer_ProductMapping_ProductCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, varItemIndex, pconst_grdCustomer_ProductMapping_ProductCode, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdCustomer_ProductMapping_ProductCode)
                {
                    ajxmngr.Alert("Please Provide Product Code");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, varItemIndex, pconst_grdCustomer_ProductMapping_ProductCode, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_ProductMapping_CustomerProductCode)
                {
                    ajxmngr.Alert("Please Provide  Product Customer Product Code");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, varItemIndex, pconst_grdCustomer_ProductMapping_CustomerProductCode, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_ProductMapping_CustomerProductName)
                {
                    ajxmngr.Alert("Please Provide  Customer Product Name");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductMapping, varItemIndex, pconst_grdCustomer_ProductMapping_CustomerProductName, false);
                }

              
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerProductMappingDetail"];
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
                            DataSet_Row[pconst_grdCustomer_ProductMapping_Delete] = false;
                            DataSet_Row[pconst_grdCustomer_ProductMapping_ProductMappingID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                            grdCustomer_ProductMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdCustomer_ProductMapping_Edit] = true;
                            ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                        }


                        //if (e.Canceled == false)
                        //{

                        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomer_ProductMapping.Items.Count + " );", true);
                        //}
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerProductMappingDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_ProductMapping_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_ProductMapping_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_ProductMapping_Delete].ToString()));
                    ViewState["CustomerProductMappingDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ss)
            {
                ajxmngr.Alert(ss.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void imgbtnProductCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCode_TextChanged(sender, e);
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct,
                txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value), txtProductCode.Text.Trim(), "", 0,
                0, false, 0, true);

            hdfProductID.Value = My_DataRow["ID"].ToString();
            txtProductCode.Text = My_DataRow["Code"].ToString();
            txtProduct.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
        }
        protected void txtgrdProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
            //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(),
            //    false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
            //    HttpUtility.UrlEncode(pconst_grdCustomer_ProductMapping_ProductCode.ToString()), out My_DataRow);

           
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer,
                  (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                  
                  HttpUtility.UrlEncode(pconst_grdCustomer_ProductMapping_ProductCode.ToString()), out My_DataRow,
                   (sender as TextBox).Text.ToString(), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), "0");

            string varMessage = "";
            new BL_Common.Form_Common_Method().Validate_Customerwise_Product(
                (sender as TextBox).Text.Trim(),
                Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                Convert.ToDateTime(BL_Common.Form_Common_Method.Get_Required_Date
                (Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)
                ), out varMessage, 0);
            if (varMessage != "")
            {
                (varGridEditableItem[pconst_grdCustomer_ProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomer_ProductMapping_CustomerProductCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomer_ProductMapping_CustomerProductName].Controls[0] as TextBox).Text = "";
                ViewState["ProductID"] = 0;
                ajxmngr.Alert(varMessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                return;
            }


            (varGridEditableItem[pconst_grdCustomer_ProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdCustomer_ProductMapping_CustomerProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomer_ProductMapping_CustomerProductName].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ProductID"] = 0;
            ViewState["ProductID"] = (varGridEditableItem[pconst_grdCustomer_ProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text;
            ViewState["SearchComponentButtonClicked"] = false;

            //string ProductCode = (varGridEditableItem[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text.Trim();
           

        }

     
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductID);
                                            varControlArrayList.Add(txtProductCode);
                                            varControlArrayList.Add(txtProduct);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfProductID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomer_ProductMapping.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["CustomerWiseProductInformation"];
                                                if (varSearchComponent[2].ToString() == pconst_grdCustomer_ProductMapping_ProductCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox);
                                                    varControlArrayList.Add(0);
                                                    varControlArrayList.Add("");
                                                    varControlArrayList.Add(0);
                                                    varControlArrayList.Add("");
                                                    varControlArrayList.Add(0);
                                                    varControlArrayList.Add(0);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text != "")
                                                    {


                                                        string varMessage = "";
                                                        new BL_Common.Form_Common_Method().Validate_Customerwise_Product(
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text.Trim(),
                                                            Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                                            Convert.ToDateTime(BL_Common.Form_Common_Method.Get_Required_Date
                                                            (Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)
                                                            ), out varMessage, 0);
                                                        if (varMessage != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_CustomerProductCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_CustomerProductName].Controls[0] as TextBox).Text = "";
                                                            ViewState["ProductID"] = 0;
                                                            ajxmngr.Alert(varMessage);
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                                            return;
                                                        }
                                                        else
                                                        {
                                                            ViewState["ProductID"] = 0;
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text;

                                                            string ProductCode = ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox).Text;
                                                            string ProductDescription = ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_Product].Controls[0] as TextBox).Text;
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_CustomerProductCode].Controls[0] as TextBox).Text = ProductCode;
                                                            ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_CustomerProductName].Controls[0] as TextBox).Text = ProductDescription;

                                                        }

                                                       

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_CustomerProductCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["CustomerWiseProductInformation"] = null;
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["CustomerWiseProductInformation"];
                    txtgrdProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductMapping_ProductCode].Controls[0] as TextBox), e);
                }


            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
               
                Set_Grid_Value_From_DataSet(false, false);
            }
            catch (Exception x)
            {
                ajxmngr.Alert(x.Message);
                throw;
            }
        }

    

      

      

    
    }
}
