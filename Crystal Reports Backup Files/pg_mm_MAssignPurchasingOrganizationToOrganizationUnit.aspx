<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MAssignPurchasingOrganizationToOrganizationUnit.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MAssignPurchasingOrganizationToOrganizationUnit"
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
    <form id="frmAssignPurchaseingOrganizationToOrganizationUnit" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" OnAjaxRequest="ajxmngr_AjaxRequest"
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
                    <telerik:AjaxUpdatedControl ControlID="grdOrganizationUnitMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdOrganizationUnitMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdOrganizationUnitMapping">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdOrganizationUnitMapping" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="ASSIGN PURCHASING ORGANIZATION TO ORGANIZATION UNIT"
                    CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <telerik:RadGrid ID="grdOrganizationUnitMapping" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow_WithUpdate_Delete"
            OnNeedDataSource="grdOrganizationUnitMapping_NeedDataSource" OnItemCreated="grdOrganizationUnitMapping_ItemCreated"
            OnItemDataBound="grdOrganizationUnitMapping_ItemDataBound" OnItemCommand="grdOrganizationUnitMapping_ItemCommand"
            OnPreRender="grdOrganizationUnitMapping_PreRender" Height="430px">
            <MasterTableView>
                <Columns>
                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                        CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif">
                    </telerik:GridEditCommandColumn>
                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                        HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                    </telerik:GridButtonColumn>
                    <telerik:GridNumericColumn DataField="PurchasingOrganizationOUID" UniqueName="PurchasingOrganizationOUID"
                        HeaderText="PurchasingOrganizationOUID" Visible="false" DataType="System.Int32" />
                    <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" HeaderText="CompanyID"
                        Visible="false" DataType="System.Int32" />
                    <telerik:GridBoundColumn DataField="CompanyCode" UniqueName="CompanyCode@" DataType="System.String"
                        HeaderStyle-Font-Italic="true" HeaderText="Company Code" HeaderStyle-Width="150px"
                        ReadOnly="true" />
                    <telerik:GridBoundColumn DataField="Company" UniqueName="Company" HeaderText="Company"
                        DataType="System.String" HeaderStyle-Font-Italic="true" HeaderStyle-Width="250px"
                        ReadOnly="true" />
                    <telerik:GridBoundColumn DataField="Company1" UniqueName="CompanyOrg" DataType="System.String"
                        HeaderStyle-Font-Italic="true" HeaderText="Company (Org. lang.)" HeaderStyle-Width="250px"
                        ReadOnly="true" Visible="false" />
                    <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                        HeaderText="OrganizationUnitID" Visible="false" DataType="System.Int32" />
                    <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                        DataType="System.String" HeaderStyle-Font-Italic="true" HeaderText="Organization Unit Code"
                        HeaderStyle-Width="150px" ReadOnly="true" />
                    <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit"
                        HeaderText="Organization Unit" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="OrganizationUnit1" UniqueName="OrganizationUnitOrg"
                        DataType="System.String" HeaderStyle-Font-Italic="true" HeaderText="OrganizationUnit (Org. lang.)"
                        HeaderStyle-Width="250px" ReadOnly="true" Visible="false" />
                    <telerik:GridNumericColumn DataField="PurchasingOrganizationID" UniqueName="PurchasingOrganizationID#"
                        HeaderText="PurchasingOrganizationID" Visible="false" DataType="System.Int32" />
                    <telerik:GridBoundColumn DataField="PurchasingOrganizationCode" UniqueName="PurchasingOrganizationCode@"
                        HeaderText="Purchasing Org. Code" HeaderStyle-Width="150px" DataType="System.String"
                        HeaderStyle-Font-Bold="true" />
                    <telerik:GridBoundColumn DataField="PurchasingOrganization" UniqueName="PurchasingOrganization$"
                        HeaderText="Purchasing Organization" HeaderStyle-Width="250px" DataType="System.String" />
                    <telerik:GridNumericColumn DataField="PurchaseOrganizationTypeID" UniqueName="PurchaseOrganizationTypeID"
                        HeaderText="PurchaseOrganizationTypeID" DataType="System.Int32" Visible="false" />
                    <telerik:GridBoundColumn DataField="PurchasingOrganizationType" UniqueName="PurchasingOrganizationType"
                        HeaderText="Purchasing Organization Type" HeaderStyle-Width="250px" DataType="System.String"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                        DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                        ReadOnly="true"  HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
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
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                    ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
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
    <%--   <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Organizational unit within Logistics, subdividing an enterprise according to the requirements of Purchasing. A purchasing organization procures materials and services, negotiates conditions of purchase with vendors, and bears responsibility for such transactions. "></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</body>
</html>
