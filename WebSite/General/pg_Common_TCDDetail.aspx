<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Common_TCDDetail.aspx.cs"
    Inherits="DentaSoft.pg_Common_TCDDetail" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }

            function CloseWin() {
                if (event.keyCode == 27) {
//                    var oWindow = GetRadWindow();
//                    oWindow.Close();
                    //                    document.getElementById("btnrdwinClose").click();
                    var oWindow = GetRadWindow();
                    var arg = new Array(1);
                    arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;
                    oWindow.Close(arg);
                }
            }
            function CloseForm() {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }         

        
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="form1" runat="server" onkeydown="CloseWin()">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="OnRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemLevelTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnCompute">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemLevelTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdItemLevelTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemLevelTCD" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader5" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlTCDInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDCode" runat="server"
                                SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtGroupTCDDescription" runat="server"
                                SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td></tr>
                        <tr>
                        <td>
                            <asp:Label ID="lblGrossAmount" runat="server" Text="Total Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtAmount" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTCDAmount" runat="server" Text="TCD Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtTCDAmount" runat="server"
                                SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdItemLevelTCD" TabIndex="1" runat="server" SkinID="Logistic_Grid_Without_Height"
                                AllowMultiRowEdit="true" Height="350px" OnNeedDataSource="grdItemLevelTCD_NeedDataSource"
                                OnPreRender="grdItemLevelTCD_PreRender" OnItemDataBound="grdItemLevelTCD_ItemDataBound"
                                OnItemCreated="grdItemLevelTCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdItemLevelTCD_CustomAggregate">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID"
                                            ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID" HeaderText="TCDID"
                                            ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" ReadOnly="true"
                                            DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" DataType="System.String"
                                            ReadOnly="true" HeaderText="TCD" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCD1" UniqueName="TCD1" DataType="System.String"
                                            ReadOnly="true" HeaderText="TCD(Org. Lang.)" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                  <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" HeaderStyle-Width="35px" ItemStyle-HorizontalAlign="Left"
                                           ItemStyle-VerticalAlign="Middle" UniqueName="TCDType" ></telerik:GridBoundColumn>                                            
                                              <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Has Effect On Net Rate"
                                            DataType="System.Boolean" HeaderStyle-Width="90px" ReadOnly="true"  ItemStyle-HorizontalAlign="Center"
                                            Visible="true" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />        
                   
                                        <telerik:GridNumericColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                            DataType="System.Decimal" HeaderStyle-Width="75px" NumericType="Percent" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                            Aggregate="Custom" FooterText="Total: " DataType="System.Decimal" NumericType="Number"
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            FooterStyle-VerticalAlign="Top" FooterStyle-HorizontalAlign="Right" />
                                        <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" DataType="System.String"
                                            HeaderText="Supplier Code" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" DataType="System.String"
                                            HeaderText="Supplier" HeaderStyle-Width="250px" />
                                        <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                            HeaderText="GeneralLedgerAccountID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode@"
                                            DataType="System.String" HeaderText="Account Code" HeaderStyle-Width="150px"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount$"
                                            Visible="false" DataType="System.String" HeaderText="Account" HeaderStyle-Width="250px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CommonGroupTCDDetailID" UniqueName="CommonGroupTCDDetailID"
                                            HeaderText="CommonGroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                            HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                            HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                            ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                        <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" DataType="System.String"
                                            HeaderText="Remark" HeaderStyle-Width="250px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                            HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                            HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="SupplierIsMandatory" HeaderText="SupplierIsMandatory"
                                            DataType="System.Boolean" ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SupplierIsMandatory" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" valign="top">
                            <table>
                                <tr>
                                    <td class="TD1">
                                    </td>
                                    <td class="TD2">
                                    </td>
                                    <td class="TD3">
                                    </td>
                                    <td class="TD4">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnCompute" runat="server" Text="Compute" TabIndex="2" CssClass="Operation_Button"
                        Width="55px" CommandName="Save" OnClick="btnCompute_Click" />
                    <asp:Button ID="btnClose" runat="server" Text="Close" TabIndex="2" CssClass="Operation_Button"
                        Width="55px" CommandName="Save" OnClick="btnClose_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" 
        skinID="DentaSoft_WindowManager"   
         >
    </telerik:RadWindowManager>
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    </form>
</body>
</html>
