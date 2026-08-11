<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Common_ID.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_pp_Common_ID" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmNumberingSystem" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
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
                <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlManualNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCompanyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlManualNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlManualNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlManualNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlManualNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblImpressionCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionnumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnImpressionCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdNumberingInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSSC">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlManualNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtrvwNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnUpdate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdNumberingInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%--<telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"  />--%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="COMMON ID" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <asp:Panel ID="pnlNumberingSystemInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD6"></td>
                        <td class="TD5"></td>
                    </tr>
                    <tr>

                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblBusinessprocess" runat="server" Text="Business process" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox ID="cmbSSC" runat="server" SkinID="Pages_Combo" AutoPostBack="true" AllowCustomText="true" MarkFirstMatch="true"
                                OnSelectedIndexChanged="cmbSSC_SelectedIndexChanged">
                            </telerik:RadComboBox>
                            <%--<telerik:RadComboBox ID="cmbUserDefine" runat="server" SkinID="Pages_Combo" Width="450px"
                            AutoPostBack="true" TabIndex="1" Visible="false">
                            <Items>
                                <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                            </Items>
                            <ItemTemplate>
                                <div id="div2">
                                    <telerik:RadTreeView runat="server" ID="rdtrvwNumberingSystem" DataSourceID="dsMainMenu"
                                        DataFieldID="SoftwareSubComponentID" DataFieldParentID="ParentID" DataTextField="SoftwareSubComponent"
                                        DataValueField="SoftwareSubComponentID"   Height="300px">
                                        <DataBindings>
                                            <telerik:RadTreeNodeBinding TextField="SoftwareSubComponent" Expanded="true" Checked="true"
                                                Checkable="true" PostBack="true" />
                                        </DataBindings>
                                    </telerik:RadTreeView>
                                </div>
                            </ItemTemplate>
                        </telerik:RadComboBox>--%>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblScopeCap" runat="server" Text="Scope" Visible="false"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtScope" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                TabIndex="-1" Visible="false">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfScopeLevelID" runat="server" />
                        </td>


                        <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                        <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        <td>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="270px"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" HighlightTemplatedItems="true" SkinID="Pages_Combo"
                                TabIndex="5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged">
                                <HeaderTemplate>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                    Visible="false"></asp:Label>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" TabIndex="-1"
                                SkinID="Pages_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td align="right" colspan="7">
                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="6" /></td>
                        <td>
                            </td>
                       
                    </tr>
                </table>
            </asp:Panel>
        </div>
        
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Common Id Details"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdNumberingInformation" runat="server" SkinID="Pages_Grid"
                            OnItemDataBound="grdNumberingInformation_ItemDataBound" OnItemCommand="grdNumberingInformation_ItemCommand">
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        onkeydown="AddNewRow(grdNumberingInformation)" TabIndex="6">
                                    </asp:LinkButton>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Numbering System : " runat="server"
                                        SkinID="No_Skin"></asp:Label>
                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                        InsertImageUrl="../Image/AddRecord.gif" Visible="false">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                        HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                        Visible="false">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridBoundColumn DataField="SoftwareSubComponentID" UniqueName="SoftwareSubComponentID"
                                        HeaderText="SSCID" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                                        HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="ColumnSequence" UniqueName="ColumnSequence" ReadOnly="true"
                                        HeaderText="ColumnSequence" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" />
                                    <telerik:GridBoundColumn DataField="NumberingsystemDetailID" UniqueName="NumberingsystemDetailID" HeaderText="NumberingsystemDetailID" DataType="System.String"
                                        HeaderStyle-Width="150px" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="LastGeneratedID" UniqueName="LastGeneratedID" HeaderText="LastGeneratedID"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="MaxID" UniqueName="MaxID" HeaderText="MaxID" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Update" DataField="Update"
                                        UniqueName="Update" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnUpdate" runat="server" ForeColor="Blue" Text="Update" OnClick="lnkbtnUpdate_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="UpdateDateTime" UniqueName="UpdateDateTime" HeaderText="UpdateDateTime Date"
                                        DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="LastUpdatedSSCID" UniqueName="LastUpdatedSSCID" HeaderText="LastUpdatedSSCID"
                                        DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        &nbsp;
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
                            ValidationGroup="SavingValidation" CommandName="Save" Visible="false"
                            TabIndex="7" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="9" Visible="false" />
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
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td class="TD2">
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td class="TD3" align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td class="TD4">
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
        <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>--%>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:SqlDataSource ID="dsMainMenu" OnInit="dsMainMenu_Init" runat="server"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvUserDefine" runat="server" ControlToValidate="cmbSSC"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Visible="true">
            </asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Visible="true"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
