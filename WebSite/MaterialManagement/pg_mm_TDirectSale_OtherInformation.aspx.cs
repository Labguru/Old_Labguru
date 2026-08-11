using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using BL_Common;
using System.Data.SqlTypes;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TDirectSale_OtherInformation : System.Web.UI.Page
    {

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        const byte pconstDataSet_Table_DirectSale_OtherInfo = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    ViewState["TransactionNumber"] = Request.QueryString["TransactionNumber"].ToString();
                    ViewState["DirectSaleID"] = Request.QueryString["DirectSaleID"].ToString();
                    ViewState["ReferenceID"] = Request.QueryString["ReferenceID"].ToString();
                    ViewState["BranchID"] = Request.QueryString["BranchID"].ToString();

                    ViewState["SaleOrderNo"] = Request.QueryString["SaleOrderNo"].ToString();
                    ViewState["SaleOrderID"] = Request.QueryString["SaleOrderID"].ToString();
                    ViewState["SaleOrderReferenceID"] = Request.QueryString["SaleOrderReferenceID"].ToString();
                    ViewState["RefDocSSCID"] = Request.QueryString["RefDocSSCID"].ToString();

                    ViewState["Set_Edit_grdEntitlement"] = false;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCountryOriginGoods, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCountryFinalDestination, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDelivery, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Delivery, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPort, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Port, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayment, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbCountryOriginGoods.SelectedValue = "1"; //--ForIndia
                    cmbDelivery.SelectedValue = "2"; //--CIF
                    cmbPort.SelectedValue = "1"; //Sahara Airport
                    dtpExpiryDate.Text = "Not Applicable";
                    txtPreCarriageby.Text = "N.A";
                    txtPlaceReceiptPrecarrier.Text = "N.A";
                    cmbPayment.SelectedValue = "4";//100 % Advance
                    //txtQuantity.Text = "125 sheets";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFDALicenceNo);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    SetValueFromDataSet();
                }
                catch (Exception ex)
                {

                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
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

            if (Page.IsValid)
            {

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DirectSaleOtherInfo DirectSaleOtherInfo = new DirectSaleOtherInfo();
                    if (Convert.ToInt32(ViewState["InfoID"]) == 0)
                    {
                        DirectSaleOtherInfo.InfoID = 0;
                    }
                    else
                    {
                        DirectSaleOtherInfo.InfoID = Convert.ToInt32(ViewState["InfoID"].ToString() == "" ? "0" : ViewState["InfoID"]);
                    }
                    DirectSaleOtherInfo.SSCID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale);
                    DirectSaleOtherInfo.DirectSaleID = Convert.ToInt32(ViewState["DirectSaleID"]);
                    DirectSaleOtherInfo.ReferenceID = Convert.ToInt32(ViewState["ReferenceID"]);
                    DirectSaleOtherInfo.Consignee = txtConsignee.Text.Trim();
                    DirectSaleOtherInfo.Consignee = txtConsignee.Text.Trim();
                    DirectSaleOtherInfo.Notify_Party = txtNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.Buyer_Other_Than_Consignee = txtBuyerOtherThanConsignee.Text.Trim();
                    DirectSaleOtherInfo.FDA_LicenceNo = txtFDALicenceNo.Text.Trim();
                    DirectSaleOtherInfo.OriginCountryID = Convert.ToInt32(cmbCountryOriginGoods.SelectedValue == "" ? "0" : cmbCountryOriginGoods.SelectedValue);
                    DirectSaleOtherInfo.DestinationCountryID = Convert.ToInt32(cmbCountryFinalDestination.SelectedValue == "" ? "0" : cmbCountryFinalDestination.SelectedValue);
                    DirectSaleOtherInfo.Delivery = cmbDelivery.SelectedItem.Text;
                    DirectSaleOtherInfo.Payment = txtPayment.Text.Trim();
                    DirectSaleOtherInfo.Pre_Carriage = txtPreCarriageby.Text.Trim();
                    DirectSaleOtherInfo.Place_Of_Receipt_Pre_Carriage = txtPlaceReceiptPrecarrier.Text.Trim();
                    DirectSaleOtherInfo.Port_Of_Loading = cmbPort.Text.Trim();
                    DirectSaleOtherInfo.Port_Of_Discharge = txtPortDischarge.Text.Trim();
                    DirectSaleOtherInfo.Final_Destination = txtFinalDestation.Text.Trim();
                    DirectSaleOtherInfo.Marks_And_Nos = txtMarksAndNos.Text.Trim();
                    DirectSaleOtherInfo.No_And_Kind_Pkg = txtNoAndKindofpkg.Content.Trim();
                    DirectSaleOtherInfo.Lot_No = txtLotNo.Text.Trim();
                    //DirectSaleOtherInfo.Manufacturing_Date = Convert.ToDateTime(dtpManufacturingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpManufacturingDate.SelectedDate);
                    //DirectSaleOtherInfo.Expiry_Date = Convert.ToDateTime(dtpExpiryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpExpiryDate.SelectedDate);
                    DirectSaleOtherInfo.Manufacturing_Date = dtpManufacturingDate.Text.Trim();
                    DirectSaleOtherInfo.Expiry_Date = dtpExpiryDate.Text.Trim();
                    DirectSaleOtherInfo.Net_Weight = Convert.ToString(txtNetWeight.Text.Trim());
                    DirectSaleOtherInfo.Gross_Weight = Convert.ToString(txtGrossWeight.Text.Trim());
                    DirectSaleOtherInfo.CreatedbyID = objLogin_Information.LoginUserID;
                    DirectSaleOtherInfo.ModifyByID = objLogin_Information.LoginUserID;
                    DirectSaleOtherInfo.MailID = txtMailID.Text.Trim();
                    DirectSaleOtherInfo.WebSite = txtWebSite.Text.Trim();
                    DirectSaleOtherInfo.OrderDate = objLogin_Information.NullDate;
                    DirectSaleOtherInfo.OrderNumber = "";

                    DirectSaleOtherInfo.ConsigneeName = txtNameConsignee.Text.Trim();
                    DirectSaleOtherInfo.ConsigneeAddress = txtAddressConsignee.Text.Trim();
                    DirectSaleOtherInfo.ConsigneeContactPerson = txtContactPersonConsignee.Text.Trim();
                    DirectSaleOtherInfo.ConsigneeEmailID = txtEmailIDConsignee.Text.Trim();
                    DirectSaleOtherInfo.ConsigneeTaxID = txtTaxIDConsignee.Text.Trim();
                    DirectSaleOtherInfo.ConsigneeContactNo = txtContactNoConsignee.Text.Trim();
                    DirectSaleOtherInfo.NotifyPartyName = txtNameNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.NotifyPartyAddress = txtAddressNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.NotifyPartyContactPerson = txtContactPersonNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.NotifyPartyEmailID = txtEmailIDNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.NotifyPartyTaxID = txtTaxIDNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.NotifyPartyContactNo = txtContactNoNotifyParty.Text.Trim();
                    DirectSaleOtherInfo.BuyerName = txtNameBuyer.Text.Trim();
                    DirectSaleOtherInfo.BuyerAddress = txtAddressBuyes.Text.Trim();
                    DirectSaleOtherInfo.BuyerContactPerson = txtContactPersonBuyers.Text.Trim();
                    DirectSaleOtherInfo.BuyerEmailID = txtEmailIDBuyers.Text.Trim();
                    DirectSaleOtherInfo.BuyerTaxID = txtTaxIDBuyers.Text.Trim();
                    DirectSaleOtherInfo.BuyerContactNo = txtContactNoBuyers.Text.Trim();
                    DirectSaleOtherInfo.AddressID = Convert.ToInt32(cmbAddress.SelectedValue == "" ? "0" : cmbAddress.SelectedValue);
                    DirectSaleOtherInfo.PaymentID = Convert.ToInt32(cmbPayment.SelectedValue == "" ? "0" : cmbPayment.SelectedValue);
                    DirectSaleOtherInfo.Quantity = txtQuantity.Text.Trim();


                    var result = objWS_MaterialManagement.MM_TItemDirectSale_OtherInfo(DirectSaleOtherInfo);
                    if (result == "")
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        SetValueFromDataSet();
                    }

                    else
                    {

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_MaterialManagement = null;

                }


            }
        }


        protected void SetValueFromDataSet()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            txtTransactionNumnber.Text = ViewState["TransactionNumber"].ToString();
            SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TItemDirectSale_OtherInfo_Search(
                 Convert.ToInt32(ViewState["DirectSaleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleID"].ToString()),
                 Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()),
                  Convert.ToInt32(ViewState["BranchID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["BranchID"].ToString()),
                   Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
                 );

            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
            {
                ViewState["InfoID"] = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["InfoID"].ToString());
                hdfInfoID.Value = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["InfoID"].ToString());
            }


            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0 && Convert.ToInt32(ViewState["RefDocSSCID"].ToString() == "" ? "0" : ViewState["RefDocSSCID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder))
            {
                //txtTransactionNumnber.Text = ViewState["SaleOrderNo"].ToString();
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TItemDirectSale_OtherInfo_Search(
                     Convert.ToInt32(ViewState["SaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleOrderID"].ToString()),
                     Convert.ToInt32(ViewState["SaleOrderReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleOrderReferenceID"].ToString()),
                      Convert.ToInt32(ViewState["BranchID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["BranchID"].ToString()),
                       Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder)
                     );
                ViewState["InfoID"] = 0;
                hdfInfoID.Value = "0";
            }

            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
            {
                txtConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Consignee"].ToString());
                txtNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Notify_Party"].ToString());
                txtBuyerOtherThanConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Buyer_Other_Than_Consignee"].ToString());
                txtFDALicenceNo.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["FDA_LicenceNo"].ToString());
                cmbCountryOriginGoods.SelectedValue = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["OriginCountryID"].ToString());
                cmbCountryFinalDestination.SelectedValue = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["DestinationCountryID"].ToString());
                cmbDelivery.SelectedValue = cmbDelivery.Items.FindItemByText(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Delivery"].ToString()).Value;
                //cmbDelivery.SelectedItem.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Delivery"].ToString());


                txtPayment.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Payment"].ToString());
                txtPreCarriageby.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Pre_Carriage"].ToString());
                txtPlaceReceiptPrecarrier.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Place_Of_Receipt_Pre_Carriage"].ToString());
                // txtPortLoading.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Port_Of_Loading"].ToString());
                cmbPort.SelectedValue = cmbPort.Items.FindItemByText(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Port_Of_Loading"].ToString()).Value;
                txtPortDischarge.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Port_Of_Discharge"].ToString());
                txtFinalDestation.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Final_Destination"].ToString());
                txtMarksAndNos.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Marks_And_Nos"].ToString());
                txtNoAndKindofpkg.Content = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["No_And_Kind_Pkg"].ToString());
                txtLotNo.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Lot_No"].ToString());
                dtpManufacturingDate.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Manufacturing_Date"].ToString());
                dtpExpiryDate.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Expiry_Date"].ToString());
                //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Manufacturing_Date"] == DBNull.Value))
                //{
                //    dtpManufacturingDate.SelectedDate = null;
                //}
                //else
                //{
                //    dtpManufacturingDate.SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Manufacturing_Date"]);
                //}

                //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Expiry_Date"] == DBNull.Value))
                //{
                //    dtpExpiryDate.SelectedDate = null;
                //}
                //else
                //{
                //    dtpExpiryDate.SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Expiry_Date"]);
                //}
                txtNetWeight.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Net_Weight"].ToString();
                txtGrossWeight.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Gross_Weight"].ToString();
                lblCreatedBy.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["CreatedbyID"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["CreationDate"].ToString());
                lblModifyBy.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ModifyByID"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ModificationDate"].ToString());
                txtMailID.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["MailID"].ToString());
                txtWebSite.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["WebSite"].ToString());

                txtNameConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ConsigneeName"].ToString());
                txtAddressConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ConsigneeAddress"].ToString());
                txtContactPersonConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ConsigneeContactPerson"].ToString());
                txtEmailIDConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ConsigneeEmailID"].ToString());
                txtTaxIDConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ConsigneeTaxID"].ToString());
                txtContactNoConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["ConsigneeContactNo"].ToString());


                txtNameNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["NotifyPartyName"].ToString());
                txtAddressNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["NotifyPartyAddress"].ToString());
                txtContactPersonNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["NotifyPartyContactPerson"].ToString());
                txtEmailIDNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["NotifyPartyEmailID"].ToString());
                txtTaxIDNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["NotifyPartyTaxID"].ToString());
                txtContactNoNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["NotifyPartyContactNo"].ToString());

                txtNameBuyer.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["BuyerName"].ToString());
                txtAddressBuyes.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["BuyerAddress"].ToString());
                txtContactPersonBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["BuyerContactPerson"].ToString());
                txtEmailIDBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["BuyerEmailID"].ToString());
                txtTaxIDBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["BuyerTaxID"].ToString());
                txtContactNoBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["BuyerContactNo"].ToString());

                cmbPayment.SelectedValue = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["PaymentID"].ToString());
                cmbAddress.SelectedValue = (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["AddressID"].ToString());
                txtQuantity.Text= (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DirectSale_OtherInfo].Rows[0]["Quantity"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFDALicenceNo);


            }
            else
            {
                if (SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count != 0)
                {
                    txtConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["Address"].ToString());
                    txtNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["Address"].ToString());
                    txtBuyerOtherThanConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["Address"].ToString());
                }

                //Set Shipping Address
                if (SQL_MyDataSet_Detail_Information.Tables[2].Rows.Count != 0)
                {

                    txtNameConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["CustomerName"].ToString());
                    txtAddressConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["FullAddress"].ToString());
                    txtContactPersonConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["ContactPerson"].ToString());
                    txtEmailIDConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["Email"].ToString());
                    txtTaxIDConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["TaxID"].ToString());
                    txtContactNoConsignee.Text = (SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["MobileNumber"].ToString());
                }

                //Set Billing Address
                if (SQL_MyDataSet_Detail_Information.Tables[3].Rows.Count != 0)
                {
                    txtNameNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["CustomerName"].ToString());
                    txtAddressNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["FullAddress"].ToString());
                    txtContactPersonNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["ContactPerson"].ToString());
                    txtEmailIDNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["Email"].ToString());
                    txtTaxIDNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["TaxID"].ToString());
                    txtContactNoNotifyParty.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["MobileNumber"].ToString());

                    txtNameBuyer.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["CustomerName"].ToString());
                    txtAddressBuyes.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["FullAddress"].ToString());
                    txtContactPersonBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["ContactPerson"].ToString());
                    txtEmailIDBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["Email"].ToString());
                    txtTaxIDBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["TaxID"].ToString());
                    txtContactNoBuyers.Text = (SQL_MyDataSet_Detail_Information.Tables[3].Rows[0]["MobileNumber"].ToString());
                }

                SQL_MyDataSet_Detail_Information = null;
                ajxmngr.Alert("No Other Information Found For This Sales Invoice.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFDALicenceNo);
            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

            try
            {
                Clear_Page_Control();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConsignee);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        private void Clear_Page_Control()
        {
            cmbPayment.SelectedValue = "0";
            cmbAddress.SelectedValue = "0";

            txtConsignee.Text = "";
            txtNotifyParty.Text = "";
            txtBuyerOtherThanConsignee.Text = "";
            txtFDALicenceNo.Text = "";
            cmbCountryOriginGoods.SelectedValue = "0";
            cmbCountryFinalDestination.SelectedValue = "0";
            cmbDelivery.SelectedItem.Text = "";
            cmbDelivery.SelectedValue = "0";
            txtPayment.Text = "";
            txtPreCarriageby.Text = "";
            txtPlaceReceiptPrecarrier.Text = "";
            cmbPort.SelectedValue = "0";
            txtPortDischarge.Text = "";
            txtFinalDestation.Text = "";
            txtMarksAndNos.Text = "";
            txtNoAndKindofpkg.Content = "";
            txtLotNo.Text = "";
            txtMailID.Text = "";
            txtWebSite.Text = "";
            dtpManufacturingDate.Text = "";
            dtpExpiryDate.Text = "";
            txtNetWeight.Text = "";
            txtGrossWeight.Text = "";

            txtNameConsignee.Text = "";
            txtAddressConsignee.Text = "";
            txtContactPersonConsignee.Text = "";
            txtEmailIDConsignee.Text = "";
            txtTaxIDConsignee.Text = "";
            txtContactNoConsignee.Text = "";

            txtNameNotifyParty.Text = "";
            txtAddressNotifyParty.Text = "";
            txtContactPersonNotifyParty.Text = "";
            txtEmailIDNotifyParty.Text = "";
            txtTaxIDNotifyParty.Text = "";
            txtContactNoNotifyParty.Text = "";

            txtNameBuyer.Text = "";
            txtAddressBuyes.Text = "";
            txtContactPersonBuyers.Text = "";
            txtEmailIDBuyers.Text = "";
            txtTaxIDBuyers.Text = "";
            txtContactNoBuyers.Text = "";
            txtQuantity.Text = "";


        }


        #region Assets Associated Information

        protected void grdEntitlement_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdEntitlement"]) == true)
            {
                for (int i = 0; i < grdEntitlement.Items.Count; i++)
                {
                    grdEntitlement.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdEntitlement"] = false;
                grdEntitlement.Rebind();
            }
        }

        protected void grdEntitlement_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEntitlement, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
        }

        protected void grdEntitlement_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEntitlement.DataSource = (ViewState["Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    objWS_MaterialManagement.Save_Entitlement_Information((ViewState["Dataset_MySQLDataSet"] as DataSet));
                    //grdEntitlement.DataSource = objWS_MaterialManagement.Search_Asset_Associated_Information(
                    //(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                    //grdEntitlement.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnEntitlement);
                    ajxmngr.Alert("Information update successfuly.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        protected void btnEntitlement_click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_grdEntitlement"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQLDataSet = new DataSet();
                Dataset_MySQLDataSet = objWS_MaterialManagement.Search_Entitlement_Information
                                        (Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale),
                                        Convert.ToInt32(ViewState["DirectSaleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleID"].ToString()),
                                        Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()));

                grdEntitlement.DataSource = Dataset_MySQLDataSet;
                grdEntitlement.DataBind();
                ViewState["Dataset_MySQLDataSet"] = Dataset_MySQLDataSet;
                if (Dataset_MySQLDataSet.Tables[0].Rows.Count > 0)
                {
                    tltpEntitlement.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEntitlement);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnEntitlement);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdEntitlement.Items.Count; i++)
                {

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Entitlement"] = (grdEntitlement.Items[i]["Entitlement"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdEntitlement.Items[i]["Entitlement"].Controls[0] as TextBox).Text;

                    //if ((grdEntitlement.Items[i]["PurchaseDate"].Controls[0] as RadDatePicker).SelectedDate != null)
                    //{
                    //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseDate"] = (grdEntitlement.Items[i]["PurchaseDate"].Controls[0] as RadDatePicker).SelectedDate;
                    //}
                }
                ViewState["Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnnextConsignee_Click(object sender, EventArgs e)
        {
            txtNameNotifyParty.Text = txtNameConsignee.Text.Trim();
            txtAddressNotifyParty.Text = txtAddressConsignee.Text.Trim();
            txtContactPersonNotifyParty.Text = txtContactPersonConsignee.Text.Trim();
            txtEmailIDNotifyParty.Text = txtEmailIDConsignee.Text.Trim();
            txtTaxIDNotifyParty.Text = txtTaxIDConsignee.Text.Trim();
            txtContactNoNotifyParty.Text = txtContactNoConsignee.Text.Trim();
        }

        protected void btnnextNotifyParty_Click(object sender, EventArgs e)
        {
            txtNameBuyer.Text = txtNameNotifyParty.Text.Trim();
            txtAddressBuyes.Text = txtAddressNotifyParty.Text.Trim();
            txtContactPersonBuyers.Text = txtContactPersonNotifyParty.Text.Trim();
            txtEmailIDBuyers.Text = txtEmailIDNotifyParty.Text.Trim();
            txtTaxIDBuyers.Text = txtTaxIDNotifyParty.Text.Trim();
            txtContactNoBuyers.Text = txtContactNoNotifyParty.Text.Trim();
        }

        #endregion
    }
}