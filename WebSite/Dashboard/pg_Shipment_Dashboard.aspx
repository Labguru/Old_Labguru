<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Shipment_Dashboard.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_Shipment_Dashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            border-radius: 4px;
            text-shadow: 0 1px 1px rgba(0, 0, 0, 0.2);
        }

        .button-success {
            background: rgb(28, 184, 65); /* this is a green */
        }

        .btnEmail {
            background: #3498db;
            background-image: -webkit-linear-gradient(top, #3498db, #2980b9);
            background-image: -moz-linear-gradient(top, #3498db, #2980b9);
            background-image: -ms-linear-gradient(top, #3498db, #2980b9);
            background-image: -o-linear-gradient(top, #3498db, #2980b9);
            background-image: linear-gradient(to bottom, #3498db, #2980b9);
            -webkit-border-radius: 28;
            -moz-border-radius: 28;
            border-radius: 28px;
            font-family: Arial;
            color: #ffffff;
            font-size: 20px;
            padding: 7px 20px 7px 20px;
            text-decoration: none;
        }

            .btnEmail:hover {
                background: #3cb0fd;
                background-image: -webkit-linear-gradient(top, #3cb0fd, #3498db);
                background-image: -moz-linear-gradient(top, #3cb0fd, #3498db);
                background-image: -ms-linear-gradient(top, #3cb0fd, #3498db);
                background-image: -o-linear-gradient(top, #3cb0fd, #3498db);
                background-image: linear-gradient(to bottom, #3cb0fd, #3498db);
                text-decoration: none;
            }
    </style>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>




</head>
<body>
    <form id="frmShipmentDashboard" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShipmentDashboard" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShipmentDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShipmentDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdShipmentDashboard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShipmentDashboard" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="UNDELIVERED SHIPMENT DASHBOARD" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlDetailedInfo" runat="server" Visible="true">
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
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="12">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOU" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblDuration" runat="server" Text="Duration" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td align="left">
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" TabIndex="1" DropDownWidth="146px"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="30" Text="Last 30 Days" Selected="true" />
                                        <telerik:RadComboBoxItem Value="90" Text="Last 3 Months" />
                                        <telerik:RadComboBoxItem Value="180" Text="Last 6 Months" />
                                        <telerik:RadComboBoxItem Value="275" Text="Last 9 Months" />
                                        <telerik:RadComboBoxItem Value="365" Text="Last 1 Year" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <%--  <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td align="left">
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStatus" runat="server" TabIndex="2" DropDownWidth="146px"
                                    OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="All" />
                                        <telerik:RadComboBoxItem Value="1" Text="In Transit" Selected="true"/>
                                        <telerik:RadComboBoxItem Value="2" Text="Excemption" />
                                        <telerik:RadComboBoxItem Value="3" Text="Delivered" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>--%>
                        </tr>
                    </table>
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
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdShipmentDashboard" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                    EnableViewState="true" Height="525px" AllowMultiRowEdit="true" OnNeedDataSource="grdShipmentDashboard_NeedDataSource"
                                    OnItemCommand="grdShipmentDashboard_ItemCommand" OnPreRender="grdShipmentDashboard_PreRender"
                                    OnItemCreated="grdShipmentDashboard_ItemCreated" OnItemDataBound="grdShipmentDashboard_ItemDataBound"
                                    AllowSorting="false"
                                    AllowPaging="true" AllowCustomPaging="true" PageSize="15" OnPageIndexChanged="grdShipmentDashboard_PageIndexChanged"
                                    >
                                    <ExportSettings>
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" Visible="false"
                                                EditImageUrl="../Image/False.JPG" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../Image/Update.gif" CancelImageUrl="../Image/Cancel.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" Visible="false">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Challan No"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="80px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                                HeaderText="Date" DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Width="80px"
                                                ReadOnly="true">
                                            </telerik:GridDateTimeColumn>
                                            <telerik:GridBoundColumn DataField="Courier" UniqueName="Courier" HeaderText="Courier"
                                                ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-Width="80px" />

                                            <telerik:GridTemplateColumn DataField="TrackingNo" UniqueName="TrackingNo" HeaderText="AWB No"
                                                HeaderStyle-Width="130px" ReadOnly="true" Visible="true"
                                                DataType="System.String">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="lnkbtnAWBNo" runat="server" Text='<%# Eval("TrackingNo") %>' NavigateUrl='<%# Eval("CollecttrackingURL") %>'
                                                        ForeColor="Blue" SkinID="none" Target="_blank"></asp:HyperLink>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridBoundColumn DataField="Cases" UniqueName="Cases" HeaderText="Cases"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="60px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="Code"
                                                ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-Width="80px" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Client Name"
                                                ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-Width="200px" />

                                            <telerik:GridBoundColumn DataField="ThirdPartyCustomerCode" UniqueName="ThirdPartyCustomerCode" HeaderText="Third Party Customer"
                                                ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-Width="200px" />

                                            <telerik:GridBoundColumn DataField="RefCustomerCode" UniqueName="RefCustomerCode" HeaderText="Code"
                                                ReadOnly="true" DataType="System.String" Visible="false" HeaderStyle-Width="80px" />
                                            <telerik:GridBoundColumn DataField="RefCustomer" UniqueName="RefCustomer" HeaderText="Ref Cust"
                                                ReadOnly="true" DataType="System.String" Visible="false" HeaderStyle-Width="200px" />

                                            <telerik:GridDropDownColumn DataField="StatusID" UniqueName="StatusID" HeaderText="Status"
                                                DataType="System.Byte" DataSourceID="dsStatus" ListTextField="Description" HeaderStyle-Width="100px"
                                                ListValueField="StatusID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridDateTimeColumn DataField="DeliveryDate" UniqueName="DeliveryDate" HeaderStyle-Width="120px"
                                                HeaderText=" Delivery Date" DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}"  />
                                            <telerik:GridDropDownColumn DataField="ShipmentTypeID" UniqueName="ShipmentTypeID" HeaderText="Shipment Type"
                                                DataType="System.Byte" DataSourceID="dsShipmentType" ListTextField="Description" HeaderStyle-Width="90px"
                                                ListValueField="StatusID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridCheckBoxColumn DataField="Accepted" UniqueName="Accepted" HeaderText="Is Accepted" ItemStyle-HorizontalAlign="Center"
                                                HeaderStyle-Width="80px" DataType="System.Boolean" Visible="true" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="FinalAmount" UniqueName="FinalAmount" HeaderText="Amount"
                                                HeaderStyle-Width="60px" DataType="System.Decimal" Visible="true" DataFormatString="{0:n}">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="Weight" UniqueName="Weight" HeaderText="Weight" DataFormatString="{0:n}"
                                                HeaderStyle-Width="60px" DataType="System.Decimal" Visible="true">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                HeaderStyle-Width="150px" ReadOnly="true" DataType="System.DateTime" Visible="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="true" />
                                            <telerik:GridBoundColumn DataField="modificationDate" UniqueName="modificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                HeaderStyle-Width="150px" ReadOnly="true" DataType="System.DateTime" Visible="true" />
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
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <%-- <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="21" />
                    </asp:Panel>--%>
                </td>
            </tr>
        </table>

        <asp:SqlDataSource ID="dsStatus" runat="server" OnInit="dsStatus_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsShipmentType" runat="server" OnInit="dsShipmentType_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
