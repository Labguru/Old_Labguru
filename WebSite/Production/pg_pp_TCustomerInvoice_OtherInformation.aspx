<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TCustomerInvoice_OtherInformation.aspx.cs" Inherits="DentaSoft.Production.pg_pp_TCustomerInvoice_OtherInformation"
     Theme="DentaSoftSkin" StylesheetTheme="PagesSkin"%>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
       <title></title>
        <telerik:RadScriptBlock ID="rsbScript" runat="server">
                <script src="../Scripts/Script.js" type="text/javascript"></script>

                <script src="../Scripts/Script_New.js" type="text/javascript"></script>

                <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

                <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

                <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

            <script type="text/javascript">

                function centerLoadingPanel() {
                    centerElementOnScreen($get("<%= rlpOtherInfo.ClientID %>"));
                }

            </script>
        </telerik:RadScriptBlock>
    </head>

    <body>
        <form id="frmOtherInfo" runat="server" defaultbutton="btnrdwinClose">
            <telerik:RadScriptManager ID="rsmOtherInfo" runat="server" AsyncPostBackTimeout="0">
            </telerik:RadScriptManager> 
            <telerik:RadAjaxLoadingPanel ID="rlpOtherInfo" runat="server" IsSticky="true">
                <asp:Image ID="imgLoading" runat="server" ImageUrl="~/Image/loading.gif" />
            </telerik:RadAjaxLoadingPanel>

            <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
                OnAjaxRequest="ajxmnger_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd" 
                EnablePageHeadUpdate="false" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="rlpOtherInfo" >
                <AjaxSettings>

                </AjaxSettings>

            </telerik:RadAjaxManager>

            <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width:thin">
                <tr>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" Text="OTHER INFORMATION" SkinID="ScreenInformation"
                            class="Screen_HeaderInformation" ></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                        <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                        <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table>
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <asp:Panel ID="pnlOtherInfo" runat="server">
                        <table class="PanelTable" border="0" cellspacing="2" cellpadding="2">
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
                                <asp:HiddenField ID="hdnInfoID" runat="server" />    
                                <td>
                                    <asp:Label ID="lblTransactionNumber" runat="server" Text="Invoice No."></asp:Label>
                                </td>
                                 <td>
                                    <telerik:RadTextBox ID="txtTransactionNumber" runat="server" AutoCompleteType="Disabled"
                                        SkinID="Pages_Text_Mid" ReadOnly="true" ></telerik:RadTextBox>
                                 </td>                         

                           </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblCountryOriginGoods" runat="server" Text="Country of origin of goods"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbCountryOriginGoods" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                        TabIndex="2"></telerik:RadComboBox>
                                </td>
                                 <td>
                                     <asp:Label ID="lblCountryFinalDestination" runat="server" Text="Country of Final Destination"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadComboBox ID="cmbCountryFinalDestination" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                         TabIndex="3"></telerik:RadComboBox>
                                 </td>
                                
                                 <td>
                                    <asp:Label ID="lblDelivery" runat="server" Text="Delivery Terms"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbDelivery" runat="server" SkinID="Pages_Combo" 
                                        TabIndex="4"></telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblPayment" runat="server" Text="Payment Terms"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbPayment" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                        TabIndex="5"></telerik:RadComboBox>
                                </td>
                                 
                            </tr>
                            <tr>
                                
                            </tr>
                             <tr>
                                  <td>
                                    <asp:Label ID="lblPort" runat="server" Text="Port of Loading"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadComboBox ID="cmbPort" runat="server" SkinID="Pages_Combo" AutoPostBack="true" TabIndex="6">
                                     </telerik:RadComboBox>

                                 </td>
                                 <td>
                                     <asp:Label ID="lblPortDischarge" runat="server" Text="Port of Discharge"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtPortDischarge" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="7">
                                     </telerik:RadTextBox>

                                 </td>
                                
                                 <td>
                                     <asp:Label ID="lblMarksandNos" runat="server" Text="Marks & Nos./"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtMarksAndNos" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="9">
                                     </telerik:RadTextBox>

                                 </td>
                                  <td>
                                     <asp:Label ID="lblLotNo" runat="server" Text="Lot No"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtLotNo" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="11">
                                     </telerik:RadTextBox>

                                 </td>                              
                            </tr>
                            <tr>                                 
                                 <td>
                                     <asp:Label ID="lblNetWeight" runat="server" Text="Net Weight"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtNetWeight" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="13">
                                     </telerik:RadTextBox>

                                 </td>
                                <td>
                                    <asp:Label ID="lblGrossWeight" runat="server" Text="Gross Weight"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtGrossWeight" AutoCompleteType="Disabled" runat="server"
                                        SkinID="Pages_Text_Mid"
                                        TabIndex="10">
                                    </telerik:RadTextBox>

                                </td>
                                <td>
                                    <asp:Label ID="lblExpiryDate" runat="server" Text="Expiry Date"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="dtpExpiryDate" AutoCompleteType="Disabled" runat="server"
                                        SkinID="Pages_Text_Mid"
                                        TabIndex="12">
                                    </telerik:RadTextBox>

                                </td>
                                 <td>
                                     <asp:Label ID="lblFinalDestation" runat="server" Text="Final Destination"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtFinalDestation" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="8">
                                     </telerik:RadTextBox>

                                 </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblUOM" runat="server" Text="UOM"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtUOM" AutoCompleteType="Disabled" runat="server"
                                        SkinID="Pages_Text_Mid"
                                        TabIndex="9">
                                    </telerik:RadTextBox>

                                </td>
                                 <td>
                                     <asp:Label ID="lblTotalPkgs" runat="server" Text="Total Pkgs"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtTotalPkgs" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="10">
                                     </telerik:RadTextBox>

                                 </td>
                                 <td>
                                     <asp:Label ID="lblIntWayBillNo" runat="server" Text="International Waybill No"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtIntWaybillNo" AutoCompleteType="Disabled" runat="server"
                                         SkinID="Pages_Text_Mid"
                                         TabIndex="11">
                                     </telerik:RadTextBox>

                                 </td>
                            </tr>
                            <tr><td><br /></td></tr>
                             <tr>
                                  <td colspan="2">
                                     <asp:Label ID="Label3" runat="server" Text="Consignee/Delivery" SkinID="RequiredField"  Font-Size="Large"></asp:Label>
                                 </td>
                                 <td colspan="2">
                                     <asp:Label ID="Label4" runat="server" Text="Notify Party" SkinID="RequiredField" Font-Size="Large"></asp:Label>
                                 </td>
                             </tr>

                             <tr>
                                 <td>
                                     <asp:Label ID="lblNameConsignee" runat="server" Text="Name"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtNameConsignee" runat="server"
                                          AutoCompleteType="Disabled"
                                         SkinID="Pages_Text_Mid"
                                           TextMode="MultiLine" Rows="2">
                                     </telerik:RadTextBox>
                                 </td>
                                 <td>
                                     <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtNameNotifyParty" runat="server"
                                         AutoCompleteType="Disabled"
                                         SkinID="Pages_Text_Mid"
                                           TextMode="MultiLine" Rows="2">

                                     </telerik:RadTextBox>
                                 </td>
                             

                             </tr>
                             <tr>
                                 <td>
                                     <asp:Label ID="lblAddressConsignee" runat="server" Text="Address"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtAddressConsignee" runat="server" TextMode="MultiLine"
                                          SkinID="Pages_Text_Mid"
                                           Rows="4">

                                     </telerik:RadTextBox>
                                 </td>
                                 <td>
                                     <asp:Label ID="lblAddressNotify" runat="server" Text="Address"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtAddressNotifyParty" runat="server" TextMode="MultiLine"
                                          SkinID="Pages_Text_Mid"
                                           Rows="4">

                                     </telerik:RadTextBox>
                                 </td>
                              
                             </tr>
                             <tr>
                                 <td>
                                     <asp:Label ID="lblContactNoConsignee" runat="server" Text="Contact No"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtContactNoConsignee" runat="server" SkinID="Pages_Text_Mid">

                                     </telerik:RadTextBox>
                                 </td>
                                 <td>
                                     <asp:Label ID="lblContactNoNotifyParty" runat="server" Text="Contact No"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtContactNoNotifyParty" runat="server" SkinID="Pages_Text_Mid">

                                     </telerik:RadTextBox>
                                 </td>
                                 
                             </tr>
                             <tr>
                                  <td></td>
                                   <td></td>
                                  <td>
                                     <asp:Button ID="btnCopyConsignee" runat="server" Text="Copy To" CssClass="btn_TurGreen" OnClick="btnCopyConsignee_Click" />
          
                                 </td>                                                  
                             </tr>
                            <tr><td><br /></td></tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBankDetails" runat="server" Text="Bank Details" SkinID="RequiredField" Font-Size="Large"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblBenBankName" runat="server" Text="Beneficiary Bank Name"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtBenBankName" runat="server" SkinID="Pages_Text_Mid"></telerik:RadTextBox>
                                </td>
                                 <td>
                                     <asp:Label ID="lblBenName" runat="server" Text="Beneficiary Name"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtBenName" runat="server" SkinID="Pages_Text_Mid"></telerik:RadTextBox>
                                 </td>
                            </tr>
                             <tr>
                                 <td>
                                     <asp:Label ID="lblBenAccountNo" runat="server" Text="Beneficiary Account Number"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtBenAccountNo" runat="server" SkinID="Pages_Text_Mid"></telerik:RadTextBox>
                                 </td>
                                  <td>
                                      <asp:Label ID="lblBenSwiftCode" runat="server" Text="Beneficiary Swift Code"></asp:Label>
                                  </td>
                                  <td>
                                      <telerik:RadTextBox ID="txtBenSwiftCode" runat="server" SkinID="Pages_Text_Mid"></telerik:RadTextBox>
                                  </td>
                             </tr>
                            <tr>
                                <td>
                                     <asp:Label ID="lblBankAddress" runat="server" Text="Bank Address"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtBankAddress" runat="server" SkinID="Pages_Text_Mid" 
                                        TextMode="MultiLine" Rows="4"></telerik:RadTextBox>
                                </td>
                            </tr>
                             <tr>
                                 <td>
                                     <asp:Label ID="lblIntBankName" runat="server" Text="Intermediary Bank Name"></asp:Label>
                                 </td>
                                 <td>
                                     <telerik:RadTextBox ID="txtIntBankName" runat="server" SkinID="Pages_Text_Mid"></telerik:RadTextBox>
                                 </td>
                                  <td>
                                      <asp:Label ID="lblSwiftCode" runat="server" Text="SwiftCode"></asp:Label>
                                  </td>
                                  <td>
                                      <telerik:RadTextBox ID="txtSwiftCode" runat="server" SkinID="Pages_Text_Mid"></telerik:RadTextBox>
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
                                       TabIndex="21" />
                                   <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                       Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="22" />
                               </asp:Panel>
                           </td>
                       </tr>
                   </table>

            </div>

             <telerik:RadWindowManager ID="rdwinOpen" runat="server">
               </telerik:RadWindowManager>
            <asp:Button ID="btnrdwinClose" runat="server" OnClick="btnrdwinClose_Click" Style="display:none;" />
            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
        </form>
    </body>
</html>