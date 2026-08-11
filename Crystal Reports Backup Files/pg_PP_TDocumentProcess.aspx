<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TDocumentProcess.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_PP_TDocumentProcess" Theme="DentaSoftSkin"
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
                        url: "pg_PP_TDocumentProcess.aspx/UpdateStatus",
                        data: '{TransactionNumber: "' + current + '",LoginUserID:' + LoginUserID + ' }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            document.getElementById("<%=lnkJVPending.ClientID %>").click();
                        },
                        failure: function (response) {
                        }
                    });
                    }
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
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPerRxformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectRemark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnSkipEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectRemark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSubmit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkDocumentReceived">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkJVPending">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkDocumentRejected">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkJVPostingDone">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DOCUMENT PROCESS" SkinID="ScreenInformation"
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
                                            <span id="Day1" runat="server" style="font-weight: bold;"><b>DOC. RECEIVED (</b>
                                                <asp:LinkButton ID="lnkDocumentReceived" OnClick="lnkDocumentReceived_Click" Font-Size="Small" runat="server" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Span1" runat="server" style="font-weight: bold;"><b>JV PENDING (</b>
                                                <asp:LinkButton ID="lnkJVPending" OnClick="lnkJVPending_Click" runat="server" Font-Size="Small" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Span2" runat="server" style="font-weight: bold;"><b>DOC. REJECTED (</b>
                                                <asp:LinkButton ID="lnkDocumentRejected" OnClick="lnkDocumentRejected_Click" Font-Size="Small" runat="server" Style="color: blue;">0</asp:LinkButton>
                                                <b>)</b>
                                            </span>
                                        </td>
                                        <td valign="top" style="width: 10%;">
                                            <span id="Span3" runat="server" style="font-weight: bold;"><b>JV POSTING DONE (</b>
                                                <asp:LinkButton ID="lnkJVPostingDone" OnClick="lnkJVPostingDone_Click" Font-Size="Small" runat="server" Style="color: blue;">0</asp:LinkButton>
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
                                        <th colspan="4" style="font-weight: bold;" align="center">PROCESS FILTER</th>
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


                                        <td colspan="8" align="right" style="padding-right: 7%;">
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
                    <asp:Label ID="Label1" runat="server" Text="Document Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdPerRxformation" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdPerRxformation_PreRender" AllowMultiRowEdit="true" Height="430px"
                                    OnNeedDataSource="grdPerRxformation_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnItemDataBound="grdPerRxformation_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Reject" HeaderStyle-Width="98px" HeaderText="Reject"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnSkipEntry" runat="server" OnClick="lnkbtnSkipEntry_Click" Text=""
                                                        Visible='<%# Eval("ImageShow").ToString()== "True" ? true : false %>' Enabled='<%# Eval("StatusID").ToString()== "2" ? true : false %>'>
                                                        <img src='<%# Eval("Image").ToString()== "" ? "" : Eval("Image").ToString() %>' alt="Verify" too="Click to Reject" runat="server"
                                                            id="dd" visible='<%# Eval("ImageShow").ToString()== "True" ? true : false %>' />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode" HeaderText="Emp. Code"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="135px" DataType="System.String" Visible="false" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridNumericColumn DataField="StatusID" UniqueName="StatusID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="115px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridNumericColumn DataField="TransactionNumberID" UniqueName="TransactionNumberID" Visible="false"
                                                NumericType="Number" />

                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="TXN No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="75px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="TXN Date"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="95px"
                                                DataType="System.String" ReadOnly="true" />

                                            <telerik:GridTemplateColumn UniqueName="DocumentUploaded" HeaderStyle-Width="95px" HeaderText="Doc. Received"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="HPview" runat="server" Text="" NavigateUrl='<%# Eval("Path") %>'
                                                        ForeColor="Blue" SkinID="none" Target="_blank">
                                                        <img alt="" src='<%# Eval("DownloadImage").ToString()%>'  vspace="-20px" onclick="functionUpdateStatus('<%# Eval("TransactionNumber") %>','<%# Eval("StatusID") %>')" class="tooltip" title="Click to Download File..." />
                                                    </asp:HyperLink>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="DownloadedBy" UniqueName="DownloadedBy" HeaderText="Downloaded By"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="115px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="DownloadDatetime" Visible="true" UniqueName="DownloadDatetime" HeaderText="Download Date"
                                                DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridTemplateColumn UniqueName="JVNo" HeaderStyle-Width="80px" HeaderText="JV No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnJVNo" runat="server" Text='<%# Eval("JVNo") %>'
                                                        ForeColor="Blue" title="Click to Open Journal Voucher Page..." OnClick="lnkbtnJVNo_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="JVDate" UniqueName="JVDate" HeaderText="JV. Date"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="90px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="125px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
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
