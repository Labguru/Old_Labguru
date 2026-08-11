<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MProduct_PricelistCategory_Mapping.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pp_MProduct_PricelistCategory_Mapping" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN   " "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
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
<body>
    <form id="frmPurchaseReturn" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVersionno" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVersionno" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVersionno" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProductPricelistCategoryMapping">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbVersionno">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVersionno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductPricelistCategoryMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVersionno" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="PRODUCT PRICELIST CATEGORY"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlPriceList" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD2"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Pages_Combo" TabIndex="3" OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblVersionno" runat="server" Text="Version No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbVersionno" runat="server" SkinID="Pages_Combo" TabIndex="4"
                                    OnSelectedIndexChanged="cmbVersionno_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                                <asp:HiddenField ID="hdfParentPriceList" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblEffectiveFrom" runat="server" Text="Effective from" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEffectiveFrom" runat="server" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEffectiveTo" runat="server" Text="Effective to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEffectiveTo" SkinID="Pages_DTP" runat="server" TabIndex="8">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtRemarks" runat="server" SkinID="Pages_Text" AutoCompleteType="Disabled"
                                    TabIndex="17">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Product Pricelist Category Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdProductPricelistCategoryMapping" runat="server" OnNeedDataSource="grdProductPricelistCategoryMapping_NeedDataSource"
                                SkinID="Pages_Grid_Without_Height" OnPreRender="grdProductPricelistCategoryMapping_PreRender" OnItemCommand="grdProductPricelistCategoryMapping_ItemCommand"
                                OnItemDataBound="grdProductPricelistCategoryMapping_ItemDataBound" OnItemCreated="grdProductPricelistCategoryMapping_ItemCreated" TabIndex="1"
                                Height="500px">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdProductPricelistCategoryMapping)" TabIndex="18">
                                        </asp:LinkButton>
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
                                        <telerik:GridNumericColumn DataField="ProductPricelistCategoryID" UniqueName="ProductPricelistCategoryID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridDropDownColumn DataField="PricelistCategoryID" UniqueName="PricelistCategoryID#"
                                            HeaderText="Price Category" DataSourceID="dsPricelistCategory" DataType="System.String" HeaderStyle-Width="120px"
                                            HeaderStyle-Font-Bold="true" ListTextField="Description" ListValueField="PricelistCategoryID" />
                                        <telerik:GridDropDownColumn DataField="JobDesignID" UniqueName="JobDesignID#"
                                            HeaderText="Design" DataSourceID="dsJobDesign" DataType="System.String" HeaderStyle-Width="120px"
                                            HeaderStyle-Font-Bold="true" ListTextField="Description" ListValueField="JobDesignID" />
                                        <telerik:GridNumericColumn DataField="Units" UniqueName="Units#" HeaderText="Units" DataFormatString="{0:#######0}"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                            HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn NumericType="Number" DataField="Price" UniqueName="Price" DataFormatString="{0:#####0.00}"
                                            HeaderText="Price" DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Top" />
                                        <telerik:GridDropDownColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                            HeaderText="Organization Unit" DataSourceID="dsOrganizationUnit" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="false" ListTextField="Description" ListValueField="OrganizationUnitID" />
                                        <telerik:GridCheckBoxColumn DataField="Isdefault" UniqueName="Isdefault" HeaderText="Default"
                                            DataType="System.Boolean" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark"
                                            HeaderText="Remarks" HeaderStyle-Width="200px" HeaderStyle-Font-Bold="false"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" 
                                            ReadOnly="true" HeaderText="ModificationDate" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Visible="false"
                            Width="45px" CommandName="Print" TabIndex="21" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="2" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="22" Visible="false" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Activate." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" ValidationGroup="SavingValidation"
                            TabIndex="19" OnClick="btnSaveAndAuthorize_Click" />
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
                            <asp:ValidationSummary ID="VGetSummary" runat="server" ValidationGroup="GetValidation"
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
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsPricelistCategory" runat="server" OnInit="dsPricelistCategory_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsOrganizationUnit" runat="server" OnInit="dsOrganizationUnit_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsJobDesign" runat="server" OnInit="dsJobDesign_Init"></asp:SqlDataSource>
    </form>
</body>
</html>

