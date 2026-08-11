<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_ShowQueryNotifications.aspx.cs"
    Inherits="DentaSoft.LinkForms.pg_pp_ShowQueryNotifications" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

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

            function Open_TicketAttachments(ID, RefID, Flag, TicketNo, ImpNo) {

                debugger;
                var title = "VIEW QUERY DETAILS";
                var w = 1000, h = 600;
                var left = (screen.width / 2) - (w / 2);
                var top = (screen.height / 3) - (h / 3);

                var url = "../TicketManagement/pg_tm_ViewAttachments.aspx?ID=" + ID + "&ReferenceID=" + RefID + "&Flag=" + Flag + "&TicketNo=" + TicketNo + "&ImpNo=" + ImpNo;
                var newWindow = window.open(url, title, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + w + ', height=' + h + ', top=' + top + ', left=' + left);

                if (window.focus) {
                    newWindow.focus();
                    SetCount();
                }

            }

            function RowDblClick(sender, eventArgs) {
                debugger;
                var grid = $find("<%=grdQueriesDetails.ClientID %>");
                var masterTable = grid.get_masterTableView();
                //alert("DblClick on row instance: " + eventArgs.get_itemIndexHierarchical());
                var editedRow = eventArgs.get_itemIndexHierarchical()
                masterTable.fireCommand("RowClick", editedRow);

               
                //var row = masterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
                //var button = row.findElement("lnkEdit");
                //button.click();
            }


        </script>

    </telerik:RadScriptBlock>

    <script language="javascript" type="text/jscript">

        function SetCount() {
            debugger;
            $.ajax({
                type: "POST",
                url: "../pg_ds_StartUp.aspx/GetQueriesCount",
                //data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    debugger;
                    if (data != null)
                        var parsedJson = JSON.parse(data.d);

                    if (parsedJson.length > 0) {
                        //  document.getElementById("lblNQ").innerText = JSON.parse(data.d)[0].COUNT;
                        window.opener.document.getElementById("lblNQ").innerText = JSON.parse(data.d)[0].COUNT;
                    }
                }
            });
        }
    </script>
</head>
<body>
    <form id="frmShowQueryNotifications" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="grdQueriesDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueriesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueriesDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="QUERY DETAILS" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlCustomerEntry" runat="server" Visible="true">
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
                            <td colspan="8">
                                <span style="font-weight: bold; color: black;">Click on the Item Row to read the notification details</span>
                            </td>

                        </tr>
                        <tr>
                            <td colspan="8">

                                <telerik:RadGrid ID="grdQueriesDetails" runat="server" AutoGenerateColumns="true"
                                    TabIndex="-1" AllowMultiRowEdit="true" Height="600px" Width="1220px" OnItemCommand="grdQueriesDetails_ItemCommand"
                                    OnItemDataBound="grdQueriesDetails_ItemDataBound" SkinID="Pages_Grid_WT_HW"
                                    OnPreRender="grdQueriesDetails_PreRender"
                                    OnNeedDataSource="grdQueriesDetails_NeedDataSource">
                                    <ExportSettings FileName="Notified Queries">
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                                Text="Export to Excel" />
                                            <asp:Button ID="btnRefresh" runat="server" CssClass="Button" Text="Refresh" OnClick="btnRefresh_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderStyle-Font-Bold="true"
                                                HeaderText="Notification Type" HeaderStyle-Width="70px"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                Visible="true" />

                                            <telerik:GridBoundColumn DataField="QueryNo" UniqueName="QueryNo" HeaderStyle-Font-Bold="true"
                                                HeaderText="Transaction No." HeaderStyle-Width="80px"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.string" />

                                            <telerik:GridBoundColumn DataField="QueryDate" UniqueName="QueryDate" HeaderText="Query Date" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="110px" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" Visible="false" ReadOnly="true" HeaderStyle-Font-Bold="true" />

                                            <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderStyle-Font-Bold="true"
                                                HeaderText="Imp. No." HeaderStyle-Width="80px"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.string" />

                                            <telerik:GridBoundColumn DataField="DoctorID" UniqueName="DoctorID"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" Visible="false" HeaderStyle-Font-Bold="true"
                                                DataType="System.Int32" />

                                            <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" Visible="false" HeaderStyle-Font-Bold="true"
                                                DataType="System.Int32" />

                                            <telerik:GridBoundColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" Visible="false" HeaderStyle-Font-Bold="true"
                                                DataType="System.Int32" />

                                            <telerik:GridBoundColumn DataField="CustomerId" UniqueName="CustomerId"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" Visible="false" HeaderStyle-Font-Bold="true"
                                                DataType="System.Int32" />

                                            <telerik:GridBoundColumn DataField="OfficeId" UniqueName="OfficeId"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" Visible="false" HeaderStyle-Font-Bold="true"
                                                DataType="System.Int32" />

                                            <telerik:GridBoundColumn DataField="OfficeCode" UniqueName="OfficeCode" HeaderText="Code"
                                                HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" Visible="true" HeaderStyle-Font-Bold="true"
                                                DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Office" UniqueName="Office"
                                                HeaderText="Office" HeaderStyle-Width="130px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                Visible="true" />

                                            <telerik:GridBoundColumn DataField="ReadBy" UniqueName="ReadBy" HeaderText="Read By" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="false" />

                                            <telerik:GridBoundColumn DataField="ReadDate" UniqueName="ReadDate" HeaderText="Read Date" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-Width="85px" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" Visible="false" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="Message" UniqueName="Message"
                                                HeaderText="Message" HeaderStyle-Width="220px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                Visible="true" />                                            
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings ClientEvents-OnRowDblClick="RowDblClick">
                                        <ClientEvents />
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
                    <asp:Panel ID="pnlOperationButton" runat="server">
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

