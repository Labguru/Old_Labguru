<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TPreRX.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_PP_TPreRX" Theme="DentaSoftSkin"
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
            function Open_JobEntry_DetailWindow(varImpression, DBEmployeeCode, PreRxNo) {

                var oWnd = radopen("../Production/pg_pp_TJobEntry.aspx?ImpressionNo=" + varImpression + "&DBEmployeeCode=" + DBEmployeeCode + "&PreRxNo=" + PreRxNo, "RadWindow1");
                oWnd.Center();
            }

            function Open_JobIn_DetailWindow(varImpression, varJobInNo, PreRxNo) {

                var oWnd = radopen("../Production/pg_pp_TStageWiseJobIn.aspx?ImpressionNo=" + varImpression + "&JobInNo=" + varJobInNo + "&PreRxNo=" + PreRxNo, "RadWindow1");
                oWnd.Center();
            }


            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("lnkbtnDownloadFiles") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function functionUpdateStatus(current, Status) {
                debugger;
                if (Status == 'Open' || Status == 'Entry Pending') {

                    var LoginUserID = <%= Session["UserID"] %>;
                    $.ajax({
                        type: "POST",
                        url: "pg_PP_TPreRX.aspx/UpdateStatus",
                        data: '{PreRxNo: "' + current + '",LoginUserID:' + LoginUserID + ' }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            document.getElementById("<%=btnGetDetails.ClientID %>").click();
                        },
                        failure: function (response) {
                        }
                    });
                }
            }
        </script>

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
                        <telerik:AjaxUpdatedControl ControlID="tltpRestorationtype" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRestorationtype" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRestorationtype" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnRestiorationtype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdPerRxformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRejectRemark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRestorationtype" UpdatePanelRenderMode="Inline" />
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

                <telerik:AjaxSetting AjaxControlID="lnkbtnRestorationType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPerRxformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpRestorationtype" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdDashboardCoupon" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnsetRT">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbRestorationType" UpdatePanelRenderMode="Inline" /> 
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="REPORT" SkinID="ScreenInformation"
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
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbStatus" runat="server" TabIndex="8" Width="92px"
                                    DropDownWidth="88px">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="All" Value="" />
                                        <telerik:RadComboBoxItem Text="Open" Value="Open" />
                                        <telerik:RadComboBoxItem Text="Entry Pending" Value="Entry Pending" />
                                        <telerik:RadComboBoxItem Text="Entry Done" Value="Entry Done" />
                                        <telerik:RadComboBoxItem Text="Skip Entry" Value="Skip Entry" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>


                            <td>
                                <asp:Label ID="lblDeliveryZone" runat="server" Text="Delivery Zone"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDeliveryZone" runat="server" TabIndex="8" Width="92px" DropDownWidth="120px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Restoration Type"  ></asp:Label>
                            </td>
                            <td>


                                <telerik:RadComboBox ID="cmbRT" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    ZIndex="50001"
                                    Width="130px" TabIndex="14">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnsetRT" runat="server" Text="Fix It" class="btn_TurGreen"
                                                                CommandName="Refresh"  OnClick="btnsetRT_Click"   />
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
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Pre-Rx Detail" SkinID="SectionHeaderLabel"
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
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>

                                            <telerik:GridTemplateColumn UniqueName="SkipEntry" HeaderStyle-Width="98px" HeaderText="Reject"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnSkipEntry" runat="server" OnClick="lnkbtnSkipEntry_Click" Text=""
                                                        Visible='<%# Eval("Status").ToString()=="Entry Pending" ? true : false %>'>
                                                        <img src="../Image/NotAccept.png" alt="Verify" too="Click to Skip Entry" runat="server"
                                                            id="dd" visible='<%# Eval("Status").ToString()=="Entry Pending" ? true : false %>' />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="DeliveryBoyCode" UniqueName="DeliveryBoyCode" HeaderText="Delivery Person Code"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="135px" DataType="System.String" Visible="false" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="DeliveryBoy" UniqueName="DeliveryBoy" HeaderText="Delivery Person"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="120px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="DeliveryZone" UniqueName="DeliveryZone" HeaderText="Delivery Zone"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="120px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="85px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridNumericColumn DataField="DeliveryBoyID" UniqueName="DeliveryBoyID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Pre-Rx No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="75px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Pre-Rx Date"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="95px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="120px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridTemplateColumn UniqueName="PreRx" HeaderStyle-Width="55px" HeaderText="Pre-Rx"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="HPview" runat="server" Text="" NavigateUrl='<%# Eval("Path") %>'
                                                        ForeColor="Blue" SkinID="none" Target="_blank">
                                                        <img alt="" src="../Image/download-icon.jpg"  vspace="-20px" onclick="functionUpdateStatus('<%# Eval("TransactionNumber") %>','<%# Eval("Status") %>')" class="tooltip" title="Click to Download File..." />
                                                    </asp:HyperLink>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="DownloadedBy" UniqueName="DownloadedBy" HeaderText="Downloaded By"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="115px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="DownloadDatetime" Visible="true" UniqueName="DownloadDatetime" HeaderText="Download Date"
                                                DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />


                                            <telerik:GridTemplateColumn UniqueName="JobEntryNo" HeaderStyle-Width="80px" HeaderText="Job Entry"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnJobEntryNo" runat="server" Text='<%# Eval("JobEntryNo") %>'
                                                        ForeColor="Blue" title="Click to Open JobEntry Page..." OnClick="lnkbtnJobEntryNo_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="RestorationType" HeaderText="Restoration Type" HeaderStyle-Width="140px"
                                                SortExpression="RestorationType" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnRestorationType" runat="server" Text='<%# Eval("RestorationType") %>' Enabled='<%# Eval("JobEntryNo").ToString()=="..." ? true : false %>'
                                                        OnClick="lnkbtnRestorationTypeNo_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:HiddenField ID="RestorationType" runat="server" Value='<%# Eval("RestorationType")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="JobEntryDate" UniqueName="JobEntryDate" HeaderText="Imp. Date"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="90px"
                                                DataType="System.String" ReadOnly="true" />


                                            <telerik:GridTemplateColumn UniqueName="JobInNo" HeaderStyle-Width="80px" HeaderText="JobIn No"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnJobInNo" runat="server" Text='<%# Eval("JobInNo") %>'
                                                        ForeColor="Blue" title="Click to Open JobIN Page..." OnClick="lnkbtnJobInNo_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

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
                            <asp:Label ID="Label92" Height="16px" runat="server" Text="Reject and Skiped Pre-Rx" SkinID="RequiredAndUniqueField"></asp:Label>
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

            <telerik:RadToolTip ID="tltpRestorationtype" Position="Center" Animation="Resize" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="300px" Height="100px"
                ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                <asp:Label ID="Label2" runat="server" Text="Set Restoration Type" Style="font-weight: bold; color: blue;"></asp:Label>
                <table>
                    <tr>
                        <td align="center"></td>
                    </tr>
                    <tr>

                        <td align="center">
                            <asp:Label ID="Label4" runat="server" Text="Restoration Type" SkinID="RequiredField"></asp:Label>&nbsp;
                                            &nbsp;&nbsp;
                                            <telerik:RadComboBox ID="cmbRestorationType" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                                ZIndex="50001"
                                                Width="130px" TabIndex="14">
                                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="center"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnRestiorationtype" runat="server" Text="SET" OnClick="btnRestiorationtype_Click" CssClass="btn_TurGreen" />
                        </td>
                    </tr>
                </table>

            </telerik:RadToolTip>



        </div>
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
