<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_CustomerFeedback_Portal.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_CustomerFeedback_Portal" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: 15px;
        }
    </style>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function OpenThenPrint(htmlContent) {
                //debugger;
                var printWindow = window.open('', '_blank', 'height=600,width=800');
                printWindow.document.write(htmlContent);
                printWindow.document.close();
                setTimeout(function () {
                    printWindow.print();
                }, 500);
                return false;
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("lnkbtnFiles") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmCustomerFeedback_Portal" runat="server" defaultbutton="btnrdwinClose">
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerFeedbackPortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerFeedbackPortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOffice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerFeedbackPortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRefCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerFeedbackPortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPatient">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerFeedbackPortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerFeedback_Portal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerFeedbackPortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerFeedback_Portal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CASE FEEDBACK FROM CUSTOMER PORTAL" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlCustomerFeedbackPortal" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomer" runat="server" TabIndex="1" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    OnSelectedIndexChanged="cmbCustomer_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRefCustomer" runat="server" Text="Ref. Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbRefCustomer" runat="server" TabIndex="2" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    OnSelectedIndexChanged="cmbRefCustomer_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblOffice" runat="server" Text="Office"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOffice" runat="server" TabIndex="3" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    AutoPostBack="false">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblPatient" runat="server" Text="Patient"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPatient" runat="server" TabIndex="4">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblImpNo" runat="server" Text="Imp. No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtImpNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" TabIndex="5">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="8" OnClick="btnGetDetails_Click" ValidationGroup="SavingValidationGetDetail" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlCustomerFeedback_Portal" runat="server">
            <div class="Control_Holder_Head">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                        <td class="TD1_5"></td>
                        <td class="TD1_6"></td>
                        <td class="TD1_7"></td>
                        <td class="TD1_8"></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lblRecordCount" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdCustomerFeedback_Portal" runat="server" SkinID="Pages_Grid_Without_Height_Print" Height="500px" Width="100%"
                                OnPreRender="grdCustomerFeedback_Portal_PreRender" OnNeedDataSource="grdCustomerFeedback_Portal_NeedDataSource"
                                OnItemDataBound="grdCustomerFeedback_Portal_ItemDataBound" OnItemCommand="grdCustomerFeedback_Portal_ItemCommand"
                                OnItemCreated="grdCustomerFeedback_Portal_ItemCreated" AllowSorting="false"
                                AllowPaging="true" AllowCustomPaging="true" PageSize="30" OnPageIndexChanged="grdCustomerFeedback_Portal_PageIndexChanged">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                            Text="Export to Excel" OnClick="gridBtnExcel_Click" />
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridTemplateColumn DataField="Files" UniqueName="Files" HeaderText="View Related Files"
                                            HeaderStyle-Width="80px" ReadOnly="true" Visible="true"
                                            DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnFiles" runat="server" Text='<%# Eval("Files") %>'
                                                    ForeColor="Blue" ToolTip="Click to view Files" OnClick="lnkbtnFiles_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo"
                                            HeaderText="Imp. No" HeaderStyle-Width="90px" ItemStyle-VerticalAlign="Middle" DataType="System.string" />

                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Date"  DataFormatString="{0:dd-MM-yyyy}" 
                                            HeaderStyle-Width="100px" ReadOnly="true" DataType="System.DateTime" Visible="true" />

                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="100px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="true" />

                                        <telerik:GridBoundColumn DataField="RefCustomer" UniqueName="RefCustomer" HeaderText="Ref. Customer" HeaderStyle-Width="100px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="true" />

                                        <telerik:GridBoundColumn DataField="Office" UniqueName="Office" HeaderText="Office" HeaderStyle-Width="100px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="true" />

                                        <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor" HeaderStyle-Width="120px"
                                            ReadOnly="true" Visible="true" DataType="System.String" />

                                        <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient" HeaderStyle-Width="80px"
                                            ReadOnly="true" Visible="true" DataType="System.String" />

                                        <telerik:GridBoundColumn DataField="FeedbackBy" UniqueName="FeedbackBy" HeaderText="Feedback Given By" HeaderStyle-Width="100px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true" />
                                    <KeyboardNavigationSettings FocusKey="G" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="53" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
    </form>
</body>
</html>
