using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TApplyCoupons : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TComments = 0;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_grdTeethCouponDetail_Edit = "Edit";
        const string pconst_grdTeethCouponDetail_Delete = "Delete";
        const string pconst_grdTeethCouponDetail_AppliedCouponID = "AppliedCouponID";
        const string pconst_grdTeethCouponDetail_JobEntryID = "JobEntryID";
        const string pconst_grdTeethCouponDetail_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdTeethCouponDetail_JobEntryNo = "JobEntryNo";
        const string pconst_grdTeethCouponDetail_ProductID = "ProductID";
        const string pconst_grdTeethCouponDetail_ProductCode = "ProductCode";
        const string pconst_grdTeethCouponDetail_Product = "Product";
        const string pconst_grdTeethCouponDetail_JobDesignID = "JobDesignID";
        const string pconst_grdTeethCouponDetail_JobDesignCode = "JobDesignCode";
        const string pconst_grdTeethCouponDetail_JobDesign = "JobDesign";
        const string pconst_grdTeethCouponDetail_SelectedTeeth = "SelectedTeeth";
        const string pconst_grdTeethCouponDetail_CouponID = "CouponID";
        const string pconst_grdTeethCouponDetail_CouponDetailID = "CouponDetailID";
        const string pconst_grdTeethCouponDetail_Coupon = "Coupon";
        const string pconst_grdTeethCouponDetail_PerUnits = "PerUnits";
        const string pconst_grdTeethCouponDetail_Price = "Price";
        const string pconst_grdTeethCouponDetail_Discount = "Discount";
        const string pconst_grdTeethCouponDetail_FlatAmount = "FlatAmount";
        const string pconst_grdTeethCouponDetail_Rate = "Rate";
        const string pconst_grdTeethCouponDetail_Remark = "Remark";
        const string pconst_grdTeethCouponDetail_Createdby = "Createdby";
        const string pconst_grdTeethCouponDetail_CreationDate = "CreationDate";
        const string pconst_grdTeethCouponDetail_ModifyBy = "ModifyBy";
        const string pconst_grdTeethCouponDetail_ModificationDate = "ModificationDate";
        const string pconst_grdTeethCouponDetail_TypeID = "TypeID";
        const string pconst_grdTeethCouponDetail_OldCoupon = "OldCoupon";

        const int pconst_grdTeethCouponDetail_ColIndex_Edit = 0;
        const int pconst_grdTeethCouponDetail_ColIndex_Delete = 1;
        const int pconst_grdTeethCouponDetail_ColIndex_AppliedCouponID = 2;
        const int pconst_grdTeethCouponDetail_ColIndex_AppliedCoupon = 3;
        const int pconst_grdTeethCouponDetail_ColIndex_JobEntryID = 4;
        const int pconst_grdTeethCouponDetail_ColIndex_JobEntryReferenceID = 5;
        const int pconst_grdTeethCouponDetail_ColIndex_JobEntryNo = 6;
        const int pconst_grdTeethCouponDetail_ColIndex_ProductID = 7;
        const int pconst_grdTeethCouponDetail_ColIndex_ProductCode = 8;
        const int pconst_grdTeethCouponDetail_ColIndex_Product = 9;
        const int pconst_grdTeethCouponDetail_ColIndex_JobDesignID = 10;
        const int pconst_grdTeethCouponDetail_ColIndex_JobDesignCode = 11;
        const int pconst_grdTeethCouponDetail_ColIndex_JobDesign = 12;
        const int pconst_grdTeethCouponDetail_ColIndex_SelectedTeeth = 13;
        const int pconst_grdTeethCouponDetail_ColIndex_CouponID = 14;
        const int pconst_grdTeethCouponDetail_ColIndex_CouponDetailID = 15;
        const int pconst_grdTeethCouponDetail_ColIndex_Coupon = 16;
        const int pconst_grdTeethCouponDetail_ColIndex_PerUnits = 17;
        const int pconst_grdTeethCouponDetail_ColIndex_Price = 19;
        const int pconst_grdTeethCouponDetail_ColIndex_Discount = 20;
        const int pconst_grdTeethCouponDetail_ColIndex_FlatAmount = 21;
        const int pconst_grdTeethCouponDetail_ColIndex_Rate = 22;
        const int pconst_grdTeethCouponDetail_ColIndex_Remark = 23;
        const int pconst_grdTeethCouponDetail_ColIndex_Createdby = 24;
        const int pconst_grdTeethCouponDetail_ColIndex_CreationDate = 25;
        const int pconst_grdTeethCouponDetail_ColIndex_ModifyBy = 26;
        const int pconst_grdTeethCouponDetail_ColIndex_ModificationDate = 27;
        const int pconst_grdTeethCouponDetail_ColIndex_TypeID = 28;
        const int pconst_grdTeethCouponDetail_ColIndex_OldCoupon = 29;

        // int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_TJobEntry_AppliedCoupons = 0;
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                Session["PP_TAppliedCoupons_DataAdapter"] = null;
                Session["PP_TApplyCoupon_Detail"] = null;
                ViewState["OrganizationUnitID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["CommentID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(Session["PP_TApplyCoupon_Detail"]);
            //string varMessage = "";

            try
            {
                //if ((grdTeethCouponDetail.EditItems.Count != 0) || (grdTeethCouponDetail.MasterTableView.IsItemInserted == true))
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                //    grdTeethCouponDetail.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                DataRow[] foundRows;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString() != "")
                    {
                        foundRows = SQL_MyDataSet_Detail_Information.Tables[0].Select("Coupon='" + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Coupon"].ToString() + "'");

                        int PerUnits = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerUnits"].ToString());

                        if (foundRows.Length > PerUnits)
                        {
                            ajxmngr.Alert("Single Coupon Can Not Be Used Mulptiple Times More Than " + "Coupon Per Units " + "against a Customer-Product Pair");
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


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString()); ;
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(
                //int varReferenceID,
                bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(
                    //varReferenceID,
                    varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdTeethCouponDetail.DataSource = (DataSet)Session["PP_TApplyCoupon_Detail"];
                    grdTeethCouponDetail.VirtualItemCount = (Session["PP_TApplyCoupon_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdTeethCouponDetail.CurrentPageIndex = 0;
                    grdTeethCouponDetail.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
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
                //int varReferenceID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTeethCouponDetail);
                    Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_TApplyCoupon_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_AppliedCoupons_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_AppliedCoupons,
                    objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["JobEntryID"]),
                    Convert.ToInt32(ViewState["JobEntryReferenceID"]), Convert.ToInt32(cmbProduct.SelectedValue), 0, "", out SQL_MyDataAdapter);

                    Session["PP_TAppliedCoupons_DataAdapter"] = SQL_MyDataAdapter;
                    Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TApplyCoupon_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TApplyCoupon_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdTeethCouponDetail_Delete] = false;
                                DataSet_Row[pconst_grdTeethCouponDetail_AppliedCouponID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Add(DataSet_Row);

                                Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdTeethCouponDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdTeethCouponDetail_Edit] = true;
                                DataSet_Row[pconst_grdTeethCouponDetail_AppliedCouponID] = 0;
                                Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTeethCouponDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TApplyCoupon_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdTeethCouponDetail.CurrentPageIndex * grdTeethCouponDetail.PageSize) + e.Item.ItemIndex][pconst_grdTeethCouponDetail_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdTeethCouponDetail.CurrentPageIndex * grdTeethCouponDetail.PageSize) + e.Item.ItemIndex][pconst_grdTeethCouponDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdTeethCouponDetail.CurrentPageIndex * grdTeethCouponDetail.PageSize) + e.Item.ItemIndex][pconst_grdTeethCouponDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdTeethCouponDetail.CurrentPageIndex * grdTeethCouponDetail.PageSize) + e.Item.ItemIndex][pconst_grdTeethCouponDetail_Delete].ToString()));
                    Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information;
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

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdTeethCouponDetail_CouponDetailID)
                {
                    ajxmngr.Alert((ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTeethCouponDetail, varItemIndex, pconst_grdTeethCouponDetail_Coupon);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Comments_Dataset(int varJobEntryID, string varJobEntryNo)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TComments_DataSet"] as DataSet);
            try
            {
                int testold = Convert.ToInt32(ViewState["OldJobEntryReferenceID"]);
                int testnew = Convert.ToInt32(ViewState["NewJobEntryReferenceID"]);
                Session["PP_TComments_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Comments_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["CustomerID"] = Request.QueryString["CustomerID"];
                    ViewState["JobEntryID"] = Request.QueryString["JobEntryID"];
                    ViewState["JobEntryReferenceID"] = Request.QueryString["JobEntryReferenceID"];
                    ViewState["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"];
                    string varOrganizationUnitId = Request.QueryString["OrganizationUnitID"];
                    ViewState["Transactionnumber"] = Request.QueryString["Transactionnumber"];
                    ViewState["ProductID"] = "";
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_JobEntryProduct, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobEntryReferenceID"]));

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, hlnkHelp);
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(false);

                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_TApplyCoupon_Detail"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["PP_TComments_DataSet"];

                        //*** Screen wise changes for parameters                    
                        varError_Number = objWS_ProductionPlanning.PP_TJobEntry_AppliedCoupons_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_AppliedCoupons,
                        Convert.ToInt32(ViewState["JobEntryID"]),
                        Convert.ToInt32(ViewState["JobEntryReferenceID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID,
                        (Session["PP_TApplyCoupon_Detail"] as DataSet));
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(false);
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
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        //Search_Component
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void grdTeethCouponDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_TApplyCoupon_Detail"] = null;
                Session["PP_TApplyCoupon_Detail"] = (Session["PP_TApplyCoupon_Detail_Original"] as DataSet).Copy();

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
                    if ((grdTeethCouponDetail.EditItems.Count != 0) || (grdTeethCouponDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        protected void grdTeethCouponDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdTeethCouponDetail_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).TextChanged += new EventHandler(txtCouponCode_TextChanged);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox));
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_AppliedCoupons, ((e.Item as GridEditableItem)[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdTeethCouponDetail_Remark.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdTeethCouponDetail.ID);
            }
        }

        protected void txtCouponCode_TextChanged(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                string varCouponCode = (sender as TextBox).Text;
                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                int varTypeID = Convert.ToInt32((grdTeethCouponDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdTeethCouponDetail_TypeID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdTeethCouponDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdTeethCouponDetail_TypeID].Controls[0] as RadNumericTextBox).Text);

                if (varTypeID == 2 && varCouponCode == "")
                {
                    ajxmngr.Alert("Type of this coupon is flat charge can not remove and change.");
                    (sender as TextBox).Text = (grdTeethCouponDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdTeethCouponDetail_OldCoupon].Controls[0] as TextBox).Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    return;
                }

                if (varCouponCode != "")
                {
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Coupon_Search(Convert.ToInt32(ViewState["JobEntryID"]),
                    Convert.ToInt32(ViewState["JobEntryReferenceID"]),
                    Convert.ToInt32(ViewState["CustomerID"]),
                    Convert.ToInt32((grdTeethCouponDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdTeethCouponDetail_ProductID].Controls[0] as RadNumericTextBox).Text),
                    varCouponCode);

                    Session["PP_TJobEntry_AppluCoupons_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobEntry_AppluCoupons_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    if ((Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        if ((Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["Coupon"].ToString() != "")
                        {
                            (varGridEditableItem[pconst_grdTeethCouponDetail_CouponID].Controls[0] as RadNumericTextBox).Text = (Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["CouponID"].ToString();
                            (varGridEditableItem[pconst_grdTeethCouponDetail_CouponDetailID].Controls[0] as RadNumericTextBox).Text = (Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["CouponDetailID"].ToString();
                            (varGridEditableItem[pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).Text = (Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["PerUnits"].ToString();
                            (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).Text = (Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["Coupon"].ToString();
                            (varGridEditableItem[pconst_grdTeethCouponDetail_Discount].Controls[0] as RadNumericTextBox).Text = (Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["Discount"].ToString();
                            (varGridEditableItem[pconst_grdTeethCouponDetail_FlatAmount].Controls[0] as RadNumericTextBox).Text = (Session["PP_TJobEntry_AppluCoupons_DataSet"] as DataSet).Tables[0].Rows[0]["FlatAmount"].ToString();
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdTeethCouponDetail_CouponID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdTeethCouponDetail_CouponDetailID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdTeethCouponDetail_Discount].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdTeethCouponDetail_FlatAmount].Controls[0] as RadNumericTextBox).Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox));
                            ajxmngr.Alert("This Coupon Code is not applicable for given Customer and Product/ Coupon Code has expired/ Coupon Code is not available yet.");
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdTeethCouponDetail_CouponID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdTeethCouponDetail_CouponDetailID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdTeethCouponDetail_Discount].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdTeethCouponDetail_FlatAmount].Controls[0] as RadNumericTextBox).Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox));
                        ajxmngr.Alert("This Coupon Code is not applicable for given Customer and Product/ Coupon Code has expired/ Coupon Code is not available yet.");
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdTeethCouponDetail_CouponID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdTeethCouponDetail_CouponDetailID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdTeethCouponDetail_Discount].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdTeethCouponDetail_FlatAmount].Controls[0] as RadNumericTextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }

        protected void grdTeethCouponDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTeethCouponDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTeethCouponDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTeethCouponDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdTeethCouponDetail_Coupon].Controls[0] as RadDatePicker), (item[pconst_grdTeethCouponDetail_Remark].Controls[0] as TextBox));

            }

        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TApplyCoupon_Detail"];

                for (int i = 0; i < grdTeethCouponDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"] = true;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_CouponDetailID] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_CouponDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_CouponDetailID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_Coupon] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_Coupon].Controls[0] as TextBox).Text.Trim();
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_CouponID] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_CouponID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_CouponID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_PerUnits] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).Text.Trim() == "" ? "0" : (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_PerUnits].Controls[0] as TextBox).Text.Trim();
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_Remark] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_Remark].Controls[0] as TextBox).Text.Trim();
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_Discount] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_Discount].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_Discount].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_FlatAmount] = (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_FlatAmount].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdTeethCouponDetail.Items[i][pconst_grdTeethCouponDetail_FlatAmount].Controls[0] as RadNumericTextBox).Text;

                }

                Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information;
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


        protected void grdTeethCouponDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTeethCouponDetail.DataSource = (DataSet)Session["PP_TApplyCoupon_Detail"];
            }
        }

        protected void grdTeethCouponDetail_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdTeethCouponDetail.EditItems.Count != 0) || (grdTeethCouponDetail.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdTeethCouponDetail.Rebind();
        }

        protected void grdTeethCouponDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdTeethCouponDetail.Items.Count; i++)
                {
                    grdTeethCouponDetail.Items[i].Edit = true;
                    //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTeethCouponDetail, (Session["PP_TApplyCoupon_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TComments], pconst_grdTeethCouponDetail_Edit, pconst_grdTeethCouponDetail_Delete, i);
                }
                grdTeethCouponDetail.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_AppliedCoupons))
                {
                    //ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTeethCouponDetail_Row"];
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbProduct_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Value_From_DataSet(false);
        }

        protected void btnApplyCoupon_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                string varTransactionnumber = ViewState["Transactionnumber"].ToString();
                //*** Screen wise changes for parameters                    
                varError_Number = objWS_ProductionPlanning.JobEntry_ApplyCoupon(varTransactionnumber);
                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    Set_Grid_Value_From_DataSet(false);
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

        protected void btnRemoveCoupon_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information;

            try
            {
                if ((Session["PP_TApplyCoupon_Detail"] as DataSet).Tables[0].Rows.Count != 0 && Session["PP_TApplyCoupon_Detail"] != null)
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TApplyCoupon_Detail"];

                    for (int i = 0; i < grdTeethCouponDetail.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"] = true;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_CouponDetailID] = 0;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_Coupon] = "";
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_CouponID] = 0;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_PerUnits] = 0;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_Remark] = "";
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_Discount] = 0;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTeethCouponDetail_FlatAmount] = 0;

                    }
                    Session["PP_TApplyCoupon_Detail"] = SQL_MyDataSet_Detail_Information;

                    string varTransactionnumber = ViewState["Transactionnumber"].ToString();
                    //*** Screen wise changes for parameters                    
                    varError_Number = objWS_ProductionPlanning.PP_TJobEntry_AppliedCoupons_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_AppliedCoupons,
                            Convert.ToInt32(ViewState["JobEntryID"]),
                            Convert.ToInt32(ViewState["JobEntryReferenceID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID,
                            (Session["PP_TApplyCoupon_Detail"] as DataSet));
                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }
    }
}
