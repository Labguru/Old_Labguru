<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_MCustomer_SalesOrganization_Mapping.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_MCustomer_SalesOrganization_Mapping"
    Theme="MetaCubeSkin" StylesheetTheme="SalesDistributionSkin" %>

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

</head>
<body id="body1" runat="server">
    <form id="frmSD_MCustomer_SalesOrganization_Mapping" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" DefaultLoadingPanelID="ajxLoadingpanel"
        ClientEvents-OnRequestStart="OnRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetail" />
                    <telerik:AjaxUpdatedControl ControlID="grdSalesOrganizationMapping" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetail" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesOrgDetail" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerDetail" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesOrgDetail" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SALES ORGANIZATIONS LEVEL"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <br />
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerDetail" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblCode" runat="server" SkinID="RequiredAndUniqueField" Text="Code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCode" SkinID="SalesDistribution_Text_Mid" runat="server"
                                OnTextChanged="txtCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            &nbsp;<%--<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../Image/Component_Search.png"/>--%>
                            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDescription" SkinID="SalesDistribution_Text_ReadOnly"
                                runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSalesOrgDetail" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdSalesOrganizationMapping" runat="server" SkinID="SalesDistribution_Grid_Without_Height"
                                Height="350px" AllowMultiRowEdit="True" GridLines="None">
                                <PagerStyle Mode="NumericPages" Visible="false" />
                                <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                            ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" UniqueName="Select">
                                            <HeaderStyle Width="40px" />
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="40px" />
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="SalesOrganizationCode" HeaderText="SO Code" DataType="System.String"
                                            UniqueName="SalesOrganizationCode" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="SalesOrganization" HeaderText="Sales Organization"
                                            DataType="System.String" UniqueName="SalesOrganization" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="SalesOrganization1" HeaderText="SO (Org. Lang.)"
                                            DataType="System.String" UniqueName="OrganizationUnit1" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="SalesOrganizationID" HeaderText="SalesOrganizationID"
                                            UniqueName="SalesOrganizationID" Visible="false" />
                                        <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                            UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                            UniqueName="Company" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                            UniqueName="Company1" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="Createdby" HeaderText="Created by" DataType="System.String"
                                            UniqueName="Createdby" ReadOnly="true" HeaderStyle-Width="150" />
                                        <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String"
                                            UniqueName="CreationDate" ReadOnly="true" HeaderStyle-Width="150" />
                                    </Columns>
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" EnableVirtualScrollPaging="true"
                                        SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" CommandName="Save" CssClass="Operation_Button"
                        OnClick="btnSave_Click" Text="Save" ValidationGroup="SavingValidation" Width="45px" /><%----%>
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <asp:Panel ID="pnlMessage" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ShowSummary="false" ValidationGroup="SavingValidation"
                            ShowMessageBox="true" />
                        <telerik:RadWindow ID="RadWindow1" runat="server" ShowContentDuringLoad="true" Behaviors="Close, Move, Resize"
                            Title="Validation Errors" Height="300px" Width="300px" Font-Names="Lucida Fax"
                            Font-Size="Small" />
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
                <td align="right" style="width: 20%">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td align="right" style="width: 35%">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Company Level Mapping"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
