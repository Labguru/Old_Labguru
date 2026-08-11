<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MCustomer_ParentBranchMapping.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MCustomer_ParentBranchMapping" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMReason" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlParentBranchmapingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdParentBranchMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlParentBranchmapingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdParentBranchMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlParentBranchmapingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdParentBranchMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtClientCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlParentBranchmapingInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdParentBranchMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="PARENT BRANCH MAPPING"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlParentBranchmapingInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                            &nbsp;
                        </td>
                        <td class="TD3">
                            <asp:Label ID="lblParentCode" runat="server" Text="Parent Client" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td class="TD4">
                            <telerik:RadTextBox ID="txtParentCode" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td class="TD6">
                            <telerik:RadTextBox ID="txtParentDescription" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td class="TD5">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblclientCode" runat="server" Text="Client" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtClientCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" OnTextChanged="txtClientCode_TextChanged" TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfClientcode" runat="server" />
                            <asp:ImageButton ID="imgbtnCode" runat="server" OnClick="imgbtnCode_Click" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" />
                            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtClientCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtClientdescription" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdParentBranchMapping" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdParentBranchMapping_PreRender" AllowMultiRowEdit="true" Height="300px"
                            TabIndex="2">
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdParentBranchMapping_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdParentBranchMapping_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="CutomerID" DataField="CustomerID" UniqueName="CustomerID"
                                        Visible="false" DataType="System.Int32" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="CustomerBranchID" DataField="CustomerBranchID"
                                        UniqueName="CustomerBranchID" Visible="false" DataType="System.Int32" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Branch Code" DataField="CustomerBranchCode"
                                        UniqueName="CustomerBranchCode@" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderText="Branch" DataField="CustomerBranch" UniqueName="CustomerBranch"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" HeaderStyle-Width="250px" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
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
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="3" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="4" />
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
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Reason"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfparentcode" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true" DestroyOnClose="true"
        VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
