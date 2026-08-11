<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MRoleSpecialPrivilege.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MRoleSpecialPrivilege" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }
            function SendAndClose() {
                var oWindow = GetRadWindow();

                oWindow.Close();
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function CloseForm() {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }   
        
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmSpecialRolePrivilege" runat="server">
    <telerik:RadScriptManager ID="Radscriptmanager1" runat="server">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="centerLoadingPanel"
        EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="grdRightsInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Special Privilege information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td style="width: 50%">
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdRightsInformation" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                            AllowMultiRowEdit="true" Height="350px" Width="98%" OnPreRender="grdRightsInformation_PreRender"
                            OnItemDataBound="grdRightsInformation_ItemDataBound">
                            <MasterTableView TableLayout="Auto">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Interfacename" UniqueName="Interfacename" HeaderText="Interface Name"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-Width="150px" />
                                    <telerik:GridCheckBoxColumn DataField="SHORT-CLOSE" UniqueName="SHORT-CLOSE" HeaderText="Short Close"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                  <telerik:GridCheckBoxColumn DataField="Amendment" UniqueName="Amendment" HeaderText="Amendment"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                        
                                    <telerik:GridCheckBoxColumn DataField="Version" UniqueName="Version" HeaderText="Version"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="40px" ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Activate" UniqueName="Activate" HeaderText="Activate"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="40px" ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Deactivate" UniqueName="Deactivate" HeaderText="Deactivate"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Granted" UniqueName="Granted" HeaderText="Granted"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="EXPORT TO EXCEL SP" UniqueName="EXPORT TO EXCEL SP" HeaderText="Export To Excel"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="FAX" UniqueName="FAX" HeaderText="FAX" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridNumericColumn DataField="Discount" UniqueName="Discount" HeaderText="Maximum Discount"
                                        HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                        DataType="System.Decimal" NumericType="Number" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridNumericColumn MaxLength="5" NumericType="Percent" DataField="DISCOUNT %"
                                        UniqueName="DISCOUNT %" HeaderText="Maximum Discount %" HeaderStyle-Width="50px"
                                        ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top" DataType="System.Decimal"
                                        HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center" Visible="false" />

                                    <telerik:GridCheckBoxColumn DataField="Hold" UniqueName="Hold" HeaderText="Hold"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Release" UniqueName="Release" HeaderText="Release"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />

                                     <telerik:GridCheckBoxColumn DataField="Freeze" UniqueName="Freeze" HeaderText="Freeze"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Close" UniqueName="Close" HeaderText="Close"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Process" UniqueName="Process" HeaderText="Process"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="30px"  HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="PROCESS REVERSE" UniqueName="PROCESS REVERSE"
                                        HeaderText="Process Reverse" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="40px" HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="CUSTOMIZE FINANCIAL YEAR" UniqueName="CUSTOMIZE FINANCIAL YEAR"
                                        HeaderText="Customize Financial Year" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="50px"  HeaderStyle-VerticalAlign="Middle"
                                        HeaderStyle-HorizontalAlign="Center" Visible="false" />

                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_PAYMENT LIMIT" UniqueName="InterfaceprivilegeID_PAYMENT LIMIT" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_COMPANY PENALTY" UniqueName="InterfaceprivilegeID_COMPANY PENALTY" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_ORGANIZATION UNIT PENALTY" UniqueName="InterfaceprivilegeID_ORGANIZATION UNIT PENALTY" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_REJECT" UniqueName="InterfaceprivilegeID_REJECT" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_FAX" UniqueName="InterfaceprivilegeID_FAX" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Discount" UniqueName="InterfaceprivilegeID_Discount" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_DISCOUNT %" UniqueName="InterfaceprivilegeID_DISCOUNT %"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Granted" UniqueName="InterfaceprivilegeID_Granted"
                                        Visible="false" />
                                     <telerik:GridBoundColumn DataField="InterfaceprivilegeID_EXPORT TO EXCEL SP" UniqueName="InterfaceprivilegeID_EXPORT TO EXCEL SP"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Amendment" UniqueName="InterfaceprivilegeID_Amendment"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Version" UniqueName="InterfaceprivilegeID_Version"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Activate" UniqueName="InterfaceprivilegeID_Activate"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Deactivate" UniqueName="InterfaceprivilegeID_Deactivate"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Hold" UniqueName="InterfaceprivilegeID_Hold"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Release" UniqueName="InterfaceprivilegeID_Release"
                                        Visible="false" />

                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Freeze" UniqueName="InterfaceprivilegeID_Freeze"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Close" UniqueName="InterfaceprivilegeID_Close"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Process" UniqueName="InterfaceprivilegeID_Process"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_PROCESS REVERSE" UniqueName="InterfaceprivilegeID_PROCESS REVERSE"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_CUSTOMIZE FINANCIAL YEAR"
                                        UniqueName="InterfaceprivilegeID_CUSTOMIZE FINANCIAL YEAR" Visible="false" />

                                    <telerik:GridBoundColumn DataField="InterfaceprivilegeID_SHORT-CLOSE" UniqueName="InterfaceprivilegeID_SHORT-CLOSE"
                                        Visible="false" />
                                    <telerik:GridBoundColumn  DataField="PAYMENT LIMIT"
                                        UniqueName="PAYMENT LIMIT" HeaderText="Payment Limit" HeaderStyle-Width="50px"
                                         ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top"   
                                        DataType="System.Decimal" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="COMPANY PENALTY" UniqueName="COMPANY PENALTY" HeaderText="Company Penalty" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ORGANIZATION UNIT PENALTY" UniqueName="ORGANIZATION UNIT PENALTY" HeaderText="OU Penalty" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                        
                                                                                 
                                         <telerik:GridCheckBoxColumn DataField="REJECT" UniqueName="REJECT" HeaderText="Reject" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridNumericColumn DataField="Discount_Old" UniqueName="Discount_Old" HeaderText="Discount_Old"
                                        DataType="System.Decimal" NumericType="Number" Visible="false" />
                                    <telerik:GridNumericColumn DataField="DISCOUNT %_Old" UniqueName="DISCOUNT %_Old"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" NumericType="Number"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Granted_Old" UniqueName="Granted_Old" HeaderText="Granted"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                      <telerik:GridCheckBoxColumn DataField="EXPORT TO EXCEL SP_Old" UniqueName="EXPORT TO EXCEL SP_Old" HeaderText="Export To Excel"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="SHORT-CLOSE_Old" UniqueName="SHORT-CLOSE_Old"
                                        HeaderText="Short Close" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Amendment_Old" UniqueName="Amendment_Old"
                                        HeaderText="Amendment_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridCheckBoxColumn DataField="Version_Old" UniqueName="Version_Old" HeaderText="Version_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" Visible="false"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridCheckBoxColumn DataField="Activate_Old" UniqueName="Activate_Old" HeaderText="Activate_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Deactivate_Old" UniqueName="Deactivate_Old"
                                        HeaderText="Deactivate_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridCheckBoxColumn DataField="Hold_Old" UniqueName="Hold_Old" HeaderText="Hold"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Release_Old" UniqueName="Release_Old" HeaderText="Release"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Freeze_Old" UniqueName="Freeze_Old" HeaderText="Freeze"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Close_Old" UniqueName="Close_Old" HeaderText="Close"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Process_Old" UniqueName="Process_Old" HeaderText="Process"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Process Reverse_Old" UniqueName="Process Reverse_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="CUSTOMIZE FINANCIAL YEAR_Old" UniqueName="CUSTOMIZE FINANCIAL YEAR_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                     <telerik:GridNumericColumn MaxLength="5" NumericType="Number" DataField="PAYMENT LIMIT_Old"
                                        UniqueName="PAYMENT LIMIT_Old" HeaderText="Payment Limit" HeaderStyle-Width="50px" 
                                         ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Top"   
                                        DataType="System.Decimal" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="COMPANY PENALTY_Old" UniqueName="COMPANY PENALTY_Old" HeaderText="Company Penalty" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ORGANIZATION UNIT PENALTY_Old" UniqueName="ORGANIZATION UNIT PENALTY_Old" HeaderText="ORGANIZATION UNIT PENALTY" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                        
                                         <telerik:GridCheckBoxColumn DataField="REJECT_Old" UniqueName="REJECT_Old" HeaderText="REJECT" DataType="System.Boolean"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px"
                                        ItemStyle-Width="40px" HeaderStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                  <%--  <telerik:GridCheckBoxColumn DataField="VIEW-SCREEN_Old" UniqueName="VIEW-SCREEN_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />--%>
                                    <telerik:GridCheckBoxColumn DataField="Export_Old" UniqueName="Export_Old" HeaderText="Export_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Backup_Old" UniqueName="Backup_Old" HeaderText="Backup_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Restore_Old" UniqueName="Restore_Old" HeaderText="Restore_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="PROCESS REVERSE_Old" UniqueName="PROCESS REVERSE_Old"
                                        Visible="false" DataType="System.Boolean" />
                                    <telerik:GridCheckBoxColumn DataField="CUSTOMIZE FINANCIAL YEAR_Old" UniqueName="CUSTOMIZE FINANCIAL YEAR_Old"
                                        DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" Visible="false" />
                                    <telerik:GridNumericColumn NumericType="Percent" DataField="SoftwareSubComponentID"
                                        UniqueName="SoftwareSubComponentID" HeaderText="Maximum Discount %" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                         <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="Operation_Button" Width="45px"
                         OnClick="btnClose_Click" CommandName="Close" />
                        
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <table class="PanelTable">
            <tr>
                <td>
                    <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                    <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                </td>
            </tr>
        </table>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
    </form>
</body>
</html>
