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
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_mm_mItemConsumptionReport : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;
        WS_DentaSoft.WS_Reports objWS_Report;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_grdStockDetails_Edit = "Edit"; //grdStockDetails
        const string pconst_grdStockDetails_Delete = "Delete";
        const string pconst_grdStockDetails_SerialNo = "SerialNo";
        const string pconst_grdStockDetails_ItemCode = "ItemCode";
        const string pconst_grdStockDetails_ItemDescription = "ItemDescription";
        const string pconst_grdStockDetails_RequestedQuantity = "RequestedQuantity";
        const string pconst_grdStockDetails_CompletedQuantity = "TransferedQuantity";
        const string pconst_grdStockDetails_InstockQuantity = "InstockQuantity";
        const string pconst_grdStockDetails_PendingQuantity = "PendingQuantity";
        const string pconst_grdStockDetails_StockTransferRequestID = "StockTransferRequestID";
        const string pconst_grdStockDetails_StockTransferRequestDetailID = "StockTransferRequestDetailID";
        const string pconst_grdStockDetails_StockTransferRequestDetailReferenceID = "StockTransferRequestDetailReferenceID";
        const string pconst_grdStockDetails_ChangeQuantity = "ChangeQuantity";
        const string pconst_grdStockDetails_RequestedUnit = "RequestedUnit";
        const string pconst_grdStockDetails_ChangeUnits = "ChangeUnits";
        const string pconst_grdStockDetails_MUser = "MUser";

        const string pconst_grdStockDetails_CreationDate = "CreationDate";
        const string pconst_grdStockDetails_ModificationDate = "ModificationDate";
        const string pconst_grdStockDetails_Remark = "Remark";

        const string pconst_grdStockDetails_TransferRequestID = "StockTransferRequestID";
        const string pconst_grdStockDetails_DecimalAllowed = "DecimalAllowed";


        const int pconst_grdStockDetails_ColIndex_Edit = 0;
        const int pconst_grdStockDetails_ColIndex_SRNO = 1;
        const int pconst_grdStockDetails_ColIndex_itemCode = 2;
        const int pconst_grdStockDetails_ColIndex_ItemDescription = 3;
        const int pconst_grdStockDetails_ColIndex_RequestedQuantity = 4;
        const int pconst_grdStockDetails_ColIndex_CompletedQuantity = 5;
        const int pconst_grdStockDetails_ColIndex_InstockQuantity = 6;
        const int pconst_grdStockDetails_ColIndex_PendingQuantity = 7;
        const int pconst_grdStockDetails_ColIndex_StockTransferRequestID = 8;
        const int pconst_grdStockDetails_ColIndex_StockTransferRequestDetailID = 9;
        const int pconst_grdStockDetails_ColIndex_StockTransferRequestDetailReferenceID = 10;
        const int pconst_grdStockDetails_ColIndex_ChangeQuantity = 11;







        //const int pconst_grdStockDetails_ColIndex_PendingQuantity = 10;
        //const int pconst_grdStockDetails_ColIndex_PendingQuantity = 10;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet ds = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MitemcConsumptionReport, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_mm_mItemConsumptionReport_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //txtTransactionNo.Enabled = false;
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Fill_Combo();
                    Set_Duration_Information(true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                       (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                       0, objLogin_Information.LoginUserID, false, true);

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Visible = false;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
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
        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.LoginLanguageID, true);


            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTransactionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MitemcConsumptionReport, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MitemcConsumptionReport), objLogin_Information.LoginRoleID, 0);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit), objLogin_Information.LoginRoleID, 0);
            cmbTransactionType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbTransactionType.SelectedValue = "0";
        }

        #endregion
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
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
                                            varControlArrayList.Add(txtItem);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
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
                                            varControlArrayList.Add(txtItemType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                    }

                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                //    {

                                //        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfItemCategoryID);
                                //            varControlArrayList.Add(txtItemCategoryCode);
                                //            varControlArrayList.Add(txtItemCategory);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //            if (hdfItemCategoryID.Value != "")
                                //            {
                                //                hdfItemID.Value = "";
                                //                txtItemCode.Text = "";
                                //                txtItem.Text = "";

                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                //            }
                                //        }
                                //    }

                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {

                                        if (varSearchComponent[2].ToString() == txtItemGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupID);
                                            varControlArrayList.Add(txtItemGroupCode);
                                            varControlArrayList.Add(txtItemGroup);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemGroupID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID)
                                        {
                                            varControlArrayList.Add(hdfsupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplierDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                            if (hdfsupplierID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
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





        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdItemConsumption.ExportSettings.ExportOnlyData = true;
            grdItemConsumption.ExportSettings.IgnorePaging = true;
            grdItemConsumption.ExportSettings.OpenInNewWindow = true;
            grdItemConsumption.DataSource = (ViewState["ItemStockLive"] as DataTable);
            grdItemConsumption.DataBind();
            grdItemConsumption.MasterTableView.ExportToPdf();
        }
        protected void grdItemConsumption_PreRender(object source, EventArgs e)
        {


        }

        protected void grdItemConsumption_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemConsumption.DataSource = (ViewState["ItemStockLive"] as DataSet).Tables[0];
            }
        }

        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdItemConsumption.ExportSettings.ExportOnlyData = true;
            grdItemConsumption.ExportSettings.IgnorePaging = true;
            grdItemConsumption.ExportSettings.OpenInNewWindow = true;
            grdItemConsumption.DataSource = (ViewState["ItemStockLive"] as DataTable);
            grdItemConsumption.DataBind();
            grdItemConsumption.MasterTableView.ExportToPdf();
        }


        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            //txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        //protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        //{
        //    hdfItemID.Value = "";
        //    txtItemCode.Text = "";
        //    txtItem.Text = "";

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);

        //    ViewState["ImageButtonClicked"] = false;
        //    hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
        //    txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
        //    txtItemCategory.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
        //    }
        //}

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, 0, Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void optCustomRange_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginOrganizationUnitID == 0)
            {
                if (cmbOrganizationUnit.SelectedValue == "0" && cmbTransactionType.SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MClosingStock).ToString())
                {
                    ajxmngr.Alert("Please select organization unit");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                    return;
                }
            }
            else
            {
                if (cmbOrganizationUnit.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select organization unit");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                    return;
                }
            }

            if (cmbTransactionType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Transaction type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
                return;
            }

            if ((cmbTransactionType.SelectedValue == "5164" || cmbTransactionType.SelectedValue == "5006" || cmbTransactionType.SelectedValue == "12044" || cmbTransactionType.SelectedValue == "5222" || cmbTransactionType.SelectedValue == "5210" || cmbTransactionType.SelectedValue == "5043" || cmbTransactionType.SelectedValue == "5174") && chkT1.Checked == false)
            {
                TimeSpan diff;
                diff = Convert.ToDateTime(dtpEndingDate.SelectedDate) - Convert.ToDateTime(dtpStartingDate.SelectedDate);

                if (diff.TotalDays > 60)
                {
                    ajxmngr.Alert("Date range cannot exceed 60 days");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
            }

            //if (cmbTransactionType.SelectedValue == "1" && hdfItemID.Value=="" && hdfItemTypeID.Value =="" && hdfItemGroupID.Value=="")
            //{
            //    ajxmngr.Alert("Please Provide atleast one Filter from (Item, Item Group or Item Type)");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            //    return;
            //}


            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            try
            {
                if (cmbTransactionType.SelectedValue == "5142")
                {
                    ds = objWS_ProductionPlanning.RPT_PP_Item_Outward_Details(objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                        objLogin_Information.LoginReferenceID,
                        objLogin_Information.LoginRoleTypeID,
                    Convert.ToDateTime(dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate),
                    Convert.ToInt32(cmbTransactionType.SelectedValue),
                    Convert.ToInt32(hdfItemID.Value == "" ? "0" : hdfItemID.Value),
                    Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value),
                    Convert.ToInt32(hdfItemTypeID.Value == "" ? "0" : hdfItemTypeID.Value),
                    Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                    Convert.ToInt32(cmbOU.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToInt32(hdfsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierID.Value),
                    Convert.ToInt32(cmbStatus.SelectedValue == "0" ? "0" : cmbStatus.SelectedValue),
                    txtBarcodeNo.Text.Trim(),
                    txtOwnName.Text.Trim(),
                    txtTransactionNo.Text,
                    Convert.ToInt32(cmbStockStatus.SelectedValue == "0" ? "0" : cmbStockStatus.SelectedValue),
                    objLogin_Information.LoginUserID, chkT1.Checked
                    );
                    grdItemConsumption.Visible = false;
                    grdItemConsumptionStock.Visible = true;
                    grdItemConsumptionStock.DataSource = ds;
                    grdItemConsumptionStock.CurrentPageIndex = 0;
                    grdItemConsumptionStock.Rebind();
                }
                else
                {
                    ds = objWS_ProductionPlanning.RPT_PP_Item_Outward_Details(objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                        objLogin_Information.LoginReferenceID,
                        objLogin_Information.LoginRoleTypeID,
                    Convert.ToDateTime(dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate),
                    Convert.ToInt32(cmbTransactionType.SelectedValue),
                    Convert.ToInt32(hdfItemID.Value == "" ? "0" : hdfItemID.Value),
                    Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value),
                    Convert.ToInt32(hdfItemTypeID.Value == "" ? "0" : hdfItemTypeID.Value),
                    Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                    Convert.ToInt32(cmbOU.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToInt32(hdfsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierID.Value),
                    Convert.ToInt32(cmbStatus.SelectedValue == "0" ? "0" : cmbStatus.SelectedValue),
                    txtBarcodeNo.Text.Trim(), txtOwnName.Text.Trim(), txtTransactionNo.Text, Convert.ToInt32(cmbStockStatus.SelectedValue == "0" ? "0" : cmbStockStatus.SelectedValue), objLogin_Information.LoginUserID, chkT1.Checked
                    );
                    grdItemConsumption.Visible = true;
                    grdItemConsumptionStock.Visible = false;
                    grdItemConsumption.DataSource = ds;
                    grdItemConsumption.VirtualItemCount = ds.Tables[0].Rows.Count;
                    grdItemConsumption.CurrentPageIndex = 0;
                    grdItemConsumption.Rebind();

                    ViewState["ItemStockLive"] = ds;

                    if (ds.Tables[0].Rows.Count != 0 && cmbTransactionType.SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MInquireBarcode).ToString())// Inquire Barcode
                    { lnkbtnPrint.Visible = true;
                      lnkbtnNewPrint.Visible = true;
                    }
                    else
                    { lnkbtnPrint.Visible = false;
                      lnkbtnNewPrint.Visible = false;
                    }
                }






            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error..." + ex.Message);
            }



        }

        #region Clear_Page_Control

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                cmbTransactionType.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStockReceipt).ToString();
                // hdfItemCategoryID.Value = "";
                hdfItemGroupID.Value = "";
                hdfItemID.Value = "";
                hdfItemTypeID.Value = "";


                //txtItemCategoryCode.Text = "";
                //txtItemCategory.Text = "";

                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                txtItemCode.Text = "";
                txtItem.Text = "";
                lnkbtnPrint.Visible = false;
                txtItemGroup.Text = "";
                txtItemGroupCode.Text = "";
                lnkbtnNewPrint.Visible = false;
                txtItemType.Text = "";
                txtItemTypeCode.Text = "";
                cmbOU.SelectedValue = "0";

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfsupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                txtBarcodeNo.Text = "";
                txtOwnName.Text = "";
                chkT1.Checked = false;
                grdItemConsumption.DataSource = null;
                grdItemConsumption.DataBind();


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    0, objLogin_Information.LoginUserID, false, true);
                }
                else
                {
                    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    cmbOrganizationUnit.Visible = false;
                }

                Set_Duration_Information(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }
        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }


        protected void grdItemConsumption_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

            if (
        e.Column.UniqueName == "Rate" ||
        e.Column.UniqueName == "Amount" ||
        e.Column.UniqueName == "Consumable Unit Rate" ||
        e.Column.UniqueName == "Consumable Unit Amount" ||
        e.Column.UniqueName == "Amount INR" ||
        e.Column.UniqueName == "Exchange Rate" ||
        e.Column.UniqueName == "TCDAmount" ||
        e.Column.UniqueName == "Invoice TCD Amount" ||
        e.Column.UniqueName == "External TCD Amount" ||
        e.Column.UniqueName == "Consumable Unit Rate" ||
        e.Column.UniqueName == "Consumable Unit Invoice TCD Amount" ||
        e.Column.UniqueName == "Consumable Unit External TCD Amount" ||
        e.Column.UniqueName == "Consumable Unit Amount (INR)" ||
        e.Column.UniqueName == "TCD" ||
        e.Column.UniqueName == "Amount (INR)" ||
        e.Column.UniqueName == "T % C Amount" ||
        e.Column.UniqueName == "Amount Consumed" ||
        e.Column.UniqueName == "Discount" ||
        e.Column.UniqueName == "Transfer Rate" ||
        e.Column.UniqueName == "Transfer Amount"

            )
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:f2}";
            }
            if (e.Column.UniqueName == "Transaction Date" || e.Column.UniqueName == "PO Date" || e.Column.UniqueName == "Transaction date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }


            if (e.Column.UniqueName == "Closing Quantity")
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:n}";
                bndcol.DataFormatString = "{0:n}";
                bndcol.FooterStyle.Font.Bold = true;
            }
            else if (e.Column.UniqueName == "Closing Value")
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:n}";
                bndcol.DataFormatString = "{0:n}";
                bndcol.FooterStyle.Font.Bold = true;
            }


        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            hdfsupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplierDescription.Text = My_DataRow["Description"].ToString();
        }

        protected void imgSupplierCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
        }

        protected void imgCustomerCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void cmbTransactionType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (ViewState["ItemStockLive"] != null)
            {

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfsupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";

                Set_Duration_Information(true);


                (ViewState["ItemStockLive"] as DataSet).Tables[0].Rows.Clear();
                grdItemConsumption.DataSource = (ViewState["ItemStockLive"] as DataSet).Tables[0];
                grdItemConsumption.VirtualItemCount = (ViewState["ItemStockLive"] as DataSet).Tables[0].Rows.Count;
                grdItemConsumption.CurrentPageIndex = 0;
                grdItemConsumption.Rebind();
            }
            if (cmbTransactionType.SelectedValue == "5142")
            {
                txtTransactionNo.Enabled = true;
                txtItemCode.Enabled = false;
                imgbtnItem.Enabled = false;
            }
            else
            {
                txtTransactionNo.Enabled = false;
                txtItemCode.Enabled = true;
                imgbtnItem.Enabled = true;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (cmbTransactionType.SelectedValue != "0")
            {
                ViewState["ExportToExcel"] = 0;
                bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbTransactionType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTransactionType.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                ViewState["ExportToExcel"] = ExportToExcel;
            }
        }

        protected void grdItemConsumption_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemConsumption.Rebind();
        }

        protected void grdItemConsumption_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdItemConsumption.ExportSettings.FileName = cmbTransactionType.SelectedItem.Text + '_' + (System.DateTime.Now.Date).ToString("dd-MMM-yyyy");
        }

        protected void grdItemConsumption_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    //if (Convert.ToBoolean((Session["pg_mm_mItemConsumptionReport_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    //{
                    //    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    //    BtnExceltoExcel.Visible = false;
                    //}
                    if ((bool)ViewState["ExportToExcel"] == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);

                }

            }
            //End

        }

        protected void lnkbtnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (txtBarcodeNo.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Provide Barcode");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                return;
            }
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                0, 0, 0, 0, "", "", txtBarcodeNo.Text.Trim(), txtBarcodeNo.Text.Trim()
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void lnkbtnTransactionNo_Click(object sender, EventArgs e)
        {
            int SituationId = 0;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            var transacionNo = item["Trans"].Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            tltpAddRemrk.Text = "Transaction No :" + " " + item["Trans"].Text;
            tltpStockDetails.Show();
            ds = objWS_ProductionPlanning.GetTrasactionDetails(transacionNo);
            ViewState["MM_TTransferRequest_Detail"] = ds;
            //grdStockDetails.DataSource = ds.Tables[0];
            grdStockDetails.MasterTableView.Columns[0].Visible = true;
            grdStockDetails.MasterTableView.Columns[1].Visible = false;
            grdStockDetails.MasterTableView.Columns[2].Visible = true;
            grdStockDetails.MasterTableView.Columns[3].Visible = true;
            grdStockDetails.MasterTableView.Columns[4].Visible = true;
            grdStockDetails.MasterTableView.Columns[5].Visible = true;
            grdStockDetails.MasterTableView.Columns[6].Visible = true;
            grdStockDetails.MasterTableView.Columns[7].Visible = true;
            grdStockDetails.MasterTableView.Columns[8].Visible = true;
            grdStockDetails.MasterTableView.Columns[9].Visible = false;
            grdStockDetails.MasterTableView.Columns[10].Visible = false;
            grdStockDetails.MasterTableView.Columns[11].Visible = false;
            grdStockDetails.MasterTableView.Columns[12].Visible = true;
            grdStockDetails.MasterTableView.Columns[13].Visible = false;
            grdStockDetails.MasterTableView.Columns[14].Visible = false;
            grdStockDetails.MasterTableView.Columns[15].Visible = false;
            grdStockDetails.MasterTableView.Columns[16].Visible = false;
            grdStockDetails.DataSource = ds;
            grdStockDetails.Rebind();
            btnSave.Visible = true;


        }

        protected void grdStockDetails_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn"]) == true)
            {
                for (int i = 0; i < grdStockDetails.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdStockDetails, (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0], pconst_grdStockDetails_Edit, pconst_grdStockDetails_Delete, i);

                }
                ViewState["SetReadOnlyColumn"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdStockDetails, pconst_grdStockDetails_SerialNo, pconst_grdStockDetails_ChangeQuantity, pconst_grdStockDetails_CreationDate, pconst_grdStockDetails_ModificationDate);
        }

        protected void grdStockDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdStockDetails.DataSource = (DataSet)ViewState["MM_TTransferRequest_Detail"];
            }
        }

        protected void grdStockDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdStockDetails, pconst_grdStockDetails_ChangeQuantity);
            }
        }

        protected void grdStockDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdStockDetails, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdStockDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int varModuleDetailID, varModuleReferenceID;
                (item[grdStockDetails.Columns[pconst_grdStockDetails_ColIndex_ChangeQuantity].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                ViewState["TransferRequest_Detail_SerialNo"] = grdStockDetails.Items.Count + 1;

                if ((item[pconst_grdStockDetails_SerialNo].Controls[0] as TextBox).Text != "")
                {
                    ViewState["TransferRequest_Detail_SerialNo"] = (item[pconst_grdStockDetails_SerialNo].Controls[0] as TextBox).Text;
                }
                ViewState["TransferRequest_Detail_SerialNo"] = grdStockDetails.Items.Count + 1;

            }
            //if (e.Item is GridCommandItem)
            //{
            //    //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //    hdfFixedColumnText1.Value = pconst_grdStockDetails_ChangeQuantity + "," + grdStockDetails.Columns[pconst_grdStockDetails_ColIndex_ChangeQuantity].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void grdStockDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            //hdfSearchComponent.Value = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0], pconst_grdStockDetails_Edit, pconst_grdStockDetails_Delete, pconst_grdStockDetails_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["TransferRequest_Detail_SerialNo"] = 0;
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TTransferRequest_Detail"] = null;
                ViewState["MM_TTransferRequest_Detail"] = (ViewState["MM_TTransferRequest_Detail_Original"] as DataSet).Copy();
                ViewState["TransferRequest_Detail_SerialNo"] = 0;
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
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        //ItemType_Changed();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdStockDetails.EditItems.Count != 0 || grdStockDetails.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        //if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                        //{
                        //    ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        //    e.Canceled = true;
                        //    return;
                        //}

                        //if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        //    e.Canceled = true;
                        //    return;
                        //}                                            
                    }
                }
            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["TransferRequest_Detail_SerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["TransferRequest_Detail_SerialNo"] = grdStockDetails.Items[e.Item.ItemIndex][pconst_grdStockDetails_SerialNo].Text;
            }
        }
        #region Set_Edit_Delete_Column

        public static void Set_Edit_Delete_Column(RadGrid grdRadGrid, DataTable SQL_MyDataTable_Detail_Information, string varEdit_ColumnUniqueName, string varDelete_Column_UniqueName, int varItemIndex)
        {
            grdRadGrid.Items[varItemIndex][varEdit_ColumnUniqueName].Enabled = Convert.ToBoolean(SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString());
            grdRadGrid.Items[varItemIndex][varEdit_ColumnUniqueName].Enabled = !Convert.ToBoolean((SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString()));
            if (Convert.ToBoolean((SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString())) == true)
            {
                (grdRadGrid.Items[varItemIndex][varEdit_ColumnUniqueName].Controls[0] as ImageButton).ImageUrl = "../Image/False.JPG";
                (grdRadGrid.Items[varItemIndex][varDelete_Column_UniqueName].Controls[0] as ImageButton).ImageUrl = "../Image/True.jpg";
            }
            else
            {
                (grdRadGrid.Items[varItemIndex][varDelete_Column_UniqueName].Controls[0] as ImageButton).ImageUrl = "../Image/False.JPG";
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                    ViewState["MM_TTransferRequest_Detail_Compare"] = (ViewState["MM_TTransferRequest_Detail"] as DataSet).Copy();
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (e.Item.ItemIndex));
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdStockDetails_Delete] = false;
                                DataSet_Row[pconst_grdStockDetails_StockTransferRequestDetailID] = 0;
                                DataSet_Row[pconst_grdStockDetails_SerialNo] = grdStockDetails.Items.Count + 1;
                                ViewState["TransferRequest_Detail_SerialNo"] = grdStockDetails.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdStockDetails.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdStockDetails_Edit] = true;
                                ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                            }

                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdStockDetails.Items.Count + " );", true);

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdStockDetails_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdStockDetails_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdStockDetails_Delete].ToString()));
                    ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"];
                if (varColumnUniqueName == pconst_grdStockDetails_ChangeQuantity)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdStockDetails, varIndex, pconst_grdStockDetails_ChangeQuantity, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            try
            {
                int varError_Number = 0;
                ds = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(ds.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        int RequestedQuantity = Convert.ToInt32(ds.Tables[0].Rows[i][pconst_grdStockDetails_RequestedQuantity]);
                        int TransferQuantity = Convert.ToInt32(ds.Tables[0].Rows[i][pconst_grdStockDetails_CompletedQuantity]);
                        int ChangeQuantity = Convert.ToInt32(ds.Tables[0].Rows[i][pconst_grdStockDetails_ChangeQuantity]);
                        if ((RequestedQuantity == TransferQuantity) && (ChangeQuantity > 0))
                        {
                            ajxmngr.Alert("Requested quantity and transfer quantity are equal so you cannot change the quantity.");
                            tltpStockDetails.Show();
                            return;
                        }
                        if (TransferQuantity > ChangeQuantity)
                        {
                            ajxmngr.Alert("Change quantity should be greater than Transfer quantity");
                            tltpStockDetails.Show();
                            return;
                        }

                    }
                }


                varError_Number = objWS_ProductionPlanning.UpdateStockRequestDetails(ds, objLogin_Information.LoginUserID);
                if (varError_Number == 0)
                {
                    ajxmngr.Alert("Record inserted successfully");
                }
                else
                {
                    ajxmngr.Alert("Record cannot inserted.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        protected void lblViewHistory_Click(object sender, EventArgs e)
        {
            //int SituationId = 1;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            var transacionNo = item["Trans"].Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            tltpAddRemrk.Text = "Transaction No :" + " " + item["Trans"].Text;
            tltpStockDetails.Show();
            ds = objWS_ProductionPlanning.GetChangeQuantityHistory(transacionNo);
            ViewState["MM_TTransferRequest_Detail"] = ds;
            grdStockDetails.MasterTableView.Columns[0].Visible = false;
            grdStockDetails.MasterTableView.Columns[1].Visible = false;
            grdStockDetails.MasterTableView.Columns[2].Visible = true;
            grdStockDetails.MasterTableView.Columns[3].Visible = true;
            grdStockDetails.MasterTableView.Columns[4].Visible = true;
            grdStockDetails.MasterTableView.Columns[5].Visible = false;
            grdStockDetails.MasterTableView.Columns[6].Visible = false;
            grdStockDetails.MasterTableView.Columns[7].Visible = false;
            grdStockDetails.MasterTableView.Columns[8].Visible = false;
            grdStockDetails.MasterTableView.Columns[9].Visible = false;
            grdStockDetails.MasterTableView.Columns[10].Visible = false;
            grdStockDetails.MasterTableView.Columns[11].Visible = false;
            grdStockDetails.MasterTableView.Columns[12].Visible = false;
            grdStockDetails.MasterTableView.Columns[13].Visible = true;
            grdStockDetails.MasterTableView.Columns[14].Visible = true;
            grdStockDetails.MasterTableView.Columns[15].Visible = true;
            grdStockDetails.MasterTableView.Columns[16].Visible = true;
            //grdStockDetails.DataSource = ds.Tables[0];
            grdStockDetails.DataSource = ds;
            grdStockDetails.Rebind();
            btnSave.Visible = false;
        }

        protected void lnkbtnNewPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (txtBarcodeNo.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Provide Barcode");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                return;
            }
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_New.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                0, 0, 0, 0, "", "", txtBarcodeNo.Text.Trim(), txtBarcodeNo.Text.Trim()
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

    }
}
