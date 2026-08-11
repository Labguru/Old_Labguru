<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Live_Query_DashboardCityGroupWise.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_Live_Query_DashboardCityGroupWise" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%--<meta http-equiv="refresh" content="150" />--%>
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            var Speed = 10;
            var gridCount;


            var setAndClearIntervarl = setInterval(ResetGridPosition, 1000);
            setInterval(resetPage, 2000);

            function GridCount(NoOfGrids) {
                if (NoOfGrids != undefined)
                    gridCount = NoOfGrids;
                else
                    gridCount = undefined
            }

            function ResetGridPosition() {

                if (gridCount != undefined) {

                    var i = 0;
                    if (gridCount > 0) {
                        while (i < gridCount) {

                            var grdViewID = "GridView" + i;
                            // var grd = document.getElementById("GridView0");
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
            function resetPage() {

                var body = document.body,
                    html = document.documentElement;

                //var height = Math.max(body.scrollHeight, body.offsetHeight,
                //          html.clientHeight, html.scrollHeight, html.offsetHeight);

                if (gridCount > 2)
                    varExtraHeight = (gridCount - 2) * 170

                if (body.scrollTop + body.offsetHeight >= body.scrollHeight + varExtraHeight) {
                    body.scrollTop = 0;
                }
                else {
                    body.scrollTop = body.scrollTop + pageSpeed;
                }


                //varScrollBy = html.clientHeight;
                //if (varScrollBy <= height)
                //{
                //    $(window).scrollTop(varScrollBy)

                //    varScrollBy = varScrollBy + 50;
                //}
                //else
                //{

                //    $(window).scrollTop(0)
                //    varScrollY = 0;
                //    varScrollBy = 50;
                //}


            }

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
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="pnlGridViewCityGroupWise" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobTypeSoftwareSubComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobTypeSoftwareSubComponent" UpdatePanelRenderMode="Inline" />
                      <telerik:AjaxUpdatedControl ControlID="pnlGridViewCityGroupWise" UpdatePanelRenderMode="Inline" />  
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGridViewCityGroupWise" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCaseTypeJobEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseTypeJobEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGridViewCityGroupWise" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmdUnitsIDs">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmdUnitsIDs" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlGridViewCityGroupWise" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnFix">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobTypeSoftwareSubComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbJobEntryLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseTypeJobEntry" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmdUnitsIDs" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thick">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LIVE QUERY CITY GROUP WISE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
               <%-- <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>--%>
            </tr>
        </table>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thick">
            <tr>
                <td>&nbsp;&nbsp;&nbsp;</td>
                
                <td>
                    <asp:Label ID="lblLocation" runat="server" Text="Location" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>

                    <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo" TabIndex="1"
                        runat="server" OnSelectedIndexChanged="cmbJobEntryLocation_SelectedIndexChanged" AutoPostBack="true">
                    </telerik:RadComboBox>
                </td>
                 <td>
                    <asp:Label ID="lblJobType" runat="server" Text="Job type" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbJobTypeSoftwareSubComponent" SkinID="Pages_Combo_Mid" TabIndex="2"
                        runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbJobTypeSoftwareSubComponent_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="lblCaseType" runat="server" Text="Case Type" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>

                    <telerik:RadComboBox ID="cmbCaseTypeJobEntry" SkinID="Pages_Combo_Mid" TabIndex="6" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbCaseTypeJobEntry_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                 <td>
                    <asp:Label ID="Label1" runat="server" Text="Units" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6" Visible="true"></asp:Label>
                </td>
                 <td>
                    <telerik:RadComboBox ID="cmdUnitsIDs" runat="server" DropDownWidth="200px" Height="190px" SkinID="Pages_Combo_Mid"
                        TabIndex="4" AutoPostBack="true" OnSelectedIndexChanged="cmdUnitsIDs_SelectedIndexChanged" HighlightTemplatedItems="true" MarkFirstMatch="true" >
                        <ItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chkcmdUnitIDs" runat="server" Text='<%# Eval("Description")%>' />
                                    </td>
                                    <td>
                                        <asp:Label ID="lblcmdUnitIDs" runat="server" Text='<%# Eval("UnitsID")%>' Visible="false"></asp:Label>
                                    </td>

                                </tr>
                            </table>
                        </ItemTemplate>
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Pre-Rx" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbCaseType" SkinID="Pages_Combo_Mid" TabIndex="3" runat="server" OnSelectedIndexChanged="cmbCaseType_SelectedIndexChanged" AutoPostBack="true"></telerik:RadComboBox>
                    <asp:Button ID="btnFix" runat="server" Text="Fix" class="btn_TurGreen"
                        CommandName="Refresh" OnClick="btnFix_Click" ForeColor="White" Font-Bold="true" Style="color: #f6f6f6" />
                </td>
                <%--<td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LIVE QUERY CITY GROUP WISE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>--%>
                <%-- <td class="Screen_Help" align="center">
                            <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                            <img alt="" src="../Image/Pages_Screen_Help.gif" />
                        </td>--%>
            </tr>
        </table>

        <div class="Control_Holder_Head">

            <div class="Control_Holder">
                <asp:Panel ID="pnlGridViewCityGroupWise" runat="server">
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
                                       
                                           Your user credentials remain the same.<br />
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
