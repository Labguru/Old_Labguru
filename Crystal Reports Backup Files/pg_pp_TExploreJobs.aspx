<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TExploreJobs.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TExploreJobs" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
            function Open_JobEntry_RXImageWindow(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + " &ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent, "RadWindow1");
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
    <form id="frmTJobInquiry" runat="server" defaultbutton="btnrdwinclose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBranchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBranchCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPatient">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtndoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCaseDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCaseDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkSelectAll" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlJobInquiry" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="Case Search for "
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center" valign="middle">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlJobInquiry" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression Code" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtImpressionNo" runat="server" AutoPostBack="True" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="1" OnTextChanged="txtImpressionNo_TextChanged">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfImpressionNo" runat="server" />
                            <asp:HiddenField ID="hdfImpressinReferenceID" runat="server" />
                            <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnImpressionNo_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblJobEntryRefJobNo" runat="server" Text="Alternate Job No." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobEntryRefJobNo" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="2">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBranchCode" runat="server" Text="Office code" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBranchCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" OnTextChanged="txtBranchCode_TextChanged" TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                            <asp:ImageButton ID="imgbtnBranchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnBranchCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBranch" runat="server" SkinID="Pages_Text_ReadOnly" AutoCompleteType="Disabled"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" OnTextChanged="txtDoctor_TextChanged" TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDoctor" runat="server" />
                            <asp:ImageButton ID="imgbtndoctor" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtndoctor_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblPatient" runat="server" Text="Patient" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPatient" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" OnTextChanged="txtPatient_TextChanged" TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPatient" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnPatient_Click" />
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Button_Large" Width="70px"
                                CommandName="Search" OnClick="btnSearch_Click" TabIndex="6" />
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Button_Large" Width="70px"
                                CommandName="Clear" OnClick="btnClear_Click" TabIndex="7" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblCommentsDetail" runat="server" Text="Case Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a>
        </h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlCaseDetail" runat="server">
                <telerik:RadGrid ID="grdCaseDetail" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                    AllowMultiRowEdit="true" Height="390px" OnItemDataBound="grdCaseDetail_ItemDataBound"
                    OnNeedDataSource="grdCaseDetail_NeedDataSource" OnPageIndexChanged="grdCaseDetail_PageIndexChanged"
                    PageSize="15" AllowPaging="true" AllowCustomPaging="true" OnPreRender="grdCaseDetail_PreRender"
                    ClientSettings-Scrolling-SaveScrollPosition="true">
                    <MasterTableView CommandItemDisplay="None">
                        <Columns>
                            <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                <EditItemTemplate>
                                    <asp:CheckBox ID="chkSelectAll" Checked='<%#((bool)Eval("IsAccepted"))%>' Enabled='<%#((bool)Eval("IsAccepted"))?Convert.ToBoolean("false"):Convert.ToBoolean("true")%>'
                                        runat="server" OnCheckedChanged="grdCaseDetail_ToggleRowSelection" />
                                </EditItemTemplate>
                                 <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectAll1" Visible="false" Checked='<%#((bool)Eval("IsAccepted"))%>' Enabled='<%#((bool)Eval("IsAccepted"))?Convert.ToBoolean("false"):Convert.ToBoolean("true")%>'
                                        runat="server"   />
                                </ItemTemplate>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="21" OnCheckedChanged="grdCaseDetail_ToggleSelectedState"
                                        AutoPostBack="True" />
                                </HeaderTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="JobEntryID" UniqueName="JobEntryID" HeaderText="JobEntryID"
                                HeaderStyle-Width="100px" DataType="System.String" Visible="false" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                                HeaderStyle-Width="100px" DataType="System.String" Visible="false" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ImpressionNo" UniqueName="ImpressionNo" HeaderText="Impression (Rx)"
                                HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px" DataType="System.String"
                                ReadOnly="true" HeaderStyle-Font-Bold="true" />
                            <telerik:GridTemplateColumn UniqueName="view RX" HeaderStyle-Width="60px" HeaderText="View RX"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnviewDetail" runat="server" Text="..." OnClick="lnkbtnviewDetail_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn UniqueName="view Invoice" HeaderStyle-Width="60px" HeaderText="View Invoice"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnInvoiceDetail" runat="server" Text="..." OnClick="lnkbtnInvoiceDetail_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="ReferenceEntryNo" UniqueName="ReferenceEntryNo"
                                HeaderText="Alt Job No." HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top"
                                HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="BranchCode" UniqueName="BranchCode" HeaderText="Office"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor Name"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient Name"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="JobType" UniqueName="JobType" HeaderText="Job Type"
                                HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" Visible="false" />
                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Job Status"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="120px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ImpressionDate" UniqueName="ImpressionDate" HeaderText="Case Receipt Date"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                DataType="System.String" ReadOnly="true"  DataFormatString="{0:dd-MM-yyyy}"  />
                            <telerik:GridBoundColumn DataField="exptDeliveryDate" UniqueName="exptDeliveryDate"
                                HeaderText="Estimated Delivery Date" HeaderStyle-Width="130px" DataType="System.String"
                                 DataFormatString="{0:dd-MM-yyyy}"  ReadOnly="true" Visible="false" />
                            <telerik:GridBoundColumn DataField="DeliveryMode" ReadOnly="true" UniqueName="DeliveryMode"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderText="Dispatch Mode"
                                HeaderStyle-Width="100px" Visible="true" DataType="System.String" />
                            <telerik:GridBoundColumn DataField="DeliveryDescription" ReadOnly="true" UniqueName="DeliveryDescription"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderText="Courier/Delivery Person"
                                HeaderStyle-Width="110px" DataType="System.String" />
                            <telerik:GridTemplateColumn HeaderText="Tracking No." DataField="CustomerServiceInvoiceTrackingno"
                                UniqueName="CustomerServiceInvoiceTrackingno" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                ItemStyle-VerticalAlign="Middle" HeaderStyle-VerticalAlign="Top" DataType="System.String"
                                HeaderStyle-Font-Bold="true">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlnkDeliverytrackingURL" Text='<%# Eval("CustomerServiceInvoiceTrackingno")%>'
                                        NavigateUrl='<%# Eval("CustomerServiceInvoiceTrackingURL")%>' runat="server"
                                        Target="_blank" SkinID="none"></asp:HyperLink>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                DataType="System.String" ReadOnly="true" />
                            <%-- <telerik:GridBoundColumn DataField="BranchCode" UniqueName="BranchCode" HeaderText="Branch Code"
                                HeaderStyle-Width="500px" DataType="System.String" ReadOnly="true" Visible="false" />
                           --%>
                            <telerik:GridBoundColumn DataField="BranchID" UniqueName="BranchID" HeaderText="BranchID"
                                HeaderStyle-Width="500px" DataType="System.String" ReadOnly="true" Visible="false" />
                            <telerik:GridBoundColumn DataField="CustomerServiceInvoiceID" UniqueName="CustomerServiceInvoiceID"
                                HeaderText="CustomerServiceInvoiceID" HeaderStyle-Width="100px" DataType="System.String"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="CustomerServiceInvoiceRefereceID" UniqueName="CustomerServiceInvoiceRefereceID"
                                HeaderText="CustomerServiceInvoiceRefereceID" HeaderStyle-Width="100px" DataType="System.String"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="CompanyNatureID" UniqueName="CompanyNatureID"
                                HeaderText="CompanyNatureID" HeaderStyle-Width="100px" DataType="System.String"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="JobDeliveryID" UniqueName="JobDeliveryID" HeaderText="JobDeliveryID"
                                HeaderStyle-Width="100px" DataType="System.String" Visible="false" />
                            <telerik:GridBoundColumn DataField="JobDeliveryReferenceID" UniqueName="JobDeliveryReferenceID"
                                HeaderText="JobDeliveryReferenceID" HeaderStyle-Width="100px" DataType="System.String"
                                Visible="false" />
                        </Columns>
                    </MasterTableView>
                    <ClientSettings Scrolling-EnableVirtualScrollPaging="true">
                        <%--  <ClientEvents OnRowDblClick="ViewCaseDetail_RowClick" OnKeyPress="ViewCaseDetail_KeyDown"
                            OnActiveRowChanged="GetSelectedItemIndex"></ClientEvents>--%>
                    </ClientSettings>
                </telerik:RadGrid>
            </asp:Panel>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <%--<asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" Text="<" CssClass="Operation_Button"
                        TabIndex="-1" CommandName="Previous" OnClick="lnkbtnPrevious_Click"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" AutoPostBack="true" OnTextChanged="txtRecord_Top_TextChanged"
                        TabIndex="-1">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label3" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                        Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext_Top" runat="server" Text=">" CssClass="Operation_Button"
                        CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="-1"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo_Top" runat="server" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="-1"></asp:LinkButton>
                </asp:Panel>--%>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="-1" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </div>
    <br />
    <%--<table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                </asp:Panel>
            </td>
        </tr>
    </table>--%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage" Visible="false"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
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
    </form>
</body>
</html>
