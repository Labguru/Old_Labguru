<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MUploadScanDocument_New.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MUploadScanDocument_New" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%--<%@ Register Assembly="CuteWebUI.AjaxUploader" Namespace="CuteWebUI" TagPrefix="cc1" %>
--%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Scripts/KeyDownEvent.js"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_ImageDetailWindow(varRowIndex, varModuleSoftwareSubComponent, Image) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varRowIndex + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&Image=" + Image, "RadWindow1");
                oWnd.Center();
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMUploadScanDocument" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadCodeBlock ID="radcode1" runat="server">

            <script language="javascript" type="text/javascript">
                function HandleKeyPress(sender, eventArgs) {
                    if (eventArgs.get_domEvent().keyCode == 26) {
                        eventArgs.set_cancel(false);
                    }
                    else if (eventArgs.get_domEvent().keyCode == 27) {
                        eventArgs.set_cancel(false);
                    }
                    else {
                        eventArgs.set_cancel(true);
                    }
                }
            </script>

        </telerik:RadCodeBlock>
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
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentInfo" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentInfo" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rdtrvwFolder">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbFolderSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbFolderSelection">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtrvwFolder" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDocument">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDocumentClass" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbFolderSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbDocument" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomer" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdScanDocumentInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlDocumentInfo" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="upAttachment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdScanDocumentInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdScanDocumentInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="gridBtnExcel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdScanDocumentInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>




            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------------ajax ends here----------------------------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="UPLOAD SCAN DOCUMENT" SkinID="ScreenInformation"
                        class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%---------------------------------------------pnlHeader-------------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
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
                                <asp:Label ID="OU" runat="server" Text="Organization unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgOU" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrgUnit_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" TabIndex="-1" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" TabIndex="2" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="true"
                                    OnTextChanged="txtCustomerCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgCustomerCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDocumentClassCode" runat="server" Text="Document template" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDocument" TabIndex="3" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbDocument_SelectedIndexChanged" SkinID="Pages_Combo"
                                    EnableLoadOnDemand="false" HighlightTemplatedItems="true" DropDownWidth="700px">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                </td>
                                                <td style="width: 250px; text-align: left;">
                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                </td>
                                                <td style="width: 250px; text-align: left;">
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                </td>
                                                <td style="width: 250px; text-align: left;">
                                                    <asp:Label ID="lblPath" Visible="false" runat="server" Text='<%# Eval("Path")%>'></asp:Label>
                                                    <asp:Label ID="lblScanDocumentSettingID" Visible="false" runat="server" Text='<%# Eval("ScanDocumentSettingID")%>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDocumentClass" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfDocumentClassID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtImpressionNo" TabIndex="3" runat="server" SkinID="Pages_Text_Mid" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td style="padding-right: 3%;" align="right">&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnGetDetails" runat="server" Text="Get Detail"
                                CssClass="btn_TurGreen" ValidationGroup="SavingValidationDetail" OnClick="btnGetDetails_Click"
                                CommandName="GetDetail" TabIndex="7" />
                            </td>
                            <td align="right">
                                <%-- <asp:Label ID="lblFileLocation" runat="server" Text="File location" SkinID="RequiredField"></asp:Label>--%>
                            </td>
                            <td>
                                <%--<cc1:UploadAttachments ID="upAttachment" runat="server" MultipleFilesUpload="true"   
                                ValidateOption-AllowedFileExtensions=".jpg, .jpeg" InsertText="Browse Files1" 
                                ShowCheckBoxes="false" InsertButtonStyle-CssClass="Button" TableStyle-CssClass="Upload_Table" OnAttachmentActionClicked="upAttachment_AttachmentActionClicked"
                                TableStyle-Height="50px" TableStyle-Width="60%" TableStyle-GridLines="Both" TableStyle-BorderWidth="0"
                                OnUploadCompleted="upAttachment_UploadCompleted"
                                >
                              
                            </cc1:UploadAttachments>
                                --%>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%-----------------------------------------------------pnl search criteria-----------------------%>
        <%---------------------------------------pnlTabStrip--------------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSection3" runat="server" Text="Map Scan Documents" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlDocumentInfo" runat="server">
                    <table class="PanelTable" border="0">
                    </table>
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>

                                <%-----------------------------------------inside part to be common------------------------------------%>
                                <telerik:RadGrid ID="grdScanDocumentInformation" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Height_Export"
                                    Height="260px" AllowMultiRowEdit="true" OnItemDataBound="grdScanDocumentInformation_ItemDataBound" AutoGenerateColumns="false"
                                    OnNeedDataSource="grdScanDocumentInformation_NeedDataSource" OnPreRender="grdScanDocumentInformation_PreRender"
                                    OnPageIndexChanged="grdScanDocumentInformation_PageIndexChanged" AllowPaging="true"
                                    AllowCustomPaging="false" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
                                    OnItemCreated="grdScanDocumentInformation_ItemCreated"
                                    PageSize="10">

                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <%-- <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server" Visible="true"
                                                Text="Export to Excel" />--%>
                                            <asp:Button ID="gridBtnExcel" CommandName="exporttoexcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <%--   <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                                    ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" UniqueName="Select" />--%>
                                            <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="20px" DataType="System.Boolean"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" TabIndex="9" OnCheckedChanged="grdScanDocumentInformation_ToggleRowSelection"
                                                        Checked='<%# Eval("select")%>' AutoPostBack="True" />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" TabIndex="9" runat="server" OnCheckedChanged="grdScanDocumentInformation_ToggleSelectedState"
                                                        AutoPostBack="True" />
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <%-- <telerik:GridBoundColumn DataField="JobEntryID" UniqueName="JobEntryID" HeaderText="JobEntryID"
                                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />--%>
                                            <%--   <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="ImpressionID" UniqueName="ImpressionID" HeaderText="ImpressionID"
                                                Visible="false" DataType="System.Int32" HeaderStyle-Width="150px" />--%>
                                            <%--
                                            <telerik:GridBoundColumn DataField="DocTypeID" UniqueName="DocTypeID" HeaderText="DocTypeID"
                                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />--%>


                                            <telerik:GridBoundColumn DataField="ImpressionNo" ReadOnly="true" UniqueName="ImpressionNo"
                                                HeaderText="Impression No." DataType="System.String" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField="RefernceEntryNo" ReadOnly="true" UniqueName="ReferenceEntryNo"
                                                HeaderText="Reference Entry No." DataType="System.String" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField="Attribute" ReadOnly="true" UniqueName="Attribute"
                                                HeaderText="Attribute" DataType="System.String" HeaderStyle-Width="80px" />
                                            <telerik:GridCheckBoxColumn DataField="ImageAvailable" HeaderText="Old Image" DataType="System.Boolean"
                                                ItemStyle-Width="50px" HeaderStyle-Width="50px" ReadOnly="true" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" UniqueName="ImageAvailable" />
                                            <telerik:GridCheckBoxColumn DataField="ImageAvailableNew" HeaderText="New Image" Visible="false"
                                                DataType="System.Boolean" ItemStyle-Width="50px" HeaderStyle-Width="50px" ReadOnly="true"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UniqueName="ImageAvailableNew" />
                                            <%--  <telerik:GridTemplateColumn UniqueName="View" HeaderText="View" HeaderStyle-Width="100px"
                                                ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:Button ID="btnViewOld" runat="server" Text="Old" CssClass="btn_TurGreen" />
                                                    <asp:Button ID="btnViewNew" runat="server" Text="New" CssClass="btn_TurGreen" />
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>--%>
                                            <%-- <telerik:GridNumericColumn NumericType="Number" DataField="Attribute" ReadOnly="true" UniqueName="DocType"
                                                    HeaderText="Attribute" DataType="System.Byte" HeaderStyle-Width="150px" />        --%>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                <%----------------------------tab strip end here-------------------------------------%>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%----------------------------------------------navigation---------------------------------------------%>
        <asp:Panel ID="Panel1" runat="server"  >
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label2" runat="server" Text="Add Attachements" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                        </tr>                    
                        <tr>
                            <td valign="top" align="center" style="border: 1px solid blue;">
                                <asp:FileUpload ID="fluploadRx" Multiple="Multiple" runat="server" accept=".jpg,.JPG" />
                                <asp:RegularExpressionValidator ID="RegExValFileUploadFileType" runat="server" ValidationGroup="kk"
                                    ControlToValidate="fluploadRx"
                                    ErrorMessage="Only .jpg type of File is allowed" Font-Bold="True" ForeColor="Red"
                                    Font-Size="Medium"
                                    ValidationExpression="(.*?)\.(jpg|JPG)$"></asp:RegularExpressionValidator>
                            </td>
                            <td valign="top">
                                <asp:Button ID="btnUploadFiles" CssClass="btn_LightBlue" Text="Upload Files" runat="server" OnClick="btnUploadFiles_Click" ValidationGroup="kk" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            OnClick="btnSave_Click" ValidationGroup="SavingValidation" CommandName="Save" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Cancel" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%---------------------------------------------pnlMessage------------------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="color: Red;">
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                            <asp:ValidationSummary ID="vSummary1" runat="server" ValidationGroup="SavingValidationDetail"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%-------------------------------------------------------tootip --------------------------------------%>
        <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text="Upload Scan Document"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%-- --------------------------------------------tool tip ends-----------------------------------------------------------------------------------%>

        
<telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                     This page will not be available from 1st Jan. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 9702844758  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDocumentClass" runat="server" ControlToValidate="cmbDocument"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvFolderSelection" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvFromDate" runat="server" ControlToValidate="dtpFromDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvToDate" runat="server" ControlToValidate="dtpToDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
