<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_MTermsAndConditions.aspx.cs" Inherits="DentaSoft.Account.pg_pm_acc_MTermsAndConditions" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script>
      
</head>
<body id="body1" runat="server">
    <form id="frmMTermsAndCondition" runat="server">
        
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Finance_Screen_Image.gif" />
                    </td>
                    <td  class ="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[TERMS AND CONDITION] : The value of the conditions contained in a condition table.
"></asp:Label>
                    </td>
                    <td class ="Screen_Help" align ="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt = "" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />  
                    </td>
                </tr>
            </table>
            
            <br />
            
            <div class="Control_Holder_Head">
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Supplier Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
            	<div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblSupplierCodeCap" runat="server" Text="Supplier code" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="lblSupplierCode" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblSupplierNameCap" runat="server" Text="Supplier name" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="lblSupplierName" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Order Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
            	<div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblPONumberCap" runat="server" Text="PO Number" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="lblPONumber" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblDocumentDateCap" runat="server" Text="Document date" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="lblDocumentDate" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblModeOfPayment" runat="server" Text="Mode of payment"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbModeOfPayment" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox> 
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblVendorReferenceNumber" runat="server" Text="Vendor reference number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtVendorReferenceNumber" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblModeOfDespatch" runat="server" Text="Mode of despatch"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbModeOfDespatch" runat="server" SkinID="Finance_Mid_Combo">
                                </telerik:RadComboBox> 
                            </td>
                            <td align="right">
                                <asp:Label ID="lblINCOTerm" runat="server" Text="INCO term"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbINCOTerm" runat="server" SkinID="Finance_Mid_Combo">
                                    </telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblFreightBorneBy" runat="server" Text="Freight borne by"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbFreightBorneBy" runat="server" SkinID="Finance_Mid_Combo">
                                    </telerik:RadComboBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblFWAgentName" runat="server" Text="FW Agent name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFWAgentName" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblFWAgentAddress" runat="server" Text="FW agent address"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFWAgentAddress" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblInsuranceBorneBy" runat="server" Text="Insurance borne by"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbInsuranceBorneBy" runat="server" SkinID="Finance_Mid_Combo">
                                    </telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblInsuranceCOName" runat="server" Text="Insurance CO name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInsuranceCOName" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblInsuranceCOAdd" runat="server" Text="Insurance CO add"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="InsuranceCOAdd" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblCIAgentName" runat="server" Text="CI agent name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCIAgentName" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblCIAgentAddress" runat="server" Text="CI agent address"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCIAgentAddress" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblTransShipment" runat="server" Text="Trans shipment"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTransShipment" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblLCNo" runat="server" Text="LC number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtLCNo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblLCDate" runat="server" Text="LC date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpLCDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblLCValue" runat="server" Text="LC value"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtLCValue" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblLCValueTill" runat="server" Text="LC value till"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpLCValueTill" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblOtherTerms" runat="server" Text="Other terms"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOtherTerms" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblRequiredCertificates" runat="server" Text="Required cretificates"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRequiredCertificates" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Invoice Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
            	<div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblInvoiceNumberCap" runat="server" Text="Invoice Number" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="InvoiceNumber" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td style="width:200px" align = "right" >
                                <asp:Label ID="lblInvoiceDateCap" runat="server" Text="Invoice date" ></asp:Label>
                            </td> 
                            <td style="width:300px">
                                <asp:Label ID="lblInvoiceDate" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRemark" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                            <td align = "right">
                                <asp:Label ID="lblGRNumberCap" runat="server" Text="GR Number" ></asp:Label>
                            </td> 
                            <td>
                                <asp:Label ID="lblGRNumber" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblGRDateCap" runat="server" Text="GR date" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblGRDate" runat="server" SkinID="Finance_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblPackingDetail" runat="server" Text="Packing detail"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPackingDetail" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblGrossWeight" runat="server" Text="Gross weight"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtGrossWeight" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblNetWeight" runat="server" Text="Net weight"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtNetWeight" runat="server"  SkinID="Finance_Mid_Text"></telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblWeightofMarginProduct" runat="server" Text="Weight of margin product"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtWeightofMarginProduct" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblVesselNumber" runat="server" Text="Vessel / Voyage / Flag no"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtVesselNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblShippingBillNumber" runat="server" Text="Shipping bill number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtShippingBillNumber" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblShippingBillDate" runat="server" Text="Shipping bill date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpShippingBillDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblOnBoardDate" runat="server" Text="On board date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpOnBoardDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                            <td align="right" >
                                <asp:Label ID="lblASNNo" runat="server" Text="ASN number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtASNNo" runat="server" SkinID="Finance_Mid_Text"></telerik:RadTextBox> 
                            </td>
                        </tr>
                        <tr>
                            <td align="right" >
                                <asp:Label ID="lblASNDate" runat="server" Text="ASN date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpASNDate" runat="server" SkinID="Finance_Mid_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td align="right" style="width:20%" > 
                                <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblCreatedBy" runat="server" ></asp:Label>
                            </td>
                            <td align="right" style="width:35%">
                                <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblCreationDate" runat="server"  ></asp:Label>
                            </td>
                         </tr>
                         <tr>
                            <td align="right">
                                <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblModifyBy" runat="server"  ></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : " ></asp:Label>
                            </td>
                            <td align = "left">
                                <asp:Label ID="lblModificationDate" runat="server"  ></asp:Label>
                            </td>
                         </tr>
                    </table>
                </div>
            </div>
            
	        <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Finance_Tiny_TextBox_For_RecordCount" DataType="System.Int32">
                                    </telerik:RadNumericTextBox>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" onclick="lnkbtnNext_Click" Text =">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" onclick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton> 
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" CommandName = "Refresh" onclick="btnRefresh_Click"/>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" CommandName = "Search" onclick="btnSearch_Click"/> <%--OnClientClick="ShowConfirmation()"--%>
                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Width="40px" CommandName = "Print"/>
                            <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button" Width="85px" CommandName = "SaveAndPrint" ValidationGroup="SavingValidation"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button" Width="70px" CommandName="Authorize"/>
                            <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button" Width="87px" CommandName="SaveAndAuthorize"/>
                            <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" CommandName="Reverse"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" ValidationGroup="SavingValidation" OnClick ="btnSave_Click" CommandName = "Save"/>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px" onclick="btnDelete_Click" CommandName="Delete"/>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button" Width="45px" onclick="btnClear_Click" CommandName="Clear"/>
                            <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px" CommandName="Exit" OnClick="btnExit_Click"/> <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                            <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                    </td>
                </tr>
            </table>
            
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <table class="PanelTable">
                    <tr>
                        <td style="color: Red;">
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                        </td>
                    </tr>
                </table>
            </div>
            
        </telerik:RadAjaxPanel>
    </form>
</body>
</html>
