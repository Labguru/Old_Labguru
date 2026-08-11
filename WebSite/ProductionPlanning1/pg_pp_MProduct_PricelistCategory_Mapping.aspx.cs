using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pp_MProduct_PricelistCategory_Mapping : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_grdProductPricelistCategoryMapping = 0;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        int pvarDataSet_RowCounter;
        const string pconst_grdProductPricelistCategoryMapping_Edit = "Edit";
        const string pconst_grdProductPricelistCategoryMapping_Delete = "Delete";
        const string pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID = "ProductPricelistcategoryID";
        const string pconst_grdProductPricelistCategoryMapping_PricelistCategoryID = "PricelistCategoryID#";
        const string pconst_grdProductPricelistCategoryMapping_JobDesignID = "JobDesignID#";
        const string pconst_grdProductPricelistCategoryMapping_Units = "Units#";
        const string pconst_grdProductPricelistCategoryMapping_Price = "Price";
        const string pconst_grdProductPricelistCategoryMapping_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdProductPricelistCategoryMapping_IsDefault = "IsDefault";
        const string pconst_grdProductPricelistCategoryMapping_Remarks = "Remark";
        const string pconst_grdProductPricelistCategoryMapping_CreatedBy = "CreatedBy";
        const string pconst_grdProductPricelistCategoryMapping_CreationDate = "CreationDate";
        const string pconst_grdProductPricelistCategoryMapping_ModifyBy = "ModifyBy";
        const string pconst_grdProductPricelistCategoryMapping_ModificationDate = "ModificationDate";

        const string pconst_grdProductPricelistCategoryMapping_UnitsFlat = "Units";


        ////*** Changes required grid column index constants
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_Edit = 0;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_Delete = 1;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_ProductPricelistcategoryID = 2;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_PricelistCategoryID = 3;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_JobDesignID = 4;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_Units = 5;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_Price = 6;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_OrganizationUnitID = 7;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_IsDefault = 8;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_Remarks = 9;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_CreatedBy = 10;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_CreationDate = 11;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_ModifyBy = 12;
        const int pconst_grdProductPricelistCategoryMapping_ColIndex_ModificationDate = 13;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_PricelistCategory_Mapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["StatusID"] = 0;
                    ViewState["ProductID"] = Request.QueryString["ProductID"].ToString();
                    ViewState["Code"] = Request.QueryString["Code"].ToString();
                    ViewState["Description"] = Request.QueryString["Description"].ToString();
                    Fill_Combo();
                    btnSearch_Click(null, null);
                    Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), false);
                    if (ViewState["StatusID"].ToString() == "0")
                    {
                        Set_Screen_Default_Information();
                        ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                    }
                    //Set_New_Operation_Button();
                    lblScreenInformation.Text = "PRODUCT PRICELIST CATEGORY FOR : " + (ViewState["Code"].ToString()).ToUpper() + " - " + (ViewState["Description"].ToString()).ToUpper();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Grid(int varProductID, int varProductPricelistCategory1ID, bool varPageload)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varPageload)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProductPricelistCategoryMapping);
                    ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information.Copy();
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Product_PriceList_Mapping_SearchDetail(varProductID, varProductPricelistCategory1ID);
                    grdProductPricelistCategoryMapping.DataSource = SQL_MyDataSet_Detail_Information;
                    grdProductPricelistCategoryMapping.DataBind();
                    ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MProductPriceListDetail_Compare"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MProductPriceListDetail_GridOriginal"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }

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
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.Product_PriceList_Mapping_Search(Convert.ToInt32(ViewState["ProductID"]), out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), Convert.ToInt32(cmbVersionno.SelectedValue == "" ? "0" : cmbVersionno.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), false, Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]));
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.Product_PriceList_Mapping_Search(Convert.ToInt32(ViewState["ProductID"]), out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), Convert.ToInt32(cmbVersionno.SelectedValue == "" ? "0" : cmbVersionno.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), false, Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]));
                }
                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                ViewState["PP_MProductPriceListCategory"] = Sql_MyDataSet;

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    Set_New_Operation_Button();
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ////if (Page.IsValid)
            ////{
            ////    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            ////    {
            ////        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            ////        int varError_Number = 0;
            ////        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            ////        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ////        int varProductID = 0;
            ////        varProductID = Convert.ToInt32(ViewState["ProductID"]);
            ////        try
            ////        {
            ////            varError_Number = objWS_ProductionPlanning.Save_Product_PricelstCategroy_Mapping_Insert(Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), Convert.ToInt32(cmbVersionno.SelectedValue == "" ? "0" : cmbVersionno.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate), txtRemarks.Text, (DataSet)ViewState["SQL_MyDataSet_Detail_Information_Grid"], varProductID, objLogin_Information.LoginUserID);

            ////            if (varError_Number == 0)
            ////            {
            ////                btnSearch_Click(null, null);
            ////                Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]));
            ////                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
            ////            }
            ////        }
            ////        catch
            ////        {
            ////            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
            ////        }
            ////        finally
            ////        {
            ////            objWS_ProductionPlanning = null;
            ////        }
            ////    }
            ////}


            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varProductPricelistCategory1ID = 0;
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varProductPricelistCategory1ID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activated:
                            {
                                Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Fail]["Description"].ToString());
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Deactivated:
                            {
                                Deactivate_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Versioned)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                                {
                                    Amend_Record(false);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                    }
                    ViewState["Detail_Info_Changed"] = false;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((grdProductPricelistCategoryMapping.EditItems.Count != 0) || (grdProductPricelistCategoryMapping.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductPricelistCategoryMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID, pconst_grdProductPricelistCategoryMapping_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductPricelistCategoryMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[i][pconst_grdProductPricelistCategoryMapping_UnitsFlat] =
                        String.Format("{0:N2}", Convert.ToDecimal((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[i][pconst_grdProductPricelistCategoryMapping_UnitsFlat]));
                    (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[i][pconst_grdProductPricelistCategoryMapping_Price] =
                                           String.Format("{0:N2}", Convert.ToDecimal((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[i][pconst_grdProductPricelistCategoryMapping_Price]));

                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Activated) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString()))
                {
                    if (Convert.ToDateTime(dtpEffectiveFrom.SelectedDate) < Convert.ToDateTime((ViewState["PP_MProductPriceListCategory"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]))
                    {
                        ajxmngr.Alert("Please Select Effective From Date.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProductPricelistCategoryMapping, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProductPricelistCategoryMapping_ColIndex_ProductPricelistcategoryID, pconst_grdProductPricelistCategoryMapping_ColIndex_Delete, false, pconst_grdProductPricelistCategoryMapping_ColIndex_PricelistCategoryID, pconst_grdProductPricelistCategoryMapping_ColIndex_JobDesignID, pconst_grdProductPricelistCategoryMapping_ColIndex_Units, pconst_grdProductPricelistCategoryMapping_ColIndex_Price) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductPricelistCategoryMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //bool varTrue = true;
                //if ((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count < 3)
                //{
                //    varTrue = false;
                //}
                //if ((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count >= 3)
                //{
                //    for (int i = 0; i < (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[i]["Isdefault"].ToString()))
                //        {
                //            varTrue = false;
                //        }
                //    }
                //}
                //if (varTrue)
                //{
                //    ajxmngr.Alert("Select Atleast Only One Default Value.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductPricelistCategoryMapping);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_DefaultValue(ajxmngr, (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdProductPricelistCategoryMapping_IsDefault, pconst_grdProductPricelistCategoryMapping_Delete, "", false, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductPricelistCategoryMapping);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #region Grid AttemptsDetailInfo


        protected void grdProductPricelistCategoryMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductPricelistCategoryMapping.DataSource = (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet);
            }
        }

        protected void grdProductPricelistCategoryMapping_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {

                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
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
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdProductPricelistCategoryMapping.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdProductPricelistCategoryMapping.EditItems.Count != 0 || grdProductPricelistCategoryMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information_Grid"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information_Grid"];
                ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdProductPricelistCategoryMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProductPricelistCategoryMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductPricelistCategoryMapping, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdProductPricelistCategoryMapping_Price].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdProductPricelistCategoryMapping_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProductPricelistCategoryMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProductPricelistCategoryMapping_PricelistCategoryID].Controls[0] as RadComboBox), (item[pconst_grdProductPricelistCategoryMapping_Remarks].Controls[0] as TextBox));
            }
        }
        protected void grdProductPricelistCategoryMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProductPricelistCategoryMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProductPricelistCategoryMapping, (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProductPricelistCategoryMapping_Edit, pconst_grdProductPricelistCategoryMapping_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdProductPricelistCategoryMapping_JobDesignID)
                {
                    ajxmngr.Alert("Please Select Design.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProductPricelistCategoryMapping, varItemIndex, pconst_grdProductPricelistCategoryMapping_JobDesignID, false);
                }
                if (varColumnUniqueName == pconst_grdProductPricelistCategoryMapping_PricelistCategoryID)
                {
                    ajxmngr.Alert("Please Select Price list Category.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProductPricelistCategoryMapping, varItemIndex, pconst_grdProductPricelistCategoryMapping_PricelistCategoryID, false);
                }
                if (varColumnUniqueName == pconst_grdProductPricelistCategoryMapping_Units)
                {
                    ajxmngr.Alert("Please Provide Units.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProductPricelistCategoryMapping, varItemIndex, pconst_grdProductPricelistCategoryMapping_Units, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information_Grid"];
                    ViewState["PP_MProductPriceListDetail_Compare"] = (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdProductPricelistCategoryMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdProductPricelistCategoryMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdProductPricelistCategoryMapping.ID)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                    DataSet_Row[pconst_grdProductPricelistCategoryMapping_Delete] = false;
                                    DataSet_Row[pconst_grdProductPricelistCategoryMapping_Edit] = false;
                                    DataSet_Row[pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                                grdProductPricelistCategoryMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if ((ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[0][pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID].ToString() != "0")
                                {
                                    if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                    {
                                        DataSet_Row[pconst_grdProductPricelistCategoryMapping_Edit] = true;
                                        ViewState["Detail_Info_Changed"] = true;
                                    }
                                    else
                                    {
                                        DataSet_Row[pconst_grdProductPricelistCategoryMapping_Edit] = false;
                                        ViewState["Detail_Info_Changed"] = false;
                                    }
                                }

                                if (e.Item.OwnerGridID == grdProductPricelistCategoryMapping.ID)
                                {
                                    DataSet_Row[pconst_grdProductPricelistCategoryMapping_Edit] = true;
                                }
                                ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProductPricelistCategoryMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SQL_MyDataSet_Detail_Information_Grid"];
                    if (e.Item.OwnerGridID == grdProductPricelistCategoryMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Delete].ToString()));
                    }
                    ViewState["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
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
        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductPricelistCategoryMapping_Row"];
                }
            }
        }
        protected void grdProductPricelistCategoryMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProductPricelistCategoryMapping_Row"] = e;
            }
        }
        protected void dsPricelistCategory_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPricelistCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceListCategory);
        }
        protected void dsJobDesign_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsJobDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign);
        }
        protected void dsOrganizationUnit_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info, objLogin_Information.OrganizationLanguageID,
                 objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
        }
        protected void cmbStatus_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (e.OldValue == ((byte)BL_Common.Common.Enum_Common_Status.Activated).ToString() && e.Value == ((byte)BL_Common.Common.Enum_Common_Status.Versioned).ToString())
            {
                dtpEffectiveFrom.SelectedDate = null;
            }
        }
        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["PP_MProductPriceListCategory"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), false);
                Set_New_Operation_Button();
            }
            else
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for parameter

                    SearchResult = objWS_ProductionPlanning.Product_PriceList_Mapping_Search(Convert.ToInt32(ViewState["ProductID"]), out Sql_MyDataSet, out SQL_MyDataAdapter, 0, Convert.ToInt32(cmbVersionno.SelectedValue == "" ? "0" : cmbVersionno.SelectedValue), objLogin_Information.NullDate, objLogin_Information.NullDate, true, 0);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), false);
                        Set_New_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[0].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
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
        }
        private void Set_Version_Combo(byte varVersionno)
        {
            cmbVersionno.Items.Clear();
            for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
            {
                if (varVersionno == 0)
                {
                    cmbVersionno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbVersionno.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersionno.SelectedValue;
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_New_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                //*** Screen wise changes
                txtRemarks.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";
                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveTo.SelectedDate = null;
                hdfParentPriceList.Value = "";
                ViewState["ProductPricelistCategory1ID"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["GetDetail_SearchCriteria"] = false;

                //Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), true);

                hdfSearchComponent.Value = "";
                //Grid New Code                
                ViewState["Detail_Info_Changed"] = false;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_MProduct_PricelistCategory_Mapping_DataAdapter"] = null;
                ViewState["PP_MProductPriceListCategory"] = null;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varProductPricelistCategory1ID = 0;
                    string varCode = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Fail]["Description"].ToString());
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varProductPricelistCategory1ID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Sucessful]["Description"].ToString() + varCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Fail]["Description"].ToString());
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Fail]["Description"].ToString());
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                                }
                            }
                            break;
                    }
                    ViewState["Detail_Info_Changed"] = false;
                }
            }
        }
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_PricelistCategory_Mapping), objLogin_Information.LoginLanguageID, true);
        }
        //private void Set_New_Operation_Button()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    if ((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count == 0)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
        //        btnSave.Enabled = false;
        //        btnSaveAndAuthorize.Enabled = false;
        //        btnClear.Enabled = false;
        //    }
        //    else
        //    {
        //        if ((bool)ViewState["ScreenInEditMode"] == true)
        //        {
        //            //btnSearch.Enabled = false;
        //            btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
        //            btnSave.Enabled = true;
        //            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Fresh)
        //            {
        //                foreach (RadComboBoxItem itm in cmbStatus.Items)
        //                {
        //                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
        //                    {
        //                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
        //                    {
        //                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
        //                    {
        //                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Cancel]["Hasprivilege"]);
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                }
        //            }
        //            else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
        //            {
        //                foreach (RadComboBoxItem itm in cmbStatus.Items)
        //                {
        //                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
        //                    {
        //                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Deactivate]["Hasprivilege"]);
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
        //                    {
        //                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Version]["Hasprivilege"]);
        //                    }
        //                }
        //            }
        //            else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Canceled)
        //            {
        //                foreach (RadComboBoxItem itm in cmbStatus.Items)
        //                {
        //                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                }
        //            }
        //            else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Deactivated)
        //            {
        //                foreach (RadComboBoxItem itm in cmbStatus.Items)
        //                {
        //                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
        //                    {
        //                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
        //                    {
        //                        itm.Enabled = false;
        //                    }
        //                }
        //            }
        //        }
        //        else
        //        {
        //            foreach (RadComboBoxItem itm in cmbStatus.Items)
        //            {
        //                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
        //                {
        //                    itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
        //                }
        //                else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
        //                {
        //                    itm.Enabled = false;
        //                }
        //                else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
        //                {
        //                    itm.Enabled = false;
        //                }
        //                else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
        //                {
        //                    itm.Enabled = false;
        //                }
        //                else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
        //                {
        //                    itm.Enabled = false;
        //                }
        //            }

        //            btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
        //            btnSave.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
        //            //btnSearch.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Search]["Hasprivilege"]);

        //        }
        //    }
        //    Set_Navigate_Button();
        //}
        protected void Set_Navigate_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PP_MProductPriceListCategory"] == null ? null : (ViewState["PP_MProductPriceListCategory"] as DataSet).Tables[0]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            dtpEffectiveFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }
        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["ProductPricelistCategory1ID"] = Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["ProductPricelistCategory1ID"].ToString();
                txtRemarks.Text = Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["Versionno"].ToString();
                dtpEffectiveFrom.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                ViewState["ScreenInEditMode"] = true;
                if (Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveTo"] == DBNull.Value || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveTo"]) == objLogin_Information.NullDate)
                {
                    dtpEffectiveTo.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveTo.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
                }
                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                //Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]));
                //Grid New Code      
                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                }
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }
        protected int Amend_Record(bool varFromAuthorized)
        {
            int varProductPricelistCategory1ID = 0;
            int varError_Number = 0;
            //varProductPricelistCategory1ID = Convert.ToInt32(ViewState["ProductPricelistCategory1ID"].ToString());
            try
            {
                if ((bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, false, out varProductPricelistCategory1ID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["ProductPricelistCategory1ID"] = varProductPricelistCategory1ID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((ViewState["PP_MProductPriceListCategory"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_VersionSuccessfull]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_New_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_New_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {

            }
            return varError_Number;

        }

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
            (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID]))
            || (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)]))
            || (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)]) != Convert.ToDecimal((ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdProductPricelistCategoryMapping_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_Price]) != Convert.ToDecimal((ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Price]))
            || (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_OrganizationUnitID]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_OrganizationUnitID]))
           // || (DataSet_Row[pconst_grdProductPricelistCategoryMapping_Remarks] != (ViewState["PP_MProductPriceListDetail_Compare"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Remarks])
                )
            {
                //Comparing with Grid Original
                if (
                   (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_ProductPricelistcategoryID]))
                   || (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Remove(pconst_grdProductPricelistCategoryMapping_PricelistCategoryID.Length - 1)]))
                   || (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_JobDesignID.Remove(pconst_grdProductPricelistCategoryMapping_JobDesignID.Length - 1)]))
                   || (Convert.ToDecimal(DataSet_Row[pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)]) != Convert.ToDecimal((ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Units.Remove(pconst_grdProductPricelistCategoryMapping_Units.Length - 1)]))
                   || (Convert.ToDecimal(DataSet_Row[pconst_grdProductPricelistCategoryMapping_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdProductPricelistCategoryMapping_Price]) != Convert.ToDecimal((ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Price].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_Price]))
                   || (Convert.ToInt32(DataSet_Row[pconst_grdProductPricelistCategoryMapping_OrganizationUnitID]) != Convert.ToInt32((ViewState["PP_MProductPriceListDetail_GridOriginal"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductPricelistCategoryMapping_OrganizationUnitID]))
               
               )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_MProductPriceListCategory"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["ProductPricelistCategory1ID"] = ViewState["ProductPricelistCategory1ID"];
                Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["Versionno"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                if (dtpEffectiveTo.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = dtpEffectiveTo.SelectedDate;
                }

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MProductPriceListCategory"] = Sql_MyDataSet;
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

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varProductPricelistCategory1ID)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            varProductPricelistCategory1ID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int varProductID = 0;
            varProductID = Convert.ToInt32(ViewState["ProductID"]);
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_ProductionPlanning.Save_Product_PricelstCategroy_Mapping_Insert(Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), txtRemarks.Text, (DataSet)ViewState["SQL_MyDataSet_Detail_Information_Grid"], varProductID, objLogin_Information.LoginUserID, varFromAmendment, varFromAuthorized, out varProductPricelistCategory1ID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_New_Operation_Button();
                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["ProductPricelistCategory1ID"] = varProductPricelistCategory1ID;
                        btnSearch_Click(null, null);
                        Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), false);
                        lblMessage.Text = ("save records successfully");
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
            return varError_Number;
        }

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int varProductID = 0;
            varProductID = Convert.ToInt32(ViewState["ProductID"]);
            try
            {
                varError_Number = objWS_ProductionPlanning.PP_MPricelstCategroy_Mapping_Update(Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                   Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                   objLogin_Information.LoginUserID, txtRemarks.Text,
                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session] as DataSet)),
                   (ViewState["SQL_MyDataSet_Detail_Information_Grid"] as DataSet), varFromAuthorized, varProductID, Convert.ToInt32(cmbVersionno.SelectedValue == "" ? "0" : cmbVersionno.SelectedValue));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_New_Operation_Button();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                       
                        Set_Control_Value_From_DataSet((ViewState["PP_MProductPriceListCategory"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ProductID"]), Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), false);

                        Set_New_Operation_Button();
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        //Clear_Page_Control();
                        Set_New_Operation_Button();

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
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
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
            return varError_Number;
        }

        protected void Deactivate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_PricelistCategory_Mapping, Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated), false, null, null) == 0)
            {
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }
        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_PricelistCategory_Mapping, Convert.ToInt32(ViewState["ProductPricelistCategory1ID"]), Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), false, null, null) == 0)
            {
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        private void Set_New_Operation_Button()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
                btnSave.Enabled = true;
                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Fresh)
                {
                    foreach (RadComboBoxItem itm in cmbStatus.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Cancel]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }
                }
                else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                {
                    foreach (RadComboBoxItem itm in cmbStatus.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Deactivate]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Version]["Hasprivilege"]);
                        }
                    }
                }
                else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Canceled)
                {
                    foreach (RadComboBoxItem itm in cmbStatus.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }
                }
                else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Deactivated)
                {
                    foreach (RadComboBoxItem itm in cmbStatus.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }
                }
            }
            else
            {
                foreach (RadComboBoxItem itm in cmbStatus.Items)
                {
                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                    {
                        itm.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
                    }
                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                    {
                        itm.Enabled = false;
                    }
                }

                btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
                btnSave.Enabled = Convert.ToBoolean((ViewState["PP_MProduct_PricelistCategory_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
            }
            //Set_Navigate_Button();
        }
    }
}
