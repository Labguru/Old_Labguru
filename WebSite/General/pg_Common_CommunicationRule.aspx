<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Common_CommunicationRule.aspx.cs"
    Inherits="DentaSoft.General.pg_Common_CommunicationRule" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>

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

    </script>

</head>
<body>
    <form id="frmCommon_CommunicationRule" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <%-----------------------ajax starts here--------------------------%>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdOrganizationMapping">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------ajax ends here-----------------------------------%>
        <%---------------------------------page header-------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="COMMUNICATION RULE MAPPING"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%------------------------------------------pnl header----------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD6"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hdfSSCID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" SkinID="RequiredAndUniqueField" Text="Code"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" SkinID="Pages_Text_Mid" runat="server" TabIndex="1"
                                    AutoCompleteType="Disabled" OnTextChanged="txtCode_TextChanged" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSearchCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfSupplierID" runat="server" />
                            </td>
                            <%--<td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                        </td>--%>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                    AutoCompleteType="Disabled" runat="server">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <%---------------------------------pnlDetail------------------------------%>
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdOrganizationMapping" PageSize="50" runat="server" SkinID="Pages_Grid_Without_Height"
                                Height="450px" AllowMultiRowEdit="True" OnPreRender="grdOrganizationMapping_PreRender" OnItemDataBound="grdOrganizationMapping_ItemDataBound">
                                <MasterTableView HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdOrganizationMapping_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdOrganizationMapping_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="OrganizationUnitCode" HeaderText="OU Code" DataType="System.String"
                                            UniqueName="OrganizationUnitCode" ReadOnly="true" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnit" HeaderText="Organization Unit"
                                            DataType="System.String" UniqueName="OrganizationUnit" ReadOnly="true" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnit1" HeaderText="Organization Unit (Org. Lang.)"
                                            DataType="System.String" UniqueName="OrganizationUnit1" ReadOnly="true" HeaderStyle-Width="250px" />
                                        <telerik:GridNumericColumn DataField="OrganizationUnitID" HeaderText="OrganizationUnitID"
                                            NumericType="Number" DataType="System.Int32" UniqueName="OrganizationUnitID"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="CompanyCode" HeaderText="Company Code" DataType="System.String"
                                            UniqueName="CompanyCode" ReadOnly="true" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Company" HeaderText="Company" DataType="System.String"
                                            UniqueName="Company" ReadOnly="true" HeaderStyle-Width="250px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Company1" HeaderText="Company (Org. Lang.)" DataType="System.String"
                                            UniqueName="Company1" ReadOnly="true" HeaderStyle-Width="250px" />
                                        <telerik:GridNumericColumn DataField="CompanyID" HeaderText="CompanyID" UniqueName="CompanyID"
                                            HeaderStyle-Width="150px" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ModuleID" HeaderText="ModuleID" UniqueName="ModuleId"
                                            HeaderStyle-Width="150px" Visible="false" NumericType="Number" DataType="System.Int32">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridBoundColumn DataField="SituationDescription" HeaderText="Transactions"
                                            DataType="System.String" UniqueName="SituationDescription" ReadOnly="true" HeaderStyle-Width="250px" />
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                            HeaderText="SMS" DataField="IsSMSEnabled" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSMSEnabled" runat="server" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridDropDownColumn DataField="ContactSource" UniqueName="ContactSource" HeaderText="Contact Source"
                                            DataType="System.String" HeaderStyle-Width="100px" ListTextField="Description"
                                            DataSourceID="dsCommonCommunication" ListValueField="ID" SortExpression="ContactSource">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                            HeaderText="EMAIL" DataField="IsEmailEnabled" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkEmailEnabled" runat="server" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridDropDownColumn DataField="EmailSource" UniqueName="EmailSource" HeaderText="Email Source"
                                            DataType="System.String" HeaderStyle-Width="100px" ListTextField="Description" ItemStyle-Width="80px"
                                            DataSourceID="dsCommonCommunication" ListValueField="ID" SortExpression="EmailSource">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="70px"
                                            HeaderText="SMS Notification" DataField="IsSMSNotificationEnabled" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSMSNotificationEnabled" runat="server" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="70px"
                                            HeaderText="Whatsapp" DataField="IsWhatsappEnabled" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkWhatsappEnabled" runat="server" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridDateTimeColumn DataField="RespondInTime" UniqueName="RespondInTime" HeaderText="Respond In Hrs."
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:HH:mm}" PickerType="TimePicker">
                                        </telerik:GridDateTimeColumn>


                                        <telerik:GridBoundColumn DataField="Createdby" HeaderText="Created by" DataType="System.String"
                                            UniqueName="Createdby" ReadOnly="true" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String"
                                            UniqueName="CreationDate" ReadOnly="true" HeaderStyle-Width="150px" />
                                        <%--<telerik:GridBoundColumn DataField="Createdby" HeaderText="Created by" DataType="System.String"
                                        UniqueName="Createdby" ReadOnly="true" HeaderStyle-Width="250px" />
                                    <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String"
                                        UniqueName="CreationDate" ReadOnly="true" HeaderStyle-Width="150px" />--%>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <%----------------------------------operation button----------------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" CommandName="Save" CssClass="Operation_Button"
                            TabIndex="2" OnClick="btnSave_Click" Text="Save" ValidationGroup="SavingValidation"
                            Width="45px" />
                        <asp:Button ID="btnDelete" runat="server" CommandName="Delete" CssClass="Operation_Button"
                            TabIndex="2" OnClick="btnDelete_Click" Text="Delete" ValidationGroup="SavingValidation"
                            Width="45px" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%-------------------------------pnl messgae-----------------------------------------%>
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
                            <asp:ValidationSummary ID="vSummary" runat="server" SkinID="DentaSoft_vSummary" ValidationGroup="SavingValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%-----------------------------tool tip------------------------------%>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right"></td>
                    <td class="TD2"></td>
                    <td class="TD3" align="right"></td>
                    <td class="TD4"></td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                    </td>
                    <td>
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
                        <asp:Label ID="lblUserInformation" runat="server" Text="Organization level mapping."></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%---------------------------------------tool tip-------------------------------------------------------%>
        <asp:SqlDataSource ID="dsCommonCommunication" runat="server" OnInit="dsCommonCommunication_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                TabIndex="-1" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
