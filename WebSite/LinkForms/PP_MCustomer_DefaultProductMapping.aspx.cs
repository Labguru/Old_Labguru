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
    public partial class PP_MCustomer_DefaultProductMapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const byte pconstDataSet_Table_PP_MCustomer_Discount_Mapping = 0;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdMCustomer_DefaultProductMapping_Edit = "Edit";
        const string pconst_grdMCustomer_DefaultProductMapping_Delete = "Delete";
        const string pconst_grdMCustomer_DefaultProductMapping_DefaultProductMappingID = "DefaultProductMappingID";
        const string pconst_grdMCustomer_DefaultProductMapping_PurposeID = "PurposeID#";
        const string pconst_grdMCustomer_DefaultProductMapping_ProductID = "ProductID#";
        const string pconst_grdMCustomer_DefaultProductMapping_ProductCode = "ProductCode";
        const string pconst_grdMCustomer_DefaultProductMapping_Product = "Product";
        const string pconst_grdMCustomer_DefaultProductMapping_IsDeactive = "IsDeactive";
        //const string pconst_grdMCustomer_DefaultProductMapping_CustomerProductCode = "CustomerProductCode#";
        //const string pconst_grdMCustomer_DefaultProductMapping_CustomerProductName = "CustomerProductName#";
        const string pconst_grdMCustomer_DefaultProductMapping_Remark = "Remark";
        const string pconst_grdMCustomer_DefaultProductMapping_CreatedByID = "CreatedByID";
        const string pconst_grdMCustomer_DefaultProductMapping_Createdby = "Createdby";
        const string pconst_grdMCustomer_DefaultProductMapping_CreationDate = "CreationDate";
        const string pconst_grdMCustomer_DefaultProductMapping_ModifyByID = "ModifyByID";
        const string pconst_grdMCustomer_DefaultProductMapping_Modificationby = "Modificationby";
        const string pconst_grdMCustomer_DefaultProductMapping_ModificationDate = "ModificationDate";

        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_Edit = 0;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_Delete = 1;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_DefaultProductMappingID = 2;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_PurposeID = 3;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_ProductID = 4;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_ProductCode = 5;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_Product = 6;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_IsDeactive = 7;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_Remark = 8;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_CreatedByID = 9;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_Createdby = 10;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_CreationDate = 11;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_ModifyByID = 12;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_Modificationby = 13;
        const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_ModificationDate = 14;

        //const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_CustomerProductCode = 6;
        //const int pconst_grdMCustomer_DefaultProductMapping_ColIndex_CustomerProductName = 7;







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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DefaultProductMapping"];

                int count = SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
               .Count(row => row.Field<Boolean>("IsDeactive") == false);
                if(count>1)
                {
                    ajxmngr.Alert("Only One Product Allow To Active At a Time");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdMCustomer_DefaultProductMapping, (ViewState["DefaultProductMapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdMCustomer_DefaultProductMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdMCustomer_DefaultProductMapping_ColIndex_PurposeID, pconst_grdMCustomer_DefaultProductMapping_ColIndex_ProductID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMCustomer_DefaultProductMapping);
                        ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["DefaultProductMapping_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else if (varFromClearScreen == true)
                    {
                        (ViewState["DefaultProductMapping"] as DataSet).Tables[0].Rows.Clear();
                        Session["DefaultProductMapping_Orignal"] = (ViewState["DefaultProductMapping"] as DataSet).Copy();
                    }
                    else
                    {
                    
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_DefaultProductMapping(Convert.ToInt32(ViewState["CustomerID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                        {
                            ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
                            Session["DefaultProductMapping_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                        }
                        else
                        {
                            ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
                            Session["DefaultProductMapping_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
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



                    BL_Common.Grid_Common_Function.Clear_Grid(grdMCustomer_DefaultProductMapping);
                    grdMCustomer_DefaultProductMapping.DataSource = (DataSet)ViewState["DefaultProductMapping"];
                    grdMCustomer_DefaultProductMapping.DataBind();
                    Sql_MyDataSet = (DataSet)ViewState["DefaultProductMapping"];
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
                    if (((DataSet)ViewState["DefaultProductMapping"] != null) && ((ViewState["DefaultProductMapping"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["DefaultProductMapping"]).IsInitialized != false))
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
                
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdMCustomer_DefaultProductMapping);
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
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMCustomer_DefaultProductMapping);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMCustomer_DefaultProductMapping, null);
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
                   
                
                        varError_Number = objWS_ProductionPlanning.Save_PP_MCustomer_DefaultProductMapping((ViewState["DefaultProductMapping"] as DataSet), Convert.ToInt32(ViewState["CustomerID"]));
                    
                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        ajxmngr.Alert("Record saved successfully");
                        Set_Grid_Value_From_DataSet(false, false);
                    }
                    else
                    {
                        if ((varError_Number == BL_Common.Common.Const_Unique_Key_Violation) || (varError_Number == BL_Common.Common.Const_Primary_Key_Violation))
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

      
        protected void grdMCustomer_DefaultProductMapping_PreRender(object source, EventArgs e)
        {
          
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdMCustomer_DefaultProductMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdMCustomer_DefaultProductMapping, (ViewState["DefaultProductMapping"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Discount_Mapping], pconst_grdMCustomer_DefaultProductMapping_Edit, pconst_grdMCustomer_DefaultProductMapping_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdMCustomer_DefaultProductMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMCustomer_DefaultProductMapping.DataSource = (DataSet)ViewState["DefaultProductMapping"];
            }
        }
        protected void grdMCustomer_DefaultProductMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMCustomer_DefaultProductMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMCustomer_DefaultProductMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdMCustomer_DefaultProductMapping_Product].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdMCustomer_DefaultProductMapping_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdMCustomer_DefaultProductMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox), (item[pconst_grdMCustomer_DefaultProductMapping_Remark].Controls[0] as TextBox));
            }
           
        }

        protected void grdMCustomer_DefaultProductMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                Session["grdDefaultProductMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdProductCode_TextChanged);

               

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdMCustomer_DefaultProductMapping_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdMCustomer_DefaultProductMapping.ID);

                //((e.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdMCustomer_DefaultProductMapping_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdMCustomer_DefaultProductMapping.ID);
            }
        }

        protected void grdMCustomer_DefaultProductMapping_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (e.CommandName == RadGrid.DeleteCommandName && Convert.ToInt32(grdMCustomer_DefaultProductMapping.Items[e.Item.ItemIndex][pconst_grdMCustomer_DefaultProductMapping_DefaultProductMappingID].Text == "" ? "0" : grdMCustomer_DefaultProductMapping.Items[e.Item.ItemIndex][pconst_grdMCustomer_DefaultProductMapping_DefaultProductMappingID].Text) != 0
               )
            {

                ajxmngr.Alert("Delete Not allowed");
                e.Canceled = true;
                return;
            }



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
                        ViewState["DefaultProductMapping"] = null;
                        ViewState["DefaultProductMapping"] = (Session["CustomerWiseProductDetailDetail_Orignal"] as DataSet).Copy();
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
                            if (grdMCustomer_DefaultProductMapping.EditItems.Count != 0 || grdMCustomer_DefaultProductMapping.MasterTableView.IsItemInserted == true)
                            {
                                e.Canceled = true;
                            }
                        }
                    }

                    if (e.CommandName == RadGrid.CancelCommandName)
                    {
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DefaultProductMapping"];
                        ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
                    }
            
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdMCustomer_DefaultProductMapping_PurposeID)
                {
                    ajxmngr.Alert("Please Provide Purpose");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMCustomer_DefaultProductMapping, varItemIndex, pconst_grdMCustomer_DefaultProductMapping_PurposeID, false);
                }


                if (varColumnUniqueName == pconst_grdMCustomer_DefaultProductMapping_ProductID)
                {
                    ajxmngr.Alert("Please Provide Product");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMCustomer_DefaultProductMapping, varItemIndex, pconst_grdMCustomer_DefaultProductMapping_ProductCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMCustomer_DefaultProductMapping, varItemIndex, pconst_grdMCustomer_DefaultProductMapping_ProductCode, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdMCustomer_DefaultProductMapping_ProductCode)
                {
                    ajxmngr.Alert("Please Provide Product Code");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMCustomer_DefaultProductMapping, varItemIndex, pconst_grdMCustomer_DefaultProductMapping_ProductCode, false);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DefaultProductMapping"];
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
                            DataSet_Row[pconst_grdMCustomer_DefaultProductMapping_Delete] = false;
                            DataSet_Row[pconst_grdMCustomer_DefaultProductMapping_DefaultProductMappingID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
                            grdMCustomer_DefaultProductMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdMCustomer_DefaultProductMapping_Edit] = true;
                            ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
                        }


                        //if (e.Canceled == false)
                        //{

                        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdMCustomer_DefaultProductMapping.Items.Count + " );", true);
                        //}
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DefaultProductMapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdMCustomer_DefaultProductMapping_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdMCustomer_DefaultProductMapping_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdMCustomer_DefaultProductMapping_Delete].ToString()));
                    ViewState["DefaultProductMapping"] = SQL_MyDataSet_Detail_Information;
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
      

   
        protected void txtgrdProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
            //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(),
            //    false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
            //    HttpUtility.UrlEncode(pconst_grdMCustomer_DefaultProductMapping_ProductCode.ToString()), out My_DataRow);

           
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer,
                  (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                  
                  HttpUtility.UrlEncode(pconst_grdMCustomer_DefaultProductMapping_ProductCode.ToString()), out My_DataRow,
                   (sender as TextBox).Text.ToString(), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), "0");

           


            (varGridEditableItem[pconst_grdMCustomer_DefaultProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdMCustomer_DefaultProductMapping_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            
            ViewState["ProductID"] = 0;
            ViewState["ProductID"] = (varGridEditableItem[pconst_grdMCustomer_DefaultProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text;
            ViewState["SearchComponentButtonClicked"] = false;

            //string ProductCode = (varGridEditableItem[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Text.Trim();
           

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
                                       
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdMCustomer_DefaultProductMapping.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDefaultProductMapping_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdMCustomer_DefaultProductMapping_ProductCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_Product].Controls[0] as TextBox);
                                                    varControlArrayList.Add(0);
                                                    varControlArrayList.Add("");
                                                    varControlArrayList.Add(0);
                                                    varControlArrayList.Add("");
                                                    varControlArrayList.Add(0);
                                                    varControlArrayList.Add(0);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Text != "")
                                                    {


                                                        string varMessage = "";
                                                        new BL_Common.Form_Common_Method().Validate_Customerwise_Product(
                                                            ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Text.Trim(),
                                                            Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                                            Convert.ToDateTime(BL_Common.Form_Common_Method.Get_Required_Date
                                                            (Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)
                                                            ), out varMessage, 0);
                                                        if (varMessage != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_Product].Controls[0] as TextBox).Text = "";
                                                            //((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_CustomerProductCode].Controls[0] as TextBox).Text = "";
                                                            //((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_CustomerProductName].Controls[0] as TextBox).Text = "";
                                                            ViewState["ProductID"] = 0;
                                                            ajxmngr.Alert(varMessage);
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMCustomer_DefaultProductMapping);
                                                            return;
                                                        }
                                                        else
                                                        {
                                                            ViewState["ProductID"] = 0;
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductID].Controls[0] as RadNumericTextBox).Text;

                                                            string ProductCode = ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox).Text;
                                                            string ProductDescription = ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_Product].Controls[0] as TextBox).Text;
                                                            //((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_CustomerProductCode].Controls[0] as TextBox).Text = ProductCode;
                                                            //((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_CustomerProductName].Controls[0] as TextBox).Text = ProductDescription;

                                                        }

                                                       

                                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_CustomerProductCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdDefaultProductMapping_Row"] = null;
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDefaultProductMapping_Row"];
                    txtgrdProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductCode].Controls[0] as TextBox), e);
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


        protected void dsPurpose_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDefaultProductMapping_Row"];
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPurpose, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Purpose);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdMCustomer_DefaultProductMapping_ProductID].Controls[0] as TextBox));
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInternalRedo_FromProcessID].Controls[0] as TextBox));
            }
        }





    }
}
