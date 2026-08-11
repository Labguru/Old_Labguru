<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MAssignPurchasingOrganizationToCompany.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MAssignPurchasingOrganizationToCompany"
    Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmAssignPurchasingOrganizationToCompany" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCompanyMapping" UpdatePanelRenderMode="Inline" />
                    <%-- <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCompanyMapping">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCompanyMapping" UpdatePanelRenderMode="Inline" />
                    <%--   <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />--%>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCompanyMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="ASSIGN PURCHASING ORGANIZATION TO COMPANY"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <telerik:RadGrid ID="grdCompanyMapping" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow_WithUpdate_Delete"
            OnNeedDataSource="grdCompanyMapping_NeedDataSource" OnItemCreated="grdCompanyMapping_ItemCreated"
            OnItemDataBound="grdCompanyMapping_ItemDataBound" OnItemCommand="grdCompanyMapping_ItemCommand"
            OnPreRender="grdCompanyMapping_PreRender" Height="450px">
            <MasterTableView>
                <Columns>
                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                        CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                        InsertImageUrl="../Image/AddRecord.gif">
                    </telerik:GridEditCommandColumn>
                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                        HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                    </telerik:GridButtonColumn>
                    <telerik:GridNumericColumn DataField="PurchasingOrganizationCompanyID" UniqueName="PurchasingOrganizationCompanyID"
                        DataType="System.Int32" HeaderText="PurchasingOrganizationCompanyID" HeaderStyle-Width="200px"
                        Visible="false" />
                    <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" DataType="System.Int32"
                        HeaderText="CompanyID" Visible="false" />
                    <telerik:GridBoundColumn DataField="CompanyCode" UniqueName="CompanyCode@" DataType="System.String"
                        HeaderStyle-Font-Italic="true" HeaderText="Company Code" HeaderStyle-Width="150px"
                        ReadOnly="true" />
                    <telerik:GridBoundColumn DataField="Company" UniqueName="Company" HeaderText="Company"
                        HeaderStyle-Font-Italic="true" HeaderStyle-Width="250px" ReadOnly="true" />
                    <telerik:GridBoundColumn DataField="Company1" UniqueName="Company1" DataType="System.String"
                        HeaderStyle-Font-Italic="true" HeaderText="Company(Org. lang.)" HeaderStyle-Width="250px"
                        ReadOnly="true" Visible="false" />
                    <telerik:GridNumericColumn DataField="PurchasingOrganizationID" UniqueName="PurchasingOrganizationID#"
                        DataType="System.Int32" HeaderText="PurchasingOrganizationID" HeaderStyle-Width="150px"
                        Visible="false" />
                    <telerik:GridBoundColumn DataField="PurchasingOrganizationCode" UniqueName="PurchasingOrganizationCode@"
                        DataType="System.String" HeaderStyle-Font-Bold="true" HeaderText="Purchasing Org. Code"
                        HeaderStyle-Width="150px" />
                    <telerik:GridBoundColumn DataField="PurchasingOrganization" UniqueName="PurchasingOrganization$"
                        DataType="System.String" HeaderText="Purchasing Organization" HeaderStyle-Width="250px" />
                    <telerik:GridNumericColumn DataField="PurchaseOrganizationTypeID" UniqueName="PurchaseOrganizationTypeID"
                        HeaderText="PurchaseOrganizationTypeID" DataType="System.Int32" Visible="false" />
                    <telerik:GridBoundColumn DataField="PurchasingOrganizationType" UniqueName="PurchasingOrganizationType"
                        DataType="System.String" HeaderStyle-Font-Italic="true" HeaderText="Purchasing Organization Type"
                        HeaderStyle-Width="250px" />
                    <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                        HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="250px" />
                    <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  HeaderStyle-Font-Italic="true"
                        DataType="System.DateTime" HeaderStyle-Width="150px" />
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <table class="PanelTable">
            <tr>
                <td align="left">
                    <telerik:RadTextBox ID="txtMapped" runat="server" TabIndex="-1" ReadOnly="true" Height="10px"
                        Width="10px" BorderColor="Black">
                    </telerik:RadTextBox>
                    <asp:Label ID="lblMapped" runat="server" Text="Represents that purchasing organization is mapped"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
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
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="MetaCube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%-- <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Purchasing organization to whose conditions or contracts other purchasing organizations linked with this organization have access.A reference purchasing organization can make particularly favorable conditions or contracts available to other purchasing organizations."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <%--<asp:Panel ID="">
    </asp:Panel>--%>
    </form>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</body>
</html>
