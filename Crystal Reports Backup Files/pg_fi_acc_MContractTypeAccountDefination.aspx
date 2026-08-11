<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_MContractTypeAccountDefination.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_acc_MContractTypeAccountDefination" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <form id="frmEmployeeLoanTypeDefinition" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountDefinationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdContractTypeAccountDefination">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdContractTypeAccountDefination" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CONTRACT TYPE DEFINITION"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlContractTypeAccountDefination" runat="server">
                    <table class="PanelTable">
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
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Finance_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfContractTypeAccountDefinationID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Finance_Text" TabIndex="2"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlContractTypeAccountDefinationDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdContractTypeAccountDefination" runat="server" OnPreRender="grdContractTypeAccountDefination_PreRender"
                                    OnNeedDataSource="grdContractTypeAccountDefination_NeedDataSource" OnItemCreated="grdContractTypeAccountDefination_ItemCreated"
                                    OnItemDataBound="grdContractTypeAccountDefination_ItemDataBound" OnItemCommand="grdContractTypeAccountDefination_ItemCommand"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" SkinID="Finance_Grid_Without_Height"
                                    Height="300px">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <%--<CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            TabIndex="3" onkeydown="AddNewRow(grdContractTypeAccountDefination)">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Account : " runat="server" SkinID="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>--%>
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdContractTypeAccountDefination)" TabIndex="3">
                                                        </asp:LinkButton>
                                                    </td>
                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnText" Text="Selected Account : " runat="server" Font-Bold="true"
                                                        SkinID="NoSkin"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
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
                                            <telerik:GridNumericColumn DataField="ContractTypeAccountDefinationDetailID" UniqueName="ContractTypeAccountDefinationDetailID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ContractTypeAccountDefinationID" UniqueName="ContractTypeAccountDefinationID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridDropDownColumn DataField="AccountDefinationUsageTypeID" UniqueName="AccountDefinationUsageTypeID#"
                                                HeaderText="Usage" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true" DataType="System.String"
                                                ListTextField="Description" ListValueField="AccountDefinationUsageTypeID" DataSourceID="dsAccountDefinationUsageType">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="AccountDefinationUsageType" UniqueName="AccountDefinationUsageType"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="250px" DataType="System.String"
                                                Visible="false" />
                                            <telerik:GridNumericColumn DataField="ChartofaccountID" UniqueName="ChartofaccountID#"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ChartofaccountCode" UniqueName="ChartofaccountCode@"
                                                HeaderText="Chart Of Account Code" HeaderStyle-Width="160px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Chartofaccount" UniqueName="Chartofaccount$"
                                                HeaderText="Chart Of Account" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID#"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                                HeaderText="Account Code" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                                HeaderText="Account" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID" HeaderText="Currency"
                                                HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" DataType="System.String"
                                                ListTextField="ISOCode" ListValueField="CurrencyID" DataSourceID="dsCurrency"
                                                Visible="false">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false" />
                                            <%--<telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                            HeaderText="Effective From" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true"  DataFormatString="{0:dd-MM-yyyy}" >
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To"
                                            DataType="System.DateTime" HeaderStyle-Width="150px"  DataFormatString="{0:dd-MM-yyyy}" >
                                        </telerik:GridDateTimeColumn>--%>
                                            <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                                HeaderText="Effective From" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Bold="true">
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To" DataFormatString="{0:dd-MM-yyyy}"
                                                DataType="System.DateTime" HeaderStyle-Width="150px">
                                            </telerik:GridDateTimeColumn>
                                            <%-- <telerik:GridDateTimeColumn DataField="EffectiveFrom_Old" UniqueName="EffectiveFrom_Old"
                                            DataType="System.DateTime" Visible="false">
                                        </telerik:GridDateTimeColumn>--%>
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Font-Italic="true" HeaderStyle-Width="100px"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                DataType="System.DateTime" HeaderStyle-Font-Italic="true" ReadOnly="true" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Font-Italic="true" HeaderStyle-Width="100px"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" UniqueName="ModificationDate"
                                                HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Font-Italic="true"
                                                HeaderStyle-Width="150px" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling SaveScrollPosition="false" />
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
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="10"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="11">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="12"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="13"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="4" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="5" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="6" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="7" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="8" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="9" OnClick="btnLanguage_Click" />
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
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsCurrency" runat="server" OnInit="dsCurrency_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsAccountDefinationUsageType" runat="server" OnInit="dsAccountDefinationUsageType_Init"></asp:SqlDataSource>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
