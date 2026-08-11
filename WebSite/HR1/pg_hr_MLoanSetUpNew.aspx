<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MLoanSetUpNew.aspx.cs" Inherits="DentaSoft.HR.pg_hr_MLoanSetUpNew" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%--<meta http-equiv="refresh" content="300" />--%>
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnExport") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPageNameForUploadFiles, varPageID) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_Documents.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&PageNameForUploadFiles=" + varPageNameForUploadFiles + "&PageID=" + varPageID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }
            function Open_LoanSetUp_Guarantor(varEmployeeID, varLoanID, varEmployeecode, varEmployee) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MLoanSetUp_Guarantor.aspx?EmployeeID=" + varEmployeeID + "&LoanID=" + varLoanID + "&EmployeeCode=" + varEmployeecode + "&Employee=" + varEmployee, "rdWinLinkPage1");
                ClientShow(oWnd);
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMLoanSetupNew" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAdance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAuthorizeByCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthorizeByID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthorizeByCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthorizeBy" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfAuthorizeByID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthorizeByCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAuthorizeBy" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLoanSetupNew">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltDeductionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>            

                <telerik:AjaxSetting AjaxControlID="btnProcess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltDeductionDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltDeductionDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDeductionDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDeductionDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnViewErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpImportErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUploadErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTransactionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdLoanSetupNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE LOAN" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlEmployeeAdance" runat="server">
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
                                <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtEmployeeCode_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="HR_DTP" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="HR_DTP" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAuthorizeBy" runat="server" Text="Authorize By"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAuthorizeByCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtAuthorizeByCode_TextChanged" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnAuthorizeBy" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnAuthorizeBy_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfAuthorizeByID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtAuthorizeBy" runat="server" SkinID="HR_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblMaxAmount" runat="server" Text="Amount  Min"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtMinAmount" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" TabIndex="5" MaxLength="8">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblMinAmount" runat="server" Text="and Max"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtMaxAmount" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" TabIndex="6" MaxLength="8">
                                </telerik:RadNumericTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTransactionNo" runat="server" Text="Transaction No"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTransactionNo" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtTransactionNo_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnTransactionNo" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnTransactionNo_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfLoanID" runat="server" />
                                <%-- <telerik:RadDatePicker ID="dtpIssueDate" runat="server" SkinID="HR_DTP" TabIndex="2" Visible="false">
                                </telerik:RadDatePicker>--%>
                            </td>

                            <td align="right" colspan="6">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_Blue"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="7" />
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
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
                    <asp:Label ID="Label1" runat="server" Text="EMPLOYEE LOAN INFORMATION" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <br />
                <asp:Panel ID="pnlUploadFile" runat="server" Style="display: table-row;">
                    <table>
                        <tr>
                            <td>
                                <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                    Text="Download File Format" NavigateUrl="~/Import File/EmployeeLoanDetails.xls">
                                </asp:HyperLink>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:FileUpload ID="fuBtnUpload" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_Blue" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                    Font-Bold="true">

                                </asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <br />
                <asp:Panel ID="pnlEmployeeLoan" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdLoanSetupNew" runat="server" OnNeedDataSource="grdLoanSetupNew_NeedDataSource"
                                    OnPreRender="grdLoanSetupNew_PreRender" SkinID="Hr_Grid_Without_Height"
                                    OnItemCommand="grdLoanSetupNew_ItemCommand" OnItemDataBound="grdLoanSetupNew_ItemDataBound"
                                    OnItemCreated="grdLoanSetupNew_ItemCreated" Height="400px" GridLines="Both" BorderStyle="Solid">
                                    <ExportSettings>
                                        <Excel FileExtension="xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdLoanSetupNew)" TabIndex="8">
                                            </asp:LinkButton>
                                        </CommandItemTemplate>
                                        <Columns>

                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="45px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>

                                            <telerik:GridNumericColumn DataField="StatusID" Visible="false" DataType="System.Int32"
                                                UniqueName="StatusID">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Loan No." DataField="TransactionNo"
                                                UniqueName="TransactionNo" DataType="System.String" ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="TransactionNo" runat="server" ForeColor="Blue" Text='<%# Eval("TransactionNo")%>'
                                                        OnClick="AccountEffect_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                                 <ItemTemplate>
                                                    <asp:Label ID="TransactionNo" runat="server" ForeColor="Blue" Text='<%# Eval("TransactionNo")%>'
                                                        ></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                             

                                            <telerik:GridNumericColumn DataField="LoanID" Visible="false" DataType="System.Int32"
                                                UniqueName="LoanID">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="ReferenceID" Visible="false" DataType="System.Int32"
                                                UniqueName="ReferenceID">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridDateTimeColumn DataField="LoanDate" UniqueName="LoanDate#"
                                                HeaderText="Transaction Date " HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridDateTimeColumn DataField="RequestDate" UniqueName="RequestDate#"
                                                HeaderText="Request Date" HeaderStyle-Width="100px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridDateTimeColumn DataField="IssueDate" UniqueName="IssueDate#"
                                                HeaderText="Issue Date" HeaderStyle-Width="100px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridNumericColumn DataField="EmployeeID" Visible="false" DataType="System.Int32"
                                                UniqueName="EmployeeID">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode#" HeaderText="Code"
                                                HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="Employee" HeaderText="Employee" HeaderStyle-Width="150px"
                                                DataType="System.String" UniqueName="Employee" HeaderStyle-Font-Italic="true" />

                                            <telerik:GridNumericColumn DataField="LoanAmount" HeaderText="Amount" DataType="System.Decimal"
                                                HeaderStyle-Width="70px" UniqueName="LoanAmount#" MaxLength="8" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridNumericColumn DataField="InterestInPercent" HeaderText="Interest %" DataType="System.Decimal"
                                                HeaderStyle-Width="60px" UniqueName="InterestInPercent#" MaxLength="8" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridNumericColumn DataField="DeductingAmt" HeaderText="Deducting Amount" DataType="System.Decimal" DefaultInsertValue="0"
                                                HeaderStyle-Width="70px" UniqueName="DeductingAmt" MaxLength="8" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridDropDownColumn DataField="PaymentRoute" UniqueName="PaymentRoute"
                                                HeaderText="Payment Route" HeaderStyle-Width="60px" DataType="System.Byte" ListTextField="Description"
                                                ListValueField="PaymentReceiptRouteID" DataSourceID="dsPaymentRouteID" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridNumericColumn DataField="BankID" Visible="false" DataType="System.Int32"
                                                UniqueName="BankID">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="CashID" Visible="false" DataType="System.Int32"
                                                UniqueName="CashID">
                                            </telerik:GridNumericColumn>
                                            <telerik:GridBoundColumn DataField="BankCashCode" UniqueName="BankCashCode" HeaderText="Bank/CashCode"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="BankCash" HeaderText="Bank/Cash" HeaderStyle-Width="100px"
                                                DataType="System.String" UniqueName="BankCash" HeaderStyle-Font-Italic="true" />


                                            <telerik:GridDropDownColumn DataField="PaymentTypeID" UniqueName="PaymentTypeID"
                                                HeaderText="Payment Type" HeaderStyle-Width="100px" DataType="System.String"
                                                ListTextField="Description" ListValueField="paymentreceiptmodeid" DataSourceID="dsPaymentTypeID"
                                                ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridBoundColumn DataField="InstrumentNumber" UniqueName="InstrumentNumber"
                                                HeaderText="Instrument Number" HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <telerik:GridDateTimeColumn DataField="InstrumentDate" UniqueName="InstrumentDate"
                                                HeaderText="Instruement Date" HeaderStyle-Width="110px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" />

                                            <telerik:GridNumericColumn DataField="SalaryHeadId" Visible="false" DataType="System.Int32"
                                                UniqueName="SalaryHeadId">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridBoundColumn DataField="SalaryHeadCode" UniqueName="SalaryHeadCode#" HeaderText="Salary Head"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridNumericColumn DataField="AuthorizeByID" UniqueName="AuthorizeByID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="AuthorizeByCode" UniqueName="AuthorizeByCode#" HeaderText="Authorize By Code"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />


                                            <telerik:GridBoundColumn DataField="AuthorizeBy" HeaderText="Authorize By" DataType="System.String"
                                                HeaderStyle-Width="100px" UniqueName="AuthorizeBy" HeaderStyle-Font-Italic="true" />

                                            <telerik:GridDateTimeColumn DataField="BankDate" UniqueName="BankDate"
                                                HeaderText="Bank Date" HeaderStyle-Width="100px" DataType="System.DateTime" ReadOnly="true"
                                                DataFormatString="{0:dd-MM-yyyy}" />

                                            <telerik:GridNumericColumn DataField="BalanceAmt" HeaderText="Balance Amount" DataType="System.Decimal"
                                                HeaderStyle-Width="70px" UniqueName="BalanceAmt#" MaxLength="8" ReadOnly="true" DataFormatString="{0:#####0.00}">
                                            </telerik:GridNumericColumn>

                                            <telerik:GridTemplateColumn UniqueName="DeductionDetails" HeaderText="Deduction Details"
                                                HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnDeductionDetails" runat="server" Text='...'
                                                        ForeColor="Blue" ToolTip="Click to view Deduction details" OnClick="lnkbtnDeductionDetails_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Guarantor Detail" HeaderStyle-Width="85px" UniqueName="LoanGuarantorDetail"
                                                FooterStyle-HorizontalAlign="Center" FooterText=" " ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lbl_LoanGuarantorDetail" runat="server" Text='...'
                                                        ForeColor="Blue" ToolTip="Click to view Loan Guarantor Detail" OnClick="lbl_LoanGuarantorDetail_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridTemplateColumn HeaderText="Document" HeaderStyle-Width="60px" UniqueName="Document"
                                                FooterStyle-HorizontalAlign="Center" FooterText=" " ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lbl_ViewDocument" runat="server" 
                                                        ForeColor="Blue" ToolTip="Click to view Documents" OnClick="lbl_ViewDocument_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="Reason" HeaderText="Reason" DataType="System.String"
                                                HeaderStyle-Width="200px" UniqueName="Reason#" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                Visible="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                                HeaderStyle-Width="130px" />
                                            <telerik:GridBoundColumn DataField="IsLoanProcessed" UniqueName="IsLoanProcessed" HeaderText="Is Processed"
                                                ReadOnly="true" DataType="System.Boolean" HeaderStyle-Width="80px" Visible="true" DefaultInsertValue="False" />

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

        <telerik:RadToolTip ID="tltDeductionDetails" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="410px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="lblDetails" runat="server" Text="Deduction Details  : " Style="font-weight: bold; color: blue;"></asp:Label>
            <telerik:RadGrid ID="grdDeductionDetails" runat="server" AutoGenerateColumns="false" ShowFooter="true" SkinID="HR_Grid_Without_Height_NoAddRow"
                TabIndex="-1" AllowMultiRowEdit="true">
                <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="EmployeeLoanDeductionDetails">
                    <Excel FileExtension="xls" />
                    <Pdf PageTitle="Report" Title="Report" />
                </ExportSettings>
                <MasterTableView CommandItemDisplay="Top">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                            runat="server" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Year" UniqueName="Year" HeaderText="Year"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="InterestInPercent" UniqueName="InterestInPercent" HeaderText="Interest %" DataFormatString="{0:#####0.00}"
                            ReadOnly="true" DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="InterestAmount" UniqueName="InterestAmount" HeaderText="Interest Amount" DataFormatString="{0:#####0.00}" FooterText="Total:" Aggregate="Sum"
                            ReadOnly="true" DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" DataFormatString="{0:#####0.00}" FooterText="Total:" Aggregate="Sum"
                            ReadOnly="true" DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="CreationDatetime" UniqueName="CreationDatetime" HeaderText="Creation Datetime"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="File upload error details"></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="400px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label6" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #5c155c; text-decoration: underline; padding-left: 34em"></asp:Label>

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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="HR_Grid_Without_Height_AutoResizeFalse"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber" HeaderText="Transaction No." ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Account Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Account" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>

                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label12" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label13" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdTotalCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                </tr>
                <tr style="display: none;">

                    <td colspan="8">
                        <hr />
                        <asp:Label ID="Label14" runat="server" Text="Cost Center Effect:" Style="font-weight: bold; color: #5c155c; text-decoration: underline; padding-left: 34em"></asp:Label>
                        <br />
                        <br />
                        <telerik:RadGrid ID="grdCostCenterEffect" runat="server" AutoGenerateColumns="false" SkinID="HR_Grid_Without_Height_AutoResizeFalse"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Cost Center" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount" HeaderText="Account" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr style="display: none;">

                    <td colspan="2">
                        <asp:Label ID="Label15" runat="server" Text="Total Cost Center Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdCostCenterDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label17" runat="server" Text="Total Cost Center Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdCostCenterCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>

                </tr>
                <tr>
                    <td colspan="8">
                        <hr />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server" Visible="false">
                    </asp:Panel>
                </td>
                <td valign="middle" align="right">
                    <asp:Panel ID="Panel1" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            OnClick="btnSave_Click" CommandName="Save" ValidationGroup="SavingValidation"
                            TabIndex="9" />
                        <asp:Button ID="btnProcess" runat="server" Text="Save&Process" CssClass="Operation_Button" Width="80px"
                            OnClick="btnProcess_Click" CommandName="Save" ValidationGroup="SavingValidation"
                            TabIndex="9" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Cancel" TabIndex="10" />
                         <asp:HiddenField ID="dtpOperationalDate"  runat="server" /> 
                        <%-- <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="45px" OnClick="btnRefresh_Click" CommandName="Refresh" TabIndex="20" />--%>
                        <%--<asp:Button ID="btnExport" runat="server" Text="Print" CommandName="Print" CssClass="Operation_Button"
                        OnClick="btnExport_Click" Width="55px"></asp:Button>--%>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text=" " SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <%--<asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>--%>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="btnGetDetails"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:SqlDataSource ID="dsPaymentRouteID" runat="server" OnInit="dsPaymentRouteID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsPaymentTypeID" runat="server" OnInit="dsPaymentTypeID_Init"></asp:SqlDataSource>
        <asp:Panel ID="pnlRQFV" runat="server">
            <%--<asp:RequiredFieldValidator ID="rqfvEmployee" runat="server" ControlToValidate="txtEmployeeCode" Display="None"
                ErrorMessage="Please Provide Employee Code" Text="*" SetFocusOnError="True" ValidationGroup="btnGetDetails"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
