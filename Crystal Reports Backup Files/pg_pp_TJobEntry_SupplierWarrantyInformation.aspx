<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobEntry_SupplierWarrantyInformation.aspx.cs" Inherits="DentaSoft.LinkForms.pg_pp_TJobEntry_SupplierWarrantyInformation"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTSupplierWarrantyInformation" runat="server" defaultbutton="btnrdwinclose">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                            LoadingPanelID="RadAjaxLoadingPanel1" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>              
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCommentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSupplierWarrantyDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSupplierWarrantyDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSupplierWarrantyDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="Material Supplier Warranty Information" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <div class="Control_Holder_Head">


            <table class="PanelTable" border="0">
                <tr>
                    <td colspan="8">
                        <telerik:RadGrid ID="grdSupplierWarrantyDetail" runat="server" SkinID="Pages_Grid_Without_Height" AllowMultiRowEdit="true"
                            Height="400px" OnPreRender="grdSupplierWarrantyDetail_PreRender" OnNeedDataSource="grdSupplierWarrantyDetail_NeedDataSource"
                            OnItemCreated="grdSupplierWarrantyDetail_ItemCreated" OnItemDataBound="grdSupplierWarrantyDetail_ItemDataBound"
                            OnPageIndexChanged="grdSupplierWarrantyDetail_PageIndexChanged" OnItemCommand="grdSupplierWarrantyDetail_ItemCommand">
                            <MasterTableView Width="100%" EditMode="InPlace" CommandItemDisplay="None">
                                <Columns>
                                    <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                        Visible="false" NumericType="Number" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="JobEntryNo"
                                        HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" Visible="false" ReadOnly="true" />

                                    <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product" 
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" />

                                     <telerik:GridBoundColumn DataField="WarrantyCardNo" UniqueName="WarrantyCardNo" HeaderText="Supplier Warranty Card No."
                                        DataType="System.String" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />

                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        DataType="System.String" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />

                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" />

                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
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
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="2" />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <div class="Control_Holder_Head">            
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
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
