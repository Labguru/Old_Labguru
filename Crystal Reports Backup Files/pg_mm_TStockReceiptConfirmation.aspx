<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TStockReceiptConfirmation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_TStockReceiptConfirmation" EnableEventValidation="true"
    Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
             function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMM_TStockReceiptConfiramtion" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>


                <telerik:AjaxSetting AjaxControlID="grdStockReceiptConfiramtionDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtText" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccept">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtText" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtText" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="STOCK RECEIPT CONFIRMATION">
                    </asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>



        <div class="Control_Holder_Head">
            <div class="Control_Holder">

                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                        <td class="TD1_5"></td>
                        <td class="TD1_6"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblText" runat="server" Text="Transaction Number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtText" runat="server" SkinID="Logistic_Text_Mid" TabIndex="1" />
                        </td>

                        <td>
                            <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Select" OnClick="btnGetDetail_Click"
                                TabIndex="2" />
                        </td>
                    </tr>
                </table>

            </div>
        </div>
        <div class="Control_Holder">
            <br />
            <telerik:RadGrid ID="grdStockReceiptConfiramtionDetails" runat="server"
                Height="400px" AutoGenerateColumns="false" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                GridLines="Both" ShowFooter="true"
                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" OnItemCreated="grdStockReceiptConfiramtionDetails_ItemCreated">
                <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Stock Receipt Confiramtion" IgnorePaging="true">
                    <Excel Format="Html" FileExtension="xls" />
                </ExportSettings>
                <MasterTableView CommandItemDisplay="Top" Width="100%" NoMasterRecordsText="No Data Found." ShowGroupFooter="true" GroupLoadMode="Client" GroupsDefaultExpanded="true">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                            Text="Export to Excel" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="40px"
                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectAll" Checked='<%# Eval("Select")%>' runat="server" />
                            </ItemTemplate>
                            <HeaderTemplate>
                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdStockReceiptConfiramtionDetails_ToggleSelectedState" />
                            </HeaderTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn DataField="ShippingOrganizationUnitCode" UniqueName="ShippingOrganizationUnitCode" HeaderText="Shipping OU Code"
                            HeaderStyle-Width="200px">
                        </telerik:GridBoundColumn>



                        <telerik:GridBoundColumn DataField="ReceivingOrganizationUnitCode" UniqueName="ReceivingOrganizationUnitCode" HeaderText="Receiving OU Code"
                            HeaderStyle-Width="100px" Visible="false">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                            HeaderText="Transaction Number" HeaderStyle-Width="120px">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                            HeaderText="Transaction Date" HeaderStyle-Width="150px"
                            DataType="System.String">
                        </telerik:GridBoundColumn>

                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />

                        <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="Code"
                            HeaderStyle-Width="50px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                            HeaderStyle-Width="250px">
                        </telerik:GridBoundColumn>

                        <telerik:GridNumericColumn DataField="TransferUnits" UniqueName="TransferUnits"
                            HeaderText="Transfered Units" DataType="System.Int32" HeaderStyle-Width="100px"
                            NumericType="Number" />

                        <telerik:GridNumericColumn DataField="ReceivedUnits" UniqueName="ReceivedUnits"
                            HeaderText="Received Units" DataType="System.Int32" HeaderStyle-Width="100px"
                            NumericType="Number" />
                        <%-- //add by rupesh--%>
                        <telerik:GridNumericColumn DataField="FinalPriceInLocal" UniqueName="FinalPriceInLocal"
                            HeaderText="Rate" DataType="System.Int32" HeaderStyle-Width="100px"
                            NumericType="Number" />
                       
                        <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Right"
                              HeaderStyle-Width="80px" ReadOnly="true" DataType="System.Decimal"  Aggregate="sum" FooterText="Total Amount : " FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:.'.00'}" />
                         <%-- //add by rupesh--%>
                        <telerik:GridNumericColumn DataField="BarcodeID" UniqueName="BarcodeID" Visible="false"
                            NumericType="Number" DataType="System.Int32" />

                        <telerik:GridBoundColumn DataField="BarcodeNo" UniqueName="BarcodeNo" HeaderText="Barcode No" HeaderStyle-Width="100px">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="AuthorizeBy" UniqueName="AuthorizeBy" HeaderText="Authorize By"
                            HeaderStyle-Width="150px">
                        </telerik:GridBoundColumn>

                    </Columns>
                </MasterTableView>

            </telerik:RadGrid>
        </div>
        <br />

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">

                        <asp:Button ID="btnAccept" runat="server" Text="Accept" CssClass="Operation_Button"
                            Width="60px" TabIndex="0" OnClick="btnAccept_Click" ValidationGroup="SavingValidation"
                            CommandName="Accept"></asp:Button>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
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

    </form>
</body>
</html>
