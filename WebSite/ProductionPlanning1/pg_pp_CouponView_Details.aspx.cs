using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_CouponView_Details : System.Web.UI.Page
    {
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCouponViewDetails_Edit = "Edit";
        const string pconst_grdCouponViewDetails_Delete = "Delete";
        const string pconst_grdCouponViewDetails_CreatedBy = "CreatedBy";
        const string pconst_grdCouponViewDetails_CreationDate = "CreationDate";
        const string pconst_grdCouponViewDetails_CouponNo = "CouponNo";
        const string pconst_grdCouponViewDetails_Status = "Status";
        const string pconst_grdCouponViewDetails_IsUsed = "IsUsed";
        const string pconst_grdCouponViewDetails_Remark = "Remark";
        const string pconst_grdCouponViewDetails_CouponDetailID = "CouponDetailID";
        const string pconst_grdCouponViewDetails_Modificationby = "Modificationby";
        const string pconst_grdCouponViewDetails_ModificationDate = "ModificationDate";

        const int pconst_grdCouponViewDetails_ColIndex_Edit = 0;
        const int pconst_grdCouponViewDetails_ColIndex_Delete = 1;
        const int pconst_grdCouponViewDetails_ColIndex_CreatedBy = 2;
        const int pconst_grdCouponViewDetails_ColIndex_CreationDate = 3;
        const int pconst_grdCouponViewDetails_ColIndex_CouponNo = 4;
        const int pconst_grdCouponViewDetails_ColIndex_Status = 5;
        const int pconst_grdCouponViewDetails_ColIndex_IsUsed = 6;
        const int pconst_grdCouponViewDetails_ColIndex_Remark = 7;
        const int pconst_grdCouponViewDetails_ColIndex_CouponDetailID = 8;
        const int pconst_grdCouponViewDetails_ColIndex_Modificationby = 9;
        const int pconst_grdCouponViewDetails_ColIndex_ModificationDate = 10;





        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["CouponID"] = Request.QueryString["CouponID"].ToString();
                    ViewState["CustomerID"] = Request.QueryString["CustomerID"].ToString();
                    string customername = Convert.ToString(Session["CustomerName"]);                    
                    string uppercustomername = customername.ToUpper();
                    lblScreenInformation.Text = "COUPON DETAIL OF CUSTOMER "  + uppercustomername;


                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dashboard_Coupon, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Operation_Button();
                                      

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds = new DataSet();
                    ds = objWS_ProductionPlanning.Show_PP_Dashboard_Coupon(Session, this.Page, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["CouponID"]), 1,false, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                    Session["PP_TCouponViewDetail_Detail_DataSet"] = ds;
                    grdCouponViewDetails.DataSource = Session["PP_TCouponViewDetail_Detail_DataSet"];
                    grdCouponViewDetails.DataBind();                   
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                    ViewState["Product_Edit_Row"] = true;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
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

            }
        }
        protected void grdCouponViewDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCouponViewDetails.DataSource = (Session["PP_TCouponViewDetail_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdCouponViewDetails_ItemCommand(object source, GridCommandEventArgs e)
        {

            if ((e.CommandName == RadGrid.DeleteCommandName) || (e.CommandName == RadGrid.EditCommandName))
            {

                if (grdCouponViewDetails.Items[e.Item.ItemIndex][pconst_grdCouponViewDetails_Status].Text == "" ||
                                  grdCouponViewDetails.Items[e.Item.ItemIndex][pconst_grdCouponViewDetails_Status].Text == pconst_grdBlankSpace ? false : Convert.ToBoolean(grdCouponViewDetails.Items[e.Item.ItemIndex][pconst_grdCouponViewDetails_Status].Text == "0" ? false : true)
                                  )

                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit not allowed because coupon has been applied on job entry");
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
                Session["PP_TCouponViewDetail_Detail_DataSet"] = null;
                Session["PP_TCouponViewDetail_Detail_DataSet"] = (Session["PP_TCouponViewDetail_Detail_DataSet"] as DataSet).Copy();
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
                        grdCouponViewDetails.Rebind();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdCouponViewDetails.EditItems.Count != 0) || (grdCouponViewDetails.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        protected void grdCouponViewDetails_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCouponViewDetails.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCouponViewDetails, (Session["PP_TCouponViewDetail_Detail_DataSet"] as DataSet).Tables[0], pconst_grdCouponViewDetails_Edit, pconst_grdCouponViewDetails_Delete, i);

                    if (grdCouponViewDetails.Items[i]["Remark"].Text == "Unused coupons CN created")
                    {
                        grdCouponViewDetails.Items[i]["Edit"].Enabled = false;
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TCouponViewDetail_Detail_DataSet"];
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
                    if (e.Canceled == false)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdCouponViewDetails_Delete] = false;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["PP_TCouponViewDetail_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdCouponViewDetails_Edit] = true;
                            Session["PP_TCouponViewDetail_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCouponViewDetails.Items.Count + " );", true);
                        ViewState["Detail_Info_Changed"] = true;
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TCouponViewDetail_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCouponViewDetails_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCouponViewDetails_Delete]);
                    Session["PP_TCouponViewDetail_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        protected void grdCouponViewDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCouponViewDetails, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCouponViewDetails, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdProductDetails_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdProductDetails_Product].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCouponViewDetails, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCouponViewDetails_IsUsed].Controls[0] as CheckBox), (item[pconst_grdCouponViewDetails_Remark].Controls[0] as TextBox));

            }            
        }




        protected void grdCouponViewDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdProductDetails_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProductDetails_ProductCode.ToString()), hdfSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProductDetails.ID);

            }
        }







        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        private void Set_Operation_Button()
        {
            try
            {
                // BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session["PP_TCouponViewDetail_Detail_DataSet"] != null)
                {
                    (Session["PP_TCouponViewDetail_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdCouponViewDetails.DataSource = (Session["PP_TCouponViewDetail_Detail_DataSet"] as DataSet).Tables[0];
                    grdCouponViewDetails.DataBind();

                    //grdCouponViewDetails.DataSource = "";
                    //grdCouponViewDetails.DataBind();
                }

                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    int varCouponID = 0;
                    int varCustomerID = 0;
                    //int varCouponDetailID = 0;
                    varCustomerID = Convert.ToInt32(ViewState["CustomerID"]);
                    varCouponID = Convert.ToInt32(ViewState["CouponID"]);
                    // varCouponDetailID = Convert.ToInt32(ViewState["CouponDetailID"]);
                    try
                    {
                        // if ((bool)ViewState["ScreenInEditMode"] == true)
                        // {

                        varError_Number = objWS_ProductionPlanning.Save_CouponViewDetail_Information_Update(varCouponID, varCustomerID, objLogin_Information.LoginUserID, (DataSet)Session["PP_TCouponViewDetail_Detail_DataSet"]);

                        //*** Screen wise changes for parameters                             

                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            //Search_Detail_InformationDetail(true);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            Set_Grid_Value_From_DataSet();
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
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountName);
                        }

                    }


                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {

                if ((grdCouponViewDetails.EditItems.Count != 0) || (grdCouponViewDetails.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCouponViewDetails);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdCouponViewDetails, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TCouponViewDetail_Detail_DataSet"] as DataSet).Tables[0], pconst_grdCouponViewDetails_ColIndex_CouponDetailID, pconst_grdCouponViewDetails_ColIndex_Delete, false, pconst_grdCouponViewDetails_ColIndex_CouponNo) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCouponViewDetails);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        private void Set_Grid_Value_From_DataSet()
        {

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.Show_PP_Dashboard_Coupon(Session, this.Page, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["CouponID"]), 1,false,0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                Session["PP_TCouponViewDetail_Detail_DataSet"] = ds;
                grdCouponViewDetails.DataSource = Session["PP_TCouponViewDetail_Detail_DataSet"];
                grdCouponViewDetails.DataBind();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }

        }



        protected void grdCouponViewDetails_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdCouponViewDetails.Rebind();
        }





    }
}
