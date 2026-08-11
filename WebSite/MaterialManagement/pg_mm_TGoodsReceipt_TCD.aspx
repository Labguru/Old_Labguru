<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TGoodsReceipt_TCD.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_TGoodsReceipt_TCD" EnableEventValidation="true"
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
            function Open_LinkReport(varTransNo, varFileName, varFlag) {
                var oWnd = radopen("../General/pg_General_TUploadScannedFiles.aspx?TransNo=" + varTransNo + "&FileName=" + varFileName + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }

            function Confirmation(BTN) {
                return confirm("Are you sure to Proceed ?");
            }


            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnViewFile") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_AttachedFiles() {
                alert("Hi");
                var oWnd = radopen("../TicketManagement/pg_tm_viewImage.aspx", "RadWindow1");
                oWnd.Center();
            }

            var myWindow;
            function Open_AttachedFilesInBrowser() {
                myWindow = radopen("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow1");
                myWindow.Center();
                setInterval(function () { closeWin() }, 3000);
            }
            function closeWin() {
                myWindow.Close();
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMM_TGoodsRecept_TCD" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdGoodsReceipt_TCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTotalTaxAndChragesAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTCDAmount" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPendingGoodsReceipt">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBillOfEntryNumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCalculate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTotalTaxAndChragesAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTCDAmount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTotalTaxAndChragesAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBillOfEntryNumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTCDDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPendingGoodsReceipt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTotalTaxAndChragesAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTCDAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBillOfEntryNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBillOfEntryNumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGoodsReceipt_TCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="Pending Goods Receipt for TCD Updation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <br />
            <telerik:RadGrid ID="grdPendingGoodsReceipt" runat="server" OnPreRender="grdPendingGoodsReceipt_PreRender"
                AllowMultiRowEdit="true" Height="220px" AutoGenerateColumns="false" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                GridLines="Both" OnNeedDataSource="grdPendingGoodsReceipt_NeedDataSource" OnItemCommand="grdPendingGoodsReceipt_ItemCommand"
                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid">
                <MasterTableView CommandItemDisplay="None" Width="100%">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                            HeaderText="Transaction Number" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                            HeaderText="Transaction Date" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left"
                             DataFormatString="{0:dd-MM-yyyy}"  ItemStyle-VerticalAlign="Middle" DataType="System.String"
                            ReadOnly="true" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                            HeaderStyle-Width="70px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" HeaderText="Supplier"
                            HeaderStyle-Width="100px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="SupplierDocumentNumber" UniqueName="SupplierDocumentNumber"
                            HeaderText="Supp. Doc. No." HeaderStyle-Width="100px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                            HeaderStyle-Width="120px">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="TransAmount" UniqueName="TransAmount" HeaderText="Trans. Amount"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="TransTCDAmount" UniqueName="TransTCDAmount" HeaderText="Trans. TCD Amount"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ExchangeRate" UniqueName="ExchangeRate" HeaderText="Exchange Rate"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="TCDAmount" UniqueName="TCDAmount" HeaderText="TCDAmount (INR)"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount (INR)"
                            HeaderStyle-Width="100px" DataFormatString="{0:F}">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                            HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="10px" Visible="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                            HeaderStyle-Width="10px" Visible="false">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                            HeaderText="ModuleReferenceID" HeaderStyle-Width="10px" Visible="false">
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
                <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                        UseStaticHeaders="true" />
                    <KeyboardNavigationSettings FocusKey="G" />
                </ClientSettings>
            </telerik:RadGrid>
        </div>
        <br />
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <br />
            <br />

            <asp:Panel ID="pnlBillOfEntryNumber" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                        <td class="TD1_5"></td>
                        <td class="TD1_6"></td>
                        <td class="TD1_7"></td>
                        <td class="TD1_8"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblBillOfEntryNumber" runat="server" Text="Bill of entry no."></asp:Label>
                        </td>
                        <td colspan="7">
                            <telerik:RadTextBox SkinID="Logistic_Text_Remark" ID="txtBillOfEntryNumber" runat="server"
                                TabIndex="6">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>

            <div class="Control_Holder">
                <asp:Panel ID="pnlTCDDetails" runat="server" Visible="false">
                    <br />
                    <telerik:RadGrid ID="grdGoodsReceipt_TCD" TabIndex="-1" runat="server" SkinID="Logistic_Grid_Without_Height"
                        Height="200px" OnNeedDataSource="grdGoodsReceipt_TCD_NeedDataSource" OnItemDataBound="grdGoodsReceipt_TCD_ItemDataBound"
                        OnItemCreated="grdGoodsReceipt_TCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdGoodsReceipt_TCD_CustomAggregate"
                        OnItemCommand="grdGoodsReceipt_TCD_ItemCommand" OnPreRender="grdGoodsReceipt_TCD_PreRender">
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Fixed" Width="100%">
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdGoodsReceipt_TCD)" TabIndex="16">
                                            </asp:LinkButton>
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
                                <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID" HeaderText="TCDID"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode" Visible="false"
                                    DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" DataType="System.String"
                                    HeaderText="TCD" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                    HeaderStyle-Font-Italic="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                </telerik:GridBoundColumn>
                                <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Affecting Net Rate"
                                    DataType="System.Boolean" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center"
                                    Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                <telerik:GridNumericColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                    DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Bottom">
                                </telerik:GridNumericColumn>
                                <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                    Aggregate="Custom" FooterText="Total:" DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top" FooterStyle-HorizontalAlign="Right">
                                </telerik:GridNumericColumn>
                                <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                    HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                    HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridTemplateColumn DataField="FileNames" UniqueName="FileNames" HeaderText="File"
                                    DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        <table border="0" style="width: 100%; vertical-align: text-top;">
                                            <tr>
                                                <td style="text-align: left;">
                                                    <asp:Label ID="lblAttachedFile" runat="server" Text="Attached File"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblAttachNew" runat="server" Text="Attach New File"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <EditItemTemplate>
                                        <table border="1" style="width: 100%; vertical-align: text-top;">
                                            <tr>
                                                <td style="text-align: left;">
                                                    <asp:LinkButton ID="btnViewFile" runat="server" Text=' <%# Eval("FileName") %>' ForeColor="Blue"
                                                        OnClick="btnViewFile_Click"></asp:LinkButton>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:LinkButton ID="btnUploadFile" runat="server" Text="Attach" ForeColor="Blue"
                                                        OnClick="lnkbtnFile_Click"></asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" DataType="System.String"
                                    HeaderText="Remark" HeaderStyle-Width="150px" />
                                <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                    HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                    HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                    HeaderStyle-Width="100px" Visible="false" />
                                <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                    ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                    Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                <telerik:GridCheckBoxColumn DataField="SlabBased" HeaderText="SlabBased" DataType="System.Boolean"
                                    ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                    Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SlabBased" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                     HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="FilePath" UniqueName="FilePath" HeaderText="FilePath"
                                    DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="FileName"
                                    DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <table class="PanelTable_1" border="0">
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
                                <asp:Label ID="lblCTotalTCdAmount" runat="server" Text="Total Tax and Charges Amount :"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTotalTaxAndChragesAmount" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCDiscountAmount" runat="server" Text="Total Discount Amount :"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDiscountAmount" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCTCDAmount" runat="server" Text="Total TCD Amount :"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTCDAmount" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnCalculate" runat="server" Text="Calculate" CssClass="Operation_Button"
                            Width="60px" TabIndex="29" OnClick="btnCalculate_Click" ValidationGroup="SavingValidation"
                            CommandName="Save" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            TabIndex="29" OnClick="btnSave_Click" ValidationGroup="SavingValidation" CommandName="Save" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            TabIndex="32" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Confirm" CssClass="Operation_Button"
                            TabIndex="34" OnClick="btnSaveAndAuthorize_Click" Width="87px" ValidationGroup="SavingValidation"
                            CommandName="SaveAndAuthorize" OnClientClick="if ( ! Confirmation(btnSaveAndAuthorize)) return false;" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label>
                </a>
            </h3>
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
