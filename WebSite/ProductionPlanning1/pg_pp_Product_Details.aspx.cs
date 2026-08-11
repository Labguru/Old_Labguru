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
    public partial class pg_pp_Product_Details : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_ProductDetails = 0;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        int pvarDataSet_RowCounter;
        const string pconst_grdProductDetails_Edit = "Edit";
        const string pconst_grdProductDetails_Delete = "Delete";
        const string pconst_grdProductDetails_ProductID = "ProductID#";
        const string pconst_grdProductDetails_ProductCode = "ProductCode";
        const string pconst_grdProductDetails_Product = "Product";
        const string pconst_grdProductDetails_Remarks = "Remarks";
        const string pconst_grdProductDetails_ApplicableProductsID = "ApplicableProductsID";
        const string pconst_grdProductDetails_OldProductID = "OldProductID";
        const string pconst_grdProductDetails_CreatedBy = "CreatedBy";
        const string pconst_grdProductDetails_CreationDate = "CreationDate";

        ////*** Changes required grid column index constants
        const int pconst_grdProductDetails_ColIndex_Edit = 0;
        const int pconst_grdProductDetails_ColIndex_Delete = 1;
        const int pconst_grdProductDetails_ColIndex_ProductID = 2;
        const int pconst_grdProductDetails_ColIndex_ProductCode = 3;
        const int pconst_grdProductDetails_ColIndex_Product = 4;
        const int pconst_grdProductDetails_ColIndex_Remarks = 5;
        const int pconst_grdProductDetails_ColIndex_ApplicableProductsID = 6;
        const int pconst_grdProductDetails_ColIndex_OldProductID = 7;
        const int pconst_grdProductDetails_ColIndex_CreatedBy = 8;
        const int pconst_grdProductDetails_ColIndex_CreationDate = 9;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Clear();
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    ViewState["CouponID"] = Request.QueryString["CouponID"].ToString();
                    ViewState["CustomerID"] = Request.QueryString["CustomerID"].ToString();

                    //SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dashboard_Coupon, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    ViewState["PP_Product_Details"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    Fill_Combo();
                    Search_Detail_InformationDetail(true);
                    Set_Operation_Button();
                    //Search_Detail_Information(true);
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProductDetails);
                    //Session["BarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;
                    //grdProductDetails.DataSource = (DataSet)Session["BarcodeInformationDetails"];
                    //grdProductDetails.VirtualItemCount = (Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows.Count;
                    //grdProductDetails.Rebind();
                    //ViewState["grdBarcodeInformation_Edit_Row"] = true;
                    lnkbtnAddAdditionalInformation.Attributes.Add("OnClick", "Open_Coupon('" + Convert.ToInt32(ViewState["CouponID"]) + "')");
                    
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

        #region Search_Detail_InformationDetail //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_InformationDetail(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Product_Details_Search(Convert.ToInt32(ViewState["CouponID"]), Convert.ToInt32(ViewState["CustomerID"]));
                Session["PP_Product_Details_DataSet"] = SQL_MyDataSet_Detail_Information;
                Set_Control_Value_From_DataSet();
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = true;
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad1)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Product_Details_Search(Convert.ToInt32(ViewState["CouponID"]), Convert.ToInt32(ViewState["CustomerID"]));

                Set_Control_Value_From_DataSet();
                grdProductDetails.DataSource = SQL_MyDataSet_Detail_Information;
                grdProductDetails.DataBind();
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;

                ViewState["Set_Edit_Delete_Column"] = true;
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
        
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Grid()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Product_Details_SearchDetail(Convert.ToInt32(ViewState["CouponID"]), Convert.ToInt32(ViewState["CustomerID"]));

                grdProductDetails.DataSource = SQL_MyDataSet_Detail_Information;
                grdProductDetails.DataBind();
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;

                ViewState["Set_Edit_Delete_Column"] = true;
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
        
        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEvents, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.pp_MEvents, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0);

        }

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_JobDelivery(bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_InformationDetail(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProductDetails.DataSource = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    grdProductDetails.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                ViewState["CouponID"] = Request.QueryString["CouponID"].ToString();
                ViewState["CustomerID"] = Request.QueryString["CustomerID"].ToString();
                txtDiscountName.Text = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["DiscountName"].ToString();
                chkUsePercentage.Checked = Convert.ToBoolean((Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["UsePercentage"]);
                txtDiscountPercentage.Text = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["DiscountPercentage"].ToString();
                txtDiscountAmt.Text = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["DiscountAmt"].ToString();
                txtDiscountFlatCharge.Text = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["DiscountFlatCharge"].ToString();
                dtpStartdate.SelectedDate = Convert.ToDateTime((Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["StartDate"]);
                chkUsePercentage_Clicked(null,null);
                //if (Convert.ToDateTime(dtpEnddate.SelectedDate == null ? objLogin_Information.NullDate : dtpEnddate.SelectedDate) != objLogin_Information.NullDate)
                //{
                //    dtpEnddate.SelectedDate = Convert.ToDateTime((Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["EndDate"]);
                //}

                DateTime EndDate = Convert.ToDateTime((Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["EndDate"]);
                if (Convert.ToDateTime(EndDate == null ? objLogin_Information.NullDate : EndDate) != objLogin_Information.NullDate)
                {
                    dtpEnddate.SelectedDate = EndDate;
                }

                chkCouponRequired.Checked = Convert.ToBoolean((Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["CouponRequired"]);
                txtPreUnits.Text = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["PreUnits"].ToString();
                cmbDiscountName.SelectedValue = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["DiscountType"].ToString();
                cmbEvents.SelectedValue = (Session["PP_Product_Details_DataSet"] as DataSet).Tables[pconstDataSet_Table_ProductDetails].Rows[pvarDataSet_RowCounter]["Events"].ToString();
                Search_Detail_Information_Grid();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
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
                                        if (varSearchComponent_Grid[2] == grdProductDetails.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductDetails_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProductDetails_ProductCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductDetails_ProductID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductDetails_Product].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductDetails_Remarks].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdProductDetail_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:

                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }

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
                    varCustomerID = Convert.ToInt32(ViewState["CustomerID"]);
                    varCouponID = Convert.ToInt32(ViewState["CouponID"]);
                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {

                            varError_Number = objWS_ProductionPlanning.Save_Detail_Information_Update(varCustomerID, varCouponID, (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"],
                            objLogin_Information.LoginReferenceID, 0, objLogin_Information.ServerDate, objLogin_Information.LoginUserID,
                             objLogin_Information.LoginRoleTypeID, (Session["BarcodeInformationDetails"] as DataSet), txtDiscountName.Text, chkUsePercentage.Checked,
                             Convert.ToDecimal(txtDiscountAmt.Text == "" ? "0" : txtDiscountAmt.Text), Convert.ToDecimal(txtDiscountPercentage.Text == "" ? "0" : txtDiscountPercentage.Text),
                             Convert.ToDateTime(dtpStartdate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartdate.SelectedDate),
                            Convert.ToDateTime(dtpEnddate.SelectedDate == null ? objLogin_Information.NullDate : dtpEnddate.SelectedDate), chkCouponRequired.Checked,
                            Convert.ToInt32(txtPreUnits.Text), Convert.ToInt32(cmbDiscountName.SelectedValue), Convert.ToInt32(cmbEvents.SelectedValue == "" ? "0" : cmbEvents.SelectedValue), objLogin_Information.LoginOrganizationUnitID, Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text));

                            //*** Screen wise changes for parameters                             

                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                Search_Detail_InformationDetail(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountName);
                            }
                        }
                        else
                        {
                            varError_Number = objWS_ProductionPlanning.Product_Details_Insert(varCustomerID, varCouponID, (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"],
                            objLogin_Information.LoginReferenceID, 0, objLogin_Information.ServerDate, objLogin_Information.LoginUserID,
                             objLogin_Information.LoginRoleTypeID, (Session["BarcodeInformationDetails"] as DataSet), txtDiscountName.Text, chkUsePercentage.Checked,
                             Convert.ToDecimal(txtDiscountAmt.Text == "" ? "0" : txtDiscountAmt.Text), Convert.ToDecimal(txtDiscountPercentage.Text == "" ? "0" : txtDiscountPercentage.Text),
                             Convert.ToDateTime(dtpStartdate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartdate.SelectedDate),
                            Convert.ToDateTime(dtpEnddate.SelectedDate == null ? objLogin_Information.NullDate : dtpEnddate.SelectedDate), chkCouponRequired.Checked,
                            Convert.ToInt32(txtPreUnits.Text), Convert.ToInt32(cmbDiscountName.SelectedValue), Convert.ToInt32(cmbEvents.SelectedValue == "" ? "0" : cmbEvents.SelectedValue), objLogin_Information.LoginOrganizationUnitID, Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text));
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = "Record saved successfully.";
                                Search_Detail_InformationDetail(false);
                            }
                            //$$$ If insert into database is not sucessful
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
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                    }
                    catch(Exception ex)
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
                if (txtDiscountName.Text == "")
                {
                    ajxmngr.Alert("Please Provide Discount Name.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountName);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (chkUsePercentage.Checked == false && txtDiscountAmt.Text == "")
                //{
                //    ajxmngr.Alert("Please Provide Discount Amount.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (chkUsePercentage.Checked == true && txtDiscountPercentage.Text == "")
                //{
                //    ajxmngr.Alert("Please Provide Discount Percentage.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (txtPreUnits.Text == "")
                {
                    ajxmngr.Alert("Please Provide Pre Units.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreUnits);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((grdProductDetails.EditItems.Count != 0) || (grdProductDetails.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductDetails);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProductDetails, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProductDetails_ColIndex_ProductID, pconst_grdProductDetails_ColIndex_Delete, false, pconst_grdProductDetails_ColIndex_ProductCode) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductDetails);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkUsePercentage.Checked == true && txtDiscountPercentage.Text == "0" && txtDiscountFlatCharge.Text == "0")
                {
                    ajxmngr.Alert("Please Provide Either Discount Percentage  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == false && txtDiscountAmt.Text == "0" && txtDiscountFlatCharge.Text == "0")
                {
                    ajxmngr.Alert("Please Provide Either Discount Amount  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == true && txtDiscountPercentage.Text == "" && txtDiscountFlatCharge.Text == "")
                {
                    ajxmngr.Alert("Please Provide Either Discount Percentage  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == false && txtDiscountAmt.Text == "" && txtDiscountFlatCharge.Text == "")
                {
                    ajxmngr.Alert("Please Provide Either Discount Amount  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == true && Convert.ToDecimal(txtDiscountPercentage.Text == "" ? "0" : txtDiscountPercentage.Text) != 0 && Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text) != 0)
                {
                    txtDiscountPercentage.Text = "";
                    txtDiscountFlatCharge.Text = "";
                    ajxmngr.Alert("You Can  Either Enter Discount Percentage  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (chkUsePercentage.Checked == false && Convert.ToDecimal(txtDiscountAmt.Text == "" ? "0" : txtDiscountAmt.Text) != 0 && Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text) != 0)
                {
                    txtDiscountAmt.Text = "";
                    txtDiscountFlatCharge.Text = "";
                    ajxmngr.Alert("You Can Either Enter Discount Amount  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Grid AttemptsDetailInfo

        //protected void grdProductDetails_PreRender(object sender, EventArgs e)
        //{
        //    if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
        //    {
        //        for (int i = 0; i < grdProductDetails.Items.Count; i++)
        //        {
        //            BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProductDetails, (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], "Edit", "Delete", i);
        //        }
        //        ViewState["Set_Edit_Delete_Column"] = false;
        //    }
        //}

        protected void grdProductDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductDetails.DataSource = (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet);
            }
        }

        protected void grdProductDetails_ItemCommand(object source, GridCommandEventArgs e)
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
                        grdProductDetails.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdProductDetails.EditItems.Count != 0 || grdProductDetails.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdProductDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProductDetails, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductDetails, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdProductDetails_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdProductDetails_Product].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProductDetails, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox), (item[pconst_grdProductDetails_Remarks].Controls[0] as TextBox));

            }
        }
        protected void grdProductDetails_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProductDetails.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProductDetails, (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdProductDetails_Edit, pconst_grdProductDetails_Delete, i);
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
                if (varColumnUniqueName == pconst_grdProductDetails_ProductID)
                {
                    ajxmngr.Alert("Please Provide Product.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProductDetails, varItemIndex, pconst_grdProductDetails_ProductCode, false);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdProductDetails.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdProductDetails.ID)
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
                                if (e.Item.OwnerGridID == grdProductDetails.ID)
                                {
                                    DataSet_Row[pconst_grdProductDetails_Delete] = false;
                                    DataSet_Row[pconst_grdProductDetails_ApplicableProductsID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                                grdProductDetails.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdProductDetails.ID)
                                {
                                    DataSet_Row[pconst_grdProductDetails_Edit] = true;
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                            }
                           ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProductDetails.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    if (e.Item.OwnerGridID == grdProductDetails.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductDetails_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductDetails_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductDetails_Delete].ToString()));
                    }
                    Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductDetails);
            }

            //if ((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet) != null && (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count > 0)
            //{

            //}
        }
        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session["SQL_MyDataSet_Detail_Information_Grid"] != null)
                {
                    (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Clear();
                    grdProductDetails.DataSource = (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0];
                    grdProductDetails.DataBind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductDetails);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductDetails_Row"];
                    txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void grdProductDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdProductDetails_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProductDetails_ProductCode.ToString()), hdfSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProductDetails.ID);

            }
        }


        protected void chkUsePercentage_Clicked(object sender, EventArgs e)
        {
            if (chkUsePercentage.Checked == true)
            {
                lblDiscountPercentage.Visible = true;
                txtDiscountPercentage.Visible = true;
                lblDiscountPercentage.Font.Bold = true;

                txtDiscountAmt.Text = "";
                txtDiscountAmt.Visible = false;
                lblDiscountAmount.Visible = false;
                lblDiscountAmount.Font.Bold = false;
            }
            else
            {
                lblDiscountPercentage.Visible = false;
                txtDiscountPercentage.Visible = false;
                lblDiscountPercentage.Font.Bold = false;
                txtDiscountPercentage.Text = "";

                txtDiscountAmt.Visible = true;
                lblDiscountAmount.Visible = true;
                lblDiscountAmount.Font.Bold = true;
            }
        }
        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProductDetails_ProductCode.ToString()), out My_DataRow);

            ViewState["SearchComponentButtonClicked"] = false;

            (varGridEditableItem[pconst_grdProductDetails_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProductDetails_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductDetails_ProductCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductDetails_Remarks].Controls[0] as TextBox));
            }
        }

        protected void lnkbtnAddAdditionalInformation_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Coupon('" + Convert.ToInt32(ViewState["CouponID"]) + "')", true);

        }
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, true, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
    }
}
