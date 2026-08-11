<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TInboundShipping_Detail.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_PP_TInboundShipping_Detail" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport(varFileName, varFlag) {
                var oWnd = radopen("../General/pg_General_TUploadScannedFiles.aspx?FileName=" + varFileName + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdJobCartInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="INBOUND SHIPPING DETAIL" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobEntryRegister" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="8" />
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="9" />
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Inbound Shipping Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                 <telerik:RadGrid ID="grdJobCartInformation" runat="server" Height="450px"
                                        OnItemCreated="grdJobCartInformation_ItemCreated" OnItemDataBound="grdJobCartInformation_ItemDataBound"
                                    OnItemCommand="grdJobCartInformation_ItemCommand" TabIndex="-1" SkinID="Pages_Grid_Without_Height_Export"
                                        AllowSorting="false" AllowCustomPaging="true" OnColumnCreated="grdJobCartInformation_ColumnCreated"
                                    AllowPaging="true" PageSize="15" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
                                     OnPageIndexChanged="grdJobCartInformation_PageIndexChanged"
                                    AllowMultiRowEdit="true" OnPreRender="grdJobCartInformation_PreRender" 
                                     OnNeedDataSource="grdJobCartInformation_NeedDataSource"
                                     GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" 
                                    AutoGenerateColumns="false" ShowFooter="false" ExportSettings-ExportOnlyData="true">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Inbound Shipping" IgnorePaging="true" >
                                        <Excel Format="Html" FileExtension=".xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" Visible="false">
                                            </telerik:GridButtonColumn>

                                            <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate" HeaderText="Transactiondate"
                                                HeaderStyle-Width="100px"  DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Customer Code" ReadOnly="true"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Customer" HeaderText="Customer" DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="NumberOfCustomers" UniqueName="NumberOfCustomers" HeaderText="Number Of Cases"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Courier" UniqueName="Courier" HeaderText="Courier" ReadOnly="true"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="TracingNo" UniqueName="TracingNo" HeaderText="Tracing No"
                                                HeaderStyle-Width="80px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridTemplateColumn DataField="FileNames" UniqueName="FileNames" HeaderText="Send Email"
                                                DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>

                                                    <asp:LinkButton ID="btnViewFile" runat="server" Text=' <%# Eval("FileName") %>' ForeColor="Blue"
                                                        OnClick="btnViewFile_Click" Visible="false"></asp:LinkButton>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                                <asp:LinkButton ID="btnUploadFile" runat="server" Text="Attach File" ForeColor="Blue"
                                                                    OnClick="lnkbtnFile_Click" Visible="false"></asp:LinkButton>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                                    <asp:LinkButton ID="lnkbtnSendEmail" runat="server" Text="Send Email" ForeColor="Blue"
                                                                        OnClick="lnkbtnSendEmail_Click"></asp:LinkButton>

                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath"
                                                DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="FileName"
                                                DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                            <telerik:GridCheckBoxColumn DataField="MailSent" UniqueName="MailSent" HeaderText="MailSent"
                                                DataType="System.Boolean" HeaderStyle-Width="150px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="BranchID" UniqueName="BranchID" HeaderText="BranchID"
                                                HeaderStyle-Width="500px" DataType="System.String" ReadOnly="true" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber" HeaderText="Transactionnumber"
                                                HeaderStyle-Width="100px"  DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" ReadOnly="true" Visible="false" />

                                            <telerik:GridNumericColumn DataField="CustomerBranchID" UniqueName="CustomerBranchID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Description" HeaderText="Description" DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" Visible="false" />
                                        </Columns>
                                    </MasterTableView>
                                   <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true" />

                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
