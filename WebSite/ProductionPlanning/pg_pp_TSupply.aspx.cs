using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TSupply : System.Web.UI.Page
    {

        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdAWB_SupplyDetailID = "SupplyDetailID";
        const string pconst_grdAWB_Edit = "Edit";
        const string pconst_grdAWB_Delete = "Delete";
        const string pconst_grdAWB_CourierID = "CourierID#";
        const string pconst_grdAWB_CourierCode = "CourierCode@";
        const string pconst_grdAWB_Courier = "Courier$";
        const string pconst_grdAWB_BarcodeNo = "BarcodeNo";

        const int pconst_grdAWB_ColIndex_Edit = 0;
        const int pconst_grdAWB_ColIndex_Delete = 1;
        const int pconst_grdAWB_ColIndex_SupplyDetailID = 2;
        const int pconst_grdAWB_ColIndex_CourierID = 3;
        const int pconst_grdAWB_ColIndex_CourierCode = 4;
        const int pconst_grdAWB_ColIndex_Courier = 5;
        const int pconst_grdAWB_ColIndex_BarcodeNo = 6;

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
                    DataSet SearchResult = new DataSet();

                    ViewState["SetReadOnlyColumn_Attachment"] = true;

                    objWS_ProductionPlanning.PP_Select_PP_TSupply(
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                    objLogin_Information.LoginOrganizationUnitID,
                    objLogin_Information.LoginCompanyID,
                    0, 0, 0,
                    0, 0, out SearchResult, Convert.ToInt32(CmbSupplyType.SelectedValue));

                    if (SearchResult.Tables[0].Rows.Count > 0)
                    {
                        txtStartNo.Text = SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString();
                        hdfLastNo.Value = SearchResult.Tables[0].Rows[0]["LastNo"].ToString();
                        hdfStartNo.Value = SearchResult.Tables[0].Rows[0]["StartNo"].ToString();
                        if (txtStartNo.Text == "NA")
                        {
                            ajxmngr.Alert("Please Create Numbering System for Supply.");
                            return;
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Please Create Numbering System for Supply.");
                        return;
                    }

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TSupply_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Grid_Value_From_DataSet_FirstTime();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 1);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);

                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTSupply);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTSupply, 3148, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
                }
                finally
                {
                    objLogin_Information = null;
                }
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                grdAWB.Enabled = true;
                CmbSupplyType.SelectedValue = "0";
                cmbCustomer.SelectedValue = "0";
                cmbOffice.SelectedValue = "0";
                cmbOffice.Text = "";
                CmbDoctor.SelectedValue = "0";
                CmbDoctor.Text = "";
                txtNoOfQuantity.Text = "";
                //txtStartNo.Text = "";
                //hdfLastNo.Value = "";
                //hdfStartNo.Value = "";
                cmbOffice.Items.Clear();
                CmbDoctor.Items.Clear();

                if (ViewState["PP_TSupply_DashBoardDetails"] != null)
                {
                    (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Clear();
                    grdSupplyDetails.DataSource = (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1];
                    grdSupplyDetails.DataBind();
                }
                if (ViewState["PP_TSupply_DashBoardDetails_AWB"] != null)
                {
                    (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0].Rows.Clear();
                    grdAWB.DataSource = (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0];
                    grdAWB.DataBind();
                }

                txtBxAWBNo.Text = "";
                lblRecordCount.Text = "No of Record(s) : " + 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply);
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            if (varSearchComponent_Grid.Length == 1)
                            {
                                if (varSearchComponent.Length > 2)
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAWB.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdScanRx_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAWB_CourierCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAWB_CourierCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAWB_CourierCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox));
                                                            }

                                                        }

                                                    }
                                                    Session["grdScanRx_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                                hdfSearchComponent.Value = "";
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
            }
        }
        protected void CmbSupplyType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbOffice.Items.Clear();
            CmbDoctor.Items.Clear();
            txtNoOfQuantity.Text = "";
            if (ViewState["PP_TSupply_DashBoardDetails"] != null && (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Count != 0)
            {
                (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Clear();
                grdSupplyDetails.DataSource = (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1];
                grdSupplyDetails.DataBind();
                lblRecordCount.Text = "No of Record(s) : " + 0;
            }

            if (ViewState["PP_TSupply_DashBoardDetails_AWB"] != null && (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0].Rows.Count != 0)
            {
                (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0].Rows.Clear();
                grdSupplyDetails.DataSource = (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0];
                grdSupplyDetails.DataBind();
            }

            if (CmbSupplyType.SelectedValue == "1")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SearchResult = new DataSet();

                grdAWB.Enabled = false;

                CmbDoctor.Enabled = true;
                txtNoOfQuantity.Enabled = true;
                lblNoOfQuantity.Font.Bold = true;
                rqfvQuantity.Enabled = true;
                txtBxAWBNo.Text = "";
                txtBxAWBNo.Enabled = false;

                ViewState["SetReadOnlyColumn_Attachment"] = true;

                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                objWS_ProductionPlanning.PP_Select_PP_TSupply(
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                objLogin_Information.LoginOrganizationUnitID,
                objLogin_Information.LoginCompanyID,
                0, 0, 0,
                0, 0, out SearchResult, Convert.ToInt32(CmbSupplyType.SelectedValue));


                if (SearchResult.Tables[0].Rows.Count > 0)
                {
                    txtStartNo.Text = SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString();
                    hdfLastNo.Value = SearchResult.Tables[0].Rows[0]["LastNo"].ToString();
                    hdfStartNo.Value = SearchResult.Tables[0].Rows[0]["StartNo"].ToString();
                    if (txtStartNo.Text == "NA")
                    {
                        ajxmngr.Alert("Please Create Numbering System for Supply.");
                        return;
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Create Numbering System for Supply.");
                    return;
                }
            }
            else
            {
                grdAWB.Enabled = true;
                txtStartNo.Text = "";
                hdfLastNo.Value = "";
                hdfStartNo.Value = "";
                lblNoOfQuantity.Font.Bold = false;
                CmbDoctor.Enabled = false;
                txtNoOfQuantity.Enabled = false;
                rqfvQuantity.Enabled = false;
                txtBxAWBNo.Text = "";
                txtBxAWBNo.Enabled = true;
            }

        }


        protected void cmbCustomer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbOffice.SelectedValue = "0";
            cmbOffice.Text = "";
            cmbOffice.Items.Clear();
            CmbDoctor.Items.Clear();
            if (ViewState["PP_TSupply_DashBoardDetails"] != null && (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Count != 0)
            {
                (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Clear();
                grdSupplyDetails.DataSource = (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1];
                grdSupplyDetails.DataBind();
                lblRecordCount.Text = "No of Record(s) : " + 0;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (CmbSupplyType.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, cmbCustomer.SelectedValue, 0, 2);
            }
            else
            {
                ajxmngr.Alert("Please Select Supply Type.");
                cmbCustomer.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
            }
        }

        protected void cmbOffice_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            CmbDoctor.SelectedValue = "0";
            CmbDoctor.Text = "";
            CmbDoctor.Items.Clear();
            if (ViewState["PP_TSupply_DashBoardDetails"] != null && (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Count != 0)
            {
                (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1].Rows.Clear();
                grdSupplyDetails.DataSource = (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1];
                grdSupplyDetails.DataBind();
                lblRecordCount.Text = "No of Record(s) : " + 0;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            if (cmbCustomer.SelectedValue != "0")
            {
                //SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet SearchResult = new DataSet();
                BL_Common.Form_Common_Method.Combo_Fill(Session, CmbDoctor, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, cmbCustomer.SelectedValue, cmbOffice.SelectedValue, 3);
                //objWS_ProductionPlanning.PP_Select_PP_TSupply(
                //       BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                //       objLogin_Information.LoginOrganizationUnitID,
                //       objLogin_Information.LoginCompanyID,
                //       Convert.ToInt32(cmbCustomer.SelectedValue),
                //       Convert.ToInt32(cmbOffice.SelectedValue),
                //       Convert.ToInt32(CmbDoctor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbDoctor.SelectedValue),
                //       0, out SearchResult);
                //if (cmbOffice.SelectedValue != "0" && cmbOffice.Text != "")
                //{
                //    txtStartNo.Text = SearchResult.Tables[0].Rows[0]["LastNo"].ToString();
                //}
            }
            else
            {
                ajxmngr.Alert("Please Select Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
            }
        }

        //protected void CmbDoctor_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //    DataSet SearchResult = new DataSet(); 

        //objWS_ProductionPlanning.PP_Select_PP_TSupply(
        //             BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
        //             objLogin_Information.LoginOrganizationUnitID,
        //             objLogin_Information.LoginCompanyID,
        //             Convert.ToInt32(cmbCustomer.SelectedValue),
        //             Convert.ToInt32(cmbOffice.SelectedValue),
        //             Convert.ToInt32(CmbDoctor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbDoctor.SelectedValue),
        //             0, out SearchResult);
        //if (cmbOffice.SelectedValue != "0" && cmbOffice.Text != "")
        //{
        //    txtStartNo.Text = SearchResult.Tables[0].Rows[0]["LastNo"].ToString();
        //}
        //}
        //OnSelectedIndexChanged="CmbDoctor_SelectedIndexChanged"  

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnGetDashboardDetails_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet SearchResult = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                objWS_ProductionPlanning.View_SupplyDetails_Report(BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                        objLogin_Information.LoginOrganizationUnitID,
                        objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(cmbCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomer.SelectedValue),
                        Convert.ToInt32(cmbOffice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOffice.SelectedValue),
                        Convert.ToInt32(CmbDoctor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbDoctor.SelectedValue),
                        2, out SearchResult, Convert.ToInt32(CmbSupplyType.SelectedValue));
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + SearchResult.Tables[1].Rows.Count;

                ViewState["PP_TSupply_DashBoardDetails"] = SearchResult;

                //Neha
                //for (int i = 0; i < SearchResult.Tables[0].Rows.Count; i++)
                //{
                //    if (SearchResult.Tables[1].Rows[0][""].ToString();
                //}

                grdSupplyDetails.DataSource = SearchResult.Tables[1];
                grdSupplyDetails.DataBind();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDashboardDetails);
                ajxmngr.Alert(ex.Message);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }

                if (Convert.ToByte(CmbSupplyType.SelectedValue) == 2)
                {
                    if ((grdAWB.EditItems.Count != 0) || (grdAWB.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAWB);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0], pconst_grdAWB_CourierID, pconst_grdAWB_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAWB);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAWB, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0], pconst_grdAWB_ColIndex_SupplyDetailID, pconst_grdAWB_ColIndex_Delete, false, pconst_grdAWB_ColIndex_CourierID, pconst_grdAWB_ColIndex_BarcodeNo) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAWB);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {

                    if (txtNoOfQuantity.Text == "")
                    {
                        ajxmngr.Alert("No. of Quantity Cannot be Zero.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoOfQuantity);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAWB);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return;
                }
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                int varError_Number = 0;
                string varMessage = "";
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdScanRx_Row"];
                string htmlHeader = "", htmlFooter = "";
                string htmlContent = string.Empty;
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    try
                    {
                        varError_Number = objWS_ProductionPlanning.PP_TSupply_Insert(
                            BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                            objLogin_Information.LoginOrganizationUnitID,
                            objLogin_Information.LoginCompanyID,
                            Convert.ToByte(CmbSupplyType.SelectedValue),
                            Convert.ToInt32(cmbCustomer.SelectedValue),
                            Convert.ToInt32(cmbOffice.SelectedValue),
                            Convert.ToInt32(CmbDoctor.SelectedValue),
                            Convert.ToInt32(txtNoOfQuantity.Text == "" ? " 0" : txtNoOfQuantity.Text),
                            Convert.ToInt32(hdfStartNo.Value == "" ? "0" : hdfStartNo.Value),
                            Convert.ToInt32(hdfLastNo.Value == "" ? "0" : hdfLastNo.Value),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginUserID,
                            (DataSet)ViewState["PP_TSupply_DashBoardDetails_AWB"], out varMessage);

                        //varMessage = varMessage.Substring(1);
                        //if (varMessage != "")
                        //{
                        //    ajxmngr.Alert("These AWB No(s). already exist and could not be saved.: " + varMessage);
                        //}

                        if (varError_Number == 0)
                        {
                            if (CmbSupplyType.SelectedValue == "1")
                            {
                                if (objLogin_Information.NatureOfBusinessID != Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    DataSet SearchResult = new DataSet();

                                    objWS_ProductionPlanning.PP_Select_PP_TSupply(
                                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                                    objLogin_Information.LoginOrganizationUnitID,
                                    objLogin_Information.LoginCompanyID,
                                    0, 0, 0,
                                    1,
                                    objLogin_Information.NatureOfBusinessID,
                                    out SearchResult, Convert.ToInt32(CmbSupplyType.SelectedValue));

                                    txtStartNo.Text = SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString();
                                    hdfLastNo.Value = SearchResult.Tables[0].Rows[0]["LastNo"].ToString();
                                    hdfStartNo.Value = SearchResult.Tables[0].Rows[0]["StartNo"].ToString();

                                    //OpenThenPrint
                                    if (SearchResult.Tables.Count > 1)
                                    {
                                        htmlFooter = "</body></html>";
                                        htmlContent = string.Empty;

                                        htmlHeader = "<!doctype html><html><head><title>Rx</title><style>.wrapper { width: 1000px;  margin: auto; height: 300px; } .coverimg { background-image: url(\"../Image/RxCopy.jpg\"); width: 1050px; height: 800px; } .print { page-break-after: always; } .print:last-child { page-break-after: auto;} @media print {html, body {height: 99%;}} @page {size: auto; margin: 0mm;} body { margin: 0px;} </style></head><body>";

                                        foreach (DataRow dritem in SearchResult.Tables[1].Rows)
                                        {
                                            htmlContent += dritem["Column1"].ToString();

                                            System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                                            byte[] imageBytes = (byte[])dritem["Barcode"];
                                            using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                                            {
                                                format = System.Drawing.Imaging.ImageFormat.Png;
                                                System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                                img.Save(Context.Server.MapPath(Context.Request.ApplicationPath + "/Impresssion_Barcode/") + dritem["BarcodeNo"].ToString() + ".png", format);
                                            }

                                        }

                                        string completeHtml = htmlHeader + htmlContent + htmlFooter;
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "OpenThenPrint('" + completeHtml + "');", true);

                                    }
                                }
                                else
                                {
                                    //Sanjay
                                    // WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                                    ReportDocument myReportDocument = new ReportDocument();
                                    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_TSupply.rpt"));
                                    string varPath = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + "\\Image\\" + "RxCopy_Local" + ".jpg")) + "\"";
                                    myReportDocument.DataDefinition.FormulaFields["Location"].Text = varPath;
                                    if (objWS_ProductionPlanning.Print_Supply_Report(Session, this, myReportDocument,
                                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                                    objLogin_Information.LoginOrganizationUnitID,
                                    objLogin_Information.LoginCompanyID,
                                    0, 0, 0,
                                    1,
                                    objLogin_Information.NatureOfBusinessID,
                                    Convert.ToInt32(CmbSupplyType.SelectedValue))
                                         == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                        return;
                                    }

                                    objWS_ProductionPlanning.Dispose();


                                }

                            }
                            else
                            {
                                lblMessage.Text = "Record Saved Successfully.";
                            }
                            Clear_Page_Control(true);
                            //ajxmngr.Alert(""); 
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }

            }
        }

        protected void lnkbtnQunatity_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varCustomerID = 0;
            int varOfficeID = 0;
            int varDoctorID = 0;
            varCustomerID = Convert.ToInt32((item["CustomerID"].Controls[0] as TextBox).Text);
            varOfficeID = Convert.ToInt32((item["OfficeID"].Controls[0] as TextBox).Text);
            varDoctorID = Convert.ToInt32((item["DoctorID"].Controls[0] as TextBox).Text);
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + varItemID.Value + ",'" + varOUID.Value + ",11);", true);

            DataSet SearchResult = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            objWS_ProductionPlanning.View_SupplyDetails_Report(BL_Common.Common.Enum_SoftwareSubComponent.PP_TSupply,
                    objLogin_Information.LoginOrganizationUnitID,
                    objLogin_Information.LoginCompanyID,
                    varCustomerID, varOfficeID, varDoctorID,
                    3, out SearchResult, Convert.ToInt32(CmbSupplyType.SelectedValue));

            grdBarcode.DataSource = SearchResult.Tables[1];
            grdBarcode.DataBind();
            tltpBarcode.Show();
        }

        protected void grdSupplyDetails_PreRender(object sender, EventArgs e)
        {
            for (int i = 0; i < grdSupplyDetails.Items.Count; i++)
            {
                grdSupplyDetails.Items[i].Edit = true;
            }
            grdSupplyDetails.Rebind();
        }

        protected void grdSupplyDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdSupplyDetails.DataSource = (ViewState["PP_TSupply_DashBoardDetails"] as DataSet).Tables[1];
            }
        }

        protected void grdSupplyDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //if (e.Item is GridGroupHeaderItem && chkShowGroupTotal.Checked == true)
            //{
            //    GridHead(e.Item as GridGroupHeaderItem);
            //}

            //if (e.Item is GridFooterItem)
            //{
            //    GridFooterItem item = (GridFooterItem)e.Item;

            //    (item["Inwards"].FindControl("lblINTValue") as Label).Text = (ViewState["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InvardValue)", "").ToString();
            //}
        }

        protected void grdSupplyDetails_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {

        }

        #region grdAWB
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAWB);

                ViewState["PP_TSupply_DashBoardDetails_AWB"] = SQL_My_DataSet;
                ViewState["PP_TSupply_DashBoardDetails_AWB_Original"] = SQL_My_DataSet.Copy();
                grdAWB.DataSource = (DataSet)ViewState["PP_TSupply_DashBoardDetails_AWB"];
                grdAWB.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void grdAWB_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdAWB.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAWB, (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdAWB_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAWB.DataSource = (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet);
            }
        }

        protected void grdAWB_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAWB, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAWB, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAWB_CourierCode].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAWB, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAWB_Courier].Controls[0] as TextBox), (item[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox));

                if ((item[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox).Text == "" || (item[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox).Text == "0")
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                        (item[pconst_grdAWB_CourierCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                        (item[pconst_grdAWB_Courier].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
                    }

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAWB, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox));

                }

            }
        }

        protected void grdAWB_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (CmbSupplyType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Supply Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
                e.Canceled = true;
                return;

            }

            hdfSearchComponent.Value = "";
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
                Session["PP_TSupply_DashBoardDetails_AWB"] = null;
                Session["PP_TSupply_DashBoardDetails_AWB"] = (Session["PP_TSupply_DashBoardDetails_AWB_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdAWB.EditItems.Count != 0 || grdAWB.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TSupply_DashBoardDetails_AWB"];
                Session["PP_TSupply_DashBoardDetails_AWB"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdAWB_ItemCreated(object sender, GridItemEventArgs e)
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    Session["grdScanRx_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourier_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAWB_Courier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAWB.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtAWBNo_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAWB_BarcodeNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAWB.ID);

                }
            }
        }

        protected void txtCourier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAWB_CourierCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAWB_CourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAWB_Courier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAWB_CourierID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAWB_CourierCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAWB_Courier].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox));
            }
        }

        protected void txtBxAWBNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (CmbSupplyType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Supply Type");
                    txtBxAWBNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
                    return;

                }
                ViewState["SetReadOnlyColumn_Attachment"] = true;
                DataSet SearchResult = new DataSet();
                WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TSupply_DashBoardDetails_AWB"];
                    DataRow dr = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();

                    objWSProductionPlanning.PP_TSupplyDetail_Validate(1,
                        txtBxAWBNo.Text.Trim(), out SearchResult);

                    if (SearchResult != null && SearchResult.Tables[0].Rows.Count > 0 && SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString() != "")
                    {

                        dr["Edit"] = false;
                        dr["Delete"] = false;
                        dr["SupplyDetailID"] = 0;
                        dr[pconst_grdAWB_BarcodeNo] = SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString();



                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        DataSet Sql_MyDataSet = new DataSet();
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult1;
                        SearchResult1 = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

                        if (SearchResult1 == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            dr["CourierID"] = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                            dr["CourierCode"] = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                            dr["Courier"] = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
                        }
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr);
                        ViewState["PP_TSupply_DashBoardDetails_AWB"] = SQL_MyDataSet_Detail_Information;
                        grdAWB.DataSource = (ViewState["PP_TSupply_DashBoardDetails_AWB"] as DataSet);
                        grdAWB.DataBind();
                        txtBxAWBNo.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBxAWBNo);
                    }
                    else
                    {
                        ajxmngr.Alert("Already Exists!");

                        txtBxAWBNo.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBxAWBNo);
                    }
                }
                else
                {
                    txtBxAWBNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBxAWBNo);
                }
            }
            catch (Exception ex)
            {
                txtBxAWBNo.Text = "";
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBxAWBNo);
            }
        }

        //ForGrid
        protected void txtAWBNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet SearchResult = new DataSet();
                WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

                objWSProductionPlanning.PP_TSupplyDetail_Validate(1,
                    (varGridEditableItem[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox).Text, out SearchResult);
                (varGridEditableItem[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString();

                //  if ((varGridEditableItem[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox).Text != "")
                //     ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + varGridEditableItem.ItemIndex + ", " + grdAWB.Items.Count + " );", true);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAWB_BarcodeNo].Controls[0] as TextBox));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TSupply_DashBoardDetails_AWB"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdAWB.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAWB.ID)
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
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdAWB.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["SupplyDetailID"] = 0;
                                    DataSet_Row["Edit"] = false;
                                    // DataSet_Row["ScanRxID"] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_TSupply_DashBoardDetails_AWB"] = SQL_MyDataSet_Detail_Information;
                                grdAWB.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAWB.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["PP_TSupply_DashBoardDetails_AWB"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAWB.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TSupply_DashBoardDetails_AWB"];
                    if (e.Item.OwnerGridID == grdAWB.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_TSupply_DashBoardDetails_AWB"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAWB_Courier)
                {
                    ajxmngr.Alert("Please Provide Courier.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAWB, varItemIndex, pconst_grdAWB_Courier);
                }

                if (varColumnUniqueName == pconst_grdAWB_BarcodeNo)
                {
                    ajxmngr.Alert("Please Provide AWB No.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAWB, varItemIndex, pconst_grdAWB_BarcodeNo);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAWB);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdScanRx_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAWB_Courier].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        #endregion

    }

}

