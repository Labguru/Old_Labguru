<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TSaleOrder_OtherInformation.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TSaleOrder_OtherInformation" Theme="MetaCubeSkin" StylesheetTheme="SalesDistributionSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script src="../Scripts/Script.js" type="text/javascript"></script>

        <script src="../Scripts/Script_New.js" type="text/javascript"></script>

        <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

        <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

        <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
        <style type="text/css">
               .arrow {
                  border: solid black;
                  border-width: 0 3px 3px 0;
                  display: inline-block;
                  padding: 3px;
                  height: 11px;
                  width: 11px;
                }

                .right {
                  transform: rotate(-45deg);
                  -webkit-transform: rotate(-45deg);
                }


            </style>
                <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            
        </script>

    </telerik:RadScriptBlock>
</head>


<body>
    <form id="frmotherInfo" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="false" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOtherInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCountryOriginGoods" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCountryFinalDestination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                 <telerik:AjaxSetting AjaxControlID="btnnextConsignee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtNameNotifyParty" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAddressNotifyParty" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactPersonNotifyParty" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmailIDNotifyParty" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTaxIDNotifyParty" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactNoNotifyParty" UpdatePanelRenderMode="Inline" />

                
                    </UpdatedControls>
                </telerik:AjaxSetting>

                 <telerik:AjaxSetting AjaxControlID="btnnextNotifyParty">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtNameBuyer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAddressBuyes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactPersonBuyers" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmailIDNotifyParty" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTaxIDBuyers" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactNoBuyers" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                

                

            </AjaxSettings>

        </telerik:RadAjaxManager>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="OTHER INFORMATION" SkinID="ScreenInformation"
                        class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <%--<asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>--%>
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlOtherInfo" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <asp:HiddenField ID="hdfInfoID" runat="server" />

                            <td>
                                <asp:Label ID="lblTransactionNumnber" runat="server" Text="Order no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTransactionNumnber" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    ReadOnly="true">
                                </telerik:RadTextBox>

                            </td>

                             <td>
                                <asp:Label ID="lblAddressType" runat="server" Text="Exporter Address" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAddress" runat="server" SkinID="SalesDistribution_Combo" TabIndex="-1">
                                    <Items>
                                        <telerik:RadComboBoxItem Text=" " Value="0"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Shipping Address" Value="1" ></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Billing Address" Value="2"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                 <asp:Label ID="lblQuantity" runat="server" Text="Quantity" ></asp:Label>
                            </td>
                            <td>
                               <%-- <telerik:RadTextBox ID="txtQuantity" AutoCompleteType="Disabled" runat="server" Text="125"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="1" minvalue="" >
                                </telerik:RadTextBox>--%>

                               <telerik:RadNumericTextBox runat="server" ID="txtQuantity" MinValue="0" Value="125" SkinID="SalesDistribution_Text_Mid">
                                    <NumberFormat GroupSeparator="" DecimalDigits="0" AllowRounding="true"   KeepNotRoundedValue="false"  />
                               </telerik:RadNumericTextBox>
                            </td>

                            <td style="display:none">
                                <asp:Label ID="lblFDA_LicenceNo" runat="server" Text="FDA Licence No" Visible="false"></asp:Label>
                            </td>
                            <td style="display:none">
                                <telerik:RadTextBox ID="txtFDALicenceNo" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="1" Visible="false">
                                </telerik:RadTextBox>

                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblCountryoforiginofgoods" runat="server" Text="Country of origin of goods"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCountryOriginGoods" runat="server" SkinID="SalesDistribution_Combo" AutoPostBack="true" TabIndex="2">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblCountryFinalDestination" runat="server" Text="Country of final Destination"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCountryFinalDestination" runat="server" SkinID="SalesDistribution_Combo" AutoPostBack="true" TabIndex="3">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblDelivery" runat="server" Text="Delivery"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDelivery" runat="server" SkinID="SalesDistribution_Combo" TabIndex="4">
                                </telerik:RadComboBox>

                            </td>
                            <td style="display:none;">
                                <asp:Label ID="lblPaymentold" runat="server" Text="Payment Term"></asp:Label>
                            </td>
                            <td style="display:none;">
                                <telerik:RadTextBox ID="txtPayment" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="5">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPaymentnew" runat="server" Text="Payment"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayment" runat="server" SkinID="SalesDistribution_Combo" TabIndex="5"
                                    DropDownWidth="210px">
                                </telerik:RadComboBox>

                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPreCarriageby" runat="server" Text="Pre-Carriage by"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPreCarriageby" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="6">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblPlaceReceiptPrecarrier" runat="server" Text="Place of Receipt by Pre-carrier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPlaceReceiptPrecarrier" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="7">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblPort" runat="server" Text="Port of Loading"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPort" runat="server" SkinID="SalesDistribution_Combo" TabIndex="8">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblPortDischarge" runat="server" Text="Port of Discharge"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPortDischarge" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="9">
                                </telerik:RadTextBox>

                            </td>
                        </tr>


                        <tr>
                            <td>
                                <asp:Label ID="lblFinalDestation" runat="server" Text="Final Destination"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFinalDestation" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="10">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblMarksandNos" runat="server" Text="Marks & Nos./"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMarksAndNos" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="11">
                                </telerik:RadTextBox>

                            </td>
                           <%-- <td>
                                <asp:Label ID="lblNoKindofpkg" runat="server" Text="No. & Kind of pkg."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNoAndKindofpkg" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="12">
                                </telerik:RadTextBox>

                            </td>--%>
                              <td>
                                <asp:Label ID="labWebSite" runat="server" Text="Web Site"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtWebSite" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="12">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblLotNo" runat="server" Text="Lot No"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtLotNo" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="13">
                                </telerik:RadTextBox>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblManufacturingDate" runat="server" Text="Mfg Date"></asp:Label>
                            </td>
                           <%-- <td>
                                <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpManufacturingDate" runat="server" TabIndex="14">
                                </telerik:RadDatePicker>
                            </td>--%>
                           <td>
                                <telerik:RadTextBox ID="dtpManufacturingDate" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="14">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblExpiryDate" runat="server" Text="Exp Date"></asp:Label>
                            </td>
                           <%-- <td>
                                <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpExpiryDate" runat="server" TabIndex="15">
                                </telerik:RadDatePicker>
                            </td>--%>
                             <td>
                                <telerik:RadTextBox ID="dtpExpiryDate" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="15">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblNetWeight" runat="server" Text="Net Weight"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNetWeight" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="16">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblGrossWeight" runat="server" Text="Gross Weight"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtGrossWeight" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="17">
                                </telerik:RadTextBox>

                            </td>
                        </tr>


                        <tr>
                            <td>
                                <asp:Label ID="labOrderDate" runat="server" Text="Order Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpOrderDate" runat="server" TabIndex="18">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblOrderNo" runat="server" Text="Orde No"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrderNumber" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="19">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblMailID" runat="server" Text="Mail ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMailID" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="20">
                                </telerik:RadTextBox>

                            </td>
                          <%--  <td>
                                <asp:Label ID="labWebSite" runat="server" Text="Web Site"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtWebSite" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="17">
                                </telerik:RadTextBox>

                            </td>--%>
                        </tr>
                        <tr style="display:none;">
                            <td>
                                <asp:Label ID="lblConsignee" runat="server" Text="Consignee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtConsignee" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="21" TextMode="MultiLine" Rows="4">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblNotify_Party" runat="server" Text="Notify Party"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNotifyParty" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="22" TextMode="MultiLine" Rows="4">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="lblBuyer_Other_Than_Consignee" runat="server" Text="Buyer's if other than consignee "></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBuyerOtherThanConsignee" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="23" TextMode="MultiLine" Rows="4">
                                </telerik:RadTextBox>

                            </td>
                             
                        </tr>
                        <tr>
                             <td colspan="2">
                                <asp:Label ID="Label3" runat="server" Text="Consignee" SkinID="RequiredField"  Font-Size="Large"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label4" runat="server" Text="Notify Party" SkinID="RequiredField" Font-Size="Large"></asp:Label>
                            </td>
                             <td colspan="2">
                                <asp:Label ID="Label5" runat="server" Text="Buyer's if other than consignee" SkinID="RequiredField" Font-Size="Large"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblNameConsignee" runat="server" Text="Name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNameConsignee" runat="server"
                                     AutoCompleteType="Disabled"
                                    SkinID="SalesDistribution_Text_Mid"
                                      TextMode="MultiLine" Rows="2">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNameNotifyParty" runat="server"
                                    AutoCompleteType="Disabled"
                                    SkinID="SalesDistribution_Text_Mid"
                                      TextMode="MultiLine" Rows="2">

                                </telerik:RadTextBox>
                            </td>
                             <td>
                                 <asp:Label ID="Label2" runat="server" Text="Name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNameBuyer" runat="server"
                                    AutoCompleteType="Disabled"
                                    SkinID="SalesDistribution_Text_Mid"
                                      TextMode="MultiLine" Rows="2">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNoKindofpkg" runat="server" Text="No. & Kind of pkg."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNoAndKindofpkg" AutoCompleteType="Disabled" runat="server"
                                    SkinID="SalesDistribution_Text_Mid"
                                    TabIndex="24"   TextMode="MultiLine" Rows="4">
                                </telerik:RadTextBox>

                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAddressConsignee" runat="server" Text="Address"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAddressConsignee" runat="server" TextMode="MultiLine"
                                     SkinID="SalesDistribution_Text_Mid"
                                      Rows="4">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAddressNotify" runat="server" Text="Address"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAddressNotifyParty" runat="server" TextMode="MultiLine"
                                     SkinID="SalesDistribution_Text_Mid"
                                      Rows="4">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAddressBuyers" runat="server" Text="Address"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAddressBuyes" runat="server" TextMode="MultiLine"
                                    SkinID="SalesDistribution_Text_Mid"
                                      Rows="4">

                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblContactPersonConsignee" runat="server" Text="Contact Person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtContactPersonConsignee" runat="server" SkinID="SalesDistribution_Text_Mid" >

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblContactPersonNotifyParty" runat="server" Text="Contact Person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtContactPersonNotifyParty" runat="server"  SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblContactPersonBuyer" runat="server" Text="Contact Person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtContactPersonBuyers" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblContactNoConsignee" runat="server" Text="Contact No"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtContactNoConsignee" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblContactNoNotifyParty" runat="server" Text="Contact No"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtContactNoNotifyParty" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblContactNoBuyres" runat="server" Text="Contact No"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtContactNoBuyers" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblEmailIDConsignee" runat="server" Text="Email ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmailIDConsignee" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEmailIDNotifyParty" runat="server" Text="Email ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmailIDNotifyParty" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEmailIDBuyers" runat="server" Text="Email ID" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmailIDBuyers" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTaxIDConsignee" runat="server" Text="Tax ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTaxIDConsignee" runat="server" SkinID="SalesDistribution_Text_Mid">
                                    </telerik:RadTextBox>
                                <%--</telerik:RadTextBox><asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TabIndex="3" />--%>
                            </td>
                                
                            
                            <td>
                                <asp:Label ID="lblTaxIDNotifyParty" runat="server" Text="Tax ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTaxIDNotifyParty" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblTaxIDBuyers" runat="server" Text="Tax ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTaxIDBuyers" runat="server" SkinID="SalesDistribution_Text_Mid">

                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                             <td></td>
                              <td></td>
                             <td>
                                <asp:Button ID="btnnextConsignee" runat="server" Text="Cpoy To" CssClass="btn_TurGreen"
                                       OnClick="btnnextConsignee_Click" />
                                 
                            </td>
                             <td></td>
                            <td colspan="2">
                               
                                <asp:Button ID="btnnextNotifyParty" runat="server" Text="Cpoy To" CssClass="btn_TurGreen"
                                       OnClick="btnnextNotifyParty_Click"/>
                            </td>
                            
                        </tr>
                    </table>
                </asp:Panel>
            </div>

            <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
                runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
                Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1" align="right">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td class="TD2">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td class="TD3" align="right">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td class="TD4">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </telerik:RadToolTip>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                CommandName="Save" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                                TabIndex="25" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="22" Visible="false" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>

        </div>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>


    </form>

</body>
</html>
