<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Prospect.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_Prospect" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_ProspectAttempts(ID) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_ProspectAttempts.aspx?ID=" + ID, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobEntry_RX(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent, varImpNo) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&ImpNo=" + varImpNo, "RadWindow1");
                oWnd.Center();
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmProspect" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnrdwinClose" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                  <telerik:AjaxSetting AjaxControlID="txtCityCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCityCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCityDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCityID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCityCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCityCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCityDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCityID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCityCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCityDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCityID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProspectDetailInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProspectDetailInfo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PROSPECT" SkinID="ScreenInformation"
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
            <div class="Control_Holder">
                <asp:Panel ID="pnlProspectInformation" runat="server">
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
                             <td style="display:none">
                                <asp:Label ID="lblFromCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td style="display:none">
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imbbtnFromCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdFCustomerID" runat="server" />
                            </td>
                            <td colspan="2" style="display:none">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>

                             <td>
                             <asp:Label ID="lblSearchCustomer" runat="server" Text="Customer" ></asp:Label>
                              </td>
                            <td>
                        <telerik:RadComboBox ID="cmbCustomer" SkinID="Pages_Combo" runat="server" Width="240px" AutoPostBack="true"
                            DropDownWidth="350px" Height="190px" TabIndex="1" HighlightTemplatedItems="true"
                            MarkFirstMatch="true" Filter="Contains"  OnSelectedIndexChanged="cmbCustomer_SelectedIndexChanged"
                             ToolTip="Select Customer Description to Search" placeholder="Select Customer Code" backgroundcolor="white">
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSearchCustomerDescription" Style="font-size: 12PX;" runat="server" Text='<%# Eval("Description")%>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSearchCustomerDescriptionCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                                        </td>
                             <td>
                                <asp:Label ID="lblCity" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCityCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCityCode_TextChanged_new" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromCityCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imbbtnFromCity_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCityID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCityDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>

                             <td>
                                <asp:Label ID="lblSource" runat="server" Text="Source"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbSource" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            </tr>

                        <tr>
                           
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStatus" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            
                            
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDetailedInfo" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblCommentsDetail" runat="server" Text="Prospect Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <div class="Control_Holder">
                    <asp:Label ID="lblRecordCount" runat="server" ForeColor="Red" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                    <br />
                    <telerik:RadGrid ID="grdProspectDetailInfo" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                        EnableViewState="true" Height="435px" AllowMultiRowEdit="true"
                        OnNeedDataSource="grdProspectDetailInfo_NeedDataSource" OnItemCommand="grdProspectDetailInfo_ItemCommand"
                        OnPreRender="grdProspectDetailInfo_PreRender" OnItemCreated="grdProspectDetailInfo_ItemCreated"
                        OnItemDataBound="grdProspectDetailInfo_ItemDataBound" OnSortCommand="grdProspectDetailInfo_SortCommand"
                        AllowSorting="false" AllowPaging="true" AllowCustomPaging="true" PageSize="14"
                        OnPageIndexChanged="grdProspectDetailInfo_PageIndexChanged">
                        <MasterTableView EditMode="InPlace" Width="100%" CommandItemDisplay="Top" HeaderStyle-HorizontalAlign="Center">
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdCustomerDebitCreditNoteWOInvDetailInformation)" TabIndex="32">
                                            </asp:LinkButton>
                                        </td>
                                        <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnText" Text="Customer Detail: " runat="server" Font-Bold="true"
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
                                    EditImageUrl="../Image/False.JPG" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../Image/Update.gif" CancelImageUrl="../Image/Cancel.gif"
                                    InsertImageUrl="../Image/AddRecord.gif">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" Visible="false">
                                </telerik:GridButtonColumn>
                                <telerik:GridBoundColumn DataField="Source" UniqueName="Source#" HeaderText="Source"
                                    DataType="System.String" HeaderStyle-Width="90px" SortExpression="Source" HeaderStyle-Font-Bold="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode#" HeaderText="Customer Code"
                                    DataType="System.String" HeaderStyle-Width="90px" SortExpression="CustomerCode" HeaderStyle-Font-Bold="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer#" HeaderText="Customer"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="Customer" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="OfficeCode" UniqueName="OfficeCode#" HeaderText="Office Code"
                                    HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="OfficeCode"  HeaderStyle-Font-Bold="true"/>
                                <telerik:GridBoundColumn DataField="Office" UniqueName="Office#" HeaderText="Office"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="Office" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="FirstName" UniqueName="FirstName#" HeaderText="First Name"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="LastName" UniqueName="LastName#" HeaderText="Last Name"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Address1" UniqueName="Address1#" HeaderText="Address 1"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="Address1" HeaderStyle-Font-Bold="true"/>
                                <telerik:GridBoundColumn DataField="Address2" UniqueName="Address2#" HeaderText="Address 2"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="Address2" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Area" UniqueName="Area#" HeaderText="Area"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="City" UniqueName="City#" HeaderText="City"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Station" UniqueName="Station#" HeaderText="Station"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true"/>
                                <telerik:GridBoundColumn DataField="State" UniqueName="State#" HeaderText="State"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true"/>
                                <telerik:GridBoundColumn DataField="Country" UniqueName="Country#" HeaderText="Country"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true"/>
                                <%--<telerik:GridBoundColumn DataField="Zip" UniqueName="Zip#" HeaderText="Zip"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" HeaderStyle-Font-Bold="true"/>--%>

                                <telerik:GridNumericColumn DataField="Zip" UniqueName="Zip#" HeaderText="Zip"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="Zip" HeaderStyle-Font-Bold="true"/>

                                <telerik:GridNumericColumn DataField="ContactNo" UniqueName="ContactNo#" HeaderText="Contact No"
                                    HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="ContactNo" MaxLength="10" HeaderStyle-Font-Bold="true"/>
                                <telerik:GridBoundColumn DataField="EmailID" UniqueName="EmailID" HeaderText="Email ID"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" SortExpression="EmailID" />
                                <telerik:GridDropDownColumn DataField="Status" UniqueName="Status#" HeaderText="Status"
                                    DataType="System.String" HeaderStyle-Width="150px" ListTextField="Description"
                                    DataSourceID="dsProspectStatus" ListValueField="ProspectStatusID" SortExpression="Status" HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                    DataField="Attempt" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAttempt" runat="server" Text='<%# Eval("Attempt") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text='<%# Eval("Attempt") %>'
                                            OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                           <%--<telerik:GridDateTimeColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate#" HeaderText="Last Follow Up Date"
                                    HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px"  DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  HeaderStyle-Font-Bold="true"
                                    DataType="System.DateTime"  PickerType="DatePicker" ReadOnly="true" />--%>
                                  <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate#" HeaderText="Last Follow Up Date"
                                                HeaderStyle-Width="155px"  ItemStyle-VerticalAlign="Top"
                                                DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true" />
                                <telerik:GridDropDownColumn DataField="PriceListID" UniqueName="PriceListID#" HeaderText="Price List"
                                    DataType="System.String" HeaderStyle-Width="150px" ListTextField="Description"
                                    DataSourceID="dsPriceList" ListValueField="ParentPriceListID" SortExpression="ID" HeaderStyle-Font-Bold="true">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true" />
                                  

                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    DataType="System.String" HeaderStyle-Width="100px" Visible="true" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    Visible="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                    HeaderStyle-Width="130px" ReadOnly="true" />
                               <telerik:GridNumericColumn DataField="ProspectID" UniqueName="ProspectID" Visible="false" DataType="System.Int32"></telerik:GridNumericColumn>
                                <%-- <telerik:GridBoundColumn DataField="ProspectID" UniqueName="ProspectID" Visible="false" DataType="System.Int32" />--%>
                            </Columns>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="false" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed;" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="21" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="23" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="25" />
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
        <asp:SqlDataSource ID="dsProspectStatus" runat="server" OnInit="dsProspectStatus_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsPriceList" runat="server" OnInit="dsPriceList_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent1" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
    </form>
</body>
</html>
