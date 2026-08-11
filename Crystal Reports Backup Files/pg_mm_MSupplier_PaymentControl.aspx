<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MSupplier_PaymentControl.aspx.cs" Inherits="DentaSoft.MaterialManagement.pg_mm_MSupplier_PaymentControl" Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>


     <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</head>
<body id="body1" runat="server">
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <td class="Screen_Image">
                        <img src="../Image/Logistic_Screen_Image.gif" />
                    </td>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="SUPPLER PAYMENT CONTROL"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
                    </td>
                </tr>
            </table> 
            <br />
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="General Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <div class="Control_Holder">
                    <table class ="PanelTable">
                        <tr>
                            <td class="trWidth" align = "right">
                                <asp:Label ID="lblCompanyCap" runat="server" Text="Company" ></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCopmany" runat="server" SkinID="Logistic_ReadOnly_Max_X_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblSupplierCodeCap" runat="server" Text="Supplier code" ></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblCode" runat="server"  SkinID="Logistic_ReadOnly_Min_Label"></asp:Label>
                                &nbsp&nbsp
                                <asp:Label ID="lblDescription" runat="server" SkinID="Logistic_ReadOnly_Description_Label"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Payment Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td align="right" class="trWidth">
                                <asp:Label ID="lblPaymentTerms" runat="server" Text="Payment terms Code" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID ="Logistic_Mid_Text"    ID="txtPaymentTerms" Runat="server"  ></telerik:RadTextBox>
                                &nbsp;
                                <asp:ImageButton ID="imgbtnPaymentTerms" runat="server" ImageUrl="../Image/Component_Search.png" />
                                &nbsp
                                <asp:Label ID="lblPaymentTermDescription" runat="server" SkinID="Logistic_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblToleranceGroup" runat="server" Text="Payment tolerance group" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID ="Logistic_Mid_Text"    ID="txtToleranceGroup" Runat="server"  ></telerik:RadTextBox>      
                                &nbsp;
                                <asp:ImageButton ID="imgbtnToleranceGroup" runat="server" ImageUrl="../Image/Component_Search.png" />
                                &nbsp
                                <asp:Label ID="lblToleranceGroupDescription" runat="server" SkinID="Logistic_ReadOnly_Mid_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIndividualPayment" runat="server" Text="Individual payment"/> &nbsp;<asp:CheckBox ID="chkBlockPayment" runat="server" Text="Block payment"/>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="trWidth">
                                <asp:Label ID="lblLatePaymentBlockReason" runat="server" Text="Payment block reason" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID ="Logistic_Max_Y_Combo"    ID="cmbPaymentBlockReason" Runat="server"  ></telerik:RadComboBox>      
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                                
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblBillOfExchangeLimit" runat="server" Text="Bill of exchange limit" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox SkinID="Logistic_Text_Mid"   ID="txtBillOfExchangeLimit" Runat="server"  ></telerik:RadNumericTextBox> 
                                &nbsp; 
                                <asp:Label ID="lblCompanyLanguage" runat="server"  SkinID="Logistic_ReadOnly_Description_Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="trWidth">
                                <asp:Label ID="lblToleranceGroupIV" runat="server" Text="Invoice verification tolerance group" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID ="Logistic_Mid_Text"    ID="txtToleranceGroupVI" Runat="server"  ></telerik:RadTextBox> 
                                &nbsp;
                                <asp:ImageButton ID="imgbtnToleranceGroupVI" runat="server" ImageUrl="../Image/Component_Search.png" />
                                &nbsp
                                <asp:Label ID="lblToleranceGroupVIDescription" runat="server" SkinID="Logistic_ReadOnly_Mid_Label"></asp:Label>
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
                                SkinID="Logistic_Tiny_TextBox_For_RecordCount" DataType="System.Int32"></telerik:RadNumericTextBox>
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
    <script type="text/javascript" src="/scripts/collapsible_div.js">
    </script> 
</body>
</html>
