<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MRolePrivilege.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_MRolePrivilege" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            function Open_RoleMapping() {
                var oWnd = radopen("../LinkForms/pg_Admin_MRoleMapping.aspx", "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmRolePrivilege" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
            ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRolePrivilegeInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRoleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRoleCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfRoleID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfRoleTypeID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfIsFixedUser" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtRole" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtrvwModules" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnSave" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbInterfaceType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtrvwModules" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rdtrvwModules">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%--------------------------form section header info---------------------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ROLE PRIVILEGE" SkinID="ScreenInformation"
                        class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%--------------------------------------------form header section-------------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlRolePrivilegeInfo" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblRole" runat="server" Text="Role" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRoleCode" runat="server" TabIndex="1" SkinID="Pages_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtRoleCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRoleCode" runat="server" TabIndex="-1" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnRoleCode_Click" />
                                <asp:HiddenField ID="hdfRoleID" runat="server" />
                                <asp:HiddenField ID="hdfRoleTypeID" runat="server" />
                                <asp:HiddenField ID="hdfIsFixedUser" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtRole" TabIndex="-1" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    Width="69%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblInterfaceType" runat="server" Text="Interface type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadComboBox ID="cmbInterfaceType" runat="server" SkinID="Pages_Combo" TabIndex="2"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbRoleModuleInterfaceType_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnRoleMap" runat="server" ForeColor="Blue" Text="Role Mapping"
                                    ToolTip="Click to Create to Role Mappig" OnClick="lnkbtnRoleMap_Click"></asp:LinkButton>
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Privilege Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td style="width: 20%"></td>
                        <td style="width: 80%"></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <telerik:RadTreeView runat="server" ID="rdtrvwModules" DataFieldID="MenuItemID" DataFieldParentID="ParentMenuItemID"
                                DataTextField="Description" DataValueField="MenuItemID" OnNodeClick="NodeClick_Click"
                                BorderStyle="Solid" BorderColor="#A32B2B" BorderWidth="1px" Height="360px" Width="200px"
                                TabIndex="3">
                                <DataBindings>
                                    <telerik:RadTreeNodeBinding TextField="Description" Expanded="false" Checked="true"
                                        Checkable="true" />
                                </DataBindings>
                            </telerik:RadTreeView>
                        </td>
                        <td valign="top">
                            <telerik:RadGrid ID="grdRightsInformation" TabIndex="4" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                AllowMultiRowEdit="true" Height="360px" OnItemDataBound="grdRightsInformation_ItemDataBound"
                                OnPreRender="grdRightsInformation_PreRender"
                                OnNeedDataSource="grdRightsInformation_NeedDataSource">
                                <MasterTableView TableLayout="Auto" CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Interfacename" HeaderStyle-Width="250px" ItemStyle-Width="250px" DataType="System.String"
                                            HeaderStyle-VerticalAlign="NotSet" ItemStyle-HorizontalAlign="Left" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%;">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblInterfacename" runat="server" Text="Interface Name" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">&nbsp;
                                                     
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblInterfacename" runat="server" Text='<%# Eval("Interfacename")%>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>


                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="70px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Italic="true" HeaderStyle-ForeColor="Purple">
                                            <HeaderTemplate>
                                                <table border="0" align="center" style="width: 100%;">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblSelect" runat="server" Text="Select All" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">&nbsp;
                                                        <asp:CheckBox ID="Select" runat="server" AutoPostBack="true" Visible="false" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Select" runat="server" AutoPostBack="True" OnCheckedChanged="SelectAll_CheckedChanged" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="ViewScreen" HeaderStyle-Width="80px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblViewSreen" runat="server" Text="View Screen" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="ViewScreen" runat="server" OnCheckedChanged="ToggleSelectedState"
                                                                AutoPostBack="True" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="ViewScreen" runat="server" OnCheckedChanged="ToggleRowSelection"
                                                    Checked='<%# Eval("ViewScreen")%>' AutoPostBack="True" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Save" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblSave" runat="server" Text="Save" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="center">
                                                            <asp:CheckBox ID="Save" runat="server" OnCheckedChanged="ToggleSelectedState" AutoPostBack="True" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Save" runat="server" Checked='<%# Eval("Save")%>' OnCheckedChanged="ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Update" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblUpdate" runat="server" Text="Update" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Update" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Update" runat="server" Checked='<%# Eval("Update")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Delete" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblDelete" runat="server" Text="Delete" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Delete" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Delete" runat="server" Checked='<%# Eval("Delete")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="PreViewReport" HeaderStyle-Width="100px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblPreViewReport" runat="server" Text="Preview Report" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="PreViewReport" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="PreViewReport" runat="server" Checked='<%# Eval("PreviewReport")%>' OnCheckedChanged="ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Search" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblSearch" ForeColor="Red" runat="server" Text="Search" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Search" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Search" runat="server" Checked='<%# Eval("Search")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Cancel" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblCancel" runat="server" Text="Cancel" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Cancel" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Cancel" runat="server" Checked='<%# Eval("Cancel")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Authorize" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblAuthorize" runat="server" Text="Authorize" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Authorize" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Authorize" runat="server" Checked='<%# Eval("Authorize")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn UniqueName="Print" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" Visible="true">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblPrint" runat="server" Text="Print" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Print" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Print" runat="server" Checked='<%# Eval("Print")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn UniqueName="Activate" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" Visible="true">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblActivate" runat="server" Text="Activate" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Activate" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Activate" runat="server" Checked='<%# Eval("Activate")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn UniqueName="Deactivate" HeaderStyle-Width="70px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" Visible="true">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblDectivate" runat="server" Text="Deactivate" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Deactivate" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Deactivate" runat="server" Checked='<%# Eval("Deactivate")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn UniqueName="Reverse" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" Visible="true">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblReverse" runat="server" Text="Reverse" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Reverse" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Reverse" runat="server" Checked='<%# Eval("Reverse")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Export" HeaderStyle-Width="60px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" Visible="false">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblExport" runat="server" Text="Export" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="Export" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Export" runat="server" Checked='<%# Eval("Export")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="ExporttoExcel" HeaderStyle-Width="85px" DataType="System.Boolean"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblExporttoExcel" runat="server" Text="ExportToExcel" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:CheckBox ID="ExporttoExcel" runat="server" AutoPostBack="True" OnCheckedChanged="ToggleSelectedState" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="ExporttoExcel" runat="server" Checked='<%# Eval("ExporttoExcel")%>' AutoPostBack="True" OnCheckedChanged="ToggleRowSelection" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Special Previlege" UniqueName="Special" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="60px" ItemStyle-Width="60px" HeaderStyle-ForeColor="White">
                                            <EditItemTemplate>
                                                <table border="0" align="center" style="width: 100%">
                                                    <tr>
                                                        <td align="center">
                                                            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../Image/Update.gif" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>




                                        <telerik:GridCheckBoxColumn Visible="false" DataField="HasSpecialPrivilege" UniqueName="HasSpecialPrivilege"
                                            HeaderText="Has Special Privilege" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ReadOnly="true" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px" ItemStyle-Width="40px" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Save" UniqueName="InterfaceprivilegeID_Save"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Update" UniqueName="InterfaceprivilegeID_Update"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Delete" UniqueName="InterfaceprivilegeID_Delete"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Search" UniqueName="InterfaceprivilegeID_Search"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Viewscreen" UniqueName="InterfaceprivilegeID_Viewscreen"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_PreViewReport" UniqueName="InterfaceprivilegeID_PreViewReport"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Print" UniqueName="InterfaceprivilegeID_Print"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Fax" UniqueName="InterfaceprivilegeID_Fax"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Export" UniqueName="InterfaceprivilegeID_Export"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Cancel" UniqueName="InterfaceprivilegeID_Cancel"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Authorize" UniqueName="InterfaceprivilegeID_Authorize"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Activate" UniqueName="InterfaceprivilegeID_Activate"
                                            Visible="false" />

                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Deactivate" UniqueName="InterfaceprivilegeID_Deactivate"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_Reverse" UniqueName="InterfaceprivilegeID_Reverse"
                                            Visible="false" />

                                        <telerik:GridBoundColumn DataField="InterfaceprivilegeID_ExporttoExcel" UniqueName="InterfaceprivilegeID_ExporttoExcel"
                                            Visible="false" />

                                        <telerik:GridCheckBoxColumn DataField="Save_Old" UniqueName="Save_Old" HeaderText="Save_Old"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Update_Old" UniqueName="Update_Old" HeaderText="Update_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Delete_Old" UniqueName="Delete_Old" HeaderText="Delete_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Search_Old" UniqueName="Search_Old" HeaderText="Search_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="ViewScreen_Old" UniqueName="ViewScreen_Old"
                                            HeaderText="ViewScreen_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="PreViewReport_Old" UniqueName="PreViewReport_Old"
                                            HeaderText="PreViewReport_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Print_Old" UniqueName="Print_Old" HeaderText="Print"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Fax_Old" UniqueName="Fax_Old" HeaderText="Fax_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Authorize_Old" UniqueName="Authorize_Old"
                                            HeaderText="Authorize_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" />


                                        <telerik:GridCheckBoxColumn DataField="Activate_Old" UniqueName="Activate_Old"
                                            HeaderText="Activate_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" />

                                        <telerik:GridCheckBoxColumn DataField="Deactivate_Old" UniqueName="Deactivate_Old"
                                            HeaderText="Deactivate_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" />

                                        <telerik:GridCheckBoxColumn DataField="Reverse_Old" UniqueName="Reverse_Old" HeaderText="Reverse_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Cancel_Old" UniqueName="Cancel_Old" HeaderText="Cancel_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Export_Old" UniqueName="Export_Old" HeaderText="Export_Old"
                                            DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" Visible="false"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="40px" ItemStyle-Width="40px" />
                                        <telerik:GridBoundColumn DataField="SoftwareSubComponentID" UniqueName="SoftwareSubComponentID"
                                            HeaderText="SoftwareSubComponentID" ItemStyle-Width="100px" Visible="false" />

                                        <telerik:GridCheckBoxColumn DataField="ExporttoExcel_Old" UniqueName="ExporttoExcel_Old"
                                            HeaderText="ExporttoExcel_Old" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" />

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
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="5" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%-------------------pnlmessage-------------------------------------------------%>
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
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%------------------------------------------tool tip------------------------------%>
        <%--------------------------------------tool tip ends here-----------------------------------------%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvRoleCode" runat="server" ControlToValidate="txtRoleCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvInterfaceType" runat="server" ControlToValidate="cmbInterfaceType"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvrdtrvwModules" runat="server" ControlToValidate="rdtrvwModules"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
