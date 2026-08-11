<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TUploadDesign.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_PP_TUploadDesign" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%-- <meta http-equiv="refresh" content="300" />--%>
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript" lang="javascript">
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_JV_DetailWindow(JVNo, TransactionNumber) {

                var oWnd = radopen("../Finance/pg_fi_acc_TVoucher.aspx?TransactionNumber=" + JVNo + "&DocumentProcessID=" + TransactionNumber, "RadWindow1");
                oWnd.Center();
            }


            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function functionUpdateStatus(current, Status) {
                debugger;
                if (Status == '1' || Status == '2') {

                    var LoginUserID = <%= Session["UserID"] %>;
                    $.ajax({
                        type: "POST",
                        url: "pg_PP_TDesignMillingBothDocumentProcess.aspx/UpdateStatus",
                        data: '{TransactionNumber: "' + current + '",LoginUserID:' + LoginUserID + ' }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            document.getElementById("<%=lnkApproveDesign.ClientID %>").click();
                        },
                        failure: function (response) {
                        }
                    });
                }
            }

            function Open_CaseEntry_Dashboard_UploadDocuments(varTransactionNumber, varStatusID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_CaseEntry_Dashboard_UploadDocuments.aspx?TransactionNumber=" + varTransactionNumber + "&StatusID=" + varStatusID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }
        </script>
        <style>
            .button-success, .button-error, .button-warning, .button-secondary {
                color: white;
                font-size: smaller;
            }

            .button-success {
                background: rgb(102, 163, 255); /* this is a green */
                font-size: smaller;
            }

            .button-Confirm {
                background: rgb(102, 163, 255); /* this is a green */
                font-size: 12px;
            }

            .circle {
                width: 30px;
                height: 30px;
                border-radius: 50%;
                font-size: 12px;
                line-height: 26px;
                text-align: center;
                font-weight: bold;
            }

                .circle a {
                    color: green;
                }

            .vl {
                border-left: 6px solid #00628b;
            }

            th {
                padding: 5px;
                border: 1px solid black;
                border-collapse: collapse;
                background-color: #00628b;
                color: white;
                height: 10px;
            }
        </style>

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

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPerRxformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectRemark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnSkipEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectRemark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSubmit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkPendingApproval">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkApproveDesign">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkRejectDesign">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkCompletedFile">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCaseEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCaseEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCaseEntryDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCaseEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCaseEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCaseEntryDate" UpdatePanelRenderMode="Inline" />                        
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--<telerik:AjaxSetting AjaxControlID="btnUploadFiles">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfImpressinReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbUploadStatus" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="UPLOAD DESIGNS" SkinID="ScreenInformation"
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
                        <%--<tr>
                            <td class="TD1_8"></td>
                            <td class="TD1_8"></td>
                        </tr>--%>
                        <tr>
                            <td>
                                <table border="0" style="height: 92px;">
                                    <tr>
                                        <th colspan="2" style="font-weight: bold;" align="center">SUMMARY</th>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Day1" runat="server" style="font-weight: bold;"><b>PENDING APPROVAL (</b>
                                                <asp:LinkButton ID="lnkPendingApproval" OnClick="lnkPendingApproval_Click" Font-Size="Small" runat="server" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Span1" runat="server" style="font-weight: bold;"><b>APPROVE DESIGN (</b>
                                                <asp:LinkButton ID="lnkApproveDesign" OnClick="lnkApproveDesign_Click" runat="server" Font-Size="Small" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Span2" runat="server" style="font-weight: bold;"><b>REJECT DESIGN (</b>
                                                <asp:LinkButton ID="lnkRejectDesign" OnClick="lnkRejectDesign_Click" Font-Size="Small" runat="server" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Span3" runat="server" style="font-weight: bold;"><b>COMPLETED FILE (</b>
                                                <asp:LinkButton ID="lnkCompletedFile" OnClick="lnkCompletedFile_Click" Font-Size="Small" runat="server" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td class="vl" style="width: 1%;"></td>
                            <td>
                                <table border="0" style="width: 100%; height: 92px;">
                                    <tr>
                                        <th colspan="4" style="font-weight: bold;" align="center">FILTER</th>
                                    </tr>
                                    <tr>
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
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbStatus" runat="server" TabIndex="8" Width="150px"
                                                DropDownWidth="150px">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td colspan="2" align="right" style="padding-right: 7%;">
                                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                                ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="8" />
                                        </td>
                                        <td style="display: none">
                                            <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                                    OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="9" />
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Case Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <%--<tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>--%>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdPerRxformation" runat="server" SkinID="Pages_Grid_Without_Width_Height"
                                    OnPreRender="grdPerRxformation_PreRender" AllowMultiRowEdit="true" Height="430px"
                                    OnNeedDataSource="grdPerRxformation_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnItemDataBound="grdPerRxformation_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="CustomerName" UniqueName="CustomerName" HeaderText="Customer Name"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="UploadDateTime" UniqueName="UploadDateTime" HeaderText="Upload Date"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="115px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="125px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="UploadedBy" UniqueName="UploadedBy" HeaderText="Uploaded by"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="125px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="URL" UniqueName="URL" HeaderText="Uploaded File"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="125px" DataType="System.String" ReadOnly="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                            <td class="vl" style="width: 1%;"></td>
                            <td style="vertical-align: top;">
                                <table style="width: 100%; height: 100%;">
                                    <tr>
                                        <td class="TD1_1"></td>
                                        <td class="TD1_2"></td>
                                        <td class="TD1_3"></td>
                                        <td class="TD1_4"></td>
                                    </tr>
                                    <tr>
                                        <th colspan="4" style="font-weight: bold;" align="center">FILE UPLOAD</th>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtImpressionNo" runat="server" AutoCompleteType="Disabled"
                                                AutoPostBack="true" OnTextChanged="txtImpressionNo_TextChanged" TabIndex="8">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnImpressionNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnImpressionNo_Click" Visible="false" />
                                            <asp:HiddenField ID="hdfImpressionNo" runat="server" />
                                            <asp:HiddenField ID="hdfImpressinReferenceID" runat="server" />
                                            <asp:HiddenField ID="hdfCaseEntryID" runat="server" />
                                            <asp:HiddenField ID="hdfCaseEntryNo" runat="server" />
                                            <asp:HiddenField ID="hdfCaseEntryDate" runat="server" />
                                        </td>
                                        <td style="display: none">
                                            <asp:Label ID="lblUploadStatus" runat="server" Text="Upload Status" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td style="display: none">
                                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbUploadStatus" runat="server" TabIndex="8" Width="150px"
                                                DropDownWidth="150px">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr style="border: 1px solid blue;">
                                        <td colspan="2">
                                            <asp:FileUpload ID="fluploadRx" runat="server" accept=".jpg,.JPG" />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnUploadFiles" CssClass="btn_LightBlue" Text="Attach and Save" runat="server" OnClick="btnUploadFiles_Click" ValidationGroup="kk" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>

            <telerik:RadToolTip ID="tltpRejectRemark" Position="Center" Animation="Slide" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="250px" Height="200px"
                BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto" TargetControlID="img1">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="Label92" Height="16px" runat="server" Text="Reject" SkinID="RequiredAndUniqueField"></asp:Label>
                            <asp:Label ID="lblRemarks" Height="16px" runat="server" Text="" Visible="false"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center"></td>
                    </tr>
                    <tr>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Remark" ID="txtRemarks" runat="server"
                                TabIndex="3" Height="80px">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnSubmit" runat="server" Text="Reject" OnClick="btnSubmit_Click" CssClass="btn_TurGreen" />
                        </td>
                    </tr>
                </table>
            </telerik:RadToolTip>

        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <%--<asp:SqlDataSource ID="dsInHouseMiling" runat="server" OnInit="dsInHouseMiling_Init"></asp:SqlDataSource>--%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
    <%--<audio id="myAudio" >
        <source type="audio/wav">
    </audio>--%>
</body>
</html>
