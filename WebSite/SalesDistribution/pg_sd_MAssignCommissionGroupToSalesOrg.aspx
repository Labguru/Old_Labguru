<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_MAssignCommissionGroupToSalesOrg.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_MAssignCommissionGroupToSalesOrg"
    Theme="MetaCubeSkin" StylesheetTheme="SalesDistributionSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMAssignCommissionGroupToSalesOrg" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
        ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdAssignCommissionGroupToSO" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdAssignCommissionGroupToSO">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAssignCommissionGroupToSO" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAssignCommissionGroupToSO" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="ASSIGN COMMISSION GROUP TO SALES ORGANIZATION"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image"
                    visible="false" />
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <table class="PanelTable">
            <tr>
                <td>
                    <telerik:RadGrid ID="grdAssignCommissionGroupToSO" runat="server" SkinID="SalesDistribution_Grid_Without_Height_Max_Width"
                        OnNeedDataSource="grdAssignCommissionGroupToSO_NeedDataSource" OnItemCreated="grdAssignCommissionGroupToSO_ItemCreated"
                        OnItemDataBound="grdAssignCommissionGroupToSO_ItemDataBound" OnItemCommand="grdAssignCommissionGroupToSO_ItemCommand"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnPreRender="grdAssignCommissionGroupToSO_PreRender"
                        Height="450px">
                        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                            <%--<CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdAssignCommissionGroupToSO)" TabIndex="1">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Sales Org. : " runat="server" SkinID="NoSkin"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                            </CommandItemTemplate>--%>
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdAssignCommissionGroupToSO)" TabIndex="1">
                                            </asp:LinkButton>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected Sales Org. : " runat="server" Font-Bold="true"
                                                SkinID="NoSkin"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                    InsertImageUrl="../Image/AddRecord.gif">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                </telerik:GridButtonColumn>
                                <telerik:GridNumericColumn DataField="AssignCommissionGroupToSalesOrganizationID"
                                    UniqueName="AssignCommissionGroupToSalesOrganizationID" Visible="false" NumericType="Number"
                                    DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="SalesOrganizationID" UniqueName="SalesOrganizationID#"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="SalesOrganizationCode" UniqueName="SalesOrganizationCode@"
                                    HeaderText="Sales Org. Code" HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="SalesOrganization" UniqueName="SalesOrganization$"
                                    HeaderText="Sales Org." HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridNumericColumn DataField="DistributionChannelID" UniqueName="DistributionChannelID#"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="DistributionChannelCode" UniqueName="DistributionChannelCode@"
                                    HeaderText="Dist. Channel Code" HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="DistributionChannel" UniqueName="DistributionChannel$"
                                    HeaderText="Dist. Channel" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridNumericColumn DataField="ParentCommissionGroupID" UniqueName="ParentCommissionGroupID#"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="CommissionGroupCode" UniqueName="CommissionGroupCode@"
                                    HeaderText="Commission Gp. Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CommissionGroup" UniqueName="CommissionGroup$"
                                    HeaderText="Commission Gp." HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                    HeaderText="Effective From" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" HeaderStyle-Font-Bold="true"
                                     DataFormatString="{0:dd-MM-yyyy}" >
                                </telerik:GridDateTimeColumn>
                                <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.DateTime"  DataFormatString="{0:dd-MM-yyyy}" >
                                </telerik:GridDateTimeColumn>
                               <%-- <telerik:GridTemplateColumn HeaderText="Effective From" DataField="EffectiveFrom"
                                    UniqueName="EffectiveFrom#" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtEffectiveFrom" runat="server" SkinID="SalesDistribution_TextBox_For_Date"
                                            ReadOnly="true" Style="border: none;" Text='<%# Eval("EffectiveFrom")%>'>
                                        </asp:TextBox>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:PopupControlExtender ID="pceEffectiveFrom" runat="server" PopupControlID="pnlEffectiveFrom"
                                            TargetControlID="txtEffectiveFrom" BehaviorID="EffectiveFrom">
                                        </asp:PopupControlExtender>
                                        <asp:TextBox ID="txtEffectiveFrom" runat="server" MaxLength="10" SkinID="SalesDistribution_TextBox_For_Date"
                                            Text='<%# Eval("EffectiveFrom")%>' OnTextChanged="txtEffectiveFrom_TextChanged"
                                            AutoPostBack="true">
                                        </asp:TextBox>
                                        <asp:Panel ID="pnlEffectiveFrom" runat="server" Style="display: none">
                                            <table>
                                                <tr>
                                                    <td class="calendar">
                                                        <asp:Calendar ID="calEffectiveFrom" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                                            OnSelectionChanged="calEffectiveFrom_SelectionChanged" OnVisibleMonthChanged="calEffectiveFrom_VisibleMonthChanged">
                                                        </asp:Calendar>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Effective To" DataField="EffectiveTo" UniqueName="EffectiveTo"
                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.DateTime">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtEffectiveTo" runat="server" SkinID="SalesDistribution_TextBox_For_Date"
                                            ReadOnly="true" Style="border: none;" Text='<%# Eval("EffectiveTo")%>'>
                                        </asp:TextBox>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:PopupControlExtender ID="pceEffectiveTo" runat="server" PopupControlID="pnlEffectiveTo"
                                            TargetControlID="txtEffectiveTo" BehaviorID="EffectiveTo">
                                        </asp:PopupControlExtender>
                                        <asp:TextBox ID="txtEffectiveTo" runat="server" MaxLength="10" SkinID="SalesDistribution_TextBox_For_Date"
                                            Text='<%# Eval("EffectiveTo")%>' OnTextChanged="txtEffectiveTo_TextChanged" AutoPostBack="true">
                                        </asp:TextBox>
                                        <asp:Panel ID="pnlEffectiveTo" runat="server" Style="display: none">
                                            <table>
                                                <tr>
                                                    <td class="calendar">
                                                        <asp:Calendar ID="calEffectiveTo" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                                            OnSelectionChanged="calEffectiveTo_SelectionChanged" OnVisibleMonthChanged="calEffectiveTo_VisibleMonthChanged">
                                                        </asp:Calendar>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>--%>
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" HeaderStyle-Font-Italic="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click" />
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
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="Metacube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    </form>
</body>
</html>
