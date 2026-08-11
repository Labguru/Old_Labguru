<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TCity_Mapping.aspx.cs"
    Inherits="DentaSoft.LinkForm.pg_pp_TCity_Mapping" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function GetRadWindow() {
                debugger;
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }
            function SendAndClose() {
                debugger;
                var oWindow = GetRadWindow();
                oWindow.Close();
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

           
            function Open_StationMapping_Window(varRowIndex, varUserID, varTerritoryID, varCityID, varCityCode, varCity)
            {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_TStation_Mapping.aspx?BranchIndex=" + varRowIndex + "&UserID=" + varUserID + "&TerritoryID=" + varTerritoryID + "&CityID=" + varCityID + "&CityCode=" + varCityCode + "&City=" + varCity, "rdWinDoctor");
                ClientShow(oWnd);
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmCityBranchDetail" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCityMapping">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCityMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
             <telerik:AjaxSetting AjaxControlID="lnkbtnAssignDoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCityMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCityMapping" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="CITY MAPPING" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <br />
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlCostCenter" runat="server">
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
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCityCode" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCity" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <br />
    <telerik:RadGrid ID="grdCityMapping" runat="server" SkinID="Pages_Grid" Height="250px"
        AllowMultiRowEdit="true" OnPreRender="grdCityMapping_PreRender" OnNeedDataSource="grdCityMapping_NeedDataSource"
        OnItemDataBound="grdCityMapping_ItemDataBound" TabIndex="1" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
        AllowPaging="true" PageSize="10" AllowCustomPaging="true" OnPageIndexChanged="grdCityMapping_PageIndexChanged">
        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="None">
            <Columns>
                <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                    HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdCityMapping_ToggleRowSelection"
                            Checked='<%# Eval("select")%>' AutoPostBack="True" />
                    </ItemTemplate>
                    <HeaderTemplate>
                        <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdCityMapping_ToggleSelectedState"
                            AutoPostBack="True" />
                    </HeaderTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridNumericColumn DataField="CityMappingID" UniqueName="CityMappingID"
                    HeaderText="CityMappingID" DataType="System.Int32" HeaderStyle-Width="150px"
                    NumericType="Number" Visible="false" ReadOnly="false" />
                <telerik:GridNumericColumn DataField="CityID" UniqueName="CityID"
                    HeaderText="CityID" DataType="System.Int32" HeaderStyle-Width="150px"
                    NumericType="Number" Visible="false" ReadOnly="false" />
                <telerik:GridBoundColumn DataField="Code" UniqueName="Code"
                    HeaderStyle-Font-Bold="false" DataType="System.String" HeaderText="City Code"
                    HeaderStyle-Width="150px" ReadOnly="true"  />
                <telerik:GridBoundColumn DataField="City_Name" UniqueName="City_Name" DataType="System.String"
                    HeaderText="Branch" HeaderStyle-Width="250px" ReadOnly="true" />
                <telerik:GridTemplateColumn UniqueName="StationMap" HeaderStyle-Width="100px" HeaderText="Station Map"
                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="true">
                    <EditItemTemplate>
                        <asp:LinkButton ID="lnkbtnStationMap" CssClass="LinkEffect"  runat="server" Text="....." OnClick="lnkbtnStationMap_Click"></asp:LinkButton>
                    </EditItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                    ReadOnly="true" />
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="55px"
                        CommandName="Save_Granted" OnClick="btnSave_Click" TabIndex="2" />
                    <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="Operation_Button"
                        Width="55px" OnClick="btnClose_Click" TabIndex="4" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
