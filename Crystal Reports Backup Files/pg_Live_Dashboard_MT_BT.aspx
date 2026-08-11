<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Live_Dashboard_MT_BT.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_Live_Dashboard_MT_BT" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%-- <meta http-equiv="refresh" content="150" />--%>
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExport") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            var Speed = 10;
            var gridCount;


            var setAndClearIntervarl = setInterval(ResetGridPosition, 1000);
            //setInterval(resetPage, 2000);

            function GridCount(NoOfGrids) {
                if (NoOfGrids != undefined)
                    gridCount = NoOfGrids;
                else
                    gridCount = undefined
            }

            function ResetGridPosition() {
                debugger;
                if (gridCount != undefined) {
                    var i = 0;
                    if (gridCount > 0) {
                        while (i < gridCount) {
                            var grdViewID = "GridView" + i;
                            var varbtnExport = "btnExport" + i;
                            var grd1 = $find(grdViewID);
                            var master = grd1.get_masterTableView().get_element().parentNode;
                            master.scrollLeft = 0;
                            if (master.scrollTop + master.offsetHeight >= master.scrollHeight) {
                                master.scrollTop = 0;
                            }
                            else {
                                master.scrollTop = master.scrollTop + Speed;
                            }
                            grd1.updateClientState();
                            i++;
                        }
                        //resetPage();
                    }
                    else {
                        clearInterval(setAndClearIntervarl)
                    }
                }
                else {
                    clearInterval(setAndClearIntervarl)
                }
            }

            var varScrollY = 0;
            var varScrollBy = 50;

            var pageSpeed = 10;
            var varExtraHeight = 0
            //function resetPage() {

            //    var body = document.body,
            //        html = document.documentElement;

            //    if (gridCount > 2)
            //        varExtraHeight = (gridCount - 2) * 170

            //    if (body.scrollTop + body.offsetHeight >= body.scrollHeight + varExtraHeight) {
            //        body.scrollTop = 0;
            //    }
            //    else {
            //        body.scrollTop = body.scrollTop + pageSpeed;
            //    }
            //}

        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmLiveQueryDashboardCityGroupWise" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExports">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCityGroup" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

               <%-- <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PENDING JOB IN" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>

                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlGridViewCityGroupWise" runat="server">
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
                                <asp:Label ID="lblCity" runat="server" Text="City Group" />
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCityGroup" runat="server" SkinID="Pages_Combo" TabIndex="1">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFilter" runat="server" Text="Filter" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDigitalOrImportant" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDigitalOrImportant_SelectedIndexChanged" >
                                    <Items>
                                       <telerik:RadComboBoxItem Value="0" Text=" " />
                                        <telerik:RadComboBoxItem Value="1" Text="Prime Customer" />
                                        <telerik:RadComboBoxItem Value="2" Text="Digital Case" Visible="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnExports" runat="server" Text="EXPORT TO EXCEL" CssClass="btn_Red"
                                    OnClick="btnExports_Click" />
                            </td>
                        </tr>
                        
                            
                        
                    </table>
                </asp:Panel>
            </div>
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
                                        
                                     This page will not be available from 11th April. 2022 please login into new labguru updated version on below URL :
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
                                       
                                           Your user credentials remain the same.
                                              <br />
                                              <br />
                                          If you have any question please contact Labguru Team - 8087465527  <h4><span><span>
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
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
