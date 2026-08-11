<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobINOutMovement.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobINOutMovement" Theme="DentaSoftSkin"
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMProgressDetail" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobInOutMovement" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlJObInOutInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobInOutMovement" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlJObInOutInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="txtImpressionno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdProgressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPendingProgressDetail" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="grdProgressDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdPendingProgressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlProgressDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlJObInOutInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="JOB IN / OUT MOVEMENT" SkinID="ScreenInformation"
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
            <asp:Panel ID="pnlJObInOutInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;<asp:HiddenField ID="hdfjobentry" runat="server" />
                            <asp:HiddenField ID="hdfrefid" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbImpressionNo" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbImpressionNo_SelectedIndexChanged" HighlightTemplatedItems="true"
                                TabIndex="1">
                                <ItemTemplate>
                                    <asp:Label ID="lblReferenceID" runat="server" Text='<%#Eval("ReferenceID") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblImpressionNo" runat="server" Text='<%#Eval("TransactionNumber") %>'
                                        Visible="true"></asp:Label>
                                    <asp:Label ID="lblCustomerID" runat="server" Text='<%#Eval("CustomerID") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblCustomerCode" runat="server" Text='<%#Eval("Code") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblCustomerDesc" runat="server" Text='<%#Eval("Description") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvImpressionno" runat="server" ControlToValidate="cmbImpressionNo"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <table class="PanelTable" border="0">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdJobInOutMovement" runat="server" SkinID="Pages_Grid_Without_Height_Width97%_NoAddRow"
                            AllowMultiRowSelection="true" OnItemDataBound="grdJobInOutMovement_ItemDataBound"
                            Height="350px">
                            <MasterTableView Width="100%" EditMode="InPlace" TableLayout="Fixed">
                                <Columns>
                                    <%-- <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="JobEntryNo" HeaderText="Impression No." DataType="System.String"
                                        HeaderStyle-Width="150px" UniqueName="JobEntryNo" HeaderStyle-Font-Italic="true"
                                        Visible="false" />--%>
                                    <telerik:GridBoundColumn DataField="JobInOutType" HeaderText="Movement Type" UniqueName="JobInOutType"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="JobInOutNo" HeaderText="Job In / Out Number" UniqueName="JobInOutNo"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="JobInOutDate" UniqueName="JobInOutDate" HeaderText="Job In / Out Date"  DataFormatString="{0:dd-MM-yyyy}" 
                                        DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                   <%-- <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />--%>
                                    <telerik:GridBoundColumn DataField="ProductCode" HeaderText="Product Code" UniqueName="ProductCode@"
                                        DataType="System.String" HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="Product" HeaderText="Product" DataType="System.String"
                                        HeaderStyle-Width="200px" UniqueName="Product" HeaderStyle-Font-Italic="true" />
                                    <%-- <telerik:GridNumericColumn DataField="ProcessID" UniqueName="ProcessID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ProcessCode" UniqueName="ProcessCode@" HeaderText="Process Code"
                                        DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode@" HeaderText="Employee Code"
                                        DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                        DataType="System.String" HeaderStyle-Width="180px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridDateTimeColumn DataField="GivenTime" UniqueName="GivenTime" HeaderText="Given Time"
                                        HeaderStyle-Width="150px" PickerType="DateTimePicker" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridDateTimeColumn DataField="ReciveTime" UniqueName="ReciveTime" HeaderText="Receive Time"
                                        HeaderStyle-Width="150px" PickerType="DateTimePicker" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
--%>
                                    <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                        DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                        DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" Visible="false" />
                                         <telerik:GridBoundColumn DataField="DeliveryBoyEmployee" UniqueName="DeliveryBoyEmployee"
                                        HeaderText="Delivery Person" DataType="System.String" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CourierCode" UniqueName="CourierCode@" HeaderText="Courier Code"
                                        DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="Courier" UniqueName="Courier" HeaderText="Courier"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TrackingURL" UniqueName="TrackingURL" HeaderText="Traking No"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <%-- <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />--%>
                                    <telerik:GridBoundColumn DataField="DeliveryBoyEmployeeCode" UniqueName="DeliveryBoyEmployeeCode@"
                                        HeaderText="Delivery Person Code" DataType="System.String" HeaderStyle-Width="150px" />
                                   
                                    <%--<telerik:GridBoundColumn DataField="Comments" HeaderText="Comments" DataType="System.String"
                                        HeaderStyle-Width="500px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Comments1" UniqueName="Comments1" HeaderText="Comments1"
                                        HeaderStyle-Width="500px" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                 <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifiedBy" UniqueName="ModifiedBy" HeaderText="Modified By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                         HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" /> --%>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True" />
                                <Selecting AllowRowSelect="true" />
                                <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="17" Visible="false"/>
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
                            SkinID="DentaSoft_vSummary" />
                        <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Job In Out  Information"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    </form>
</body>
</html>
