<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_general_ULanguageSetting.aspx.cs"
    Inherits="DentaSoft.General.pg_general_ULanguageSetting" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script type="text/javascript">
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }

        function CloseWin() {
            if (event.keyCode == 27) {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }
        }
        function SaveAndClose() {
            var oWindow = GetRadWindow();

            oWindow.Close();
        }
        
    </script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
    <%--<script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>--%>
</head>
<body>
    <form id="form1" runat="server" onkeydown="CloseWin()">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="grdLanguageInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdLanguageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdLanguageInfo_Detail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdLanguageInfo_Detail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdLanguageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdLanguageInfo_Detail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadGrid ID="grdLanguageInfo" runat="server" AllowMultiRowEdit="true" Visible="false"
        OnItemDataBound="grdLanguageInfo_ItemDataBound" OnNeedDataSource="grdLanguageInfo_NeedDataSource"
        OnPreRender="grdLanguageInfo_PreRender" SkinID="Pages_Grid_Without_Height_Max_Width"
        Height="500px" OnPageIndexChanged="grdLanguageInfo_PageIndexChanged">
        <MasterTableView>
            <Columns>
                <telerik:GridBoundColumn DataField="Language" HeaderStyle-Width="150px" HeaderText="Language"
                    ReadOnly="true" UniqueName="Language" />
                <telerik:GridBoundColumn DataField="Description" HeaderStyle-Width="500px" Visible="false"
                    HeaderText="Description" UniqueName="Description" />
                <telerik:GridBoundColumn DataField="Remark" HeaderStyle-Width="500px" HeaderText="Remark"
                    UniqueName="Remark" Visible="false" />
                <telerik:GridBoundColumn DataField="ReferenceEntryNumber" HeaderStyle-Width="150px"
                    HeaderText="Reference Entry Number" UniqueName="ReferenceEntryNumber" Visible="false" />
                <telerik:GridBoundColumn DataField="ContactPerson" HeaderStyle-Width="150px" HeaderText="Contact Person"
                    UniqueName="ContactPerson" Visible="false" />
                <telerik:GridBoundColumn DataField="Payee" HeaderStyle-Width="500px" HeaderText="Payee"
                    UniqueName="Payee" Visible="false" />
                <telerik:GridBoundColumn DataField="Remitter" HeaderStyle-Width="150px" HeaderText="Remitter"
                    UniqueName="Remitter" Visible="false" />
                <telerik:GridBoundColumn DataField="InstrumentNumber" HeaderStyle-Width="150px" HeaderText="Instrument Number"
                    UniqueName="InstrumentNumber" Visible="false" />
                <telerik:GridBoundColumn DataField="MICRNumber" HeaderStyle-Width="150px" HeaderText="MICR Number"
                    UniqueName="MICRNumber" Visible="false" />
                <telerik:GridBoundColumn DataField="BankName" HeaderStyle-Width="150px" HeaderText="Bank Name"
                    UniqueName="BankName" Visible="false" />
                <telerik:GridBoundColumn DataField="ReversalRemark" HeaderStyle-Width="150px" HeaderText="Reversal Remark"
                    UniqueName="ReversalRemark" Visible="false" />
                <telerik:GridBoundColumn DataField="LanguageID" HeaderStyle-Width="150px" HeaderText="LanguageID"
                    UniqueName="LanguageID" Visible="false" />
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <telerik:RadGrid ID="grdLanguageInfo_Detail" runat="server" AllowMultiRowEdit="true"
        Visible="false" OnItemDataBound="grdLanguageInfo_Detail_ItemDataBound" OnNeedDataSource="grdLanguageInfo_Detail_NeedDataSource"
        OnPreRender="grdLanguageInfo_Detail_PreRender" SkinID="Pages_Grid_Without_Height_Max_Width"
        Height="500px" OnPageIndexChanged="grdLanguageInfo_Detail_PageIndexChanged">
        <MasterTableView>
            <Columns>
                <telerik:GridBoundColumn DataField="Language" HeaderStyle-Width="150px" HeaderText="Language"
                    ReadOnly="true" UniqueName="Language" />
                <telerik:GridBoundColumn DataField="Description" HeaderStyle-Width="250px" HeaderText="Description"
                    UniqueName="Description" Visible="false" />
                <telerik:GridBoundColumn DataField="Remark" HeaderStyle-Width="150px" HeaderText="Remark"
                    UniqueName="Remark" Visible="false" />
                <telerik:GridBoundColumn DataField="SupplierItemNumber" Visible="false" HeaderStyle-Width="150px"
                    HeaderText="Supplier Item Number" UniqueName="SupplierItemNumber" />
                <telerik:GridBoundColumn DataField="SupplierItemName" HeaderStyle-Width="150px" HeaderText="Supplier Item Name"
                    UniqueName="SupplierItemName" Visible="false" />
                <telerik:GridBoundColumn DataField="SupplierGroup" HeaderStyle-Width="150px" HeaderText="Supplier Group"
                    UniqueName="SupplierGroup" Visible="false" />
                <telerik:GridBoundColumn DataField="SupplierSubRange" HeaderStyle-Width="150px" HeaderText="Supplier Sub Range"
                    UniqueName="SupplierSubRange" Visible="false" />
                <telerik:GridBoundColumn DataField="LanguageID" HeaderStyle-Width="150px" HeaderText="LanguageID"
                    UniqueName="LanguageID" Visible="false" />
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td>
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="55px"
                        CommandName="Save" OnClick="btnSave_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                CssClass="SectionHeaderLabel"></asp:Label></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
