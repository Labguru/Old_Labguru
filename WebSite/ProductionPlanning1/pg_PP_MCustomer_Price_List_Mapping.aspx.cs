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
    public partial class pg_PP_MCustomer_Price_List_Mapping : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const byte pconstDataSet_Table_PP_MCustomer_Price_List_Mapping = 0;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCustomerInformation_Edit = "Edit";
        const string pconst_grdCustomerInformation_Delete = "Delete";
        const string pconst_grdCustomerInformation_MappingID = "MappingID";
        const string pconst_grdCustomerInformation_ProductID = "ProductID#";
        const string pconst_grdCustomerInformation_ProductCode = "ProductCode";
        const string pconst_grdCustomerInformation_Product = "Product";
        const string pconst_grdCustomerInformation_ParentPriceListID = "ParentPriceListID#";
        const string pconst_grdCustomerInformation_PriceListCode = "PriceListCode";
        const string pconst_grdCustomerInformation_PriceList = "PriceList";
        const string pconst_grdCustomerInformation_Rate = "Rate";
        const string pconst_grdCustomerInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdCustomerInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdCustomerInformation_NewEffectiveFrom = "NewEffectiveFrom";
        const string pconst_grdCustomerInformation_Remarks = "Remarks";
        const string pconst_grdCustomerInformation_Createdby = "Createdby";
        const string pconst_grdCustomerInformation_CreationDate = "CreationDate";
        const string pconst_grdCustomerInformation_Modificationby = "Modificationby";
        const string pconst_grdCustomerInformation_ModificationDate = "ModificationDate";

        const int pconst_grdCustomerInformation_ColIndex_Edit = 0;
        const int pconst_grdCustomerInformation_ColIndex_Delete = 1;
        const int pconst_grdCustomerInformation_ColIndex_MappingID = 2;
        const int pconst_grdCustomerInformation_ColIndex_ProductID = 3;
        const int pconst_grdCustomerInformation_ColIndex_ProductCode = 4;
        const int pconst_grdCustomerInformation_ColIndex_Product = 5;
        const int pconst_grdCustomerInformation_ColIndex_ParentPriceListID = 6;
        const int pconst_grdCustomerInformation_ColIndex_PriceListCode = 7;
        const int pconst_grdCustomerInformation_ColIndex_PriceList = 8;
        const int pconst_grdCustomerInformation_ColIndex_Rate = 9;
        const int pconst_grdCustomerInformation_ColIndex_EffectiveFrom = 10;
        const int pconst_grdCustomerInformation_ColIndex_EffectiveTo = 11;
        const int pconst_grdCustomerInformation_ColIndex_NewEffectiveFrom = 12;
        const int pconst_grdCustomerInformation_ColIndex_Createdby = 13;
        const int pconst_grdCustomerInformation_ColIndex_CreationDate = 14;
        const int pconst_grdCustomerInformation_ColIndex_Modificationby = 15;
        const int pconst_grdCustomerInformation_ColIndex_ModificationDate = 16;

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Customer_Price_List_Mapping"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomerInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Customer_Price_List_Mapping"] as DataSet).Tables[0], pconst_grdCustomerInformation_ProductCode, pconst_grdCustomerInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomerInformation, (ViewState["Customer_Price_List_Mapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCustomerInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomerInformation_ColIndex_ProductID, pconst_grdCustomerInformation_ColIndex_EffectiveFrom) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                 

                DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                DateTime varEffectiveFrom = objLogin_Information.NullDate;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (BL_Common.Form_Common_Method.check_PP_mpricelist_IsFixed(Convert.ToInt32(0), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]), Convert.ToInt32(hdfCustomerID.Value), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString()), true) && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0)
                    {
                        ajxmngr.Alert("Record Already Exist For Selected Product, PriceList & Effective From, kindly Search The Record");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                        varOldEffectiveFrom = varEffectiveFrom;
                    varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() != "")
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() == "0" && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date)
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                            && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date
                            && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerInformation_Delete].ToString()) == false)
                    {
                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("MappingID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0 &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerInformation_Edit].ToString()) == true
                      )
                    {
                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerInformation_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {
                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, i, pconst_grdCustomerInformation_EffectiveFrom, true);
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
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerInformation);
                    ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MCustomer_Price_List_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["Customer_Price_List_Mapping"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_MCustomer_Price_List_Mapping_Original"] = (ViewState["Customer_Price_List_Mapping"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Customer_Search_Detail_Information(Convert.ToInt32(ViewState["CustomerID"]),
                                                    Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value),
                                                    Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), chkshowcurrent.Checked);

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_MCustomer_Price_List_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_MCustomer_Price_List_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdCustomerInformation);
                    grdCustomerInformation.DataSource = (DataSet)ViewState["Customer_Price_List_Mapping"];
                    grdCustomerInformation.DataBind();

                    if (((DataSet)ViewState["Customer_Price_List_Mapping"] != null) && ((ViewState["Customer_Price_List_Mapping"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["Customer_Price_List_Mapping"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                BL_Common.Grid_Common_Function.Clear_Grid(grdCustomerInformation);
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
                    ViewState["ParentPriceListID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;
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
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerInformation, null);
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
                    varError_Number = objWS_ProductionPlanning.Customer_Save_Detail_Information((ViewState["Customer_Price_List_Mapping"] as DataSet), Convert.ToInt32(ViewState["CustomerID"]));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
        protected void grdCustomerInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomerInformation, (ViewState["Customer_Price_List_Mapping"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Price_List_Mapping], pconst_grdCustomerInformation_Edit, pconst_grdCustomerInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdCustomerInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerInformation.DataSource = (DataSet)ViewState["Customer_Price_List_Mapping"];
            }
        }
        protected void grdCustomerInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdCustomerInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCustomerInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerInformation_PriceList].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCustomerInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerInformation_Rate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox), (item[pconst_grdCustomerInformation_Remarks].Controls[0] as TextBox));
            }
        }

        protected void grdCustomerInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["EmployeeInformation"] = e;
                ((e.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerInformation.ID);
            }
        }

        protected void grdCustomerInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdCustomerInformation.Items[e.Item.ItemIndex][pconst_grdCustomerInformation_MappingID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCustomerInformation.Items[e.Item.ItemIndex][pconst_grdCustomerInformation_MappingID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    return;
                }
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
                ViewState["Customer_Price_List_Mapping"] = null;
                ViewState["Customer_Price_List_Mapping"] = (Session["PP_MCustomer_Price_List_Mapping_Original"] as DataSet).Copy();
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
                    if (grdCustomerInformation.EditItems.Count != 0 || grdCustomerInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Customer_Price_List_Mapping"];
                ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdCustomerInformation_ParentPriceListID)
                {
                    ajxmngr.Alert("Please select PriceList");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, varItemIndex, pconst_grdCustomerInformation_PriceList, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, varItemIndex, pconst_grdCustomerInformation_PriceListCode, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdCustomerInformation_ProductID)
                {
                    ajxmngr.Alert("Please Provide Product");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, varItemIndex, pconst_grdCustomerInformation_ProductCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, varItemIndex, pconst_grdCustomerInformation_ProductCode, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdCustomerInformation_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide Effective From Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerInformation, varItemIndex, pconst_grdCustomerInformation_EffectiveFrom, false);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Customer_Price_List_Mapping"];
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
                                DataSet_Row[pconst_grdCustomerInformation_Delete] = false;

                                if (BL_Common.Form_Common_Method.check_PP_mpricelist_IsFixed(Convert.ToInt32(0), Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdCustomerInformation_ColIndex_ProductID]), Convert.ToInt32(hdfCustomerID.Value), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdCustomerInformation_ColIndex_EffectiveFrom]), true))
                                {
                                    e.Canceled = true;
                                    ajxmngr.Alert("Record Already Exist For Selected Product, PriceList & Effective From, kindly Search The Record");
                                    ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                                    return;
                                }
                                DataSet_Row[pconst_grdCustomerInformation_MappingID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (BL_Common.Form_Common_Method.check_PP_mpricelist_IsFixed(Convert.ToInt32(0), Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdCustomerInformation_ColIndex_ProductID]), Convert.ToInt32(hdfCustomerID.Value), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdCustomerInformation_ColIndex_EffectiveFrom]), true))
                                {
                                    e.Canceled = true;
                                    ajxmngr.Alert("Record Already Exist For Selected Product, PriceList & Effective From, kindly Search The Record");
                                    ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                                    return;
                                }
                                DataSet_Row[pconst_grdCustomerInformation_Edit] = true;
                                ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomerInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Customer_Price_List_Mapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomerInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomerInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomerInformation_Delete].ToString()));
                    ViewState["Customer_Price_List_Mapping"] = SQL_MyDataSet_Detail_Information;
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
                                    {
                                        if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductID);
                                            varControlArrayList.Add(txtProductCode);
                                            varControlArrayList.Add(txtProduct);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfProductID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomerInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerInformation_ProductCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_Product].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox).Text != "")
                                                    {
                                                        ViewState["ProductID"] = 0;
                                                        ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["EmployeeInformation"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_BulkMapping:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomerInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerInformation_PriceListCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ParentPriceListID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceList].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_Rate].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    Session["EmployeeInformation"] = null;
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ParentPriceListID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_EffectiveFrom].Controls[0] as RadDatePicker));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceList].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["EmployeeInformation"] = null;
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                    txtgrdProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                    txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if ((varGridEditableItem[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "" || (varGridEditableItem[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "0")
            {
                ajxmngr.Alert("Please select Product");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox));
                return;
            }

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                   (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_BulkMapping, (sender as TextBox).Text.ToString(), false,
                   Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerInformation_PriceListCode.ToString()), out My_DataRow, ViewState["ProductID"]);

            (varGridEditableItem[pconst_grdCustomerInformation_ParentPriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdCustomerInformation_Rate].Controls[0] as TextBox).Text = My_DataRow["Rate"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdCustomerInformation_ParentPriceListID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerInformation_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox));
            }
        }

        protected void txtgrdProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(),
                false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdCustomerInformation_ProductCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ProductID"] = 0;
            ViewState["ProductID"] = (varGridEditableItem[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdCustomerInformation_ProductID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdCustomerInformation_ParentPriceListID].Controls[0] as RadNumericTextBox).Value = 0;
                (varGridEditableItem[pconst_grdCustomerInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerInformation_PriceList].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCustomerInformation_Rate].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerInformation_ProductCode].Controls[0] as TextBox));
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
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
